using System.Globalization;
using AstralBreach.Application.Snapshots.Telemetry;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Client.Presentation;

/// <summary>Player-facing labels, captions, headlines, and tooltips for the Astral Recount causal telemetry panel.</summary>
internal static class RecountText
{
    public const string DrawerTitle = "ASTRAL RECOUNT  ·  CAUSAL TELEMETRY [TAB]";
    public const string CloseLabel = "X";
    public const string DebriefHeading = "BATTLE DEBRIEF · CAUSAL RECOUNT";
    public const string EmptyActivity = "No recorded activity for this category yet.";

    public static string ToggleLabel(bool expanded) => expanded ? "HIDE RECOUNT" : "FULL RECOUNT";

    public static string PulseAxisLabel(int pulseNumber) =>
        string.Create(CultureInfo.InvariantCulture, $"P{pulseNumber}");

    public static string MetricTabLabel(RecountMetric metric) => metric switch
    {
        RecountMetric.Damage => "DMG",
        RecountMetric.Causal => "CAUSAL",
        RecountMetric.Tanked => "TANK",
        RecountMetric.Healing => "HEAL",
        _ => throw new ArgumentOutOfRangeException(nameof(metric), metric, "Unhandled recount metric.")
    };

    public static string FactionTabLabel(Faction faction) => faction switch
    {
        Faction.Player => "ALLIES",
        Faction.Enemy => "FOES",
        _ => throw new ArgumentOutOfRangeException(nameof(faction), faction, "Unhandled faction.")
    };

    public static string AwardLabel(UnitAwardKind award) => award switch
    {
        UnitAwardKind.Mvp => "MVP",
        UnitAwardKind.TopEnabler => "ENABLER",
        UnitAwardKind.IronWall => "IRON WALL",
        UnitAwardKind.ClutchFinisher => "FINISHER",
        _ => throw new ArgumentOutOfRangeException(nameof(award), award, "Unhandled unit award kind.")
    };

    public static string AwardBadgeBracketed(string badgeLabel) =>
        string.Create(CultureInfo.InvariantCulture, $"[{badgeLabel}]");

    public static string MvpHeadline(UnitTelemetrySnapshot mvp) =>
        string.Create(CultureInfo.InvariantCulture, $"MVP · {mvp.Identity.Name}  ({mvp.Damage.EffectiveDamage} DMG · +{mvp.Causal.TotalEnabled} CAUSAL)");

    public static string EnablerHeadline(UnitTelemetrySnapshot enabler) =>
        string.Create(CultureInfo.InvariantCulture, $"ENABLER · {enabler.Identity.Name}  (+{enabler.Causal.TotalEnabled} CAUSAL)");

    public static string TotalsLine(TeamTelemetrySnapshot totals) =>
        string.Create(
            CultureInfo.InvariantCulture,
            $"EFF DMG {totals.EffectiveDamage}  ·  OVERKILL {totals.OverkillDamage}  ·  CAUSAL +{totals.CausalImpact}  ·  MITIGATED {totals.DamageMitigated}");

    public static string TurningPoint(TurningPointSnapshot tp)
    {
        ArgumentNullException.ThrowIfNull(tp);
        string stamp = string.Create(CultureInfo.InvariantCulture, $"P{tp.PulseNumber} · {(double)tp.Tick / BattleTempo.TicksPerSecond:0.0}s");
        return tp.Kind switch
        {
            TurningPointKind.KillingBlow => string.Create(CultureInfo.InvariantCulture, $"{stamp} — {tp.ActorName} finished {tp.TargetName} ({tp.Magnitude})"),
            TurningPointKind.BossPhaseBreak => string.Create(CultureInfo.InvariantCulture, $"{stamp} — Broke {tp.TargetName} Phase {tp.Magnitude}"),
            TurningPointKind.OverloadBurst => string.Create(CultureInfo.InvariantCulture, $"{stamp} — {tp.ActorName}'s Overload enabled +{tp.Magnitude} burst"),
            TurningPointKind.BulwarkPeel => string.Create(CultureInfo.InvariantCulture, $"{stamp} — {tp.ActorName} peeled {tp.Magnitude} damage for Commander"),
            TurningPointKind.FreezeSwing => string.Create(CultureInfo.InvariantCulture, $"{stamp} — {tp.ActorName} froze {tp.TargetName}"),
            _ => throw new ArgumentOutOfRangeException(nameof(tp), tp.Kind, "Unhandled turning point kind.")
        };
    }

    public static string RowCaption(UnitTelemetrySnapshot u, RecountMetric metric) => metric switch
    {
        RecountMetric.Damage => u.Damage.OverkillDamage > 0
            ? string.Create(CultureInfo.InvariantCulture, $"{u.Damage.EffectiveDamage} (+{u.Damage.OverkillDamage} OK)")
            : string.Create(CultureInfo.InvariantCulture, $"{u.Damage.EffectiveDamage}"),
        RecountMetric.Causal => string.Create(CultureInfo.InvariantCulture, $"+{u.Causal.TotalEnabled}"),
        RecountMetric.Tanked => u.Causal.PeelDamageAbsorbed > 0
            ? string.Create(CultureInfo.InvariantCulture, $"{u.Defense.TotalMitigated} ({u.Causal.PeelDamageAbsorbed} PEEL)")
            : string.Create(CultureInfo.InvariantCulture, $"{u.Defense.TotalMitigated}"),
        RecountMetric.Healing => u.Defense.OverhealDone > 0
            ? string.Create(CultureInfo.InvariantCulture, $"{u.Defense.TotalSustain} (+{u.Defense.OverhealDone} OH)")
            : string.Create(CultureInfo.InvariantCulture, $"{u.Defense.TotalSustain}"),
        _ => throw new ArgumentOutOfRangeException(nameof(metric), metric, "Unhandled recount metric.")
    };

    public static string UnitTooltip(UnitTelemetrySnapshot u)
    {
        string[] lines =
        [
            string.Create(CultureInfo.InvariantCulture, $"Direct: {u.Damage.EffectiveDamage} eff / {u.Damage.OverkillDamage} overkill ({u.Damage.Kills} kills)"),
            string.Create(CultureInfo.InvariantCulture, $"  Attack {u.Damage.AttackDamage} · Ability {u.Damage.AbilityDamage} · Status {u.Damage.StatusDamage} · Crit +{u.Damage.CritBonusDamage}"),
            string.Create(CultureInfo.InvariantCulture, $"Causal Enabled (+{u.Causal.TotalEnabled}): Overload +{u.Causal.OverloadDamageEnabled} · Shield +{u.Causal.ShieldMitigationEnabled} · Blight +{u.Causal.BlightHealingDenied} · Peel +{u.Causal.PeelDamageAbsorbed} · Freeze +{u.Causal.FreezeValue} ({u.Causal.FreezesTriggered}x)"),
            string.Create(CultureInfo.InvariantCulture, $"Defense & Sustain: Mitigated {u.Defense.TotalMitigated} (Armor {u.Defense.ArmorMitigated} · Shield {u.Defense.ShieldAbsorbed}) · Sustain {u.Defense.TotalSustain} (Heal {u.Defense.EffectiveHealingDone}, {u.Defense.OverhealDone} overheal · Shielded {u.Defense.ShieldGranted})")
        ];
        return string.Join('\n', lines);
    }
}
