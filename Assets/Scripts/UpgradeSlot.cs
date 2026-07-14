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

    [Header("Bar Sprites")]
    [SerializeField] private Sprite[] barSprites;

    private int currentLevel;
    private int currentSegment;

    void Start()
    {
        LoadProgress();
        upgradeButton.onClick.AddListener(OnUpgradeClicked);
        RefreshUI();
    }

    public void ShowStatsPanel()
    {
        if (StatsPanelUI.Instance == null) return;

        int damage = catData.GetDamageForLevel(currentLevel);
        float fireRate = catData.GetFireRateForLevel(currentLevel);
        float range = catData.GetDetectionRangeForLevel(currentLevel);
        float bulletSpeed = catData.GetBulletSpeedForLevel(currentLevel);

        StatsPanelUI.Instance.Show(catData.catPrefab, currentLevel, damage, fireRate, range, bulletSpeed);
    }
    void OnUpgradeClicked()
    {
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

    void RefreshUI()
    {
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

    }

    void LoadProgress()
    {
        currentLevel = PlayerPrefs.GetInt($"{catData.catId}_level", 1);
        currentSegment = PlayerPrefs.GetInt($"{catData.catId}_segment", 0);
    }
}