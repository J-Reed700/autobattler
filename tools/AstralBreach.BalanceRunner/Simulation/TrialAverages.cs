namespace AstralBreach.BalanceRunner.Simulation;

/// <summary>What an encounter's trials averaged: how often they were won and how they ended.</summary>
internal sealed record TrialAverages(
    double WinRatePercent,
    double AvgHpLeft,
    double AvgHpLeftPercent,
    double AvgPulses,
    double AvgUnattributedDot);
