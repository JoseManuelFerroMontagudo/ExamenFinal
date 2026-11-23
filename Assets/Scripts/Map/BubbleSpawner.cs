using System.Collections.Generic;
using UnityEngine;

/// <summary>Escucha los eventos de la simulación y crea burbujas sobre el RegionView correspondiente.</summary>
public class BubbleSpawner : MonoBehaviour
{
    [SerializeField] IconRegistry iconRegistry;
    [SerializeField] MapBubble bubblePrefab;
    [SerializeField] float spreadLifetime = 12f;
    [SerializeField] float milestoneLifetime = 14f;
    [SerializeField] float bonoLifetime = 10f;
    [SerializeField] float ecnLifetime = 10f;
    [SerializeField] float bubbleWorldSize = 0.75f;

    readonly Dictionary<string, RegionView> views = new Dictionary<string, RegionView>();
    readonly Dictionary<string, List<MapBubble>> active = new Dictionary<string, List<MapBubble>>();
    QuipuSimulationManager mgr;

    void Start()
    {
        foreach (var v in FindObjectsByType<RegionView>()) views[v.regionId] = v;
        mgr = QuipuSimulationManager.Instance;
        if (mgr == null) { Debug.LogError("[BubbleSpawner] Sin QuipuSimulationManager."); return; }
        mgr.OnRegionFirstReached += HandleFirstReached;
        mgr.OnMilestoneReached += HandleMilestone;
        mgr.OnBonoAttempt += HandleBono;
        mgr.OnECNPlaneIncoming += HandlePlane;
    }

    void OnDestroy()
    {
        if (mgr == null) return;
        mgr.OnRegionFirstReached -= HandleFirstReached;
        mgr.OnMilestoneReached -= HandleMilestone;
        mgr.OnBonoAttempt -= HandleBono;
        mgr.OnECNPlaneIncoming -= HandlePlane;
    }

    void HandleFirstReached(string id) => Spawn(BubbleType.Spread, id, spreadLifetime);

    void HandleMilestone(string id, MilestoneType m)
    {
        if (string.IsNullOrEmpty(id)) return;
        if (m == MilestoneType.RiverSpores || m == MilestoneType.InfrastructureDismantled)
            Spawn(BubbleType.Milestone, id, milestoneLifetime);
    }

    void HandleBono(string id, bool applied) { if (applied) Spawn(BubbleType.BonoSINI, id, bonoLifetime); }

    void HandlePlane(string id, bool blocked) { if (!blocked) Spawn(BubbleType.ECNPlane, id, ecnLifetime); }

    void Spawn(BubbleType type, string regionId, float life)
    {
        if (bubblePrefab == null || !views.TryGetValue(regionId, out var view)) return;
        if (!active.TryGetValue(regionId, out var list)) active[regionId] = list = new List<MapBubble>();
        list.RemoveAll(b => b == null);

        Vector3 pos = view.GetComponent<Collider2D>().bounds.center;
        int n = list.Count;
        if (n > 0)
        {
            float ang = n * 110f * Mathf.Deg2Rad;
            pos += new Vector3(Mathf.Cos(ang), Mathf.Sin(ang), 0f) * (0.3f + 0.1f * (n / 4));
        }

        var b = Instantiate(bubblePrefab);
        b.Init(type, regionId, iconRegistry != null ? iconRegistry.GetBubbleSprite(type) : null, pos, life, bubbleWorldSize);
        list.Add(b);
    }
}
