using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class ShopLoadoutSlot : MonoBehaviour
{
    [SerializeField] private int slotIndex;
    [SerializeField] private Image iconImage;
    [SerializeField] private TextMeshProUGUI quantityText;

    public string EquippedItemId { get; private set; }
    public bool IsEmpty => string.IsNullOrEmpty(EquippedItemId);
    public Transform GetTransform() => transform;

    void Start()
    {
        LoadFromSave();
    }

    void LoadFromSave()
    {
        EquippedItemId = PlayerPrefs.GetString($"loadout_slot_{slotIndex}", "");

        // Nếu đã hết số lượng từ trước (dùng hết trong trận), tự động xóa khỏi ô
        if (!string.IsNullOrEmpty(EquippedItemId) && PlayerInventory.GetQuantity(EquippedItemId) <= 0)
        {
            ClearSlot();
            return;
        }

        RefreshVisual();
    }

    public void AssignItem(ShopItemData data)
    {
        EquippedItemId = data.itemId;
        PlayerPrefs.SetString($"loadout_slot_{slotIndex}", data.itemId);
        PlayerPrefs.Save();

        iconImage.sprite = data.icon;
        iconImage.enabled = true;

        RefreshVisual();
    }

    public void ClearSlot()
    {
        EquippedItemId = null;
        PlayerPrefs.DeleteKey($"loadout_slot_{slotIndex}");
        PlayerPrefs.Save();

        iconImage.enabled = false;
        quantityText.text = "";
    }

    public void RefreshVisual()
    {
        if (IsEmpty)
        {
            iconImage.enabled = false;
            quantityText.text = "";
            return;
        }

        int qty = PlayerInventory.GetQuantity(EquippedItemId);

        if (qty <= 0)
        {
            ClearSlot(); // dùng hết -> xóa luôn, không giữ icon nữa
            return;
        }

        quantityText.text = qty.ToString();
    }
}