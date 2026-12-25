using AstralBreach.Domain.Combat.Entities;
using AstralBreach.Domain.Combat.Threat;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Combat.Policies;

/// <summary>
/// Evaluates WoW-style combat threat with proximity weighting and melee/ranged hysteresis so units commit to a
/// threat pull without jittering.
/// </summary>
internal static class ThreatTargetEvaluator
{
    public static TargetSelection? TrySelectByThreat(TargetingContext context, IReadOnlyList<PositionedUnit> eligible)
    {
        PositionedUnit actor = context.Actor;
        TargetingPriority priority = actor.Unit.TargetingPriority;
        double threshold = ThresholdFor(priority);
        IReadOnlyList<PositionedUnit> pool = priority == TargetingPriority.CommanderHunter
            ? ExcludeCommanders(eligible)
            : eligible;

        (PositionedUnit Challenger, double Effective)? best = FindTopThreat(actor, pool, context.Threat);
        if (best is null || best.Value.Effective < threshold)
        {
            return null;
        }

        PositionedUnit winner = ApplyHysteresis(actor, pool, context.Threat, best.Value, threshold);
        return new TargetSelection(winner, TargetReason.Threat);
    }

    private static double ThresholdFor(TargetingPriority priority) => priority switch
    {
        TargetingPriority.Nearest => ThreatTuning.MinThreatToPull,
        TargetingPriority.LowestHp or TargetingPriority.Furthest or TargetingPriority.HighestMana => ThreatTuning.SpecializedRolePeelThreshold,
        TargetingPriority.CommanderHunter => ThreatTuning.CommanderHunterPeelThreshold,
        _ => throw new ArgumentOutOfRangeException(nameof(priority), priority, "No threat peel threshold is mapped for this priority.")
    };

    private static (PositionedUnit Target, double Effective)? FindTopThreat(
        PositionedUnit actor,
        IReadOnlyList<PositionedUnit> eligible,
        IReadOnlyThreatTable threat)
    {
        PositionedUnit? best = null;
        double bestThreat = double.NegativeInfinity;
        (int Dist, UnitId Id) bestTie = default;

        for (int i = 0; i < eligible.Count; i++)
        {
            PositionedUnit candidate = eligible[i];
            double effective = EffectiveThreat(actor, candidate, threat);
            if (effective <= 0.0)
            {
                continue;
            }

            var tie = (actor.DistanceTo(candidate), candidate.Unit.Id);
            if (!best.HasValue || ThreatRanking.IsBetter(effective, tie, bestThreat, bestTie))
            {
                best = candidate;
                bestThreat = effective;
                bestTie = tie;
            }
        }

        return best.HasValue ? (best.Value, bestThreat) : null;
    }

    private static PositionedUnit ApplyHysteresis(
        PositionedUnit actor,
        IReadOnlyList<PositionedUnit> eligible,
        IReadOnlyThreatTable threat,
        (PositionedUnit Challenger, double Effective) top,
        double threshold)
    {
        if (threat.LockedTargetOf(actor.Unit.Id) is not { } lockedId || lockedId == top.Challenger.Unit.Id)
        {
            return top.Challenger;
        }

        PositionedUnit? locked = FindById(eligible, lockedId);
        if (locked is null)
        {
            return top.Challenger;
        }

        double lockedEff = EffectiveThreat(actor, locked.Value, threat);
        if (lockedEff < threshold)
        {
            return top.Challenger;
        }

        double pullFactor = actor.Unit.Stats.Range <= 1 ? ThreatTuning.MeleePullMultiplier : ThreatTuning.RangedPullMultiplier;
        return top.Effective >= lockedEff * pullFactor ? top.Challenger : locked.Value;
    }

    private static double EffectiveThreat(PositionedUnit actor, PositionedUnit candidate, IReadOnlyThreatTable threat)
    {
        double raw = threat.ThreatOf(actor.Unit.Id, candidate.Unit.Id);
        if (raw <= 0.0)
        {
            return 0.0;
        }

        int dist = actor.DistanceTo(candidate);
        int range = actor.Unit.Stats.Range;
        double proximityScale = dist <= range
            ? 1.0
            : dist <= range + ThreatTuning.MidRangeThreatPadding
                ? ThreatTuning.MidRangeThreatScale
                : ThreatTuning.FarRangeThreatScale;
        return raw * proximityScale;
    }

    private static IReadOnlyList<PositionedUnit> ExcludeCommanders(IReadOnlyList<PositionedUnit> eligible)
    {
        List<PositionedUnit>? filtered = null;
        for (int i = 0; i < eligible.Count; i++)
        {
            if (eligible[i].Unit.IsCommander)
            {
                if (filtered is null)
                {
                    filtered = new List<PositionedUnit>(eligible.Count - 1);
                    for (int j = 0; j < i; j++)
                    {
                        filtered.Add(eligible[j]);
                    }
                }
            }
            else
            {
                filtered?.Add(eligible[i]);
            }
        }

        return filtered ?? eligible;
    }

    private static PositionedUnit? FindById(IReadOnlyList<PositionedUnit> eligible, UnitId targetId)
    {
        for (int i = 0; i < eligible.Count; i++)
        {
            if (eligible[i].Unit.Id == targetId)
            {
                return eligible[i];
            }
        }

        return null;
    }
}
