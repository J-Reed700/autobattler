namespace AstralBreach.Client.Presentation;

/// <summary>The words of the combat bark toasts: a line in quotes, and the tag a boss's taunt goes out under.</summary>
public static class CommanderBarkText
{
    /// <summary><paramref name="line"/> as a toast shows it, in quotes.</summary>
    public static string Quoted(string line) => $"\"{line}\"";

    /// <summary>The tag a boss's taunt goes out under: its <paramref name="displayName"/> in capitals.</summary>
    public static string BossSpeaker(string displayName) => displayName.Trim().ToUpperInvariant();
}
