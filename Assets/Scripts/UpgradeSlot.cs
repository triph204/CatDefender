using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class UpgradeSlot : MonoBehaviour
{
    [Header("Data")]
    [SerializeField] private CatData catData;

    [Header("References")]
    [SerializeField] private TextMeshProUGUI levelText;
    [SerializeField] private Image barImage;
    [SerializeField] private Button upgradeButton;
    [SerializeField] private Sprite[] barSprites;
    [SerializeField] private TextMeshProUGUI upgradeCostText; // hiện giá tiền để nâng cấp

    [Header("Lock System")]
    [SerializeField] private GameObject lockIcon;
    [SerializeField] private Button lockButton;
    [SerializeField] private TextMeshProUGUI unlockCostText;
    [SerializeField] private PlayerWallet wallet;

    private int currentLevel;
    private int currentSegment;
    private bool isUnlocked;

    void Start()
    {
        LoadProgress();
        LoadUnlockState();

        upgradeButton.onClick.AddListener(OnUpgradeClicked);

        if (lockButton != null)
            lockButton.onClick.AddListener(OnUnlockClicked);

        RefreshUI();
    }

    void LoadUnlockState()
    {
        if (catData.isDefaultUnlocked)
        {
            isUnlocked = true;
            return;
        }

        isUnlocked = PlayerPrefs.GetInt($"{catData.catId}_unlocked", 0) == 1;
    }

    void OnUnlockClicked()
    {
        if (!BattlePhaseManager.IsPrepPhase)
        {
            GameToast.Show("Đã hết thời gian chuẩn bị, không thể mở khóa mèo!");
            return;
        }

        if (isUnlocked) return;

        if (wallet.TrySpend(catData.unlockCost))
        {
            isUnlocked = true;
            PlayerPrefs.SetInt($"{catData.catId}_unlocked", 1);
            Audio.instance.PlaySound(Audio.instance.unlock);
            PlayerPrefs.Save();
            RefreshUI();
        }
        else
        {
            GameToast.Show($"Không đủ tiền để mở khóa!");
        }
    }

    void OnUpgradeClicked()
    {
        if (!BattlePhaseManager.IsPrepPhase)
        {
            GameToast.Show("Đã hết thời gian chuẩn bị, không thể nâng cấp mèo!");
            return;
        }

        if (!isUnlocked)
        {
            GameToast.Show("Mèo chưa được mở khóa!");
            return;
        }

        if (currentLevel >= catData.maxLevel)
        {
            GameToast.Show("Đã max cấp!");
            return;
        }

        int cost = catData.GetUpgradeCost(currentLevel);

        if (!wallet.TrySpend(cost))
        {
            GameToast.Show($"Không đủ tiền để nâng cấp cần {cost}");
            return;
        }

        currentSegment++;

        if (currentSegment >= catData.segmentsPerLevel)
        {
            currentLevel++;
            currentSegment = 0;
        }

        SaveProgress();
        RefreshUI();
    }

    public void ShowStatsPanel()
    {
        if (StatsPanelUI.Instance == null) return;

        int damage = catData.GetDamageForLevel(currentLevel);
        float fireRate = catData.GetFireRateForLevel(currentLevel);

        StatsPanelUI.Instance.Show(catData.catPrefab, currentLevel, damage, fireRate, 0f, 0f);
    }

    void RefreshUI()
    {
        if (!isUnlocked)
        {
            if (lockIcon != null)
                lockIcon.SetActive(true);

            if (unlockCostText != null)
                unlockCostText.text = catData.unlockCost.ToString();

            // Chưa mở khóa thì không cho bấm
            upgradeButton.interactable = false;

            levelText.text = "Locked";

            if (upgradeCostText != null)
                upgradeCostText.text = catData.unlockCost.ToString();

            return;
        }

        if (lockIcon != null)
            lockIcon.SetActive(false);

        levelText.text = $"Level {currentLevel}";

        bool isMaxLevel = currentLevel >= catData.maxLevel;

        // Luôn cho phép bấm sau khi đã mở khóa
        upgradeButton.interactable = true;

        int barIndex = isMaxLevel
            ? barSprites.Length - 1
            : Mathf.Clamp(currentSegment, 0, barSprites.Length - 1);

        if (barSprites != null && barSprites.Length > 0)
            barImage.sprite = barSprites[barIndex];

        if (upgradeCostText != null)
            upgradeCostText.text = isMaxLevel ? "MAX" : catData.GetUpgradeCost(currentLevel).ToString();
    }
    void SaveProgress()
    {
        PlayerPrefs.SetInt($"{catData.catId}_level", currentLevel);
        PlayerPrefs.SetInt($"{catData.catId}_segment", currentSegment);
        PlayerPrefs.Save();

        CatProgressEvents.RaiseUpgraded(catData.catId);
    }

    void LoadProgress()
    {
        currentLevel = PlayerPrefs.GetInt($"{catData.catId}_level", 1);
        currentSegment = PlayerPrefs.GetInt($"{catData.catId}_segment", 0);
    }
}