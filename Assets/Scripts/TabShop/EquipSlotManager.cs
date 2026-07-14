using UnityEngine;
using System.Linq;

public class EquipSlotManager : MonoBehaviour
{
    [SerializeField] private EquipSlot[] slots; // kéo 3 slot vào đây

    public EquipSlot GetFirstEmptySlot()
    {
        return slots.FirstOrDefault(s => s.IsEmpty);
    }

    public bool HasEmptySlot()
    {
        return slots.Any(s => s.IsEmpty);
    }

    public bool IsItemEquipped(string itemId)
    {
        return slots.Any(s => !s.IsEmpty && s.EquippedItemId == itemId);
    }
}