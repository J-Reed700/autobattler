namespace AstralBreach.BalanceRunner.Simulation;

/// <summary>The running sums of a gauntlet's battles, with how many of them played the card under test.</summary>
internal readonly record struct GauntletTally(int Wins, double HpLeftPercent, long Pulses, int BattlesPlayingCard)
{
    /// <summary>The tally of one battle, which did or did not play the card under test.</summary>
    public static GauntletTally Of(BattleTrialOutcome battle, bool playedCard) =>
        new(battle.Won ? 1 : 0, battle.HpLeftPercent, battle.Pulses, playedCard ? 1 : 0);

    /// <summary>The sums of <paramref name="battles"/>, added one after another in the order given.</summary>
    public static GauntletTally Sum(IEnumerable<GauntletTally> battles)
    {
        ArgumentNullException.ThrowIfNull(battles);
        return battles.Aggregate(default(GauntletTally), (total, battle) => total.Plus(battle));
    }

    /// <summary>This tally with the sums of another one.</summary>
    public GauntletTally Plus(GauntletTally other) =>
        new(
            Wins + other.Wins,
            HpLeftPercent + other.HpLeftPercent,
            Pulses + other.Pulses,
            BattlesPlayingCard + other.BattlesPlayingCard);

    /// <summary>The averages over <paramref name="battles"/> battles.</summary>
    public GauntletMetrics MetricsOver(int battles)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(battles);
        return new(
            WinRatePercent: (Wins * 100.0) / battles,
            AvgHpLeftPercent: HpLeftPercent / battles,
            AvgPulses: (double)Pulses / battles,
            InjectedCardPlayRatePercent: (BattlesPlayingCard * 100.0) / battles);
    }
}
