using UnityEngine;

public enum BubbleType { Spread, RiverMilestone, InfraMilestone, Mutation, BonoSINI, ECNPlane }

/// <summary>Burbuja interactiva con estados visuales (normal, hover con halo, alerta <3.5s) y estallido de 3 frames al clic.</summary>
[RequireComponent(typeof(SpriteRenderer), typeof(CircleCollider2D))]
public class MapBubble : MonoBehaviour
{
    public BubbleType type;
    public string regionId;
    [SerializeField] float lifetime = 12f;
    [SerializeField] float worldSize = 0.85f;
    [SerializeField] float urgentThreshold = 3.5f;

    SpriteRenderer sr;
    SpriteRenderer overlaySr;
    CircleCollider2D col;
    IconRegistry registry;
    Sprite typeSprite;

    float age, baseScale, phase;
    Vector3 basePos;
    bool hovered, done, popping, urgentSoundPlayed;
    float popTimer;

    public void Init(BubbleType t, string region, IconRegistry reg, Vector3 position, float life, float size)
    {
        type = t; regionId = region; registry = reg; lifetime = life; worldSize = size;
        typeSprite = reg != null ? reg.GetBubbleSprite(t) : null;
        sr = GetComponent<SpriteRenderer>();
        col = GetComponent<CircleCollider2D>();
        sr.sprite = typeSprite;
        sr.sortingOrder = 11;
        transform.position = basePos = new Vector3(position.x, position.y, -0.5f);

        float w = typeSprite != null ? typeSprite.bounds.size.x : 1f;
        baseScale = size / Mathf.Max(0.01f, w);
        transform.localScale = Vector3.one * baseScale;
        col.radius = typeSprite != null ? typeSprite.bounds.extents.x * 0.9f : 0.45f;
        col.isTrigger = true;
        phase = Random.value * 6.28f;

        // Capa de estado detrás/encima (halo hover o alerta urgente)
        var ov = new GameObject("StateOverlay");
        ov.transform.SetParent(transform, false);
        ov.transform.localScale = Vector3.one * 1.12f;
        overlaySr = ov.AddComponent<SpriteRenderer>();
        overlaySr.sortingOrder = 10;
        overlaySr.enabled = false;
    }

    public void SetHover(bool h) => hovered = h;

    void Update()
    {
        var mgr = QuipuSimulationManager.Instance;
        if (mgr == null) return;
        if (mgr.State == GameState.Victory || mgr.State == GameState.Defeat) { Destroy(gameObject); return; }

        if (popping)
        {
            UpdatePopAnimation();
            return;
        }
        if (done || mgr.State != GameState.Playing) return;

        if (mgr.Speed != GameSpeed.Pause) age += Time.deltaTime;
        float remainSec = Mathf.Max(0f, lifetime - age);
        bool urgent = remainSec <= urgentThreshold;

        if (urgent && !urgentSoundPlayed && (type == BubbleType.ECNPlane || type == BubbleType.BonoSINI))
        {
            urgentSoundPlayed = true;
            if (AudioManager.Instance != null) AudioManager.Instance.PlayBubbleUrgent();
        }

        float pulseFreq = urgent ? 9f : 3f;
        float pulseAmp = urgent ? 0.12f : 0.08f;
        float pulse = 1f + pulseAmp * Mathf.Sin(Time.time * pulseFreq + phase);
        transform.localScale = Vector3.one * baseScale * pulse * (hovered ? 1.15f : 1f);
        transform.position = basePos + Vector3.up * (0.05f * Mathf.Sin(Time.time * 2.2f + phase));

        // Estado visual con Bubbles_States (Burbujas2)
        if (overlaySr != null && registry != null)
        {
            if (urgent && registry.stateUrgent != null)
            {
                overlaySr.enabled = true;
                overlaySr.sortingOrder = 12;
                overlaySr.sprite = registry.stateUrgent;
                overlaySr.color = new Color(1f, 1f, 1f, 0.55f + 0.45f * Mathf.Sin(Time.time * 12f));
            }
            else if (hovered && registry.stateHover != null)
            {
                overlaySr.enabled = true;
                overlaySr.sortingOrder = 10;
                overlaySr.sprite = registry.stateHover;
                overlaySr.color = new Color(1f, 1f, 1f, 0.9f);
            }
            else
            {
                overlaySr.enabled = false;
            }
        }

        float a = 1f;
        if (remainSec < 2.2f) a *= Mathf.Lerp(0.35f, 1f, remainSec / 2.2f);
        if (type == BubbleType.ECNPlane) a *= 0.72f + 0.28f * Mathf.Sin(Time.time * 10f);
        sr.color = new Color(1f, 1f, 1f, a);

        if (age >= lifetime) Expire(mgr);
    }

    void UpdatePopAnimation()
    {
        popTimer += Time.unscaledDeltaTime;
        const float duration = 0.24f;
        float t = popTimer / duration;

        if (overlaySr != null) overlaySr.enabled = false;
        if (registry != null)
        {
            if (t < 0.33f && registry.popFrame1 != null) sr.sprite = registry.popFrame1;
            else if (t < 0.66f && registry.popFrame2 != null) sr.sprite = registry.popFrame2;
            else if (registry.popFrame3 != null) sr.sprite = registry.popFrame3;
        }
        transform.localScale = Vector3.one * baseScale * Mathf.Lerp(1.1f, 1.45f, t);
        sr.color = new Color(1f, 1f, 1f, Mathf.Lerp(1f, 0f, Mathf.Clamp01((t - 0.5f) * 2f)));

        if (popTimer >= duration) Destroy(gameObject);
    }

    Vector3 FeedbackPos => transform.position + Vector3.up * 0.38f;

    public void Click()
    {
        var mgr = QuipuSimulationManager.Instance;
        if (mgr == null || done || mgr.State != GameState.Playing) return;
        done = true;
        popping = true;
        popTimer = 0f;
        if (col != null) col.enabled = false;
        var st = mgr.GetRegionState(regionId);
        if (AudioManager.Instance != null)
        {
            if (type == BubbleType.ECNPlane && st != null && st.awarenessPercent >= 75f)
                AudioManager.Instance.PlayECNBlocked();
            else
                AudioManager.Instance.PlayBubble(type);
        }
        string name = st != null ? st.data.displayName : regionId;

        switch (type)
        {
            case BubbleType.Spread:
                mgr.AddCodePoints(4);
                FloatingFeedbackText.Spawn(FeedbackPos, "+4 CÓDIGO", new Color(0.45f, 1f, 0.35f));
                break;
            case BubbleType.RiverMilestone:
                mgr.AddCodePoints(8);
                FloatingFeedbackText.Spawn(FeedbackPos, "+8 CÓDIGO (CUENCA)", new Color(0.3f, 0.95f, 0.9f));
                break;
            case BubbleType.InfraMilestone:
                mgr.AddCodePoints(8);
                FloatingFeedbackText.Spawn(FeedbackPos, "+8 CÓDIGO (HITO)", new Color(1f, 0.85f, 0.25f));
                break;
            case BubbleType.Mutation:
                mgr.AddCodePoints(6);
                FloatingFeedbackText.Spawn(FeedbackPos, "+6 CÓDIGO (ADN)", new Color(0.65f, 1f, 0.25f));
                break;
            case BubbleType.BonoSINI:
                mgr.AddEcnIntervention(-3f);
                mgr.CancelBono(regionId);
                FloatingFeedbackText.Spawn(FeedbackPos, "-3% CONTENCIÓN", new Color(0.4f, 0.85f, 1f));
                mgr.PostHeadline($"Comunidades de {name} rechazan el greenwashing y protegen su cuenca");
                break;
            case BubbleType.ECNPlane:
                if (st != null && st.awarenessPercent >= 75f)
                {
                    mgr.TryBlockadeAirport(regionId);
                    mgr.AddEcnIntervention(-4f);
                    FloatingFeedbackText.Spawn(FeedbackPos, "¡PISTA INHABILITADA!", new Color(1f, 0.4f, 0.35f));
                }
                else
                {
                    mgr.AddEcnIntervention(-1f);
                    FloatingFeedbackText.Spawn(FeedbackPos, "-1% CONTENCIÓN", new Color(1f, 0.6f, 0.4f));
                    mgr.PostHeadline($"{name}: falta conciencia local para inhabilitar la pista logística");
                }
                break;
        }
    }

    void Expire(QuipuSimulationManager mgr)
    {
        done = true;
        switch (type)
        {
            case BubbleType.BonoSINI:
                mgr.BrakeAwareness(regionId, 4f);
                mgr.AddEcnIntervention(1.5f);
                FloatingFeedbackText.Spawn(FeedbackPos, "+1.5% CONTENCIÓN", new Color(0.9f, 0.4f, 0.4f));
                break;
            case BubbleType.ECNPlane:
                mgr.ResolveEcnLanding(regionId);
                FloatingFeedbackText.Spawn(FeedbackPos, "¡CONSORCIO ATERRIZA! +5%", new Color(1f, 0.25f, 0.25f));
                break;
        }
        Destroy(gameObject);
    }
}
