using System.Collections.Immutable;

namespace AstralBreach.BalanceRunner.Statistics;

/// <summary>Judges each unit against the median of its class.</summary>
internal static class UnitOutliers
{
    /// <summary>The report on <paramref name="rows"/>; only a unit that deployed counts towards its class median or is judged by it.</summary>
    public static UnitReport Judge(IReadOnlyList<UnitTelemetryRow> rows)
    {
        ArgumentNullException.ThrowIfNull(rows);
        ImmutableArray<UnitClassMedian> medians =
        [
            .. rows
                .Where(r => r.Deploys > 0)
                .GroupBy(r => r.Unit.Class)
                .Select(g => new UnitClassMedian(g.Key, Median.Of(g.Select(r => r.EfficiencyScore))))
                .OrderBy(m => m.Class)
        ];

        ImmutableArray<UnitVerdictRow> units =
        [
            .. rows
                .OrderByDescending(r => r.EfficiencyScore)
                .ThenBy(r => r.Unit.UnitDefId, StringComparer.Ordinal)
                .Select(r => new UnitVerdictRow(r, UnitEfficiency.Flag(r.EfficiencyScore, ClassMedianOf(medians, r))))
        ];

        return new UnitReport(medians, units);
    }

    /// <summary>The median of the unit's class, or null for a unit that never deployed, which has no basis for comparison.</summary>
    private static double? ClassMedianOf(ImmutableArray<UnitClassMedian> medians, UnitTelemetryRow row) =>
        row.Deploys > 0 ? medians.Single(m => m.Class == row.Unit.Class).EfficiencyScore : null;
}
