using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

/// <summary>HUD principal: ticker de noticias, fecha, velocidad, puntos de código, panel de región y barras globales.</summary>
public class GameHUD : MonoBehaviour
{
    public UISpriteSet sprites;
    public IconRegistry icons;

    [Header("Barra superior")]
    public Text newsText;
    public RectTransform newsViewport;
    public Text dateText;
    public Button[] speedButtons = new Button[4];
    public Image[] speedBackings = new Image[4];
    public Button muteButton;
    public Image muteIcon;
    public Sprite soundOnSprite;
    public Sprite soundOffSprite;

    [Header("Barra inferior - Evolución")]
    public Button evolveButton;
    public Text codePointsText;
    public Image badge;
    public Text badgeText;

    [Header("Panel de departamento")]
    public GameObject regionContent;
    public Text noSelectionText;
    public Text regionNameText;
    public Text regionBiomeText;
    public UIBar awarenessBar;
    public UIBar infraBar;
    public GameObject[] flagGroups = new GameObject[6]; // mina, petróleo, clúster IA, aeropuerto, firewall, bono
    public Text bonoText;

    [Header("Barras globales")]
    public UIBar recoveredBar;
    public UIBar ecnBar;
    public Text ecnLabel;
    public Image ecnPanelImage;

    [Header("Refs")]
    public EvolutionTreeUI tree;

    static readonly string[] Months = { "ENE", "FEB", "MAR", "ABR", "MAY", "JUN", "JUL", "AGO", "SET", "OCT", "NOV", "DIC" };

    QuipuSimulationManager mgr;
    string selectedId;
    readonly Queue<string> newsQueue = new Queue<string>();
    float tickerX, tickerAge;
    bool tickerStarted;
    Color ecnPanelBase;

    void Start()
    {
        mgr = QuipuSimulationManager.Instance;
        RegionView.ClearSelection();
        if (ecnPanelImage != null) ecnPanelBase = ecnPanelImage.color;

        for (int i = 0; i < speedButtons.Length; i++)
        {
            if (speedButtons[i] == null) continue;
            int s = i;
            speedButtons[i].onClick.AddListener(() => { if (mgr != null && (tree == null || !tree.IsOpen)) mgr.SetSpeed((GameSpeed)s); });
        }
        if (evolveButton != null) evolveButton.onClick.AddListener(() => { if (tree != null) tree.Open(); });
        if (muteButton != null) muteButton.onClick.AddListener(() => { if (AudioManager.Instance != null) AudioManager.Instance.ToggleMute(); });
        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.OnMuteChanged += UpdateMuteVisual;
            UpdateMuteVisual(AudioManager.Instance.IsMuted);
        }

        RegionView.OnRegionSelected += HandleSelected;
        if (mgr != null)
        {
            mgr.OnNewsHeadline += EnqueueNews;
            mgr.OnRegionFirstReached += HandleFirstReached;
        }
        if (newsText != null) { newsText.horizontalOverflow = HorizontalWrapMode.Overflow; newsText.text = "QUIPU-0 aguarda el impacto del meteorito..."; }
    }

    void OnDestroy()
    {
        RegionView.OnRegionSelected -= HandleSelected;
        if (AudioManager.Instance != null) AudioManager.Instance.OnMuteChanged -= UpdateMuteVisual;
        if (mgr != null)
        {
            mgr.OnNewsHeadline -= EnqueueNews;
            mgr.OnRegionFirstReached -= HandleFirstReached;
        }
    }

    void UpdateMuteVisual(bool muted)
    {
        if (muteIcon != null)
        {
            if (muted && soundOffSprite != null) muteIcon.sprite = soundOffSprite;
            else if (!muted && soundOnSprite != null) muteIcon.sprite = soundOnSprite;
            muteIcon.color = muted ? new Color(1f, 0.45f, 0.45f, 1f) : Color.white;
        }
    }

    void HandleSelected(RegionData d) { if (d != null) selectedId = d.regionId; }
    void HandleFirstReached(string id) { if (string.IsNullOrEmpty(selectedId)) selectedId = id; }

    void EnqueueNews(string h)
    {
        newsQueue.Enqueue(h);
        while (newsQueue.Count > 5) newsQueue.Dequeue();
    }

    void Update()
    {
        if (mgr == null) { mgr = QuipuSimulationManager.Instance; if (mgr == null) return; }
        UpdateTicker();
        UpdateTopBar();
        UpdateEvolveButton();
        UpdateRegionPanel();
        UpdateGlobalBars();
    }

    void UpdateTicker()
    {
        if (newsText == null || newsViewport == null) return;
        float vw = newsViewport.rect.width;
        var rt = newsText.rectTransform;
        float tw = newsText.preferredWidth;

        if (!tickerStarted) { tickerX = 24f; tickerAge = 0f; tickerStarted = true; }
        tickerAge += Time.unscaledDeltaTime;
        if (tickerAge > 1.0f) tickerX -= 140f * Time.unscaledDeltaTime;

        bool finished = tickerX < -tw - 20f;
        if (finished || (newsQueue.Count > 0 && tickerAge > 6f))
        {
            string next = newsQueue.Count > 0 ? newsQueue.Dequeue() : NewsHeadlines.Get(NewsTrigger.Ambient);
            newsText.text = "◆  " + next;
            tw = newsText.preferredWidth;
            tickerX = 24f; tickerAge = 0f;
        }
        rt.sizeDelta = new Vector2(tw + 20f, rt.sizeDelta.y);
        rt.anchoredPosition = new Vector2(tickerX, 0f);
    }

    void UpdateTopBar()
    {
        if (dateText != null)
        {
            var d = mgr.CurrentDate;
            dateText.text = $"{d.Day:00} {Months[d.Month - 1]} {d.Year}";
        }
        for (int i = 0; i < speedBackings.Length; i++)
        {
            if (speedBackings[i] == null) continue;
            bool on = (int)mgr.Speed == i;
            speedBackings[i].color = on
                ? (i == 0 ? new Color(0.95f, 0.68f, 0.22f, 1f) : new Color(0.32f, 0.95f, 0.52f, 1f))
                : new Color(0.16f, 0.30f, 0.22f, 0.95f);
        }
    }

    void UpdateEvolveButton()
    {
        if (codePointsText != null)
            codePointsText.text = $"<color=#A8E6CF><size=13>CÓDIGO DISPONIBLE</size></color>\n<size=26><b>{mgr.codePoints} PC</b></size>";
        bool can = mgr.HasAffordableUpgrade();
        if (badge != null)
        {
            badge.gameObject.SetActive(can);
            if (can)
            {
                float a = 0.55f + 0.45f * Mathf.Sin(Time.unscaledTime * 8f);
                badge.color = new Color(1f, 1f, 1f, a);
                if (badgeText != null) badgeText.color = new Color(1f, 1f, 1f, a);
            }
        }
    }

    void UpdateRegionPanel()
    {
        var st = mgr.GetRegionState(selectedId);
        bool has = st != null;
        if (regionContent != null) regionContent.SetActive(has);
        if (noSelectionText != null) noSelectionText.gameObject.SetActive(!has);
        if (!has) return;

        var d = st.data;
        if (regionNameText != null) regionNameText.text = d.displayName.ToUpperInvariant();
        if (regionBiomeText != null)
            regionBiomeText.text = $"{d.biome.ToString().ToUpperInvariant()}  ·  {(d.population / 1000000f):0.0}M hab  ·  Red {(int)(d.digitalConnectivity * 100)}%";
        if (awarenessBar != null) awarenessBar.Set(st.awarenessPercent);
        if (infraBar != null) infraBar.Set(st.dismantledPercent);

        SetFlag(0, d.hasMine);
        SetFlag(1, d.hasOil);
        SetFlag(2, d.hasAICluster);
        SetFlag(3, d.hasAirport);
        SetFlag(4, st.isFirewallActive);
        bool bono = st.bonoActiveTimer > 0f;
        SetFlag(5, bono);
        if (bono && bonoText != null) bonoText.text = $"GREENW. {Mathf.CeilToInt(st.bonoActiveTimer)}d";
    }

    void SetFlag(int i, bool on)
    {
        if (i < flagGroups.Length && flagGroups[i] != null && flagGroups[i].activeSelf != on) flagGroups[i].SetActive(on);
    }

    void UpdateGlobalBars()
    {
        if (recoveredBar != null) recoveredBar.Set(mgr.globalRecoveryPercent);
        if (ecnBar != null) ecnBar.Set(mgr.ecnInterventionPercent);
        bool alert = mgr.ecnInterventionPercent >= 50f;
        if (ecnLabel != null)
        {
            ecnLabel.text = alert ? "¡ALERTA! CONTENCIÓN INDUSTRIAL" : "CONTENCIÓN INDUSTRIAL";
            ecnLabel.color = alert ? Color.Lerp(new Color(1f, 0.25f, 0.2f), Color.white, 0.5f + 0.5f * Mathf.Sin(Time.unscaledTime * 8f)) : new Color(1f, 0.6f, 0.55f);
        }
        if (ecnPanelImage != null)
        {
            ecnPanelImage.color = alert
                ? Color.Lerp(ecnPanelBase, new Color(0.65f, 0.05f, 0.05f, 1f), 0.5f + 0.5f * Mathf.Sin(Time.unscaledTime * 6f))
                : ecnPanelBase;
        }
    }
}

