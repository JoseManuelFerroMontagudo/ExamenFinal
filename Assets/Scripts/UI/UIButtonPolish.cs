using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

/// <summary>Micro-interacción táctil para todos los botones UI (escala suave en hover y clic).</summary>
public class UIButtonPolish : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler, IPointerDownHandler, IPointerUpHandler
{
    [SerializeField] float hoverScale = 1.045f;
    [SerializeField] float pressScale = 0.96f;
    [SerializeField] float speed = 16f;

    Selectable sel;
    Vector3 baseScale = Vector3.one;
    bool hovered, pressed, initialized;

    void InitIfNeeded()
    {
        if (initialized) return;
        initialized = true;
        sel = GetComponent<Selectable>();
        baseScale = transform.localScale;
        if (baseScale.sqrMagnitude < 0.001f) baseScale = Vector3.one;
    }

    void OnEnable()
    {
        InitIfNeeded();
        hovered = false;
        pressed = false;
        transform.localScale = baseScale;
    }

    void Update()
    {
        InitIfNeeded();
        bool interactable = sel == null || sel.interactable;
        float mult = !interactable ? 1f : (pressed ? pressScale : (hovered ? hoverScale : 1f));
        Vector3 target = baseScale * mult;
        transform.localScale = Vector3.Lerp(transform.localScale, target, 1f - Mathf.Exp(-speed * Time.unscaledDeltaTime));
    }

    public void OnPointerEnter(PointerEventData eventData) => hovered = true;
    public void OnPointerExit(PointerEventData eventData) { hovered = false; pressed = false; }
    public void OnPointerDown(PointerEventData eventData) => pressed = true;
    public void OnPointerUp(PointerEventData eventData) => pressed = false;
}

