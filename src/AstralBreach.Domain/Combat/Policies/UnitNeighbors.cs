using AstralBreach.Domain.Combat.Entities;
using AstralBreach.Domain.Primitives;
using AstralBreach.Domain.Spatial;

namespace AstralBreach.Domain.Combat.Policies;

/// <summary>The valid hexes around a positioned unit, using its placed footprint when it stands on the grid.</summary>
internal static class UnitNeighbors
{
    public static IReadOnlyList<HexCoord> Around(IHexGridReadOnly grid, PositionedUnit unit)
    {
        if (grid.GetUnitPosition(unit.Unit.Id).HasValue)
        {
            return grid.NeighborsOf(unit.Unit.Id);
        }

        return [.. grid.GetValidNeighbors(unit.Pos)];
    }
}
