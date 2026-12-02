using UnityEngine;
using UnityEngine.UI;

/// <summary>Menú principal "PERÚ 2030" con perfil de experiencia (XP), récords guardados y modal Cómo Jugar.</summary>
public class MainMenuUI : MonoBehaviour
{
    public GameObject menuRoot;
    public GameObject howToPlayPanel;
    public Button playButton;
    public Button howToPlayButton;
    public Button closeHowToPlayButton;
    public Button quitButton;
    public Button muteButton;
    public Image muteIcon;
    public Sprite soundOnSprite;
    public Sprite soundOffSprite;
    public GameObject audioPopover;
    public Slider musicSlider;
    public Slider sfxSlider;
    public Button muteAllButton;
    public Text muteAllLabel;

    [Header("Perfil y Récords")]
    public Text rankLevelText;
    public Text xpText;
    public UIBar xpBar;
    public Text recordsText;

    QuipuSimulationManager mgr;
    bool started;

    void Start()
    {
        mgr = QuipuSimulationManager.Instance;
        if (howToPlayPanel != null) howToPlayPanel.SetActive(false);

        if (playButton != null) playButton.onClick.AddListener(OnPlay);
        if (howToPlayButton != null) howToPlayButton.onClick.AddListener(() =>
        {
            if (howToPlayPanel != null) howToPlayPanel.SetActive(true);
        });
        if (closeHowToPlayButton != null) closeHowToPlayButton.onClick.AddListener(() =>
        {
            if (howToPlayPanel != null) howToPlayPanel.SetActive(false);
        });
        if (quitButton != null) quitButton.onClick.AddListener(OnQuit);
        if (muteButton != null) muteButton.onClick.AddListener(ToggleAudioPopover);
        if (muteAllButton != null) muteAllButton.onClick.AddListener(() => { if (AudioManager.Instance != null) AudioManager.Instance.ToggleMute(); });
        if (musicSlider != null)
            musicSlider.onValueChanged.AddListener(v => { if (AudioManager.Instance != null) AudioManager.Instance.SetMusicVolume(v); });
        if (sfxSlider != null)
            sfxSlider.onValueChanged.AddListener(v => { if (AudioManager.Instance != null) AudioManager.Instance.SetSFXVolume(v); });

        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.OnMuteChanged += UpdateMuteVisual;
            UpdateMuteVisual(AudioManager.Instance.IsMuted);
        }

        ShowMenu();
    }

    void OnDestroy()
    {
        if (AudioManager.Instance != null) AudioManager.Instance.OnMuteChanged -= UpdateMuteVisual;
    }

    void ToggleAudioPopover()
    {
        if (audioPopover == null) return;
        bool next = !audioPopover.activeSelf;
        audioPopover.SetActive(next);
        if (next) SyncAudioUI();
    }

    void SyncAudioUI()
    {
        var am = AudioManager.Instance;
        if (am == null) return;
        if (musicSlider != null) musicSlider.SetValueWithoutNotify(am.MusicVolume);
        if (sfxSlider != null) sfxSlider.SetValueWithoutNotify(am.SFXVolume);
        UpdateMuteVisual(am.IsMuted);
    }

    void UpdateMuteVisual(bool muted)
    {
        if (muteIcon != null)
        {
            if (muted && soundOffSprite != null) muteIcon.sprite = soundOffSprite;
            else if (!muted && soundOnSprite != null) muteIcon.sprite = soundOnSprite;
            muteIcon.color = muted ? new Color(1f, 0.45f, 0.45f, 1f) : Color.white;
        }
        if (muteAllLabel != null)
            muteAllLabel.text = muted ? "ACTIVAR SONIDO" : "SILENCIAR TODO";
    }

    public void ShowMenu()
    {
        started = false;
        if (howToPlayPanel != null) howToPlayPanel.SetActive(false);
        if (audioPopover != null) audioPopover.SetActive(false);
        if (menuRoot != null) menuRoot.SetActive(true);
        if (mgr == null) mgr = QuipuSimulationManager.Instance;
        if (mgr != null) mgr.SetSpeed(GameSpeed.Pause);
        if (AudioManager.Instance != null) AudioManager.Instance.PlayMenuMusic();
        SyncAudioUI();
        RefreshProfile();
    }

    public void RefreshProfile()
    {
        if (rankLevelText != null)
            rankLevelText.text = $"NIVEL {PlayerProgress.Level}  ·  <color=#9CFF6A>{PlayerProgress.RankTitle.ToUpperInvariant()}</color>";
        if (xpText != null)
            xpText.text = $"EXPERIENCIA: <b>{PlayerProgress.TotalXP} XP</b>  ({PlayerProgress.CurrentLevelXP}/250 sig. nivel)";
        if (xpBar != null)
            xpBar.SetImmediate(PlayerProgress.LevelProgressPercent);
        if (recordsText != null)
        {
            string fastest = PlayerProgress.FastestVictoryDays > 0 ? $"{PlayerProgress.FastestVictoryDays} días" : "Sin récord aún";
            recordsText.lineSpacing = 1.35f;
            recordsText.text =
                $"<color=#A8E6CF>◆ Mejor recuperación nacional:</color>  <b>{PlayerProgress.BestRecoveryPercent:0.0}%</b>\n" +
                $"<color=#A8E6CF>◆ Departamentos restaurados:</color>  <b>{PlayerProgress.BestRegionsRecovered} / 25</b>\n" +
                $"<color=#A8E6CF>◆ Victorias completadas:</color>  <b>{PlayerProgress.Victories}</b> <size=17>(de {PlayerProgress.GamesPlayed})</size>\n" +
                $"<color=#FFD86B>★ Récord de velocidad:</color>  <b>{fastest}</b>";
        }
    }

    void Update()
    {
        if (!started && menuRoot != null && menuRoot.activeSelf)
        {
            if (mgr == null) mgr = QuipuSimulationManager.Instance;
            if (mgr != null && mgr.Speed != GameSpeed.Pause) mgr.SetSpeed(GameSpeed.Pause);
        }
    }

    public void OnPlay()
    {
        started = true;
        if (AudioManager.Instance != null) AudioManager.Instance.PlayGameplayMusic();
        if (howToPlayPanel != null) howToPlayPanel.SetActive(false);
        if (menuRoot != null) menuRoot.SetActive(false);
        if (mgr == null) mgr = QuipuSimulationManager.Instance;
        if (mgr != null) mgr.SetSpeed(GameSpeed.X1);
    }

    void OnQuit()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }
}
