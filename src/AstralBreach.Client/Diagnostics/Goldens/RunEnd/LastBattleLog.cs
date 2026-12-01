namespace AstralBreach.Client.Diagnostics.Goldens.RunEnd;

/// <summary>
/// The battle screen's part in a run-end golden: the log of the run's last battle, whose killing blow and latest blows
/// to the commander GameApp hands the run-end screen with the finished run. A made state can keep another battle's log
/// in its place.
/// </summary>
internal sealed class LastBattleLog
{
    public LastBattleLog(string? killingBlowSummary, IReadOnlyList<string> commanderBlows)
    {
        Keep(killingBlowSummary, commanderBlows);
    }

    /// <summary>The blow that killed the commander, or null when the log recorded none.</summary>
    public string? KillingBlowSummary { get; private set; }

    /// <summary>The latest blows to the commander, oldest first.</summary>
    public IReadOnlyList<string> CommanderBlows { get; private set; } = [];

    /// <summary>Keeps the log of another battle in place of this one.</summary>
    public void Keep(string? killingBlowSummary, IReadOnlyList<string> commanderBlows)
    {
        ArgumentNullException.ThrowIfNull(commanderBlows);
        KillingBlowSummary = killingBlowSummary;
        CommanderBlows = commanderBlows;
    }
}
