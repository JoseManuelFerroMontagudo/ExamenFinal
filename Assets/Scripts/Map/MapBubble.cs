using UnityEngine;

public enum BubbleType { Spread, Milestone, BonoSINI, ECNPlane }

/// <summary>Burbuja interactiva sobre una región. Clic = recompensa; expirar = penalización (Bono / Avión ECN).</summary>
[RequireComponent(typeof(SpriteRenderer), typeof(CircleCollider2D))]
public class MapBubble : MonoBehaviour
{
    public BubbleType type;
    public string regionId;
    [SerializeField] float lifetime = 12f;
    [SerializeField] float worldSize = 0.75f;

    SpriteRenderer sr;
    CircleCollider2D col;
    float age, baseScale, phase;
    Vector3 basePos;
    bool hovered, done;

    public void Init(BubbleType t, string region, Sprite sprite, Vector3 position, float life, float size)
    {
        type = t; regionId = region; lifetime = life; worldSize = size;
        sr = GetComponent<SpriteRenderer>();
        col = GetComponent<CircleCollider2D>();
        sr.sprite = sprite;
        sr.sortingOrder = 10;
        transform.position = basePos = new Vector3(position.x, position.y, -0.5f);
        float w = sprite != null ? sprite.bounds.size.x : 1f;
        baseScale = size / Mathf.Max(0.01f, w);
        transform.localScale = Vector3.one * baseScale;
        col.radius = sprite != null ? sprite.bounds.extents.x : 0.5f;
        col.isTrigger = true;
        phase = Random.value * 6.28f;
    }

    public void SetHover(bool h) => hovered = h;

    void Update()
    {
        var mgr = QuipuSimulationManager.Instance;
        if (mgr == null || done) return;
        if (mgr.State == GameState.Victory || mgr.State == GameState.Defeat) { Destroy(gameObject); return; }
        if (mgr.State != GameState.Playing) return;

        if (mgr.Speed != GameSpeed.Pause) age += Time.deltaTime;
        float remain = Mathf.Clamp01(1f - age / lifetime);

        float pulse = 1f + 0.08f * Mathf.Sin(Time.time * 3f + phase);
        transform.localScale = Vector3.one * baseScale * pulse * (hovered ? 1.15f : 1f);
        transform.position = basePos + Vector3.up * (0.05f * Mathf.Sin(Time.time * 2f + phase));

        float a = 1f;
        if (remain < 0.3f) a *= Mathf.Lerp(0.25f, 1f, remain / 0.3f) * (0.7f + 0.3f * Mathf.Sin(age * 14f));
        if (type == BubbleType.ECNPlane) a *= 0.65f + 0.35f * Mathf.Sin(Time.time * 9f);
        sr.color = new Color(1f, 1f, 1f, a);

        if (age >= lifetime) Expire(mgr);
    }

    Vector3 FeedbackPos => transform.position + Vector3.up * 0.35f;

    public void Click()
    {
        var mgr = QuipuSimulationManager.Instance;
        if (mgr == null || done || mgr.State != GameState.Playing) return;
        done = true;
        var st = mgr.GetRegionState(regionId);
        string name = st != null ? st.data.displayName : regionId;

        switch (type)
        {
            case BubbleType.Spread:
                mgr.AddCodePoints(4);
                FloatingFeedbackText.Spawn(FeedbackPos, "+4 CÓDIGO", new Color(0.5f, 1f, 0.3f));
                break;
            case BubbleType.Milestone:
                mgr.AddCodePoints(8);
                FloatingFeedbackText.Spawn(FeedbackPos, "+8 CÓDIGO", new Color(1f, 0.85f, 0.25f));
                break;
            case BubbleType.BonoSINI:
                mgr.AddEcnIntervention(-3f);
                mgr.CancelBono(regionId);
                FloatingFeedbackText.Spawn(FeedbackPos, "-3% ECN", new Color(0.4f, 0.85f, 1f));
                mgr.PostHeadline($"Pobladores de {name} rompen el Bono Progreso y lo regalan");
                break;
            case BubbleType.ECNPlane:
                if (st != null && st.awarenessPercent >= 75f)
                {
                    mgr.TryBlockadeAirport(regionId);
                    mgr.AddEcnIntervention(-4f);
                    FloatingFeedbackText.Spawn(FeedbackPos, "¡PISTA BLOQUEADA!", new Color(1f, 0.4f, 0.35f));
                }
                else
                {
                    mgr.AddEcnIntervention(-1f);
                    FloatingFeedbackText.Spawn(FeedbackPos, "-1% ECN", new Color(1f, 0.6f, 0.4f));
                    mgr.PostHeadline($"{name}: falta apoyo popular para bloquear la pista de aterrizaje");
                }
                break;
        }
        Destroy(gameObject);
    }

    void Expire(QuipuSimulationManager mgr)
    {
        done = true;
        var st = mgr.GetRegionState(regionId);
        string name = st != null ? st.data.displayName : regionId;
        switch (type)
        {
            case BubbleType.BonoSINI:
                mgr.BrakeAwareness(regionId, 4f);
                mgr.AddEcnIntervention(1.5f);
                FloatingFeedbackText.Spawn(FeedbackPos, "+1.5% ECN", new Color(0.9f, 0.4f, 0.4f));
                break;
            case BubbleType.ECNPlane:
                mgr.ResolveEcnLanding(regionId);
                FloatingFeedbackText.Spawn(FeedbackPos, "¡ECN ATERRIZAN! +5%", new Color(1f, 0.25f, 0.25f));
                break;
        }
        Destroy(gameObject);
    }
}

