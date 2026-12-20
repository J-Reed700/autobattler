using System.Collections.Immutable;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Spatial;

/// <summary>
/// Encapsulates the Left-vs-Right landscape pointy-top hex battlefield and its single- and multi-hex spatial invariants.
/// </summary>
public sealed class BattlefieldGrid : IHexGridReadOnly
{
    public const int DefaultColumns = BattlefieldLayouts.StandardColumns;
    public const int DefaultRows = BattlefieldLayouts.StandardRows;

    private readonly List<HexCoord> _orderedHexes = [];
    private readonly Dictionary<HexCoord, UnitId> _occupants = [];
    private readonly Dictionary<UnitId, HexCoord> _unitPositions = [];
    private readonly Dictionary<UnitId, UnitFootprint> _unitFootprints = [];
    private readonly int _playerDeployColumns;
    private readonly int _enemyMinColumn;

    public BattlefieldGrid(BattlefieldLayout layout)
        : this(
            BattlefieldLayouts.Columns(layout),
            BattlefieldLayouts.Rows(layout),
            BattlefieldLayouts.PlayerDeployColumns(layout),
            BattlefieldLayouts.EnemyMinColumn(layout))
    {
    }

    private BattlefieldGrid(int columns, int rows, int playerDeployColumns, int enemyMinColumn)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(columns, 3);
        ArgumentOutOfRangeException.ThrowIfLessThan(rows, 2);

        Columns = columns;
        Rows = rows;
        _playerDeployColumns = playerDeployColumns;
        _enemyMinColumn = enemyMinColumn;

        _orderedHexes.Capacity = columns * rows;
        for (int row = 0; row < rows; row++)
        {
            for (int col = 0; col < columns; col++)
            {
                _orderedHexes.Add(HexCoord.FromOffset(col, row));
            }
        }

        _orderedHexes.Sort();
        AllHexes = _orderedHexes.AsReadOnly();
    }

    public int Columns { get; }
    public int Rows { get; }
    public IReadOnlyCollection<HexCoord> AllHexes { get; }

    public bool IsInBounds(HexCoord coord)
    {
        (int col, int row) = coord.ToOffset();
        return (uint)col < (uint)Columns && (uint)row < (uint)Rows;
    }

    public bool IsOccupied(HexCoord coord) => _occupants.ContainsKey(coord);

    public UnitId? GetOccupant(HexCoord coord) =>
        _occupants.TryGetValue(coord, out UnitId unitId) ? unitId : null;

    public HexCoord? GetUnitPosition(UnitId unitId) =>
        _unitPositions.TryGetValue(unitId, out HexCoord coord) ? coord : null;

    public UnitFootprint FootprintOf(UnitId unitId) =>
        _unitFootprints.TryGetValue(unitId, out UnitFootprint footprint)
            ? footprint
            : throw MissingUnit(unitId);

    public ImmutableArray<HexCoord> OccupiedHexesOf(UnitId unitId)
    {
        (HexCoord anchor, UnitFootprint footprint) = PlacementOf(unitId);
        return UnitFootprints.OccupiedHexes(footprint, anchor);
    }

    public bool CanPlace(HexCoord anchor, UnitFootprint footprint) => Fits(anchor, footprint, ignoringUnit: null);

    public int DistanceBetween(UnitId a, UnitId b)
    {
        (HexCoord posA, UnitFootprint fpA) = PlacementOf(a);
        (HexCoord posB, UnitFootprint fpB) = PlacementOf(b);
        return UnitFootprints.DistanceBetween(fpA, posA, fpB, posB);
    }

    public int DistanceFromHexToUnit(HexCoord hex, UnitId unit)
    {
        (HexCoord pos, UnitFootprint fp) = PlacementOf(unit);
        return UnitFootprints.DistanceToHex(fp, pos, hex);
    }

    public IReadOnlyList<HexCoord> NeighborsOf(UnitId unit)
    {
        (HexCoord anchor, UnitFootprint footprint) = PlacementOf(unit);
        ImmutableArray<HexCoord> offsets = UnitFootprints.Offsets(footprint);
        var neighbors = new HashSet<HexCoord>();
        for (int i = 0; i < offsets.Length; i++)
        {
            HexCoord occupied = anchor.Add(offsets[i]);
            for (int d = 0; d < HexCoord.Directions.Length; d++)
            {
                HexCoord neighbor = occupied.Add(HexCoord.Directions[d]);
                if (IsInBounds(neighbor) && !UnitFootprints.ContainsHex(footprint, anchor, neighbor))
                {
                    neighbors.Add(neighbor);
                }
            }
        }

        List<HexCoord> ordered = [.. neighbors];
        ordered.Sort();
        return ordered;
    }

    public IEnumerable<HexCoord> GetValidNeighbors(HexCoord coord)
    {
        for (int i = 0; i < HexCoord.Directions.Length; i++)
        {
            HexCoord neighbor = coord.Add(HexCoord.Directions[i]);
            if (IsInBounds(neighbor))
            {
                yield return neighbor;
            }
        }
    }

    public bool IsInStartingZone(Faction faction, HexCoord coord)
    {
        if (!IsInBounds(coord))
        {
            return false;
        }

        (int col, _) = coord.ToOffset();
        return faction switch
        {
            Faction.Player => col < _playerDeployColumns,
            Faction.Enemy => col >= _enemyMinColumn,
            _ => throw new ArgumentOutOfRangeException(nameof(faction), faction, "Unknown faction.")
        };
    }

    public bool IsOnFrontline(HexCoord coord)
    {
        if (!IsInBounds(coord))
        {
            return false;
        }

        (int col, _) = coord.ToOffset();
        int firstFrontlineCol = _playerDeployColumns - 1;
        return col >= firstFrontlineCol && col <= _enemyMinColumn;
    }

    /// <summary>Places <paramref name="unitId"/> with <paramref name="footprint"/> at <paramref name="anchor"/>, throwing if any hex is invalid or occupied.</summary>
    public void PlaceUnit(UnitId unitId, HexCoord anchor, UnitFootprint footprint)
    {
        if (_unitPositions.ContainsKey(unitId))
        {
            throw new InvalidOperationException($"Unit {unitId.Value} is already placed on the battlefield.");
        }

        EnsureFootprintCanBePlaced(unitId, anchor, footprint, ignoringUnit: null);
        WriteFootprint(unitId, anchor, footprint);
    }

    /// <summary>Atomically relocates a placed unit to <paramref name="destination"/>, throwing if not placed or if any footprint hex is invalid or occupied.</summary>
    public void RelocateUnit(UnitId unitId, HexCoord destination)
    {
        (HexCoord origin, UnitFootprint footprint) = PlacementOf(unitId);
        if (origin == destination)
        {
            return;
        }

        EnsureFootprintCanBePlaced(unitId, destination, footprint, ignoringUnit: unitId);
        ClearFootprint(origin, footprint);
        WriteFootprint(unitId, destination, footprint);
    }

    public bool TryPlace(UnitId unitId, HexCoord coord, UnitFootprint footprint)
    {
        if (_unitPositions.ContainsKey(unitId) || !CanPlace(coord, footprint))
        {
            return false;
        }

        WriteFootprint(unitId, coord, footprint);
        return true;
    }

    public bool TryMove(UnitId unitId, HexCoord destination)
    {
        if (!_unitPositions.TryGetValue(unitId, out HexCoord origin))
        {
            return false;
        }

        UnitFootprint footprint = _unitFootprints[unitId];
        if (origin == destination || !Fits(destination, footprint, ignoringUnit: unitId))
        {
            return false;
        }

        ClearFootprint(origin, footprint);
        WriteFootprint(unitId, destination, footprint);
        return true;
    }

    public bool TrySwap(UnitId first, UnitId second)
    {
        if (!_unitPositions.TryGetValue(first, out HexCoord posA) ||
            !_unitPositions.TryGetValue(second, out HexCoord posB))
        {
            return false;
        }

        if (UnitFootprints.IsMultiHex(_unitFootprints[first]) || UnitFootprints.IsMultiHex(_unitFootprints[second]))
        {
            return false;
        }

        _occupants[posA] = second;
        _occupants[posB] = first;
        _unitPositions[first] = posB;
        _unitPositions[second] = posA;
        return true;
    }

    public bool Remove(UnitId unitId)
    {
        if (!_unitPositions.Remove(unitId, out HexCoord pos))
        {
            return false;
        }

        UnitFootprint footprint = _unitFootprints[unitId];
        _unitFootprints.Remove(unitId);
        ClearFootprint(pos, footprint);
        return true;
    }

    public HexCoord? FindNearestOpenHex(HexCoord origin, HexCoord? preferCloserTo = null) =>
        NearestOpenAnchor(origin, UnitFootprint.Single, preferCloserTo);

    public HexCoord? FindNearestOpenAnchor(HexCoord origin, UnitFootprint footprint) =>
        NearestOpenAnchor(origin, footprint, preferCloserTo: null);

    private HexCoord? NearestOpenAnchor(HexCoord origin, UnitFootprint footprint, HexCoord? preferCloserTo)
    {
        HexCoord? best = null;
        int bestDist = int.MaxValue;
        int bestPrefDist = int.MaxValue;

        foreach (HexCoord hex in _orderedHexes)
        {
            if (!CanPlace(hex, footprint))
            {
                continue;
            }

            int dist = origin.DistanceTo(hex);
            int prefDist = preferCloserTo.HasValue ? preferCloserTo.Value.DistanceTo(hex) : 0;

            if (IsBetterAnchor(hex, dist, prefDist, best, bestDist, bestPrefDist))
            {
                best = hex;
                bestDist = dist;
                bestPrefDist = prefDist;
            }
        }

        return best;
    }

    private (HexCoord Anchor, UnitFootprint Footprint) PlacementOf(UnitId unitId) =>
        _unitPositions.TryGetValue(unitId, out HexCoord anchor)
            ? (anchor, _unitFootprints[unitId])
            : throw MissingUnit(unitId);

    private enum PlacementFailure
    {
        None,
        OutOfBounds,
        Occupied
    }

    /// <summary>Whether the footprint fits at the anchor, counting the hexes <paramref name="ignoringUnit"/> holds as free.</summary>
    private bool Fits(HexCoord anchor, UnitFootprint footprint, UnitId? ignoringUnit) =>
        TryFindPlacementFailure(anchor, footprint, ignoringUnit, out _, out _) == PlacementFailure.None;

    private PlacementFailure TryFindPlacementFailure(HexCoord anchor, UnitFootprint footprint, UnitId? ignoringUnit, out HexCoord failingHex, out UnitId? overlappingUnit)
    {
        ImmutableArray<HexCoord> offsets = UnitFootprints.Offsets(footprint);
        for (int i = 0; i < offsets.Length; i++)
        {
            HexCoord hex = anchor.Add(offsets[i]);
            if (!IsInBounds(hex))
            {
                failingHex = hex;
                overlappingUnit = null;
                return PlacementFailure.OutOfBounds;
            }

            if (_occupants.TryGetValue(hex, out UnitId occupant) && occupant != ignoringUnit)
            {
                failingHex = hex;
                overlappingUnit = occupant;
                return PlacementFailure.Occupied;
            }
        }

        failingHex = default;
        overlappingUnit = null;
        return PlacementFailure.None;
    }

    private void EnsureFootprintCanBePlaced(UnitId unitId, HexCoord anchor, UnitFootprint footprint, UnitId? ignoringUnit)
    {
        PlacementFailure failure = TryFindPlacementFailure(anchor, footprint, ignoringUnit, out HexCoord hex, out UnitId? occupant);
        switch (failure)
        {
            case PlacementFailure.None:
                return;
            case PlacementFailure.OutOfBounds:
                throw new InvalidOperationException($"Footprint {footprint} for unit {unitId.Value} at {anchor} extends out of bounds at {hex}.");
            case PlacementFailure.Occupied:
                throw new InvalidOperationException($"Footprint {footprint} for unit {unitId.Value} at {anchor} overlaps unit {occupant!.Value.Value} at {hex}.");
            default:
                throw new ArgumentOutOfRangeException(nameof(footprint), failure, "Unknown placement failure.");
        }
    }

    private void WriteFootprint(UnitId unitId, HexCoord anchor, UnitFootprint footprint)
    {
        ImmutableArray<HexCoord> offsets = UnitFootprints.Offsets(footprint);
        for (int i = 0; i < offsets.Length; i++)
        {
            _occupants[anchor.Add(offsets[i])] = unitId;
        }

        _unitPositions[unitId] = anchor;
        _unitFootprints[unitId] = footprint;
    }

    private void ClearFootprint(HexCoord anchor, UnitFootprint footprint)
    {
        ImmutableArray<HexCoord> offsets = UnitFootprints.Offsets(footprint);
        for (int i = 0; i < offsets.Length; i++)
        {
            _occupants.Remove(anchor.Add(offsets[i]));
        }
    }

    private static bool IsBetterAnchor(HexCoord hex, int dist, int prefDist, HexCoord? best, int bestDist, int bestPrefDist) =>
        dist < bestDist ||
        (dist == bestDist && prefDist < bestPrefDist) ||
        (dist == bestDist && prefDist == bestPrefDist && best.HasValue && hex.CompareTo(best.Value) < 0);

    private static KeyNotFoundException MissingUnit(UnitId unitId) =>
        new($"Unit {unitId.Value} is not placed on the battlefield.");
}
