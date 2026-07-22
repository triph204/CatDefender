using UnityEngine;

[CreateAssetMenu(fileName = "ShopItemData", menuName = "Game/Shop Item Data")]
public class ShopItemData : ScriptableObject

{
    [Header("Sound")]
    public AudioClip useSound;

    [Header("Blocker Unit (mèo đứng đánh, cản đường)")]
    public bool isBlockerUnit = false;
    public int blockerHealth = 100;
    public int blockerAttackDamage = 15;
    public float blockerAttackInterval = 1f;
    public float blockerAttackRange = 1.5f;

    public string itemId;
    public string itemName;
    public Sprite icon;
    public int cost = 100;

    [Header("Effect Khi Sử Dụng")]
    public GameObject effectPrefab;
    public int damageAmount = 50;
    public float radius = 2f;

    [Header("Target Mode")]
    public bool autoTargetNearest = false; // true = tự bay tới enemy gần nhất, false = damage tại điểm thả
    public float searchRange = 10f; // phạm vi tìm enemy gần nhất (chỉ dùng khi autoTargetNearest = true)
}