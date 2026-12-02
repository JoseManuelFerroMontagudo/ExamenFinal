using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

/// <summary>Banner inicial, popups rápidos, opciones (audio + volver al menú) y pantallas de Victoria/Derrota con XP.</summary>
public class GameFlowUI : MonoBehaviour
{
    public EvolutionTreeUI tree;
    public MainMenuUI mainMenu;
    public GameObject banner;
    public CanvasGroup popup;
    public Text popupText;
    public GameObject victoryPanel, defeatPanel, optionsPanel;
    public Text victoryStats, defeatStats;
    public Button victoryAgain, defeatAgain, optionsContinue, optionsRestart, optionsMainMenu, gearButton;
    public Slider musicSlider, sfxSlider;

    QuipuSimulationManager mgr;
    readonly Queue<string> queue = new Queue<string>();
    float popupTimer, popupTotal = 3.6f;
    bool optionsOpen, runRecorded;
    GameSpeed prevSpeed = GameSpeed.X1;

    void Start()
    {
        mgr = QuipuSimulationManager.Instance;
        if (victoryPanel) victoryPanel.SetActive(false);
        if (defeatPanel) defeatPanel.SetActive(false);
        if (optionsPanel) optionsPanel.SetActive(false);
        if (popup) popup.alpha = 0f;

        if (victoryAgain) victoryAgain.onClick.AddListener(Restart);
        if (defeatAgain) defeatAgain.onClick.AddListener(Restart);
        if (optionsRestart) optionsRestart.onClick.AddListener(Restart);
        if (optionsContinue) optionsContinue.onClick.AddListener(CloseOptions);
        if (optionsMainMenu) optionsMainMenu.onClick.AddListener(ReturnToMainMenu);
        if (gearButton) gearButton.onClick.AddListener(ToggleOptions);

        if (musicSlider != null)
        {
            musicSlider.value = AudioManager.Instance != null ? AudioManager.Instance.MusicVolume : 0.65f;
            musicSlider.onValueChanged.AddListener(v => { if (AudioManager.Instance != null) AudioManager.Instance.SetMusicVolume(v); });
        }
        if (sfxSlider != null)
        {
            sfxSlider.value = AudioManager.Instance != null ? AudioManager.Instance.SFXVolume : 0.85f;
            sfxSlider.onValueChanged.AddListener(v => { if (AudioManager.Instance != null) AudioManager.Instance.SetSFXVolume(v); });
        }

        if (mgr == null) return;
        mgr.OnGameStateChanged += HandleState;
        mgr.OnPassiveMutation += HandleMutation;
        mgr.OnMilestoneReached += HandleMilestone;
        mgr.OnECNPlaneIncoming += HandlePlane;
        HandleState(mgr.State);
    }

    void OnDestroy()
    {
        if (mgr == null) return;
        mgr.OnGameStateChanged -= HandleState;
        mgr.OnPassiveMutation -= HandleMutation;
        mgr.OnMilestoneReached -= HandleMilestone;
        mgr.OnECNPlaneIncoming -= HandlePlane;
    }

    void HandleState(GameState s)
    {
        if (banner) banner.SetActive(s == GameState.WaitingForMeteorDrop);
        if (s == GameState.WaitingForMeteorDrop) runRecorded = false;

        if (s == GameState.Victory || s == GameState.Defeat)
        {
            CloseOptionsSilently();
            int xpGained = RecordCurrentRun(s == GameState.Victory);
            if (AudioManager.Instance != null)
            {
                if (s == GameState.Victory) AudioManager.Instance.PlayVictory();
                else AudioManager.Instance.PlayDefeat();
            }
            var txt = s == GameState.Victory ? victoryStats : defeatStats;
            if (txt) txt.text = BuildStats(xpGained);
            if (s == GameState.Victory && victoryPanel) victoryPanel.SetActive(true);
            if (s == GameState.Defeat && defeatPanel) defeatPanel.SetActive(true);
        }
    }

    int RecordCurrentRun(bool won)
    {
        if (runRecorded || mgr == null) return 0;
        runRecorded = true;
        int recovered = mgr.RegionStates.Values.Count(r => r.dismantledPercent >= 99.99f);
        return PlayerProgress.RecordRun(mgr.globalRecoveryPercent, recovered, mgr.DaysElapsed, won);
    }

    string BuildStats(int xpGained)
    {
        int recovered = mgr.RegionStates.Values.Count(r => r.dismantledPercent >= 99.99f);
        int total = mgr.RegionStates.Count;
        return $"Días transcurridos: <b>{mgr.DaysElapsed}</b>\n" +
               $"Regiones recuperadas: <b>{recovered}/{total}</b>\n" +
               $"Perú recuperado: <b>{mgr.globalRecoveryPercent:0.0}%</b>  ·  Contención: <b>{mgr.ecnInterventionPercent:0.0}%</b>\n" +
               $"<color=#9CFF6A><b>+{xpGained} XP</b></color>  (Nivel {PlayerProgress.Level} · {PlayerProgress.RankTitle})";
    }

    void HandleMutation(string id)
    {
        var u = mgr.GetUpgrade(id);
        Notify($"¡MUTACIÓN ESPONTÁNEA en Impacto!" + (u != null ? $"\n<size=24>{u.title}</size>" : ""));
    }

    void HandleMilestone(string regionId, MilestoneType m)
    {
        if (m == MilestoneType.ECNPhaseStarted) Notify("¡ALERTA 50%: La Directiva Extractiva activa el Protocolo de Contención Industrial!");
        else if (m == MilestoneType.AirportBlockade)
        {
            var st = mgr.GetRegionState(regionId);
            Notify("¡PISTAS INHABILITADAS por redes locales!" + (st != null ? $"\n<size=24>{st.data.displayName}</size>" : ""));
        }
    }

    void HandlePlane(string regionId, bool blocked)
    {
        var st = mgr.GetRegionState(regionId);
        string n = st != null ? st.data.displayName : regionId;
        Notify(blocked ? $"Pistas inhabilitadas en {n}: el Consorcio Externo no aterriza" : $"¡Vuelo de contención rumbo a {n}! Haz clic en la burbuja roja");
    }

    void Notify(string msg)
    {
        queue.Enqueue(msg);
        while (queue.Count > 4) queue.Dequeue();
    }

    void Update()
    {
        UpdatePopup();
        var kb = Keyboard.current;
        if (kb != null && kb.escapeKey.wasPressedThisFrame && (tree == null || !tree.IsOpen))
        {
            if (mainMenu == null || mainMenu.menuRoot == null || !mainMenu.menuRoot.activeSelf)
                ToggleOptions();
        }
    }

    void UpdatePopup()
    {
        if (popup == null) return;
        if (popupTimer <= 0f)
        {
            popup.alpha = 0f;
            if (queue.Count > 0) { popupText.text = queue.Dequeue(); popupTimer = popupTotal; }
            return;
        }
        popupTimer -= Time.unscaledDeltaTime;
        float t = popupTotal - popupTimer;
        popup.alpha = Mathf.Clamp01(Mathf.Min(t / 0.25f, popupTimer / 0.6f));
    }

    void ToggleOptions()
    {
        if (AudioManager.Instance != null) AudioManager.Instance.PlayButtonClick();
        if (optionsOpen) CloseOptions(); else OpenOptions();
    }

    void OpenOptions()
    {
        if (optionsOpen || mgr == null || mgr.State == GameState.Victory || mgr.State == GameState.Defeat) return;
        optionsOpen = true;
        prevSpeed = mgr.Speed == GameSpeed.Pause ? GameSpeed.X1 : mgr.Speed;
        mgr.SetSpeed(GameSpeed.Pause);
        if (musicSlider != null && AudioManager.Instance != null) musicSlider.SetValueWithoutNotify(AudioManager.Instance.MusicVolume);
        if (sfxSlider != null && AudioManager.Instance != null) sfxSlider.SetValueWithoutNotify(AudioManager.Instance.SFXVolume);
        optionsPanel.SetActive(true);
    }

    void CloseOptions()
    {
        if (!optionsOpen) return;
        optionsOpen = false;
        optionsPanel.SetActive(false);
        if (mgr != null && mgr.Speed == GameSpeed.Pause) mgr.SetSpeed(prevSpeed);
    }

    void CloseOptionsSilently() { optionsOpen = false; if (optionsPanel) optionsPanel.SetActive(false); }

    void ReturnToMainMenu()
    {
        if (AudioManager.Instance != null) AudioManager.Instance.PlayButtonClick();
        RecordCurrentRun(false);
        CloseOptionsSilently();
        RegionView.ClearSelection();
        if (mgr != null) mgr.ResetGame();
        if (mainMenu != null) mainMenu.ShowMenu();
        else SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    void Restart()
    {
        if (AudioManager.Instance != null) AudioManager.Instance.PlayButtonClick();
        RegionView.ClearSelection();
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
}
