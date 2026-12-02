using System.Collections.Generic;
using System.Linq;
using UnityEngine;

/// <summary>Escucha los eventos de la simulación y crea burbujas sobre el RegionView correspondiente.</summary>
public class BubbleSpawner : MonoBehaviour
{
    [SerializeField] IconRegistry iconRegistry;
    [SerializeField] MapBubble bubblePrefab;
    [SerializeField] float spreadLifetime = 12f;
    [SerializeField] float milestoneLifetime = 14f;
    [SerializeField] float mutationLifetime = 12f;
    [SerializeField] float bonoLifetime = 10f;
    [SerializeField] float ecnLifetime = 10f;
    [SerializeField] float bubbleWorldSize = 0.85f;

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
        mgr.OnPassiveMutation += HandleMutation;
    }

    void OnDestroy()
    {
        if (mgr == null) return;
        mgr.OnRegionFirstReached -= HandleFirstReached;
        mgr.OnMilestoneReached -= HandleMilestone;
        mgr.OnBonoAttempt -= HandleBono;
        mgr.OnECNPlaneIncoming -= HandlePlane;
        mgr.OnPassiveMutation -= HandleMutation;
    }

    void HandleFirstReached(string id) => Spawn(BubbleType.Spread, id, spreadLifetime);

    void HandleMilestone(string id, MilestoneType m)
    {
        if (string.IsNullOrEmpty(id)) return;
        if (m == MilestoneType.RiverSpores) Spawn(BubbleType.RiverMilestone, id, milestoneLifetime);
        else if (m == MilestoneType.InfrastructureDismantled) Spawn(BubbleType.InfraMilestone, id, milestoneLifetime);
    }

    void HandleMutation(string _)
    {
        if (mgr == null) return;
        var reached = mgr.RegionStates.Values.Where(s => s.isReached).ToList();
        if (reached.Count > 0)
            Spawn(BubbleType.Mutation, reached[Random.Range(0, reached.Count)].regionId, mutationLifetime);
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
            pos += new Vector3(Mathf.Cos(ang), Mathf.Sin(ang), 0f) * (0.35f + 0.12f * (n / 4));
        }

        var b = Instantiate(bubblePrefab);
        b.Init(type, regionId, iconRegistry, pos, life, bubbleWorldSize);
        list.Add(b);
        if (AudioManager.Instance != null) AudioManager.Instance.PlayBubbleSpawn();
    }
}
