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

    private void Start()
    {
        usedCount = 0;

        if (repairButton != null)
            repairButton.onClick.AddListener(OnRepairClicked);

        RefreshUI();
    }

    private void OnEnable()
    {
        if (door != null)
            door.OnHealthChanged += HandleHealthChanged;
    }

    private void OnDisable()
    {
        if (door != null)
            door.OnHealthChanged -= HandleHealthChanged;
    }

    private void HandleHealthChanged(int current, int max)
    {
        RefreshUI();
    }

    private void OnRepairClicked()
    {
        if (door == null || wallet == null)
            return;

        // Tường đầy máu
        if (door.CurrentHealth >= door.MaxHealth)
        {
            GameToast.Show("Tường đã đầy máu, không cần sửa!");
            return;
        }

        // Hết lượt sửa
        if (usedCount >= maxRepairPerBattle)
        {
            GameToast.Show("Đã hết lượt sửa tường trong trận này!");
            return;
        }

        // Không đủ tiền
        if (!wallet.TrySpend(repairCost))
        {
            GameToast.Show("Không đủ tiền để sửa tường!");
            return;
        }

        // Sửa tường
        door.Heal(repairAmount);
        usedCount++;

        RefreshUI();
    }

    private void RefreshUI()
    {
        int remaining = Mathf.Max(0, maxRepairPerBattle - usedCount);

        if (repairCountText != null)
            repairCountText.text = $"Repair: {remaining}/{maxRepairPerBattle}";

        if (costText != null)
            costText.text = repairCost.ToString();

        // Luôn cho phép bấm để hiển thị thông báo khi không thể sửa
        if (repairButton != null)
            repairButton.interactable = true;
    }
}