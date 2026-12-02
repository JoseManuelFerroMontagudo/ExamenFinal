using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

/// <summary>Ventana emergente narrativa estilo Plague Inc. con cola y pausa automática de simulación.</summary>
public class EventPopupUI : MonoBehaviour
{
    public GameObject panelRoot;
    public RectTransform windowRect;
    public Text titleText;
    public Text bodyText;
    public Image iconImage;
    public Button continueButton;
    public Sprite natureIcon;
    public Sprite containmentIcon;

    struct QueuedEvent
    {
        public string title;
        public string body;
        public bool isContainment;
    }

    readonly Queue<QueuedEvent> queue = new Queue<QueuedEvent>();
    readonly HashSet<string> shownIds = new HashSet<string>();
    QuipuSimulationManager mgr;
    bool showing;
    float animT;
    GameSpeed prevSpeed = GameSpeed.X1;

    void Start()
    {
        mgr = QuipuSimulationManager.Instance;
        if (panelRoot != null) panelRoot.SetActive(false);
        if (continueButton != null) continueButton.onClick.AddListener(OnContinue);

        if (mgr == null) return;
        mgr.OnRegionFirstReached += HandleRegionReached;
        mgr.OnMilestoneReached += HandleMilestone;
        mgr.OnBonoAttempt += HandleBono;
        mgr.OnTick += HandleTick;
    }

    void OnDestroy()
    {
        if (mgr == null) return;
        mgr.OnRegionFirstReached -= HandleRegionReached;
        mgr.OnMilestoneReached -= HandleMilestone;
        mgr.OnBonoAttempt -= HandleBono;
        mgr.OnTick -= HandleTick;
    }

    void HandleRegionReached(string regionId)
    {
        switch (regionId)
        {
            case "Lima": case "Ica": EnqueueById("lomas_costeras"); break;
            case "Ancash": EnqueueById("glaciares_cordillera"); break;
            case "Cuzco": case "Puno": case "Apurímac": EnqueueById("quenua_expansion"); break;
            case "Arequipa": case "Ayacucho": EnqueueById("condor_vizcacha"); break;
            case "Junín": case "Pasco": EnqueueById("bofedales_vivos"); break;
            case "Loreto": case "Ucayali": case "Madre de Dios": EnqueueById("muralla_amazonia"); break;
            case "Piura": case "Tumbes": case "Lambayeque": EnqueueById("bosque_seco"); break;
            case "Cajamarca": case "Huancavelica": EnqueueById("suelos_descontaminados"); break;
            case "Amazonas": case "San Martín": EnqueueById("selva_alta"); break;
        }
    }

    void HandleMilestone(string regionId, MilestoneType m)
    {
        if (m == MilestoneType.RiverSpores) EnqueueById("rimac_santa");
        else if (m == MilestoneType.ECNPhaseStarted) EnqueueById("cont_ecn50");
        else if (m == MilestoneType.AirportBlockade) EnqueueById("cont_blockade");
    }

    void HandleBono(string regionId, bool applied)
    {
        if (applied) EnqueueById("cont_bono");
    }

    void HandleTick(System.DateTime _)
    {
        if (mgr == null) return;
        foreach (var st in mgr.RegionStates.Values)
        {
            if (st.isFirewallActive) { EnqueueById("cont_firewall"); break; }
        }

        float rec = mgr.globalRecoveryPercent;
        if (rec >= 10f) EnqueueById("niebla_atrapanieblas");
        if (rec >= 25f) EnqueueById("polinizadores_andinos");
        if (rec >= 40f) EnqueueById("manglares_tumbes");
        if (rec >= 60f) EnqueueById("humedales_costa");
        if (rec >= 75f) EnqueueById("acuiferos_ica");
        if (rec >= 90f) EnqueueById("equilibrio_nacional");
    }

    public void EnqueueById(string id)
    {
        if (shownIds.Contains(id)) return;
        foreach (var e in NewsHeadlines.NatureEvents)
        {
            if (e.id == id)
            {
                shownIds.Add(id);
                Enqueue(e.title, e.body, e.isContainment);
                return;
            }
        }
    }

    public void Enqueue(string title, string body, bool isContainment = false)
    {
        queue.Enqueue(new QueuedEvent { title = title, body = body, isContainment = isContainment });
        if (!showing) ShowNext();
    }

    void ShowNext()
    {
        if (queue.Count == 0 || mgr == null || mgr.State == GameState.Victory || mgr.State == GameState.Defeat)
        {
            Close();
            return;
        }
        var ev = queue.Dequeue();
        if (!showing)
        {
            showing = true;
            prevSpeed = mgr.Speed == GameSpeed.Pause ? GameSpeed.X1 : mgr.Speed;
            mgr.SetSpeed(GameSpeed.Pause);
            if (panelRoot != null) panelRoot.SetActive(true);
        }
        if (titleText != null) titleText.text = ev.title.ToUpperInvariant();
        if (bodyText != null) bodyText.text = ev.body;
        if (iconImage != null)
        {
            iconImage.sprite = ev.isContainment ? containmentIcon : natureIcon;
            iconImage.color = ev.isContainment ? new Color(1f, 0.55f, 0.45f) : new Color(0.58f, 1f, 0.45f);
        }
        animT = 0f;
        if (windowRect != null) windowRect.localScale = Vector3.one * 0.82f;
        if (AudioManager.Instance != null) AudioManager.Instance.PlayEventPopup();
    }

    void Update()
    {
        if (!showing || windowRect == null) return;
        animT = Mathf.Min(1f, animT + Time.unscaledDeltaTime * 5.5f);
        float ease = 1f - Mathf.Pow(1f - animT, 3f);
        windowRect.localScale = Vector3.Lerp(Vector3.one * 0.82f, Vector3.one, ease);
    }

    void OnContinue()
    {
        if (queue.Count > 0) ShowNext();
        else Close();
    }

    void Close()
    {
        showing = false;
        if (panelRoot != null) panelRoot.SetActive(false);
        if (mgr != null && mgr.State == GameState.Playing && mgr.Speed == GameSpeed.Pause)
            mgr.SetSpeed(prevSpeed);
    }
}

