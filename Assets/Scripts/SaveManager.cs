using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public static class SaveManager
{
    private const string SCORE_KEY = "PlayerScore";
    private const string SCENE_KEY = "PlayerScene";
    private const string POS_X_KEY = "PlayerPosX";
    private const string POS_Y_KEY = "PlayerPosY";

    // 保存游戏进度
    public static void SaveProgress(int score, string sceneName, Vector2 position)
    {
        PlayerPrefs.SetInt(SCORE_KEY, score);
        PlayerPrefs.SetString(SCENE_KEY, sceneName);
        PlayerPrefs.SetFloat(POS_X_KEY, position.x);
        PlayerPrefs.SetFloat(POS_Y_KEY, position.y);
        PlayerPrefs.Save();
        Debug.Log($"进度已保存：场景 {sceneName}，坐标 {position}，分数 {score}");
    }

    public static void SaveProgress(int score, string sceneName)
    {
        PlayerPrefs.SetInt(SCORE_KEY, score);
        PlayerPrefs.SetString(SCENE_KEY, sceneName);
        PlayerPrefs.Save();
    }

    // 加载游戏进度
    public static bool LoadProgress(out int score, out string sceneName, out Vector2 position)
    {
        if (PlayerPrefs.HasKey(SCENE_KEY))
        {
            score = PlayerPrefs.GetInt(SCORE_KEY, 0);
            sceneName = PlayerPrefs.GetString(SCENE_KEY);
            float x = PlayerPrefs.GetFloat(POS_X_KEY);
            float y = PlayerPrefs.GetFloat(POS_Y_KEY);
            position = new Vector2(x, y);
            return true;
        }
        score = 0;
        sceneName = "";
        position = Vector2.zero;
        return false;
    }

    // 清除存档
    public static void ClearSave()
    {
        PlayerPrefs.DeleteKey(SCORE_KEY);
        PlayerPrefs.DeleteKey(SCENE_KEY);
        PlayerPrefs.DeleteKey(POS_X_KEY);
        PlayerPrefs.DeleteKey(POS_Y_KEY);
        PlayerPrefs.Save();
        Debug.Log("存档已清除");
    }

    // 检查是否有存档
    public static bool HasSave()
    {
        return PlayerPrefs.HasKey(SCENE_KEY);
    }

    public static bool LoadPositionAndScore(out int score, out Vector2 position)
    {
        score = PlayerPrefs.GetInt(SCORE_KEY, 0);
        if (PlayerPrefs.HasKey(POS_X_KEY) && PlayerPrefs.HasKey(POS_Y_KEY))
        {
            float x = PlayerPrefs.GetFloat(POS_X_KEY);
            float y = PlayerPrefs.GetFloat(POS_Y_KEY);
            position = new Vector2(x, y);
            return true;
        }
        position = Vector2.zero;
        return false;
    }
}
