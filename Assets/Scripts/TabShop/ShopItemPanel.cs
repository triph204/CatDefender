using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class ShopItemPanel : MonoBehaviour
{
    [SerializeField] private string itemId;
    [SerializeField] private Sprite itemIcon;
    [SerializeField] private Image sourceIconImage; // icon hiển thị trong panel shop
    [SerializeField] private Button buyButton;
    [SerializeField] private int cost = 25;

    [SerializeField] private EquipSlotManager slotManager;
    [SerializeField] private PlayerWallet wallet;
    [SerializeField] private Canvas mainCanvas; // canvas để tạo icon bay tạm thời

    [Header("Animation")]
    [SerializeField] private float flyDuration = 0.4f;

    void Start()
    {
        buyButton.onClick.AddListener(OnBuyClicked);
    }

    void OnBuyClicked()
    {
        if (!slotManager.HasEmptySlot())
        {
            Debug.Log("Đã đầy ô trang bị!");
            return;
        }

        if (slotManager.IsItemEquipped(itemId))
        {
            Debug.Log("Item này đã được trang bị rồi!");
            return;
        }

        if (!wallet.TrySpend(cost))
        {
            Debug.Log("Không đủ tiền!");
            return;
        }

        EquipSlot targetSlot = slotManager.GetFirstEmptySlot();
        StartCoroutine(FlyIconToSlot(targetSlot));
    }

    IEnumerator FlyIconToSlot(EquipSlot targetSlot)
    {
        // Tạo 1 icon tạm thời để bay (không ảnh hưởng icon gốc trong panel shop)
        GameObject flyingIcon = new GameObject("FlyingIcon");
        flyingIcon.transform.SetParent(mainCanvas.transform, false);

        Image flyImage = flyingIcon.AddComponent<Image>();
        flyImage.sprite = itemIcon;
        flyImage.raycastTarget = false;

        RectTransform flyRect = flyingIcon.GetComponent<RectTransform>();
        flyRect.sizeDelta = new Vector2(60, 60);
        flyRect.position = sourceIconImage.transform.position; // vị trí bắt đầu = icon trong shop

        Vector3 startPos = flyRect.position;
        Vector3 endPos = targetSlot.GetTransform().position;
        Vector3 startScale = flyRect.localScale;

        float t = 0;
        while (t < 1)
        {
            t += Time.deltaTime / flyDuration;
            float easedT = 1 - Mathf.Pow(1 - t, 3); // ease out cubic, bay chậm dần

            flyRect.position = Vector3.Lerp(startPos, endPos, easedT);
            flyRect.localScale = Vector3.Lerp(startScale, startScale * 0.7f, t); // thu nhỏ dần khi bay tới

            yield return null;
        }

        // Bay xong, gán item vào slot và xóa icon tạm
        targetSlot.SetItem(itemIcon, itemId);
        Destroy(flyingIcon);

        // Ẩn nút mua hoặc đổi thành "Đã trang bị"
        buyButton.interactable = false;
    }
}