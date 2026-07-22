using UnityEngine;

public static class PlayerInventory
{
    public static int GetQuantity(string itemId)
    {
        return PlayerPrefs.GetInt($"item_{itemId}", 0);
    }

    public static void AddQuantity(string itemId, int amount)
    {
        int current = GetQuantity(itemId);
        PlayerPrefs.SetInt($"item_{itemId}", current + amount);
        PlayerPrefs.Save();
    }

    public static bool UseOne(string itemId)
    {
        int current = GetQuantity(itemId);
        if (current <= 0) return false;

        PlayerPrefs.SetInt($"item_{itemId}", current - 1);
        PlayerPrefs.Save();
        return true;
    }
}