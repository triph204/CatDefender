using System;

public static class GameToast
{
    public static event Action<string> OnMessage;

    public static void Show(string message)
    {
        OnMessage?.Invoke(message);
    }
}