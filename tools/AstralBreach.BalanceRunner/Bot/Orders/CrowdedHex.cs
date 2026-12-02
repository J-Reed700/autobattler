using System.Collections.Immutable;
using AstralBreach.Application.Snapshots;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.BalanceRunner.Bot.Orders;

/// <summary>Where an area order catches the most of a group of units.</summary>
internal static class CrowdedHex
{
    /// <summary>
    /// The hex of <paramref name="grid"/> with the most of <paramref name="units"/> within <paramref name="radius"/>, the
    /// first in the board's order on a tie; null when no hex has any.
    /// </summary>
    public static HexCoord? Covering(ImmutableArray<UnitSnapshot> units, int radius, BattleBoardSnapshot grid)
    {
        HexCoord? best = null;
        int bestCount = 0;
        foreach (HexCoord hex in grid.Hexes)
        {
            int count = units.Count(u => hex.DistanceTo(u.Position) <= radius);
            if (count > bestCount)
            {
                bestCount = count;
                best = hex;
            }
        }

        return best;
    }
}
