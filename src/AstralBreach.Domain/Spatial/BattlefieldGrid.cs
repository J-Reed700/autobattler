using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Spatial;

/// <summary>
/// Encapsulates the 7x6 Left-vs-Right landscape pointy-top hex battlefield and spatial invariants.
/// </summary>
public sealed class BattlefieldGrid : IHexGridReadOnly
{
    public const int DefaultColumns = 7;
    public const int DefaultRows = 6;

    private readonly HashSet<HexCoord> _validHexes = [];
    private readonly List<HexCoord> _orderedHexes = [];
    private readonly Dictionary<HexCoord, UnitId> _occupants = [];
    private readonly Dictionary<UnitId, HexCoord> _unitPositions = [];

    public BattlefieldGrid(int columns = DefaultColumns, int rows = DefaultRows)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(columns, 3);
        ArgumentOutOfRangeException.ThrowIfLessThan(rows, 2);

        Columns = columns;
        Rows = rows;

        for (int row = 0; row < rows; row++)
        {
            for (int col = 0; col < columns; col++)
            {
                var coord = HexCoord.FromOffset(col, row);
                _validHexes.Add(coord);
                _orderedHexes.Add(coord);
            }
        }

        _orderedHexes.Sort();
    }

    public int Columns { get; }
    public int Rows { get; }
    public IReadOnlyCollection<HexCoord> AllHexes => _orderedHexes.AsReadOnly();

    public bool IsInBounds(HexCoord coord) => _validHexes.Contains(coord);

    public bool IsOccupied(HexCoord coord) => _occupants.ContainsKey(coord);

    public UnitId? GetOccupant(HexCoord coord) =>
        _occupants.TryGetValue(coord, out UnitId unitId) ? unitId : null;

    public HexCoord? GetUnitPosition(UnitId unitId) =>
        _unitPositions.TryGetValue(unitId, out HexCoord coord) ? coord : null;

    public IEnumerable<HexCoord> GetValidNeighbors(HexCoord coord)
    {
        foreach (HexCoord neighbor in coord.GetNeighbors())
        {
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
        int playerMaxCol = (Columns / 2) - 1; // col 0..2 on 7-col grid
        int enemyMinCol = Columns - (Columns / 2); // col 4..6 on 7-col grid
        return faction switch
        {
            Faction.Player => col <= playerMaxCol,
            Faction.Enemy => col >= enemyMinCol,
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
        int firstFrontlineCol = (Columns / 2) - 1;
        int lastFrontlineCol = Columns - (Columns / 2);
        return col >= firstFrontlineCol && col <= lastFrontlineCol;
    }

    public bool TryPlace(UnitId unitId, HexCoord coord)
    {
        if (!IsInBounds(coord) || IsOccupied(coord) || _unitPositions.ContainsKey(unitId))
        {
            return false;
        }

        _occupants[coord] = unitId;
        _unitPositions[unitId] = coord;
        return true;
    }

    public bool TryMove(UnitId unitId, HexCoord destination)
    {
        if (!IsInBounds(destination) || IsOccupied(destination))
        {
            return false;
        }

        if (!_unitPositions.TryGetValue(unitId, out HexCoord origin))
        {
            return false;
        }

        _occupants.Remove(origin);
        _occupants[destination] = unitId;
        _unitPositions[unitId] = destination;
        return true;
    }

    public bool TrySwap(UnitId first, UnitId second)
    {
        if (!_unitPositions.TryGetValue(first, out HexCoord posA) ||
            !_unitPositions.TryGetValue(second, out HexCoord posB))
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

        _occupants.Remove(pos);
        return true;
    }

    public HexCoord? FindNearestOpenHex(HexCoord origin, HexCoord? preferCloserTo = null)
    {
        HexCoord? best = null;
        int bestDist = int.MaxValue;
        int bestPrefDist = int.MaxValue;

        foreach (HexCoord hex in _orderedHexes)
        {
            if (IsOccupied(hex))
            {
                continue;
            }

            int dist = origin.DistanceTo(hex);
            int prefDist = preferCloserTo.HasValue ? preferCloserTo.Value.DistanceTo(hex) : 0;

            if (dist < bestDist ||
                (dist == bestDist && prefDist < bestPrefDist) ||
                (dist == bestDist && prefDist == bestPrefDist && best.HasValue && hex.CompareTo(best.Value) < 0))
            {
                best = hex;
                bestDist = dist;
                bestPrefDist = prefDist;
            }
        }

        return best;
    }

    public IReadOnlyList<UnitId> GetAdjacentUnitIds(HexCoord origin)
    {
        var list = new List<UnitId>(6);
        foreach (HexCoord neighbor in GetValidNeighbors(origin))
        {
            if (_occupants.TryGetValue(neighbor, out UnitId unitId))
            {
                list.Add(unitId);
            }
        }

        list.Sort();
        return list;
    }

    public IReadOnlyList<UnitId> GetUnitsWithinRange(HexCoord origin, int range)
    {
        var list = new List<UnitId>();
        foreach (KeyValuePair<UnitId, HexCoord> kvp in _unitPositions)
        {
            if (origin.DistanceTo(kvp.Value) <= range)
            {
                list.Add(kvp.Key);
            }
        }

        list.Sort();
        return list;
    }
}
