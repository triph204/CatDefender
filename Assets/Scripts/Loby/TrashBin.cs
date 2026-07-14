using UnityEngine;

public class TrashBin : MonoBehaviour
{
    public static TrashBin Instance;

    void Awake()
    {
        Instance = this;
    }

    void OnMouseDown()
    {
        if (PlacedCatSelectionManager.CurrentSelected is SelectableCat selected)
        {
            PlacementSlot slot = selected.GetOwnerSlot();
            slot.ClearSlot();

            PlacedCatSelectionManager.ClearSelection();
            Destroy(selected.gameObject);
        }
    }
}