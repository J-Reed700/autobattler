using AstralBreach.Domain.Combat.Entities;
using AstralBreach.Domain.Primitives;
using AstralBreach.Domain.Spatial;

namespace AstralBreach.Domain.Combat.Policies;

/// <summary>
/// Phase-Stalkers teleport behind the furthest enemy backliner at the start of their first active pulse.
/// </summary>
public sealed class PhaseStalkerMovementPolicy(IMovementPolicy approach) : IMovementPolicy
{
    public MovementDecision DecideMove(MovementSituation situation)
    {
        PositionedUnit actor = situation.Actor;
        IHexGridReadOnly grid = situation.Grid;

        if (!actor.Unit.HasPerformedOpeningBlink)
        {
            (Unit _, HexCoord anchorPos) = situation.Enemies
                .OrderByDescending(e => actor.Pos.DistanceTo(e.Pos))
                .ThenBy(e => e.Unit.Id)
                .First();

            // Prefer an open hex adjacent to the backline target on the far side (highest col for player, lowest for enemy).
            HexCoord? blinkDest = grid.GetValidNeighbors(anchorPos)
                .Where(h => !grid.IsOccupied(h))
                .OrderByDescending(h => actor.Unit.Faction == Faction.Player ? h.ToOffset().Col : -h.ToOffset().Col)
                .ThenBy(h => h)
                .Cast<HexCoord?>()
                .FirstOrDefault();

            if (blinkDest.HasValue)
            {
                return MovementDecision.BlinkTo(blinkDest.Value);
            }
        }

        return approach.DecideMove(situation);
    }
}
