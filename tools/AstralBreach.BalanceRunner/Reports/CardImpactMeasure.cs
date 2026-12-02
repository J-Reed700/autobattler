namespace AstralBreach.BalanceRunner.Reports;

/// <summary>What the extra copies of a card changed in the gauntlet, against the same commander without them.</summary>
internal sealed record CardImpactMeasure(
    double PlayRatePercent,
    double WinDelta,
    double HpPercentDelta,
    double PulsesDelta,
    double ImpactScore);
