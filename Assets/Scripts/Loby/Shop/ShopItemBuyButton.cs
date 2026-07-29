using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections;

public class ShopItemBuyButton : MonoBehaviour
{
    [SerializeField] private ShopItemData itemData;
    [SerializeField] private PlayerWallet wallet;
    [SerializeField] private ShopLoadoutManager loadoutManager;
    [SerializeField] private Button buyButton;
    [SerializeField] private TextMeshProUGUI costText;

    [Header("Fly Animation (tùy chọn)")]
    [SerializeField] private Image sourceIconImage;
    [SerializeField] private Canvas mainCanvas;
    [SerializeField] private float flyDuration = 0.4f;

    void Start()
    {
        buyButton.onClick.RemoveAllListeners(); 
        buyButton.onClick.AddListener(OnBuyClicked);
        costText.text = itemData.cost.ToString();
    }
    void OnBuyClicked()
    {
        ShopLoadoutSlot existingSlot = loadoutManager.FindSlotWithItem(itemData.itemId);

        if (existingSlot == null && !loadoutManager.HasEmptySlot())
        {
            GameToast.Show("Đã đầy 3 ô, không thể mua vật phẩm mới!");
            return;
        }

        if (!wallet.TrySpend(itemData.cost))
        {
            GameToast.Show("Không đủ tiền!");
            return;
        }

        PlayerInventory.AddQuantity(itemData.itemId, 1);

        ShopLoadoutSlot targetSlot = existingSlot ?? loadoutManager.GetFirstEmptySlot();

        if (existingSlot != null)
        {
            targetSlot.AssignItem(itemData); // gán lại đầy đủ cả icon lẫn số lượng, không chỉ refresh
        }
        else if (sourceIconImage != null && mainCanvas != null)
        {
            StartCoroutine(FlyIconToSlot(targetSlot)); // bay vào ô mới
        }
        else
        {
            targetSlot.AssignItem(itemData); // không cần animation, gán thẳng
        }
    }

    IEnumerator FlyIconToSlot(ShopLoadoutSlot targetSlot)
    {
        GameObject flyingIcon = new GameObject("FlyingIcon");
        flyingIcon.transform.SetParent(mainCanvas.transform, false);

        Image flyImage = flyingIcon.AddComponent<Image>();
        flyImage.sprite = itemData.icon;
        flyImage.raycastTarget = false;

        RectTransform flyRect = flyingIcon.GetComponent<RectTransform>();
        flyRect.sizeDelta = new Vector2(60, 60);
        flyRect.position = sourceIconImage.transform.position;

        Vector3 startPos = flyRect.position;
        Vector3 endPos = targetSlot.GetTransform().position;

        float t = 0;
        while (t < 1)
        {
            t += Time.deltaTime / flyDuration;
            float easedT = 1 - Mathf.Pow(1 - t, 3);
            flyRect.position = Vector3.Lerp(startPos, endPos, easedT);
            yield return null;
        }

        targetSlot.AssignItem(itemData);
        Destroy(flyingIcon);
    }
}