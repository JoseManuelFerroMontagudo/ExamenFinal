#if UNITY_EDITOR
using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

public static class QuipuDataGenerator
{
    const string RegionsPath = "Assets/Data/Regions";
    const string UpgradesPath = "Assets/Data/Upgrades";

    static T CreateOrLoad<T>(string path) where T : ScriptableObject
    {
        var a = AssetDatabase.LoadAssetAtPath<T>(path);
        if (a == null)
        {
            a = ScriptableObject.CreateInstance<T>();
            AssetDatabase.CreateAsset(a, path);
        }
        return a;
    }

    [MenuItem("QUIPU-0/Generate All Data Assets")]
    public static void GenerateAll()
    {
        GenerateRegions();
        GenerateUpgrades();
        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
        Debug.Log("[QUIPU-0] Assets generados: 25 RegionData + 21 UpgradeNodeData.");
    }

    // ------------------------------------------------------------------ REGIONES
    class R
    {
        public string id, neighbors; public BiomeType biome; public long pop; public float conn;
        public bool mine, oil, ai, air; public float x, y;
    }

    static R Reg(string id, BiomeType b, long pop, float conn, bool mine, bool oil, bool ai, bool air, float x, float y, string neighbors)
        => new R { id = id, biome = b, pop = pop, conn = conn, mine = mine, oil = oil, ai = ai, air = air, x = x, y = y, neighbors = neighbors };

    static void GenerateRegions()
    {
        const BiomeType C = BiomeType.Costa, S = BiomeType.Sierra, V = BiomeType.Selva;
        var list = new List<R>
        {
            Reg("Amazonas", V, 430000, 0.20f, false, false, false, false, 0.26f, 0.72f, "Loreto,San Martín,La Libertad,Cajamarca"),
            Reg("Ancash", S, 1200000, 0.50f, true, false, true, false, 0.29f, 0.48f, "La Libertad,Huánuco,Lima"),
            Reg("Apurímac", S, 430000, 0.25f, true, false, false, false, 0.67f, 0.24f, "Cuzco,Ayacucho,Arequipa"),
            Reg("Arequipa", C, 1500000, 0.80f, true, false, false, true, 0.70f, 0.14f, "Ica,Ayacucho,Apurímac,Cuzco,Puno,Moquegua"),
            Reg("Ayacucho", S, 670000, 0.30f, true, false, false, false, 0.56f, 0.24f, "Huancavelica,Junín,Cuzco,Apurímac,Arequipa,Ica"),
            Reg("Cajamarca", S, 1500000, 0.35f, true, false, false, false, 0.22f, 0.65f, "Piura,Lambayeque,La Libertad,Amazonas"),
            Reg("Callao", C, 1100000, 0.95f, false, false, false, true, 0.33f, 0.345f, "Lima"),
            Reg("Cuzco", S, 1400000, 0.50f, true, false, true, true, 0.74f, 0.29f, "Ucayali,Junín,Madre de Dios,Puno,Arequipa,Apurímac,Ayacucho"),
            Reg("Huancavelica", S, 360000, 0.15f, true, false, false, false, 0.50f, 0.29f, "Junín,Ayacucho,Ica,Lima"),
            Reg("Huánuco", S, 760000, 0.30f, false, false, false, false, 0.41f, 0.48f, "Ancash,La Libertad,San Martín,Ucayali,Pasco,Lima"),
            Reg("Ica", C, 990000, 0.70f, false, false, false, false, 0.44f, 0.23f, "Lima,Huancavelica,Ayacucho,Arequipa"),
            Reg("Junín", S, 1400000, 0.50f, true, false, true, false, 0.50f, 0.375f, "Pasco,Lima,Huancavelica,Ayacucho,Cuzco,Ucayali"),
            Reg("La Libertad", C, 2000000, 0.75f, true, false, false, false, 0.23f, 0.56f, "Cajamarca,Amazonas,San Martín,Huánuco,Ancash"),
            Reg("Lambayeque", C, 1300000, 0.70f, false, false, false, false, 0.11f, 0.65f, "Piura,Cajamarca"),
            Reg("Lima", C, 10500000, 0.95f, false, false, true, true, 0.36f, 0.35f, "Ancash,Huánuco,Pasco,Junín,Huancavelica,Ica,Callao"),
            Reg("Loreto", V, 900000, 0.25f, false, true, false, true, 0.54f, 0.76f, "Amazonas,San Martín,Ucayali"),
            Reg("Madre de Dios", V, 150000, 0.20f, false, false, false, false, 0.86f, 0.35f, "Ucayali,Cuzco,Puno"),
            Reg("Moquegua", C, 190000, 0.60f, true, false, false, false, 0.83f, 0.08f, "Arequipa,Puno,Tacna"),
            Reg("Pasco", S, 270000, 0.30f, true, false, true, false, 0.48f, 0.43f, "Huánuco,Junín,Ucayali,Lima"),
            Reg("Piura", C, 2000000, 0.70f, false, true, false, true, 0.10f, 0.72f, "Tumbes,Lambayeque,Cajamarca"),
            Reg("Puno", S, 1200000, 0.30f, true, false, true, false, 0.90f, 0.18f, "Madre de Dios,Cuzco,Arequipa,Moquegua,Tacna"),
            Reg("San Martín", V, 860000, 0.35f, false, false, false, false, 0.37f, 0.65f, "Loreto,Amazonas,La Libertad,Huánuco"),
            Reg("Tacna", C, 370000, 0.65f, true, false, false, false, 0.88f, 0.04f, "Moquegua,Puno"),
            Reg("Tumbes", C, 250000, 0.60f, false, false, false, false, 0.07f, 0.80f, "Piura"),
            Reg("Ucayali", V, 590000, 0.30f, false, true, false, false, 0.62f, 0.48f, "Loreto,Huánuco,Pasco,Junín,Cuzco,Madre de Dios"),
        };

        // Simetrizar fronteras
        var adj = list.ToDictionary(r => r.id, r => new List<string>(r.neighbors.Split(',')));
        foreach (var r in list)
            foreach (var n in adj[r.id].ToList())
                if (adj.ContainsKey(n) && !adj[n].Contains(r.id)) adj[n].Add(r.id);

        foreach (var r in list)
        {
            var a = CreateOrLoad<RegionData>($"{RegionsPath}/Region_{r.id}.asset");
            a.regionId = r.id; a.displayName = r.id; a.biome = r.biome; a.population = r.pop;
            a.digitalConnectivity = Mathf.Clamp(r.conn, 0.1f, 1f);
            a.hasMine = r.mine; a.hasOil = r.oil; a.hasAICluster = r.ai; a.hasAirport = r.air;
            a.neighborRegionIds = adj[r.id];
            a.normalizedGeoPos = new Vector2(r.x, r.y);
            EditorUtility.SetDirty(a);
        }
    }

    // ------------------------------------------------------------------ MEJORAS
    static void U(string id, string title, string desc, UpgradeBranch br, int cost, int refund,
        float dig, float wom, float river, float eco, float infra, float vis, float ecn, float fw, float bono,
        BiomeAdaptation ad, string reqs, float x, float y)
    {
        var a = CreateOrLoad<UpgradeNodeData>($"{UpgradesPath}/{id}.asset");
        a.upgradeId = id; a.title = title; a.description = desc; a.branch = br;
        a.codePointCost = cost; a.devolveRefund = refund; a.canMutatePassively = br == UpgradeBranch.Impacto;
        a.digitalSpreadBonus = dig; a.wordOfMouthBonus = wom; a.riverSpreadBonus = river;
        a.ecoRecoveryRateBonus = eco; a.infraDismantleRateBonus = infra;
        a.visibilityIncrease = vis; a.ecnAlertMultiplier = ecn;
        a.firewallBypassBonus = fw; a.bonoResistanceBonus = bono; a.biomeAdaptation = ad;
        a.requiredUpgradeIds = string.IsNullOrEmpty(reqs) ? new List<string>() : reqs.Split(',').ToList();
        a.treePosition = new Vector2(x, y);
        EditorUtility.SetDirty(a);
    }

    static void GenerateUpgrades()
    {
        const UpgradeBranch P = UpgradeBranch.Propagacion, I = UpgradeBranch.Impacto, E = UpgradeBranch.Resiliencia;
        const BiomeAdaptation N = BiomeAdaptation.None;

        // Propagación (columna x=0)
        U("prop_viral_videos", "Videos Virales Cortos", "Fragmentos de código en clips de 15 segundos que nadie puede dejar de ver.", P, 8, 0, 0.25f, 0, 0, 0, 0, 0.05f, 1f, 0, 0, N, "", 0, 0);
        U("prop_message_chains", "Cadenas de Mensajería", "'Reenvía a 10 contactos para proteger tu cuenca.' Funcionó.", P, 12, 0, 0.2f, 0, 0, 0, 0, 0.05f, 1f, 0, 0, N, "prop_viral_videos", 0, 1);
        U("prop_ai_server_injection", "Inyección en Servidores IA", "Usa los propios Mega-Clústeres para replicar a QUIPU-0. Muy visible.", P, 40, 0, 0.45f, 0, 0, 0, 0, 0.12f, 1.3f, 0.1f, 0, N, "prop_message_chains", 0, 2);
        U("prop_market_wom", "Boca a Boca en Mercados", "Casera a casera, el mensaje cruza cualquier firewall.", P, 8, 0, 0, 0.3f, 0, 0, 0, 0.02f, 1f, 0.1f, 0, N, "", 1, 0);
        U("prop_interprovincial_buses", "Buses Interprovinciales", "Cada pasajero es un portador. Cada paradero, un nodo.", P, 15, 0, 0, 0.25f, 0, 0, 0, 0.03f, 1f, 0, 0, N, "prop_market_wom", 1, 1);
        U("prop_community_radio", "Radios FM Comunitarias", "La sierra escucha. La Auditoría de Red también.", P, 12, 0, 0.05f, 0.2f, 0, 0, 0, 0.04f, 1f, 0, 0, N, "prop_market_wom", 1, 2);
        U("prop_river_spores", "Esporas en Cuencas Hidrográficas", "Las esporas viajan río abajo hasta la selva baja.", P, 20, 0, 0, 0, 0.45f, 0.05f, 0, 0.02f, 1f, 0, 0, N, "prop_interprovincial_buses", 1, 3);

        // Impacto (columna x=2) - todos canMutatePassively + devolve
        U("imp_tailings_purification", "Purificación de Relaves", "Microorganismos digieren los relaves mineros.", I, 30, 15, 0, 0, 0, 0.30f, 0, 0.03f, 1f, 0, 0, N, "", 2, 0);
        U("imp_soil_bioremediation", "Biorremediación de Suelos", "El suelo muerto vuelve a pensar en raíces.", I, 25, 12, 0, 0, 0, 0.25f, 0, 0.02f, 1f, 0, 0, N, "", 3, 0);
        U("imp_accelerated_reforestation", "Reforestación Acelerada", "Semillas tecno-orgánicas brotan en días.", I, 35, 17, 0, 0, 0, 0.40f, 0, 0.03f, 1f, 0, 0, N, "imp_soil_bioremediation", 3, 1);
        U("imp_smart_rust", "Óxido Inteligente (Excavadoras)", "El óxido elige qué pieza corroer primero.", I, 30, 15, 0, 0, 0, 0, 0.30f, 0.05f, 1f, 0, 0, N, "", 2, 1);
        U("imp_halt_shafts_wells", "Paro de Socavones y Pozos", "Los pozos petroleros y socavones se detienen en silencio.", I, 40, 20, 0, 0, 0, 0.10f, 0.35f, 0.08f, 1.2f, 0, 0, N, "imp_smart_rust", 2, 2);
        U("imp_ai_cooling_glitch", "Glitch de Refrigeración IA", "Los clústeres se sobrecalientan 'sin motivo'. Activa alerta de contención.", I, 60, 30, 0, 0, 0, 0, 0.30f, 0.15f, 2.0f, 0, 0, N, "imp_halt_shafts_wells", 2, 3);
        U("imp_ai_cluster_shortcircuit", "Cortocircuito Total de Clústeres IA", "Apaga los Mega-Clústeres. El Consorcio Externo responderá de inmediato.", I, 100, 50, 0, 0, 0, 0.10f, 0.60f, 0.30f, 3.0f, 0, 0, N, "imp_ai_cooling_glitch", 2, 4);

        // Resiliencia (columna x=4)
        U("res_mesh_network", "Red Mesh Clandestina", "Antenas caseras que rodean los firewalls de Seguridad Corporativa.", E, 20, 0, 0, 0, 0, 0, 0, 0.02f, 1f, 0.40f, 0, N, "prop_market_wom", 4, 0);
        U("res_quipu_encryption", "Encriptación Quipu", "Nudos matemáticos que ninguna campaña de desinformación descifra.", E, 25, 0, 0, 0, 0, 0, 0, -0.10f, 1f, 0.30f, 0, N, "res_mesh_network", 4, 1);
        U("res_vidalvideos_leak", "Transparencia de Informes Ambientales", "Expone estudios ocultos de impacto hídrico y anula campañas de distracción corporativa.", E, 25, 0, 0, 0, 0, 0, 0, 0.03f, 1f, 0, 0.40f, N, "prop_viral_videos", 5, 0);
        U("res_ai_tariff_exposer", "Expositor de Tarifas IA / Alza del Dólar", "Muestra cuánto cobra la suscripción de agua. Indigna y blinda.", E, 35, 0, 0.10f, 0, 0, 0, 0, 0.05f, 1f, 0, 0.30f, N, "res_vidalvideos_leak", 5, 1);
        U("res_highland_strain", "Cepa Altoandina", "Se adapta al frío y la altura de la sierra.", E, 30, 0, 0, 0, 0, 0, 0, 0, 1f, 0, 0, BiomeAdaptation.Sierra, "prop_market_wom", 6, 0);
        U("res_amazon_strain", "Cepa Amazónica", "Prospera en humedad y selva.", E, 30, 0, 0, 0, 0, 0, 0, 0, 1f, 0, 0, BiomeAdaptation.Selva, "prop_market_wom", 6, 1);
        U("res_coastal_desert_strain", "Cepa Desértica Costera", "Sobrevive en arena, smog y neblina.", E, 30, 0, 0, 0, 0, 0, 0, 0, 1f, 0, 0, BiomeAdaptation.Costa, "prop_market_wom", 6, 2);

        // Posiciones en píxeles de UI
        foreach (var guid in AssetDatabase.FindAssets("t:UpgradeNodeData", new[] { UpgradesPath }))
        {
            var a = AssetDatabase.LoadAssetAtPath<UpgradeNodeData>(AssetDatabase.GUIDToAssetPath(guid));
            a.treePosition = new Vector2(a.treePosition.x * 220f, -a.treePosition.y * 150f);
            EditorUtility.SetDirty(a);
        }
    }

    // ------------------------------------------------------------------ ESCENA
    [MenuItem("QUIPU-0/Setup Scene Managers")]
    public static void SetupScene()
    {
        var go = GameObject.Find("GameManagers");
        if (go == null) { go = new GameObject("GameManagers"); Undo.RegisterCreatedObjectUndo(go, "Create GameManagers"); }
        var mgr = go.GetComponent<QuipuSimulationManager>();
        if (mgr == null) mgr = go.AddComponent<QuipuSimulationManager>();

        var regions = AssetDatabase.FindAssets("t:RegionData", new[] { RegionsPath })
            .Select(g => AssetDatabase.LoadAssetAtPath<RegionData>(AssetDatabase.GUIDToAssetPath(g))).OrderBy(r => r.regionId).ToList();
        var ups = AssetDatabase.FindAssets("t:UpgradeNodeData", new[] { UpgradesPath })
            .Select(g => AssetDatabase.LoadAssetAtPath<UpgradeNodeData>(AssetDatabase.GUIDToAssetPath(g))).OrderBy(u => u.branch).ThenBy(u => u.treePosition.y * -1).ToList();

        var so = new SerializedObject(mgr);
        var pr = so.FindProperty("regions"); pr.arraySize = regions.Count;
        for (int i = 0; i < regions.Count; i++) pr.GetArrayElementAtIndex(i).objectReferenceValue = regions[i];
        var pu = so.FindProperty("upgrades"); pu.arraySize = ups.Count;
        for (int i = 0; i < ups.Count; i++) pu.GetArrayElementAtIndex(i).objectReferenceValue = ups[i];
        so.ApplyModifiedProperties();

        EditorSceneManager.MarkSceneDirty(SceneManager.GetActiveScene());
        EditorSceneManager.SaveOpenScenes();
        Debug.Log($"[QUIPU-0] GameManagers listo: {regions.Count} regiones, {ups.Count} mejoras asignadas.");
    }
}
#endif

