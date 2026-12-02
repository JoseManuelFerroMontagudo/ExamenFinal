using UnityEngine;
using UnityEngine.UI;

/// <summary>Utilidades de construcción uGUI con estética sci-fi ecológica limpia, bordes luminosos, sombras y micro-animación.</summary>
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

    public static void AddFrameShadow(GameObject go, Color shadowColor, Vector2 dist)
    {
        var sh = go.AddComponent<Shadow>();
        sh.effectColor = shadowColor;
        sh.effectDistance = dist;
    }

    public static void AddSubtleBorder(RectTransform parent, Color borderColor, float thickness = 1.5f)
    {
        var top = NewRect("BorderTop", parent);
        Place(top, new Vector2(0, 1), Vector2.one, new Vector2(6, -thickness), new Vector2(-6, 0));
        AddImage(top, null, borderColor);
    }

    public static Text AddText(RectTransform r, string t, int size, Color c, TextAnchor a, FontStyle f = FontStyle.Normal, bool shadow = true)
    {
        var x = r.gameObject.AddComponent<Text>();
        x.font = DefaultFont; x.text = t; x.fontSize = size; x.color = c; x.alignment = a; x.fontStyle = f;
        x.raycastTarget = false; x.supportRichText = true;
        x.horizontalOverflow = HorizontalWrapMode.Wrap; x.verticalOverflow = VerticalWrapMode.Overflow;
        if (shadow)
        {
            var sh = r.gameObject.AddComponent<Shadow>();
            sh.effectColor = new Color(0f, 0f, 0f, 0.78f);
            sh.effectDistance = new Vector2(1.4f, -1.4f);
        }
        return x;
    }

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
        cb.normalColor = new Color(0.95f, 0.97f, 0.95f, 1f);
        cb.highlightedColor = Color.white;
        cb.pressedColor = new Color(0.76f, 0.82f, 0.78f, 1f);
        cb.selectedColor = new Color(0.95f, 0.97f, 0.95f, 1f);
        cb.disabledColor = new Color(0.42f, 0.46f, 0.44f, 0.72f);
        cb.fadeDuration = 0.08f;
        b.colors = cb;
        AddFrameShadow(r.gameObject, new Color(0f, 0f, 0f, 0.55f), new Vector2(0f, -3f));
        r.gameObject.AddComponent<UIButtonPolish>();
        return b;
    }

    /// <summary>Barra de progreso estilizada moderna (fondo oscuro biselado + relleno liso brillante + brillo superior + texto nítido).</summary>
    public static UIBar CreateBar(Transform parent, string name, UISpriteSet set, Sprite fillSprite, int fontSize, Color? customFillColor = null)
    {
        Color fillCol = customFillColor ?? GuessBarColor(set, fillSprite);

        var root = NewRect(name, parent);
        var track = AddImage(root, set != null ? set.windowPanel : null, new Color(0.03f, 0.08f, 0.05f, 0.96f), true);
        AddFrameShadow(root.gameObject, new Color(0f, 0f, 0f, 0.5f), new Vector2(0f, -2f));

        // Borde interior sutil
        var rim = NewRect("Rim", root);
        Place(rim, Vector2.zero, Vector2.one, new Vector2(2f, 2f), new Vector2(-2f, -2f));
        AddImage(rim, null, new Color(fillCol.r * 0.35f, fillCol.g * 0.35f, fillCol.b * 0.35f, 0.32f));

        var pad = NewRect("FillPad", root);
        Place(pad, Vector2.zero, Vector2.one, new Vector2(4f, 4f), new Vector2(-4f, -4f));
        pad.gameObject.AddComponent<RectMask2D>();

        var fillRect = NewRect("Fill", pad);
        Stretch(fillRect);
        // Usamos sprite blanco (null) con Filled horizontal para un relleno ultra limpio sin artefactos de estiramiento
        var fill = AddImage(fillRect, MakeWhiteSprite(), fillCol);
        fill.type = Image.Type.Filled;
        fill.fillMethod = Image.FillMethod.Horizontal;
        fill.fillOrigin = 0;
        fill.fillAmount = 0f;

        // Brillo vítreo en la mitad superior
        var gloss = NewRect("Gloss", fillRect);
        Place(gloss, new Vector2(0f, 0.52f), Vector2.one, Vector2.zero, Vector2.zero);
        AddImage(gloss, null, new Color(1f, 1f, 1f, 0.22f));

        var txt = Label(root, "Value", "0.0%", fontSize, Color.white, TextAnchor.MiddleCenter, FontStyle.Bold);
        var ol = txt.gameObject.AddComponent<Outline>();
        ol.effectColor = new Color(0, 0, 0, 0.92f);
        ol.effectDistance = new Vector2(1.5f, -1.5f);

        var bar = root.gameObject.AddComponent<UIBar>();
        bar.fill = fill; bar.valueText = txt; bar.track = track;
        return bar;
    }

    static Sprite whiteSprite;
    static Sprite MakeWhiteSprite()
    {
        if (whiteSprite != null) return whiteSprite;
        var tex = new Texture2D(4, 4, TextureFormat.RGBA32, false);
        var cols = new Color32[16];
        for (int i = 0; i < 16; i++) cols[i] = new Color32(255, 255, 255, 255);
        tex.SetPixels32(cols);
        tex.Apply();
        whiteSprite = Sprite.Create(tex, new Rect(0, 0, 4, 4), new Vector2(0.5f, 0.5f));
        return whiteSprite;
    }

    static Color GuessBarColor(UISpriteSet set, Sprite fillSprite)
    {
        if (set != null)
        {
            if (fillSprite == set.barFillGreen) return new Color(0.24f, 0.92f, 0.48f, 1f);
            if (fillSprite == set.barFillBlue) return new Color(0.22f, 0.82f, 0.98f, 1f);
            if (fillSprite == set.barFillGold) return new Color(0.98f, 0.80f, 0.24f, 1f);
            if (fillSprite == set.barFillRed) return new Color(0.96f, 0.26f, 0.32f, 1f);
        }
        return new Color(0.28f, 0.90f, 0.52f, 1f);
    }
}
