using System.Collections.Immutable;
using AstralBreach.Domain.Primitives;
using AstralBreach.Domain.Spatial;

namespace AstralBreach.Domain.Tests.Spatial;

/// <summary>
/// A rectangular hex grid with holes (hexes that are not on the board) and occupied hexes, for pathfinder tests. It
/// answers what a pathfinder reads, bounds, occupancy and neighbors, the way <see cref="BattlefieldGrid"/> does, and
/// refuses the unit and zone queries no pathfinder makes.
/// </summary>
internal sealed class HoledHexGrid : IHexGridReadOnly
{
    private readonly HashSet<HexCoord> _hexes;
    private readonly HashSet<HexCoord> _occupied;
    private readonly List<HexCoord> _orderedHexes;

    public HoledHexGrid(int columns, int rows, IReadOnlySet<HexCoord> holes, IReadOnlySet<HexCoord> occupied)
    {
        Columns = columns;
        Rows = rows;
        _orderedHexes = [.. Rectangle(columns, rows).Where(hex => !holes.Contains(hex)).Order()];
        _hexes = [.. _orderedHexes];
        _occupied = [.. occupied];
    }

    public int Columns { get; }

    public int Rows { get; }

    public IReadOnlyCollection<HexCoord> AllHexes => _orderedHexes;

    /// <summary>Every hex of a <paramref name="columns"/> by <paramref name="rows"/> rectangle, row by row.</summary>
    public static IEnumerable<HexCoord> Rectangle(int columns, int rows) =>
        Enumerable.Range(0, rows).SelectMany(row => Enumerable.Range(0, columns).Select(col => HexCoord.FromOffset(col, row)));

    public bool IsInBounds(HexCoord coord) => _hexes.Contains(coord);

    public bool IsOccupied(HexCoord coord) => _occupied.Contains(coord);

    public IEnumerable<HexCoord> GetValidNeighbors(HexCoord coord) => coord.GetNeighbors().Where(IsInBounds);

    public UnitId? GetOccupant(HexCoord coord) => throw new NotSupportedException("A pathfinder grid holds no units.");

    public HexCoord? GetUnitPosition(UnitId unitId) => throw new NotSupportedException("A pathfinder grid holds no units.");

    public UnitFootprint FootprintOf(UnitId unitId) => throw new NotSupportedException("A pathfinder grid holds no units.");

    public ImmutableArray<HexCoord> OccupiedHexesOf(UnitId unitId) => throw new NotSupportedException("A pathfinder grid holds no units.");

    public bool CanPlace(HexCoord anchor, UnitFootprint footprint, UnitId? ignoringUnit = null) =>
        throw new NotSupportedException("A pathfinder grid does not place units.");

    public int DistanceBetween(UnitId a, UnitId b) => throw new NotSupportedException("A pathfinder grid holds no units.");

    public int DistanceFromHexToUnit(HexCoord hex, UnitId unit) => throw new NotSupportedException("A pathfinder grid holds no units.");

    public IReadOnlyList<HexCoord> NeighborsOf(UnitId unit) => throw new NotSupportedException("A pathfinder grid holds no units.");

    public bool IsInStartingZone(Faction faction, HexCoord coord) =>
        throw new NotSupportedException("A pathfinder grid has no starting zones.");

    public bool IsOnFrontline(HexCoord coord) =>
        throw new NotSupportedException("A pathfinder grid has no frontline.");

    public HexCoord? FindNearestOpenHex(HexCoord origin, HexCoord? preferCloserTo = null) =>
        throw new NotSupportedException("A pathfinder grid does not place units.");

    public HexCoord? FindNearestOpenAnchor(HexCoord origin, UnitFootprint footprint, HexCoord? preferCloserTo = null) =>
        throw new NotSupportedException("A pathfinder grid does not place units.");
}
