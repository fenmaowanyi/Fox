using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class MainMenuUI : MonoBehaviour
{
    [Header("Buttons")]
    public Button newGameButton;
    public Button continueButton;
    public Button settingsButton;
    public Button quitButton;

    [Header("Panels")]
    public GameObject settingsPanel;
    public Button backButton;

    [Header("Scene Settings")]
    public string firstLevelSceneName = "Level1";

    [Header("Volume Sliders")]
    public Slider masterVolumeSlider;
    public Slider bgmVolumeSlider;
    public Slider sfxVolumeSlider;

    [Header("Volume Texts (Optional)")]
    public Text masterVolumeText;
    public Text bgmVolumeText;
    public Text sfxVolumeText;

    private void Start()
    {
        newGameButton.onClick.AddListener(OnNewGame);
        continueButton.onClick.AddListener(OnContinue);
        settingsButton.onClick.AddListener(OpenSettings);
        quitButton.onClick.AddListener(OnQuit);
        backButton.onClick.AddListener(CloseSettings);

        settingsPanel?.SetActive(false);

        if (continueButton != null)
        {
            continueButton.interactable = SaveManager.HasSave();
        }

        LoadVolumeSettings();

        masterVolumeSlider?.onValueChanged.AddListener(OnMasterVolumeChanged);
        bgmVolumeSlider?.onValueChanged.AddListener(OnBGMVolumeChanged);
        sfxVolumeSlider?.onValueChanged.AddListener(OnSFXVolumeChanged);
    }

    private void LoadVolumeSettings()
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

    private void OnNewGame()
    {
        SaveManager.ClearSave();

        if (GameManager.Instance != null)
        {
            GameManager.Instance.ResetScore();
        }

        SceneManager.LoadScene(firstLevelSceneName);
    }

    private void OnContinue()
    {
        if (SaveManager.LoadProgress(out int score, out string sceneName, out Vector2 position))
        {
            SceneManager.LoadScene(sceneName);

            SceneManager.sceneLoaded += OnSceneLoaded;
        }
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;

        PlayerController player = FindObjectOfType<PlayerController>();
        if (player != null)
        {
            SaveManager.LoadProgress(out int score, out string sceneName, out Vector2 position);
            player.transform.position = position;
        }

        if (GameManager.Instance != null)
        {
            SaveManager.LoadProgress(out int score, out _, out _);
            GameManager.Instance.SetScore(score);
        }
    }

    private void OpenSettings()
    {
        settingsPanel?.SetActive(true);
    }

    private void CloseSettings()
    {
        settingsPanel?.SetActive(false);
    }

    private void OnQuit()
    {
        Debug.Log("Quit button clicked");
        Application.Quit();
    }
}