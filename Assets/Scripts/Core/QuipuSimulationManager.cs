using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using Random = UnityEngine.Random;

public enum GameState { WaitingForMeteorDrop, Playing, Victory, Defeat }
public enum GameSpeed { Pause = 0, X1 = 1, X2 = 2, X3 = 3 }
public enum MilestoneType { RiverSpores, InfrastructureDismantled, AirportBlockade, ECNPhaseStarted }

/// <summary>Motor de simulación de QUIPU-0 (singleton). 1 tick = 1 día.</summary>
public class QuipuSimulationManager : MonoBehaviour
{
    public static QuipuSimulationManager Instance { get; private set; }

    [Header("Datos (asignados por QUIPU-0/Setup Scene Managers)")]
    [SerializeField] List<RegionData> regions = new List<RegionData>();
    [SerializeField] List<UpgradeNodeData> upgrades = new List<UpgradeNodeData>();

    [Header("Balance")]
    [SerializeField] float secondsPerDayAt1x = 1.2f;
    [SerializeField] int startingCodePoints = 15;
    [SerializeField] float baseDigitalSpread = 0.28f;
    [SerializeField] float baseWordOfMouth = 0.28f;
    [SerializeField] float baseDismantle = 0.05f;
    [SerializeField] float baseEcnRate = 0.15f;
    [SerializeField] float earlyAttackAwareness = 40f;
    [SerializeField] float earlyAttackMultiplier = 3f;
    [SerializeField] float mutationChancePerTick = 0.01f;
    [SerializeField] float mutationBoost = 0.15f;
    [SerializeField] float neighborJumpBase = 0.065f;
    [SerializeField] int bonoDurationDays = 16;

    // ---- Estado público ----
    public GameState State { get; private set; } = GameState.WaitingForMeteorDrop;
    public GameSpeed Speed { get; private set; } = GameSpeed.X1;
    public DateTime CurrentDate { get; private set; }
    public int DaysElapsed { get; private set; }
    public int codePoints;
    public float globalRecoveryPercent;
    public float ecnInterventionPercent;
    public bool EcnPhaseActive { get; private set; }

    // ---- Eventos ----
    public event Action<DateTime> OnTick;
    public event Action<GameState> OnGameStateChanged;
    public event Action<string, RegionRuntimeState> OnRegionUpdated;
    public event Action<string> OnRegionFirstReached;
    public event Action<string, MilestoneType> OnMilestoneReached;
    public event Action<string, bool> OnBonoAttempt;        // regionId, aplicado (false = resistido)
    public event Action<string, bool> OnECNPlaneIncoming;   // regionId destino, bloqueado por ciudadanos
    public event Action<string> OnPassiveMutation;          // upgradeId
    public event Action<string> OnNewsHeadline;
    public event Action OnUpgradesChanged;

    // ---- Internos ----
    readonly Dictionary<string, RegionRuntimeState> states = new Dictionary<string, RegionRuntimeState>();
    readonly Dictionary<string, UpgradeNodeData> upgradeById = new Dictionary<string, UpgradeNodeData>();
    readonly HashSet<string> owned = new HashSet<string>();
    readonly Dictionary<string, int> mutationLevel = new Dictionary<string, int>();
    readonly HashSet<BiomeAdaptation> adaptations = new HashSet<BiomeAdaptation>();

    float tickAccumulator, codePointProgress, planeCountdown;
    float statDigital, statWom, statRiver, statEco, statInfra, statVis, statEcnMult, statFirewall, statBono;
    bool aiAttackNodesOwned;

    public IReadOnlyDictionary<string, RegionRuntimeState> RegionStates => states;
    public IReadOnlyList<RegionData> Regions => regions;
    public IReadOnlyList<UpgradeNodeData> Upgrades => upgrades;
    public IReadOnlyCollection<string> OwnedUpgradeIds => owned;
    public float VisibilityTotal => statVis;

    public static readonly DateTime StartDate = new DateTime(2030, 11, 1);

    void Awake()
    {
        if (Instance != null && Instance != this) { Destroy(gameObject); return; }
        Instance = this;
        ResetGame();
    }

    void OnDestroy() { if (Instance == this) Instance = null; }

    public void ResetGame()
    {
        states.Clear(); upgradeById.Clear(); owned.Clear(); mutationLevel.Clear(); adaptations.Clear();
        foreach (var r in regions) if (r != null) states[r.regionId] = new RegionRuntimeState(r);
        foreach (var u in upgrades) if (u != null) upgradeById[u.upgradeId] = u;
        CurrentDate = StartDate; DaysElapsed = 0;
        codePoints = startingCodePoints; codePointProgress = 0;
        globalRecoveryPercent = 0; ecnInterventionPercent = 0; EcnPhaseActive = false;
        planeCountdown = 15f; tickAccumulator = 0; Speed = GameSpeed.X1;
        RecalculateStats();
        SetState(GameState.WaitingForMeteorDrop);
    }

    void Update()
    {
        if (State != GameState.Playing || Speed == GameSpeed.Pause) return;
        tickAccumulator += Time.deltaTime * (int)Speed;
        float step = Mathf.Max(0.05f, secondsPerDayAt1x);
        int guard = 0;
        while (tickAccumulator >= step && State == GameState.Playing && guard++ < 10)
        {
            tickAccumulator -= step;
            Tick();
        }
    }

    // ---------------- API ----------------
    public void SetSpeed(GameSpeed s) { Speed = s; }
    public RegionRuntimeState GetRegionState(string id) => id != null && states.TryGetValue(id, out var s) ? s : null;
    public bool IsOwned(string upgradeId) => owned.Contains(upgradeId);
    public int GetMutationLevel(string upgradeId) => mutationLevel.TryGetValue(upgradeId, out int l) ? l : 0;
    public bool HasAffordableUpgrade()
    {
        if (State != GameState.Playing) return false;
        foreach (var u in upgrades) if (u != null && CanPurchase(u.upgradeId)) return true;
        return false;
    }
    public UpgradeNodeData GetUpgrade(string id) => id != null && upgradeById.TryGetValue(id, out var u) ? u : null;
    public int ReachedCount => states.Values.Count(s => s.isReached);

    public bool DropMeteorOnRegion(string regionId)
    {
        if (State != GameState.WaitingForMeteorDrop) return false;
        var s = GetRegionState(regionId);
        if (s == null) { Debug.LogWarning($"[QUIPU] Región desconocida: {regionId}"); return false; }
        s.isReached = true;
        s.awarenessPercent = 5f;
        SetState(GameState.Playing);
        OnRegionFirstReached?.Invoke(regionId);
        OnRegionUpdated?.Invoke(regionId, s);
        Publish(NewsTrigger.MeteorDrop, s.data.displayName);
        return true;
    }

    public bool CanPurchase(string id)
    {
        var u = GetUpgrade(id);
        if (u == null || owned.Contains(id) || State != GameState.Playing) return false;
        if (codePoints < u.codePointCost) return false;
        return u.requiredUpgradeIds == null || u.requiredUpgradeIds.All(r => owned.Contains(r));
    }

    public bool PurchaseUpgrade(string id)
    {
        if (!CanPurchase(id)) return false;
        var u = upgradeById[id];
        codePoints -= u.codePointCost;
        owned.Add(id);
        RecalculateStats();
        OnUpgradesChanged?.Invoke();
        if (u.upgradeId == "prop_community_radio") Publish(NewsTrigger.RadioAudit);
        if (u.upgradeId == "res_vidalvideos_leak") Publish(NewsTrigger.VidalvideosLeak, RandomReachedName());
        return true;
    }

    public bool DevolveUpgrade(string id)
    {
        var u = GetUpgrade(id);
        if (u == null || u.branch != UpgradeBranch.Impacto || !owned.Contains(id) || State != GameState.Playing) return false;
        if (owned.Any(o => o != id && upgradeById[o].requiredUpgradeIds != null && upgradeById[o].requiredUpgradeIds.Contains(id))) return false;
        owned.Remove(id);
        mutationLevel.Remove(id);
        codePoints += u.devolveRefund;
        RecalculateStats();
        OnUpgradesChanged?.Invoke();
        return true;
    }

    // ---------------- Estadísticas ----------------
    void RecalculateStats()
    {
        statDigital = baseDigitalSpread; statWom = baseWordOfMouth; statRiver = 0; statEco = 0; statInfra = 0;
        statVis = 0; statEcnMult = 1f; statFirewall = 0; statBono = 0; aiAttackNodesOwned = false;
        adaptations.Clear();
        foreach (var id in owned)
        {
            var u = upgradeById[id];
            mutationLevel.TryGetValue(id, out int lvl);
            float m = 1f + lvl * mutationBoost;
            statDigital += u.digitalSpreadBonus;
            statWom += u.wordOfMouthBonus;
            statRiver += u.riverSpreadBonus;
            statEco += u.ecoRecoveryRateBonus * m;
            statInfra += u.infraDismantleRateBonus * m;
            statVis += u.visibilityIncrease;
            if (u.ecnAlertMultiplier > 1f) { statEcnMult *= u.ecnAlertMultiplier; }
            if (u.ecnAlertMultiplier >= 1.5f) aiAttackNodesOwned = true;
            statFirewall += u.firewallBypassBonus;
            statBono += u.bonoResistanceBonus;
            if (u.biomeAdaptation != BiomeAdaptation.None) adaptations.Add(u.biomeAdaptation);
        }
        statFirewall = Mathf.Clamp01(statFirewall);
        statBono = Mathf.Clamp(statBono, 0f, 0.9f);
        statVis = Mathf.Max(0f, statVis);
    }

    // ---------------- Tick ----------------
    void Tick()
    {
        CurrentDate = CurrentDate.AddDays(1);
        DaysElapsed++;
        float cpGain = 0f;
        var reached = states.Values.Where(s => s.isReached).ToList();

        // 1) Contagio interno
        foreach (var s in reached)
        {
            var d = s.data;
            float fwFactor = s.isFirewallActive ? statFirewall : 1f;           // Red Mesh perfora el firewall
            float digital = statDigital * d.digitalConnectivity * fwFactor;
            float wom = statWom * (1.1f - d.digitalConnectivity * 0.6f);       // boca a boca: vale más en zonas rurales
            float rate = digital + wom;
            if (IsAdapted(d.biome)) rate *= 1.3f;
            if (s.bonoActiveTimer > 0f)
            {
                rate *= 1f - 0.6f * (1f - statBono);
                s.bonoActiveTimer = Mathf.Max(0f, s.bonoActiveTimer - 1f);
            }
            float aw = s.awarenessPercent;
            float gain = Mathf.Max(0.04f, rate * (0.4f + aw * 0.02f) * (1f - aw / 100f));
            s.awarenessPercent = aw >= 99.5f ? 100f : Mathf.Min(100f, aw + gain);
            cpGain += gain * 0.04f;
        }

        // 2) Salto a vecinos
        var newlyReached = new List<RegionRuntimeState>();
        foreach (var s in reached)
        {
            if (s.awarenessPercent < 12f) continue;
            float fwFactor = s.isFirewallActive ? statFirewall : 1f;
            float bonoBrake = s.bonoActiveTimer > 0f ? (1f - 0.6f * (1f - statBono)) : 1f;
            foreach (var nid in s.data.neighborRegionIds)
            {
                var n = GetRegionState(nid);
                if (n == null || n.isReached || newlyReached.Contains(n)) continue;
                float digital = statDigital * s.data.digitalConnectivity * n.data.digitalConnectivity * fwFactor;
                float wom = statWom * 0.6f;
                float river = (s.data.biome == BiomeType.Selva || n.data.biome == BiomeType.Selva) ? statRiver * 0.8f : statRiver * 0.3f;
                float strength = digital + wom + river;
                float p = neighborJumpBase * strength * Mathf.Min(1f, s.awarenessPercent / 50f) * bonoBrake;
                if (Random.value < p) newlyReached.Add(n);
            }
        }
        foreach (var n in newlyReached)
        {
            n.isReached = true;
            n.awarenessPercent = Mathf.Max(n.awarenessPercent, 3f);
            cpGain += 3f;
            OnRegionFirstReached?.Invoke(n.regionId);
            Publish(NewsTrigger.FirstReach, n.data.displayName);
        }

        // 3) Desmantelamiento / recuperación ecológica
        bool earlyAttack = false;
        foreach (var s in states.Values)
        {
            if (!s.isReached || s.awarenessPercent < 10f || s.dismantledPercent >= 100f) continue;
            var d = s.data;
            float awf = s.awarenessPercent / 100f;
            float g;
            if (d.HasExtractiveInfrastructure)
            {
                g = (baseDismantle + statEco * 0.7f + statInfra * 1.2f) * awf;
                if (d.hasAICluster && !aiAttackNodesOwned) g *= 0.3f;
            }
            else g = (baseDismantle + statEco * 1.5f) * awf;
            if (g <= 0f) continue;
            s.dismantledPercent = s.dismantledPercent >= 99.5f ? 100f : Mathf.Min(100f, s.dismantledPercent + g);
            if (d.hasAICluster && aiAttackNodesOwned && s.awarenessPercent < earlyAttackAwareness && s.dismantledPercent > 0.5f)
                earlyAttack = true;
            if (!s.hasTriggeredInfraMilestone && s.dismantledPercent >= 50f)
            {
                s.hasTriggeredInfraMilestone = true; cpGain += 8f;
                OnMilestoneReached?.Invoke(s.regionId, MilestoneType.InfrastructureDismantled);
                Publish(d.hasMine || d.hasOil ? NewsTrigger.MiningHalt : NewsTrigger.EcoRecovery, d.displayName);
            }
            if (!s.hasTriggeredRiverMilestone && statRiver > 0f && s.awarenessPercent >= 50f)
            {
                s.hasTriggeredRiverMilestone = true; cpGain += 5f;
                OnMilestoneReached?.Invoke(s.regionId, MilestoneType.RiverSpores);
            }
        }

        // 4) SINI: firewalls y Bonos (solo antes de la Fase ECN)
        if (!EcnPhaseActive)
        {
            foreach (var s in reached)
            {
                if (!s.isFirewallActive)
                {
                    if (s.awarenessPercent > 30f && Random.value < 0.025f * (1f + statVis))
                    {
                        s.isFirewallActive = true;
                        Publish(NewsTrigger.FirewallActivated, s.data.displayName);
                    }
                }
                else if (Random.value < 0.01f + statFirewall * 0.03f) s.isFirewallActive = false;

                if (s.bonoActiveTimer <= 0f && s.awarenessPercent > 40f && Random.value < 0.02f * (1f + statVis))
                {
                    bool resisted = Random.value < statBono;
                    if (!resisted) s.bonoActiveTimer = bonoDurationDays;
                    OnBonoAttempt?.Invoke(s.regionId, !resisted);
                    Publish(resisted ? NewsTrigger.BonoResisted : NewsTrigger.BonoLaunched, s.data.displayName);
                }
            }
        }

        // 5) Mutaciones pasivas (Impacto)
        foreach (var id in owned.ToList())
        {
            var u = upgradeById[id];
            if (u.branch != UpgradeBranch.Impacto || !u.canMutatePassively) continue;
            if (Random.value < mutationChancePerTick)
            {
                mutationLevel.TryGetValue(id, out int lvl);
                mutationLevel[id] = lvl + 1;
                RecalculateStats();
                OnPassiveMutation?.Invoke(id);
                Publish(NewsTrigger.PassiveMutation);
            }
        }

        // 6) Barra Intervención ECN
        float avgAwareness = states.Count > 0 ? reached.Count / (float)states.Count : 0f;
        float avgDis = states.Count > 0 ? states.Values.Average(x => x.dismantledPercent) : 0f;
        float ecnRate = baseEcnRate * (1f + statVis * 2f + avgAwareness) * (1f + avgDis / 100f);
        if (aiAttackNodesOwned) ecnRate *= statEcnMult;
        if (earlyAttack)
        {
            ecnRate *= earlyAttackMultiplier;
            if (Random.value < 0.1f)
            {
                var aiRegion = reached.Where(r => r.data.hasAICluster).OrderBy(_ => Random.value).FirstOrDefault();
                if (aiRegion != null) Publish(NewsTrigger.AIClusterAttacked, aiRegion.data.displayName);
            }
        }
        else if (aiAttackNodesOwned && Random.value < 0.04f)
        {
            var aiRegion = reached.Where(r => r.data.hasAICluster && r.dismantledPercent > 5f).OrderBy(_ => Random.value).FirstOrDefault();
            if (aiRegion != null) Publish(NewsTrigger.AIClusterBreach, aiRegion.data.displayName);
        }
        int blockades = states.Values.Count(x => x.airportBlockaded);
        if (EcnPhaseActive) ecnRate *= 1.5f * Mathf.Max(0.15f, 1f - 0.2f * blockades);
        ecnInterventionPercent = Mathf.Clamp(ecnInterventionPercent + ecnRate, 0f, 100f);

        if (!EcnPhaseActive && ecnInterventionPercent >= 50f)
        {
            EcnPhaseActive = true;
            planeCountdown = 8f;
            foreach (var s in states.Values) { s.isFirewallActive = false; s.bonoActiveTimer = 0f; }
            OnMilestoneReached?.Invoke(string.Empty, MilestoneType.ECNPhaseStarted);
            Publish(NewsTrigger.ECNPhase);
        }

        // 7) Fase ECN: bloqueo ciudadano y aviones
        if (EcnPhaseActive)
        {
            foreach (var s in states.Values)
            {
                if (!s.data.hasAirport) continue;
                if (!s.airportBlockaded && s.isReached && s.awarenessPercent > 75f)
                {
                    s.airportBlockaded = true;
                    OnMilestoneReached?.Invoke(s.regionId, MilestoneType.AirportBlockade);
                    Publish(NewsTrigger.AirportBlockade, s.data.displayName);
                }
                else if (s.airportBlockaded && s.awarenessPercent < 60f) s.airportBlockaded = false;
            }

            planeCountdown -= 1f;
            if (planeCountdown <= 0f)
            {
                planeCountdown = Random.Range(10f, 18f) / (1f + ecnInterventionPercent / 100f);
                var target = reached.Where(r => r.data.hasAirport).OrderBy(_ => Random.value).FirstOrDefault()
                             ?? reached.OrderBy(_ => Random.value).FirstOrDefault();
                if (target != null) LaunchEcnPlane(target);
            }
        }

        // 8) Puntos de código, titulares ambientales, estadísticas globales
        codePointProgress += cpGain;
        int whole = Mathf.FloorToInt(codePointProgress);
        if (whole > 0) { codePoints += whole; codePointProgress -= whole; }

        if (Random.value < 0.04f) Publish(NewsTrigger.Ambient);
        if (IsOwned("prop_community_radio") && Random.value < 0.015f) Publish(NewsTrigger.RadioAudit, RandomReachedName());
        if (IsOwned("res_vidalvideos_leak") && Random.value < 0.015f) Publish(NewsTrigger.VidalvideosLeak, RandomReachedName());

        globalRecoveryPercent = states.Count > 0 ? states.Values.Average(x => x.dismantledPercent) : 0f;

        foreach (var s in states.Values) if (s.isReached) OnRegionUpdated?.Invoke(s.regionId, s);
        OnTick?.Invoke(CurrentDate);

        // 9) Fin de partida
        if (states.Count > 0 && states.Values.All(x => x.dismantledPercent >= 99.99f))
        {
            Publish(NewsTrigger.Victory);
            SetState(GameState.Victory);
        }
        else if (ecnInterventionPercent >= 100f)
        {
            Publish(NewsTrigger.Defeat);
            SetState(GameState.Defeat);
        }
    }

    void LaunchEcnPlane(RegionRuntimeState target)
    {
        // El aterrizaje se resuelve en MapBubble (clic = bloqueo / expirar = ResolveEcnLanding).
        bool blocked = target.airportBlockaded;
        OnECNPlaneIncoming?.Invoke(target.regionId, blocked);
        Publish(blocked ? NewsTrigger.AirportBlockade : NewsTrigger.ECNPlane, target.data.displayName);
    }

    // ---------------- API para burbujas ----------------
    public void AddCodePoints(int n) { codePoints += n; }

    public void AddEcnIntervention(float delta)
    {
        if (State != GameState.Playing) return;
        ecnInterventionPercent = Mathf.Clamp(ecnInterventionPercent + delta, 0f, 100f);
        if (ecnInterventionPercent >= 100f) { Publish(NewsTrigger.Defeat); SetState(GameState.Defeat); }
    }

    public void PostHeadline(string headline)
    {
        if (!string.IsNullOrEmpty(headline)) OnNewsHeadline?.Invoke(headline);
    }

    public void CancelBono(string regionId)
    {
        var s = GetRegionState(regionId);
        if (s != null) s.bonoActiveTimer = 0f;
    }

    public void BrakeAwareness(string regionId, float amount)
    {
        var s = GetRegionState(regionId);
        if (s == null) return;
        s.awarenessPercent = Mathf.Max(0f, s.awarenessPercent - amount);
        OnRegionUpdated?.Invoke(regionId, s);
    }

    public void TryBlockadeAirport(string regionId)
    {
        var s = GetRegionState(regionId);
        if (s == null || s.airportBlockaded) return;
        s.airportBlockaded = true;
        OnMilestoneReached?.Invoke(regionId, MilestoneType.AirportBlockade);
        Publish(NewsTrigger.AirportBlockade, s.data.displayName);
    }

    public void ResolveEcnLanding(string regionId)
    {
        var s = GetRegionState(regionId);
        if (s != null)
        {
            s.awarenessPercent = Mathf.Max(0f, s.awarenessPercent - 8f);
            s.dismantledPercent = Mathf.Max(0f, s.dismantledPercent - 5f);
            OnRegionUpdated?.Invoke(regionId, s);
            PostHeadline($"¡URGENTE! El Consorcio Externo aterriza en {s.data.displayName} con equipos de contención");
        }
        AddEcnIntervention(5f);
    }

    // ---------------- Utilidades ----------------
    bool IsAdapted(BiomeType b) =>
        (b == BiomeType.Costa && adaptations.Contains(BiomeAdaptation.Costa)) ||
        (b == BiomeType.Sierra && adaptations.Contains(BiomeAdaptation.Sierra)) ||
        (b == BiomeType.Selva && adaptations.Contains(BiomeAdaptation.Selva));

    string RandomReachedName()
    {
        var r = states.Values.Where(s => s.isReached).OrderBy(_ => Random.value).FirstOrDefault();
        return r != null ? r.data.displayName : null;
    }

    void Publish(NewsTrigger t, string regionName = null)
    {
        string h = NewsHeadlines.Get(t, regionName);
        if (!string.IsNullOrEmpty(h)) OnNewsHeadline?.Invoke(h);
    }

    void SetState(GameState s)
    {
        State = s;
        OnGameStateChanged?.Invoke(s);
    }
}

