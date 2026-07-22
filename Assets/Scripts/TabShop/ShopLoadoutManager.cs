using UnityEngine;
using System.Linq;

public class ShopLoadoutManager : MonoBehaviour
{
    [SerializeField] private ShopLoadoutSlot[] slots; // kéo 3 ô vào đây

    public ShopLoadoutSlot FindSlotWithItem(string itemId)
    {
        return slots.FirstOrDefault(s => s.EquippedItemId == itemId);
    }

    public ShopLoadoutSlot GetFirstEmptySlot()
    {
        return slots.FirstOrDefault(s => s.IsEmpty);
    }

    public bool HasEmptySlot() => slots.Any(s => s.IsEmpty);

    public void RefreshAll()
    {
        foreach (var s in slots)
            s.RefreshVisual();
    }
}