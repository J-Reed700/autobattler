using AstralBreach.Application.Snapshots.Telemetry;
using AstralBreach.Domain.Battle.Telemetry;

namespace AstralBreach.Application.Services;

/// <summary>Projects a Domain <see cref="BattleTelemetrySummary"/> into its immutable Application snapshot.</summary>
internal static class BattleTelemetryMapper
{
    public static BattleTelemetrySnapshot Map(BattleTelemetrySummary summary)
    {
        ArgumentNullException.ThrowIfNull(summary);
        return new BattleTelemetrySnapshot(
            Units: [.. summary.Units.Select(MapUnit)],
            Pulses: [.. summary.Pulses.Select(static p => new PulseTelemetrySnapshot(
                p.PulseNumber, p.PlayerEffectiveDamage, p.EnemyEffectiveDamage, p.PlayerCausalImpact))],
            TurningPoint: summary.TurningPoint is { } tp
                ? new TurningPointSnapshot(tp.Kind, tp.PulseNumber, tp.Tick, tp.ActorName, tp.TargetName, tp.Magnitude)
                : null,
            PlayerTotals: new TeamTelemetrySnapshot(
                summary.PlayerTotals.EffectiveDamage,
                summary.PlayerTotals.OverkillDamage,
                summary.PlayerTotals.CausalImpact,
                summary.PlayerTotals.DamageMitigated));
    }

    private static UnitTelemetrySnapshot MapUnit(UnitTelemetrySummary u) =>
        new(
            new UnitTelemetryIdentitySnapshot(u.Identity.Id, u.Identity.Name, u.Identity.Faction),
            new UnitDamageSnapshot(u.Damage.EffectiveDamage, u.Damage.OverkillDamage, u.Damage.AttackDamage, u.Damage.AbilityDamage, u.Damage.StatusDamage, u.Damage.CritBonusDamage, u.Damage.Kills),
            new UnitCausalSnapshot(u.Causal.OverloadDamageEnabled, u.Causal.ShieldMitigationEnabled, u.Causal.BlightHealingDenied, u.Causal.PeelDamageAbsorbed, u.Causal.FreezesTriggered, u.Causal.FreezeValue, u.Causal.TotalEnabled),
            new UnitDefenseSnapshot(u.Defense.ArmorMitigated, u.Defense.ShieldAbsorbed, u.Defense.TotalMitigated, u.Defense.EffectiveHealingDone, u.Defense.OverhealDone, u.Defense.ShieldGranted, u.Defense.TotalSustain),
            u.TankedScore,
            u.Award);
}
