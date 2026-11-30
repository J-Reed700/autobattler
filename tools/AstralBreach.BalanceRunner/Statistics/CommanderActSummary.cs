using System.Collections.Immutable;

namespace AstralBreach.BalanceRunner.Statistics;

/// <summary>Averages each commander's win rate per act and over all its encounters.</summary>
internal static class CommanderActSummary
{
    /// <summary>The acts the rows name, lowest first.</summary>
    public static ImmutableArray<int> ActsOf(IEnumerable<EncounterRow> rows)
    {
        ArgumentNullException.ThrowIfNull(rows);
        return [.. rows.Select(r => r.Cell.ActNumber).Distinct().Order()];
    }

    /// <summary>A row per commander and mode, in the order the rows first name them, with a win rate for each of <paramref name="acts"/>.</summary>
    public static ImmutableArray<CommanderActRow> Rows(IEnumerable<EncounterRow> rows, ImmutableArray<int> acts)
    {
        ArgumentNullException.ThrowIfNull(rows);

        return
        [
            .. rows.GroupBy(r => (r.Cell.CommanderId, r.Cell.ModeLabel)).Select(group =>
                new CommanderActRow(
                    group.Key.CommanderId,
                    group.Key.ModeLabel,
                    [.. acts.Select(act => ActWinPercent(group, act))],
                    WinRate.MeanPercent(group)))
        ];
    }

    private static double? ActWinPercent(IEnumerable<EncounterRow> commanderRows, int act)
    {
        List<EncounterRow> actRows = commanderRows.Where(r => r.Cell.ActNumber == act).ToList();
        return actRows.Count > 0 ? WinRate.MeanPercent(actRows) : null;
    }
}
