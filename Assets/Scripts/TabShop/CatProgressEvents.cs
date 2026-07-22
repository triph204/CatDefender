using System;

public static class CatProgressEvents
{
    public static event Action<string> OnCatUpgraded;
    public static void RaiseUpgraded(string catId) => OnCatUpgraded?.Invoke(catId);
}