using System.Globalization;
using AstralBreach.BalanceRunner.Statistics;

namespace AstralBreach.BalanceRunner.Reports;

/// <summary>Prints how far each commander's results sit from the median commander of the same mode.</summary>
internal static class CommanderParityPrinter
{
    public static void Print(TextWriter output, IReadOnlyList<EncounterRow> rows)
    {
        if (rows.Count == 0)
        {
            return;
        }

        output.WriteLine();
        output.WriteLine("## Commander Parity Diagnostic");
        output.WriteLine();
        output.WriteLine("| Commander | Mode | Win% | Avg HP Left% | Avg Pulses | Unattributed Status DoT/Battle | Parity Status |");
        output.WriteLine("| --- | --- | ---: | ---: | ---: | ---: | --- |");

        foreach (CommanderParityRow row in CommanderParityTable.Build(rows))
        {
            output.WriteLine(string.Create(
                CultureInfo.InvariantCulture,
                $"| {row.CommanderId} | {row.ModeLabel} | {row.WinPercent:F1}% | {row.HpLeftPercent:F1}% | {row.AvgPulses:F2} | {row.AvgUnattributedDot:F1} | {row.Status} |"));
        }
    }
}
