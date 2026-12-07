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
    public static IReadOnlyList<Unit> Living(IHexGridReadOnly grid, Func<UnitId, Unit> unitOf, HexCoord hex, Faction faction) =>
    [
        .. grid.GetValidNeighbors(hex)
            .Select(grid.GetOccupant)
            .OfType<UnitId>()
            .Distinct()
            .Select(unitOf)
            .Where(unit => unit.IsAlive && unit.Faction == faction)
            .OrderBy(unit => unit.Id),
    ];
}
