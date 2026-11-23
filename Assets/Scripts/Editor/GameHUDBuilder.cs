#if UNITY_EDITOR
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

/// <summary>Construye GameHUDCanvas completo (HUD, tooltip, árbol de evolución, flujo de juego) y lo guarda en la escena.</summary>
public static class GameHUDBuilder
{
    const string UiDir = "Assets/Sprites/UI";
    const string SetPath = "Assets/Data/UISpriteSet.asset";

    static readonly Color Dark = new Color(0.10f, 0.16f, 0.22f, 0.96f);
    static readonly Color DarkDeep = new Color(0.05f, 0.09f, 0.14f, 1f);
    static readonly Color Lime = new Color(0.62f, 1f, 0.35f);
    static readonly Color Cyan = new Color(0.4f, 0.88f, 1f);
    static readonly Color Zero = new Color(0, 0, 0, 0);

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
        const string btn = "bbd58476-52f4-416f-abb5-1143feecbc01-removebg-preview.png";
        const string btnP = "bbd58476-52f4-416f-abb5-1143feecbc01-removebg-preview_";

        var set = AssetDatabase.LoadAssetAtPath<UISpriteSet>(SetPath);
        if (set == null) { set = ScriptableObject.CreateInstance<UISpriteSet>(); AssetDatabase.CreateAsset(set, SetPath); }

        set.barTrack = Single(UiDir + "/Generated/bar_track.png");
        set.barFillBlue = Single(UiDir + "/Generated/bar_fill_blue.png");
        set.barFillGreen = Single(UiDir + "/Generated/bar_fill_green.png");
        set.barFillGold = Single(UiDir + "/Generated/bar_fill_gold.png");
        set.barFillRed = Single(UiDir + "/Generated/bar_fill_red.png");

        set.circleBacking = AssetDatabase.GetBuiltinExtraResource<Sprite>("UI/Skin/Knob.psd");
        set.btnPlay = Sheet(btn, btnP, 1);
        set.btnPause = Sheet(btn, btnP, 2);
        set.btnFast = Sheet(btn, btnP, 8);     // fast-forward
        set.btnFaster = Sheet(btn, btnP, 6);   // skip-end
        set.btnGear = Sheet(btn, btnP, 34);
        set.btnRestart = Sheet(btn, btnP, 22);

        set.hexLocked = Sheet(hex, hexP, 9);
        set.hexAvailable = Sheet(hex, hexP, 13);
        set.hexEvolvedGreen = Sheet(hex, hexP, 2);
        set.hexEvolvedGold = Sheet(hex, hexP, 16);
        set.hexHalo = Sheet(hex, hexP, 13);
        set.hexBig = Sheet(hex, hexP, 4);
        set.hexAlert = Sheet(hex, hexP, 14);

        set.windowPanel = Single(UiDir + "/Window_Base.png");
        set.windowHeader = Single(UiDir + "/Window_Header.png");
        set.windowButton = Single(UiDir + "/Windows_Button.png");
        set.windowButtonPressed = Single(UiDir + "/Windows_Button_Pressed.png");
        set.treeBackground = Single(UiDir + "/Background.jpg");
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

    // ------------------------------------------------------------------ helpers de construcción
    static Button CircleButton(RectTransform parent, string name, Sprite icon, UISpriteSet S, out Image backing)
    {
        var r = UIKit.NewRect(name, parent);
        var b = UIKit.AddButton(r, S.circleBacking, new Color(0.8f, 0.86f, 0.92f), false);
        backing = (Image)b.targetGraphic;
        var ir = UIKit.NewRect("Icon", r);
        UIKit.Place(ir, Vector2.zero, Vector2.one, new Vector2(2, 2), new Vector2(-2, -2));
        UIKit.AddImage(ir, icon, Color.white);
        return b;
    }

    static Button WindowButton(RectTransform parent, string name, string label, int size, UISpriteSet S, Color tint, out Text text)
    {
        var r = UIKit.NewRect(name, parent);
        var b = UIKit.AddButton(r, S.windowButton, tint, true);
        b.transition = Selectable.Transition.SpriteSwap;
        var ss = b.spriteState; ss.pressedSprite = S.windowButtonPressed; b.spriteState = ss;
        text = UIKit.Label(r, "Label", label, size, Color.white, TextAnchor.MiddleCenter, FontStyle.Bold);
        var ol = text.gameObject.AddComponent<Outline>(); ol.effectColor = new Color(0, 0, 0, 0.9f); ol.effectDistance = new Vector2(1.5f, -1.5f);
        var cb = b.colors; cb.normalColor = Color.white; cb.highlightedColor = new Color(1.1f, 1.1f, 1.1f); b.colors = cb;
        return b;
    }

    static RectTransform Panel(RectTransform parent, string name, UISpriteSet S, Color tint, bool raycast = true)
    {
        var r = UIKit.NewRect(name, parent);
        UIKit.AddImage(r, S.windowPanel, tint, true, raycast);
        return r;
    }

    static Text Txt(RectTransform parent, string name, string t, int size, Color c, TextAnchor a, FontStyle f, Vector2 aMin, Vector2 aMax, Vector2 oMin, Vector2 oMax)
    {
        var r = UIKit.NewRect(name, parent);
        UIKit.Place(r, aMin, aMax, oMin, oMax);
        return UIKit.AddText(r, t, size, c, a, f);
    }

    // ------------------------------------------------------------------ build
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
        canvas.renderMode = RenderMode.ScreenSpaceOverlay; canvas.sortingOrder = 100;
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
        hud.sprites = S; hud.icons = icons; hud.tree = tree;

        var gear = BuildTopBar(root, hud, S);
        BuildBottomBar(root, hud, S, icons);
        BuildTooltip(root, tip, S);
        BuildTree(root, tree, S);
        BuildFlow(root, flow, tree, gear, S);
        flow.tree = tree;

        EnsureEventSystem();
        EditorUtility.SetDirty(cgo);

        var scene = SceneManager.GetActiveScene();
        EditorBuildSettings.scenes = new[] { new EditorBuildSettingsScene(scene.path, true) }
            .Concat(EditorBuildSettings.scenes.Where(s => s.path != scene.path)).ToArray();
        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveOpenScenes();
        Debug.Log("[QUIPU-0] GameHUDCanvas construido y escena guardada.");
    }

    static void EnsureEventSystem()
    {
        var es = Object.FindAnyObjectByType<EventSystem>();
        GameObject go;
        if (es == null) go = new GameObject("EventSystem", typeof(EventSystem));
        else go = es.gameObject;
        var legacy = go.GetComponent<StandaloneInputModule>();
        if (legacy != null) Object.DestroyImmediate(legacy);
        var mod = go.GetComponent<InputSystemUIInputModule>();
        if (mod == null) mod = go.AddComponent<InputSystemUIInputModule>();
        mod.AssignDefaultActions();
        EditorUtility.SetDirty(go);
    }

    // ------------------------------------------------------------------ barra superior
    static Button BuildTopBar(RectTransform root, GameHUD hud, UISpriteSet S)
    {
        var top = Panel(root, "TopBar", S, Dark);
        UIKit.Place(top, new Vector2(0, 1), new Vector2(1, 1), new Vector2(0, -76), Vector2.zero);
        var accent = UIKit.NewRect("Accent", top);
        UIKit.Place(accent, Vector2.zero, new Vector2(1, 0), Vector2.zero, new Vector2(0, 3));
        UIKit.AddImage(accent, null, Cyan);

        // News ticker
        var tick = Panel(top, "NewsTicker", S, DarkDeep, false);
        UIKit.Place(tick, Vector2.zero, new Vector2(0, 1), new Vector2(16, 10), new Vector2(1240, -10));
        var tag = UIKit.NewRect("Tag", tick);
        UIKit.Place(tag, Vector2.zero, new Vector2(0, 1), new Vector2(4, 4), new Vector2(150, -4));
        UIKit.AddImage(tag, null, new Color(0.75f, 0.1f, 0.1f));
        UIKit.Label(tag, "Text", "NOTICIAS", 22, Color.white, TextAnchor.MiddleCenter, FontStyle.Bold);
        var vp = UIKit.NewRect("Viewport", tick);
        UIKit.Place(vp, Vector2.zero, Vector2.one, new Vector2(160, 0), new Vector2(-10, 0));
        vp.gameObject.AddComponent<RectMask2D>();
        var hr = UIKit.NewRect("Headline", vp);
        UIKit.PlaceFixed(hr, new Vector2(0, 0.5f), new Vector2(0, 0.5f), Vector2.zero, new Vector2(1000, 40));
        var nt = UIKit.AddText(hr, "...", 26, new Color(0.88f, 1f, 0.88f), TextAnchor.MiddleLeft);
        nt.horizontalOverflow = HorizontalWrapMode.Overflow;
        hud.newsText = nt; hud.newsViewport = vp;

        // Fecha
        var dr = UIKit.NewRect("Date", top);
        UIKit.PlaceFixed(dr, new Vector2(1, 0.5f), new Vector2(1, 0.5f), new Vector2(-372, 0), new Vector2(300, 50));
        hud.dateText = UIKit.AddText(dr, "01 NOV 2030", 28, Lime, TextAnchor.MiddleRight, FontStyle.Bold);

        // Botones de velocidad (de derecha a izquierda: engranaje, 3x, 2x, 1x, pausa)
        var gearBtn = CircleButton(top, "GearButton", S.btnGear, S, out _);
        UIKit.PlaceFixed((RectTransform)gearBtn.transform, new Vector2(1, 0.5f), new Vector2(1, 0.5f), new Vector2(-16, 0), new Vector2(58, 58));

        Sprite[] ic = { S.btnPause, S.btnPlay, S.btnFast, S.btnFaster };
        string[] nm = { "Pause", "Speed1x", "Speed2x", "Speed3x" };
        hud.speedButtons = new Button[4]; hud.speedBackings = new Image[4];
        for (int i = 0; i < 4; i++)
        {
            var b = CircleButton(top, nm[i], ic[i], S, out var back);
            UIKit.PlaceFixed((RectTransform)b.transform, new Vector2(1, 0.5f), new Vector2(1, 0.5f), new Vector2(-84 - (3 - i) * 68, 0), new Vector2(58, 58));
            hud.speedButtons[i] = b; hud.speedBackings[i] = back;
        }
        return gearBtn;
    }

    // ------------------------------------------------------------------ barra inferior
    static void BuildBottomBar(RectTransform root, GameHUD hud, UISpriteSet S, IconRegistry icons)
    {
        var bottom = Panel(root, "BottomBar", S, Dark);
        UIKit.Place(bottom, Vector2.zero, new Vector2(1, 0), Vector2.zero, new Vector2(0, 200));
        var accent = UIKit.NewRect("Accent", bottom);
        UIKit.Place(accent, new Vector2(0, 1), Vector2.one, new Vector2(0, -3), Vector2.zero);
        UIKit.AddImage(accent, null, Cyan);

        // --- Izquierda: botón QUIPU-0
        var er = UIKit.NewRect("EvolveButton", bottom);
        UIKit.Place(er, Vector2.zero, new Vector2(0, 1), new Vector2(16, 10), new Vector2(396, -10));
        var eb = UIKit.AddButton(er, S.windowButton, new Color(0.12f, 0.35f, 0.4f), true);
        var hexR = UIKit.NewRect("Hex", er);
        UIKit.PlaceFixed(hexR, new Vector2(0, 0.5f), new Vector2(0, 0.5f), new Vector2(14, 0), new Vector2(150, 132));
        var hexImg = UIKit.AddImage(hexR, S.hexBig, Color.white); hexImg.preserveAspect = true;
        var title = Txt(er, "Title", "QUIPU-0\nEVOLUCIÓN", 30, Color.white, TextAnchor.MiddleLeft, FontStyle.Bold, new Vector2(0, 0.5f), Vector2.one, new Vector2(176, 0), new Vector2(-8, -12));
        var ol = title.gameObject.AddComponent<Outline>(); ol.effectColor = Color.black; ol.effectDistance = new Vector2(2, -2);
        var pts = Txt(er, "Points", "", 18, Lime, TextAnchor.MiddleLeft, FontStyle.Normal, Vector2.zero, new Vector2(1, 0.5f), new Vector2(176, 12), new Vector2(-8, 0));
        var br = UIKit.NewRect("Badge", er);
        UIKit.PlaceFixed(br, Vector2.one, Vector2.one, new Vector2(-6, -6), new Vector2(54, 48));
        var badge = UIKit.AddImage(br, S.hexAlert, Color.white); badge.preserveAspect = true;
        var bt = UIKit.Label(br, "Text", "!", 28, Color.white, TextAnchor.MiddleCenter, FontStyle.Bold);
        hud.evolveButton = eb; hud.codePointsText = pts; hud.badge = badge; hud.badgeText = bt;
        br.gameObject.SetActive(false);

        // --- Centro: panel de departamento
        var rp = Panel(bottom, "RegionPanel", S, DarkDeep);
        UIKit.Place(rp, Vector2.zero, Vector2.one, new Vector2(410, 6), new Vector2(-590, -8));
        var content = UIKit.NewRect("Content", rp); UIKit.Stretch(content);
        hud.regionContent = content.gameObject;

        hud.regionNameText = Txt(content, "Name", "", 32, Lime, TextAnchor.UpperLeft, FontStyle.Bold, new Vector2(0, 1), new Vector2(0.45f, 1), new Vector2(16, -44), new Vector2(0, -6));
        hud.regionBiomeText = Txt(content, "Biome", "", 19, Cyan, TextAnchor.UpperRight, FontStyle.Normal, new Vector2(0.4f, 1), Vector2.one, new Vector2(0, -38), new Vector2(-16, -10));

        Txt(content, "AwLabel", "CONCIENCIA", 18, new Color(0.7f, 0.85f, 1f), TextAnchor.LowerLeft, FontStyle.Bold, new Vector2(0, 1), new Vector2(0, 1), new Vector2(16, -72), new Vector2(396, -48));
        hud.awarenessBar = UIKit.CreateBar(content, "AwarenessBar", S, S.barFillBlue, 22);
        UIKit.PlaceFixed((RectTransform)hud.awarenessBar.transform, new Vector2(0, 1), new Vector2(0, 1), new Vector2(16, -72), new Vector2(380, 53));
        Txt(content, "InfraLabel", "INFRAESTRUCTURA DESMANTELADA", 18, new Color(1f, 0.9f, 0.5f), TextAnchor.LowerLeft, FontStyle.Bold, new Vector2(0, 1), new Vector2(0, 1), new Vector2(480, -72), new Vector2(880, -48));
        hud.infraBar = UIKit.CreateBar(content, "InfraBar", S, S.barFillGold, 22);
        UIKit.PlaceFixed((RectTransform)hud.infraBar.transform, new Vector2(0, 1), new Vector2(0, 1), new Vector2(480, -72), new Vector2(380, 53));

        string[] flagNames = { "MINA", "PETRÓLEO", "CLÚSTER IA", "AEROPUERTO", "FIREWALL", "BONO" };
        Sprite[] flagIcons = { icons.mineIcon, icons.oilIcon, icons.aiClusterIcon, icons.airportIcon, icons.firewallIcon, icons.bubbleBonoSprite };
        Color[] flagCols = { new Color(1f, 0.9f, 0.5f), new Color(0.7f, 0.6f, 0.5f), new Color(0.85f, 0.6f, 1f), new Color(0.6f, 1f, 1f), new Color(0.4f, 0.75f, 1f), new Color(1f, 0.75f, 0.35f) };
        hud.flagGroups = new GameObject[6];
        for (int i = 0; i < 6; i++)
        {
            var g = UIKit.NewRect("Flag_" + flagNames[i], content);
            UIKit.PlaceFixed(g, Vector2.zero, Vector2.zero, new Vector2(12 + i * 150, 10), new Vector2(144, 36));
            var ir = UIKit.NewRect("Icon", g);
            UIKit.PlaceFixed(ir, new Vector2(0, 0.5f), new Vector2(0, 0.5f), Vector2.zero, new Vector2(34, 30));
            var im = UIKit.AddImage(ir, flagIcons[i], Color.white); im.preserveAspect = true;
            var lr = UIKit.NewRect("Label", g);
            UIKit.Place(lr, Vector2.zero, Vector2.one, new Vector2(38, 0), Vector2.zero);
            var lt = UIKit.AddText(lr, flagNames[i], 15, flagCols[i], TextAnchor.MiddleLeft, FontStyle.Bold);
            if (i == 5) hud.bonoText = lt;
            hud.flagGroups[i] = g.gameObject;
            g.gameObject.SetActive(false);
        }
        hud.noSelectionText = Txt(rp, "NoSelection", "SELECCIONA UN DEPARTAMENTO DEL MAPA\n<size=18>para ver su información</size>", 26, new Color(0.45f, 0.75f, 0.9f), TextAnchor.MiddleCenter, FontStyle.Bold, Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero);

        // --- Derecha: barras globales
        var gp = Panel(bottom, "GlobalPanel", S, DarkDeep);
        UIKit.Place(gp, new Vector2(1, 0), Vector2.one, new Vector2(-580, 6), new Vector2(-16, -8));
        hud.ecnPanelImage = gp.GetComponent<Image>();

        Txt(gp, "RecLabel", "PERÚ RECUPERADO", 21, Lime, TextAnchor.LowerLeft, FontStyle.Bold, new Vector2(0.5f, 1), new Vector2(0.5f, 1), new Vector2(-200, -34), new Vector2(200, -8));
        hud.recoveredBar = UIKit.CreateBar(gp, "RecoveredBar", S, S.barFillGreen, 26);
        UIKit.PlaceFixed((RectTransform)hud.recoveredBar.transform, new Vector2(0.5f, 1), new Vector2(0.5f, 1), new Vector2(0, -36), new Vector2(400, 56));
        hud.ecnLabel = Txt(gp, "EcnLabel", "INTERVENCIÓN ECN", 21, new Color(1f, 0.6f, 0.55f), TextAnchor.LowerLeft, FontStyle.Bold, new Vector2(0.5f, 1), new Vector2(0.5f, 1), new Vector2(-200, -118), new Vector2(200, -92));
        hud.ecnBar = UIKit.CreateBar(gp, "EcnBar", S, S.barFillRed, 26);
        UIKit.PlaceFixed((RectTransform)hud.ecnBar.transform, new Vector2(0.5f, 1), new Vector2(0.5f, 1), new Vector2(0, -120), new Vector2(400, 56));
    }

    // ------------------------------------------------------------------ tooltip
    static void BuildTooltip(RectTransform root, RegionHoverTooltip tip, UISpriteSet S)
    {
        var p = Panel(root, "RegionTooltip", S, new Color(0.08f, 0.13f, 0.2f, 0.97f), false);
        UIKit.PlaceFixed(p, new Vector2(0.5f, 0.5f), new Vector2(0, 1), Vector2.zero, new Vector2(320, 236));
        var head = UIKit.NewRect("Header", p);
        UIKit.Place(head, new Vector2(0, 1), Vector2.one, new Vector2(4, -34), new Vector2(-4, -4));
        UIKit.AddImage(head, S.windowHeader, new Color(0.15f, 0.45f, 0.75f, 1f), true);
        tip.titleText = UIKit.Label(head, "Title", "", 22, Color.white, TextAnchor.MiddleLeft, FontStyle.Bold);
        ((RectTransform)tip.titleText.transform).offsetMin = new Vector2(10, 0);

        tip.infoText = Txt(p, "Info", "", 17, new Color(0.8f, 0.9f, 1f), TextAnchor.UpperLeft, FontStyle.Normal, new Vector2(0, 1), Vector2.one, new Vector2(12, -84), new Vector2(-12, -38));
        Txt(p, "AwLabel", "CONCIENCIA", 15, new Color(0.7f, 0.85f, 1f), TextAnchor.LowerLeft, FontStyle.Bold, new Vector2(0, 1), new Vector2(0, 1), new Vector2(14, -104), new Vector2(300, -86));
        tip.awarenessBar = UIKit.CreateBar(p, "AwBar", S, S.barFillBlue, 18);
        UIKit.PlaceFixed((RectTransform)tip.awarenessBar.transform, new Vector2(0, 1), new Vector2(0, 1), new Vector2(14, -104), new Vector2(272, 38));
        Txt(p, "InfraLabel", "INFRAESTRUCTURA DESMANTELADA", 15, new Color(1f, 0.9f, 0.5f), TextAnchor.LowerLeft, FontStyle.Bold, new Vector2(0, 1), new Vector2(0, 1), new Vector2(14, -164), new Vector2(310, -146));
        tip.infraBar = UIKit.CreateBar(p, "InfraBar", S, S.barFillGold, 18);
        UIKit.PlaceFixed((RectTransform)tip.infraBar.transform, new Vector2(0, 1), new Vector2(0, 1), new Vector2(14, -164), new Vector2(272, 38));
        tip.statusText = Txt(p, "Status", "", 16, Color.white, TextAnchor.MiddleLeft, FontStyle.Bold, Vector2.zero, new Vector2(1, 0), new Vector2(14, 6), new Vector2(-10, 30));
        tip.panel = p; tip.canvasRect = root;
        p.gameObject.SetActive(false);
    }

    // ------------------------------------------------------------------ árbol de evolución
    static void BuildTree(RectTransform root, EvolutionTreeUI tree, UISpriteSet S)
    {
        var pr = UIKit.NewRect("EvolutionTreePanel", root);
        UIKit.Stretch(pr);
        UIKit.AddImage(pr, null, new Color(0.03f, 0.05f, 0.08f, 1f), false, true);
        tree.sprites = S; tree.panelRoot = pr.gameObject;

        var bg = UIKit.NewRect("Background", pr); UIKit.Stretch(bg);
        UIKit.AddImage(bg, S.treeBackground, new Color(0.38f, 0.38f, 0.42f, 1f));
        var shade = UIKit.NewRect("Shade", pr); UIKit.Stretch(shade);
        UIKit.AddImage(shade, null, new Color(0, 0, 0, 0.35f));

        var title = Txt(pr, "Title", "ÁRBOL DE EVOLUCIÓN  ·  QUIPU-0", 40, Color.white, TextAnchor.MiddleCenter, FontStyle.Bold, new Vector2(0, 1), Vector2.one, new Vector2(0, -74), new Vector2(0, -10));
        var tol = title.gameObject.AddComponent<Outline>(); tol.effectColor = Color.black; tol.effectDistance = new Vector2(2, -2);
        tree.pointsText = Txt(pr, "Points", "", 28, Lime, TextAnchor.MiddleLeft, FontStyle.Bold, new Vector2(0, 1), new Vector2(0, 1), new Vector2(40, -80), new Vector2(560, -20));

        string[] tabs = { "PROPAGACIÓN", "IMPACTO", "RESILIENCIA" };
        tree.tabButtons = new Button[3];
        for (int i = 0; i < 3; i++)
        {
            var b = WindowButton(pr, "Tab_" + tabs[i], tabs[i], 26, S, Color.white, out _);
            UIKit.PlaceFixed((RectTransform)b.transform, new Vector2(0.5f, 1), new Vector2(0.5f, 1), new Vector2(-340 + i * 340, -92), new Vector2(320, 58));
            tree.tabButtons[i] = b;
        }
        var cb = WindowButton(pr, "CloseButton", "X", 30, S, new Color(0.9f, 0.3f, 0.3f), out _);
        UIKit.PlaceFixed((RectTransform)cb.transform, Vector2.one, Vector2.one, new Vector2(-24, -20), new Vector2(60, 60));
        tree.closeButton = cb;

        var area = Panel(pr, "TreeArea", S, new Color(0.04f, 0.07f, 0.11f, 0.78f), false);
        UIKit.Place(area, Vector2.zero, new Vector2(0, 1), new Vector2(40, 40), new Vector2(1390, -170));
        var content = UIKit.NewRect("Content", area);
        UIKit.Stretch(content);
        tree.content = content;

        var dp = Panel(pr, "DetailPanel", S, new Color(0.07f, 0.12f, 0.18f, 0.96f));
        UIKit.Place(dp, new Vector2(1, 0), Vector2.one, new Vector2(-500, 40), new Vector2(-40, -170));
        tree.detailTitle = Txt(dp, "Title", "", 30, Lime, TextAnchor.UpperLeft, FontStyle.Bold, new Vector2(0, 1), Vector2.one, new Vector2(18, -100), new Vector2(-18, -16));
        tree.detailDesc = Txt(dp, "Desc", "", 21, new Color(0.88f, 0.92f, 1f), TextAnchor.UpperLeft, FontStyle.Italic, new Vector2(0, 1), Vector2.one, new Vector2(18, -300), new Vector2(-18, -104));
        tree.detailStats = Txt(dp, "Stats", "", 19, Color.white, TextAnchor.UpperLeft, FontStyle.Normal, Vector2.zero, Vector2.one, new Vector2(18, 170), new Vector2(-18, -306));
        var eb = WindowButton(dp, "EvolveButton", "EVOLUCIONAR", 28, S, new Color(0.3f, 0.75f, 0.35f), out var el);
        UIKit.Place((RectTransform)eb.transform, Vector2.zero, new Vector2(1, 0), new Vector2(18, 92), new Vector2(-18, 162));
        var db = WindowButton(dp, "DevolveButton", "REPRIMIR (DEVOLVE)", 24, S, new Color(0.9f, 0.2f, 0.2f), out var dl);
        UIKit.Place((RectTransform)db.transform, Vector2.zero, new Vector2(1, 0), new Vector2(18, 18), new Vector2(-18, 80));
        tree.evolveButton = eb; tree.evolveLabel = el; tree.devolveButton = db; tree.devolveLabel = dl;
        pr.gameObject.SetActive(false);
    }

    // ------------------------------------------------------------------ flujo de juego
    static void BuildFlow(RectTransform root, GameFlowUI flow, EvolutionTreeUI tree, Button gear, UISpriteSet S)
    {
        // Banner inicial
        var ban = Panel(root, "StartBanner", S, new Color(0.04f, 0.09f, 0.14f, 0.92f), false);
        UIKit.PlaceFixed(ban, new Vector2(0.5f, 1), new Vector2(0.5f, 1), new Vector2(0, -110), new Vector2(1500, 140));
        var bt = UIKit.Label(ban, "Text", "<size=46><b>NOVIEMBRE 2030</b></size>\n<size=30>Selecciona un departamento del Perú donde impactará el meteorito <color=#9CFF6A>QUIPU-0</color></size>", 30, Color.white, TextAnchor.MiddleCenter);
        flow.banner = ban.gameObject;

        // Popup rápido
        var pop = Panel(root, "QuickPopup", S, new Color(0.35f, 0.05f, 0.05f, 0.94f), false);
        UIKit.PlaceFixed(pop, new Vector2(0.5f, 1), new Vector2(0.5f, 1), new Vector2(0, -270), new Vector2(1100, 100));
        var cg = pop.gameObject.AddComponent<CanvasGroup>(); cg.blocksRaycasts = false; cg.interactable = false;
        var pt = UIKit.Label(pop, "Text", "", 34, Color.white, TextAnchor.MiddleCenter, FontStyle.Bold);
        var ol = pt.gameObject.AddComponent<Outline>(); ol.effectColor = Color.black; ol.effectDistance = new Vector2(2, -2);
        flow.popup = cg; flow.popupText = pt;

        // Opciones
        var opt = UIKit.NewRect("OptionsPanel", root); UIKit.Stretch(opt);
        UIKit.AddImage(opt, null, new Color(0, 0, 0, 0.65f), false, true);
        var ow = Panel(opt, "Window", S, Dark);
        UIKit.PlaceFixed(ow, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(560, 380));
        Txt(ow, "Title", "OPCIONES", 40, Lime, TextAnchor.MiddleCenter, FontStyle.Bold, new Vector2(0, 1), Vector2.one, new Vector2(0, -90), new Vector2(0, -20));
        var oc = WindowButton(ow, "Continue", "CONTINUAR", 30, S, new Color(0.3f, 0.75f, 0.35f), out _);
        UIKit.PlaceFixed((RectTransform)oc.transform, new Vector2(0.5f, 1), new Vector2(0.5f, 1), new Vector2(0, -150), new Vector2(440, 80));
        var orr = WindowButton(ow, "Restart", "REINICIAR PARTIDA", 30, S, new Color(0.9f, 0.3f, 0.3f), out _);
        UIKit.PlaceFixed((RectTransform)orr.transform, new Vector2(0.5f, 1), new Vector2(0.5f, 1), new Vector2(0, -250), new Vector2(440, 80));
        flow.optionsPanel = opt.gameObject; flow.optionsContinue = oc; flow.optionsRestart = orr; flow.gearButton = gear;

        // Victoria / Derrota
        MakeEnd(root, "VictoryPanel", "¡VICTORIA!", "El Perú despierta: la infraestructura extractiva cae y los ecosistemas renacen.", new Color(0.4f, 1f, 0.5f), S, out flow.victoryPanel, out flow.victoryStats, out flow.victoryAgain);
        MakeEnd(root, "DefeatPanel", "DERROTA", "Los ECN toman el control del Perú. QUIPU-0 ha sido neutralizado.", new Color(1f, 0.3f, 0.3f), S, out flow.defeatPanel, out flow.defeatStats, out flow.defeatAgain);
    }

    static void MakeEnd(RectTransform root, string name, string title, string sub, Color col, UISpriteSet S, out GameObject panel, out Text stats, out Button again)
    {
        var p = UIKit.NewRect(name, root); UIKit.Stretch(p);
        UIKit.AddImage(p, null, new Color(0.02f, 0.03f, 0.05f, 0.88f), false, true);
        var t = Txt(p, "Title", title, 96, col, TextAnchor.MiddleCenter, FontStyle.Bold, new Vector2(0, 1), Vector2.one, new Vector2(0, -330), new Vector2(0, -150));
        var ol = t.gameObject.AddComponent<Outline>(); ol.effectColor = Color.black; ol.effectDistance = new Vector2(3, -3);
        Txt(p, "Sub", sub, 30, Color.white, TextAnchor.MiddleCenter, FontStyle.Italic, new Vector2(0, 1), Vector2.one, new Vector2(200, -420), new Vector2(-200, -330));
        var win = Panel(p, "StatsWindow", S, Dark, false);
        UIKit.PlaceFixed(win, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0, -40), new Vector2(720, 280));
        stats = UIKit.Label(win, "Stats", "", 32, Color.white, TextAnchor.MiddleCenter);
        ((RectTransform)stats.transform).offsetMin = new Vector2(20, 10); ((RectTransform)stats.transform).offsetMax = new Vector2(-20, -10);
        again = WindowButton(p, "PlayAgain", "JUGAR DE NUEVO", 36, S, new Color(0.3f, 0.75f, 0.35f), out _);
        UIKit.PlaceFixed((RectTransform)again.transform, new Vector2(0.5f, 0), new Vector2(0.5f, 0), new Vector2(0, 110), new Vector2(520, 100));
        panel = p.gameObject;
        p.gameObject.SetActive(false);
    }
}
#endif
