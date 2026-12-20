using AstralBreach.Domain.Combat.Entities;
using AstralBreach.Domain.Primitives;
using AstralBreach.Domain.Spatial;

namespace AstralBreach.Domain.Combat;

/// <summary>The one rule for which units stand beside a hex: the living units of one side on the six hexes around it.</summary>
public static class FactionNeighbours
{
    /// <summary>
    /// The living units of <paramref name="faction"/> on the hexes around <paramref name="hex"/>, in id order;
    /// <paramref name="unitOf"/> finds the unit with an id.
    /// </summary>
    public static IReadOnlyList<Unit> Living(IHexGridReadOnly grid, Func<UnitId, Unit> unitOf, HexCoord hex, Faction faction)
    {
        var units = new List<Unit>(HexCoord.Directions.Length);
        foreach (HexCoord neighbor in grid.GetValidNeighbors(hex))
        {
            if (grid.GetOccupant(neighbor) is not { } unitId)
            {
                continue;
            }

            Unit unit = unitOf(unitId);
            if (unit.IsAlive && unit.Faction == faction && !ContainsUnit(units, unitId))
            {
                units.Add(unit);
            }
        }

        units.Sort(static (a, b) => a.Id.CompareTo(b.Id));
        return units;
    }

    private static bool ContainsUnit(List<Unit> units, UnitId id)
    {
        for (int i = 0; i < units.Count; i++)
        {
            if (units[i].Id == id)
            {
                return true;
            }
        }

        return false;
    }
}
