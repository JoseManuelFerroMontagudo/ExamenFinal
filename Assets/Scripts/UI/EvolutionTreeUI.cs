using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

/// <summary>Panel modal del Árbol de Evolución QUIPU-0. Pausa la simulación mientras está abierto.</summary>
public class EvolutionTreeUI : MonoBehaviour
{
    public UISpriteSet sprites;
    public GameObject panelRoot;
    public Button[] tabButtons = new Button[3];
    public RectTransform content;
    public Text pointsText;
    public Button closeButton;

    [Header("Detalle")]
    public Text detailTitle;
    public Text detailDesc;
    public Text detailStats;
    public Button evolveButton;
    public Text evolveLabel;
    public Button devolveButton;
    public Text devolveLabel;

    class NodeView
    {
        public UpgradeNodeData data;
        public RectTransform root, haloRect;
        public Image hex, halo, icon;
        public Text label;
        public List<(Image img, string fromId)> lines = new List<(Image, string)>();
    }

    readonly Dictionary<string, NodeView> nodes = new Dictionary<string, NodeView>();
    readonly List<(Image img, string fromId)> lines = new List<(Image, string)>();
    QuipuSimulationManager mgr;
    UpgradeBranch branch = UpgradeBranch.Propagacion;
    string selectedId;
    GameSpeed prevSpeed = GameSpeed.X1;
    float refreshTimer;

    public bool IsOpen { get; private set; }

    static readonly Color Gold = new Color(1f, 0.85f, 0.3f);

    void Start()
    {
        mgr = QuipuSimulationManager.Instance;
        for (int i = 0; i < tabButtons.Length; i++)
        {
            if (tabButtons[i] == null) continue;
            int b = i;
            tabButtons[i].onClick.AddListener(() => SelectTab((UpgradeBranch)b));
        }
        if (closeButton != null) closeButton.onClick.AddListener(Close);
        if (evolveButton != null) evolveButton.onClick.AddListener(OnEvolve);
        if (devolveButton != null) devolveButton.onClick.AddListener(OnDevolve);
        if (mgr != null)
        {
            mgr.OnUpgradesChanged += RefreshAll;
            mgr.OnPassiveMutation += HandleMutation;
        }
        if (panelRoot != null) panelRoot.SetActive(false);
    }

    void OnDestroy()
    {
        if (mgr != null)
        {
            mgr.OnUpgradesChanged -= RefreshAll;
            mgr.OnPassiveMutation -= HandleMutation;
        }
    }

    void HandleMutation(string id) { if (IsOpen) RefreshAll(); }

    public void Open()
    {
        if (IsOpen || mgr == null) return;
        IsOpen = true;
        prevSpeed = mgr.Speed == GameSpeed.Pause ? GameSpeed.X1 : mgr.Speed;
        mgr.SetSpeed(GameSpeed.Pause);
        panelRoot.SetActive(true);
        SelectTab(branch);
    }

    public void Close()
    {
        if (!IsOpen) return;
        IsOpen = false;
        panelRoot.SetActive(false);
        if (mgr != null && mgr.Speed == GameSpeed.Pause) mgr.SetSpeed(prevSpeed);
    }

    void SelectTab(UpgradeBranch b)
    {
        branch = b;
        selectedId = null;
        if (AudioManager.Instance != null) AudioManager.Instance.PlayButtonClick();
        for (int i = 0; i < tabButtons.Length; i++)
            if (tabButtons[i] != null)
                tabButtons[i].GetComponent<Image>().color = i == (int)b
                    ? new Color(0.28f, 0.88f, 0.48f, 1f)
                    : new Color(0.14f, 0.26f, 0.19f, 0.92f);
        Rebuild();
    }

    // ---------- Construcción ----------
    void Rebuild()
    {
        for (int i = content.childCount - 1; i >= 0; i--) Destroy(content.GetChild(i).gameObject);
        nodes.Clear(); lines.Clear();
        if (mgr == null) return;

        var list = mgr.Upgrades.Where(u => u != null && u.branch == branch).ToList();
        var depth = new Dictionary<string, int>();
        int Depth(UpgradeNodeData u)
        {
            if (depth.TryGetValue(u.upgradeId, out int d)) return d;
            if (u.biomeAdaptation != BiomeAdaptation.None)
            {
                depth[u.upgradeId] = 2;
                return 2;
            }
            int best = 0;
            foreach (var rid in u.requiredUpgradeIds)
            {
                var r = list.FirstOrDefault(x => x.upgradeId == rid);
                if (r != null) best = Mathf.Max(best, Depth(r) + 1);
            }
            depth[u.upgradeId] = best;
            return best;
        }
        foreach (var u in list) Depth(u);

        var positions = new Dictionary<string, Vector2>();
        foreach (var g in list.GroupBy(u => depth[u.upgradeId]))
        {
            var col = g.ToList();
            for (int r = 0; r < col.Count; r++)
                positions[col[r].upgradeId] = new Vector2(110f + g.Key * 285f, ((col.Count - 1) * 0.5f - r) * 200f);
        }

        // Líneas primero (quedan detrás)
        foreach (var u in list)
            foreach (var rid in u.requiredUpgradeIds)
                if (positions.TryGetValue(rid, out var from))
                    CreateLine(from, positions[u.upgradeId], rid);

        foreach (var u in list) CreateNode(u, positions[u.upgradeId]);

        selectedId = list.Count > 0 ? list[0].upgradeId : null;
        RefreshAll();
    }

    void CreateLine(Vector2 a, Vector2 b, string fromId)
    {
        var r = UIKit.NewRect("Line", content);
        Vector2 dir = b - a;
        UIKit.PlaceFixed(r, new Vector2(0, 0.5f), new Vector2(0, 0.5f), a, new Vector2(dir.magnitude, 8f));
        r.localRotation = Quaternion.Euler(0, 0, Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg);
        var img = UIKit.AddImage(r, null, new Color(0.4f, 0.45f, 0.5f, 0.9f));
        lines.Add((img, fromId));
    }

    void CreateNode(UpgradeNodeData u, Vector2 pos)
    {
        var nv = new NodeView { data = u };
        var root = UIKit.NewRect("Node_" + u.upgradeId, content);
        UIKit.PlaceFixed(root, new Vector2(0, 0.5f), new Vector2(0.5f, 0.5f), pos, new Vector2(124f, 108f));
        nv.root = root;

        var haloR = UIKit.NewRect("Halo", root);
        UIKit.Stretch(haloR);
        haloR.localScale = Vector3.one * 1.3f;
        nv.halo = UIKit.AddImage(haloR, sprites.hexHalo, Gold);
        nv.halo.preserveAspect = true;
        nv.haloRect = haloR;

        var hexR = UIKit.NewRect("Hex", root);
        UIKit.Stretch(hexR);
        nv.hex = UIKit.AddImage(hexR, sprites.hexLocked, Color.white, false, true);
        nv.hex.preserveAspect = true;
        var btn = hexR.gameObject.AddComponent<Button>();
        btn.targetGraphic = nv.hex;
        btn.transition = Selectable.Transition.None;
        string id = u.upgradeId;
        btn.onClick.AddListener(() => { selectedId = id; RefreshAll(); });

        var iconR = UIKit.NewRect("Icon", root);
        UIKit.PlaceFixed(iconR, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(54f, 54f));
        nv.icon = UIKit.AddImage(iconR, u.icon, Color.white);
        nv.icon.preserveAspect = true;
        nv.icon.enabled = u.icon != null;

        var labR = UIKit.NewRect("Label", root);
        UIKit.PlaceFixed(labR, new Vector2(0.5f, 0f), new Vector2(0.5f, 1f), new Vector2(0, -4f), new Vector2(240f, 54f));
        nv.label = UIKit.AddText(labR, u.title, 19, Color.white, TextAnchor.UpperCenter, FontStyle.Bold);
        var ol = nv.label.gameObject.AddComponent<Outline>();
        ol.effectColor = new Color(0, 0, 0, 0.95f); ol.effectDistance = new Vector2(1.5f, -1.5f);

        nodes[u.upgradeId] = nv;
    }

    // ---------- Refresco ----------
    void Update()
    {
        if (!IsOpen) return;
        if (mgr != null && (mgr.State == GameState.Victory || mgr.State == GameState.Defeat)) { Close(); return; }
        var kb = Keyboard.current;
        if (kb != null && kb.escapeKey.wasPressedThisFrame) { Close(); return; }

        float t = Time.unscaledTime;
        foreach (var nv in nodes.Values)
        {
            if (nv.halo.enabled) nv.haloRect.localScale = Vector3.one * (1.3f + 0.08f * Mathf.Sin(t * 4f));
        }
        refreshTimer -= Time.unscaledDeltaTime;
        if (refreshTimer <= 0f) { refreshTimer = 0.3f; RefreshAll(); }
    }

    bool PrereqsMet(UpgradeNodeData u) => u.requiredUpgradeIds.All(r => mgr.IsOwned(r));

    void RefreshAll()
    {
        if (!IsOpen || mgr == null) return;
        if (pointsText != null) pointsText.text = $"PUNTOS DE CÓDIGO: <b>{mgr.codePoints}</b>";

        foreach (var nv in nodes.Values)
        {
            var u = nv.data;
            bool owned = mgr.IsOwned(u.upgradeId);
            bool met = PrereqsMet(u);
            int mut = mgr.GetMutationLevel(u.upgradeId);
            bool afford = mgr.codePoints >= u.codePointCost;

            if (owned)
            {
                nv.hex.sprite = u.branch == UpgradeBranch.Impacto ? sprites.hexEvolvedGold : sprites.hexEvolvedGreen;
                nv.hex.color = Color.white;
                nv.icon.color = Color.white;
            }
            else if (met)
            {
                nv.hex.sprite = sprites.hexAvailable;
                nv.hex.color = afford ? Color.white : new Color(0.65f, 0.75f, 0.8f);
                nv.icon.color = afford ? Color.white : new Color(0.8f, 0.85f, 0.9f);
            }
            else
            {
                nv.hex.sprite = sprites.hexLocked;
                nv.hex.color = new Color(0.5f, 0.52f, 0.58f);
                nv.icon.color = new Color(0.55f, 0.55f, 0.6f);
            }
            nv.halo.enabled = mut > 0;
            nv.root.localScale = Vector3.one * (selectedId == u.upgradeId ? 1.12f : 1f);
            string star = mut > 0 ? $"  <color=#FFD84D>★{mut}</color>" : "";
            string costTxt = owned ? "<color=#8CFF8C>EVOLUCIONADO</color>" : $"<color={(afford && met ? "#FFFFFF" : "#9AA0A8")}>{u.codePointCost} PC</color>";
            nv.label.text = $"{u.title}\n{costTxt}{star}";
        }
        foreach (var (img, fromId) in lines)
            img.color = mgr.IsOwned(fromId) ? new Color(0.45f, 1f, 0.45f, 0.95f) : new Color(0.4f, 0.45f, 0.5f, 0.9f);

        RefreshDetail();
    }

    void RefreshDetail()
    {
        if (selectedId == null || !nodes.TryGetValue(selectedId, out var nv)) return;
        var u = nv.data;
        bool owned = mgr.IsOwned(u.upgradeId);
        bool met = PrereqsMet(u);

        detailTitle.text = u.title.ToUpperInvariant();
        detailDesc.text = u.description;

        var sb = new System.Text.StringBuilder();
        sb.AppendLine($"<b>COSTE:</b> {u.codePointCost} Puntos de Código");
        sb.AppendLine($"<b>VISIBILIDAD:</b> {Signed(u.visibilityIncrease)}");
        sb.AppendLine($"<b>ALERTA DE CONTENCIÓN:</b> x{u.ecnAlertMultiplier:0.0#}" + (u.ecnAlertMultiplier >= 1.5f ? "  <color=#FF6A6A>(ataca Clústeres IA)</color>" : ""));
        void Add(string n, float v) { if (Mathf.Abs(v) > 0.0001f) sb.AppendLine($"{n}: <color=#9CFF6A>{Signed(v)}</color>"); }
        Add("Contagio digital", u.digitalSpreadBonus);
        Add("Boca a boca", u.wordOfMouthBonus);
        Add("Esporas fluviales", u.riverSpreadBonus);
        Add("Recuperación ecológica", u.ecoRecoveryRateBonus);
        Add("Desmantelamiento infra.", u.infraDismantleRateBonus);
        Add("Bypass de firewall", u.firewallBypassBonus);
        Add("Resistencia al Greenwashing", u.bonoResistanceBonus);
        if (u.biomeAdaptation != BiomeAdaptation.None) sb.AppendLine($"Adaptación al bioma: <color=#9CFF6A>{u.biomeAdaptation}</color>");
        if (u.requiredUpgradeIds.Count > 0)
        {
            var reqs = u.requiredUpgradeIds.Select(r =>
            {
                var ru = mgr.GetUpgrade(r);
                string n = ru != null ? ru.title : r;
                return mgr.IsOwned(r) ? $"<color=#8CFF8C>✓ {n}</color>" : $"<color=#FF8C8C>✗ {n}</color>";
            });
            sb.AppendLine("<b>REQUIERE:</b> " + string.Join(", ", reqs));
        }
        if (u.canMutatePassively) sb.AppendLine($"Mutaciones pasivas: <color=#FFD84D>{mgr.GetMutationLevel(u.upgradeId)}</color>");
        detailStats.text = sb.ToString();

        bool playing = mgr.State == GameState.Playing;
        bool canBuy = !owned && met && mgr.codePoints >= u.codePointCost && playing;
        evolveButton.interactable = canBuy;
        evolveLabel.text = owned ? "EVOLUCIONADO" : !met ? "BLOQUEADO" : mgr.codePoints < u.codePointCost ? $"FALTAN {u.codePointCost - mgr.codePoints} PUNTOS" : "EVOLUCIONAR";

        bool showDevolve = u.branch == UpgradeBranch.Impacto && owned;
        devolveButton.gameObject.SetActive(showDevolve);
        if (showDevolve) devolveLabel.text = $"REPRIMIR (DEVOLVE +{u.devolveRefund} PC)";
    }

    static string Signed(float v) => (v >= 0 ? "+" : "") + v.ToString("0.0#");

    void OnEvolve()
    {
        if (selectedId != null && mgr.PurchaseUpgrade(selectedId))
        {
            if (AudioManager.Instance != null) AudioManager.Instance.PlayUpgradeBuy();
            RefreshAll();
        }
        else if (AudioManager.Instance != null)
        {
            AudioManager.Instance.PlayError();
        }
    }

    void OnDevolve()
    {
        if (selectedId == null) return;
        if (!mgr.DevolveUpgrade(selectedId))
        {
            if (AudioManager.Instance != null) AudioManager.Instance.PlayError();
            detailStats.text += "\n<color=#FF8C8C>No se puede reprimir: otra mejora depende de ésta.</color>";
        }
        else if (AudioManager.Instance != null)
        {
            AudioManager.Instance.PlayUpgradeDevolve();
        }
        RefreshAll();
    }
}

