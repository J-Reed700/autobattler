namespace AstralBreach.BalanceRunner.Simulation;

/// <summary>What a commander averaged over a whole gauntlet.</summary>
internal sealed record GauntletMetrics(
    double WinRatePercent,
    double AvgHpLeftPercent,
    double AvgPulses,
    double InjectedCardPlayRatePercent);
