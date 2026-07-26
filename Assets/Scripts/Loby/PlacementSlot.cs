using UnityEngine;

public class PlacementSlot : MonoBehaviour
{
    public GameObject currentCatInstance { get; private set; }
    public string currentCatId { get; private set; }

    [Header("Cat Position on this Slot")]
    [SerializeField] private float catDisplayScale = 1f;
    [SerializeField] private float offsetX = 0f;
    [SerializeField] private float offsetY = 0f;

    [Header("Highlight Frame (khi mèo đứng ở đây)")]
    [SerializeField] private float frameScale = 1.5f;
    [SerializeField] private float frameOffsetX = 0f;
    [SerializeField] private float frameOffsetY = 0f;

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
            selectedLobbyCat.SetHighlightTransform(frameScale, frameOffsetX, frameOffsetY); // đổi kích thước viền cho phù hợp thùng gỗ

            currentCatInstance = selectedLobbyCat.gameObject;
            currentCatId = selectedLobbyCat.GetComponent<CatShooter>()?.GetCatId();

            PlacedCatSelectionManager.ClearSelection();

            if (slotCollider != null)
                slotCollider.enabled = false;
            if (Audio.instance != null)
                Audio.instance.PlaySound(Audio.instance.catAppear);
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