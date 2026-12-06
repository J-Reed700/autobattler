namespace AstralBreach.Domain.Meta;

/// <summary>Lifetime career aggregates for a single commander across all completed expeditions.</summary>
public sealed record CommanderRecord(
    int Runs,
    int Victories,
    int? HighestDepthCleared,
    int BestScore,
    int TotalBattlesWon,
    int TotalElitesDefeated)
{
    /// <summary>Creates a commander's initial lifetime record from its first recorded run and score.</summary>
    public static CommanderRecord FromFirstRun(RunHistoryEntry entry, int score)
    {
        ArgumentNullException.ThrowIfNull(entry);
        return new CommanderRecord(
            Runs: 1,
            Victories: entry.Outcome.Victory ? 1 : 0,
            HighestDepthCleared: entry.Outcome.Victory ? entry.Identity.BreachDepth : null,
            BestScore: score,
            TotalBattlesWon: entry.Outcome.BattlesWon,
            TotalElitesDefeated: entry.Outcome.ElitesDefeated);
    }

    /// <summary>Returns this record updated with <paramref name="entry"/> and its evaluated <paramref name="score"/>.</summary>
    public CommanderRecord WithRun(RunHistoryEntry entry, int score)
    {
        ArgumentNullException.ThrowIfNull(entry);
        int? nextDepth = HighestDepthCleared;
        if (entry.Outcome.Victory)
        {
            nextDepth = nextDepth.HasValue ? Math.Max(nextDepth.Value, entry.Identity.BreachDepth) : entry.Identity.BreachDepth;
        }

        return new CommanderRecord(
            Runs: Runs + 1,
            Victories: Victories + (entry.Outcome.Victory ? 1 : 0),
            HighestDepthCleared: nextDepth,
            BestScore: Math.Max(BestScore, score),
            TotalBattlesWon: TotalBattlesWon + entry.Outcome.BattlesWon,
            TotalElitesDefeated: TotalElitesDefeated + entry.Outcome.ElitesDefeated);
    }
}
