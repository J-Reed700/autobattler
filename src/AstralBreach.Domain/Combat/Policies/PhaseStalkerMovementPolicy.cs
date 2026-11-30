using AstralBreach.Domain.Combat.Entities;
using AstralBreach.Domain.Primitives;
using AstralBreach.Domain.Spatial;

namespace AstralBreach.Domain.Combat.Policies;

/// <summary>
/// Phase-Stalkers teleport behind the furthest enemy backliner at the start of their first active pulse.
/// </summary>
public sealed class PhaseStalkerMovementPolicy : IMovementPolicy
{
    public MovementArchetype Archetype => MovementArchetype.PhaseStalker;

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
        if (!actor.HasPerformedOpeningBlink && enemies.Count > 0)
        {
            (Unit _, HexCoord anchorPos) = enemies
                .OrderByDescending(e => actorPos.DistanceTo(e.Pos))
                .ThenBy(e => e.Unit.Id)
                .First();

            // Prefer an open hex adjacent to the backline target on the far side (highest col for player, lowest for enemy).
            HexCoord? blinkDest = grid.GetValidNeighbors(anchorPos)
                .Where(h => !grid.IsOccupied(h))
                .OrderByDescending(h => actor.Faction == Faction.Player ? h.ToOffset().Col : -h.ToOffset().Col)
                .ThenBy(h => h)
                .Cast<HexCoord?>()
                .FirstOrDefault();

            if (blinkDest.HasValue)
            {
                return MovementDecision.BlinkTo(blinkDest.Value);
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
