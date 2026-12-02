#if UNITY_EDITOR
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

/// <summary>Configura la importación de Assets/Audios/, asigna música/SFX a AudioManager y conecta UIButtonAudio.</summary>
public static class AudioSetupTool
{
    const string AudioDir = "Assets/Audios";

    [MenuItem("PERU 2030/Configure Audio And Wire Manager")]
    public static void ConfigureAndWire()
    {
        ConfigureAudioImporters();

        var gm = GameObject.Find("GameManagers");
        if (gm == null) { Debug.LogError("[PERU 2030] No existe GameManagers en la escena."); return; }
        var am = gm.GetComponent<AudioManager>() ?? gm.AddComponent<AudioManager>();

        am.bgMusicMenu = FindClipByPartial("Lucha Reyes-Regresa-12-02-2026");
        am.bgMusicGameplay = FindClipByPartial("EL CONDOR PASA-12-02-2026");

        am.sfxClick = LoadOgg("click_002.ogg");
        am.sfxHover = LoadOgg("tick_001.ogg");
        am.sfxRegionSelect = LoadOgg("select_005.ogg");
        am.sfxSpeedToggle = LoadOgg("switch_003.ogg");
        am.sfxPanelOpen = LoadOgg("open_002.ogg");
        am.sfxPanelClose = LoadOgg("close_002.ogg");
        am.sfxBack = LoadOgg("back_002.ogg");

        am.sfxMeteorDrop = LoadOgg("bong_001.ogg");
        am.sfxBubbleSpread = LoadOgg("pluck_002.ogg");
        am.sfxBubbleMilestone = LoadOgg("confirmation_002.ogg");
        am.sfxBubbleBono = LoadOgg("glitch_002.ogg");
        am.sfxECNAlert = LoadOgg("glitch_004.ogg");
        am.sfxECNBlocked = LoadOgg("confirmation_003.ogg");
        am.sfxUpgradeBuy = LoadOgg("confirmation_001.ogg");
        am.sfxUpgradeDevolve = LoadOgg("minimize_006.ogg");
        am.sfxError = LoadOgg("error_003.ogg");
        am.sfxMutation = LoadOgg("maximize_008.ogg");
        am.sfxEventPopup = LoadOgg("glass_003.ogg");
        am.sfxVictory = LoadOgg("confirmation_004.ogg");
        am.sfxDefeat = LoadOgg("error_007.ogg");
        EditorUtility.SetDirty(am);

        int wiredButtons = WireAllButtons();

        EditorSceneManager.MarkSceneDirty(SceneManager.GetActiveScene());
        EditorSceneManager.SaveOpenScenes();
        Debug.Log($"[PERU 2030] Audio configurado (Streaming MP3 + DecompressOnLoad OGG), AudioManager enlazado y {wiredButtons} botones con UIButtonAudio.");
    }

    static void ConfigureAudioImporters()
    {
        if (!Directory.Exists(Path.Combine(Directory.GetCurrentDirectory(), AudioDir))) return;
        foreach (var file in Directory.GetFiles(AudioDir))
        {
            string ext = Path.GetExtension(file).ToLowerInvariant();
            if (ext != ".mp3" && ext != ".ogg" && ext != ".wav") continue;

            string assetPath = file.Replace('\\', '/');
            var ai = AssetImporter.GetAtPath(assetPath) as AudioImporter;
            if (ai == null) continue;

            bool isMusic = ext == ".mp3" || assetPath.Contains("Lucha Reyes") || assetPath.Contains("CONDOR PASA");
            var settings = ai.defaultSampleSettings;
            settings.loadType = isMusic ? AudioClipLoadType.Streaming : AudioClipLoadType.DecompressOnLoad;
            ai.defaultSampleSettings = settings;
            ai.SaveAndReimport();
        }
        AssetDatabase.Refresh();
    }

    static AudioClip FindClipByPartial(string partial)
    {
        string p = AssetDatabase.FindAssets("t:AudioClip", new[] { AudioDir })
            .Select(AssetDatabase.GUIDToAssetPath)
            .FirstOrDefault(path => path.IndexOf(partial, System.StringComparison.OrdinalIgnoreCase) >= 0);
        if (string.IsNullOrEmpty(p)) { Debug.LogWarning("[PERU 2030] No se encontró música: " + partial); return null; }
        return AssetDatabase.LoadAssetAtPath<AudioClip>(p);
    }

    static AudioClip LoadOgg(string fileName)
    {
        var clip = AssetDatabase.LoadAssetAtPath<AudioClip>($"{AudioDir}/{fileName}");
        if (clip == null) Debug.LogWarning("[PERU 2030] Falta SFX: " + fileName);
        return clip;
    }

    public static int WireAllButtons()
    {
        var canvas = GameObject.Find("GameHUDCanvas");
        if (canvas == null) return 0;
        int count = 0;
        foreach (var btn in canvas.GetComponentsInChildren<Button>(true))
        {
            var ua = btn.GetComponent<UIButtonAudio>() ?? btn.gameObject.AddComponent<UIButtonAudio>();
            string n = btn.gameObject.name;
            if (n.StartsWith("Pause") || n.StartsWith("Speed") || n.StartsWith("Tab_"))
                ua.clickKind = UIButtonSoundKind.SpeedOrTab;
            else if (n == "EvolveButton" || n == "HowToPlayButton" || n == "GearButton")
                ua.clickKind = UIButtonSoundKind.PanelOpen;
            else if (n == "CloseButton" || n == "Continue" || n == "ContinueButton")
                ua.clickKind = UIButtonSoundKind.PanelClose;
            else if (n == "MainMenu" || n == "QuitButton")
                ua.clickKind = UIButtonSoundKind.Back;
            else if (n == "DevolveButton" || n == "MuteButton")
                ua.clickKind = UIButtonSoundKind.Silent;
            else
                ua.clickKind = UIButtonSoundKind.DefaultClick;

            EditorUtility.SetDirty(ua);
            count++;
        }
        return count;
    }
}
#endif

