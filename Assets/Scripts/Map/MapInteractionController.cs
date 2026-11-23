using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;

/// <summary>Hover y click sobre burbujas y RegionView mediante Physics2D + nuevo Input System.</summary>
public class MapInteractionController : MonoBehaviour
{
    [SerializeField] Camera cam;
    RegionView hovered;
    MapBubble hoveredBubble;

    void Awake() { if (cam == null) cam = Camera.main; }

    void Update()
    {
        var mouse = Mouse.current;
        if (mouse == null || cam == null) return;

        RegionView target = null;
        MapBubble bubble = null;
        bool overUI = EventSystem.current != null && EventSystem.current.IsPointerOverGameObject();
        if (!overUI)
        {
            Vector2 world = cam.ScreenToWorldPoint(mouse.position.ReadValue());
            float best = float.MaxValue;
            foreach (var col in Physics2D.OverlapPointAll(world))
            {
                var b = col.GetComponent<MapBubble>();
                if (b != null) { bubble = b; continue; }
                var v = col.GetComponent<RegionView>();
                if (v == null) continue;
                float area = col.bounds.size.x * col.bounds.size.y;
                if (area < best) { best = area; target = v; }
            }
        }

        if (bubble != hoveredBubble)
        {
            if (hoveredBubble != null) hoveredBubble.SetHover(false);
            hoveredBubble = bubble;
            if (hoveredBubble != null) hoveredBubble.SetHover(true);
        }

        if (bubble != null)
        {
            target = null; // las burbujas tienen prioridad sobre la región
            if (mouse.leftButton.wasPressedThisFrame) bubble.Click();
        }

        if (target != hovered)
        {
            if (hovered != null) hovered.SetHover(false);
            hovered = target;
            if (hovered != null) hovered.SetHover(true);
        }

        if (hovered != null && mouse.leftButton.wasPressedThisFrame) hovered.Click();
    }
}
