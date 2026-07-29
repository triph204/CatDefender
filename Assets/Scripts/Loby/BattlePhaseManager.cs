using UnityEngine;

public static class BattlePhaseManager
{
    private const string KEY = "IsPrepPhase";

    public static bool IsPrepPhase
    {
        get => PlayerPrefs.GetInt(KEY, 1) == 1;
    }

    public static void SetPrepPhase(bool value)
    {
        PlayerPrefs.SetInt(KEY, value ? 1 : 0);
        PlayerPrefs.Save();
    }
}