using AstralBreach.BalanceRunner.Simulation;

namespace AstralBreach.BalanceRunner.Statistics;

/// <summary>One commander's averages over its drafted runs.</summary>
internal sealed record DraftCommanderAverages(string CommanderId, DraftAverages Averages);
