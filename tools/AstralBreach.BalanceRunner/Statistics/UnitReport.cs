using System.Collections.Immutable;

namespace AstralBreach.BalanceRunner.Statistics;

/// <summary>The unit report as it prints: the median of each class, and every unit with its verdict, most efficient first.</summary>
internal sealed record UnitReport(ImmutableArray<UnitClassMedian> ClassMedians, ImmutableArray<UnitVerdictRow> Units);
