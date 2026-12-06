namespace AstralBreach.Domain.Meta;

/// <summary>Lifetime career aggregates for one combat mode across all expeditions played in it.</summary>
public sealed record ModeRecord(
    int Runs,
    int Victories,
    int? HighestDepthCleared,
    int BestScore)
{
    /// <summary>Creates a mode's initial lifetime record from its first recorded run.</summary>
    public static ModeRecord FromFirstRun(RunHistoryEntry entry)
    {
        ArgumentNullException.ThrowIfNull(entry);
        return new ModeRecord(
            Runs: 1,
            Victories: entry.Outcome.Victory ? 1 : 0,
            HighestDepthCleared: entry.Outcome.Victory ? entry.Identity.BreachDepth : null,
            BestScore: entry.Score.TotalScore);
    }

    /// <summary>Returns this record updated with <paramref name="entry"/>.</summary>
    public ModeRecord WithRun(RunHistoryEntry entry)
    {
        ArgumentNullException.ThrowIfNull(entry);
        int? nextDepth = HighestDepthCleared;
        if (entry.Outcome.Victory)
        {
            nextDepth = nextDepth.HasValue ? Math.Max(nextDepth.Value, entry.Identity.BreachDepth) : entry.Identity.BreachDepth;
        }

        return new ModeRecord(
            Runs: Runs + 1,
            Victories: Victories + (entry.Outcome.Victory ? 1 : 0),
            HighestDepthCleared: nextDepth,
            BestScore: Math.Max(BestScore, entry.Score.TotalScore));
    }
}
