namespace AstralBreach.Client.Presentation;

/// <summary>The words of the combat bark toasts: a line in quotes, and the tag a boss's taunt goes out under.</summary>
public static class CommanderBarkText
{
    /// <summary>The speaker tag of a speaker with no name to go by.</summary>
    private const string NamelessSpeaker = "COMMANDER";

    /// <summary><paramref name="line"/> as a toast shows it, in quotes.</summary>
    public static string Quoted(string line) => $"\"{line}\"";

    /// <summary>
    /// The tag a boss's taunt goes out under: its <paramref name="displayName"/> in capitals, or, when it has none, a tag
    /// made from its id <paramref name="bossId"/>.
    /// </summary>
    public static string BossSpeaker(string? displayName, string bossId) => !string.IsNullOrWhiteSpace(displayName)
        ? displayName.Trim().ToUpperInvariant()
        : FallbackSpeaker(bossId);

    private static string FallbackSpeaker(string rawId)
    {
        if (string.IsNullOrWhiteSpace(rawId))
        {
            return NamelessSpeaker;
        }

        string cleaned = rawId.Replace("commander_", string.Empty, StringComparison.OrdinalIgnoreCase)
            .Replace('_', ' ')
            .Trim();
        return cleaned.Length > 0 ? cleaned.ToUpperInvariant() : NamelessSpeaker;
    }
}
