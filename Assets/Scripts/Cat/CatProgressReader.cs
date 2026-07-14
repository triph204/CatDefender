using UnityEngine;

public static class CatProgressReader
{
    public static int GetCurrentLevel(string catId)
    {
        return PlayerPrefs.GetInt($"{catId}_level", 1);
    }
}