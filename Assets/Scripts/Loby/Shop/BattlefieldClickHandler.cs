using UnityEngine;

public class BattlefieldClickHandler : MonoBehaviour
{
    void OnMouseDown()
    {
        if (ItemSelectionManager.CurrentSelectedItem == null) return;

        ShopItemData item = ItemSelectionManager.CurrentSelectedItem;
        BattleItemSlot slot = ItemSelectionManager.CurrentSlot;

        if (!PlayerInventory.UseOne(item.itemId))
        {
            Debug.Log("Hết vật phẩm này rồi!");
            ItemSelectionManager.Clear();
            return;
        }

        Vector3 worldPos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        worldPos.z = 0f;

        if (item.effectPrefab != null)
            Instantiate(item.effectPrefab, worldPos, Quaternion.identity);

        Collider2D[] hits = Physics2D.OverlapCircleAll(worldPos, item.radius, LayerMask.GetMask("Enemy"));
        foreach (var hit in hits)
        {
            IDamageable damageable = hit.GetComponent<IDamageable>();
            if (damageable != null)
                damageable.TakeDamage(item.damageAmount);
        }

        slot.RefreshUI();
        ItemSelectionManager.Clear();
    }
}