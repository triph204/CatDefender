using UnityEngine;

public class LobbySlot : MonoBehaviour
{
    [SerializeField] private float catDisplayScale = 0.3f;
    [SerializeField] private float offsetX = -0.1f;
    [SerializeField] private float offsetY = -0.1f;

    [Header("Highlight Frame")]
    [SerializeField] private Sprite highlightFrameSprite;
    [SerializeField] private float frameScale = 1f;
    [SerializeField] private float frameOffsetX = 0f;
    [SerializeField] private float frameOffsetY = 0f;

    private GameObject currentCatInstance;

    void OnMouseDown()
    {
        if (currentCatInstance != null) return;

        if (Audio.instance != null)
            Audio.instance.PlaySound(Audio.instance.lobbyClick);

        CatPickerUI.Instance.Open(OnCatChosen);
    }

    void OnCatChosen(CatData data)
    {
        if (data.catPrefab == null) return;

        GameObject instance = Instantiate(data.catPrefab, transform);
        instance.transform.localRotation = Quaternion.identity;
        instance.transform.localScale = Vector3.one * catDisplayScale;

        SpriteRenderer sr = instance.GetComponentInChildren<SpriteRenderer>();
        float halfHeight = sr != null ? sr.bounds.extents.y : 0f;
        instance.transform.localPosition = new Vector3(offsetX, halfHeight + offsetY, 0f);

        currentCatInstance = instance;

        LobbyCat lobbyCat = instance.GetComponent<LobbyCat>();
        if (lobbyCat == null) lobbyCat = instance.AddComponent<LobbyCat>();
        lobbyCat.SetHighlightSprite(highlightFrameSprite);
        lobbyCat.SetHighlightTransform(frameScale, frameOffsetX, frameOffsetY);

        if (Audio.instance != null)
            Audio.instance.PlaySound(Audio.instance.catAppear);

        Collider2D col = GetComponent<Collider2D>();
        if (col != null) col.enabled = false;
    }
}