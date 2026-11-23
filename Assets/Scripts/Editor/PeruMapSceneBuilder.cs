#if UNITY_EDITOR
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>Construye el mapa interactivo del Perú. Posiciona cada departamento con coordenadas exactas en el lienzo 693.72x1000
/// equivalente a Peru_Blue_Marble (1966x2834 px).</summary>
public static class PeruMapSceneBuilder
{
    const string MapDir = "Assets/Sprites/map";
    const string BgPath = MapDir + "/Peru_Blue_Marble.png";

    // --- Calibración exacta ---
    // Los 25 PNG de región y costa.png provienen de un lienzo 693.7185 x 1000 que coincide con Peru_Blue_Marble (1966 x 2834).
    public static float CanvasWidth = 693.7185f, CanvasHeight = 1000f;
    public static float WorldScale = 0.5f;          // 1 px de fondo = 0.01 * WorldScale unidades
    public static float RegionPixelScale = 2.834f;  // 2834 / 1000
    public static Vector2 PixelShift = new Vector2(2f, -2f);
    public static Vector2 GlobalOffset = Vector2.zero;

    // Centro (cx, cy) en píxeles del lienzo 693.72x1000 (origen arriba-izquierda)
    static readonly Dictionary<string, Vector2> Centers = new Dictionary<string, Vector2>
    {
        {"Amazonas", new Vector2(168.5f, 288.0f)},
        {"Ancash", new Vector2(186.0f, 504.0f)},
        {"Apurímac", new Vector2(416.0f, 731.5f)},
        {"Arequipa", new Vector2(416.5f, 831.0f)},
        {"Ayacucho", new Vector2(368.0f, 724.5f)},
        {"Cajamarca", new Vector2(138.5f, 345.5f)},
        {"Callao", new Vector2(214.0f, 631.0f)},
        {"Cuzco", new Vector2(456.0f, 697.0f)},
        {"Huancavelica", new Vector2(316.0f, 684.5f)},
        {"Huánuco", new Vector2(273.5f, 506.0f)},
        {"Ica", new Vector2(292.0f, 742.0f)},
        {"Junín", new Vector2(319.0f, 616.5f)},
        {"La Libertad", new Vector2(156.0f, 434.0f)},
        {"Lambayeque", new Vector2(75.0f, 354.5f)},
        {"Lima", new Vector2(236.0f, 623.5f)},
        {"Loreto", new Vector2(371.5f, 254.5f)},
        {"Madre de Dios", new Vector2(534.0f, 618.0f)},
        {"Moquegua", new Vector2(522.0f, 876.5f)},
        {"Pasco", new Vector2(293.5f, 552.0f)},
        {"Piura", new Vector2(54.0f, 298.5f)},
        {"Puno", new Vector2(560.5f, 791.5f)},
        {"San Martín", new Vector2(236.0f, 389.0f)},
        {"Tacna", new Vector2(541.0f, 911.5f)},
        {"Tumbes", new Vector2(37.0f, 228.5f)},
        {"Ucayali", new Vector2(403.5f, 504.0f)},
    };

    static Vector2 CanvasPxToWorld(Vector2 px, float bgW, float bgH)
    {
        float u = (px.x + PixelShift.x) / CanvasWidth;
        float v = 1f - ((px.y + PixelShift.y) / CanvasHeight);
        return new Vector2((u - 0.5f) * bgW, (v - 0.5f) * bgH) + GlobalOffset;
    }

    // ------------------------------------------------------------ Importers
    [MenuItem("QUIPU-0/Map/Fix Sprite Importers")]
    public static void FixImporters()
    {
        foreach (var file in Directory.GetFiles(MapDir, "*.png"))
        {
            string path = file.Replace('\\', '/');
            bool isBg = Path.GetFileName(path) == "Peru_Blue_Marble.png";
            var ti = AssetImporter.GetAtPath(path) as TextureImporter;
            if (ti == null) continue;

            ti.textureType = TextureImporterType.Sprite;
            ti.spriteImportMode = SpriteImportMode.Single;
            ti.spritePixelsPerUnit = 100;
            ti.alphaIsTransparency = true;
            ti.mipmapEnabled = false;
            ti.filterMode = FilterMode.Bilinear;
            ti.textureCompression = TextureImporterCompression.Uncompressed;
            ti.maxTextureSize = isBg ? 4096 : 2048;

            var s = new TextureImporterSettings();
            ti.ReadTextureSettings(s);
            s.spriteMode = (int)SpriteImportMode.Single;
            s.spriteAlignment = (int)SpriteAlignment.Center;
            s.spriteMeshType = isBg ? SpriteMeshType.FullRect : SpriteMeshType.Tight;
            s.spriteGenerateFallbackPhysicsShape = !isBg;   // Generate Physics Shape
            ti.SetTextureSettings(s);
            ti.SaveAndReimport();
        }
        AssetDatabase.Refresh();
        Debug.Log("[QUIPU-0] Importers de Assets/Sprites/map corregidos (Single + Generate Physics Shape).");
    }

    // ------------------------------------------------------------ Builder
    [MenuItem("QUIPU-0/Map/Build Peru Map")]
    public static void Build()
    {
        FixImporters();

        var bgSprite = AssetDatabase.LoadAssetAtPath<Sprite>(BgPath);
        if (bgSprite == null) { Debug.LogError("[QUIPU-0] No se pudo cargar el sprite de fondo " + BgPath); return; }

        var svgs = AssetDatabase.FindAssets("", new[] { "Assets" }).Select(AssetDatabase.GUIDToAssetPath).Where(p => p.EndsWith(".svg")).ToList();
        if (svgs.Count > 0) Debug.LogWarning("[QUIPU-0] Se encontró SVG (" + svgs[0] + ") pero el builder usa lon/lat; el parseo SVG no está implementado.");

        var old = GameObject.Find("PeruMapRoot");
        if (old != null) Object.DestroyImmediate(old);

        var root = new GameObject("PeruMapRoot");
        root.transform.position = Vector3.zero;
        root.AddComponent<MapInteractionController>();

        var bgGo = new GameObject("BackgroundSatellite");
        bgGo.transform.SetParent(root.transform, false);
        bgGo.transform.localScale = Vector3.one * WorldScale;
        var bgSr = bgGo.AddComponent<SpriteRenderer>();
        bgSr.sprite = bgSprite;
        bgSr.sortingOrder = 0;
        Vector2 bgSize = bgSprite.bounds.size * WorldScale;   // unidades mundo

        var regionsRoot = new GameObject("Regions");
        regionsRoot.transform.SetParent(root.transform, false);

        var datas = AssetDatabase.FindAssets("t:RegionData", new[] { "Assets/Data/Regions" })
            .Select(g => AssetDatabase.LoadAssetAtPath<RegionData>(AssetDatabase.GUIDToAssetPath(g))).ToDictionary(d => d.regionId);

        int built = 0;
        foreach (var kv in Centers)
        {
            string id = kv.Key;
            var sprite = AssetDatabase.LoadAssetAtPath<Sprite>($"{MapDir}/{id}.png");
            if (sprite == null) { Debug.LogWarning("[QUIPU-0] Falta sprite de región: " + id); continue; }

            var go = new GameObject(id);
            go.transform.SetParent(regionsRoot.transform, false);
            go.transform.localScale = Vector3.one * (RegionPixelScale * WorldScale);
            go.transform.localPosition = CanvasPxToWorld(kv.Value, bgSize.x, bgSize.y);

            var sr = go.AddComponent<SpriteRenderer>();
            sr.sprite = sprite;
            sr.sortingOrder = id == "Callao" ? 2 : 1;
            sr.color = new Color(0.92f, 0.95f, 1f, 0f);

            var pc = go.AddComponent<PolygonCollider2D>();
            if (pc.pathCount == 0 || pc.GetTotalPointCount() < 3) Debug.LogWarning("[QUIPU-0] Collider sin puntos en " + id);
            if (id == "Callao")
            {
                var hit = go.AddComponent<CircleCollider2D>();
                hit.radius = 0.12f;
            }

            var view = go.AddComponent<RegionView>();
            if (datas.TryGetValue(id, out var rd)) view.Initialize(rd);
            else { view.regionId = id; Debug.LogWarning("[QUIPU-0] Sin RegionData para " + id); }
            built++;
        }

        // Cámara
        var cam = Camera.main;
        if (cam == null)
        {
            var cgo = new GameObject("Main Camera") { tag = "MainCamera" };
            cam = cgo.AddComponent<Camera>();
            cgo.AddComponent<AudioListener>();
        }
        cam.orthographic = true;
        cam.orthographicSize = 7.5f;
        cam.clearFlags = CameraClearFlags.SolidColor;
        ColorUtility.TryParseHtmlString("#09131F", out var ocean);
        cam.backgroundColor = ocean;
        cam.transform.position = new Vector3(0f, 0f, -10f);
        var ctrl = cam.GetComponent<CameraController2D>() ?? cam.gameObject.AddComponent<CameraController2D>();
        ctrl.SetBounds(-bgSize * 0.5f, bgSize * 0.5f);
        EditorUtility.SetDirty(ctrl);

        EditorSceneManager.MarkSceneDirty(SceneManager.GetActiveScene());
        EditorSceneManager.SaveOpenScenes();
        Debug.Log($"[QUIPU-0] PeruMapRoot construido: fondo {bgSize.x:F2}x{bgSize.y:F2} u, {built}/25 regiones.");
    }
}
#endif
