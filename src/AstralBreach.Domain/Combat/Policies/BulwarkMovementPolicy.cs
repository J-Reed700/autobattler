using AstralBreach.Domain.Combat.Entities;
using AstralBreach.Domain.Combat.Threat;
using AstralBreach.Domain.Primitives;
using AstralBreach.Domain.Spatial;

namespace AstralBreach.Domain.Combat.Policies;

/// <summary>
/// Positions Bulwarks to peel back when targeting a close attacker of their allied Commander or Boss, intercept threats
/// close to their allied leader or wounded backline allies when unengaged, and otherwise advance toward their combat
/// target.
/// </summary>
public sealed class BulwarkMovementPolicy(IHexPathfinder pathfinder, IMovementPolicy approach) : IMovementPolicy
{
    public const int VipThreatRadius = 2;
    public const double ProtectedAllyHpRatio = 0.60;

    public MovementDecision DecideMove(MovementSituation situation)
    {
        PositionedUnit actor = situation.Actor;
        if (BulwarkCommanderDefense.FindCloseDefendedCommander(situation.Target, situation.Allies, situation.Threat) is { } commander)
        {
            return PeelToDefendCommander(situation, commander, situation.Target);
        }

        if (!BulwarkCommanderDefense.IsEngaged(actor, situation.Enemies) &&
            FindThreatenedVip(situation) is (PositionedUnit vip, PositionedUnit threat) &&
            TryInterceptStep(actor, vip, threat, situation.Grid) is { } interceptMove)
        {
            return interceptMove;
        }

        return approach.DecideMove(situation);
    }

    private MovementDecision PeelToDefendCommander(MovementSituation situation, PositionedUnit commander, PositionedUnit attacker)
    {
        PositionedUnit actor = situation.Actor;
        if (actor.CanReach(attacker))
        {
            return MovementDecision.Stay;
        }

        return TryInterceptStep(actor, commander, attacker, situation.Grid) ?? approach.DecideMove(situation);
    }

    private MovementDecision? TryInterceptStep(
        PositionedUnit actor,
        PositionedUnit vip,
        PositionedUnit threat,
        IHexGridReadOnly grid)
    {
        if (actor.DistanceTo(vip) <= ThreatTuning.BulwarkGuardRadius ||
            actor.DistanceTo(threat) <= ThreatTuning.BulwarkTauntRadius)
        {
            return null;
        }

        HexCoord? intercept = ChooseInterceptHex(actor.Pos, vip, threat, grid);
        return intercept.HasValue && pathfinder.FindNextStep(grid, actor.Pos, intercept.Value, 0) is { } next
            ? MovementDecision.StepTo(next)
            : null;
    }

    private static (PositionedUnit Vip, PositionedUnit Threat)? FindThreatenedVip(MovementSituation situation)
    {
        IReadOnlyList<PositionedUnit> allies = situation.Allies;
        PositionedUnit? bestVip = null;
        PositionedUnit? bestThreat = null;
        (int LeaderRank, double HpRatio, UnitId Id) bestKey = default;

        for (int i = 0; i < allies.Count; i++)
        {
            PositionedUnit ally = allies[i];
            bool isLeader = ally.Unit.IsLeader;
            if (!isLeader && !IsWoundedProtectee(ally.Unit))
            {
                continue;
            }

            var key = (isLeader ? 0 : 1, ally.Unit.CurrentHp / (double)ally.Unit.Stats.MaxHp, ally.Unit.Id);
            if (bestVip.HasValue && key.CompareTo(bestKey) >= 0)
            {
                continue;
            }

            if (FindClosestThreat(ally, situation.Enemies) is { } threat)
            {
                bestVip = ally;
                bestThreat = threat;
                bestKey = key;
            }
        }

        return bestVip.HasValue ? (bestVip.Value, bestThreat!.Value) : null;
    }

    private static PositionedUnit? FindClosestThreat(PositionedUnit vip, IReadOnlyList<PositionedUnit> enemies)
    {
        PositionedUnit? best = null;
        int bestDist = int.MaxValue;
        for (int i = 0; i < enemies.Count; i++)
        {
            PositionedUnit enemy = enemies[i];
            int dist = vip.DistanceTo(enemy);
            if (dist <= VipThreatRadius &&
                (!best.HasValue || dist < bestDist || (dist == bestDist && enemy.Unit.Id < best.Value.Unit.Id)))
            {
                best = enemy;
                bestDist = dist;
            }
        }

        return best;
    }

    private static bool IsWoundedProtectee(Unit unit) =>
        unit.MovementArchetype != MovementArchetype.Bulwark &&
        unit.CurrentHp / (double)unit.Stats.MaxHp < ProtectedAllyHpRatio;

    private static HexCoord? ChooseInterceptHex(HexCoord actorPos, PositionedUnit vip, PositionedUnit threat, IHexGridReadOnly grid)
    {
        IReadOnlyList<HexCoord> neighbors = UnitNeighbors.Around(grid, vip);

        HexCoord? best = null;
        (int ThreatDist, int ActorDist, HexCoord Hex) bestKey = default;
        for (int i = 0; i < neighbors.Count; i++)
        {
            HexCoord hex = neighbors[i];
            if (grid.IsOccupied(hex))
            {
                continue;
            }

            var key = (threat.DistanceTo(hex), actorPos.DistanceTo(hex), hex);
            if (!best.HasValue || key.CompareTo(bestKey) < 0)
            {
                best = hex;
                bestKey = key;
            }
        }

        return best;
    }
}
