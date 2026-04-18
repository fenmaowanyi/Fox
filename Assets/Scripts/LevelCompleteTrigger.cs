using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class LevelCompleteTrigger : MonoBehaviour
{
    public string mainMenuSceneName = "MainMenu";
    public GameObject completionPanel;

    private bool triggered = false;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (triggered) return;
        if (other.CompareTag("Player"))
        {
            triggered = true;
            CompleteGame();
        }
    }

    private void CompleteGame()
    {
        PlayerController player = FindObjectOfType<PlayerController>();
        if (player != null) player.enabled = false;

        SaveManager.ClearSave();
        PlayerPrefs.SetInt("GameCompleted", 1);
        PlayerPrefs.Save();

        if (completionPanel != null)
        {
            completionPanel.SetActive(true);
            Time.timeScale = 0f;
        }
        else
        {
            SceneManager.LoadScene(mainMenuSceneName);
        }
    }

    public void ReturnToMainMenu()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(mainMenuSceneName);
    }

    public void QuitGame()
    {
        Time.timeScale = 1f;

        Application.Quit();
    }
}