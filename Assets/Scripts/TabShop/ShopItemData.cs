using UnityEngine;

[CreateAssetMenu(fileName = "ShopItemData", menuName = "Game/Shop Item Data")]
public class ShopItemData : ScriptableObject
{
    public string itemId;
    public string itemName;
    public Sprite icon;
    public int cost = 100;

    [Header("Effect Khi Sử Dụng")]
    public GameObject effectPrefab;
    public int damageAmount = 50;
    public float radius = 2f;
}