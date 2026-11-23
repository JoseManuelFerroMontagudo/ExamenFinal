using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

/// <summary>Ventanita que sigue al mouse al pasar sobre un departamento: bioma, conciencia % e infraestructura %.</summary>
public class RegionHoverTooltip : MonoBehaviour
{
    public RectTransform canvasRect;
    public RectTransform panel;
    public Text titleText;
    public Text infoText;
    public Text statusText;
    public UIBar awarenessBar;
    public UIBar infraBar;

    void Start() { if (panel != null) panel.gameObject.SetActive(false); }

    void Update()
    {
        var mgr = QuipuSimulationManager.Instance;
        var v = RegionView.Hovered;
        bool show = panel != null && mgr != null && v != null && v.data != null;
        if (panel == null) return;
        if (panel.gameObject.activeSelf != show) panel.gameObject.SetActive(show);
        if (!show) return;

        var d = v.data;
        var st = mgr.GetRegionState(d.regionId);
        titleText.text = d.displayName.ToUpperInvariant();

        var flags = new System.Collections.Generic.List<string>();
        if (d.hasMine) flags.Add("Mina");
        if (d.hasOil) flags.Add("Petróleo");
        if (d.hasAICluster) flags.Add("Clúster IA");
        if (d.hasAirport) flags.Add("Aeropuerto");
        infoText.text = $"{d.biome} · {d.population:N0} hab.\n" + (flags.Count > 0 ? string.Join(" · ", flags) : "Sin infraestructura extractiva");

        bool reached = st != null && st.isReached;
        awarenessBar.Set(reached ? st.awarenessPercent : 0f);
        infraBar.Set(reached ? st.dismantledPercent : 0f);

        string status;
        if (mgr.State == GameState.WaitingForMeteorDrop) status = "<color=#9CFF6A>CLIC: IMPACTAR AQUÍ</color>";
        else if (!reached) status = "<color=#9AA7B5>SIN CONTACTO</color>";
        else
        {
            status = "";
            if (st.isFirewallActive) status += "<color=#4DB8FF>FIREWALL </color>";
            if (st.bonoActiveTimer > 0f) status += "<color=#FFB84D>BONO PROGRESO </color>";
            if (st.airportBlockaded) status += "<color=#FF6A6A>PISTA BLOQUEADA</color>";
            if (status.Length == 0) status = "<color=#9CFF6A>QUIPU-0 ACTIVO</color>";
        }
        statusText.text = status;

        var mouse = Mouse.current;
        if (mouse != null && canvasRect != null)
        {
            RectTransformUtility.ScreenPointToLocalPointInRectangle(canvasRect, mouse.position.ReadValue(), null, out var local);
            Vector2 half = canvasRect.rect.size * 0.5f;
            Vector2 size = panel.rect.size;
            Vector2 pos = local + new Vector2(26f, -26f);
            if (pos.x + size.x > half.x) pos.x = local.x - 26f - size.x;
            if (pos.y - size.y < -half.y) pos.y = local.y + 26f + size.y;
            panel.anchoredPosition = pos;
        }
    }
}

