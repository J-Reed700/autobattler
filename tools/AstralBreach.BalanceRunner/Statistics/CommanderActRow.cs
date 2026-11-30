using System.Collections.Immutable;

namespace AstralBreach.BalanceRunner.Statistics;

/// <summary>One commander's mean win rate in one mode, per act and overall; an act the commander never fought has none.</summary>
internal sealed record CommanderActRow(string CommanderId, string ModeLabel, ImmutableArray<double?> ActWinPercents, double OverallWinPercent);
