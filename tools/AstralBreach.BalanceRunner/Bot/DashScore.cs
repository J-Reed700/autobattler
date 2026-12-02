using AstralBreach.Application.Snapshots;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.BalanceRunner.Bot;

/// <summary>
/// How much the bot expects from dashing an ally: it walks the ally towards its nearest enemy through open hexes and
/// scores the enemies it ends up beside, with a bonus for a frontliner and for having moved at all.
/// </summary>
internal static class DashScore
{
    public const int PerAdjacentEnemy = 40;

    public const int FrontlinerBonus = 25;

    public const int CommanderBonus = 10;

    public const int MovedBonus = 15;

    /// <summary>The score of dashing <paramref name="ally"/> up to <paramref name="maxSteps"/> hexes. The board has an enemy.</summary>
    public static int Of(UnitSnapshot ally, int maxSteps, BoardView view)
    {
        HexCoord landing = Landing(ally, maxSteps, view);
        int adjacentEnemies = view.Enemies.Count(e => landing.DistanceTo(e.Position) <= HexRange.Adjacent);
        int roleBonus = UnitRole.IsFrontliner(ally) ? FrontlinerBonus
            : ally.Profile.UnitClass == UnitClass.Commander ? CommanderBonus
            : 0;
        int movedBonus = landing != ally.Position ? MovedBonus : 0;
        return (adjacentEnemies * PerAdjacentEnemy) + roleBonus + movedBonus;
    }

    // Each step goes to the open neighbour closest to the nearest enemy, the first in neighbour order on a tie, and the
    // walk stops beside that enemy or where no step gets closer.
    private static HexCoord Landing(UnitSnapshot ally, int maxSteps, BoardView view)
    {
        UnitSnapshot nearestEnemy = view.Enemies
            .OrderBy(e => ally.Position.DistanceTo(e.Position))
            .ThenBy(e => e.Id.Value)
            .First();

        HexCoord simulated = ally.Position;
        for (int step = 0; step < maxSteps && simulated.DistanceTo(nearestEnemy.Position) > HexRange.Adjacent; step++)
        {
            HexCoord? closer = CloserOpenNeighbour(simulated, nearestEnemy.Position, view);
            if (closer is not { } next)
            {
                break;
            }

            simulated = next;
        }

        return simulated;
    }

    private static HexCoord? CloserOpenNeighbour(HexCoord from, HexCoord goal, BoardView view)
    {
        HexCoord? bestNext = null;
        int bestDist = from.DistanceTo(goal);
        foreach (HexCoord neighbor in from.GetNeighbors().Where(view.Grid.IsInBounds))
        {
            if (view.IsOccupied(neighbor))
            {
                continue;
            }

            int d = neighbor.DistanceTo(goal);
            if (d < bestDist)
            {
                bestDist = d;
                bestNext = neighbor;
            }
        }

        return bestNext;
    }
}
