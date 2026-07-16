using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class RepairWallButton : MonoBehaviour
{
    [Header("Data")]
    [SerializeField] private BaseDoor door;
    [SerializeField] private PlayerWallet wallet;

    [Header("Repair Settings")]
    [SerializeField] private int maxRepairPerBattle = 3;
    [SerializeField] private int repairAmount = 200;
    [SerializeField] private int repairCost = 50;

    [Header("References")]
    [SerializeField] private Button repairButton;
    [SerializeField] private TextMeshProUGUI repairCountText;
    [SerializeField] private TextMeshProUGUI costText;

    private int usedCount;

    void Start()
    {
        usedCount = 0;
        repairButton.onClick.AddListener(OnRepairClicked);
        RefreshUI();
    }

    void OnEnable()
    {
        if (door != null)
            door.OnHealthChanged += HandleHealthChanged;
    }

    void OnDisable()
    {
        if (door != null)
            door.OnHealthChanged -= HandleHealthChanged;
    }

    void HandleHealthChanged(int current, int max)
    {
        RefreshUI();
    }

    void OnRepairClicked()
    {
        if (usedCount >= maxRepairPerBattle)
        {
            Debug.Log("Đã hết lượt sửa tường trong trận này!");
            return;
        }

        if (door.CurrentHealth >= door.MaxHealth)
        {
            Debug.Log("Tường đã đầy máu, không cần sửa!");
            return;
        }

        if (wallet.TrySpend(repairCost))
        {
            door.Heal(repairAmount);
            usedCount++;
            RefreshUI();
        }
        else
        {
            Debug.Log("Không đủ tiền để sửa tường!");
        }
    }

    void RefreshUI()
    {
        int remaining = maxRepairPerBattle - usedCount;
        repairCountText.text = $"Repair: {remaining}/{maxRepairPerBattle}";

        if (costText != null)
            costText.text = repairCost.ToString();

        bool canRepair = remaining > 0 && door.CurrentHealth < door.MaxHealth;
        repairButton.interactable = canRepair;
    }
}