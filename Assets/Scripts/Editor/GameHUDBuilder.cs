#if UNITY_EDITOR
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

/// <summary>Construye GameHUDCanvas con estética sci-fi ecológica pulida, jerarquía limpia y botones bien organizados.</summary>
public static class GameHUDBuilder
{
    const string UiDir = "Assets/Sprites/UI";
    const string Prinbles = UiDir + "/Prinbles_Asset_UNDER (v 1.1) (9_7_2023)/png@2x";
    const string SetPath = "Assets/Data/UISpriteSet.asset";

    static readonly Color Surface = new Color(0.06f, 0.14f, 0.10f, 0.96f);
    static readonly Color SurfaceCard = new Color(0.08f, 0.19f, 0.13f, 0.95f);
    static readonly Color SurfaceInset = new Color(0.03f, 0.08f, 0.05f, 0.96f);
    static readonly Color HeaderTint = new Color(0.14f, 0.36f, 0.23f, 0.98f);
    static readonly Color Lime = new Color(0.56f, 1f, 0.44f, 1f);
    static readonly Color Emerald = new Color(0.22f, 0.88f, 0.52f, 1f);
    static readonly Color Aqua = new Color(0.38f, 0.90f, 0.96f, 1f);
    static readonly Color Gold = new Color(1f, 0.84f, 0.34f, 1f);
    static readonly Color MutedText = new Color(0.76f, 0.90f, 0.82f, 1f);

    static Sprite Sheet(string file, string prefix, int idx)
    {
        var s = AssetDatabase.LoadAllAssetsAtPath($"{UiDir}/{file}").OfType<Sprite>().FirstOrDefault(x => x.name == prefix + idx);
        if (s == null) Debug.LogWarning($"Falta sub-sprite {file}#{idx}");
        return s;
    }

    static Sprite Single(string path)
    {
        var s = AssetDatabase.LoadAssetAtPath<Sprite>(path);
        if (s == null) s = AssetDatabase.LoadAllAssetsAtPath(path).OfType<Sprite>().FirstOrDefault();
        if (s == null) Debug.LogWarning("Falta sprite " + path);
        return s;
    }

    static UISpriteSet BuildSpriteSet()
    {
        const string hex = "Mobile - Plague Inc. - User Interface - Trait Hexagons.png";
        const string hexP = "Mobile - Plague Inc. - User Interface - Trait Hexagons_";

        var set = AssetDatabase.LoadAssetAtPath<UISpriteSet>(SetPath);
        if (set == null) { set = ScriptableObject.CreateInstance<UISpriteSet>(); AssetDatabase.CreateAsset(set, SetPath); }

        set.barTrack = Single(UiDir + "/Generated/bar_track.png");
        set.barFillBlue = Single(UiDir + "/Generated/bar_fill_blue.png");
        set.barFillGreen = Single(UiDir + "/Generated/bar_fill_green.png");
        set.barFillGold = Single(UiDir + "/Generated/bar_fill_gold.png");
        set.barFillRed = Single(UiDir + "/Generated/bar_fill_red.png");

        set.circleBacking = Single(Prinbles + "/Button/Square/Default@2x.png");
        set.btnPlay = Single(Prinbles + "/Icon/Play@2x.png");
        set.btnPause = Single(Prinbles + "/Icon/Pause@2x.png");
        set.btnFast = Single(Prinbles + "/Icon/ArrowRight-Thin@2x.png");
        set.btnFaster = Single(Prinbles + "/Icon/ArrowRight@2x.png");
        set.btnGear = Single(Prinbles + "/Icon/Levels@2x.png");
        set.btnRestart = Single(Prinbles + "/Icon/Replay@2x.png");

        set.hexLocked = Sheet(hex, hexP, 9);
        set.hexAvailable = Sheet(hex, hexP, 13);
        set.hexEvolvedGreen = Sheet(hex, hexP, 2);
        set.hexEvolvedGold = Sheet(hex, hexP, 16);
        set.hexHalo = Sheet(hex, hexP, 13);
        set.hexBig = Sheet(hex, hexP, 4);
        set.hexAlert = Sheet(hex, hexP, 14);

        set.windowPanel = Single(Prinbles + "/Button/Rect/Default@2x.png");
        set.windowHeader = Single(Prinbles + "/Button/Rect/Hover@2x.png");
        set.windowButton = Single(Prinbles + "/Button/Rect/Default@2x.png");
        set.windowButtonPressed = Single(Prinbles + "/Button/Rect/Hover@2x.png");
        set.treeBackground = Single(UiDir + "/Background.jpg");
        set.mainMenuBg = Single(UiDir + "/—Pngtree—abstract green background for free_2443119.jpg");
        set.popupNatureIcon = Single(Prinbles + "/Icon/Spark@2x.png");
        set.popupAlertIcon = Single(Prinbles + "/Icon/Shield@2x.png");
        EditorUtility.SetDirty(set);
        return set;
    }

    static void AssignUpgradeIcons()
    {
        var map = new System.Collections.Generic.Dictionary<string, string>
        {
            {"prop_viral_videos","ic_achievement_rank-up_01"}, {"prop_message_chains","ic_achievement_chain-combo_01"},
            {"prop_ai_server_injection","ic_achievement_honeycomb-tier_01"}, {"prop_market_wom","gift-friend-candy"},
            {"prop_interprovincial_buses","ic_achievement_chevron-rank"}, {"prop_community_radio","hooded-whisper-dm"},
            {"prop_river_spores","ic_achievement_kamon-mitsudomoe-gold"},
            {"imp_tailings_purification","ic_achievement_quest-retry-sword-loop"}, {"imp_soil_bioremediation","ic_achievement_attendance-seal-ribbon"},
            {"imp_accelerated_reforestation","ic_achievement_hanamaru"}, {"imp_smart_rust","ic_achievement_gold-rush-strike"},
            {"imp_halt_shafts_wells","ic_achievement_hardcore_01"}, {"imp_ai_cooling_glitch","ic_achievement_rank-decay-warning"},
            {"imp_ai_cluster_shortcircuit","crypt-guild-crest"},
            {"res_mesh_network","chain-bond-link"}, {"res_quipu_encryption","ic_achievement_badge_01"},
            {"res_vidalvideos_leak","ic_achievement_first-clear_01"}, {"res_ai_tariff_exposer","coin-gold-embossed"},
            {"res_highland_strain","ic_achievement_rank-gold-tier-arrow_01"}, {"res_amazon_strain","ic_achievement_rank-platinum"},
            {"res_coastal_desert_strain","ic_achievement_rank-diamond-tier"},
        };
        foreach (var guid in AssetDatabase.FindAssets("t:UpgradeNodeData", new[] { "Assets/Data/Upgrades" }))
        {
            var a = AssetDatabase.LoadAssetAtPath<UpgradeNodeData>(AssetDatabase.GUIDToAssetPath(guid));
            if (a.icon == null && map.TryGetValue(a.upgradeId, out var file))
            {
                a.icon = Single($"{UiDir}/Icons/{file}.png");
                EditorUtility.SetDirty(a);
            }
        }
    }

    // ------------------------------------------------------------------ helpers visuales
    static Button SquareIconButton(RectTransform parent, string name, Sprite icon, string badgeLabel, UISpriteSet S, Color tint, out Image backing)
    {
        var r = UIKit.NewRect(name, parent);
        var b = UIKit.AddButton(r, S.circleBacking, tint, true);
        backing = (Image)b.targetGraphic;

        var ir = UIKit.NewRect("Icon", r);
        if (string.IsNullOrEmpty(badgeLabel))
            UIKit.Place(ir, Vector2.zero, Vector2.one, new Vector2(10, 10), new Vector2(-10, -10));
        else
            UIKit.Place(ir, new Vector2(0, 0.34f), Vector2.one, new Vector2(12, 2), new Vector2(-12, -5));

        var ic = UIKit.AddImage(ir, icon, Color.white);
        ic.preserveAspect = true;

        if (!string.IsNullOrEmpty(badgeLabel))
        {
            var lr = UIKit.NewRect("Tag", r);
            UIKit.Place(lr, Vector2.zero, new Vector2(1, 0.38f), new Vector2(2, 2), new Vector2(-2, 0));
            UIKit.AddText(lr, badgeLabel, 12, Color.white, TextAnchor.MiddleCenter, FontStyle.Bold);
        }
        return b;
    }

    static Button WindowButton(RectTransform parent, string name, string label, int size, UISpriteSet S, Color tint, out Text text)
    {
        var r = UIKit.NewRect(name, parent);
        var b = UIKit.AddButton(r, S.windowButton, tint, true);
        b.transition = Selectable.Transition.SpriteSwap;
        var ss = b.spriteState; ss.pressedSprite = S.windowButtonPressed; b.spriteState = ss;
        UIKit.AddSubtleBorder(r, new Color(1f, 1f, 1f, 0.16f), 2f);
        text = UIKit.Label(r, "Label", label, size, Color.white, TextAnchor.MiddleCenter, FontStyle.Bold);
        var ol = text.gameObject.AddComponent<Outline>();
        ol.effectColor = new Color(0, 0, 0, 0.85f);
        ol.effectDistance = new Vector2(1.4f, -1.4f);
        var cb = b.colors; cb.normalColor = Color.white; cb.highlightedColor = new Color(1.08f, 1.08f, 1.08f); b.colors = cb;
        return b;
    }

    static Button IconWindowButton(RectTransform parent, string name, string label, int size, UISpriteSet S, Sprite icon, Color tint)
    {
        var b = WindowButton(parent, name, label, size, S, tint, out var txt);
        if (icon != null)
        {
            var r = (RectTransform)b.transform;
            var badge = UIKit.NewRect("IconBadge", r);
            UIKit.PlaceFixed(badge, new Vector2(0, 0.5f), new Vector2(0, 0.5f), new Vector2(14, 0), new Vector2(42, 42));
            UIKit.AddImage(badge, S.circleBacking, new Color(0f, 0f, 0f, 0.26f), true);

            var ir = UIKit.NewRect("Icon", badge);
            UIKit.Place(ir, Vector2.zero, Vector2.one, new Vector2(7, 7), new Vector2(-7, -7));
            var im = UIKit.AddImage(ir, icon, Color.white);
            im.preserveAspect = true;

            ((RectTransform)txt.transform).offsetMin = new Vector2(54, 0);
            ((RectTransform)txt.transform).offsetMax = new Vector2(-14, 0);
        }
        return b;
    }

    static RectTransform Panel(RectTransform parent, string name, UISpriteSet S, Color tint, bool raycast = true, bool border = true)
    {
        var r = UIKit.NewRect(name, parent);
        UIKit.AddImage(r, S.windowPanel, tint, true, raycast);
        UIKit.AddFrameShadow(r.gameObject, new Color(0f, 0f, 0f, 0.55f), new Vector2(0f, -4f));
        if (border) UIKit.AddSubtleBorder(r, new Color(0.45f, 1f, 0.65f, 0.16f), 1.5f);
        return r;
    }

    static Text Txt(RectTransform parent, string name, string t, int size, Color c, TextAnchor a, FontStyle f, Vector2 aMin, Vector2 aMax, Vector2 oMin, Vector2 oMax)
    {
        var r = UIKit.NewRect(name, parent);
        UIKit.Place(r, aMin, aMax, oMin, oMax);
        return UIKit.AddText(r, t, size, c, a, f);
    }

    // ------------------------------------------------------------------ build principal
    [MenuItem("QUIPU-0/UI/Build HUD")]
    public static void Build()
    {
        UIAssetPreparer.Prepare();
        var S = BuildSpriteSet();
        AssignUpgradeIcons();
        AssetDatabase.SaveAssets();
        var icons = AssetDatabase.LoadAssetAtPath<IconRegistry>("Assets/Data/IconRegistry.asset");

        var old = GameObject.Find("GameHUDCanvas");
        if (old != null) Object.DestroyImmediate(old);

        var cgo = new GameObject("GameHUDCanvas", typeof(RectTransform), typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
        var canvas = cgo.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 100;

        var scaler = cgo.GetComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920, 1080);
        scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
        scaler.matchWidthOrHeight = 0.5f;
        var root = (RectTransform)cgo.transform;

        var hud = cgo.AddComponent<GameHUD>();
        var tip = cgo.AddComponent<RegionHoverTooltip>();
        var tree = cgo.AddComponent<EvolutionTreeUI>();
        var flow = cgo.AddComponent<GameFlowUI>();
        var evPop = cgo.AddComponent<EventPopupUI>();
        var menu = cgo.AddComponent<MainMenuUI>();
        hud.sprites = S; hud.icons = icons; hud.tree = tree;

        var gear = BuildTopBar(root, hud, S);
        BuildBottomBar(root, hud, S, icons);
        BuildTooltip(root, tip, S);
        BuildTree(root, tree, S);
        BuildFlow(root, flow, tree, gear, S);
        BuildEventPopup(root, evPop, S);
        BuildMainMenu(root, menu, S);
        flow.tree = tree;
        flow.mainMenu = menu;

        var gm = GameObject.Find("GameManagers");
        if (gm != null && gm.GetComponent<AudioManager>() == null)
        {
            gm.AddComponent<AudioManager>();
            EditorUtility.SetDirty(gm);
        }

        EnsureEventSystem();
        AudioSetupTool.WireAllButtons();
        EditorUtility.SetDirty(cgo);

        var scene = SceneManager.GetActiveScene();
        EditorBuildSettings.scenes = new[] { new EditorBuildSettingsScene(scene.path, true) }
            .Concat(EditorBuildSettings.scenes.Where(s => s.path != scene.path)).ToArray();
        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveOpenScenes();
        Debug.Log("[QUIPU-0] GameHUDCanvas rediseñado y escena guardada.");
    }

    static void EnsureEventSystem()
    {
        var es = Object.FindAnyObjectByType<EventSystem>();
        GameObject go = es == null ? new GameObject("EventSystem", typeof(EventSystem)) : es.gameObject;
        var legacy = go.GetComponent<StandaloneInputModule>();
        if (legacy != null) Object.DestroyImmediate(legacy);
        var mod = go.GetComponent<InputSystemUIInputModule>() ?? go.AddComponent<InputSystemUIInputModule>();
        mod.AssignDefaultActions();
        EditorUtility.SetDirty(go);
    }

    // ------------------------------------------------------------------ 1. BARRA SUPERIOR
    static Button BuildTopBar(RectTransform root, GameHUD hud, UISpriteSet S)
    {
        var top = Panel(root, "TopBar", S, Surface);
        UIKit.Place(top, new Vector2(0, 1), new Vector2(1, 1), new Vector2(0, -68), Vector2.zero);
        var accent = UIKit.NewRect("Accent", top);
        UIKit.Place(accent, Vector2.zero, new Vector2(1, 0), Vector2.zero, new Vector2(0, 2.5f));
        UIKit.AddImage(accent, null, Emerald);

        // Cápsula izquierda: News Ticker (se adapta al ancho dejando 630px libres a la derecha)
        var tick = Panel(top, "NewsTicker", S, SurfaceInset, false, false);
        UIKit.Place(tick, Vector2.zero, Vector2.one, new Vector2(14, 9), new Vector2(-640, -9));

        var tag = UIKit.NewRect("Tag", tick);
        UIKit.Place(tag, Vector2.zero, new Vector2(0, 1), new Vector2(5, 5), new Vector2(148, -5));
        UIKit.AddImage(tag, S.windowHeader, new Color(0.16f, 0.56f, 0.34f, 1f), true);
        UIKit.Label(tag, "Text", "● BIO-RED", 17, Lime, TextAnchor.MiddleCenter, FontStyle.Bold);

        var vp = UIKit.NewRect("Viewport", tick);
        UIKit.Place(vp, Vector2.zero, Vector2.one, new Vector2(158, 0), new Vector2(-12, 0));
        vp.gameObject.AddComponent<RectMask2D>();
        var hr = UIKit.NewRect("Headline", vp);
        UIKit.PlaceFixed(hr, new Vector2(0, 0.5f), new Vector2(0, 0.5f), Vector2.zero, new Vector2(1000, 38));
        var nt = UIKit.AddText(hr, "...", 22, new Color(0.90f, 0.99f, 0.93f), TextAnchor.MiddleLeft);
        nt.horizontalOverflow = HorizontalWrapMode.Overflow;
        hud.newsText = nt; hud.newsViewport = vp;

        // Dock derecho unificado: Fecha + Grupo de Velocidad + Divisor + Opciones + Silencio
        var dock = Panel(top, "ControlDock", S, SurfaceInset, false, false);
        UIKit.PlaceFixed(dock, new Vector2(1, 0.5f), new Vector2(1, 0.5f), new Vector2(-14, 0), new Vector2(612, 50));

        var timeIcon = Single(Prinbles + "/Counter/Icon/Time@2x.png");
        var tir = UIKit.NewRect("ClockIcon", dock);
        UIKit.PlaceFixed(tir, new Vector2(0, 0.5f), new Vector2(0, 0.5f), new Vector2(12, 0), new Vector2(26, 26));
        var tim = UIKit.AddImage(tir, timeIcon, Lime); tim.preserveAspect = true;

        var dr = UIKit.NewRect("Date", dock);
        UIKit.PlaceFixed(dr, new Vector2(0, 0.5f), new Vector2(0, 0.5f), new Vector2(44, 0), new Vector2(166, 42));
        hud.dateText = UIKit.AddText(dr, "01 NOV 2030", 22, Lime, TextAnchor.MiddleLeft, FontStyle.Bold);

        // Separador Fecha | Velocidades
        var div1 = UIKit.NewRect("Div1", dock);
        UIKit.PlaceFixed(div1, new Vector2(0, 0.5f), new Vector2(0, 0.5f), new Vector2(216, 0), new Vector2(2, 32));
        UIKit.AddImage(div1, null, new Color(0.35f, 0.75f, 0.50f, 0.28f));

        Sprite[] ic = { S.btnPause, S.btnPlay, S.btnFast, S.btnFaster };
        string[] nm = { "Pause", "Speed1x", "Speed2x", "Speed3x" };
        string[] tags = { "PAUSA", "1x", "2x", "3x" };
        hud.speedButtons = new Button[4];
        hud.speedBackings = new Image[4];
        for (int i = 0; i < 4; i++)
        {
            var b = SquareIconButton(dock, nm[i], ic[i], tags[i], S, new Color(0.16f, 0.30f, 0.22f, 0.95f), out var back);
            UIKit.PlaceFixed((RectTransform)b.transform, new Vector2(0, 0.5f), new Vector2(0, 0.5f), new Vector2(226 + i * 64, 0), new Vector2(58, 42));
            hud.speedButtons[i] = b;
            hud.speedBackings[i] = back;
        }

        // Separador Velocidades | Opciones
        var div2 = UIKit.NewRect("Div2", dock);
        UIKit.PlaceFixed(div2, new Vector2(0, 0.5f), new Vector2(0, 0.5f), new Vector2(490, 0), new Vector2(2, 32));
        UIKit.AddImage(div2, null, new Color(0.35f, 0.75f, 0.50f, 0.28f));

        var gearBtn = SquareIconButton(dock, "GearButton", S.btnGear, null, S, new Color(0.22f, 0.44f, 0.32f, 1f), out _);
        UIKit.PlaceFixed((RectTransform)gearBtn.transform, new Vector2(0, 0.5f), new Vector2(0, 0.5f), new Vector2(500, 0), new Vector2(48, 42));

        var onSp = Single(Prinbles + "/Icon/SoundOn@2x.png");
        var offSp = Single(Prinbles + "/Icon/SoundOff@2x.png");
        var muteBtn = SquareIconButton(dock, "MuteButton", onSp, null, S, new Color(0.22f, 0.44f, 0.32f, 1f), out _);
        UIKit.PlaceFixed((RectTransform)muteBtn.transform, new Vector2(0, 0.5f), new Vector2(0, 0.5f), new Vector2(554, 0), new Vector2(48, 42));
        hud.muteButton = muteBtn;
        hud.muteIcon = muteBtn.transform.Find("Icon")?.GetComponent<Image>();
        hud.soundOnSprite = onSp;
        hud.soundOffSprite = offSp;

        return gearBtn;
    }

    // ------------------------------------------------------------------ 2. BARRA INFERIOR (<= 120px, 3 módulos)
    static void BuildBottomBar(RectTransform root, GameHUD hud, UISpriteSet S, IconRegistry icons)
    {
        var bottom = Panel(root, "BottomBar", S, Surface);
        UIKit.Place(bottom, Vector2.zero, new Vector2(1, 0), Vector2.zero, new Vector2(0, 120));
        var accent = UIKit.NewRect("Accent", bottom);
        UIKit.Place(accent, new Vector2(0, 1), Vector2.one, new Vector2(0, -2.5f), Vector2.zero);
        UIKit.AddImage(accent, null, Emerald);

        // --- Módulo Izquierdo: Botón QUIPU-0 Evolución ---
        var er = UIKit.NewRect("EvolveButton", bottom);
        UIKit.Place(er, Vector2.zero, new Vector2(0, 1), new Vector2(14, 9), new Vector2(344, -9));
        var eb = UIKit.AddButton(er, S.windowHeader, new Color(0.18f, 0.56f, 0.34f, 1f), true);
        UIKit.AddSubtleBorder(er, new Color(0.58f, 1f, 0.65f, 0.35f), 2f);

        var hexR = UIKit.NewRect("Hex", er);
        UIKit.PlaceFixed(hexR, new Vector2(0, 0.5f), new Vector2(0, 0.5f), new Vector2(12, 0), new Vector2(78, 72));
        var hexSprite = icons != null && icons.bubbleMutationSprite != null ? icons.bubbleMutationSprite : S.hexBig;
        var hexImg = UIKit.AddImage(hexR, hexSprite, Color.white); hexImg.preserveAspect = true;

        var title = Txt(er, "Title", "ÁRBOL QUIPU-0", 20, Color.white, TextAnchor.LowerLeft, FontStyle.Bold, new Vector2(0, 0.54f), Vector2.one, new Vector2(100, 0), new Vector2(-10, -8));
        var ol = title.gameObject.AddComponent<Outline>(); ol.effectColor = Color.black; ol.effectDistance = new Vector2(1.5f, -1.5f);
        var pts = Txt(er, "Points", "", 15, Lime, TextAnchor.UpperLeft, FontStyle.Normal, Vector2.zero, new Vector2(1, 0.54f), new Vector2(100, 6), new Vector2(-10, 0));

        var br = UIKit.NewRect("Badge", er);
        UIKit.PlaceFixed(br, Vector2.one, Vector2.one, new Vector2(-6, -6), new Vector2(34, 34));
        var badge = UIKit.AddImage(br, S.hexAlert, Color.white); badge.preserveAspect = true;
        var bt = UIKit.Label(br, "Text", "!", 20, Color.white, TextAnchor.MiddleCenter, FontStyle.Bold);
        hud.evolveButton = eb; hud.codePointsText = pts; hud.badge = badge; hud.badgeText = bt;
        br.gameObject.SetActive(false);

        // --- Módulo Central: Inspector de Departamento (2 columnas limpias) ---
        var rp = Panel(bottom, "RegionPanel", S, SurfaceInset, true, false);
        UIKit.Place(rp, Vector2.zero, Vector2.one, new Vector2(356, 9), new Vector2(-496, -9));
        var content = UIKit.NewRect("Content", rp); UIKit.Stretch(content);
        hud.regionContent = content.gameObject;

        // Columna izquierda del inspector: Nombre + Bioma + Fila auto-compactada de píldoras de estado
        hud.regionNameText = Txt(content, "Name", "", 24, Lime, TextAnchor.LowerLeft, FontStyle.Bold, new Vector2(0, 1), new Vector2(0, 1), new Vector2(16, -34), new Vector2(370, -6));
        hud.regionBiomeText = Txt(content, "Biome", "", 14, MutedText, TextAnchor.MiddleLeft, FontStyle.Normal, new Vector2(0, 1), new Vector2(0, 1), new Vector2(16, -54), new Vector2(370, -34));

        var flagsRow = UIKit.NewRect("FlagsRow", content);
        UIKit.Place(flagsRow, Vector2.zero, new Vector2(0, 0), new Vector2(14, 7), new Vector2(460, 39));
        var hlg = flagsRow.gameObject.AddComponent<HorizontalLayoutGroup>();
        hlg.spacing = 6f;
        hlg.childAlignment = TextAnchor.MiddleLeft;
        hlg.childControlWidth = false;
        hlg.childControlHeight = false;
        hlg.childForceExpandWidth = false;
        hlg.childForceExpandHeight = false;

        string[] flagNames = { "MINA", "PETRÓLEO", "IA", "AEROP.", "FIREWALL", "GREENW." };
        Sprite[] flagIcons = { icons.mineIcon, icons.oilIcon, icons.aiClusterIcon, icons.airportIcon, icons.firewallIcon, icons.bubbleBonoSprite };
        Color[] flagCols = { Gold, new Color(0.95f, 0.72f, 0.45f), new Color(0.86f, 0.66f, 1f), Aqua, new Color(0.45f, 0.82f, 1f), new Color(1f, 0.75f, 0.35f) };
        float[] flagWidths = { 76f, 104f, 58f, 84f, 102f, 96f };
        hud.flagGroups = new GameObject[6];
        for (int i = 0; i < 6; i++)
        {
            var pill = UIKit.NewRect("Flag_" + flagNames[i], flagsRow);
            pill.sizeDelta = new Vector2(flagWidths[i], 26f);
            UIKit.AddImage(pill, S.windowPanel, new Color(0.10f, 0.22f, 0.15f, 0.95f), true);

            var ir = UIKit.NewRect("Icon", pill);
            UIKit.PlaceFixed(ir, new Vector2(0, 0.5f), new Vector2(0, 0.5f), new Vector2(5, 0), new Vector2(18, 18));
            var im = UIKit.AddImage(ir, flagIcons[i], Color.white); im.preserveAspect = true;

            var lr = UIKit.NewRect("Label", pill);
            UIKit.Place(lr, Vector2.zero, Vector2.one, new Vector2(26, 0), new Vector2(-4, 0));
            var lt = UIKit.AddText(lr, flagNames[i], 12, flagCols[i], TextAnchor.MiddleLeft, FontStyle.Bold);
            if (i == 5) hud.bonoText = lt;
            hud.flagGroups[i] = pill.gameObject;
            pill.gameObject.SetActive(false);
        }

        // Separador vertical interno del inspector
        var rDiv = UIKit.NewRect("Divider", content);
        UIKit.Place(rDiv, new Vector2(0, 0), new Vector2(0, 1), new Vector2(468, 12), new Vector2(470, -12));
        UIKit.AddImage(rDiv, null, new Color(0.35f, 0.75f, 0.50f, 0.22f));

        // Columna derecha del inspector: 2 medidores amplios (Conciencia y Restauración/Infraestructura)
        Txt(content, "AwLabel", "CONCIENCIA CIUDADANA", 13, Aqua, TextAnchor.LowerLeft, FontStyle.Bold, new Vector2(0, 1), new Vector2(0, 1), new Vector2(486, -34), new Vector2(750, -12));
        hud.awarenessBar = UIKit.CreateBar(content, "AwarenessBar", S, S.barFillBlue, 16);
        UIKit.PlaceFixed((RectTransform)hud.awarenessBar.transform, new Vector2(0, 1), new Vector2(0, 1), new Vector2(486, -38), new Vector2(272, 34));

        Txt(content, "InfraLabel", "RESTAURACIÓN ECOLÓGICA", 13, Gold, TextAnchor.LowerLeft, FontStyle.Bold, new Vector2(0, 1), new Vector2(0, 1), new Vector2(774, -34), new Vector2(1046, -12));
        hud.infraBar = UIKit.CreateBar(content, "InfraBar", S, S.barFillGold, 16);
        UIKit.PlaceFixed((RectTransform)hud.infraBar.transform, new Vector2(0, 1), new Vector2(0, 1), new Vector2(774, -38), new Vector2(272, 34));

        content.gameObject.SetActive(false);
        hud.noSelectionText = Txt(rp, "NoSelection", "◆  HAZ CLIC EN UN DEPARTAMENTO DEL MAPA PARA VER SU ECOSISTEMA", 19, MutedText, TextAnchor.MiddleCenter, FontStyle.Bold, Vector2.zero, Vector2.one, new Vector2(20, 6), new Vector2(-20, -6));

        // --- Módulo Derecho: Barras Globales Enfrentadas ---
        var gp = Panel(bottom, "GlobalPanel", S, SurfaceInset, true, false);
        UIKit.Place(gp, new Vector2(1, 0), Vector2.one, new Vector2(-484, 9), new Vector2(-14, -9));
        hud.ecnPanelImage = gp.GetComponent<Image>();

        Txt(gp, "RecLabel", "PERÚ RECUPERADO", 13, Lime, TextAnchor.LowerLeft, FontStyle.Bold, new Vector2(0, 1), new Vector2(1, 1), new Vector2(16, -22), new Vector2(-16, -4));
        hud.recoveredBar = UIKit.CreateBar(gp, "RecoveredBar", S, S.barFillGreen, 16);
        UIKit.Place((RectTransform)hud.recoveredBar.transform, new Vector2(0, 1), new Vector2(1, 1), new Vector2(14, -50), new Vector2(-14, -24));

        hud.ecnLabel = Txt(gp, "EcnLabel", "CONTENCIÓN INDUSTRIAL", 13, new Color(1f, 0.62f, 0.58f), TextAnchor.LowerLeft, FontStyle.Bold, new Vector2(0, 1), new Vector2(1, 1), new Vector2(16, -70), new Vector2(-16, -52));
        hud.ecnBar = UIKit.CreateBar(gp, "EcnBar", S, S.barFillRed, 16);
        UIKit.Place((RectTransform)hud.ecnBar.transform, new Vector2(0, 1), new Vector2(1, 1), new Vector2(14, -98), new Vector2(-14, -72));
    }

    // ------------------------------------------------------------------ 3. TOOLTIP FLOTANTE
    static void BuildTooltip(RectTransform root, RegionHoverTooltip tip, UISpriteSet S)
    {
        var p = Panel(root, "RegionTooltip", S, new Color(0.05f, 0.13f, 0.09f, 0.97f), false);
        UIKit.PlaceFixed(p, new Vector2(0.5f, 0.5f), new Vector2(0, 1), Vector2.zero, new Vector2(332, 232));

        var head = UIKit.NewRect("Header", p);
        UIKit.Place(head, new Vector2(0, 1), Vector2.one, new Vector2(6, -38), new Vector2(-6, -6));
        UIKit.AddImage(head, S.windowHeader, HeaderTint, true);
        tip.titleText = UIKit.Label(head, "Title", "", 20, Lime, TextAnchor.MiddleLeft, FontStyle.Bold);
        ((RectTransform)tip.titleText.transform).offsetMin = new Vector2(12, 0);

        tip.infoText = Txt(p, "Info", "", 15, MutedText, TextAnchor.UpperLeft, FontStyle.Normal, new Vector2(0, 1), Vector2.one, new Vector2(14, -84), new Vector2(-14, -42));

        Txt(p, "AwLabel", "CONCIENCIA", 13, Aqua, TextAnchor.LowerLeft, FontStyle.Bold, new Vector2(0, 1), new Vector2(1, 1), new Vector2(14, -104), new Vector2(-14, -86));
        tip.awarenessBar = UIKit.CreateBar(p, "AwBar", S, S.barFillBlue, 15);
        UIKit.Place((RectTransform)tip.awarenessBar.transform, new Vector2(0, 1), new Vector2(1, 1), new Vector2(14, -134), new Vector2(-14, -106));

        Txt(p, "InfraLabel", "RESTAURACIÓN ECOLÓGICA", 13, Gold, TextAnchor.LowerLeft, FontStyle.Bold, new Vector2(0, 1), new Vector2(1, 1), new Vector2(14, -156), new Vector2(-14, -138));
        tip.infraBar = UIKit.CreateBar(p, "InfraBar", S, S.barFillGold, 15);
        UIKit.Place((RectTransform)tip.infraBar.transform, new Vector2(0, 1), new Vector2(1, 1), new Vector2(14, -186), new Vector2(-14, -158));

        tip.statusText = Txt(p, "Status", "", 15, Color.white, TextAnchor.MiddleLeft, FontStyle.Bold, Vector2.zero, new Vector2(1, 0), new Vector2(14, 8), new Vector2(-12, 34));
        tip.panel = p; tip.canvasRect = root;
        p.gameObject.SetActive(false);
    }

    // ------------------------------------------------------------------ 4. ÁRBOL DE EVOLUCIÓN
    static void BuildTree(RectTransform root, EvolutionTreeUI tree, UISpriteSet S)
    {
        var pr = UIKit.NewRect("EvolutionTreePanel", root);
        UIKit.Stretch(pr);
        UIKit.AddImage(pr, null, new Color(0.02f, 0.06f, 0.04f, 1f), false, true);
        tree.sprites = S; tree.panelRoot = pr.gameObject;

        var bg = UIKit.NewRect("Background", pr); UIKit.Stretch(bg);
        UIKit.AddImage(bg, S.treeBackground, new Color(0.24f, 0.42f, 0.30f, 0.55f));
        var shade = UIKit.NewRect("Shade", pr); UIKit.Stretch(shade);
        UIKit.AddImage(shade, null, new Color(0.02f, 0.07f, 0.04f, 0.72f));

        // Barra superior limpia del Árbol
        var topBar = Panel(pr, "HeaderBar", S, Surface, false);
        UIKit.Place(topBar, new Vector2(0, 1), Vector2.one, new Vector2(0, -76), Vector2.zero);

        var ptsPill = Panel(topBar, "PointsPill", S, SurfaceInset, false, false);
        UIKit.PlaceFixed(ptsPill, new Vector2(0, 0.5f), new Vector2(0, 0.5f), new Vector2(28, 0), new Vector2(360, 50));
        var pIcon = UIKit.NewRect("Spark", ptsPill);
        UIKit.PlaceFixed(pIcon, new Vector2(0, 0.5f), new Vector2(0, 0.5f), new Vector2(14, 0), new Vector2(28, 28));
        var pIm = UIKit.AddImage(pIcon, S.popupNatureIcon, Lime); pIm.preserveAspect = true;
        tree.pointsText = Txt(ptsPill, "Points", "", 22, Lime, TextAnchor.MiddleLeft, FontStyle.Bold, Vector2.zero, Vector2.one, new Vector2(52, 0), new Vector2(-12, 0));

        var title = Txt(topBar, "Title", "ÁRBOL DE EVOLUCIÓN  ·  QUIPU-0", 34, Color.white, TextAnchor.MiddleCenter, FontStyle.Bold, Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero);
        var tol = title.gameObject.AddComponent<Outline>(); tol.effectColor = Color.black; tol.effectDistance = new Vector2(2, -2);

        var crossIcon = Single(Prinbles + "/Icon/Cross@2x.png");
        var cb = SquareIconButton(topBar, "CloseButton", crossIcon, null, S, new Color(0.82f, 0.26f, 0.26f, 1f), out _);
        UIKit.PlaceFixed((RectTransform)cb.transform, new Vector2(1, 0.5f), new Vector2(1, 0.5f), new Vector2(-24, 0), new Vector2(52, 50));
        tree.closeButton = cb;

        // Pestañas segmentadas con íconos
        string[] tabs = { "PROPAGACIÓN", "IMPACTO ECOLÓGICO", "RESILIENCIA" };
        Sprite[] tabIcons = { Single(Prinbles + "/Icon/Spark@2x.png"), Single(Prinbles + "/Icon/Heart@2x.png"), Single(Prinbles + "/Icon/Shield@2x.png") };
        tree.tabButtons = new Button[3];
        for (int i = 0; i < 3; i++)
        {
            var b = IconWindowButton(pr, "Tab_" + i, tabs[i], 22, S, tabIcons[i], Color.white);
            UIKit.PlaceFixed((RectTransform)b.transform, new Vector2(0.5f, 1), new Vector2(0.5f, 1), new Vector2(-360 + i * 360, -90), new Vector2(340, 56));
            tree.tabButtons[i] = b;
        }

        // Lienzo de nodos (izquierda) y Panel de Detalle (derecha)
        var area = Panel(pr, "TreeArea", S, new Color(0.03f, 0.08f, 0.05f, 0.86f), false);
        UIKit.Place(area, Vector2.zero, new Vector2(0, 1), new Vector2(32, 32), new Vector2(1372, -162));
        var content = UIKit.NewRect("Content", area);
        UIKit.Stretch(content);
        tree.content = content;

        var dp = Panel(pr, "DetailPanel", S, SurfaceCard);
        UIKit.Place(dp, new Vector2(1, 0), Vector2.one, new Vector2(-524, 32), new Vector2(-32, -162));

        var dHead = UIKit.NewRect("TitleBox", dp);
        UIKit.Place(dHead, new Vector2(0, 1), Vector2.one, new Vector2(16, -92), new Vector2(-16, -16));
        UIKit.AddImage(dHead, S.windowHeader, HeaderTint, true);
        tree.detailTitle = Txt(dHead, "Title", "", 24, Lime, TextAnchor.MiddleLeft, FontStyle.Bold, Vector2.zero, Vector2.one, new Vector2(16, 6), new Vector2(-16, -6));

        var descBox = Panel(dp, "DescBox", S, SurfaceInset, false, false);
        UIKit.Place(descBox, new Vector2(0, 1), Vector2.one, new Vector2(16, -236), new Vector2(-16, -104));
        tree.detailDesc = Txt(descBox, "Desc", "", 19, new Color(0.88f, 0.96f, 0.90f), TextAnchor.MiddleLeft, FontStyle.Italic, Vector2.zero, Vector2.one, new Vector2(16, 10), new Vector2(-16, -10));

        var statsBox = Panel(dp, "StatsBox", S, SurfaceInset, false, false);
        UIKit.Place(statsBox, Vector2.zero, Vector2.one, new Vector2(16, 174), new Vector2(-16, -248));
        tree.detailStats = Txt(statsBox, "Stats", "", 18, Color.white, TextAnchor.UpperLeft, FontStyle.Normal, Vector2.zero, Vector2.one, new Vector2(16, 14), new Vector2(-16, -14));

        var eb = WindowButton(dp, "EvolveButton", "EVOLUCIONAR", 24, S, new Color(0.24f, 0.78f, 0.42f), out var el);
        UIKit.Place((RectTransform)eb.transform, Vector2.zero, new Vector2(1, 0), new Vector2(16, 94), new Vector2(-16, 160));
        var db = WindowButton(dp, "DevolveButton", "REPRIMIR (DEVOLVE)", 20, S, new Color(0.82f, 0.24f, 0.24f), out var dl);
        UIKit.Place((RectTransform)db.transform, Vector2.zero, new Vector2(1, 0), new Vector2(16, 20), new Vector2(-16, 82));
        tree.evolveButton = eb; tree.evolveLabel = el; tree.devolveButton = db; tree.devolveLabel = dl;
        pr.gameObject.SetActive(false);
    }

    // ------------------------------------------------------------------ 5. FLUJO DE JUEGO Y OPCIONES
    static void BuildFlow(RectTransform root, GameFlowUI flow, EvolutionTreeUI tree, Button gear, UISpriteSet S)
    {
        // Banner inicial compacto y elegante (no tapa el mapa)
        var ban = Panel(root, "StartBanner", S, new Color(0.05f, 0.15f, 0.10f, 0.94f), false);
        UIKit.PlaceFixed(ban, new Vector2(0.5f, 1), new Vector2(0.5f, 1), new Vector2(0, -82), new Vector2(980, 86));
        UIKit.Label(ban, "Text", "<size=26><color=#9CFF6A><b>NOVIEMBRE 2030 · IMPACTO INICIAL</b></color></size>\n<size=20>Haz clic en cualquier departamento del Perú para liberar el bio-código <b>QUIPU-0</b></size>", 20, Color.white, TextAnchor.MiddleCenter);
        flow.banner = ban.gameObject;

        // Toast / Popup rápido superior
        var pop = Panel(root, "QuickPopup", S, new Color(0.28f, 0.08f, 0.08f, 0.95f), false);
        UIKit.PlaceFixed(pop, new Vector2(0.5f, 1), new Vector2(0.5f, 1), new Vector2(0, -180), new Vector2(920, 82));
        var cg = pop.gameObject.AddComponent<CanvasGroup>(); cg.blocksRaycasts = false; cg.interactable = false;
        var pt = UIKit.Label(pop, "Text", "", 26, Color.white, TextAnchor.MiddleCenter, FontStyle.Bold);
        var ol = pt.gameObject.AddComponent<Outline>(); ol.effectColor = Color.black; ol.effectDistance = new Vector2(1.5f, -1.5f);
        flow.popup = cg; flow.popupText = pt;

        // Modal de Opciones bien estructurado
        var opt = UIKit.NewRect("OptionsPanel", root); UIKit.Stretch(opt);
        UIKit.AddImage(opt, null, new Color(0.01f, 0.04f, 0.02f, 0.76f), false, true);
        var ow = Panel(opt, "Window", S, SurfaceCard);
        UIKit.PlaceFixed(ow, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(600, 580));

        var oHead = UIKit.NewRect("Header", ow);
        UIKit.Place(oHead, new Vector2(0, 1), Vector2.one, new Vector2(16, -76), new Vector2(-16, -16));
        UIKit.AddImage(oHead, S.windowHeader, HeaderTint, true);
        Txt(oHead, "Title", "PAUSA Y OPCIONES", 28, Lime, TextAnchor.MiddleCenter, FontStyle.Bold, Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero);

        var audioBox = Panel(ow, "AudioBox", S, SurfaceInset, false, false);
        UIKit.PlaceFixed(audioBox, new Vector2(0.5f, 1), new Vector2(0.5f, 1), new Vector2(0, -92), new Vector2(544, 174));
        var soundIcon = Single(Prinbles + "/Icon/SoundOn@2x.png");
        flow.musicSlider = MakeSlider(audioBox, "MusicSlider", "VOLUMEN DE MÚSICA", soundIcon, S, -14);
        flow.sfxSlider = MakeSlider(audioBox, "SfxSlider", "EFECTOS (BURBUJAS Y UI)", soundIcon, S, -94);

        var oc = IconWindowButton(ow, "Continue", "REANUDAR PARTIDA", 24, S, Single(Prinbles + "/Icon/Play@2x.png"), new Color(0.24f, 0.78f, 0.42f));
        UIKit.PlaceFixed((RectTransform)oc.transform, new Vector2(0.5f, 1), new Vector2(0.5f, 1), new Vector2(0, -290), new Vector2(460, 68));

        var orr = IconWindowButton(ow, "Restart", "REINICIAR MAPA", 24, S, Single(Prinbles + "/Icon/Replay@2x.png"), new Color(0.78f, 0.54f, 0.18f));
        UIKit.PlaceFixed((RectTransform)orr.transform, new Vector2(0.5f, 1), new Vector2(0.5f, 1), new Vector2(0, -374), new Vector2(460, 68));

        var omm = IconWindowButton(ow, "MainMenu", "VOLVER AL MENÚ PRINCIPAL", 22, S, Single(Prinbles + "/Icon/Home@2x.png"), new Color(0.76f, 0.26f, 0.26f));
        UIKit.PlaceFixed((RectTransform)omm.transform, new Vector2(0.5f, 1), new Vector2(0.5f, 1), new Vector2(0, -458), new Vector2(460, 68));

        flow.optionsPanel = opt.gameObject;
        flow.optionsContinue = oc;
        flow.optionsRestart = orr;
        flow.optionsMainMenu = omm;
        flow.gearButton = gear;

        // Pantallas finales enmarcadas
        MakeEnd(root, "VictoryPanel", "¡PERÚ RESTAURADO!", "Los 25 departamentos han despertado y sus ecosistemas renacen.", Lime, S.popupNatureIcon, S, out flow.victoryPanel, out flow.victoryStats, out flow.victoryAgain);
        MakeEnd(root, "DefeatPanel", "OPERACIÓN CONTENIDA", "El Protocolo de Contención Industrial tomó el control antes de completar la restauración.", new Color(1f, 0.36f, 0.36f), S.popupAlertIcon, S, out flow.defeatPanel, out flow.defeatStats, out flow.defeatAgain);
    }

    static void MakeEnd(RectTransform root, string name, string title, string sub, Color col, Sprite icon, UISpriteSet S, out GameObject panel, out Text stats, out Button again)
    {
        var p = UIKit.NewRect(name, root); UIKit.Stretch(p);
        UIKit.AddImage(p, null, new Color(0.01f, 0.04f, 0.02f, 0.88f), false, true);

        var card = Panel(p, "Card", S, SurfaceCard);
        UIKit.PlaceFixed(card, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(820, 580));

        var ir = UIKit.NewRect("Emblem", card);
        UIKit.PlaceFixed(ir, new Vector2(0.5f, 1), new Vector2(0.5f, 1), new Vector2(0, -24), new Vector2(68, 68));
        var im = UIKit.AddImage(ir, icon, col); im.preserveAspect = true;

        var t = Txt(card, "Title", title, 56, col, TextAnchor.MiddleCenter, FontStyle.Bold, new Vector2(0, 1), Vector2.one, new Vector2(30, -166), new Vector2(-30, -96));
        var ol = t.gameObject.AddComponent<Outline>(); ol.effectColor = Color.black; ol.effectDistance = new Vector2(2.5f, -2.5f);
        Txt(card, "Sub", sub, 22, MutedText, TextAnchor.MiddleCenter, FontStyle.Italic, new Vector2(0, 1), Vector2.one, new Vector2(40, -214), new Vector2(-40, -166));

        var win = Panel(card, "StatsWindow", S, SurfaceInset, false, false);
        UIKit.PlaceFixed(win, new Vector2(0.5f, 1), new Vector2(0.5f, 1), new Vector2(0, -230), new Vector2(700, 210));
        stats = UIKit.Label(win, "Stats", "", 26, Color.white, TextAnchor.MiddleCenter);
        stats.lineSpacing = 1.25f;
        ((RectTransform)stats.transform).offsetMin = new Vector2(24, 14);
        ((RectTransform)stats.transform).offsetMax = new Vector2(-24, -14);

        again = IconWindowButton(card, "PlayAgain", "JUGAR DE NUEVO", 28, S, Single(Prinbles + "/Icon/Replay@2x.png"), new Color(0.26f, 0.80f, 0.44f));
        UIKit.PlaceFixed((RectTransform)again.transform, new Vector2(0.5f, 0), new Vector2(0.5f, 0), new Vector2(0, 28), new Vector2(440, 78));
        panel = p.gameObject;
        p.gameObject.SetActive(false);
    }

    // ------------------------------------------------------------------ 6. POPUPS NARRATIVOS
    static void BuildEventPopup(RectTransform root, EventPopupUI ui, UISpriteSet S)
    {
        var overlay = UIKit.NewRect("EventPopupModal", root); UIKit.Stretch(overlay);
        UIKit.AddImage(overlay, null, new Color(0.01f, 0.04f, 0.02f, 0.74f), false, true);
        var win = Panel(overlay, "Window", S, SurfaceCard);
        UIKit.PlaceFixed(win, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(800, 410));

        var head = UIKit.NewRect("Header", win);
        UIKit.Place(head, new Vector2(0, 1), Vector2.one, new Vector2(18, -86), new Vector2(-18, -16));
        UIKit.AddImage(head, S.windowHeader, HeaderTint, true);

        var ir = UIKit.NewRect("Icon", head);
        UIKit.PlaceFixed(ir, new Vector2(0, 0.5f), new Vector2(0, 0.5f), new Vector2(18, 0), new Vector2(44, 44));
        var iconImg = UIKit.AddImage(ir, S.popupNatureIcon, Lime); iconImg.preserveAspect = true;

        var title = Txt(head, "Title", "", 24, Color.white, TextAnchor.MiddleLeft, FontStyle.Bold, Vector2.zero, Vector2.one, new Vector2(76, 0), new Vector2(-18, 0));
        var tol = title.gameObject.AddComponent<Outline>(); tol.effectColor = Color.black; tol.effectDistance = new Vector2(1.5f, -1.5f);

        var bodyBox = Panel(win, "BodyBox", S, SurfaceInset, false, false);
        UIKit.Place(bodyBox, Vector2.zero, Vector2.one, new Vector2(24, 108), new Vector2(-24, -100));
        var body = Txt(bodyBox, "Body", "", 22, new Color(0.90f, 0.98f, 0.92f), TextAnchor.MiddleCenter, FontStyle.Normal, Vector2.zero, Vector2.one, new Vector2(28, 14), new Vector2(-28, -14));
        body.lineSpacing = 1.2f;

        var cont = IconWindowButton(win, "ContinueButton", "CONTINUAR", 26, S, Single(Prinbles + "/Icon/Play@2x.png"), new Color(0.26f, 0.80f, 0.44f));
        UIKit.PlaceFixed((RectTransform)cont.transform, new Vector2(0.5f, 0), new Vector2(0.5f, 0), new Vector2(0, 20), new Vector2(340, 68));

        ui.panelRoot = overlay.gameObject;
        ui.windowRect = win;
        ui.titleText = title;
        ui.bodyText = body;
        ui.iconImage = iconImg;
        ui.continueButton = cont;
        ui.natureIcon = S.popupNatureIcon;
        ui.containmentIcon = S.popupAlertIcon;
        overlay.gameObject.SetActive(false);
    }

    static Slider MakeSlider(RectTransform parent, string name, string label, Sprite icon, UISpriteSet S, float yTop)
    {
        var row = UIKit.NewRect(name, parent);
        UIKit.PlaceFixed(row, new Vector2(0.5f, 1), new Vector2(0.5f, 1), new Vector2(0, yTop), new Vector2(496, 66));

        var ir = UIKit.NewRect("Icon", row);
        UIKit.PlaceFixed(ir, new Vector2(0, 1), new Vector2(0, 1), new Vector2(0, -4), new Vector2(22, 22));
        var im = UIKit.AddImage(ir, icon, Lime); im.preserveAspect = true;

        Txt(row, "Label", label, 16, MutedText, TextAnchor.MiddleLeft, FontStyle.Bold, new Vector2(0, 1), Vector2.one, new Vector2(30, -28), Vector2.zero);

        var sr = UIKit.NewRect("Slider", row);
        UIKit.Place(sr, Vector2.zero, new Vector2(1, 0), new Vector2(2, 6), new Vector2(-2, 28));
        var sl = sr.gameObject.AddComponent<Slider>();
        sl.minValue = 0f; sl.maxValue = 1f; sl.value = 0.75f;

        var bg = UIKit.NewRect("Background", sr); UIKit.Stretch(bg);
        UIKit.AddImage(bg, S.windowPanel, new Color(0.02f, 0.05f, 0.03f, 1f), true);

        var fillArea = UIKit.NewRect("Fill Area", sr);
        UIKit.Place(fillArea, Vector2.zero, Vector2.one, new Vector2(4, 4), new Vector2(-4, -4));
        var fill = UIKit.NewRect("Fill", fillArea); UIKit.Stretch(fill);
        UIKit.AddImage(fill, null, Emerald);

        var handleArea = UIKit.NewRect("Handle Slide Area", sr);
        UIKit.Place(handleArea, Vector2.zero, Vector2.one, new Vector2(10, 0), new Vector2(-10, 0));
        var handle = UIKit.NewRect("Handle", handleArea);
        UIKit.PlaceFixed(handle, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(24, 30));
        var handleImg = UIKit.AddImage(handle, S.circleBacking, Lime, true, true);

        sl.fillRect = fill; sl.handleRect = handle; sl.targetGraphic = handleImg;
        return sl;
    }

    // ------------------------------------------------------------------ 7. MENÚ DE INICIO "PERÚ 2030"
    static void BuildMainMenu(RectTransform root, MainMenuUI menu, UISpriteSet S)
    {
        var mr = UIKit.NewRect("MainMenuPanel", root); UIKit.Stretch(mr);
        UIKit.AddImage(mr, null, new Color(0.02f, 0.08f, 0.04f, 1f), false, true);

        var bgR = UIKit.NewRect("Background", mr); UIKit.Stretch(bgR);
        var bgImg = UIKit.AddImage(bgR, S.mainMenuBg, Color.white);
        bgImg.preserveAspect = true;
        var arf = bgR.gameObject.AddComponent<AspectRatioFitter>();
        arf.aspectMode = AspectRatioFitter.AspectMode.EnvelopeParent;
        arf.aspectRatio = S.mainMenuBg != null ? S.mainMenuBg.rect.width / Mathf.Max(1f, S.mainMenuBg.rect.height) : 16f / 9f;

        // Viñeta esmeralda profunda para máximo contraste de las tarjetas
        var shade = UIKit.NewRect("Shade", mr); UIKit.Stretch(shade);
        UIKit.AddImage(shade, null, new Color(0.02f, 0.08f, 0.04f, 0.68f));

        // Franjas decorativas superior e inferior estilo consola satelital
        var topTrim = UIKit.NewRect("TopTrim", mr);
        UIKit.Place(topTrim, new Vector2(0, 1), Vector2.one, new Vector2(0, -6), Vector2.zero);
        UIKit.AddImage(topTrim, null, Emerald);
        var botTrim = UIKit.NewRect("BotTrim", mr);
        UIKit.Place(botTrim, Vector2.zero, new Vector2(1, 0), Vector2.zero, new Vector2(0, 6));
        UIKit.AddImage(botTrim, null, Emerald);

        var starSprite = Single(Prinbles + "/Star/Active@2x.png");
        var sparkSprite = Single(Prinbles + "/Icon/Spark@2x.png");
        var shieldSprite = Single(Prinbles + "/Icon/Shield@2x.png");
        var heartSprite = Single(Prinbles + "/Icon/Heart@2x.png");

        // --- Tarjeta Principal Izquierda: Marca y Acciones Bien Jerarquizadas ---
        var card = Panel(mr, "MenuCard", S, SurfaceCard);
        UIKit.PlaceFixed(card, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(-310, 0), new Vector2(620, 620));

        // Cresta de íconos + etiqueta superior
        for (int i = -1; i <= 1; i++)
        {
            var sr = UIKit.NewRect("Emblem_" + (i + 1), card);
            UIKit.PlaceFixed(sr, new Vector2(0.5f, 1), new Vector2(0.5f, 1), new Vector2(i * 54, -28), new Vector2(i == 0 ? 46 : 30, i == 0 ? 46 : 30));
            var im = UIKit.AddImage(sr, i == 0 ? sparkSprite : starSprite, i == 0 ? Lime : Gold);
            im.preserveAspect = true;
        }

        Txt(card, "Kicker", "SIMULADOR ESTRATÉGICO BIOTECNOLÓGICO", 14, Aqua, TextAnchor.MiddleCenter, FontStyle.Bold, new Vector2(0, 1), Vector2.one, new Vector2(20, -108), new Vector2(-20, -82));

        var t = Txt(card, "Title", "PERÚ 2030", 80, Lime, TextAnchor.MiddleCenter, FontStyle.Bold, new Vector2(0, 1), Vector2.one, new Vector2(20, -202), new Vector2(-20, -106));
        var tol = t.gameObject.AddComponent<Outline>(); tol.effectColor = Color.black; tol.effectDistance = new Vector2(3, -3);

        var titleLine = UIKit.NewRect("TitleDivider", card);
        UIKit.PlaceFixed(titleLine, new Vector2(0.5f, 1), new Vector2(0.5f, 1), new Vector2(0, -210), new Vector2(320, 2.5f));
        UIKit.AddImage(titleLine, null, new Color(0.56f, 1f, 0.44f, 0.45f));

        Txt(card, "Subtitle", "Restauración Ecológica Nacional  ·  QUIPU-0", 22, MutedText, TextAnchor.MiddleCenter, FontStyle.Italic, new Vector2(0, 1), Vector2.one, new Vector2(20, -254), new Vector2(-20, -216));

        // Pila de botones proporcionada y jerarquizada
        var play = IconWindowButton(card, "PlayButton", "INICIAR PARTIDA", 30, S, Single(Prinbles + "/Icon/Play@2x.png"), new Color(0.24f, 0.82f, 0.44f));
        UIKit.PlaceFixed((RectTransform)play.transform, new Vector2(0.5f, 1), new Vector2(0.5f, 1), new Vector2(0, -292), new Vector2(430, 80));

        var how = IconWindowButton(card, "HowToPlayButton", "GUÍA TÁCTICA", 24, S, Single(Prinbles + "/Icon/Levels@2x.png"), new Color(0.18f, 0.56f, 0.38f));
        UIKit.PlaceFixed((RectTransform)how.transform, new Vector2(0.5f, 1), new Vector2(0.5f, 1), new Vector2(0, -392), new Vector2(430, 68));

        var btnSep = UIKit.NewRect("BtnSep", card);
        UIKit.PlaceFixed(btnSep, new Vector2(0.5f, 1), new Vector2(0.5f, 1), new Vector2(0, -480), new Vector2(360, 1.5f));
        UIKit.AddImage(btnSep, null, new Color(1f, 1f, 1f, 0.10f));

        var quit = IconWindowButton(card, "QuitButton", "SALIR DEL JUEGO", 22, S, Single(Prinbles + "/Icon/Cross@2x.png"), new Color(0.68f, 0.24f, 0.24f));
        UIKit.PlaceFixed((RectTransform)quit.transform, new Vector2(0.5f, 1), new Vector2(0.5f, 1), new Vector2(0, -502), new Vector2(430, 62));

        // --- Tarjeta Derecha: Expediente del Guardián y Récords ---
        var prof = Panel(mr, "ProfileCard", S, SurfaceCard);
        UIKit.PlaceFixed(prof, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(326, 0), new Vector2(580, 620));

        var pHead = UIKit.NewRect("Header", prof);
        UIKit.Place(pHead, new Vector2(0, 1), Vector2.one, new Vector2(18, -82), new Vector2(-18, -18));
        UIKit.AddImage(pHead, S.windowHeader, HeaderTint, true);
        var pStar = UIKit.NewRect("Star", pHead);
        UIKit.PlaceFixed(pStar, new Vector2(0, 0.5f), new Vector2(0, 0.5f), new Vector2(16, 0), new Vector2(36, 36));
        var pStarImg = UIKit.AddImage(pStar, starSprite, Gold); pStarImg.preserveAspect = true;
        Txt(pHead, "Title", "EXPEDIENTE Y RÉCORDS", 24, Color.white, TextAnchor.MiddleLeft, FontStyle.Bold, Vector2.zero, Vector2.one, new Vector2(64, 0), new Vector2(-14, 0));

        menu.rankLevelText = Txt(prof, "RankLevel", "NIVEL 1", 24, Color.white, TextAnchor.MiddleCenter, FontStyle.Bold, new Vector2(0, 1), Vector2.one, new Vector2(20, -134), new Vector2(-20, -94));
        menu.xpText = Txt(prof, "XPText", "EXPERIENCIA: 0 XP", 17, MutedText, TextAnchor.MiddleCenter, FontStyle.Normal, new Vector2(0, 1), Vector2.one, new Vector2(20, -166), new Vector2(-20, -136));
        menu.xpBar = UIKit.CreateBar(prof, "XPBar", S, S.barFillGreen, 16);
        UIKit.PlaceFixed((RectTransform)menu.xpBar.transform, new Vector2(0.5f, 1), new Vector2(0.5f, 1), new Vector2(0, -176), new Vector2(490, 32));

        var recBox = Panel(prof, "RecordsBox", S, SurfaceInset, false, false);
        UIKit.Place(recBox, Vector2.zero, Vector2.one, new Vector2(22, 134), new Vector2(-22, -226));
        menu.recordsText = Txt(recBox, "RecordsText", "", 20, Color.white, TextAnchor.MiddleLeft, FontStyle.Normal, Vector2.zero, Vector2.one, new Vector2(26, 16), new Vector2(-26, -16));

        // 3 Tarjetitas inferiores de Pilares Estratégicos
        Sprite[] pilIc = { sparkSprite, heartSprite, shieldSprite };
        string[] pilTx = { "PROPAGACIÓN", "ECOLOGÍA", "RESILIENCIA" };
        for (int i = 0; i < 3; i++)
        {
            var pr = Panel(prof, "Pillar_" + i, S, SurfaceInset, false, false);
            UIKit.PlaceFixed(pr, new Vector2(0.5f, 0), new Vector2(0.5f, 0), new Vector2(-182 + i * 182, 22), new Vector2(168, 94));
            var pi = UIKit.NewRect("Icon", pr);
            UIKit.PlaceFixed(pi, new Vector2(0.5f, 1), new Vector2(0.5f, 1), new Vector2(0, -14), new Vector2(36, 36));
            var pim = UIKit.AddImage(pi, pilIc[i], Lime); pim.preserveAspect = true;
            Txt(pr, "Label", pilTx[i], 14, MutedText, TextAnchor.LowerCenter, FontStyle.Bold, Vector2.zero, Vector2.one, new Vector2(4, 10), new Vector2(-4, 0));
        }

        // Modal Guía Táctica (Cómo Jugar)
        var htp = UIKit.NewRect("HowToPlayPanel", mr); UIKit.Stretch(htp);
        UIKit.AddImage(htp, null, new Color(0.01f, 0.04f, 0.02f, 0.80f), false, true);
        var hw = Panel(htp, "Window", S, SurfaceCard);
        UIKit.PlaceFixed(hw, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(920, 560));

        var hHead = UIKit.NewRect("Header", hw);
        UIKit.Place(hHead, new Vector2(0, 1), Vector2.one, new Vector2(18, -82), new Vector2(-18, -18));
        UIKit.AddImage(hHead, S.windowHeader, HeaderTint, true);
        Txt(hHead, "Title", "GUÍA TÁCTICA  ·  OPERACIÓN QUIPU-0", 26, Lime, TextAnchor.MiddleCenter, FontStyle.Bold, Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero);

        var hBodyBox = Panel(hw, "BodyBox", S, SurfaceInset, false, false);
        UIKit.Place(hBodyBox, Vector2.zero, Vector2.one, new Vector2(24, 106), new Vector2(-24, -98));
        var hBody = Txt(hBodyBox, "Body",
            "<color=#9CFF6A><b>1. IMPACTO INICIAL:</b></color> Haz clic sobre cualquier departamento del Perú para germinar el bio-código QUIPU-0.\n\n" +
            "<color=#66E6FF><b>2. BURBUJAS TÁCTICAS:</b></color> Revienta burbujas en el mapa para recolectar Puntos de Código (+4/+6/+8), neutralizar campañas de Greenwashing (-3% Contención) y frenar vuelos logísticos.\n\n" +
            "<color=#FFD86B><b>3. ÁRBOL DE EVOLUCIÓN:</b></color> Invierte tus puntos en <b>Propagación</b>, <b>Impacto Ecológico</b> y <b>Resiliencia</b>. Cuidado: atacar Clústeres IA muy pronto dispara la alerta de contención.\n\n" +
            "<color=#58F28C><b>4. VICTORIA Y RANGO:</b></color> Lleva las 25 regiones al 100% de restauración antes de que la Contención Industrial alcance el 100% para subir de nivel y guardar tu récord.",
            20, Color.white, TextAnchor.MiddleLeft, FontStyle.Normal, Vector2.zero, Vector2.one, new Vector2(28, 18), new Vector2(-28, -18));
        hBody.lineSpacing = 1.15f;

        var closeHtp = IconWindowButton(hw, "CloseButton", "ENTENDIDO", 26, S, Single(Prinbles + "/Icon/Play@2x.png"), new Color(0.26f, 0.80f, 0.44f));
        UIKit.PlaceFixed((RectTransform)closeHtp.transform, new Vector2(0.5f, 0), new Vector2(0.5f, 0), new Vector2(0, 20), new Vector2(320, 68));
        htp.gameObject.SetActive(false);

        menu.menuRoot = mr.gameObject;
        menu.howToPlayPanel = htp.gameObject;
        menu.playButton = play;
        menu.howToPlayButton = how;
        menu.closeHowToPlayButton = closeHtp;
        menu.quitButton = quit;

        var onSp = Single(Prinbles + "/Icon/SoundOn@2x.png");
        var offSp = Single(Prinbles + "/Icon/SoundOff@2x.png");
        var mBtn = SquareIconButton(mr, "MuteButton", onSp, null, S, new Color(0.18f, 0.42f, 0.28f, 0.96f), out _);
        UIKit.PlaceFixed((RectTransform)mBtn.transform, Vector2.one, Vector2.one, new Vector2(-28, -28), new Vector2(62, 62));
        menu.muteButton = mBtn;
        menu.muteIcon = mBtn.transform.Find("Icon")?.GetComponent<Image>();
        menu.soundOnSprite = onSp;
        menu.soundOffSprite = offSp;

        // Popover regulador de volumen debajo del botón de sonido
        var pop = Panel(mr, "AudioPopover", S, SurfaceCard);
        UIKit.PlaceFixed(pop, Vector2.one, Vector2.one, new Vector2(-28, -98), new Vector2(360, 242));
        var ms = MakeSlider(pop, "MenuMusicSlider", "MÚSICA", onSp, S, -14);
        UIKit.PlaceFixed((RectTransform)ms.transform.parent, new Vector2(0.5f, 1), new Vector2(0.5f, 1), new Vector2(0, -14), new Vector2(320, 64));
        var ss = MakeSlider(pop, "MenuSfxSlider", "EFECTOS", onSp, S, -88);
        UIKit.PlaceFixed((RectTransform)ss.transform.parent, new Vector2(0.5f, 1), new Vector2(0.5f, 1), new Vector2(0, -88), new Vector2(320, 64));
        var muteAll = WindowButton(pop, "MuteAllButton", "SILENCIAR TODO", 18, S, new Color(0.68f, 0.26f, 0.26f), out var muteAllTxt);
        UIKit.PlaceFixed((RectTransform)muteAll.transform, new Vector2(0.5f, 0), new Vector2(0.5f, 0), new Vector2(0, 16), new Vector2(316, 48));
        pop.gameObject.SetActive(false);

        menu.audioPopover = pop.gameObject;
        menu.musicSlider = ms;
        menu.sfxSlider = ss;
        menu.muteAllButton = muteAll;
        menu.muteAllLabel = muteAllTxt;

        mr.gameObject.SetActive(true);
    }
}
#endif
