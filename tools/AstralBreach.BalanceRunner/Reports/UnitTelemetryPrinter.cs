using System.Globalization;
using AstralBreach.BalanceRunner.Statistics;

namespace AstralBreach.BalanceRunner.Reports;

/// <summary>Prints the unit report: every unit's averages and efficiency, with the outliers of its class flagged.</summary>
internal static class UnitTelemetryPrinter
{
    public static void Print(TextWriter output, string modeLabel, int trials, TimeSpan elapsed, UnitReport report)
    {
        output.WriteLine();
        output.WriteLine(string.Create(
            CultureInfo.InvariantCulture,
            $"# Unit Combat Telemetry & OP Outlier Detector ({modeLabel}, {trials} trials/cell, {elapsed.TotalSeconds:F2}s)"));
        output.WriteLine();
        output.WriteLine("Peer Median EfficiencyScore by UnitClass: " + string.Join(
            ", ",
            report.ClassMedians.Select(m => string.Create(CultureInfo.InvariantCulture, $"{m.Class}={m.EfficiencyScore:F2}"))));
        output.WriteLine();
        output.WriteLine("| UnitDefId | Faction | Class | Cost | Deploys | AvgDmg/Dep | Dmg/E | AvgShd+Heal/Dep | AvgStatus/Dep | AvgKills/Dep | Survival% | EffScore | Status |");
        output.WriteLine("| --- | --- | --- | ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: | --- |");

        foreach (UnitVerdictRow verdict in report.Units)
        {
            UnitTelemetryRow row = verdict.Row;
            UnitIdentity unit = row.Unit;
            UnitDeployAverages avg = row.Averages;

            output.WriteLine(string.Create(
                CultureInfo.InvariantCulture,
                $"| {unit.UnitDefId} | {unit.Faction} | {unit.Class} | {unit.Cost} | {row.Deploys} | {avg.AvgDamage:F1} | {avg.DamagePerEnergy:F1} | {avg.AvgShieldHeal:F1} | {avg.AvgStatusStacks:F2} | {avg.AvgKills:F2} | {avg.SurvivalPercent:F1}% | {row.EfficiencyScore:F2} | {verdict.Flag} |"));
        }
    }
}
