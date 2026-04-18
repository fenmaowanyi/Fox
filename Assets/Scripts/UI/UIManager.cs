using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class UIManager : MonoBehaviour
{
    public static UIManager Instance { get; private set; }

    [Header("Gameplay UI")]
    public Button pauseButton;

    [Header("Pause Menu Panels")]
    public GameObject pauseMenuPanel;
    public GameObject settingsPanel;

    [Header("Pause Menu Buttons")]
    public Button resumeButton;
    public Button restartButton;
    public Button settingsButton;
    public Button mainMenuButton;

    [Header("Settings Panel")]
    public Slider masterVolumeSlider;
    public Slider bgmVolumeSlider;
    public Slider sfxVolumeSlider;
    public Text masterVolumeText;
    public Text bgmVolumeText;
    public Text sfxVolumeText;
    public Button backButton;

    [Header("Audio")]
    public AudioSource buttonClickSource;

    private bool isPaused = false;
    public static bool IsRestarting { get; set; } = false;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
    }

    private void Start()
    {
        // 初始隐藏暂停菜单和设置面板
        pauseMenuPanel?.SetActive(false);
        settingsPanel?.SetActive(false);

        pauseButton?.onClick.AddListener(PauseGame);        // 常驻暂停按钮
        resumeButton?.onClick.AddListener(ResumeGame);
        restartButton?.onClick.AddListener(RestartGame);
        settingsButton?.onClick.AddListener(OpenSettings);
        mainMenuButton?.onClick.AddListener(LoadMainMenu);
        backButton?.onClick.AddListener(CloseSettings);

        // 音量滑块
        masterVolumeSlider?.onValueChanged.AddListener(OnMasterVolumeChanged);
        bgmVolumeSlider?.onValueChanged.AddListener(OnBGMVolumeChanged);
        sfxVolumeSlider?.onValueChanged.AddListener(OnSFXVolumeChanged);

        // 加载已保存的音量到滑块
        LoadAllVolumeSliders();
    }

    private void Update()
    {
        // ESC 键处理
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            if (settingsPanel != null && settingsPanel.activeSelf)
            {
                CloseSettings();
            }
            else
            {
                TogglePause();
            }
        }
    }

    // ========== 暂停/恢复 ==========
    public void TogglePause()
    {
        if (isPaused)
            ResumeGame();
        else
            PauseGame();
    }

    public void PauseGame()
    {
        if (isPaused) return;

        isPaused = true;
        pauseMenuPanel?.SetActive(true);
        settingsPanel?.SetActive(false);
        Time.timeScale = 0f;
        GameManager.Instance?.OnGamePaused();
    }

    public void ResumeGame()
    {
        if (!isPaused) return;

        isPaused = false;
        pauseMenuPanel?.SetActive(false);
        settingsPanel?.SetActive(false);
        Time.timeScale = 1f;
        GameManager.Instance?.OnGameResumed();
    }

    // ========== 面板切换 ==========
    public void OpenSettings()
    {
        pauseMenuPanel?.SetActive(false);
        settingsPanel?.SetActive(true);
    }

    public void CloseSettings()
    {
        settingsPanel?.SetActive(false);
        pauseMenuPanel?.SetActive(true);
    }

    // ========== 游戏功能 ==========
    public void RestartGame()
    {
        Time.timeScale = 1f;
        IsRestarting = true;
        GameManager.Instance?.RestartLevel();
    }

    public void LoadMainMenu()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("MainMenu");
    }

    // ========== 音量控制 ==========
    private void LoadAllVolumeSliders()
    {
        if (AudioManager.Instance == null) return;

        float masterVol = AudioManager.Instance.GetSavedMasterVolume();
        float bgmVol = AudioManager.Instance.GetSavedBGMVolume();
        float sfxVol = AudioManager.Instance.GetSavedSFXVolume();

        if (masterVolumeSlider != null) masterVolumeSlider.value = masterVol;
        if (bgmVolumeSlider != null) bgmVolumeSlider.value = bgmVol;
        if (sfxVolumeSlider != null) sfxVolumeSlider.value = sfxVol;

        UpdateVolumeText(masterVolumeText, masterVol);
        UpdateVolumeText(bgmVolumeText, bgmVol);
        UpdateVolumeText(sfxVolumeText, sfxVol);
    }

    private void OnMasterVolumeChanged(float value)
    {
        AudioManager.Instance?.SetMasterVolume(value);
        UpdateVolumeText(masterVolumeText, value);
    }

    private void OnBGMVolumeChanged(float value)
    {
        AudioManager.Instance?.SetBGMVolume(value);
        UpdateVolumeText(bgmVolumeText, value);
    }

    private void OnSFXVolumeChanged(float value)
    {
        AudioManager.Instance?.SetSFXVolume(value);
        UpdateVolumeText(sfxVolumeText, value);
    }

    private void UpdateVolumeText(Text text, float value)
    {
        if (text != null)
        {
            int percent = Mathf.RoundToInt(value * 100f);
            text.text = $"{percent}%";
        }
    }
}