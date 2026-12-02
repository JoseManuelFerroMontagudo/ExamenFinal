using UnityEngine;

/// <summary>Sistema de audio modular: separa música de fondo (loop) de efectos de sonido (SFX) con volumen persistente.</summary>
public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance { get; private set; }

    [Header("Fuentes de audio (auto-creadas si faltan)")]
    [SerializeField] AudioSource musicSource;
    [SerializeField] AudioSource sfxSource;

    [Header("Música de fondo (arrastra tus clips aquí)")]
    public AudioClip bgMusicMenu;
    public AudioClip bgMusicGameplay;

    [Header("Efectos de sonido - Burbujas y UI")]
    public AudioClip sfxBubbleSpawn;
    public AudioClip sfxBubblePop;
    public AudioClip sfxBubbleUrgent;
    public AudioClip sfxButtonClick;
    public AudioClip sfxUpgradeBuy;
    public AudioClip sfxEventPopup;
    public AudioClip sfxVictory;
    public AudioClip sfxDefeat;

    const string PrefMusic = "PERU2030_VolMusic";
    const string PrefSfx = "PERU2030_VolSfx";

    public float MusicVolume { get; private set; } = 0.65f;
    public float SFXVolume { get; private set; } = 0.85f;

    void Awake()
    {
        if (Instance != null && Instance != this) { Destroy(gameObject); return; }
        Instance = this;

        if (musicSource == null)
        {
            musicSource = gameObject.AddComponent<AudioSource>();
            musicSource.loop = true;
            musicSource.playOnAwake = false;
        }
        if (sfxSource == null)
        {
            sfxSource = gameObject.AddComponent<AudioSource>();
            sfxSource.loop = false;
            sfxSource.playOnAwake = false;
        }

        MusicVolume = PlayerPrefs.GetFloat(PrefMusic, 0.65f);
        SFXVolume = PlayerPrefs.GetFloat(PrefSfx, 0.85f);
        ApplyVolumes();
    }

    void OnDestroy() { if (Instance == this) Instance = null; }

    void ApplyVolumes()
    {
        if (musicSource != null) musicSource.volume = MusicVolume;
        if (sfxSource != null) sfxSource.volume = SFXVolume;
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

    public void PlayMusic(AudioClip clip)
    {
        if (musicSource == null || clip == null) return;
        if (musicSource.clip == clip && musicSource.isPlaying) return;
        musicSource.clip = clip;
        musicSource.loop = true;
        musicSource.volume = MusicVolume;
        musicSource.Play();
    }

    public void PlayMenuMusic() => PlayMusic(bgMusicMenu);
    public void PlayGameplayMusic() => PlayMusic(bgMusicGameplay);

    public void PlaySFX(AudioClip clip, float pitchVariance = 0f)
    {
        if (sfxSource == null || clip == null || SFXVolume <= 0.001f) return;
        sfxSource.pitch = pitchVariance > 0f ? Random.Range(1f - pitchVariance, 1f + pitchVariance) : 1f;
        sfxSource.PlayOneShot(clip, SFXVolume);
    }

    public void PlayBubbleSpawn() => PlaySFX(sfxBubbleSpawn, 0.08f);
    public void PlayBubblePop() => PlaySFX(sfxBubblePop, 0.1f);
    public void PlayBubbleUrgent() => PlaySFX(sfxBubbleUrgent, 0.04f);
    public void PlayButtonClick() => PlaySFX(sfxButtonClick, 0.05f);
    public void PlayUpgradeBuy() => PlaySFX(sfxUpgradeBuy, 0.05f);
    public void PlayEventPopup() => PlaySFX(sfxEventPopup, 0f);
    public void PlayVictory() => PlaySFX(sfxVictory, 0f);
    public void PlayDefeat() => PlaySFX(sfxDefeat, 0f);
}

