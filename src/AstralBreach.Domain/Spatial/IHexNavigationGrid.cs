using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Spatial;

/// <summary>Minimal passability view required by hex pathfinding.</summary>
public interface IHexNavigationGrid
{
    bool IsInBounds(HexCoord coord);
    bool IsOccupied(HexCoord coord);
    IEnumerable<HexCoord> GetValidNeighbors(HexCoord coord);
}
