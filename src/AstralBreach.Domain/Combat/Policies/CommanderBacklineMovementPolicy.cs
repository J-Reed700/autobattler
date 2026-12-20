using AstralBreach.Domain.Combat.Entities;
using AstralBreach.Domain.Primitives;
using AstralBreach.Domain.Spatial;

namespace AstralBreach.Domain.Combat.Policies;

/// <summary>
/// Commanders anchor in the backline while allies survive, kite away from nearby threats,
/// and cautiously edge into max attack range only when no allied frontline remains.
/// </summary>
public sealed class CommanderBacklineMovementPolicy(IHexPathfinder pathfinder) : IMovementPolicy
{
    private const int WoundedHpPercent = 60;
    private const int WoundedDangerRadius = 2;
    private const int HealthyDangerRadius = 1;
    private const int MinEdgeDistanceFromEnemies = 2;

    public MovementDecision DecideMove(MovementSituation situation)
    {
        PositionedUnit actor = situation.Actor;

        int nearestEnemyDist = MinDistanceToEnemies(actor, situation.Enemies);

        // Step 1 — Self-Preservation Kiting (Threatened)
        bool wounded = actor.Unit.CurrentHp * 100 <= actor.Unit.Stats.MaxHp * WoundedHpPercent;
        int dangerRadius = wounded ? WoundedDangerRadius : HealthyDangerRadius;
        if (nearestEnemyDist <= dangerRadius && KiteStep(situation, nearestEnemyDist) is { } kite)
        {
            return kite;
        }

        // Step 2 — NEVER Charge Ahead of Surviving Allies / Stay in Backline
        if (HasAlliedFrontline(situation))
        {
            return MovementDecision.Stay;
        }

        // Without a frontline, edge toward the target until some enemy is within our own attack range, then hold.
        return nearestEnemyDist > actor.Unit.Stats.Range ? EdgeTowardTarget(situation) : MovementDecision.Stay;
    }

    private static MovementDecision? KiteStep(MovementSituation situation, int nearestEnemyDist)
    {
        PositionedUnit actor = situation.Actor;
        IHexGridReadOnly grid = situation.Grid;

        HexCoord? bestHex = null;
        int bestMinDist = -1;
        (int NegMinDist, int ForwardCol, HexCoord Hex) bestKey = default;
        foreach (HexCoord hex in grid.GetValidNeighbors(actor.Pos))
        {
            if (grid.IsOccupied(hex))
            {
                continue;
            }

            int minDist = MinDistanceToEnemies(hex, situation.Enemies);
            var key = (-minDist, actor.Unit.Faction.ForwardColumn(hex), hex);
            if (!bestHex.HasValue || key.CompareTo(bestKey) < 0)
            {
                bestHex = hex;
                bestMinDist = minDist;
                bestKey = key;
            }
        }

        return bestHex.HasValue && bestMinDist > nearestEnemyDist
            ? MovementDecision.StepTo(bestHex.Value)
            : null;
    }

    private static bool HasAlliedFrontline(MovementSituation situation)
    {
        IReadOnlyList<PositionedUnit> allies = situation.Allies;
        for (int i = 0; i < allies.Count; i++)
        {
            Unit unit = allies[i].Unit;
            if (unit.IsAlive && unit.Definition.Profile.UnitClass != UnitClass.Banner)
            {
                return true;
            }
        }

        return false;
    }

    private MovementDecision EdgeTowardTarget(MovementSituation situation)
    {
        PositionedUnit actor = situation.Actor;
        int range = actor.Unit.Stats.Range;

        HexCoord? next = pathfinder.FindNextStep(situation.Grid, actor.Pos, situation.Target.Pos, situation.Target.Footprint, range);
        if (next.HasValue && MinDistanceToEnemies(next.Value, situation.Enemies) >= Math.Max(MinEdgeDistanceFromEnemies, range))
        {
            return MovementDecision.StepTo(next.Value);
        }

        return MovementDecision.Stay;
    }

    private static int MinDistanceToEnemies(PositionedUnit actor, IReadOnlyList<PositionedUnit> enemies)
    {
        int min = int.MaxValue;
        for (int i = 0; i < enemies.Count; i++)
        {
            int dist = actor.DistanceTo(enemies[i]);
            if (dist < min)
            {
                min = dist;
            }
        }

        return min;
    }

    private static int MinDistanceToEnemies(HexCoord hex, IReadOnlyList<PositionedUnit> enemies)
    {
        int min = int.MaxValue;
        for (int i = 0; i < enemies.Count; i++)
        {
            int dist = enemies[i].DistanceTo(hex);
            if (dist < min)
            {
                min = dist;
            }
        }

        return min;
    }
}
