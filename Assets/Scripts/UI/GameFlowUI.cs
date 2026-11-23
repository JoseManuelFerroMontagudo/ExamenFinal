using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

/// <summary>Banner inicial, popups rápidos, opciones, y pantallas de Victoria/Derrota.</summary>
public class GameFlowUI : MonoBehaviour
{
    public EvolutionTreeUI tree;
    public GameObject banner;
    public CanvasGroup popup;
    public Text popupText;
    public GameObject victoryPanel, defeatPanel, optionsPanel;
    public Text victoryStats, defeatStats;
    public Button victoryAgain, defeatAgain, optionsContinue, optionsRestart, gearButton;

    QuipuSimulationManager mgr;
    readonly Queue<string> queue = new Queue<string>();
    float popupTimer, popupTotal = 3.6f;
    bool optionsOpen;
    GameSpeed prevSpeed = GameSpeed.X1;

    void Start()
    {
        mgr = QuipuSimulationManager.Instance;
        if (victoryPanel) victoryPanel.SetActive(false);
        if (defeatPanel) defeatPanel.SetActive(false);
        if (optionsPanel) optionsPanel.SetActive(false);
        if (popup) popup.alpha = 0f;

        if (victoryAgain) victoryAgain.onClick.AddListener(Restart);
        if (defeatAgain) defeatAgain.onClick.AddListener(Restart);
        if (optionsRestart) optionsRestart.onClick.AddListener(Restart);
        if (optionsContinue) optionsContinue.onClick.AddListener(CloseOptions);
        if (gearButton) gearButton.onClick.AddListener(ToggleOptions);

        if (mgr == null) return;
        mgr.OnGameStateChanged += HandleState;
        mgr.OnPassiveMutation += HandleMutation;
        mgr.OnMilestoneReached += HandleMilestone;
        mgr.OnECNPlaneIncoming += HandlePlane;
        HandleState(mgr.State);
    }

    void OnDestroy()
    {
        if (mgr == null) return;
        mgr.OnGameStateChanged -= HandleState;
        mgr.OnPassiveMutation -= HandleMutation;
        mgr.OnMilestoneReached -= HandleMilestone;
        mgr.OnECNPlaneIncoming -= HandlePlane;
    }

    void HandleState(GameState s)
    {
        if (banner) banner.SetActive(s == GameState.WaitingForMeteorDrop);
        if (s == GameState.Victory || s == GameState.Defeat)
        {
            CloseOptionsSilently();
            var txt = s == GameState.Victory ? victoryStats : defeatStats;
            if (txt) txt.text = BuildStats();
            if (s == GameState.Victory && victoryPanel) victoryPanel.SetActive(true);
            if (s == GameState.Defeat && defeatPanel) defeatPanel.SetActive(true);
        }
    }

    string BuildStats()
    {
        int recovered = mgr.RegionStates.Values.Count(r => r.dismantledPercent >= 99.99f);
        int total = mgr.RegionStates.Count;
        return $"Días transcurridos: <b>{mgr.DaysElapsed}</b>\n" +
               $"Regiones recuperadas: <b>{recovered}/{total}</b>\n" +
               $"Regiones alcanzadas: <b>{mgr.ReachedCount}/{total}</b>\n" +
               $"Perú recuperado: <b>{mgr.globalRecoveryPercent:0.0}%</b>\n" +
               $"Intervención ECN final: <b>{mgr.ecnInterventionPercent:0.0}%</b>";
    }

    void HandleMutation(string id)
    {
        var u = mgr.GetUpgrade(id);
        Notify($"¡MUTACIÓN ESPONTÁNEA en Impacto!" + (u != null ? $"\n<size=24>{u.title}</size>" : ""));
    }

    void HandleMilestone(string regionId, MilestoneType m)
    {
        if (m == MilestoneType.ECNPhaseStarted) Notify("¡ALERTA 50%: Keka Fujimura solicita intervención de los ECN!");
        else if (m == MilestoneType.AirportBlockade)
        {
            var st = mgr.GetRegionState(regionId);
            Notify("¡BLOQUEO CIUDADANO en aeropuertos!" + (st != null ? $"\n<size=24>{st.data.displayName}</size>" : ""));
        }
    }

    void HandlePlane(string regionId, bool blocked)
    {
        var st = mgr.GetRegionState(regionId);
        string n = st != null ? st.data.displayName : regionId;
        Notify(blocked ? $"Los ECN no pueden aterrizar en {n}" : $"¡Vuelo ECN rumbo a {n}! Haz clic en la burbuja roja");
    }

    void Notify(string msg)
    {
        queue.Enqueue(msg);
        while (queue.Count > 4) queue.Dequeue();
    }

    void Update()
    {
        UpdatePopup();
        var kb = Keyboard.current;
        if (kb != null && kb.escapeKey.wasPressedThisFrame && (tree == null || !tree.IsOpen)) ToggleOptions();
    }

    void UpdatePopup()
    {
        if (popup == null) return;
        if (popupTimer <= 0f)
        {
            popup.alpha = 0f;
            if (queue.Count > 0) { popupText.text = queue.Dequeue(); popupTimer = popupTotal; }
            return;
        }
        popupTimer -= Time.unscaledDeltaTime;
        float t = popupTotal - popupTimer;
        popup.alpha = Mathf.Clamp01(Mathf.Min(t / 0.25f, popupTimer / 0.6f));
    }

    void ToggleOptions() { if (optionsOpen) CloseOptions(); else OpenOptions(); }

    void OpenOptions()
    {
        if (optionsOpen || mgr == null || mgr.State == GameState.Victory || mgr.State == GameState.Defeat) return;
        optionsOpen = true;
        prevSpeed = mgr.Speed == GameSpeed.Pause ? GameSpeed.X1 : mgr.Speed;
        mgr.SetSpeed(GameSpeed.Pause);
        optionsPanel.SetActive(true);
    }

    void CloseOptions()
    {
        if (!optionsOpen) return;
        optionsOpen = false;
        optionsPanel.SetActive(false);
        if (mgr != null && mgr.Speed == GameSpeed.Pause) mgr.SetSpeed(prevSpeed);
    }

    void CloseOptionsSilently() { optionsOpen = false; if (optionsPanel) optionsPanel.SetActive(false); }

    void Restart()
    {
        RegionView.ClearSelection();
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
}

