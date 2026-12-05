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
        TargetingPriority priority = actor.Unit.Definition.Profile.TargetingPriority;
        double threshold = ThresholdFor(priority);
        IReadOnlyList<PositionedUnit> pool = priority == TargetingPriority.CommanderHunter
            ? eligible.Where(e => !e.Unit.IsCommander).ToList()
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
        double bestEff = double.NegativeInfinity;
        int bestDist = int.MaxValue;

        foreach (PositionedUnit candidate in eligible)
        {
            double eff = EffectiveThreat(actor, candidate, threat);
            int dist = actor.Pos.DistanceTo(candidate.Pos);
            if (eff > bestEff + ThreatTuning.ThreatTieEpsilon ||
                (Math.Abs(eff - bestEff) <= ThreatTuning.ThreatTieEpsilon &&
                 (dist < bestDist || (dist == bestDist && candidate.Unit.Id < best!.Value.Unit.Id))))
            {
                best = candidate;
                bestEff = eff;
                bestDist = dist;
            }
        }

        return best.HasValue ? (best.Value, bestEff) : null;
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

        PositionedUnit? locked = eligible.Where(e => e.Unit.Id == lockedId).Cast<PositionedUnit?>().FirstOrDefault();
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

        int dist = actor.Pos.DistanceTo(candidate.Pos);
        int range = actor.Unit.Stats.Range;
        double proximityScale = dist <= range
            ? 1.0
            : dist <= range + ThreatTuning.MidRangeThreatPadding
                ? ThreatTuning.MidRangeThreatScale
                : ThreatTuning.FarRangeThreatScale;
        return raw * proximityScale;
    }
}
