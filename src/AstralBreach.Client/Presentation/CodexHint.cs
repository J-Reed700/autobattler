using AstralBreach.Client.Presentation.Glossary;

namespace AstralBreach.Client.Presentation;

/// <summary>The line of a tooltip that tells the player a click opens the Codex.</summary>
public static class CodexHint
{
    private const string Click = "Click to open Codex";

    /// <summary>The tooltip of a badge that opens <paramref name="entry"/> in the Codex, naming the entry.</summary>
    public static string ForEntry(GlossaryEntry entry)
    {
        ArgumentNullException.ThrowIfNull(entry);
        return $"{entry.Title} — {Click}";
    }

    /// <summary>The tooltip of a pill that opens the Codex: <paramref name="reading"/>, then the hint.</summary>
    public static string AfterReading(string reading) => $"{reading}\n\n{Click}";

    /// <summary>The tooltip of a trait's row, which opens the Codex: its active bonus when it has one, then the hint.</summary>
    public static string ForTrait(string? activeBonusSummary) =>
        string.IsNullOrWhiteSpace(activeBonusSummary) ? Click : AfterReading(activeBonusSummary);
}
