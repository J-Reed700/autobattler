using AstralBreach.BalanceRunner.Simulation;

namespace AstralBreach.BalanceRunner.Statistics;

/// <summary>One commander's results over its drafted runs, and how they compare with the other commanders'.</summary>
internal sealed record DraftSummaryRow(string CommanderId, DraftAverages Averages, string ParityStatus);
