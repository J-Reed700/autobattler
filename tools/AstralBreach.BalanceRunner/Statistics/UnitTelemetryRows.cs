using AstralBreach.BalanceRunner.Simulation;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.BalanceRunner.Statistics;

/// <summary>Turns the telemetry summed for each unit into the rows of the unit report.</summary>
internal static class UnitTelemetryRows
{
    /// <summary>One row per unit in <paramref name="units"/>, in its order; a unit that never deployed gets an all-zero row.</summary>
    public static List<UnitTelemetryRow> Build(IReadOnlyDictionary<UnitDefId, UnitIdentity> units, UnitTelemetryLedger ledger) =>
        [.. units.Select(unit => RowFor(unit.Value, ledger.Find(unit.Key)))];

    private static UnitTelemetryRow RowFor(UnitIdentity unit, UnitBattleTelemetry? telemetry)
    {
        if (telemetry is null || telemetry.Deployments == 0)
        {
            return new UnitTelemetryRow(unit, Deploys: 0, new UnitDeployAverages(0.0, 0.0, 0.0, 0.0, 0.0, 0.0), EfficiencyScore: 0.0);
        }

        int deploys = telemetry.Deployments;
        double avgDamage = telemetry.TotalDamageDealt / (double)deploys;
        double avgShieldHeal = (telemetry.TotalShieldGranted + telemetry.TotalHealApplied) / (double)deploys;
        int statusStacks = telemetry.TotalBlightApplied + telemetry.TotalStasisApplied + telemetry.TotalRiftBleedApplied + telemetry.TotalBurnApplied;
        double avgStatusStacks = statusStacks / (double)deploys;

        var averages = new UnitDeployAverages(
            AvgDamage: avgDamage,
            DamagePerEnergy: UnitEfficiency.PerEnergy(avgDamage, unit.Cost),
            AvgShieldHeal: avgShieldHeal,
            AvgStatusStacks: avgStatusStacks,
            AvgKills: telemetry.TotalKills / (double)deploys,
            SurvivalPercent: Math.Max(0.0, (deploys - telemetry.Deaths) * 100.0 / deploys));

        double efficiency = UnitEfficiency.Score(avgDamage, avgShieldHeal, avgStatusStacks, unit.Cost);
        return new UnitTelemetryRow(unit, deploys, averages, efficiency);
    }
}
