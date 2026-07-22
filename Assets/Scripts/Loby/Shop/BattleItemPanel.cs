using UnityEngine;

public class BattleItemPanel : MonoBehaviour
{
    [SerializeField] private ShopItemData[] allItemData; // để tra cứu ShopItemData theo itemId
    [SerializeField] private BattleItemSlot[] slots; // 3 ô trong trận

    void Start()
    {
        for (int i = 0; i < slots.Length; i++)
        {
            string savedItemId = PlayerPrefs.GetString($"loadout_slot_{i}", "");

            if (string.IsNullOrEmpty(savedItemId))
            {
                slots[i].gameObject.SetActive(false);
                continue;
            }

            ShopItemData data = System.Array.Find(allItemData, item => item.itemId == savedItemId);

            if (data == null)
            {
                slots[i].gameObject.SetActive(false);
                continue;
            }

            slots[i].gameObject.SetActive(true);
            slots[i].Setup(data);
        }
    }
}