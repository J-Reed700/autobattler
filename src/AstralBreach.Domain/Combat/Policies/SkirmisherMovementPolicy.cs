using AstralBreach.Domain.Combat.Entities;
using AstralBreach.Domain.Primitives;
using AstralBreach.Domain.Spatial;

namespace AstralBreach.Domain.Combat.Policies;

/// <summary>
/// Skirmishers fight at range and sidestep 1 hex away if an enemy enters melee distance (1) when dash is off cooldown.
/// </summary>
public sealed class SkirmisherMovementPolicy(IMovementPolicy approach) : IMovementPolicy
{
    public MovementDecision DecideMove(MovementSituation situation)
    {
        PositionedUnit actor = situation.Actor;
        IReadOnlyList<PositionedUnit> enemies = situation.Enemies;
        IHexGridReadOnly grid = situation.Grid;

        bool threatenedInMelee = enemies.Any(e => actor.Pos.DistanceTo(e.Pos) == 1);
        if (threatenedInMelee && actor.Unit.SkirmishDashCooldownTicks <= 0)
        {
            HexCoord? retreatHex = grid.GetValidNeighbors(actor.Pos)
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

        return approach.DecideMove(situation);
    }
}
