#if UNITY_EDITOR
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEditor.Events;
using System.Linq;

public static class CreditsSceneSetup
{
    [MenuItem("Tools/PERÚ 2030/Crear escena Créditos")]
    public static void Setup()
    {
        var main = EditorSceneManager.OpenScene("Assets/Scenes/Main.unity", OpenSceneMode.Single);

        var howTemplate = GameObject.Find("HowToPlayButton");
        if (howTemplate == null) { Debug.LogError("No se encontró HowToPlayButton en Main.unity"); return; }

        var templateImage = howTemplate.GetComponent<Image>();
        var templateButton = howTemplate.GetComponent<Button>();
        var templateText = howTemplate.GetComponentsInChildren<Text>(true).FirstOrDefault();
        var templateFont = templateText != null ? templateText.font : Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");

        var templateSprite = templateImage != null ? templateImage.sprite : null;
        var templateType = templateImage != null ? templateImage.type : Image.Type.Sliced;
        var templateColor = templateImage != null ? templateImage.color : new Color(0.18f, 0.56f, 0.38f);
        var pressedSprite = templateButton != null ? templateButton.spriteState.pressedSprite : null;

        var card = GameObject.Find("MenuCard");
        var cardImage = card != null ? card.GetComponent<Image>() : null;
        var cardSprite = cardImage != null ? cardImage.sprite : null;

        var mainPanel = GameObject.Find("MainMenuPanel");
        var bgGo = mainPanel != null ? mainPanel.transform.Find("Background")?.gameObject : null;
        var bgImage = bgGo != null ? bgGo.GetComponent<Image>() : null;
        var bgSprite = bgImage != null ? bgImage.sprite : null;

        var creditsInMain = GameObject.Find("CreditsButton");
        if (creditsInMain != null) Object.DestroyImmediate(creditsInMain);

        var creditsGo = Object.Instantiate(howTemplate);
        creditsGo.name = "CreditsButton";
        creditsGo.transform.SetParent(howTemplate.transform.parent, false);

        var creditsRect = creditsGo.GetComponent<RectTransform>();
        creditsRect.anchorMin = new Vector2(0.5f, 1f);
        creditsRect.anchorMax = new Vector2(0.5f, 1f);
        creditsRect.pivot = new Vector2(0.5f, 1f);
        creditsRect.anchoredPosition = new Vector2(0f, -470f);
        creditsRect.sizeDelta = new Vector2(430f, 68f);

        var creditsText = creditsGo.GetComponentsInChildren<Text>(true).FirstOrDefault();
        if (creditsText != null) creditsText.text = "CRÉDITOS";

        var nav = creditsGo.GetComponent<CreditsNavigation>();
        if (nav == null) nav = creditsGo.AddComponent<CreditsNavigation>();
        var creditsButton = creditsGo.GetComponent<Button>();
        creditsButton.onClick.RemoveAllListeners();
        UnityEventTools.AddPersistentListener(creditsButton.onClick, nav.OpenCredits);

        var separator = GameObject.Find("BtnSep")?.GetComponent<RectTransform>();
        if (separator != null) separator.anchoredPosition = new Vector2(0f, -536f);

        var quit = GameObject.Find("QuitButton")?.GetComponent<RectTransform>();
        if (quit != null) quit.anchoredPosition = new Vector2(0f, -550f);

        EditorSceneManager.MarkSceneDirty(SceneManager.GetActiveScene());
        EditorSceneManager.SaveOpenScenes();

        var creditsScene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

        EnsureCamera();

        var canvasGo = new GameObject("Canvas", typeof(RectTransform), typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
        var canvas = canvasGo.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        var scaler = canvasGo.GetComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920, 1080);
        scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
        scaler.matchWidthOrHeight = 0.5f;
        var root = canvasGo.GetComponent<RectTransform>();

        var bgRoot = new GameObject("Background", typeof(RectTransform), typeof(Image));
        bgRoot.transform.SetParent(root, false);
        var bgRect = bgRoot.GetComponent<RectTransform>();
        Stretch(bgRect);
        var bg = bgRoot.GetComponent<Image>();
        bg.sprite = bgSprite;
        bg.color = Color.white;
        bg.preserveAspect = true;

        var shadeGo = new GameObject("Shade", typeof(RectTransform), typeof(Image));
        shadeGo.transform.SetParent(root, false);
        Stretch(shadeGo.GetComponent<RectTransform>());
        shadeGo.GetComponent<Image>().color = new Color(0.02f, 0.08f, 0.04f, 0.68f);

        var topTrim = MakeRect("TopTrim", root);
        Place(topTrim, new Vector2(0f, 1f), Vector2.one, new Vector2(0f, -6f), Vector2.zero);
        topTrim.GetComponent<Image>().color = new Color(0.24f, 0.82f, 0.44f, 1f);

        var botTrim = MakeRect("BotTrim", root);
        Place(botTrim, Vector2.zero, new Vector2(1f, 0f), Vector2.zero, new Vector2(0f, 6f));
        botTrim.GetComponent<Image>().color = new Color(0.24f, 0.82f, 0.44f, 1f);

        var cardGo = new GameObject("CreditsCard", typeof(RectTransform), typeof(Image));
        cardGo.transform.SetParent(root, false);
        var cardRect = cardGo.GetComponent<RectTransform>();
        cardRect.anchorMin = cardRect.anchorMax = new Vector2(0.5f, 0.5f);
        cardRect.pivot = new Vector2(0.5f, 0.5f);
        cardRect.anchoredPosition = Vector2.zero;
        cardRect.sizeDelta = new Vector2(820f, 620f);
        var cardVisual = cardGo.GetComponent<Image>();
        cardVisual.sprite = cardSprite;
        cardVisual.color = new Color(0.055f, 0.12f, 0.075f, 0.98f);
        cardVisual.type = Image.Type.Sliced;

        var title = MakeText("CRÉDITOS", cardRect, 72, new Color(0.62f, 1f, 0.42f), TextAnchor.MiddleCenter, FontStyle.Bold);
        var titleRect = title.GetComponent<RectTransform>();
        Place(titleRect, new Vector2(0f, 1f), Vector2.one, new Vector2(30f, -112f), new Vector2(-30f, -28f));
        var outline = title.gameObject.AddComponent<Outline>();
        outline.effectColor = Color.black;
        outline.effectDistance = new Vector2(3f, -3f);

        var divider = MakeRect("TitleDivider", cardRect);
        PlaceFixed(divider, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0f, -128f), new Vector2(420f, 3f));
        divider.GetComponent<Image>().color = new Color(0.56f, 1f, 0.44f, 0.45f);

        var names = MakeText(
            "José Manuel Ferro Monteagudo\n"+
            "Angel Gabriel Gordillo Sosa\n"+
            "Danny Kevin Ponce Sullca\n"+
            "Frank Smit Huarancca Camala",
            cardRect, 28, Color.white, TextAnchor.MiddleCenter, FontStyle.Bold);
        names.GetComponent<RectTransform>().anchorMin = new Vector2(0f, 0f);
        names.GetComponent<RectTransform>().anchorMax = new Vector2(1f, 1f);
        names.GetComponent<RectTransform>().offsetMin = new Vector2(60f, 150f);
        names.GetComponent<RectTransform>().offsetMax = new Vector2(-60f, -170f);
        names.lineSpacing = 1.8f;

        var volver = CreateMenuButton(cardRect, "VolverButton", "Volver", templateSprite, templateType, templateColor, pressedSprite, templateFont);
        var volverRect = volver.GetComponent<RectTransform>();
        volverRect.anchorMin = volverRect.anchorMax = new Vector2(0.5f, 0f);
        volverRect.pivot = new Vector2(0.5f, 0f);
        volverRect.anchoredPosition = new Vector2(0f, 42f);
        volverRect.sizeDelta = new Vector2(430f, 68f);

        var volverNav = volver.gameObject.AddComponent<CreditsNavigation>();
        volver.onClick.RemoveAllListeners();
        UnityEventTools.AddPersistentListener(volver.onClick, volverNav.ReturnToMain);

        if (Object.FindAnyObjectByType<EventSystem>() == null)
        {
            var eventSystem = new GameObject("EventSystem", typeof(EventSystem), typeof(StandaloneInputModule));
        }

        EditorSceneManager.MarkSceneDirty(creditsScene);
        EditorSceneManager.SaveScene(creditsScene, "Assets/Scenes/Creditos.unity");

        var scenes = EditorBuildSettings.scenes.ToList();
        scenes.RemoveAll(s => s.path == "Assets/Scenes/Creditos.unity");
        scenes.Add(new EditorBuildSettingsScene("Assets/Scenes/Creditos.unity", true));
        EditorBuildSettings.scenes = scenes.ToArray();

        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
        Debug.Log("Escena Créditos creada y botón integrado en Main.unity.");
    }

    static void EnsureCamera()
    {
        if (Camera.main != null) return;
        var cameraGo = new GameObject("Main Camera", typeof(Camera), typeof(AudioListener));
        var camera = cameraGo.GetComponent<Camera>();
        camera.clearFlags = CameraClearFlags.SolidColor;
        camera.backgroundColor = new Color(0.02f, 0.08f, 0.04f);
        camera.orthographic = true;
        camera.orthographicSize = 5;
    }

    static RectTransform MakeRect(string name, Transform parent)
    {
        var go = new GameObject(name, typeof(RectTransform), typeof(Image));
        go.transform.SetParent(parent, false);
        return go.GetComponent<RectTransform>();
    }

    static void Stretch(RectTransform r)
    {
        r.anchorMin = Vector2.zero;
        r.anchorMax = Vector2.one;
        r.offsetMin = Vector2.zero;
        r.offsetMax = Vector2.zero;
    }

    static void Place(RectTransform r, Vector2 anchorMin, Vector2 anchorMax, Vector2 offsetMin, Vector2 offsetMax)
    {
        r.anchorMin = anchorMin;
        r.anchorMax = anchorMax;
        r.offsetMin = offsetMin;
        r.offsetMax = offsetMax;
    }

    static void PlaceFixed(RectTransform r, Vector2 anchorMin, Vector2 anchorMax, Vector2 pos, Vector2 size)
    {
        r.anchorMin = anchorMin;
        r.anchorMax = anchorMax;
        r.pivot = anchorMin;
        r.anchoredPosition = pos;
        r.sizeDelta = size;
    }

    static Text MakeText(string text, RectTransform parent, int fontSize, Color color, TextAnchor anchor, FontStyle style)
    {
        var go = new GameObject("Text", typeof(RectTransform), typeof(Text));
        go.transform.SetParent(parent, false);
        var txt = go.GetComponent<Text>();
        txt.text = text;
        txt.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        txt.fontSize = fontSize;
        txt.color = color;
        txt.alignment = anchor;
        txt.fontStyle = style;
        txt.supportRichText = true;
        txt.raycastTarget = false;
        return txt;
    }

    static Button CreateMenuButton(RectTransform parent, string name, string label, Sprite sprite, Image.Type type, Color color, Sprite pressed, Font font)
    {
        var go = new GameObject(name, typeof(RectTransform), typeof(Image), typeof(Button), typeof(Shadow), typeof(UIButtonPolish), typeof(UIButtonAudio));
        go.transform.SetParent(parent, false);

        var image = go.GetComponent<Image>();
        image.sprite = sprite;
        image.type = type;
        image.color = color;

        var button = go.GetComponent<Button>();
        button.targetGraphic = image;
        var ss = button.spriteState;
        ss.pressedSprite = pressed;
        button.spriteState = ss;

        var shadow = go.GetComponent<Shadow>();
        shadow.effectColor = new Color(0f, 0f, 0f, 0.55f);
        shadow.effectDistance = new Vector2(0f, -3f);

        var labelGo = new GameObject("Text", typeof(RectTransform), typeof(Text));
        labelGo.transform.SetParent(go.transform, false);
        var labelRect = labelGo.GetComponent<RectTransform>();
        Stretch(labelRect);
        var labelText = labelGo.GetComponent<Text>();
        labelText.text = label;
        labelText.font = font != null ? font : Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        labelText.fontSize = 26;
        labelText.fontStyle = FontStyle.Bold;
        labelText.color = Color.white;
        labelText.alignment = TextAnchor.MiddleCenter;
        labelText.raycastTarget = false;

        go.GetComponent<UIButtonAudio>().clickKind = UIButtonSoundKind.Back;
        return button;
    }
}
#endif
