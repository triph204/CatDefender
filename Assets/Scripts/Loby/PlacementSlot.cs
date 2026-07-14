using UnityEngine;

public class PlacementSlot : MonoBehaviour
{
    public GameObject currentCatInstance { get; private set; }
    public string currentCatId { get; private set; }

    [SerializeField] private float catDisplayScale = 0.3f;
    [SerializeField] private float offsetX = -0.1f;
    [SerializeField] private float offsetY = -0.1f;

    [Header("Highlight Frame")]
    [SerializeField] private Sprite highlightFrameSprite;
    [SerializeField] private float frameScale = 1f;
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

        if (PlacedCatSelectionManager.CurrentSelected is LobbyCat selectedLobbyCat)
        {
            selectedLobbyCat.MoveToSlot(this);
            currentCatInstance = selectedLobbyCat.gameObject;
            currentCatId = selectedLobbyCat.GetComponent<CatShooter>()?.GetCatId();

            PlacedCatSelectionManager.ClearSelection();

            if (slotCollider != null)
                slotCollider.enabled = false;

            return;
        }

        CatPickerUI.Instance.Open(this);
    }

    public void PlaceCat(CatData data)
    {
        if (currentCatInstance != null || data.catPrefab == null) return;

        GameObject instance = Instantiate(data.catPrefab, transform);
        instance.transform.localRotation = Quaternion.identity;
        instance.transform.localScale = Vector3.one * catDisplayScale;

        SpriteRenderer sr = instance.GetComponentInChildren<SpriteRenderer>();
        float halfHeight = sr != null ? sr.bounds.extents.y : 0f;
        instance.transform.localPosition = new Vector3(offsetX, halfHeight + offsetY, 0f);

        currentCatInstance = instance;
        currentCatId = data.catId;

        SelectableCat selectable = instance.GetComponent<SelectableCat>();
        if (selectable == null) selectable = instance.AddComponent<SelectableCat>();
        selectable.SetHighlightSprite(highlightFrameSprite);
        selectable.SetHighlightTransform(frameScale, frameOffsetX, frameOffsetY);
        selectable.Setup(this);

        if (slotCollider != null)
            slotCollider.enabled = false;
    }

    public void ClearSlot()
    {
        currentCatInstance = null;
        currentCatId = null;

        if (slotCollider != null)
            slotCollider.enabled = true;
    }
}