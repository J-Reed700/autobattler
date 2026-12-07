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

        int nearestEnemyDist = situation.Enemies.Min(e => actor.DistanceTo(e));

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

        var openNeighbors = grid.GetValidNeighbors(actor.Pos)
            .Where(h => !grid.IsOccupied(h))
            .Select(h => (Hex: h, MinDist: situation.Enemies.Min(e => e.DistanceTo(h))))
            .OrderByDescending(candidate => candidate.MinDist)
            .ThenByDescending(candidate => actor.Unit.Faction == Faction.Player ? -candidate.Hex.ToOffset().Col : candidate.Hex.ToOffset().Col)
            .ThenBy(candidate => candidate.Hex)
            .ToList();

        if (openNeighbors.Count > 0 && openNeighbors[0].MinDist > nearestEnemyDist)
        {
            return MovementDecision.StepTo(openNeighbors[0].Hex);
        }

        return null;
    }

    private static bool HasAlliedFrontline(MovementSituation situation) =>
        situation.Allies.Any(a => a.Unit.IsAlive && a.Unit.Definition.Profile.UnitClass != UnitClass.Banner);

    private MovementDecision EdgeTowardTarget(MovementSituation situation)
    {
        PositionedUnit actor = situation.Actor;
        int range = actor.Unit.Stats.Range;

        HexCoord? next = pathfinder.FindNextStep(situation.Grid, actor.Pos, situation.Target.Pos, situation.Target.Footprint, range);
        if (next.HasValue && situation.Enemies.Min(e => e.DistanceTo(next.Value)) >= Math.Max(MinEdgeDistanceFromEnemies, range))
        {
            return MovementDecision.StepTo(next.Value);
        }

        return MovementDecision.Stay;
    }
}
