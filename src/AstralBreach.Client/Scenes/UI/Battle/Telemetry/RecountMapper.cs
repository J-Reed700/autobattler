using System.Collections.Immutable;
using AstralBreach.Application.Snapshots.Telemetry;
using AstralBreach.Client.Presentation;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Client.Scenes.UI.Battle.Telemetry;

/// <summary>
/// Pure presentation mapper turning <see cref="BattleTelemetrySnapshot"/> into ranked recount rows, pulse sparkline
/// points, and debrief models using Domain-computed totals and <see cref="RecountText"/> formatting.
/// </summary>
internal static class RecountMapper
{
    /// <summary>Ranks units of <paramref name="faction"/> for <paramref name="metric"/> and computes stacked bar shares.</summary>
    public static ImmutableArray<RecountRowModel> MapRows(
        BattleTelemetrySnapshot snapshot,
        Faction faction,
        RecountMetric metric)
    {
        ArgumentNullException.ThrowIfNull(snapshot);
        List<(UnitTelemetrySnapshot Unit, int Primary, int Secondary, int Total)> ranked = snapshot.Units
            .Where(u => u.Identity.Faction == faction)
            .Select(u => (Unit: u, Values: ValuesFor(u, metric)))
            .Where(x => x.Values.Total > 0)
            .OrderByDescending(x => x.Values.Total)
            .ThenByDescending(x => x.Values.Primary)
            .ThenBy(x => x.Unit.Identity.Id)
            .Select(x => (x.Unit, x.Values.Primary, x.Values.Secondary, x.Values.Total))
            .ToList();

        if (ranked.Count == 0)
        {
            return [];
        }

        float scale = MathF.Max(1.0f, ranked.Max(x => x.Total));
        return
        [
            .. ranked.Select(x => new RecountRowModel(
                UnitName: x.Unit.Identity.Name,
                AwardBadge: x.Unit.Award is { } award ? RecountText.AwardLabel(award) : null,
                PrimaryShare: x.Primary / scale,
                SecondaryShare: x.Secondary / scale,
                ValueCaption: RecountText.RowCaption(x.Unit, metric),
                DetailTooltip: RecountText.UnitTooltip(x.Unit)))
        ];
    }

    /// <summary>Normalizes pulse-by-pulse totals for the mini sparkline chart.</summary>
    public static ImmutableArray<PulseSparklinePoint> MapSparkline(BattleTelemetrySnapshot snapshot)
    {
        ArgumentNullException.ThrowIfNull(snapshot);
        if (snapshot.Pulses.IsEmpty)
        {
            return [];
        }

        float peak = MathF.Max(1.0f, snapshot.Pulses.Max(static p => Math.Max(p.PlayerEffectiveDamage + p.PlayerCausalImpact, p.EnemyEffectiveDamage)));
        return
        [
            .. snapshot.Pulses.Select(p => new PulseSparklinePoint(
                p.PulseNumber,
                p.PlayerEffectiveDamage / peak,
                p.PlayerCausalImpact / peak,
                p.EnemyEffectiveDamage / peak))
        ];
    }

    /// <summary>Builds the post-battle MVP, Top Enabler, Turning Point, and headline totals strip.</summary>
    public static BattleDebriefModel MapDebrief(BattleTelemetrySnapshot snapshot)
    {
        ArgumentNullException.ThrowIfNull(snapshot);
        UnitTelemetrySnapshot? mvp = snapshot.Units.FirstOrDefault(u => u.Award == UnitAwardKind.Mvp);
        UnitTelemetrySnapshot? enabler = snapshot.Units.FirstOrDefault(u => u.Award == UnitAwardKind.TopEnabler);

        string? mvpLine = mvp is null ? null : RecountText.MvpHeadline(mvp);
        string? enablerLine = enabler is null ? null : RecountText.EnablerHeadline(enabler);
        string? turningPoint = snapshot.TurningPoint is { } tp ? RecountText.TurningPoint(tp) : null;
        string totals = RecountText.TotalsLine(snapshot.PlayerTotals);

        return new BattleDebriefModel(mvpLine, enablerLine, turningPoint, totals);
    }

    private static (int Primary, int Secondary, int Total) ValuesFor(UnitTelemetrySnapshot u, RecountMetric metric) => metric switch
    {
        RecountMetric.Damage => (u.Damage.EffectiveDamage, u.Damage.OverkillDamage, u.Damage.EffectiveDamage + u.Damage.OverkillDamage),
        RecountMetric.Causal => (u.Causal.TotalEnabled, 0, u.Causal.TotalEnabled),
        RecountMetric.Tanked => (u.Defense.TotalMitigated, u.Causal.PeelDamageAbsorbed, u.TankedScore),
        RecountMetric.Healing => (u.Defense.TotalSustain, u.Defense.OverhealDone, u.Defense.TotalSustain + u.Defense.OverhealDone),
        _ => throw new ArgumentOutOfRangeException(nameof(metric), metric, "Unhandled recount metric.")
    };
}
