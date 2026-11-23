using UnityEngine;
using UnityEngine.UI;

/// <summary>Barra de progreso (track + fill horizontal) con valor suavizado y texto en %.</summary>
public class UIBar : MonoBehaviour
{
    public Image track;
    public Image fill;
    public Text valueText;
    public bool showText = true;

    float shown, target;

    public void Set(float percent) { target = Mathf.Clamp(percent, 0f, 100f); }
    public void SetImmediate(float percent) { target = shown = Mathf.Clamp(percent, 0f, 100f); Apply(); }

    void Update()
    {
        shown = Mathf.Lerp(shown, target, 1f - Mathf.Exp(-8f * Time.unscaledDeltaTime));
        Apply();
    }

    void Apply()
    {
        if (fill != null) fill.fillAmount = shown / 100f;
        if (valueText != null && showText) valueText.text = target.ToString("0.0") + "%";
    }
}

