namespace AstralBreach.Domain.Meta;

/// <summary>Lifetime personal best milestones that survive even after the setting run ages out of retained windows.</summary>
public sealed record CareerRecords(
    CareerMilestone? HighestScore,
    CareerMilestone? DeepestVictory,
    CareerMilestone? MostElites,
    CareerMilestone? CleanestVictory,
    CareerMilestone? LeanestVictory,
    CareerMilestone? BiggestRelicHoard,
    CareerMilestone? HighestSalvage)
{
    public static CareerRecords Empty { get; } = new(null, null, null, null, null, null, null);

    /// <summary>Every milestone slot in display order, including those not yet set.</summary>
    public IReadOnlyList<CareerMilestone?> AllMilestones =>
    [
        HighestScore,
        DeepestVictory,
        MostElites,
        CleanestVictory,
        LeanestVictory,
        BiggestRelicHoard,
        HighestSalvage
    ];

    /// <summary>Returns updated lifetime milestones after recording <paramref name="entry"/>.</summary>
    public CareerRecords WithRun(RunHistoryEntry entry)
    {
        ArgumentNullException.ThrowIfNull(entry);
        bool won = entry.Outcome.Victory;
        int score = entry.Score.TotalScore;
        int hullPercent = RunScoreCalculator.HullIntegrityPercent(entry.Performance);

        return new CareerRecords(
            HighestScore: PickHigher(HighestScore, score, entry, qualify: true),
            DeepestVictory: PickHigher(DeepestVictory, entry.Identity.BreachDepth, entry, qualify: won),
            MostElites: PickHigher(MostElites, entry.Outcome.ElitesDefeated, entry, qualify: entry.Outcome.ElitesDefeated > 0),
            CleanestVictory: PickHigher(CleanestVictory, hullPercent, entry, qualify: won),
            LeanestVictory: PickLower(LeanestVictory, entry.Performance.DeckSize, entry, qualify: won),
            BiggestRelicHoard: PickHigher(BiggestRelicHoard, entry.Build.RelicIds.Count, entry, qualify: entry.Build.RelicIds.Count > 0),
            HighestSalvage: PickHigher(HighestSalvage, entry.Performance.FinalSalvage, entry, qualify: entry.Performance.FinalSalvage > 0));
    }

    private static CareerMilestone? PickHigher(CareerMilestone? current, int value, RunHistoryEntry entry, bool qualify)
    {
        if (!qualify)
        {
            return current;
        }

        if (current is null || value > current.Value || (value == current.Value && entry.Score.TotalScore > current.Score))
        {
            return ToMilestone(value, entry);
        }

        return current;
    }

    private static CareerMilestone? PickLower(CareerMilestone? current, int value, RunHistoryEntry entry, bool qualify)
    {
        if (!qualify)
        {
            return current;
        }

        if (current is null || value < current.Value || (value == current.Value && entry.Score.TotalScore > current.Score))
        {
            return ToMilestone(value, entry);
        }

        return current;
    }

    private static CareerMilestone ToMilestone(int value, RunHistoryEntry entry) => new(
        value,
        entry.Identity.RunId,
        entry.Identity.CommanderId,
        entry.Identity.BreachDepth,
        entry.Score.TotalScore);
}
