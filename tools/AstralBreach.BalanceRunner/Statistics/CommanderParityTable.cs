using System.Collections.Immutable;

namespace AstralBreach.BalanceRunner.Statistics;

/// <summary>Averages each commander's encounter rows and judges them against the median commander of the same mode.</summary>
internal static class CommanderParityTable
{
    /// <summary>A row per commander and mode, modes and commanders in the order the rows first name them.</summary>
    public static ImmutableArray<CommanderParityRow> Build(IEnumerable<EncounterRow> rows)
    {
        ArgumentNullException.ThrowIfNull(rows);
        return [.. rows.GroupBy(r => r.Cell.ModeLabel).SelectMany(mode => ForMode(mode.Key, mode))];
    }

    private static IEnumerable<CommanderParityRow> ForMode(string modeLabel, IEnumerable<EncounterRow> modeRows)
    {
        var commanders = modeRows
            .GroupBy(r => r.Cell.CommanderId)
            .Select(g => new
            {
                CommanderId = g.Key,
                WinPct = WinRate.MeanPercent(g),
                HpLeftPct = g.Average(r => r.Averages.AvgHpLeftPercent),
                AvgPulses = g.Average(r => r.Averages.AvgPulses),
                AvgDot = g.Average(r => r.Averages.AvgUnattributedDot)
            })
            .ToList();

        ImmutableArray<string> statuses = PeerParity.Statuses([.. commanders.Select(c => new PeerResult(c.WinPct, c.HpLeftPct))]);

        return commanders.Select((c, i) =>
            new CommanderParityRow(c.CommanderId, modeLabel, c.WinPct, c.HpLeftPct, c.AvgPulses, c.AvgDot, statuses[i]));
    }
}
