using UnityEngine;
using UnityEngine.UI;

/// <summary>Utilidades para construir uGUI por código (editor y runtime). Usa Text legacy (sin dependencias de TMP).</summary>
public static class UIKit
{
    static Font font;
    public static Font DefaultFont
    {
        get
        {
            if (font == null) font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            return font;
        }
    }

    public static RectTransform NewRect(string name, Transform parent)
    {
        var go = new GameObject(name, typeof(RectTransform));
        go.transform.SetParent(parent, false);
        return (RectTransform)go.transform;
    }

    public static void Place(RectTransform r, Vector2 aMin, Vector2 aMax, Vector2 offMin, Vector2 offMax)
    {
        r.anchorMin = aMin; r.anchorMax = aMax; r.offsetMin = offMin; r.offsetMax = offMax;
    }

    public static void Stretch(RectTransform r) => Place(r, Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero);

    public static void PlaceFixed(RectTransform r, Vector2 anchor, Vector2 pivot, Vector2 pos, Vector2 size)
    {
        r.anchorMin = anchor; r.anchorMax = anchor; r.pivot = pivot; r.anchoredPosition = pos; r.sizeDelta = size;
    }

    public static Image AddImage(RectTransform r, Sprite s, Color c, bool sliced = false, bool raycast = false)
    {
        var i = r.gameObject.AddComponent<Image>();
        i.sprite = s; i.color = c;
        i.type = sliced && s != null ? Image.Type.Sliced : Image.Type.Simple;
        i.raycastTarget = raycast;
        return i;
    }

    public static Text AddText(RectTransform r, string t, int size, Color c, TextAnchor a, FontStyle f = FontStyle.Normal)
    {
        var x = r.gameObject.AddComponent<Text>();
        x.font = DefaultFont; x.text = t; x.fontSize = size; x.color = c; x.alignment = a; x.fontStyle = f;
        x.raycastTarget = false; x.supportRichText = true;
        x.horizontalOverflow = HorizontalWrapMode.Wrap; x.verticalOverflow = VerticalWrapMode.Overflow;
        return x;
    }

    /// <summary>Texto hijo que ocupa todo el padre.</summary>
    public static Text Label(Transform parent, string name, string t, int size, Color c, TextAnchor a, FontStyle f = FontStyle.Normal)
    {
        var r = NewRect(name, parent);
        Stretch(r);
        return AddText(r, t, size, c, a, f);
    }

    public static Button AddButton(RectTransform r, Sprite bg, Color c, bool sliced, Sprite pressed = null)
    {
        var img = AddImage(r, bg, c, sliced, true);
        var b = r.gameObject.AddComponent<Button>();
        b.targetGraphic = img;
        var cb = b.colors;
        cb.normalColor = new Color(0.92f, 0.92f, 0.92f, 1f);
        cb.highlightedColor = Color.white;
        cb.pressedColor = new Color(0.7f, 0.7f, 0.7f, 1f);
        cb.selectedColor = new Color(0.92f, 0.92f, 0.92f, 1f);
        cb.disabledColor = new Color(0.45f, 0.45f, 0.45f, 0.8f);
        b.colors = cb;
        return b;
    }

    public static UIBar CreateBar(Transform parent, string name, UISpriteSet set, Sprite fillSprite, int fontSize)
    {
        var root = NewRect(name, parent);
        var track = AddImage(root, set.barTrack, Color.white);
        var fillRect = NewRect("Fill", root);
        Stretch(fillRect);
        var fill = AddImage(fillRect, fillSprite, Color.white);
        fill.type = Image.Type.Filled;
        fill.fillMethod = Image.FillMethod.Horizontal;
        fill.fillOrigin = 0;
        fill.fillAmount = 0f;
        var txt = Label(root, "Value", "0%", fontSize, Color.white, TextAnchor.MiddleCenter, FontStyle.Bold);
        var ol = txt.gameObject.AddComponent<Outline>();
        ol.effectColor = new Color(0, 0, 0, 0.9f);
        ol.effectDistance = new Vector2(2f, -2f);
        var bar = root.gameObject.AddComponent<UIBar>();
        bar.fill = fill; bar.valueText = txt; bar.track = track;
        return bar;
    }
}

