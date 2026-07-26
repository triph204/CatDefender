public static class PlacedCatSelectionManager
{
    public static ISelectable CurrentSelected { get; private set; }

    public static void Select(ISelectable target)
    {
        if (CurrentSelected != null && CurrentSelected != target)
            CurrentSelected.SetHighlight(false);

        CurrentSelected = target;
        target.SetHighlight(true);
        if (Audio.instance != null)
            Audio.instance.PlaySound(Audio.instance.lobbyClick);
    }

    public static void ClearSelection()
    {
        if (CurrentSelected != null)
            CurrentSelected.SetHighlight(false);

        CurrentSelected = null;
    }
}