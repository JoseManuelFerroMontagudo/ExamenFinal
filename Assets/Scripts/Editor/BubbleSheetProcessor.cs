#if UNITY_EDITOR
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEditor.U2D.Sprites;
using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>Procesa las hojas de burbujas (remueve fondo blanco si lo tiene, corta en cuadrícula 2x3 y asigna a IconRegistry).</summary>
public static class BubbleSheetProcessor
{
    const string RegistryPath = "Assets/Data/IconRegistry.asset";

    [MenuItem("PERU 2030/Process Bubble Sheets")]
    public static void ProcessAll()
    {
        string typesPath = ResolvePath("Assets/Sprites/UI/Bubbles/Bubbles_Types.png", "Assets/Sprites/UI/burbujas1.png");
        string statesPath = ResolvePath("Assets/Sprites/UI/Bubbles/Bubbles_States.png", "Assets/Sprites/UI/Burbujas2.png");

        if (string.IsNullOrEmpty(typesPath) || string.IsNullOrEmpty(statesPath))
        {
            Debug.LogError("[PERU 2030] No se encontraron las hojas de burbujas en Assets/Sprites/UI/Bubbles/ ni burbujas1.png/Burbujas2.png.");
            return;
        }

        var typeSprites = ProcessSheet(typesPath, "BubbleType");
        var stateSprites = ProcessSheet(statesPath, "BubbleState");

        var reg = AssetDatabase.LoadAssetAtPath<IconRegistry>(RegistryPath);
        if (reg == null)
        {
            reg = ScriptableObject.CreateInstance<IconRegistry>();
            AssetDatabase.CreateAsset(reg, RegistryPath);
        }

        if (typeSprites.Length >= 6)
        {
            reg.bubbleSpreadSprite = typeSprites[0];
            reg.bubbleRiverMilestoneSprite = typeSprites[1];
            reg.bubbleInfraMilestoneSprite = typeSprites[2];
            reg.bubbleMutationSprite = typeSprites[3];
            reg.bubbleBonoSprite = typeSprites[4];
            reg.bubbleECNPlaneSprite = typeSprites[5];
            reg.bubbleMilestoneSprite = typeSprites[2];
        }

        if (stateSprites.Length >= 6)
        {
            reg.stateNormal = stateSprites[0];
            reg.stateHover = stateSprites[1];
            reg.stateUrgent = stateSprites[2];
            reg.popFrame1 = stateSprites[3];
            reg.popFrame2 = stateSprites[4];
            reg.popFrame3 = stateSprites[5];
        }

        EditorUtility.SetDirty(reg);
        AssetDatabase.SaveAssets();

        // Asegurar AudioManager en GameManagers
        var gm = GameObject.Find("GameManagers");
        if (gm != null && gm.GetComponent<AudioManager>() == null)
        {
            gm.AddComponent<AudioManager>();
            EditorUtility.SetDirty(gm);
        }

        EditorSceneManager.MarkSceneDirty(SceneManager.GetActiveScene());
        EditorSceneManager.SaveOpenScenes();
        Debug.Log($"[PERU 2030] Hojas de burbujas procesadas (2x3) y asignadas a IconRegistry: {typesPath} + {statesPath}");
    }

    static string ResolvePath(string primary, string fallback)
    {
        if (File.Exists(Path.Combine(Directory.GetCurrentDirectory(), primary))) return primary;
        if (File.Exists(Path.Combine(Directory.GetCurrentDirectory(), fallback))) return fallback;
        return null;
    }

    static Sprite[] ProcessSheet(string assetPath, string prefix)
    {
        var ti = AssetImporter.GetAtPath(assetPath) as TextureImporter;
        if (ti == null) { Debug.LogError("[PERU 2030] No TextureImporter: " + assetPath); return new Sprite[0]; }

        ti.textureType = TextureImporterType.Sprite;
        ti.isReadable = true;
        ti.alphaIsTransparency = true;
        ti.mipmapEnabled = false;
        ti.textureCompression = TextureImporterCompression.Uncompressed;
        ti.maxTextureSize = 4096;
        ti.SaveAndReimport();

        var tex = AssetDatabase.LoadAssetAtPath<Texture2D>(assetPath);
        if (tex == null) return new Sprite[0];

        int W = tex.width, H = tex.height;
        var pixels = tex.GetPixels();

        // Solo remover fondo blanco si las esquinas son opacas y blancas (evita tocar PNGs que ya tienen alfa)
        Color c0 = pixels[0];
        bool hasWhiteBg = c0.a > 0.90f && c0.r > 0.90f && c0.g > 0.90f && c0.b > 0.90f;
        if (hasWhiteBg)
        {
            for (int i = 0; i < pixels.Length; i++)
            {
                Color p = pixels[i];
                float minCh = Mathf.Min(p.r, Mathf.Min(p.g, p.b));
                if (p.r > 0.90f && p.g > 0.90f && p.b > 0.90f)
                {
                    p.a = 0f;
                }
                else if (minCh > 0.85f)
                {
                    float t = Mathf.InverseLerp(0.95f, 0.85f, minCh);
                    p.a *= t;
                }
                pixels[i] = p;
            }
            var outTex = new Texture2D(W, H, TextureFormat.RGBA32, false);
            outTex.SetPixels(pixels);
            outTex.Apply();
            File.WriteAllBytes(Path.Combine(Directory.GetCurrentDirectory(), assetPath), outTex.EncodeToPNG());
            Object.DestroyImmediate(outTex);
            AssetDatabase.ImportAsset(assetPath, ImportAssetOptions.ForceUpdate);
        }

        // Cortar en cuadrícula exacta de 2 filas x 3 columnas (fila 0 arriba, fila 1 abajo)
        ti = AssetImporter.GetAtPath(assetPath) as TextureImporter;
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
                float y = (1 - row) * cellH; // fila 0 arriba en coordenadas de textura Unity
                rects[idx] = new SpriteRect
                {
                    name = $"{prefix}_{idx}",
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

        var loaded = AssetDatabase.LoadAllAssetsAtPath(assetPath).OfType<Sprite>().ToDictionary(s => s.name);
        var ordered = new Sprite[6];
        for (int i = 0; i < 6; i++) loaded.TryGetValue($"{prefix}_{i}", out ordered[i]);
        return ordered;
    }
}
#endif

