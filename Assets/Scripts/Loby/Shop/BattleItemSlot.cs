using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using TMPro;

public class BattleItemSlot : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler
{
    [SerializeField] private Image iconImage;
    [SerializeField] private TextMeshProUGUI quantityText;
    [SerializeField] private Canvas canvas; // kéo Canvas gốc vào đây

    private ShopItemData itemData;
    private GameObject dragIcon;
    Animator animator;
    public void Setup(ShopItemData data)
    {
        itemData = data;

        if (iconImage != null && itemData.icon != null)
        {
            iconImage.sprite = itemData.icon;
            iconImage.enabled = true;
        }

        RefreshUI();
    }

    public void SetEmpty()
    {
        itemData = null;

        if (iconImage != null)
            iconImage.enabled = false;

        if (quantityText != null)
            quantityText.text = "";
    }
    public void SetAnimator(Animator anim)
    {
        animator = anim;
    }
    public void OnBeginDrag(PointerEventData eventData)
    {
        if (itemData == null) return;
        if (PlayerInventory.GetQuantity(itemData.itemId) <= 0) return;

        dragIcon = new GameObject("DragIcon");
        dragIcon.transform.SetParent(canvas.transform, false);
        dragIcon.transform.SetAsLastSibling();

        Image img = dragIcon.AddComponent<Image>();
        img.sprite = itemData.icon;
        img.raycastTarget = false;

        RectTransform rt = img.rectTransform;
        rt.sizeDelta = new Vector2(80, 80);
        rt.position = eventData.position;
    }

    public void OnDrag(PointerEventData eventData)
    {
        if (dragIcon == null) return;
        dragIcon.transform.position = eventData.position;
    }

    public void OnEndDrag(PointerEventData eventData)
    {
        if (dragIcon == null) return;

        Destroy(dragIcon);

        if (itemData == null) return;

        // Kiểm tra thả có nằm trong vùng UI (VD thả lại lên UI khác) hay ra ngoài chiến trường
        Vector3 worldPos = Camera.main.ScreenToWorldPoint(eventData.position);
        worldPos.z = 0f;

        UseItem(worldPos);
    }

    void UseItem(Vector3 worldPos)
    {
        if (!PlayerInventory.UseOne(itemData.itemId))
        {
            Debug.Log("Hết vật phẩm này rồi!");
            return;
        }

        if (Audio.instance != null && itemData.useSound != null)
            Audio.instance.PlayOneShot(Audio.instance.itemUse, itemData.useSound);

        Vector3 targetPos = worldPos;

        if (itemData.autoTargetNearest)
        {
            Transform nearestEnemy = FindNearestEnemy(worldPos, itemData.searchRange);
            if (nearestEnemy != null)
                targetPos = nearestEnemy.position;
        }

        if (itemData.isBlockerUnit)
        {
            SpawnBlocker(targetPos);
        }
        else
        {
            if (itemData.effectPrefab != null)
                Instantiate(itemData.effectPrefab, targetPos, Quaternion.identity);

            Collider2D[] hits = Physics2D.OverlapCircleAll(targetPos, itemData.radius, LayerMask.GetMask("Enemy"));
            foreach (var hit in hits)
            {
                IDamageable damageable = hit.GetComponent<IDamageable>();
                if (damageable != null)
                    damageable.TakeDamage(itemData.damageAmount);
            }
        }

        RefreshUI();
    }

    void SpawnBlocker(Vector3 pos)
    {
        if (itemData.effectPrefab == null) return;

        GameObject instance = Instantiate(itemData.effectPrefab, pos, Quaternion.identity);

        BlockerCat blocker = instance.GetComponent<BlockerCat>();
        if (blocker == null) blocker = instance.AddComponent<BlockerCat>();

        blocker.SetMaxHealth(itemData.blockerHealth);
        blocker.SetAttackStats(itemData.blockerAttackDamage, itemData.blockerAttackInterval, itemData.blockerAttackRange);
        blocker.SetEnemyLayer(LayerMask.GetMask("Enemy")); // <-- kiểm tra dòng này có tồn tại chưa

        Animator anim = instance.GetComponent<Animator>();
        blocker.SetAnimator(anim);

        instance.layer = LayerMask.NameToLayer("Blocker");
    }
    Transform FindNearestEnemy(Vector3 origin, float range)
    {
        Collider2D[] hits = Physics2D.OverlapCircleAll(origin, range, LayerMask.GetMask("Enemy"));

        Transform nearest = null;
        float minDist = Mathf.Infinity;

        foreach (var hit in hits)
        {
            float dist = Vector2.Distance(origin, hit.transform.position);
            if (dist < minDist)
            {
                minDist = dist;
                nearest = hit.transform;
            }
        }

        return nearest;
    }

    public void RefreshUI()
    {
        if (itemData == null) return;

        int quantity = PlayerInventory.GetQuantity(itemData.itemId);
        quantityText.text = quantity.ToString();

        if (iconImage != null)
            iconImage.enabled = quantity > 0;
    }
}