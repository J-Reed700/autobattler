using AstralBreach.Domain.Combat.Entities;
using AstralBreach.Domain.Primitives;
using AstralBreach.Domain.Spatial;

namespace AstralBreach.Domain.Combat.Policies;

/// <summary>
/// Skirmishers fight at range and sidestep 1 hex away if an enemy enters melee distance (1) when dash is off cooldown.
/// </summary>
public sealed class SkirmisherMovementPolicy : IMovementPolicy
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
        bool threatenedInMelee = enemies.Any(e => actorPos.DistanceTo(e.Pos) == 1);
        if (threatenedInMelee && actor.SkirmishDashCooldownTicks <= 0)
        {
            HexCoord? retreatHex = grid.GetValidNeighbors(actorPos)
                .Where(h => !grid.IsOccupied(h))
                .OrderByDescending(h => enemies.Min(e => h.DistanceTo(e.Pos)))
                .ThenBy(h => h)
                .Cast<HexCoord?>()
                .FirstOrDefault();

            if (retreatHex.HasValue && enemies.Min(e => retreatHex.Value.DistanceTo(e.Pos)) > 1)
            {
                return MovementDecision.StepTo(retreatHex.Value);
            }
        }

        if (actorPos.DistanceTo(targetPos) <= actor.Stats.Range)
        {
            return MovementDecision.Stay;
        }

        HexCoord? next = pathfinder.FindNextStep(grid, actorPos, targetPos, actor.Stats.Range);
        return next.HasValue ? MovementDecision.StepTo(next.Value) : MovementDecision.Stay;
    }
}
