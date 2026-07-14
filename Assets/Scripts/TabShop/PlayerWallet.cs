using UnityEngine;

public class PlayerWallet : MonoBehaviour
{
    private const string KEY = "PlayerGems";

    public int GetBalance()
    {
        return PlayerPrefs.GetInt(KEY, 100);
    }

    public bool TrySpend(int amount)
    {
        int balance = GetBalance();
        if (balance < amount) return false;
        PlayerPrefs.SetInt(KEY, balance - amount);
        return true;
    }

    public void Add(int amount)
    {
        PlayerPrefs.SetInt(KEY, GetBalance() + amount);
    }
}