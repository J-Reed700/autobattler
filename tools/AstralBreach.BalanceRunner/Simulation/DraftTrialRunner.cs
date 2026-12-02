namespace AstralBreach.BalanceRunner.Simulation;

/// <summary>Plays one commander's drafted run once per seed and averages them.</summary>
internal sealed class DraftTrialRunner(DraftRunSimulator simulator)
{
    /// <summary>The averages over the runs of <paramref name="conditions"/>, summed in seed order.</summary>
    public DraftAverages Run(DraftEntrant entrant, TrialConditions conditions)
    {
        ArgumentNullException.ThrowIfNull(conditions);

        var runs = ParallelTrials.Run(conditions.Trials, seed => simulator.Simulate(entrant, conditions, seed));
        return DraftTally.Sum(runs).AveragesOver(conditions.Trials);
    }
}
