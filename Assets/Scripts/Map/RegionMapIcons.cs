using System.Collections.Generic;
using UnityEngine;

/// <summary>Pines dinámicos sobre cada departamento (mina, petróleo, clúster IA, aeropuerto, firewall y radar ECN).</summary>
[RequireComponent(typeof(RegionView))]
public class RegionMapIcons : MonoBehaviour
{
    public IconRegistry iconRegistry;
    [SerializeField] float pinWorldSize = 0.28f;
    [SerializeField] float pinSpacing = 0.30f;

    RegionView view;
    QuipuSimulationManager mgr;
    Transform container;

    class Pin
    {
        public SpriteRenderer sr;
        public float baseScale;
        public string kind; // "mine", "oil", "ai", "airport", "firewall", "radar"
    }

    readonly List<Pin> pins = new List<Pin>();
    float ecnPlaneAlertTimer;
    int lastVisibleMask = -1;

    void Start()
    {
        view = GetComponent<RegionView>();
        mgr = QuipuSimulationManager.Instance;
        if (iconRegistry == null || view == null || view.data == null) return;

        var col = GetComponent<Collider2D>();
        Vector3 worldCenter = col != null ? col.bounds.center : transform.position;

        var go = new GameObject("MapIcons");
        go.transform.SetParent(transform, false);
        // Contrarrestar la escala del departamento para que todos los pines tengan tamaño uniforme en mundo
        Vector3 ls = transform.lossyScale;
        go.transform.position = new Vector3(worldCenter.x, worldCenter.y, -0.25f);
        go.transform.localScale = new Vector3(
            1f / Mathf.Max(0.001f, ls.x),
            1f / Mathf.Max(0.001f, ls.y),
            1f);
        container = go.transform;

        var d = view.data;
        if (d.hasMine) AddPin("mine", iconRegistry.mineIcon, 5);
        if (d.hasOil) AddPin("oil", iconRegistry.oilIcon, 5);
        if (d.hasAICluster) AddPin("ai", iconRegistry.aiClusterIcon, 5);
        if (d.hasAirport) AddPin("airport", iconRegistry.airportIcon, 5);
        AddPin("firewall", iconRegistry.firewallIcon, 6, false);
        AddPin("radar", iconRegistry.ecnRadarIcon, 6, false);

        if (mgr != null) mgr.OnECNPlaneIncoming += HandlePlaneIncoming;
        LayoutPins();
    }

    void OnDestroy()
    {
        if (mgr != null) mgr.OnECNPlaneIncoming -= HandlePlaneIncoming;
    }

    void HandlePlaneIncoming(string regionId, bool blocked)
    {
        if (!blocked && view != null && regionId == view.regionId)
            ecnPlaneAlertTimer = 11f;
    }

    void AddPin(string kind, Sprite sprite, int order, bool active = true)
    {
        if (sprite == null) return;
        var go = new GameObject("Pin_" + kind);
        go.transform.SetParent(container, false);
        var sr = go.AddComponent<SpriteRenderer>();
        sr.sprite = sprite;
        sr.sortingOrder = order;
        float w = Mathf.Max(0.01f, sprite.bounds.size.x);
        float scale = pinWorldSize / w;
        go.transform.localScale = Vector3.one * scale;
        go.SetActive(active);
        pins.Add(new Pin { sr = sr, baseScale = scale, kind = kind });
    }

    void Update()
    {
        if (pins.Count == 0 || view == null || view.data == null) return;
        if (mgr == null) mgr = QuipuSimulationManager.Instance;
        if (mgr == null) return;

        if (ecnPlaneAlertTimer > 0f && mgr.Speed != GameSpeed.Pause)
            ecnPlaneAlertTimer = Mathf.Max(0f, ecnPlaneAlertTimer - Time.deltaTime);

        var st = mgr.GetRegionState(view.regionId);
        bool neutralized = st != null && st.dismantledPercent >= 80f;
        bool blockaded = st != null && st.airportBlockaded;
        bool firewall = st != null && st.isFirewallActive;
        bool radarActive = st != null && (
            st.bonoActiveTimer > 0f ||
            (mgr.ecnInterventionPercent >= 25f && view.data.hasAICluster && st.isReached) ||
            ecnPlaneAlertTimer > 0f
        );

        int mask = 0;
        float pulse = 0.5f + 0.5f * Mathf.Sin(Time.time * 6f);

        for (int i = 0; i < pins.Count; i++)
        {
            var p = pins[i];
            bool show = true;
            Color col = new Color(1f, 1f, 1f, 0.92f);
            float mult = 1f;

            switch (p.kind)
            {
                case "mine":
                case "oil":
                case "ai":
                    if (neutralized)
                    {
                        col = new Color(0.35f, 1f, 0.55f, 0.72f);
                        mult = 0.85f;
                    }
                    break;
                case "airport":
                    if (blockaded)
                    {
                        col = new Color(0.25f, 1f, 0.55f, 1f);
                        mult = 1.05f;
                    }
                    break;
                case "firewall":
                    show = firewall;
                    if (show) col = Color.Lerp(new Color(0.35f, 0.85f, 1f, 0.95f), Color.white, pulse * 0.4f);
                    break;
                case "radar":
                    show = radarActive;
                    if (show)
                    {
                        col = Color.Lerp(new Color(1f, 0.22f, 0.22f, 0.85f), new Color(1f, 0.75f, 0.75f, 1f), pulse);
                        mult = 1f + 0.14f * pulse;
                    }
                    break;
            }

            if (p.sr.gameObject.activeSelf != show) p.sr.gameObject.SetActive(show);
            if (show)
            {
                mask |= (1 << i);
                p.sr.color = col;
                p.sr.transform.localScale = Vector3.one * (p.baseScale * mult);
            }
        }

        if (mask != lastVisibleMask)
        {
            lastVisibleMask = mask;
            LayoutPins();
        }
    }

    void LayoutPins()
    {
        var active = new List<Pin>();
        foreach (var p in pins) if (p.sr.gameObject.activeSelf) active.Add(p);
        int count = active.Count;
        if (count == 0) return;

        float startX = -(count - 1) * pinSpacing * 0.5f;
        for (int i = 0; i < count; i++)
            active[i].sr.transform.localPosition = new Vector3(startX + i * pinSpacing, 0f, 0f);
    }
}

