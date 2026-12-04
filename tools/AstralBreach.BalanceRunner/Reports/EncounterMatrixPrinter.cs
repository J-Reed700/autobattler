using System.Globalization;
using AstralBreach.BalanceRunner.Statistics;

namespace AstralBreach.BalanceRunner.Reports;

/// <summary>Prints the encounter matrix: one row per commander, mode and encounter.</summary>
internal static class EncounterMatrixPrinter
{
    public static void Print(TextWriter output, BalanceRunOptions options, TimeSpan elapsed, IReadOnlyList<EncounterRow> rows)
    {
        string actLabel = options.ActFilter.HasValue
            ? options.ActFilter.Value.ToString(CultureInfo.InvariantCulture)
            : "all";

        output.WriteLine(string.Create(
            CultureInfo.InvariantCulture,
            $"# Astral Breach Balance Report ({options.Trials} trials/cell, act {actLabel}, depth {options.Depth}, {elapsed.TotalSeconds:F2}s)"));
        output.WriteLine();
        output.WriteLine("| Commander | Mode | Act | Encounter | Tier | Win% | Avg HP Left | Avg Pulses | Status |");
        output.WriteLine("| --- | --- | ---: | --- | --- | ---: | ---: | ---: | --- |");

        foreach (EncounterRow row in rows)
        {
            string winPctText = string.Create(CultureInfo.InvariantCulture, $"{row.Averages.WinRatePercent:F1}%");
            string avgHpText = string.Create(CultureInfo.InvariantCulture, $"{row.Averages.AvgHpLeft:F1}");
            string avgPulsesText = string.Create(CultureInfo.InvariantCulture, $"{row.Averages.AvgPulses:F1}");
            EncounterCell cell = row.Cell;

            output.WriteLine(string.Create(
                CultureInfo.InvariantCulture,
                $"| {cell.CommanderId} | {cell.ModeLabel} | {cell.ActNumber} | {cell.EncounterId} | {cell.Tier} | {winPctText} | {avgHpText} | {avgPulsesText} | {row.Status} |"));
        }
    }
}
