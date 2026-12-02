using System.Collections.Generic;
using UnityEngine;

/// <summary>Esporas/puntos luminosos contenidos dentro del PolygonCollider2D de cada departamento + partículas sutiles al >50% recuperado.</summary>
[RequireComponent(typeof(RegionView))]
public class RegionSporeField : MonoBehaviour
{
    [SerializeField] int minDots = 24;
    [SerializeField] int maxDots = 38;
    [SerializeField] float dotWorldSize = 0.14f;

    static Sprite sharedDotSprite;
    static Material sharedParticleMat;

    RegionView view;
    QuipuSimulationManager mgr;

    class Dot
    {
        public SpriteRenderer sr;
        public float baseScale;
        public float phase;
    }

    readonly List<Dot> dots = new List<Dot>();
    ParticleSystem risingSpores;
    bool particlesActive;

    public static Sprite GetSharedDotSprite()
    {
        if (sharedDotSprite != null) return sharedDotSprite;
        const int sz = 32;
        var tex = new Texture2D(sz, sz, TextureFormat.RGBA32, false);
        tex.wrapMode = TextureWrapMode.Clamp;
        float c = (sz - 1) * 0.5f;
        for (int y = 0; y < sz; y++)
        {
            for (int x = 0; x < sz; x++)
            {
                float d = Vector2.Distance(new Vector2(x, y), new Vector2(c, c)) / c;
                float a = Mathf.Clamp01(1f - d);
                a = a * a * (3f - 2f * a);
                tex.SetPixel(x, y, new Color(1f, 1f, 1f, a));
            }
        }
        tex.Apply();
        sharedDotSprite = Sprite.Create(tex, new Rect(0, 0, sz, sz), new Vector2(0.5f, 0.5f), 32f);
        return sharedDotSprite;
    }

    public static Material GetSharedParticleMaterial()
    {
        if (sharedParticleMat != null) return sharedParticleMat;
        var shader = Shader.Find("Sprites/Default");
        sharedParticleMat = new Material(shader);
        sharedParticleMat.mainTexture = GetSharedDotSprite().texture;
        return sharedParticleMat;
    }

    void Start()
    {
        view = GetComponent<RegionView>();
        mgr = QuipuSimulationManager.Instance;
        var poly = GetComponent<PolygonCollider2D>();
        if (view == null || poly == null) return;

        Bounds b = poly.bounds;
        float area = b.size.x * b.size.y;
        int targetCount = Mathf.Clamp(Mathf.RoundToInt(Mathf.Lerp(minDots, maxDots, Mathf.InverseLerp(0.4f, 6f, area))), 6, maxDots);

        var container = new GameObject("SporeField");
        container.transform.SetParent(transform, false);
        Vector3 ls = transform.lossyScale;
        container.transform.position = new Vector3(b.center.x, b.center.y, -0.15f);
        container.transform.localScale = new Vector3(
            1f / Mathf.Max(0.001f, ls.x),
            1f / Mathf.Max(0.001f, ls.y),
            1f);

        var validPoints = new List<Vector2>(targetCount);
        int maxTries = targetCount * 22;
        for (int i = 0; i < maxTries && validPoints.Count < targetCount; i++)
        {
            Vector2 pt = new Vector2(Random.Range(b.min.x, b.max.x), Random.Range(b.min.y, b.max.y));
            if (poly.OverlapPoint(pt)) validPoints.Add(pt);
        }
        if (validPoints.Count == 0) validPoints.Add(b.center);

        Sprite dotSprite = GetSharedDotSprite();
        float baseScale = dotWorldSize / Mathf.Max(0.01f, dotSprite.bounds.size.x);

        for (int i = 0; i < validPoints.Count; i++)
        {
            var go = new GameObject("Spore_" + i);
            go.transform.SetParent(container.transform, false);
            go.transform.position = new Vector3(validPoints[i].x, validPoints[i].y, -0.15f);
            float sc = baseScale * Random.Range(0.75f, 1.25f);
            go.transform.localScale = Vector3.one * sc;

            var sr = go.AddComponent<SpriteRenderer>();
            sr.sprite = dotSprite;
            sr.sortingOrder = 3;
            sr.enabled = false;

            dots.Add(new Dot { sr = sr, baseScale = sc, phase = Random.value * 6.28f });
        }

        CreateRisingSpores(container.transform, b.extents);
    }

    void CreateRisingSpores(Transform parent, Vector3 extents)
    {
        var go = new GameObject("RisingSporesPS");
        go.transform.SetParent(parent, false);
        go.transform.localPosition = Vector3.zero;

        risingSpores = go.AddComponent<ParticleSystem>();
        var main = risingSpores.main;
        main.playOnAwake = false;
        main.loop = true;
        main.maxParticles = 18;
        main.startLifetime = new ParticleSystem.MinMaxCurve(1.8f, 3.0f);
        main.startSpeed = new ParticleSystem.MinMaxCurve(0.18f, 0.42f);
        main.startSize = new ParticleSystem.MinMaxCurve(0.07f, 0.14f);
        main.startColor = new ParticleSystem.MinMaxGradient(new Color(0.55f, 1f, 0.35f, 0.85f), new Color(0.2f, 0.95f, 0.6f, 0.85f));
        main.simulationSpace = ParticleSystemSimulationSpace.World;

        var em = risingSpores.emission;
        em.rateOverTime = 2.8f;

        var shape = risingSpores.shape;
        shape.shapeType = ParticleSystemShapeType.Box;
        shape.scale = new Vector3(Mathf.Max(0.2f, extents.x * 1.1f), Mathf.Max(0.2f, extents.y * 1.1f), 0.1f);

        var vel = risingSpores.velocityOverLifetime;
        vel.enabled = true;
        vel.y = new ParticleSystem.MinMaxCurve(0.25f, 0.55f);

        var colLife = risingSpores.colorOverLifetime;
        colLife.enabled = true;
        var grad = new Gradient();
        grad.SetKeys(
            new[] { new GradientColorKey(new Color(0.6f, 1f, 0.35f), 0f), new GradientColorKey(new Color(0.2f, 1f, 0.65f), 1f) },
            new[] { new GradientAlphaKey(0f, 0f), new GradientAlphaKey(0.85f, 0.25f), new GradientAlphaKey(0f, 1f) });
        colLife.color = grad;

        var rend = risingSpores.GetComponent<ParticleSystemRenderer>();
        rend.sharedMaterial = GetSharedParticleMaterial();
        rend.sortingOrder = 4;

        risingSpores.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
    }

    void Update()
    {
        if (dots.Count == 0 || view == null) return;
        if (mgr == null) mgr = QuipuSimulationManager.Instance;
        if (mgr == null) return;

        var st = mgr.GetRegionState(view.regionId);
        if (st == null || !st.isReached)
        {
            if (particlesActive && risingSpores != null) { risingSpores.Stop(); particlesActive = false; }
            return;
        }

        int visibleCount = Mathf.Clamp(Mathf.CeilToInt((st.awarenessPercent / 100f) * dots.Count), 1, dots.Count);
        float disT = Mathf.Clamp01(st.dismantledPercent / 100f);
        Color neon = new Color(0.55f, 1f, 0.22f, 1f);
        Color emerald = new Color(0.15f, 0.98f, 0.58f, 1f);
        Color baseCol = Color.Lerp(neon, emerald, disT);
        float t = Time.time;

        for (int i = 0; i < dots.Count; i++)
        {
            var d = dots[i];
            bool show = i < visibleCount;
            if (d.sr.enabled != show) d.sr.enabled = show;
            if (!show) continue;

            float pulse = 0.5f + 0.5f * Mathf.Sin(t * 3.2f + d.phase);
            d.sr.transform.localScale = Vector3.one * (d.baseScale * (0.82f + 0.36f * pulse));
            d.sr.color = new Color(baseCol.r, baseCol.g, baseCol.b, 0.45f + 0.48f * pulse);
        }

        bool wantParticles = st.dismantledPercent >= 50f && mgr.State == GameState.Playing && mgr.Speed != GameSpeed.Pause;
        if (risingSpores != null && wantParticles != particlesActive)
        {
            particlesActive = wantParticles;
            if (wantParticles) risingSpores.Play();
            else risingSpores.Pause();
        }
    }
}

