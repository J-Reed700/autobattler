namespace AstralBreach.BalanceRunner.Simulation;

/// <summary>The running sums of an encounter's trials.</summary>
internal readonly record struct EncounterTally(int Wins, long HpLeft, double HpLeftPercent, long Pulses, long UnattributedDot)
{
    /// <summary>The tally of one trial, which is all a trial keeps once it has been fought.</summary>
    public static EncounterTally Of(BattleTrialOutcome trial) =>
        new(
            trial.Won ? 1 : 0,
            trial.HpLeft,
            trial.HpLeftPercent,
            trial.Pulses,
            trial.Telemetry.UnattributedStatusDamage);

    /// <summary>The sums of <paramref name="trials"/>, added one after another in the order given.</summary>
    public static EncounterTally Sum(IEnumerable<EncounterTally> trials)
    {
        ArgumentNullException.ThrowIfNull(trials);
        return trials.Aggregate(default(EncounterTally), (total, trial) => total.Plus(trial));
    }

    /// <summary>This tally with the sums of another one.</summary>
    public EncounterTally Plus(EncounterTally other) =>
        new(
            Wins + other.Wins,
            HpLeft + other.HpLeft,
            HpLeftPercent + other.HpLeftPercent,
            Pulses + other.Pulses,
            UnattributedDot + other.UnattributedDot);

    /// <summary>The averages over <paramref name="trials"/> trials.</summary>
    public TrialAverages AveragesOver(int trials)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(trials);
        return new(
            WinRatePercent: (Wins * 100.0) / trials,
            AvgHpLeft: (double)HpLeft / trials,
            AvgHpLeftPercent: HpLeftPercent / trials,
            AvgPulses: (double)Pulses / trials,
            AvgUnattributedDot: (double)UnattributedDot / trials);
    }
}
