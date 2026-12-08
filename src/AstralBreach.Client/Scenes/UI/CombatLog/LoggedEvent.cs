namespace AstralBreach.Client.Scenes.UI.CombatLog;

/// <summary>What the log makes of one battle event: the line it adds, if any, and what else the event tells it.</summary>
/// <param name="Entry">The line the log adds, or null when the event isn't worth one.</param>
/// <param name="CommanderSummary">A plain sentence for the recent commander events, when the event hurt the commander.</param>
/// <param name="KillingBlow">The event's claim to have killed the commander, if it makes one.</param>
/// <param name="Sighting">A unit the event brings onto the field, which later lines name.</param>
internal sealed record LoggedEvent(CombatLogEntry? Entry, string? CommanderSummary, KillingBlow? KillingBlow, UnitSighting? Sighting)
{
    /// <summary>An event the log shows nothing for.</summary>
    public static LoggedEvent Nothing { get; } = new(null, null, null, null);

    /// <summary>An event the log shows as <paramref name="bbLine"/> under <paramref name="category"/> and remembers nothing else of.</summary>
    public static LoggedEvent Line(string bbLine, bool isCommanderFocus, CombatLogCategory category) =>
        new(new CombatLogEntry(bbLine, isCommanderFocus, category), null, null, null);
}
