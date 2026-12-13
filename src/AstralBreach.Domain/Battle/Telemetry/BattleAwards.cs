using System.Collections.Immutable;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Battle.Telemetry;

/// <summary>
/// Deterministic impact scoring, tactical award assignment, and team totals computed from per-unit telemetry.
/// </summary>
public static class BattleAwards
{
    /// <summary>Composite impact score combining effective damage, causal enabled value, healing, and mitigation.</summary>
    public static int ImpactScoreOf(UnitDamageTotals damage, UnitCausalTotals causal, UnitDefenseTotals defense)
    {
        ArgumentNullException.ThrowIfNull(damage);
        ArgumentNullException.ThrowIfNull(causal);
        ArgumentNullException.ThrowIfNull(defense);

        return (damage.EffectiveDamage * TelemetryTuning.EffectiveDamageWeight) +
            (causal.TotalEnabled * TelemetryTuning.CausalImpactWeight) +
            (defense.EffectiveHealingDone * TelemetryTuning.EffectiveHealingWeight) +
            (defense.ArmorMitigated * TelemetryTuning.ArmorMitigatedWeight) +
            (defense.ShieldAbsorbed / TelemetryTuning.ShieldAbsorbedDivisor);
    }

    /// <summary>Assigns deterministic player tactical awards (at most one primary award per unit) and orders all rows.</summary>
    internal static ImmutableArray<UnitTelemetrySummary> RankAndAward(
        IReadOnlyCollection<UnitTelemetryAccumulator> accumulators,
        UnitId? clutchFinisherId)
    {
        List<UnitTelemetrySummary> baseRows = accumulators.Select(a => a.ToSummary(award: null)).ToList();
        var awards = new Dictionary<UnitId, UnitAwardKind>();
        List<UnitTelemetrySummary> playerRows = baseRows.Where(r => r.Identity.Faction == Faction.Player).ToList();

        if (PickBest(playerRows, awards, static r => r.ImpactScore) is { } mvpId)
        {
            awards[mvpId] = UnitAwardKind.Mvp;
        }

        if (PickBest(playerRows, awards, static r => r.Causal.TotalEnabled) is { } enablerId)
        {
            awards[enablerId] = UnitAwardKind.TopEnabler;
        }

        if (PickBest(playerRows, awards, static r => r.TankedScore) is { } wallId)
        {
            awards[wallId] = UnitAwardKind.IronWall;
        }

        if (clutchFinisherId.HasValue &&
            playerRows.Any(r => r.Identity.Id == clutchFinisherId.Value) &&
            !awards.ContainsKey(clutchFinisherId.Value))
        {
            awards[clutchFinisherId.Value] = UnitAwardKind.ClutchFinisher;
        }

        return
        [
            .. baseRows
                .Select(r => awards.TryGetValue(r.Identity.Id, out UnitAwardKind badge) ? r with { Award = badge } : r)
                .OrderByDescending(static r => r.ImpactScore)
                .ThenBy(static r => r.Identity.Id)
        ];
    }

    /// <summary>Aggregates player-side headline totals from the ranked unit rows.</summary>
    internal static TeamTelemetryTotals PlayerTotalsOf(ImmutableArray<UnitTelemetrySummary> units)
    {
        int effective = 0;
        int overkill = 0;
        int causal = 0;
        int mitigated = 0;

        foreach (UnitTelemetrySummary row in units)
        {
            if (row.Identity.Faction != Faction.Player)
            {
                continue;
            }

            effective += row.Damage.EffectiveDamage;
            overkill += row.Damage.OverkillDamage;
            causal += row.Causal.TotalEnabled;
            mitigated += row.Defense.TotalMitigated;
        }

        return new TeamTelemetryTotals(effective, overkill, causal, mitigated);
    }

    private static UnitId? PickBest(
        List<UnitTelemetrySummary> candidates,
        Dictionary<UnitId, UnitAwardKind> alreadyAwarded,
        Func<UnitTelemetrySummary, int> score)
    {
        UnitTelemetrySummary? best = candidates
            .Where(r => !alreadyAwarded.ContainsKey(r.Identity.Id) && score(r) > 0)
            .OrderByDescending(score)
            .ThenBy(static r => r.Identity.Id)
            .FirstOrDefault();
        return best?.Identity.Id;
    }
}
