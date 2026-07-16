using UnityEngine;
using System;

public class PlayerWallet : MonoBehaviour
{
    private const string KEY = "PlayerGems";

    public event Action<int> OnBalanceChanged;

    public int GetBalance()
    {
        return PlayerPrefs.GetInt(KEY, 10000);
    }

    public bool TrySpend(int amount)
    {
        int balance = GetBalance();
        if (balance < amount) return false;

        int newBalance = balance - amount;
        PlayerPrefs.SetInt(KEY, newBalance);
        OnBalanceChanged?.Invoke(newBalance);
        return true;
    }

    public void Add(int amount)
    {
        int newBalance = GetBalance() + amount;
        PlayerPrefs.SetInt(KEY, newBalance);
        OnBalanceChanged?.Invoke(newBalance);
    }
}