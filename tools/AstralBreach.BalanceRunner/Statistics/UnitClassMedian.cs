using AstralBreach.Domain.Primitives;

namespace AstralBreach.BalanceRunner.Statistics;

/// <summary>The median efficiency of the units of one class that deployed.</summary>
internal sealed record UnitClassMedian(UnitClass Class, double EfficiencyScore);
