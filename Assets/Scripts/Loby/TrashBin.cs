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
        if (PlacedCatSelectionManager.CurrentSelected is LobbyCat selected)
        {
            
            selected.RemoveFromCurrentSlot();

            PlacedCatSelectionManager.ClearSelection();
            Destroy(selected.gameObject);
            if (Audio.instance != null)
                Audio.instance.PlaySound(Audio.instance.trash); 
        }
    }
}