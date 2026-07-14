using UnityEngine;
using TMPro;

public class StatsPanelUI : MonoBehaviour
{
    public static StatsPanelUI Instance;

    [Header("References")]
    [SerializeField] private GameObject panelRoot;
    [SerializeField] private Transform catDisplaySlot; // vị trí trống để spawn con mèo vào
    [SerializeField] private TextMeshProUGUI levelText;
    [SerializeField] private TextMeshProUGUI damageText;
    [SerializeField] private TextMeshProUGUI fireRateText;
    [SerializeField] private TextMeshProUGUI rangeText;
    [SerializeField] private TextMeshProUGUI bulletSpeedText;

    private GameObject currentCatInstance;

    void Awake()
    {
        Instance = this;
        panelRoot.SetActive(false);
    }

    public void Show(GameObject catPrefab, int level, int damage, float fireRate, float range, float bulletSpeed)
    {
        if (currentCatInstance != null)
            Destroy(currentCatInstance);

        if (catPrefab != null)
            currentCatInstance = Instantiate(catPrefab, catDisplaySlot);

        levelText.text = $"Level {level}";
        damageText.text = $"Damage: {damage}";
        fireRateText.text = $"Fire Rate: {fireRate:F2}/s";
        rangeText.text = $"Range: {range:F1}";
        bulletSpeedText.text = $"Bullet Speed: {bulletSpeed:F1}";

        panelRoot.SetActive(true);
        if (catPrefab != null)
        {
            currentCatInstance = Instantiate(catPrefab, catDisplaySlot);
            currentCatInstance.transform.localPosition = Vector3.zero;
            currentCatInstance.transform.localRotation = Quaternion.identity;
            currentCatInstance.transform.localScale = Vector3.one;

            // Ép toàn bộ SpriteRenderer con (kể cả nested) vẽ trên cùng layer với Panel, order cao nhất
            SpriteRenderer[] renderers = currentCatInstance.GetComponentsInChildren<SpriteRenderer>();
            foreach (var r in renderers)
            {
                r.sortingLayerName = "UIPRO"; // trùng sorting layer với Canvas Panel
                r.sortingOrder = 999;
            }

        }
    }

    public void Hide()
    {
        panelRoot.SetActive(false);

        if (currentCatInstance != null)
            Destroy(currentCatInstance);
    }
}