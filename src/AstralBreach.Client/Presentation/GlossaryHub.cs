namespace AstralBreach.Client.Presentation;

/// <summary>
/// Global lightweight event hub for opening nested glossary tooltips and closing the stack.
/// </summary>
public static class GlossaryHub
{
    public static event Action<string>? KeywordOpened;
    public static event Action? StackCloseAllRequested;

    public static void Open(string keywordId)
    {
        if (string.IsNullOrWhiteSpace(keywordId))
        {
            return;
        }

        KeywordOpened?.Invoke(keywordId.Trim());
    }

    public static void CloseAll()
    {
        StackCloseAllRequested?.Invoke();
    }
}
