using AstralBreach.Domain.Combat.Entities;
using AstralBreach.Domain.Primitives;
using AstralBreach.Domain.Spatial;

namespace AstralBreach.Domain.Combat.Policies;

/// <summary>
/// Commanders anchor in the backline while allies survive, kite away from nearby threats,
/// and cautiously edge into max attack range only when no allied frontline remains.
/// </summary>
public sealed class CommanderBacklineMovementPolicy : IMovementPolicy
{
    public MovementArchetype Archetype => MovementArchetype.Skirmisher;

    public MovementDecision DecideMove(
        Unit actor,
        HexCoord actorPos,
        Unit target,
        HexCoord targetPos,
        IReadOnlyList<(Unit Unit, HexCoord Pos)> enemies,
        IHexGridReadOnly grid,
        IHexPathfinder pathfinder,
        IReadOnlyList<(Unit Unit, HexCoord Pos)>? allies = null)
    {
        ArgumentNullException.ThrowIfNull(actor);
        ArgumentNullException.ThrowIfNull(target);
        ArgumentNullException.ThrowIfNull(enemies);
        ArgumentNullException.ThrowIfNull(grid);
        ArgumentNullException.ThrowIfNull(pathfinder);

        if (enemies.Count == 0)
        {
            return MovementDecision.Stay;
        }

        int nearestEnemyDist = enemies.Min(e => actorPos.DistanceTo(e.Pos));

        // Step 1 — Self-Preservation Kiting (Threatened)
        int dangerRadius = (actor.CurrentHp * 100 <= actor.Stats.MaxHp * 60) ? 2 : 1;
        if (nearestEnemyDist <= dangerRadius)
        {
            var openNeighbors = grid.GetValidNeighbors(actorPos)
                .Where(h => !grid.IsOccupied(h))
                .Select(h => (Hex: h, MinDist: enemies.Min(e => h.DistanceTo(e.Pos))))
                .OrderByDescending(candidate => candidate.MinDist)
                .ThenByDescending(candidate => actor.Faction == Faction.Player ? -candidate.Hex.ToOffset().Col : candidate.Hex.ToOffset().Col)
                .ThenBy(candidate => candidate.Hex)
                .ToList();

            if (openNeighbors.Count > 0 && openNeighbors[0].MinDist > nearestEnemyDist)
            {
                return MovementDecision.StepTo(openNeighbors[0].Hex);
            }
        }

        // Step 2 — Hold Position When Already In Attack Range
        if (actorPos.DistanceTo(targetPos) <= actor.Stats.Range)
        {
            return MovementDecision.Stay;
        }

        // Step 3 — NEVER Charge Ahead of Surviving Allies / Stay in Backline
        bool hasAlliedFrontline = allies is { Count: > 0 } &&
            allies.Any(a => a.Unit.Id != actor.Id && a.Unit.IsAlive && a.Unit.Definition.UnitClass != UnitClass.Banner);

        if (hasAlliedFrontline)
        {
            return MovementDecision.Stay;
        }

        if (nearestEnemyDist > actor.Stats.Range)
        {
            HexCoord? next = pathfinder.FindNextStep(grid, actorPos, targetPos, actor.Stats.Range);
            if (next.HasValue && enemies.Min(e => next.Value.DistanceTo(e.Pos)) >= Math.Max(2, actor.Stats.Range))
            {
                return MovementDecision.StepTo(next.Value);
            }
        }

        return MovementDecision.Stay;
    }
}
