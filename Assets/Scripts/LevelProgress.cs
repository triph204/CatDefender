using UnityEngine;

public static class LevelProgress
{
    public static bool IsLevelCompleted(int levelIndex)
    {
        return PlayerPrefs.GetInt($"level_{levelIndex}_completed", 0) == 1;
    }

    public static void MarkLevelCompleted(int levelIndex)
    {
        PlayerPrefs.SetInt($"level_{levelIndex}_completed", 1);
        PlayerPrefs.Save();
    }

    public static bool IsLevelUnlocked(int levelIndex)
    {
        if (levelIndex <= 1) return true; // Level 1 luôn mở sẵn
        return IsLevelCompleted(levelIndex - 1); // mở nếu level trước đã hoàn thành
    }
}