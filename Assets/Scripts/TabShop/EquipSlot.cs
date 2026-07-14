using UnityEngine;
using UnityEngine.UI;

public class EquipSlot : MonoBehaviour
{
    [SerializeField] private Image slotImage; // ô vàng, gán sẵn trong Inspector, KHÔNG bao giờ đổi

    private Image iconImage; // sẽ tự tạo bằng code, không cần kéo trong Inspector

    public bool IsEmpty { get; private set; } = true;
    public string EquippedItemId { get; private set; }

    void EnsureIconImage()
    {
        if (iconImage != null) return;

        GameObject iconObj = new GameObject("Icon");
        iconObj.transform.SetParent(slotImage.transform, false); // đè lên trên ô vàng

        iconImage = iconObj.AddComponent<Image>();
        iconImage.raycastTarget = false;

        RectTransform rt = iconImage.rectTransform;
        rt.anchorMin = Vector2.zero;
        rt.anchorMax = Vector2.one;
        rt.offsetMin = Vector2.zero;
        rt.offsetMax = Vector2.zero; // full kín ô vàng

        iconImage.enabled = false; // ban đầu ẩn
    }

    public void SetItem(Sprite icon, string itemId)
    {
        EnsureIconImage();
        iconImage.sprite = icon;
        iconImage.enabled = true;
        IsEmpty = false;
        EquippedItemId = itemId;
    }

    public void Clear()
    {
        if (iconImage != null) iconImage.enabled = false;
        IsEmpty = true;
        EquippedItemId = null;
    }

    public Transform GetTransform() => transform;
}