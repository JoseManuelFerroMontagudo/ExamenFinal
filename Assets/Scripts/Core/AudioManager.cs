using System;
using UnityEngine;
using Random = UnityEngine.Random;

/// <summary>Sistema completo de música con crossfade (1.2s) y efectos de sonido (SFX) para Perú 2030.</summary>
public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance { get; private set; }

    [Header("Fuentes de audio")]
    [SerializeField] AudioSource menuMusicSource;
    [SerializeField] AudioSource gameMusicSource;
    [SerializeField] AudioSource sfxSource;

    [Header("Música de fondo (Streaming)")]
    public AudioClip bgMusicMenu;       // Lucha Reyes - Regresa
    public AudioClip bgMusicGameplay;   // El Cóndor Pasa
    [SerializeField] float menuBaseVolume = 0.45f;
    [SerializeField] float gameBaseVolume = 0.35f;
    [SerializeField] float crossfadeDuration = 1.2f;

    [Header("SFX UI y Navegación")]
    public AudioClip sfxClick;          // click_002.ogg
    public AudioClip sfxHover;          // tick_001.ogg
    public AudioClip sfxRegionSelect;   // select_005.ogg
    public AudioClip sfxSpeedToggle;    // switch_003.ogg
    public AudioClip sfxPanelOpen;      // open_002.ogg
    public AudioClip sfxPanelClose;     // close_002.ogg
    public AudioClip sfxBack;           // back_002.ogg

    [Header("SFX Mapa, Burbujas y Simulación")]
    public AudioClip sfxMeteorDrop;     // bong_001.ogg
    public AudioClip sfxBubbleSpread;   // pluck_002.ogg
    public AudioClip sfxBubbleMilestone;// confirmation_002.ogg
    public AudioClip sfxBubbleBono;     // glitch_002.ogg
    public AudioClip sfxECNAlert;       // glitch_004.ogg
    public AudioClip sfxECNBlocked;     // confirmation_003.ogg
    public AudioClip sfxUpgradeBuy;     // confirmation_001.ogg
    public AudioClip sfxUpgradeDevolve; // minimize_006.ogg
    public AudioClip sfxError;          // error_003.ogg
    public AudioClip sfxMutation;       // maximize_008.ogg
    public AudioClip sfxEventPopup;     // glass_003.ogg
    public AudioClip sfxVictory;        // confirmation_004.ogg
    public AudioClip sfxDefeat;         // error_007.ogg

    const string PrefMusic = "PERU2030_VolMusic";
    const string PrefSfx = "PERU2030_VolSfx";
    const string PrefMute = "PERU2030_Muted";

    public float MusicVolume { get; private set; } = 0.85f;
    public float SFXVolume { get; private set; } = 0.85f;
    public bool IsMuted { get; private set; }
    public event Action<bool> OnMuteChanged;

    float fadeBlend;       // 0 = menú, 1 = gameplay
    float targetBlend;     // 0 o 1
    QuipuSimulationManager mgr;

    void Awake()
    {
        if (Instance != null && Instance != this) { Destroy(gameObject); return; }
        Instance = this;

        menuMusicSource = EnsureSource(menuMusicSource, "MenuMusicSource", true);
        gameMusicSource = EnsureSource(gameMusicSource, "GameMusicSource", true);
        sfxSource = EnsureSource(sfxSource, "SFXSource", false);

        MusicVolume = PlayerPrefs.GetFloat(PrefMusic, 0.85f);
        SFXVolume = PlayerPrefs.GetFloat(PrefSfx, 0.85f);
        IsMuted = PlayerPrefs.GetInt(PrefMute, 0) == 1;

        fadeBlend = 0f;
        targetBlend = 0f;
        ApplyVolumes();
    }

    AudioSource EnsureSource(AudioSource existing, string childName, bool loop)
    {
        if (existing == null)
        {
            var go = new GameObject(childName);
            go.transform.SetParent(transform, false);
            existing = go.AddComponent<AudioSource>();
        }
        existing.loop = loop;
        existing.playOnAwake = false;
        return existing;
    }

    void Start()
    {
        mgr = QuipuSimulationManager.Instance;
        if (mgr != null)
        {
            mgr.OnMilestoneReached += HandleMilestone;
            mgr.OnECNPlaneIncoming += HandlePlane;
            mgr.OnPassiveMutation += HandleMutation;
        }
        PlayMenuMusic();
    }

    void OnDestroy()
    {
        if (mgr != null)
        {
            mgr.OnMilestoneReached -= HandleMilestone;
            mgr.OnECNPlaneIncoming -= HandlePlane;
            mgr.OnPassiveMutation -= HandleMutation;
        }
        if (Instance == this) Instance = null;
    }

    void HandleMilestone(string _, MilestoneType m)
    {
        if (m == MilestoneType.ECNPhaseStarted) PlayECNAlert();
        else if (m == MilestoneType.AirportBlockade) PlayECNBlocked();
    }

    void HandlePlane(string _, bool blocked)
    {
        if (blocked) PlayECNBlocked();
        else PlayECNAlert();
    }

    void HandleMutation(string _) => PlayMutation();

    void Update()
    {
        if (!Mathf.Approximately(fadeBlend, targetBlend))
        {
            float step = Time.unscaledDeltaTime / Mathf.Max(0.1f, crossfadeDuration);
            fadeBlend = Mathf.MoveTowards(fadeBlend, targetBlend, step);
        }
        ApplyVolumes();
    }

    void ApplyVolumes()
    {
        float muteMult = IsMuted ? 0f : 1f;
        if (menuMusicSource != null)
        {
            float v = (1f - fadeBlend) * menuBaseVolume * MusicVolume * muteMult;
            menuMusicSource.volume = v;
            menuMusicSource.mute = IsMuted;
            if (v <= 0.001f && menuMusicSource.isPlaying && targetBlend > 0.5f) menuMusicSource.Pause();
            else if (v > 0.001f && !menuMusicSource.isPlaying && menuMusicSource.clip != null) menuMusicSource.UnPause();
        }
        if (gameMusicSource != null)
        {
            float v = fadeBlend * gameBaseVolume * MusicVolume * muteMult;
            gameMusicSource.volume = v;
            gameMusicSource.mute = IsMuted;
            if (v <= 0.001f && gameMusicSource.isPlaying && targetBlend < 0.5f) gameMusicSource.Pause();
            else if (v > 0.001f && !gameMusicSource.isPlaying && gameMusicSource.clip != null) gameMusicSource.UnPause();
        }
        if (sfxSource != null)
        {
            sfxSource.volume = SFXVolume * muteMult;
            sfxSource.mute = IsMuted;
        }
    }

    public void PlayMenuMusic()
    {
        targetBlend = 0f;
        if (menuMusicSource != null && bgMusicMenu != null)
        {
            if (menuMusicSource.clip != bgMusicMenu) menuMusicSource.clip = bgMusicMenu;
            if (!menuMusicSource.isPlaying) menuMusicSource.Play();
        }
    }

    public void PlayGameplayMusic()
    {
        targetBlend = 1f;
        if (gameMusicSource != null && bgMusicGameplay != null)
        {
            if (gameMusicSource.clip != bgMusicGameplay) gameMusicSource.clip = bgMusicGameplay;
            if (!gameMusicSource.isPlaying) gameMusicSource.Play();
        }
    }

    public void SetMusicVolume(float v)
    {
        MusicVolume = Mathf.Clamp01(v);
        PlayerPrefs.SetFloat(PrefMusic, MusicVolume);
        ApplyVolumes();
    }

    public void SetSFXVolume(float v)
    {
        SFXVolume = Mathf.Clamp01(v);
        PlayerPrefs.SetFloat(PrefSfx, SFXVolume);
        ApplyVolumes();
    }

    public void ToggleMute()
    {
        IsMuted = !IsMuted;
        PlayerPrefs.SetInt(PrefMute, IsMuted ? 1 : 0);
        ApplyVolumes();
        OnMuteChanged?.Invoke(IsMuted);
        if (!IsMuted) PlayClick();
    }

    public void PlaySFX(AudioClip clip, float volumeScale = 1f, bool varyPitch = false)
    {
        if (IsMuted || sfxSource == null || clip == null || SFXVolume <= 0.001f) return;
        sfxSource.pitch = varyPitch ? Random.Range(0.94f, 1.06f) : 1f;
        sfxSource.PlayOneShot(clip, Mathf.Clamp01(SFXVolume * volumeScale));
    }

    // ---- Métodos semánticos ----
    public void PlayClick() => PlaySFX(sfxClick, 1f, true);
    public void PlayHover() => PlaySFX(sfxHover, 0.35f, true);
    public void PlayRegionSelect() => PlaySFX(sfxRegionSelect, 0.9f, true);
    public void PlaySpeedToggle() => PlaySFX(sfxSpeedToggle, 0.9f, true);
    public void PlayPanelOpen() => PlaySFX(sfxPanelOpen, 0.9f, false);
    public void PlayPanelClose() => PlaySFX(sfxPanelClose, 0.9f, false);
    public void PlayBack() => PlaySFX(sfxBack, 0.9f, false);
    public void PlayMeteorDrop() => PlaySFX(sfxMeteorDrop, 1f, false);
    public void PlayECNAlert() => PlaySFX(sfxECNAlert, 0.9f, false);
    public void PlayECNBlocked() => PlaySFX(sfxECNBlocked, 0.95f, false);
    public void PlayUpgradeBuy() => PlaySFX(sfxUpgradeBuy, 1f, false);
    public void PlayUpgradeDevolve() => PlaySFX(sfxUpgradeDevolve, 0.95f, false);
    public void PlayError() => PlaySFX(sfxError, 0.9f, false);
    public void PlayMutation() => PlaySFX(sfxMutation, 0.95f, false);
    public void PlayEventPopup() => PlaySFX(sfxEventPopup, 0.95f, false);
    public void PlayVictory() => PlaySFX(sfxVictory, 1f, false);
    public void PlayDefeat() => PlaySFX(sfxDefeat, 1f, false);

    public void PlayBubble(BubbleType type)
    {
        switch (type)
        {
            case BubbleType.Spread:
            case BubbleType.Mutation:
                PlaySFX(sfxBubbleSpread, 1f, true);
                break;
            case BubbleType.RiverMilestone:
            case BubbleType.InfraMilestone:
                PlaySFX(sfxBubbleMilestone, 1f, true);
                break;
            case BubbleType.BonoSINI:
                PlaySFX(sfxBubbleBono, 1f, true);
                break;
            case BubbleType.ECNPlane:
                PlaySFX(sfxECNAlert, 0.9f, true);
                break;
        }
    }

    // Alias de compatibilidad
    public void PlayButtonClick() => PlayClick();
    public void PlayBubblePop() => PlaySFX(sfxBubbleSpread, 1f, true);
    public void PlayBubbleSpawn() { }
    public void PlayBubbleUrgent() => PlaySFX(sfxHover, 0.55f, false);
}
