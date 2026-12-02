using System.Collections.Generic;
using System.Linq;
using UnityEngine;

/// <summary>Visuales de tráfico en el mapa: ondas de impacto del meteorito, rutas Bézier de propagación QUIPU-0 y vuelos ECN.</summary>
public class MapTrafficVisuals : MonoBehaviour
{
    public IconRegistry iconRegistry;
    [SerializeField] float ambientPulseInterval = 2.4f;
    [SerializeField] float ambientEcnFlightInterval = 9.0f;

    readonly Dictionary<string, Vector3> regionCenters = new Dictionary<string, Vector3>();
    readonly List<AnimatedPulse> pulses = new List<AnimatedPulse>();
    readonly List<AnimatedFlight> flights = new List<AnimatedFlight>();
    readonly List<RingWave> rings = new List<RingWave>();

    QuipuSimulationManager mgr;
    Material lineMat;
    float pulseTimer, flightTimer;
    bool meteorEffectPlayed;

    class AnimatedPulse
    {
        public LineRenderer line;
        public Transform dot;
        public SpriteRenderer dotSr;
        public Vector3 p0, p1, p2;
        public float age, duration;
        public Color baseColor;
    }

    class AnimatedFlight
    {
        public LineRenderer line;
        public Transform plane;
        public SpriteRenderer planeSr;
        public Vector3 p0, p1, p2;
        public float age, duration;
        public bool blocked, deflected;
    }

    class RingWave
    {
        public LineRenderer line;
        public Vector3 center;
        public float age, duration, maxRadius;
        public Color color;
    }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void EnsureInstance()
    {
        if (FindAnyObjectByType<MapTrafficVisuals>() != null) return;
        var mgr = QuipuSimulationManager.Instance;
        if (mgr == null) return;
        var tv = mgr.gameObject.AddComponent<MapTrafficVisuals>();
        var hud = FindAnyObjectByType<GameHUD>();
        if (hud != null && hud.icons != null) tv.iconRegistry = hud.icons;
    }

    void Start()
    {
        mgr = QuipuSimulationManager.Instance;
        lineMat = new Material(Shader.Find("Sprites/Default"));

        // Asegurar RegionSporeField y capturar centros de los 25 departamentos
        foreach (var rv in FindObjectsByType<RegionView>())
        {
            var col = rv.GetComponent<Collider2D>();
            regionCenters[rv.regionId] = col != null ? col.bounds.center : rv.transform.position;

            if (rv.GetComponent<RegionSporeField>() == null)
                rv.gameObject.AddComponent<RegionSporeField>();

            var rmi = rv.GetComponent<RegionMapIcons>();
            if (rmi == null && iconRegistry != null)
            {
                rmi = rv.gameObject.AddComponent<RegionMapIcons>();
                rmi.iconRegistry = iconRegistry;
            }
        }

        if (mgr == null) return;
        mgr.OnRegionFirstReached += HandleRegionFirstReached;
        mgr.OnECNPlaneIncoming += HandleECNPlaneIncoming;
        mgr.OnGameStateChanged += HandleStateChanged;
    }

    void OnDestroy()
    {
        if (mgr == null) return;
        mgr.OnRegionFirstReached -= HandleRegionFirstReached;
        mgr.OnECNPlaneIncoming -= HandleECNPlaneIncoming;
        mgr.OnGameStateChanged -= HandleStateChanged;
    }

    void HandleStateChanged(GameState s)
    {
        if (s == GameState.WaitingForMeteorDrop) meteorEffectPlayed = false;
    }

    void HandleRegionFirstReached(string regionId)
    {
        if (!regionCenters.TryGetValue(regionId, out var dest)) return;

        // Primer departamento = Impacto del Meteorito QUIPU-0
        if (!meteorEffectPlayed || (mgr != null && mgr.ReachedCount <= 1))
        {
            meteorEffectPlayed = true;
            SpawnMeteorImpact(dest);
            return;
        }

        // Buscar vecino ya alcanzado para dibujar la ruta de contagio
        var st = mgr.GetRegionState(regionId);
        if (st == null) return;
        Vector3 origin = dest;
        float bestDist = float.MaxValue;
        foreach (var nid in st.data.neighborRegionIds)
        {
            var nst = mgr.GetRegionState(nid);
            if (nst != null && nst.isReached && regionCenters.TryGetValue(nid, out var np))
            {
                float d = (np - dest).sqrMagnitude;
                if (d < bestDist) { bestDist = d; origin = np; }
            }
        }
        if (bestDist < float.MaxValue) SpawnPropagationPulse(origin, dest, true);
    }

    void HandleECNPlaneIncoming(string regionId, bool blocked)
    {
        if (regionCenters.TryGetValue(regionId, out var dest))
            SpawnECNFlight(dest, blocked);
    }

    void Update()
    {
        if (mgr == null) mgr = QuipuSimulationManager.Instance;
        if (mgr == null) return;

        float speedMult = mgr.State == GameState.Playing ? (int)mgr.Speed : 0f;
        float simDt = Time.deltaTime * speedMult;

        if (simDt > 0f)
        {
            // Pulsos periódicos entre regiones conectadas ya alcanzadas
            pulseTimer += simDt;
            if (pulseTimer >= ambientPulseInterval)
            {
                pulseTimer = 0f;
                TrySpawnAmbientPulse();
            }

            // Vuelos ECN ambientales cuando alerta >= 15% (más frecuentes al >= 50%)
            if (mgr.ecnInterventionPercent >= 15f)
            {
                float interval = mgr.ecnInterventionPercent >= 50f ? ambientEcnFlightInterval * 0.38f : ambientEcnFlightInterval;
                flightTimer += simDt;
                if (flightTimer >= interval)
                {
                    flightTimer = 0f;
                    TrySpawnAmbientECNFlight();
                }
            }
        }

        UpdatePulses(simDt);
        UpdateFlights(simDt);
        UpdateRings(Time.unscaledDeltaTime);
    }

    void TrySpawnAmbientPulse()
    {
        var reached = mgr.RegionStates.Values.Where(s => s.isReached).ToList();
        if (reached.Count < 2) return;
        var src = reached[Random.Range(0, reached.Count)];
        var validNbrs = src.data.neighborRegionIds
            .Where(nid => { var n = mgr.GetRegionState(nid); return n != null && n.isReached && regionCenters.ContainsKey(nid); })
            .ToList();
        if (validNbrs.Count == 0 || !regionCenters.TryGetValue(src.regionId, out var p0)) return;
        string dstId = validNbrs[Random.Range(0, validNbrs.Count)];
        SpawnPropagationPulse(p0, regionCenters[dstId], false);
    }

    void TrySpawnAmbientECNFlight()
    {
        var airports = mgr.RegionStates.Values.Where(s => s.data.hasAirport && regionCenters.ContainsKey(s.regionId)).ToList();
        if (airports.Count == 0) return;
        var target = airports[Random.Range(0, airports.Count)];
        SpawnECNFlight(regionCenters[target.regionId], target.airportBlockaded);
    }

    // ---------------- Meteorito ----------------
    void SpawnMeteorImpact(Vector3 center)
    {
        SpawnRing(center, 2.4f, 1.15f, new Color(0.45f, 1f, 0.35f, 1f));
        SpawnRing(center, 1.5f, 0.75f, new Color(0.25f, 1f, 0.85f, 1f));

        // Estallido corto de partículas
        var go = new GameObject("MeteorImpactBurst");
        go.transform.position = new Vector3(center.x, center.y, -0.4f);
        var ps = go.AddComponent<ParticleSystem>();
        var main = ps.main;
        main.duration = 0.6f;
        main.loop = false;
        main.startLifetime = new ParticleSystem.MinMaxCurve(0.45f, 0.9f);
        main.startSpeed = new ParticleSystem.MinMaxCurve(1.4f, 3.2f);
        main.startSize = new ParticleSystem.MinMaxCurve(0.10f, 0.22f);
        main.startColor = new ParticleSystem.MinMaxGradient(new Color(0.55f, 1f, 0.25f), new Color(0.25f, 1f, 0.8f));
        main.stopAction = ParticleSystemStopAction.Destroy;

        var em = ps.emission;
        em.rateOverTime = 0;
        em.SetBursts(new[] { new ParticleSystem.Burst(0f, 26) });

        var shape = ps.shape;
        shape.shapeType = ParticleSystemShapeType.Circle;
        shape.radius = 0.1f;

        var rend = ps.GetComponent<ParticleSystemRenderer>();
        rend.sharedMaterial = RegionSporeField.GetSharedParticleMaterial();
        rend.sortingOrder = 8;
        ps.Play();
    }

    void SpawnRing(Vector3 center, float maxRadius, float duration, Color color)
    {
        var go = new GameObject("RingWave");
        var lr = go.AddComponent<LineRenderer>();
        lr.sharedMaterial = lineMat;
        lr.loop = true;
        lr.useWorldSpace = true;
        lr.positionCount = 36;
        lr.startWidth = 0.09f;
        lr.endWidth = 0.09f;
        lr.sortingOrder = 7;
        rings.Add(new RingWave { line = lr, center = new Vector3(center.x, center.y, -0.35f), duration = duration, maxRadius = maxRadius, color = color });
    }

    // ---------------- Pulsos Bézier QUIPU-0 ----------------
    void SpawnPropagationPulse(Vector3 from, Vector3 to, bool bright)
    {
        var go = new GameObject("QuipuPulse");
        var lr = go.AddComponent<LineRenderer>();
        lr.sharedMaterial = lineMat;
        lr.useWorldSpace = true;
        lr.positionCount = 16;
        lr.startWidth = bright ? 0.055f : 0.035f;
        lr.endWidth = bright ? 0.025f : 0.015f;
        lr.sortingOrder = 6;

        Vector3 mid = (from + to) * 0.5f;
        Vector3 perp = Vector3.Cross((to - from).normalized, Vector3.forward);
        Vector3 ctrl = mid + perp * (Vector3.Distance(from, to) * 0.25f * (Random.value > 0.5f ? 1f : -1f));
        from.z = to.z = ctrl.z = -0.3f;

        for (int i = 0; i < 16; i++)
            lr.SetPosition(i, Bezier(from, ctrl, to, i / 15f));

        var dotGo = new GameObject("Dot");
        dotGo.transform.SetParent(go.transform, false);
        dotGo.transform.position = from;
        var sr = dotGo.AddComponent<SpriteRenderer>();
        sr.sprite = RegionSporeField.GetSharedDotSprite();
        sr.sortingOrder = 7;
        float sc = (bright ? 0.22f : 0.16f) / Mathf.Max(0.01f, sr.sprite.bounds.size.x);
        dotGo.transform.localScale = Vector3.one * sc;

        Color col = bright ? new Color(0.45f, 1f, 0.45f, 1f) : new Color(0.25f, 0.95f, 0.85f, 0.85f);
        pulses.Add(new AnimatedPulse { line = lr, dot = dotGo.transform, dotSr = sr, p0 = from, p1 = ctrl, p2 = to, duration = 2.0f, baseColor = col });
    }

    // ---------------- Vuelos ECN ----------------
    void SpawnECNFlight(Vector3 target, bool blocked)
    {
        // Origen desde el borde exterior (océano Pacífico oeste o frontera norte)
        Vector3 origin = Random.value > 0.35f
            ? new Vector3(-6.2f, target.y + Random.Range(-1.5f, 2.5f), -0.35f)
            : new Vector3(target.x + Random.Range(-3f, 3f), 8.2f, -0.35f);
        target.z = -0.35f;

        Vector3 mid = (origin + target) * 0.5f;
        Vector3 perp = Vector3.Cross((target - origin).normalized, Vector3.forward);
        Vector3 ctrl = mid + perp * (Vector3.Distance(origin, target) * 0.22f);
        ctrl.z = -0.35f;

        var go = new GameObject("ECNFlight");
        var lr = go.AddComponent<LineRenderer>();
        lr.sharedMaterial = lineMat;
        lr.useWorldSpace = true;
        lr.positionCount = 1;
        lr.SetPosition(0, origin);
        lr.startWidth = 0.045f;
        lr.endWidth = 0.015f;
        lr.sortingOrder = 6;
        lr.startColor = new Color(0.95f, 0.15f, 0.18f, 0.65f);
        lr.endColor = new Color(0.95f, 0.15f, 0.18f, 0.15f);

        var planeGo = new GameObject("Plane");
        planeGo.transform.SetParent(go.transform, false);
        planeGo.transform.position = origin;
        var sr = planeGo.AddComponent<SpriteRenderer>();
        sr.sprite = (iconRegistry != null && iconRegistry.airportIcon != null) ? iconRegistry.airportIcon : RegionSporeField.GetSharedDotSprite();
        sr.color = new Color(0.95f, 0.15f, 0.18f, 1f);
        sr.sortingOrder = 7;
        float sc = 0.34f / Mathf.Max(0.01f, sr.sprite.bounds.size.x);
        planeGo.transform.localScale = Vector3.one * sc;

        flights.Add(new AnimatedFlight { line = lr, plane = planeGo.transform, planeSr = sr, p0 = origin, p1 = ctrl, p2 = target, duration = 3.2f, blocked = blocked });
    }

    // ---------------- Updates ----------------
    void UpdatePulses(float dt)
    {
        for (int i = pulses.Count - 1; i >= 0; i--)
        {
            var p = pulses[i];
            p.age += dt;
            float t = Mathf.Clamp01(p.age / p.duration);
            float moveT = Mathf.Clamp01(t * 1.4f);
            p.dot.position = Bezier(p.p0, p.p1, p.p2, moveT);

            float alpha = 1f - t;
            Color c = p.baseColor; c.a = alpha * 0.7f;
            p.line.startColor = new Color(c.r, c.g, c.b, c.a * 0.25f);
            p.line.endColor = c;
            p.dotSr.color = new Color(c.r, c.g, c.b, moveT < 1f ? 1f : alpha);

            if (p.age >= p.duration)
            {
                Destroy(p.line.gameObject);
                pulses.RemoveAt(i);
            }
        }
    }

    void UpdateFlights(float dt)
    {
        for (int i = flights.Count - 1; i >= 0; i--)
        {
            var f = flights[i];
            f.age += dt;
            float t = Mathf.Clamp01(f.age / f.duration);

            if (f.blocked && !f.deflected && t >= 0.80f)
            {
                f.deflected = true;
                SpawnRing(f.p2, 0.9f, 0.6f, new Color(0.25f, 1f, 0.55f, 1f));
                // Invertir ruta para rebotar hacia el exterior
                Vector3 cur = f.plane.position;
                Vector3 escape = new Vector3(-6.8f, cur.y + 2.0f, cur.z);
                f.p0 = cur;
                f.p1 = (cur + escape) * 0.5f + Vector3.up * 1.2f;
                f.p2 = escape;
                f.age = 0f;
                f.duration = 1.6f;
                f.planeSr.color = new Color(0.35f, 1f, 0.6f, 0.9f);
                f.line.startColor = new Color(0.3f, 1f, 0.55f, 0.5f);
                continue;
            }

            Vector3 prev = f.plane.position;
            Vector3 pos = Bezier(f.p0, f.p1, f.p2, t);
            f.plane.position = pos;
            Vector3 dir = pos - prev;
            if (dir.sqrMagnitude > 0.00001f)
                f.plane.rotation = Quaternion.Euler(0, 0, Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg - 45f);

            // Actualizar estela curva hasta t
            int segs = 14;
            f.line.positionCount = segs;
            float tStart = Mathf.Max(0f, t - 0.35f);
            for (int s = 0; s < segs; s++)
                f.line.SetPosition(s, Bezier(f.p0, f.p1, f.p2, Mathf.Lerp(tStart, t, s / (float)(segs - 1))));

            if (f.age >= f.duration)
            {
                Destroy(f.line.gameObject);
                flights.RemoveAt(i);
            }
        }
    }

    void UpdateRings(float dt)
    {
        for (int i = rings.Count - 1; i >= 0; i--)
        {
            var r = rings[i];
            r.age += dt;
            float t = Mathf.Clamp01(r.age / r.duration);
            float ease = 1f - Mathf.Pow(1f - t, 2f);
            float rad = Mathf.Lerp(0.12f, r.maxRadius, ease);
            int n = r.line.positionCount;
            for (int k = 0; k < n; k++)
            {
                float ang = (k / (float)n) * Mathf.PI * 2f;
                r.line.SetPosition(k, r.center + new Vector3(Mathf.Cos(ang) * rad, Mathf.Sin(ang) * rad, 0f));
            }
            Color c = r.color; c.a = 1f - t;
            r.line.startColor = c;
            r.line.endColor = c;
            r.line.startWidth = Mathf.Lerp(0.11f, 0.015f, t);
            r.line.endWidth = r.line.startWidth;

            if (r.age >= r.duration)
            {
                Destroy(r.line.gameObject);
                rings.RemoveAt(i);
            }
        }
    }

    static Vector3 Bezier(Vector3 a, Vector3 b, Vector3 c, float t)
    {
        float u = 1f - t;
        return u * u * a + 2f * u * t * b + t * t * c;
    }
}
