using UnityEngine;
using TMPro;

public class WalletUI : MonoBehaviour
{
    [SerializeField] private PlayerWallet wallet;
    [SerializeField] private TextMeshProUGUI moneyText;

    void OnEnable()
    {
        wallet.OnBalanceChanged += UpdateText;
        UpdateText(wallet.GetBalance());
    }

    void OnDisable()
    {
        wallet.OnBalanceChanged -= UpdateText;
    }

    void UpdateText(int balance)
    {
        moneyText.text = balance.ToString();
    }
}