using AstralBreach.Client.Presentation.Glossary;

namespace AstralBreach.Client.Presentation;

/// <summary>The line of a tooltip that tells the player a click opens the Codex.</summary>
public static class CodexHint
{
    private const string Click = "Click to open Codex";

    /// <summary>The tooltip of a badge that opens <paramref name="entry"/> in the Codex, naming the entry when there is one.</summary>
    public static string ForEntry(GlossaryEntry? entry) => entry is not null ? $"{entry.Title} — {Click}" : Click;

    /// <summary>The tooltip of a pill that opens the Codex: <paramref name="reading"/>, then the hint.</summary>
    public static string AfterReading(string reading) => $"{reading}\n\n{Click}.";

    /// <summary>The tooltip of a trait's row, which opens the Codex: its active bonus when it has one, then the hint.</summary>
    public static string ForTrait(string? activeBonusSummary)
    {
        const string hint = "Click to open Trait & Keyword Codex";
        return string.IsNullOrWhiteSpace(activeBonusSummary) ? hint : $"{activeBonusSummary}\n\n{hint}";
    }
}
