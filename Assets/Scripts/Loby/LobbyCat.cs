using UnityEngine;

public class LobbyCat : MonoBehaviour, ISelectable
{
    private Sprite highlightFrameSprite;
    private float frameScale = 1f;
    private float frameOffsetX = 0f;
    private float frameOffsetY = 0f;

    private GameObject highlightFrame;
    private LobbySlot ownerLobbySlot;
    private PlacementSlot currentSlot;

    void Start()
    {
        CatShooter shooter = GetComponent<CatShooter>();
        if (shooter != null)
            shooter.enabled = false;
    }

    public void SetLobbySlot(LobbySlot slot)
    {
        ownerLobbySlot = slot;
    }

    public void SetHighlightSprite(Sprite sprite)
    {
        highlightFrameSprite = sprite;
    }

    public void SetHighlightTransform(float scale, float offX, float offY)
    {
        frameScale = scale;
        frameOffsetX = offX;
        frameOffsetY = offY;
    }

    void OnMouseDown()
    {
        PlacedCatSelectionManager.Select(this);
    }

    public void SetHighlight(bool on)
    {
        if (on)
        {
            CreateHighlightFrame();
        }
        else
        {
            if (highlightFrame != null)
            {
                Destroy(highlightFrame);
                highlightFrame = null;
            }
        }
    }

    void CreateHighlightFrame()
    {
        if (highlightFrameSprite == null) return;
        if (highlightFrame != null) return;

        GameObject frame = new GameObject("HighlightFrame");
        frame.transform.SetParent(transform.parent);
        frame.transform.localPosition = new Vector3(frameOffsetX, frameOffsetY, 0f);
        frame.transform.localRotation = Quaternion.identity;
        frame.transform.localScale = Vector3.one * frameScale;

        SpriteRenderer sr = frame.AddComponent<SpriteRenderer>();
        sr.sprite = highlightFrameSprite;

        SpriteRenderer myRenderer = GetComponentInChildren<SpriteRenderer>();
        if (myRenderer != null)
        {
            sr.sortingLayerID = myRenderer.sortingLayerID;
            sr.sortingOrder = myRenderer.sortingOrder - 1;
        }

        highlightFrame = frame;
    }

    public void MoveToSlot(PlacementSlot slot, float scale, float offX, float offY)
    {
        if (ownerLobbySlot != null)
        {
            ownerLobbySlot.ClearSlot();
            ownerLobbySlot = null;
        }

        if (currentSlot != null && currentSlot != slot)
        {
            currentSlot.ClearSlot();
        }

        SetHighlight(false);

        currentSlot = slot;
        transform.SetParent(slot.transform);
        transform.localRotation = Quaternion.identity;
        transform.localScale = Vector3.one * scale;

        SpriteRenderer sr = GetComponentInChildren<SpriteRenderer>();
        float halfHeight = sr != null ? sr.bounds.extents.y : 0f;
        transform.localPosition = new Vector3(offX, halfHeight + offY, 0f);

        CatShooter shooter = GetComponent<CatShooter>();
        if (shooter != null)
        {
            shooter.enabled = true;
            shooter.RefreshStatsFromLevel();
        }
    }

    public void ReturnToLobbySlot(Transform lobbySlotTransform, float scale, float offX, float offY)
    {
        if (currentSlot != null)
        {
            currentSlot.ClearSlot();
            currentSlot = null;
        }

        SetHighlight(false);

        transform.SetParent(lobbySlotTransform);
        transform.localRotation = Quaternion.identity;
        transform.localScale = Vector3.one * scale;

        SpriteRenderer sr = GetComponentInChildren<SpriteRenderer>();
        float halfHeight = sr != null ? sr.bounds.extents.y : 0f;
        transform.localPosition = new Vector3(offX, halfHeight + offY, 0f);

        CatShooter shooter = GetComponent<CatShooter>();
        if (shooter != null)
            shooter.enabled = false;
    }

    public bool IsPlaced => currentSlot != null;

    void OnDestroy()
    {
        if (PlacedCatSelectionManager.CurrentSelected == (ISelectable)this)
            PlacedCatSelectionManager.ClearSelection();

        if (highlightFrame != null)
            Destroy(highlightFrame);
    }
    public void RemoveFromCurrentSlot()
    {
        if (ownerLobbySlot != null)
        {
            ownerLobbySlot.ClearSlot();
            ownerLobbySlot = null;
        }

        if (currentSlot != null)
        {
            currentSlot.ClearSlot();
            currentSlot = null;
        }
    }
}