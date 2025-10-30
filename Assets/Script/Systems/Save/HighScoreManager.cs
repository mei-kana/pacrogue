using UnityEngine;

public static class HighScoreManager
{
    const string KEY_HIGH = "HighScore";
    const string KEY_TIME = "BestTime";

    public static int GetHighScore() => PlayerPrefs.GetInt(KEY_HIGH, 0);
    public static float GetBestTime() => PlayerPrefs.GetFloat(KEY_TIME, 0f);

    public static bool TrySetHighScore(int score)
    {
        if (score > GetHighScore())
        {
            PlayerPrefs.SetInt(KEY_HIGH, score);
            PlayerPrefs.Save();
            return true;
        }
        return false;
    }

    public static bool TrySetBestTime(float seconds)
    {
        float cur = GetBestTime();
        if (cur <= 0f || seconds < cur)
        {
            PlayerPrefs.SetFloat(KEY_TIME, seconds);
            PlayerPrefs.Save();
            return true;
        }
        return false;
    }
}