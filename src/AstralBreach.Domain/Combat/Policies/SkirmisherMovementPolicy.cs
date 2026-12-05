using AstralBreach.Domain.Combat.Entities;
using AstralBreach.Domain.Primitives;
using AstralBreach.Domain.Spatial;

namespace AstralBreach.Domain.Combat.Policies;

/// <summary>
/// Skirmishers fight at range and sidestep <see cref="DashHexes"/> hex away if an enemy enters melee distance (1) when
/// dash is off cooldown, preferring tiles that keep their primary target in firing range.
/// </summary>
public sealed class SkirmisherMovementPolicy(IMovementPolicy approach) : IMovementPolicy
{
    /// <summary>How far a dash takes the skirmisher: to a free hex exactly this many hexes from the one it stood on.</summary>
    public const int DashHexes = 1;

    public MovementDecision DecideMove(MovementSituation situation)
    {
        PositionedUnit actor = situation.Actor;
        IReadOnlyList<PositionedUnit> enemies = situation.Enemies;
        IHexGridReadOnly grid = situation.Grid;

        bool threatenedInMelee = enemies.Any(e => actor.Pos.DistanceTo(e.Pos) == 1);
        if (threatenedInMelee && actor.Unit.SkirmishDashCooldownTicks <= 0)
        {
            HexCoord targetPos = situation.Target.Pos;
            int range = actor.Unit.Stats.Range;
            HexCoord? retreatHex = grid.AllHexes
                .Where(h => actor.Pos.DistanceTo(h) == DashHexes &&
                            !grid.IsOccupied(h) &&
                            enemies.Min(e => h.DistanceTo(e.Pos)) > 1)
                .OrderByDescending(h => h.DistanceTo(targetPos) <= range ? 1 : 0)
                .ThenByDescending(h => enemies.Min(e => h.DistanceTo(e.Pos)))
                .ThenBy(h => h)
                .Cast<HexCoord?>()
                .FirstOrDefault();

            if (retreatHex.HasValue)
            {
                return MovementDecision.RetreatTo(retreatHex.Value);
            }
        }

        return approach.DecideMove(situation);
    }
}
