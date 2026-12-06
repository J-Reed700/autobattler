using System.Collections.Immutable;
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
    UnitFootprint FootprintOf(UnitId unitId);
    ImmutableArray<HexCoord> OccupiedHexesOf(UnitId unitId);
    bool CanPlace(HexCoord anchor, UnitFootprint footprint, UnitId? ignoringUnit = null);
    int DistanceBetween(UnitId a, UnitId b);
    int DistanceFromHexToUnit(HexCoord hex, UnitId unit);
    IReadOnlyList<HexCoord> NeighborsOf(UnitId unit);
    IReadOnlyCollection<HexCoord> AllHexes { get; }
    IEnumerable<HexCoord> GetValidNeighbors(HexCoord coord);
    bool IsInStartingZone(Faction faction, HexCoord coord);
    bool IsOnFrontline(HexCoord coord);
    HexCoord? FindNearestOpenHex(HexCoord origin, HexCoord? preferCloserTo = null);
    HexCoord? FindNearestOpenAnchor(HexCoord origin, UnitFootprint footprint, HexCoord? preferCloserTo = null);
}
