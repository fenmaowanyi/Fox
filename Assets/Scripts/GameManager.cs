using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    private int score;

    public int Score
    {
        get => score;
        private set
        {
            score = value;
            OnScoreChanged?.Invoke(score);
        }
    }

    public int LevelStartScore { get; private set; }

    public delegate void ScoreChangedHandler(int newScore);
    public event ScoreChangedHandler OnScoreChanged;

    public bool IsGamePaused { get; private set; }

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        DontDestroyOnLoad(gameObject);
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        if (UIManager.IsRestarting)
        {
            Score = LevelStartScore;
            UIManager.IsRestarting = false;
        }
        else
        {
            LevelStartScore = Score;
        }
    }

    public void OnGamePaused()
    {
        IsGamePaused = true;

        DisablePlayerInput();
    }

    public void OnGameResumed()
    {
        IsGamePaused = false;

        EnablePlayerInput();
    }

    private void DisablePlayerInput()
    {
        PlayerController player = FindObjectOfType<PlayerController>();
        if (player != null)
        {
            player.enabled = false;
        }
    }

    private void EnablePlayerInput()
    {
        PlayerController player = FindObjectOfType<PlayerController>();
        if (player != null)
        {
            player.enabled = true; // 或 player.EnableInput()
        }
    }

    public void SaveCurrentProgress()
    {
        PlayerController player = FindObjectOfType<PlayerController>();
        if (player != null)
        {
            Vector2 pos = player.transform.position;
            string sceneName = SceneManager.GetActiveScene().name;
            SaveManager.SaveProgress(Score, sceneName, pos);
            Debug.Log($"进度已保存：场景 {sceneName}，位置 {pos}，分数 {Score}");
        }
    }

    public void SaveCurrentProgressSimple()
    {
        string sceneName = SceneManager.GetActiveScene().name;
        SaveManager.SaveProgress(Score, sceneName);
        Debug.Log($"进度已保存：场景 {sceneName}，分数 {Score}");
    }

    public void SaveCheckpointProgress()
    {
        PlayerController player = FindObjectOfType<PlayerController>();
        if (player == null) return;

        Vector2 pos = player.transform.position;
        string sceneName = SceneManager.GetActiveScene().name;
        SaveManager.SaveProgress(Score, sceneName, pos);
        Debug.Log($"存档点保存：场景 {sceneName}，位置 {pos}，分数 {Score}");
    }

    public void CompleteLevel(string nextSceneName)
    {
        SceneManager.LoadScene(nextSceneName);
    }


    public void CompleteGame()
    {
        SaveManager.ClearSave();
        PlayerPrefs.SetInt("GameCompleted", 1);
        PlayerPrefs.Save();
    }

    public void AddScore(int amount)
    {
        Score += amount;
    }


    public void SetScore(int newScore)
    {
        Score = newScore;
        OnScoreChanged?.Invoke(Score);
    }

    public void ResetScore()
    {
        Score = 0;
    }

    public void OnLevelLoaded()
    {
        LevelStartScore = Score;
    }

    public void RestartLevel()
    {
        Score = LevelStartScore;
        OnScoreChanged?.Invoke(Score);

        SaveManager.ClearSave();

        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    public void RespawnPlayer()
    {
        PlayerController player = FindObjectOfType<PlayerController>();
        if (player == null) return;

        if (SaveManager.LoadPositionAndScore(out int savedScore, out Vector2 savedPosition))
        {
            player.transform.position = savedPosition;
            Score = savedScore;
        }
        else
        {
            Transform startPoint = GameObject.FindGameObjectWithTag("StartPoint")?.transform;
            if (startPoint != null) player.transform.position = startPoint.position;
            Score = LevelStartScore; 
        }

        // 重置玩家状态
        player.ResetToAliveState();
    }
}
