using System.Collections.Immutable;
using System.Globalization;
using AstralBreach.BalanceRunner.Statistics;

namespace AstralBreach.BalanceRunner.Reports;

/// <summary>Prints each commander's average win rate per act, and overall, for every mode.</summary>
internal static class CommanderActSummaryPrinter
{
    public static void Print(TextWriter output, IReadOnlyList<EncounterRow> rows)
    {
        ImmutableArray<int> acts = CommanderActSummary.ActsOf(rows);
        if (acts.IsEmpty)
        {
            return;
        }

        output.WriteLine();
        output.WriteLine("## Commander × Act Summary (Avg Win%)");
        output.WriteLine();

        string actHeaders = string.Join(" | ", acts.Select(a => $"Act {a}"));
        string actAlignments = string.Join(" | ", acts.Select(_ => "---:"));
        output.WriteLine($"| Commander | Mode | {actHeaders} | Overall |");
        output.WriteLine($"| --- | --- | {actAlignments} | ---: |");

        foreach (CommanderActRow row in CommanderActSummary.Rows(rows, acts))
        {
            string cells = string.Join(" | ", row.ActWinPercents.Select(Percent));
            output.WriteLine($"| {row.CommanderId} | {row.ModeLabel} | {cells} | {Percent(row.OverallWinPercent)} |");
        }
    }

    private static string Percent(double? percent) =>
        percent is { } value ? string.Create(CultureInfo.InvariantCulture, $"{value:F1}%") : "N/A";
}
