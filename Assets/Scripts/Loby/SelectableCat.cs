using UnityEngine;

public class SelectableCat : MonoBehaviour, ISelectable
{
    private Sprite highlightFrameSprite;
    private float frameScale = 1f;
    private float frameOffsetX = 0f;
    private float frameOffsetY = 0f;

    private PlacementSlot ownerSlot;
    private GameObject highlightFrame;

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

    public void Setup(PlacementSlot slot)
    {
        ownerSlot = slot;
        CreateHighlightFrame();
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

    void OnMouseDown()
    {
        PlacedCatSelectionManager.Select(this);
    }

    public void SetHighlight(bool on)
    {
        if (highlightFrame != null)
            highlightFrame.SetActive(on);
    }

    public PlacementSlot GetOwnerSlot() => ownerSlot;

    void OnDestroy()
    {
        if (highlightFrame != null)
            Destroy(highlightFrame);
    }
}