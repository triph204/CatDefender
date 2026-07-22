using UnityEngine;

public class LobbyCat : MonoBehaviour, ISelectable
{
    private Sprite highlightFrameSprite;
    private float frameScale = 1f;
    private float frameOffsetX = 0f;
    private float frameOffsetY = 0f;

    private GameObject highlightFrame;
    private Vector3 lobbyOriginalPosition;
    private Transform lobbyOriginalParent;
    private PlacementSlot currentSlot;

    void Start()
    {
        lobbyOriginalPosition = transform.position;
        lobbyOriginalParent = transform.parent;

        CatShooter shooter = GetComponent<CatShooter>();
        if (shooter != null)
            shooter.enabled = false;

        CreateHighlightFrame();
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

    void CreateHighlightFrame()
    {
        if (highlightFrameSprite == null) return;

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
        highlightFrame.SetActive(false);
    }
    public void SetHighlight(bool on)
    {
        if (highlightFrame != null)
            highlightFrame.SetActive(on);
    }
    void OnMouseDown()
    {
        if (currentSlot != null) return;

        if (Audio.instance != null)
            Audio.instance.PlaySound(Audio.instance.lobbyClick);

        PlacedCatSelectionManager.Select(this);
    }

    public void MoveToSlot(PlacementSlot slot, float scale, float offX, float offY)
    {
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

        if (Audio.instance != null)
            Audio.instance.PlaySound(Audio.instance.catAppear);

        SetHighlight(false);
    }

    public void ReturnToLobby()
    {
        currentSlot = null;
        transform.SetParent(lobbyOriginalParent);
        transform.position = lobbyOriginalPosition;

        CatShooter shooter = GetComponent<CatShooter>();
        if (shooter != null)
            shooter.enabled = false;
    }

    void OnDestroy()
    {
        if (PlacedCatSelectionManager.CurrentSelected == (ISelectable)this)
            PlacedCatSelectionManager.ClearSelection();

        if (highlightFrame != null)
            Destroy(highlightFrame);
    }

    public bool IsPlaced => currentSlot != null;
}