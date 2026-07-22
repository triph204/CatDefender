public static class ItemSelectionManager
{
    public static ShopItemData CurrentSelectedItem { get; private set; }
    public static BattleItemSlot CurrentSlot { get; private set; }

    public static void Select(ShopItemData item, BattleItemSlot slot)
    {
        CurrentSelectedItem = item;
        CurrentSlot = slot;
    }

    public static void Clear()
    {
        CurrentSelectedItem = null;
        CurrentSlot = null;
    }
}