using UnityEngine;

public class PlacementSlot : MonoBehaviour
{
    public GameObject currentCatInstance { get; private set; }
    public string currentCatId { get; private set; }

    [Header("Cat Position on this Slot")]
    [SerializeField] private float catDisplayScale = 1f;
    [SerializeField] private float offsetX = 0f;
    [SerializeField] private float offsetY = 0f;

    private Collider2D slotCollider;

    void Awake()
    {
        slotCollider = GetComponent<Collider2D>();
    }

    void OnMouseDown()
    {
        if (currentCatInstance != null) return;

        if (PlacedCatSelectionManager.CurrentSelected is LobbyCat selectedLobbyCat && selectedLobbyCat != null)
        {
            selectedLobbyCat.MoveToSlot(this, catDisplayScale, offsetX, offsetY);
            currentCatInstance = selectedLobbyCat.gameObject;
            currentCatId = selectedLobbyCat.GetComponent<CatShooter>()?.GetCatId();

            PlacedCatSelectionManager.ClearSelection();

            if (slotCollider != null)
                slotCollider.enabled = false;

            return;
        }

        Debug.Log("Chưa chọn mèo nào ở lobby.");
    }

    public void ClearSlot()
    {
        currentCatInstance = null;
        currentCatId = null;

        if (slotCollider != null)
            slotCollider.enabled = true;
    }
}