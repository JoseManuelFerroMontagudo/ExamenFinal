#if UNITY_EDITOR
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

public static class BubbleSystemBuilder
{
    const string SheetPath = "Assets/Sprites/UI/Mobile - Plague Inc. - User Interface - Trait Hexagons.png";
    const string SheetPrefix = "Mobile - Plague Inc. - User Interface - Trait Hexagons_";
    const string RegistryPath = "Assets/Data/IconRegistry.asset";
    const string PrefabPath = "Assets/Prefabs/MapBubble.prefab";

    [MenuItem("QUIPU-0/Setup Bubble System")]
    public static void Setup()
    {
        var all = AssetDatabase.LoadAllAssetsAtPath(SheetPath).OfType<Sprite>().ToDictionary(s => s.name);
        Sprite S(int i) { all.TryGetValue(SheetPrefix + i, out var sp); if (sp == null) Debug.LogWarning("Falta sub-sprite " + i); return sp; }

        // IconRegistry (placeholders: hexágonos de Plague Inc.)
        var reg = AssetDatabase.LoadAssetAtPath<IconRegistry>(RegistryPath);
        if (reg == null) { reg = ScriptableObject.CreateInstance<IconRegistry>(); AssetDatabase.CreateAsset(reg, RegistryPath); }
        reg.bubbleSpreadSprite = S(2);      // verde
        reg.bubbleMilestoneSprite = S(16);  // dorado
        reg.bubbleBonoSprite = S(13);       // celeste
        reg.bubbleECNPlaneSprite = S(14);   // rojo
        reg.mineIcon = S(3);
        reg.oilIcon = S(17);
        reg.aiClusterIcon = S(7);
        reg.airportIcon = S(5);
        reg.firewallIcon = S(12);
        EditorUtility.SetDirty(reg);

        // Prefab
        var go = new GameObject("MapBubble");
        var sr = go.AddComponent<SpriteRenderer>();
        sr.sprite = reg.bubbleSpreadSprite;
        sr.sortingOrder = 10;
        var cc = go.AddComponent<CircleCollider2D>();
        cc.isTrigger = true;
        go.AddComponent<MapBubble>();
        var prefab = PrefabUtility.SaveAsPrefabAsset(go, PrefabPath).GetComponent<MapBubble>();
        Object.DestroyImmediate(go);
        AssetDatabase.SaveAssets();

        // GameManagers
        var gm = GameObject.Find("GameManagers");
        if (gm == null) { Debug.LogError("[QUIPU-0] No existe GameManagers en la escena."); return; }
        var spawner = gm.GetComponent<BubbleSpawner>() ?? gm.AddComponent<BubbleSpawner>();
        var so = new SerializedObject(spawner);
        so.FindProperty("iconRegistry").objectReferenceValue = reg;
        so.FindProperty("bubblePrefab").objectReferenceValue = prefab;
        so.ApplyModifiedProperties();

        EditorSceneManager.MarkSceneDirty(SceneManager.GetActiveScene());
        EditorSceneManager.SaveOpenScenes();
        Debug.Log("[QUIPU-0] Sistema de burbujas listo: IconRegistry + MapBubble.prefab + BubbleSpawner en GameManagers.");
    }
}
#endif

