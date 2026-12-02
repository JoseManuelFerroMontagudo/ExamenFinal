#if UNITY_EDITOR
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEngine;

/// <summary>Prepara los sprites de UI: importers (Single / 9-slice) y genera pista + rellenos de barra a partir de 8875834-removebg-preview.png.</summary>
public static class UIAssetPreparer
{
    const string Dir = "Assets/Sprites/UI";
    const string GenDir = "Assets/Sprites/UI/Generated";

    [MenuItem("QUIPU-0/UI/Prepare Sprites")]
    public static void Prepare()
    {
        FixImporters();
        GenerateBars();
        AssetDatabase.Refresh();
    }

    static void SetSingle(string path, int border, bool point)
    {
        var ti = AssetImporter.GetAtPath(path) as TextureImporter;
        if (ti == null) { Debug.LogWarning("No importer: " + path); return; }
        ti.textureType = TextureImporterType.Sprite;
        ti.spriteImportMode = SpriteImportMode.Single;
        ti.spritePixelsPerUnit = 100;
        ti.mipmapEnabled = false;
        ti.alphaIsTransparency = true;
        ti.filterMode = point ? FilterMode.Point : FilterMode.Bilinear;
        ti.textureCompression = TextureImporterCompression.Uncompressed;
        ti.spriteBorder = new Vector4(border, border, border, border);
        ti.SaveAndReimport();
    }

    static void FixImporters()
    {
        SetSingle(Dir + "/Window_Base.png", 4, true);
        SetSingle(Dir + "/Window_Header.png", 4, true);
        SetSingle(Dir + "/Windows_Button.png", 4, true);
        SetSingle(Dir + "/Windows_Button_Pressed.png", 4, true);
        SetSingle(Dir + "/Windows_Inner_Frame.png", 4, true);
        SetSingle(Dir + "/Background.jpg", 0, false);
        string pngtree = Dir + "/—Pngtree—abstract green background for free_2443119.jpg";
        if (File.Exists(Path.Combine(Directory.GetCurrentDirectory(), pngtree))) SetSingle(pngtree, 0, false);
        if (Directory.Exists(Dir + "/Icons"))
            foreach (var f in Directory.GetFiles(Dir + "/Icons", "*.png")) SetSingle(f.Replace('\\', '/'), 0, false);

        string prinbles = Dir + "/Prinbles_Asset_UNDER (v 1.1) (9_7_2023)/png@2x";
        if (Directory.Exists(prinbles))
        {
            foreach (var f in Directory.GetFiles(prinbles, "*.png", SearchOption.AllDirectories))
            {
                string p = f.Replace('\\', '/');
                int border = p.Contains("/Icon/") || p.Contains("/Star/") || p.Contains("/Bullet") ? 0 : 28;
                SetSingle(p, border, false);
            }
        }
    }

    static void GenerateBars()
    {
        string src = Path.Combine(Directory.GetCurrentDirectory(), Dir, "8875834-removebg-preview.png");
        var tex = new Texture2D(2, 2, TextureFormat.RGBA32, false);
        tex.LoadImage(File.ReadAllBytes(src));
        int W = tex.width, H = tex.height;
        var px = tex.GetPixels32();
        Color32 P(int x, int y) => px[y * W + x];

        // Bandas verticales (de arriba hacia abajo)
        var bands = new List<(int y0, int y1)>();
        int start = -1;
        for (int y = H - 1; y >= 0; y--)
        {
            bool on = P(W / 2, y).a > 60;
            if (on && start < 0) start = y;
            if (!on && start >= 0) { bands.Add((y + 1, start)); start = -1; }
        }
        if (start >= 0) bands.Add((0, start));
        if (bands.Count != 6) { Debug.LogError("[QUIPU-0] Se esperaban 6 barras, se detectaron " + bands.Count); return; }

        int bandH = bands.Min(b => b.y1 - b.y0 + 1);
        int minX = W, maxX = 0;
        for (int y = bands[0].y0; y <= bands[0].y1; y++)
            for (int x = 0; x < W; x++)
                if (P(x, y).a > 60) { minX = Mathf.Min(minX, x); maxX = Mathf.Max(maxX, x); }
        int w = maxX - minX + 1;

        List<(int s, int e)> Runs(int k)
        {
            int ym = (bands[k].y0 + bands[k].y1) / 2;
            var runs = new List<(int, int)>();
            int rs = -1;
            for (int x = minX; x <= maxX + 1; x++)
            {
                bool col = false;
                if (x <= maxX) { var p = P(x, ym); col = p.a > 200 && (Mathf.Max(p.r, p.g, p.b) - Mathf.Min(p.r, p.g, p.b)) > 70; }
                if (col && rs < 0) rs = x;
                if (!col && rs >= 0) { runs.Add((rs, x - 1)); rs = -1; }
            }
            var merged = new List<(int s, int e)>();
            foreach (var r in runs)
            {
                if (merged.Count > 0 && r.Item1 - merged[^1].e <= 4) merged[^1] = (merged[^1].s, r.Item2);
                else merged.Add((r.Item1, r.Item2));
            }
            return merged;
        }

        var geo = Runs(0);
        if (geo.Count != 12) { Debug.LogError("[QUIPU-0] Se esperaban 12 ranuras en la barra azul, hay " + geo.Count); return; }
        var c = geo.Select(r => (r.s + r.e) * 0.5f).ToArray();
        float sp = (c[11] - c[0]) / 11f;

        Color32[] Compose(int k, int n, bool track)
        {
            var o = new Color32[w * bandH];
            for (int y = 0; y < bandH; y++)
                for (int x = 0; x < w; x++) o[y * w + x] = P(minX + x, bands[k].y0 + y);
            void CopySlot(int dst, int srcSlot)
            {
                int dx = Mathf.RoundToInt(c[dst] - c[srcSlot]);
                int xa = Mathf.RoundToInt(c[dst] - sp * 0.5f), xb = Mathf.RoundToInt(c[dst] + sp * 0.5f);
                for (int x = xa; x < xb; x++)
                {
                    int sx = x - dx;
                    if (x < minX || x > maxX || sx < 0 || sx >= W) continue;
                    for (int y = 0; y < bandH; y++) o[y * w + (x - minX)] = P(sx, bands[k].y0 + y);
                }
            }
            if (track) { for (int j = 0; j < 2; j++) CopySlot(j, 2); }
            else { for (int j = n; j < 12; j++) CopySlot(j, n - 1); }
            return o;
        }

        Directory.CreateDirectory(Path.Combine(Directory.GetCurrentDirectory(), GenDir));
        void Save(string name, Color32[] data)
        {
            var t = new Texture2D(w, bandH, TextureFormat.RGBA32, false);
            t.SetPixels32(data); t.Apply();
            string path = $"{GenDir}/{name}.png";
            File.WriteAllBytes(Path.Combine(Directory.GetCurrentDirectory(), path), t.EncodeToPNG());
            AssetDatabase.ImportAsset(path, ImportAssetOptions.ForceUpdate);
            SetSingle(path, 0, false);
        }

        int nTrack = Runs(5).Count;
        Save("bar_track", Compose(5, nTrack, true));
        Save("bar_fill_blue", Compose(0, 12, false));
        Save("bar_fill_green", Compose(1, Runs(1).Count, false));
        Save("bar_fill_gold", Compose(2, Runs(2).Count, false));
        Save("bar_fill_red", Compose(4, Runs(4).Count, false));
        Debug.Log($"[QUIPU-0] Barras generadas en {GenDir} ({w}x{bandH}).");
    }
}
#endif
