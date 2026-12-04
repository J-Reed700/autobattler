using System.Globalization;
using AstralBreach.BalanceRunner.Scenarios;
using AstralBreach.BalanceRunner.Simulation;
using AstralBreach.BalanceRunner.Statistics;

namespace AstralBreach.BalanceRunner.Reports;

/// <summary>Prints the draft campaign report: how far each commander's drafted runs got.</summary>
internal static class DraftSummaryPrinter
{
    public static void Print(TextWriter output, string modeLabel, int trials, TimeSpan elapsed, IReadOnlyList<DraftSummaryRow> rows)
    {
        int fights = DraftCampaign.Fights.Length;

        output.WriteLine();
        output.WriteLine(string.Create(
            CultureInfo.InvariantCulture,
            $"# Monte Carlo Drafted-Deck Run Simulation ({modeLabel}, {trials} runs/commander, {fights}-fight campaign, {elapsed.TotalSeconds:F2}s)"));
        output.WriteLine();
        output.WriteLine($"| Commander | Act 1 Clear% | Act 2 Clear% | Full 3-Act Clear% | Avg Fights / {fights} | Avg HP% Remaining | Avg Unattributed DoT/Fight | Parity Status |");
        output.WriteLine("| --- | ---: | ---: | ---: | ---: | ---: | ---: | --- |");

        foreach (DraftSummaryRow row in rows)
        {
            DraftAverages r = row.Averages;
            output.WriteLine(string.Create(
                CultureInfo.InvariantCulture,
                $"| {row.CommanderId} | {r.Act1ClearPercent:F1}% | {r.Act2ClearPercent:F1}% | {r.FullClearPercent:F1}% | {r.AvgFightsCleared:F2} | {r.AvgHpRemainingPercent:F1}% | {r.AvgUnattributedDotPerFight:F1} | {row.ParityStatus} |"));
        }
    }
}
