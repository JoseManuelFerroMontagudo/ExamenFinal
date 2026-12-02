using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;

/// <summary>Zoom con rueda y paneo con botón derecho/central, limitado a los bordes del mapa.</summary>
[RequireComponent(typeof(Camera))]
public class CameraController2D : MonoBehaviour
{
    [SerializeField] float minSize = 2.5f;
    [SerializeField] float maxSize = 12f;
    [SerializeField] float zoomStep = 0.85f;
    [SerializeField] float zoomSmoothing = 10f;
    [SerializeField] Vector2 boundsMin = new Vector2(-7f, -12.5f);
    [SerializeField] Vector2 boundsMax = new Vector2(7f, 9.6f);

    Camera cam;
    float targetSize;
    bool panning;

    public void SetBounds(Vector2 min, Vector2 max) { boundsMin = min; boundsMax = max; }
    public void SetZoomLimits(float min, float max) { minSize = min; maxSize = max; }

    void Awake()
    {
        cam = GetComponent<Camera>();
        cam.orthographic = true;
        targetSize = Mathf.Clamp(cam.orthographicSize, minSize, maxSize);
    }

    void Update()
    {
        var mouse = Mouse.current;
        if (mouse == null) return;

        bool overUI = EventSystem.current != null && EventSystem.current.IsPointerOverGameObject();

        float scroll = mouse.scroll.ReadValue().y;
        if (!overUI && Mathf.Abs(scroll) > 0.01f)
            targetSize = Mathf.Clamp(targetSize - Mathf.Sign(scroll) * zoomStep, minSize, maxSize);

        float k = 1f - Mathf.Exp(-zoomSmoothing * Time.unscaledDeltaTime);
        cam.orthographicSize = Mathf.Lerp(cam.orthographicSize, targetSize, k);

        bool pressed = mouse.rightButton.isPressed || mouse.middleButton.isPressed;
        if (!pressed) panning = false;
        else if (!panning && (mouse.rightButton.wasPressedThisFrame || mouse.middleButton.wasPressedThisFrame) && !overUI) panning = true;

        if (panning)
        {
            Vector2 d = mouse.delta.ReadValue();
            float worldPerPixel = 2f * cam.orthographicSize / Screen.height;
            transform.position += new Vector3(-d.x, -d.y, 0f) * worldPerPixel;
        }
        ClampToBounds();
    }

    void ClampToBounds()
    {
        Vector3 p = transform.position;
        p.x = Mathf.Clamp(p.x, boundsMin.x, boundsMax.x);
        p.y = Mathf.Clamp(p.y, boundsMin.y, boundsMax.y);
        transform.position = p;
    }
}

