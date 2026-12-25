using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Spatial;

/// <summary>
/// One A* search from a start toward getting within range of a single- or multi-hex goal, used once. Open hexes are
/// taken lowest estimated total first, then lowest remaining estimate, then by row and column, so equal paths always
/// resolve the same way and simulations never drift.
/// </summary>
internal sealed class HexPathSearch
{
    private readonly IHexNavigationGrid _grid;
    private readonly HexCoord _start;
    private readonly HexCoord _goalAnchor;
    private readonly UnitFootprint _goalFootprint;
    private readonly int _desiredRange;
    private readonly PriorityQueue<HexCoord, (int F, int H, int R, int Q)> _open = new();
    private readonly Dictionary<HexCoord, HexCoord> _cameFrom = [];
    private readonly Dictionary<HexCoord, int> _gScore = [];
    private readonly HashSet<HexCoord> _closed = [];
    private HexCoord? _bestReached;
    private int _bestReachedDistance;

    private HexPathSearch(IHexNavigationGrid grid, HexCoord start, HexCoord goalAnchor, UnitFootprint goalFootprint, int desiredRange)
    {
        _grid = grid;
        _start = start;
        _goalAnchor = goalAnchor;
        _goalFootprint = goalFootprint;
        _desiredRange = desiredRange;
        _bestReachedDistance = DistanceToGoal(start);
    }

    /// <summary>
    /// The first step of the cheapest path from <paramref name="start"/> to a hex within <paramref name="desiredRange"/>
    /// of <paramref name="goalFootprint"/> anchored at <paramref name="goalAnchor"/>, or toward the closest hex the
    /// search reached when no such hex can be reached; null when the search reached no hex closer than the start.
    /// </summary>
    public static HexCoord? FirstStep(
        IHexNavigationGrid grid,
        HexCoord start,
        HexCoord goalAnchor,
        UnitFootprint goalFootprint,
        int desiredRange) =>
        new HexPathSearch(grid, start, goalAnchor, goalFootprint, desiredRange).Run();

    private int DistanceToGoal(HexCoord hex) => UnitFootprints.DistanceToHex(_goalFootprint, _goalAnchor, hex);

    private HexCoord? Run()
    {
        Open(_start, 0);
        while (TryCloseNext(out HexCoord current))
        {
            int distanceToGoal = DistanceToGoal(current);
            if (current != _start && distanceToGoal <= _desiredRange)
            {
                return FirstStepTo(current);
            }

            RecordIfClosest(current, distanceToGoal);
            RelaxNeighbors(current);
        }

        return AdvanceTowardClosestReachable();
    }

    private void Open(HexCoord hex, int g)
    {
        _gScore[hex] = g;
        int h = Math.Max(0, DistanceToGoal(hex) - _desiredRange);
        _open.Enqueue(hex, (g + h, h, hex.R, hex.Q));
    }

    /// <summary>Takes the best open hex not yet closed and closes it; false when none is left.</summary>
    private bool TryCloseNext(out HexCoord current)
    {
        while (_open.TryDequeue(out current, out _))
        {
            if (_closed.Add(current))
            {
                return true;
            }
        }

        return false;
    }

    /// <summary>
    /// Keeps the hex closest to the goal: a strictly closer one replaces it, and among equally close ones the lowest by
    /// row and column wins, once one closer than the start has been found.
    /// </summary>
    private void RecordIfClosest(HexCoord current, int distanceToGoal)
    {
        if (current != _start &&
            (distanceToGoal < _bestReachedDistance ||
             (distanceToGoal == _bestReachedDistance && _bestReached.HasValue && current.CompareTo(_bestReached.Value) < 0)))
        {
            _bestReachedDistance = distanceToGoal;
            _bestReached = current;
        }
    }

    /// <summary>Opens each open, unoccupied neighbor this hex reaches more cheaply, in the grid's neighbor order.</summary>
    private void RelaxNeighbors(HexCoord current)
    {
        int tentativeG = _gScore[current] + 1;
        foreach (HexCoord neighbor in _grid.GetValidNeighbors(current))
        {
            if (_closed.Contains(neighbor) || _grid.IsOccupied(neighbor))
            {
                continue;
            }

            if (!_gScore.TryGetValue(neighbor, out int existingG) || tentativeG < existingG)
            {
                _cameFrom[neighbor] = current;
                Open(neighbor, tentativeG);
            }
        }
    }

    /// <summary>
    /// If exact range tile is blocked by frontline crowd, advance toward the closest reachable hex.
    /// </summary>
    private HexCoord? AdvanceTowardClosestReachable() =>
        _bestReached.HasValue ? FirstStepTo(_bestReached.Value) : null;

    private HexCoord FirstStepTo(HexCoord target)
    {
        HexCoord cursor = target;
        while (_cameFrom.TryGetValue(cursor, out HexCoord parent) && parent != _start)
        {
            cursor = parent;
        }

        return cursor;
    }
}
