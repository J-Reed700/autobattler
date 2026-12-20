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

        if (actor.Unit.SkirmishDashCooldownTicks <= 0 && IsThreatenedInMelee(actor, enemies))
        {
            if (ChooseRetreatHex(actor, situation.Target, enemies, situation.Grid) is { } retreatHex)
            {
                return MovementDecision.RetreatTo(retreatHex);
            }
        }

        return approach.DecideMove(situation);
    }

    private static bool IsThreatenedInMelee(PositionedUnit actor, IReadOnlyList<PositionedUnit> enemies)
    {
        for (int i = 0; i < enemies.Count; i++)
        {
            if (actor.DistanceTo(enemies[i]) == 1)
            {
                return true;
            }
        }

        return false;
    }

    private static HexCoord? ChooseRetreatHex(
        PositionedUnit actor,
        PositionedUnit target,
        IReadOnlyList<PositionedUnit> enemies,
        IHexGridReadOnly grid)
    {
        int range = actor.Unit.Stats.Range;
        IEnumerable<HexCoord> candidates = DashHexes == 1 ? grid.GetValidNeighbors(actor.Pos) : grid.AllHexes;
        HexCoord? best = null;
        (int RangeRank, int NegMinEnemyDist, HexCoord Hex) bestKey = default;
        foreach (HexCoord hex in candidates)
        {
            if ((DashHexes != 1 && actor.Pos.DistanceTo(hex) != DashHexes) || grid.IsOccupied(hex))
            {
                continue;
            }

            int minEnemyDist = MinDistanceToEnemies(hex, enemies);
            if (minEnemyDist <= 1)
            {
                continue;
            }

            var key = (target.DistanceTo(hex) <= range ? 0 : 1, -minEnemyDist, hex);
            if (!best.HasValue || key.CompareTo(bestKey) < 0)
            {
                best = hex;
                bestKey = key;
            }
        }

        return best;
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
