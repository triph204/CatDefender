using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class UpgradeSlot : MonoBehaviour
{
    [Header("Data")]
    [SerializeField] private CatData catData;

    [Header("References")]
    [SerializeField] private TextMeshProUGUI levelText;
    [SerializeField] private Image barImage; // 1 Image DUY NHẤT hiển thị cả thanh bar
    [SerializeField] private Button upgradeButton;

    [Header("Bar Sprites (kéo đúng thứ tự 0Bar → 5Bar)")]
    [SerializeField] private Sprite[] barSprites; // barSprites[0] = 0Bar, barSprites[1] = 1Bar...

    private int currentLevel;
    private int currentSegment;

    void Start()
    {
        LoadProgress();
        upgradeButton.onClick.AddListener(OnUpgradeClicked);
        RefreshUI();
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

        // Đổi nguyên sprite thanh bar theo số ô đã đầy
        int barIndex = isMaxLevel ? barSprites.Length - 1 : currentSegment;
        barImage.sprite = barSprites[barIndex];
    }

    void SaveProgress()
    {
        PlayerPrefs.SetInt($"{catData.catId}_level", currentLevel);
        PlayerPrefs.SetInt($"{catData.catId}_segment", currentSegment);
    }

    void LoadProgress()
    {
        currentLevel = PlayerPrefs.GetInt($"{catData.catId}_level", 1);
        currentSegment = PlayerPrefs.GetInt($"{catData.catId}_segment", 0);
    }
}