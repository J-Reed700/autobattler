using AstralBreach.Domain.Combat.Entities;
using AstralBreach.Domain.Combat.Threat;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Combat.Policies;

/// <summary>
/// Owns when a Bulwark peels to defend its allied leader (Commander or Boss) from recent attackers: close attackers
/// (within <see cref="BulwarkMovementPolicy.VipThreatRadius"/> of the leader) always pull the Bulwark off its current
/// fight, while distant attackers pull the Bulwark only when it is not already engaged.
/// </summary>
internal static class BulwarkCommanderDefense
{
    public static bool IsEngaged(PositionedUnit actor, IReadOnlyList<PositionedUnit> enemies)
    {
        for (int i = 0; i < enemies.Count; i++)
        {
            if (actor.CanReach(enemies[i]))
            {
                return true;
            }
        }

        return false;
    }

    public static bool IsCloseAttacker(
        PositionedUnit leader,
        PositionedUnit candidate,
        IReadOnlyThreatTable threat) =>
        threat.CommanderThreatOf(leader.Unit.Faction, candidate.Unit.Id) > 0.0 &&
        leader.DistanceTo(candidate) <= BulwarkMovementPolicy.VipThreatRadius;

    public static TargetSelection? TrySelectTarget(
        PositionedUnit actor,
        IReadOnlyList<PositionedUnit> enemies,
        IReadOnlyList<PositionedUnit> allies,
        IReadOnlyThreatTable threat)
    {
        if (actor.Unit.MovementArchetype != MovementArchetype.Bulwark ||
            FindLeader(allies) is not { } leader)
        {
            return null;
        }

        if (PickTopAttacker(enemies, actor, leader, threat, closeOnly: true) is { } closeAttacker)
        {
            return new TargetSelection(closeAttacker, TargetReason.CommanderDefense);
        }

        if (IsEngaged(actor, enemies))
        {
            return null;
        }

        return PickTopAttacker(enemies, actor, leader, threat, closeOnly: false) is { } distantAttacker
            ? new TargetSelection(distantAttacker, TargetReason.CommanderDefense)
            : null;
    }

    public static PositionedUnit? FindCloseDefendedCommander(
        PositionedUnit target,
        IReadOnlyList<PositionedUnit> allies,
        IReadOnlyThreatTable threat) =>
        FindLeader(allies) is { } leader && IsCloseAttacker(leader, target, threat)
            ? leader
            : null;

    private static PositionedUnit? FindLeader(IReadOnlyList<PositionedUnit> allies)
    {
        PositionedUnit? found = null;
        for (int i = 0; i < allies.Count; i++)
        {
            if (allies[i].Unit.IsLeader)
            {
                if (found.HasValue)
                {
                    throw new InvalidOperationException("More than one allied leader is present.");
                }

                found = allies[i];
            }
        }

        return found;
    }

    private static PositionedUnit? PickTopAttacker(
        IReadOnlyList<PositionedUnit> candidates,
        PositionedUnit actor,
        PositionedUnit leader,
        IReadOnlyThreatTable threat,
        bool closeOnly)
    {
        Faction faction = leader.Unit.Faction;
        PositionedUnit? best = null;
        double bestThreat = double.NegativeInfinity;
        (int LeaderDist, int ActorDist, UnitId Id) bestTie = default;

        for (int i = 0; i < candidates.Count; i++)
        {
            PositionedUnit candidate = candidates[i];
            double score = threat.CommanderThreatOf(faction, candidate.Unit.Id);
            if (score <= 0.0 || (closeOnly && leader.DistanceTo(candidate) > BulwarkMovementPolicy.VipThreatRadius))
            {
                continue;
            }

            var tie = (leader.DistanceTo(candidate), actor.DistanceTo(candidate), candidate.Unit.Id);
            if (!best.HasValue || ThreatRanking.IsBetter(score, tie, bestThreat, bestTie))
            {
                best = candidate;
                bestThreat = score;
                bestTie = tie;
            }
        }

        return best;
    }
}
