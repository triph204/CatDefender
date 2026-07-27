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
            Debug.Log($"Không đủ tiền để mở khóa {catData.catName}!");
        }
    }

    void OnUpgradeClicked()
    {
        if (!isUnlocked) return;

        if (currentLevel >= catData.maxLevel)
        {
            Debug.Log($"{catData.catName} đã max cấp!");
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
        float range = catData.GetDetectionRangeForLevel(currentLevel);
        float bulletSpeed = catData.GetBulletSpeedForLevel(currentLevel);

        StatsPanelUI.Instance.Show(catData.catPrefab, currentLevel, damage, fireRate, range,bulletSpeed );
    }
    void RefreshUI()
    {
        if (!isUnlocked)
        {
            if (lockIcon != null) lockIcon.SetActive(true);
            if (unlockCostText != null) unlockCostText.text = catData.unlockCost.ToString();

            upgradeButton.interactable = false;
            levelText.text = "Locked";
            return;
        }

        if (lockIcon != null) lockIcon.SetActive(false);

        levelText.text = $"Level {currentLevel}";

        bool isMaxLevel = currentLevel >= catData.maxLevel;
        upgradeButton.interactable = !isMaxLevel;

        int barIndex = isMaxLevel ? barSprites.Length - 1 : currentSegment;
        barImage.sprite = barSprites[barIndex];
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