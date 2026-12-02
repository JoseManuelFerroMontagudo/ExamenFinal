using System;
using UnityEngine;

/// <summary>Vista de un departamento: colorea el sprite según RegionRuntimeState y recibe hover/click
/// (el input lo despacha MapInteractionController, compatible con el nuevo Input System).</summary>
[RequireComponent(typeof(SpriteRenderer), typeof(PolygonCollider2D))]
public class RegionView : MonoBehaviour
{
    /// <summary>Se dispara cuando el jugador selecciona una región durante la partida (panel inferior).</summary>
    public static event Action<RegionData> OnRegionSelected;
    public static RegionView Selected { get; private set; }
    public static RegionView Hovered { get; private set; }

    public string regionId;
    public RegionData data;

    [Header("Colores")]
    [SerializeField] Color unreachedColor = new Color(0.92f, 0.95f, 1f, 0f);   // invisible hasta hover/alcance
    [SerializeField] Color awareColor = new Color(0.55f, 1f, 0.15f, 0.55f);       // verde neón / lima
    [SerializeField] Color dismantledColor = new Color(0.15f, 0.95f, 0.55f, 0.70f); // esmeralda
    [SerializeField] Color goldColor = new Color(1f, 0.88f, 0.4f, 0.70f);
    [SerializeField] Color firewallColor = new Color(0.05f, 0.55f, 0.95f, 0.65f);
    [SerializeField] Color bonoColor = new Color(1f, 0.65f, 0.15f, 0.65f);
    [SerializeField] float colorSmoothing = 8f;

    SpriteRenderer sr;
    Color current;
    bool hovered;

    public bool IsHovered => hovered;

    public void Initialize(RegionData regionData)
    {
        data = regionData;
        regionId = regionData.regionId;
    }

    void Awake()
    {
        sr = GetComponent<SpriteRenderer>();
        current = unreachedColor;
        sr.color = current;
    }

    void Update()
    {
        Color target = ComputeTargetColor();
        float k = 1f - Mathf.Exp(-colorSmoothing * Time.unscaledDeltaTime);
        current = Color.Lerp(current, target, k);
        sr.color = current;
    }

    Color ComputeTargetColor()
    {
        var mgr = QuipuSimulationManager.Instance;
        var st = mgr != null ? mgr.GetRegionState(regionId) : null;
        Color c = unreachedColor;

        if (st != null && st.isReached)
        {
            float aw = Mathf.Clamp01(st.awarenessPercent / 100f);
            c = Color.Lerp(unreachedColor, awareColor, Mathf.Max(0.25f, aw));
            float dis = Mathf.Clamp01(st.dismantledPercent / 100f);
            if (dis > 0f)
            {
                Color top = dismantledColor;
                if (dis >= 0.999f) top = Color.Lerp(dismantledColor, goldColor, 0.5f + 0.5f * Mathf.Sin(Time.time * 2f));
                c = Color.Lerp(c, top, dis);
            }
            if (st.isFirewallActive)
                c = Color.Lerp(c, firewallColor, 0.40f + 0.25f * Mathf.Sin(Time.time * 4f));
            if (st.bonoActiveTimer > 0f)
                c = Color.Lerp(c, bonoColor, 0.30f + 0.20f * Mathf.Sin(Time.time * 3f + 1f));
        }

        if (hovered)
        {
            c.r = Mathf.Min(1f, c.r + 0.12f); c.g = Mathf.Min(1f, c.g + 0.12f); c.b = Mathf.Min(1f, c.b + 0.12f);
            c.a = Mathf.Min(1f, c.a + 0.35f);
        }
        if (Selected == this) c.a = Mathf.Min(1f, c.a + 0.12f);
        return c;
    }

    public void SetHover(bool value)
    {
        if (value && !hovered && AudioManager.Instance != null) AudioManager.Instance.PlayHover();
        hovered = value;
        if (value) Hovered = this;
        else if (Hovered == this) Hovered = null;
    }

    public void Click()
    {
        var mgr = QuipuSimulationManager.Instance;
        if (mgr == null) return;

        if (mgr.State == GameState.WaitingForMeteorDrop)
        {
            if (mgr.DropMeteorOnRegion(regionId) && AudioManager.Instance != null)
                AudioManager.Instance.PlayMeteorDrop();
        }
        else if (mgr.State == GameState.Playing)
        {
            Selected = this;
            if (AudioManager.Instance != null) AudioManager.Instance.PlayRegionSelect();
            OnRegionSelected?.Invoke(data);
        }
    }

    public static void ClearSelection() => Selected = null;
}

