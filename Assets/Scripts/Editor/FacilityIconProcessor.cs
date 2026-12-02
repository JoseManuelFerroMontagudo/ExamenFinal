#if UNITY_EDITOR
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEditor.U2D.Sprites;
using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>Procesa la hoja 2x3 de íconos de infraestructura/estado, asigna a IconRegistry y equipa RegionMapIcons en el mapa.</summary>
public static class FacilityIconProcessor
{
    const string RegistryPath = "Assets/Data/IconRegistry.asset";

    [MenuItem("PERU 2030/Process Facility Icons")]
    public static void Process()
    {
        string path = ResolvePath("Assets/Sprites/UI/Icons/Map_Facility_Icons.png", "Assets/Sprites/UI/iconos_estado.png");
        if (string.IsNullOrEmpty(path))
        {
            Debug.LogError("[PERU 2030] No se encontró Map_Facility_Icons.png ni iconos_estado.png.");
            return;
        }

        var ti = AssetImporter.GetAtPath(path) as TextureImporter;
        if (ti == null) { Debug.LogError("[PERU 2030] Sin TextureImporter: " + path); return; }

        ti.textureType = TextureImporterType.Sprite;
        ti.isReadable = true;
        ti.alphaIsTransparency = true;
        ti.mipmapEnabled = false;
        ti.textureCompression = TextureImporterCompression.Uncompressed;
        ti.maxTextureSize = 4096;
        ti.SaveAndReimport();

        var tex = AssetDatabase.LoadAssetAtPath<Texture2D>(path);
        if (tex == null) return;

        int W = tex.width, H = tex.height;
        var pixels = tex.GetPixels();
        Color c0 = pixels[0];
        bool hasWhiteBg = c0.a > 0.90f && c0.r > 0.90f && c0.g > 0.90f && c0.b > 0.90f;
        if (hasWhiteBg)
        {
            for (int i = 0; i < pixels.Length; i++)
            {
                Color p = pixels[i];
                float minCh = Mathf.Min(p.r, Mathf.Min(p.g, p.b));
                if (p.r > 0.90f && p.g > 0.90f && p.b > 0.90f) p.a = 0f;
                else if (minCh > 0.85f) p.a *= Mathf.InverseLerp(0.95f, 0.85f, minCh);
                pixels[i] = p;
            }
            var outTex = new Texture2D(W, H, TextureFormat.RGBA32, false);
            outTex.SetPixels(pixels);
            outTex.Apply();
            File.WriteAllBytes(Path.Combine(Directory.GetCurrentDirectory(), path), outTex.EncodeToPNG());
            Object.DestroyImmediate(outTex);
            AssetDatabase.ImportAsset(path, ImportAssetOptions.ForceUpdate);
        }

        // Corte en cuadrícula exacta de 2 filas x 3 columnas (fila 0 arriba, fila 1 abajo)
        ti = AssetImporter.GetAtPath(path) as TextureImporter;
        ti.spriteImportMode = SpriteImportMode.Multiple;

        var factory = new SpriteDataProviderFactories();
        factory.Init();
        var provider = factory.GetSpriteEditorDataProviderFromObject(ti);
        provider.InitSpriteEditorDataProvider();

        float cellW = W / 3f;
        float cellH = H / 2f;
        var rects = new SpriteRect[6];
        int idx = 0;
        for (int row = 0; row < 2; row++)
        {
            for (int col = 0; col < 3; col++)
            {
                float y = (1 - row) * cellH;
                rects[idx] = new SpriteRect
                {
                    name = $"FacilityIcon_{idx}",
                    rect = new Rect(col * cellW, y, cellW, cellH),
                    alignment = SpriteAlignment.Center,
                    pivot = new Vector2(0.5f, 0.5f),
                    spriteID = GUID.Generate()
                };
                idx++;
            }
        }
        provider.SetSpriteRects(rects);
        provider.Apply();

        ti.isReadable = false;
        ti.SaveAndReimport();

        var sprites = AssetDatabase.LoadAllAssetsAtPath(path).OfType<Sprite>().ToDictionary(s => s.name);
        Sprite S(int i) { sprites.TryGetValue($"FacilityIcon_{i}", out var sp); return sp; }

        var reg = AssetDatabase.LoadAssetAtPath<IconRegistry>(RegistryPath);
        if (reg == null)
        {
            reg = ScriptableObject.CreateInstance<IconRegistry>();
            AssetDatabase.CreateAsset(reg, RegistryPath);
        }
        // Fila superior: mine, oil, aiCluster | Fila inferior: airport, firewall, ecnRadar
        reg.mineIcon = S(0);
        reg.oilIcon = S(1);
        reg.aiClusterIcon = S(2);
        reg.airportIcon = S(3);
        reg.firewallIcon = S(4);
        reg.ecnRadarIcon = S(5);
        EditorUtility.SetDirty(reg);
        AssetDatabase.SaveAssets();

        // Equipar RegionMapIcons y RegionSporeField en todos los RegionView de la escena, y MapTrafficVisuals en GameManagers
        int attached = 0;
        foreach (var rv in Object.FindObjectsByType<RegionView>())
        {
            var rmi = rv.GetComponent<RegionMapIcons>() ?? rv.gameObject.AddComponent<RegionMapIcons>();
            rmi.iconRegistry = reg;
            EditorUtility.SetDirty(rmi);
            if (rv.GetComponent<RegionSporeField>() == null) rv.gameObject.AddComponent<RegionSporeField>();
            attached++;
        }

        var gm = GameObject.Find("GameManagers");
        if (gm != null)
        {
            var traffic = gm.GetComponent<MapTrafficVisuals>() ?? gm.AddComponent<MapTrafficVisuals>();
            traffic.iconRegistry = reg;
            EditorUtility.SetDirty(traffic);
        }

        EditorSceneManager.MarkSceneDirty(SceneManager.GetActiveScene());
        EditorSceneManager.SaveOpenScenes();
        Debug.Log($"[PERU 2030] Íconos de infraestructura procesados ({path}), RegionMapIcons + RegionSporeField en {attached} departamentos y MapTrafficVisuals en GameManagers.");
    }

    static string ResolvePath(string primary, string fallback)
    {
        if (File.Exists(Path.Combine(Directory.GetCurrentDirectory(), primary))) return primary;
        if (File.Exists(Path.Combine(Directory.GetCurrentDirectory(), fallback))) return fallback;
        return null;
    }
}
#endif

