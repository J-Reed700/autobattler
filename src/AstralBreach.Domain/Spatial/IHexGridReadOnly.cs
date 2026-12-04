using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Spatial;

public interface IHexGridReadOnly
{
    int Columns { get; }
    int Rows { get; }
    bool IsInBounds(HexCoord coord);
    bool IsOccupied(HexCoord coord);
    UnitId? GetOccupant(HexCoord coord);
    HexCoord? GetUnitPosition(UnitId unitId);
    IReadOnlyCollection<HexCoord> AllHexes { get; }
    IEnumerable<HexCoord> GetValidNeighbors(HexCoord coord);
    bool IsInStartingZone(Faction faction, HexCoord coord);
    bool IsOnFrontline(HexCoord coord);
    HexCoord? FindNearestOpenHex(HexCoord origin, HexCoord? preferCloserTo = null);
}
