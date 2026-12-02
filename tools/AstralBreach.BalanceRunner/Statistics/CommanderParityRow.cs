namespace AstralBreach.BalanceRunner.Statistics;

/// <summary>One commander's averages over every encounter of a mode, and how they compare with the other commanders'.</summary>
internal sealed record CommanderParityRow(
    string CommanderId,
    string ModeLabel,
    double WinPercent,
    double HpLeftPercent,
    double AvgPulses,
    double AvgUnattributedDot,
    string Status);
