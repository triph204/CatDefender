using UnityEngine;
using UnityEngine.UI;
using TMPro;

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

    [Header("Slot Unlock")]
    [SerializeField] private string slotId;
    [SerializeField] private int unlockCost = 0;
    [SerializeField] private GameObject lockOverlay;
    [SerializeField] private TextMeshProUGUI unlockCostText;
    [SerializeField] private PlayerWallet wallet;

    private GameObject currentCatInstance;
    private bool isUnlocked;
    private bool hasBeenUsed = false; // đã từng gọi mèo ra chưa, chỉ cho phép đúng 1 lần

    void Start()
    {
        LoadUnlockState();
        RefreshLockUI();
    }

    void LoadUnlockState()
    {
        if (unlockCost <= 0)
        {
            isUnlocked = true;
            return;
        }

        isUnlocked = PlayerPrefs.GetInt($"{slotId}_unlocked", 0) == 1;
    }

    void RefreshLockUI()
    {
        if (lockOverlay != null)
            lockOverlay.SetActive(!isUnlocked);

        if (unlockCostText != null)
            unlockCostText.text = unlockCost.ToString();
    }

    void OnMouseDown()
    {
        if (!isUnlocked)
        {
            TryUnlockSlot();
            return;
        }

        if (currentCatInstance != null) return;

        // Ưu tiên: nhận lại mèo đang được chọn (nếu đã đặt trên thùng gỗ) -> luôn cho phép, không tính là "gọi mới"
        if (PlacedCatSelectionManager.CurrentSelected is LobbyCat selectedPlacedCat && selectedPlacedCat.IsPlaced)
        {
            ReceiveReturningCat(selectedPlacedCat);
            PlacedCatSelectionManager.ClearSelection();
            return;
        }

        // Ô đã từng được dùng để gọi mèo rồi -> không cho mở panel gọi mèo mới nữa
        if (hasBeenUsed)
        {
            Debug.Log("Ô này đã được dùng rồi, không thể gọi thêm mèo mới.");
            return;
        }

        if (Audio.instance != null)
            Audio.instance.PlaySound(Audio.instance.lobbyClick);

        CatPickerUI.Instance.Open(OnCatChosen);
    }

    void ReceiveReturningCat(LobbyCat cat)
    {
        cat.ReturnToLobbySlot(transform, catDisplayScale, offsetX, offsetY);
        cat.SetHighlightTransform(frameScale, frameOffsetX, frameOffsetY);
        cat.SetLobbySlot(this);
        currentCatInstance = cat.gameObject;

        Collider2D col = GetComponent<Collider2D>();
        if (col != null) col.enabled = false;

        if (Audio.instance != null)
            Audio.instance.PlaySound(Audio.instance.catAppear);
    }

    void TryUnlockSlot()
    {
        if (wallet == null) return;

        if (wallet.TrySpend(unlockCost))
        {
            isUnlocked = true;
            PlayerPrefs.SetInt($"{slotId}_unlocked", 1);
            PlayerPrefs.Save();

            RefreshLockUI();

            if (Audio.instance != null)
                Audio.instance.PlaySound(Audio.instance.unlock);
        }
        else
        {
            Debug.Log("Không đủ tiền để mở ô này!");
        }
    }

    void OnCatChosen(CatData data)
    {
        if (data.catPrefab == null) return;

        hasBeenUsed = true; // đánh dấu ô này đã dùng, không cho gọi lại nữa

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
        lobbyCat.SetLobbySlot(this);

        if (Audio.instance != null)
            Audio.instance.PlaySound(Audio.instance.catAppear);

        Collider2D col = GetComponent<Collider2D>();
        if (col != null) col.enabled = false;
    }

    public void ClearSlot()
    {
        currentCatInstance = null;

        Collider2D col = GetComponent<Collider2D>();
        if (col != null) col.enabled = true;
    }
}