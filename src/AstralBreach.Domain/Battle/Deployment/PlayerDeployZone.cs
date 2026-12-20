using AstralBreach.Domain.Battle.Units;
using AstralBreach.Domain.Combat.Entities;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Battle.Deployment;

/// <summary>
/// Where the player may put a unit: the player's starting columns, and any hex beside the player's commander or one of
/// the player's Banners, so the player can deploy at the front as the battle line moves.
/// </summary>
internal sealed class PlayerDeployZone(BattleRoster roster)
{
    /// <summary>The hex the commander starts on: the back column's middle row.</summary>
    public HexCoord CommanderStart => HexCoord.FromOffset(0, roster.Grid.Rows / 2);

    /// <summary>
    /// Whether <paramref name="coord"/> is in the zone. <paramref name="ignoringUnitId"/>, when given, is a unit about
    /// to leave its hex, so it no longer anchors the hexes beside it.
    /// </summary>
    public bool Contains(HexCoord coord, UnitId? ignoringUnitId)
    {
        if (!roster.Grid.IsInBounds(coord))
        {
            return false;
        }

        if (roster.Grid.IsInStartingZone(Faction.Player, coord))
        {
            return true;
        }

        for (int i = 0; i < HexCoord.Directions.Length; i++)
        {
            HexCoord neighbor = coord.Add(HexCoord.Directions[i]);
            if (roster.Grid.IsInBounds(neighbor) &&
                roster.Grid.GetOccupant(neighbor) is { } neighbourId &&
                neighbourId != ignoringUnitId &&
                IsAnchor(roster.FindLiving(neighbourId)))
            {
                return true;
            }
        }

        return false;
    }

    public bool IsOpen(HexCoord coord) => !roster.Grid.IsOccupied(coord) && Contains(coord, ignoringUnitId: null);

    /// <summary>The open hex of the zone nearest <paramref name="anchor"/>, the lowest of equals; null when the zone is full.</summary>
    public HexCoord? FindNearestOpen(HexCoord anchor)
    {
        HexCoord? best = null;
        int bestDistance = int.MaxValue;
        foreach (HexCoord hex in roster.Grid.AllHexes)
        {
            if (!IsOpen(hex))
            {
                continue;
            }

            int distance = anchor.DistanceTo(hex);
            if (distance < bestDistance || (distance == bestDistance && best.HasValue && hex.CompareTo(best.Value) < 0))
            {
                best = hex;
                bestDistance = distance;
            }
        }

        return best;
    }

    private static bool IsAnchor(Unit? unit) =>
        unit is not null && unit.Faction == Faction.Player && (unit.IsCommander || unit.Definition.Profile.UnitClass == UnitClass.Banner);
}
