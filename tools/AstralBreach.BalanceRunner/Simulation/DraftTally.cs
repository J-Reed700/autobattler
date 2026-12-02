using AstralBreach.BalanceRunner.Scenarios;

namespace AstralBreach.BalanceRunner.Simulation;

/// <summary>The running sums of a commander's drafted runs.</summary>
internal readonly record struct DraftTally(
    int Act1Clears,
    int Act2Clears,
    int FullClears,
    long FightsCleared,
    double HpRemainingPercent,
    long UnattributedDot,
    long FightsSimulated)
{
    /// <summary>The sums of <paramref name="runs"/>, added one after another in the order given.</summary>
    public static DraftTally Sum(IEnumerable<DraftTrialOutcome> runs)
    {
        ArgumentNullException.ThrowIfNull(runs);
        return runs.Aggregate(default(DraftTally), (total, run) => total.Plus(run));
    }

    /// <summary>This tally with one more run.</summary>
    public DraftTally Plus(DraftTrialOutcome run) =>
        new(
            Act1Clears + (run.FightsCleared >= DraftCampaign.FightsThroughAct(1) ? 1 : 0),
            Act2Clears + (run.FightsCleared >= DraftCampaign.FightsThroughAct(2) ? 1 : 0),
            FullClears + (run.FightsCleared >= DraftCampaign.Fights.Length ? 1 : 0),
            FightsCleared + run.FightsCleared,
            HpRemainingPercent + run.FinalHpPercent,
            UnattributedDot + run.TotalUnattributedDot,
            FightsSimulated + run.FightsSimulated);

    /// <summary>The averages over <paramref name="runs"/> runs; every run fights at least once, so a tally of no fights has no per-fight average.</summary>
    public DraftAverages AveragesOver(int runs)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(runs);
        if (FightsSimulated == 0)
        {
            throw new InvalidOperationException("No fight was simulated, so there is no per-fight average to take.");
        }

        return new(
            Act1ClearPercent: Act1Clears * 100.0 / runs,
            Act2ClearPercent: Act2Clears * 100.0 / runs,
            FullClearPercent: FullClears * 100.0 / runs,
            AvgFightsCleared: (double)FightsCleared / runs,
            AvgHpRemainingPercent: HpRemainingPercent / runs,
            AvgUnattributedDotPerFight: UnattributedDot / (double)FightsSimulated);
    }
}
