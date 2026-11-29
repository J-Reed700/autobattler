namespace AstralBreach.Domain.Spatial;

public interface IHexPathfinder
{
    /// <summary>
    /// Returns the immediate next open hex step from <paramref name="start"/> toward getting within
    /// <paramref name="desiredRange"/> of <paramref name="goal"/>, or null if unreachable or already in range.
    /// </summary>
    HexCoord? FindNextStep(IHexGridReadOnly grid, HexCoord start, HexCoord goal, int desiredRange);
}

/// <summary>
/// Deterministic A* pathfinder with stable coordinate tie-breaking so simulations never drift.
/// </summary>
public sealed class AStarHexPathfinder : IHexPathfinder
{
    public HexCoord? FindNextStep(IHexGridReadOnly grid, HexCoord start, HexCoord goal, int desiredRange)
    {
        ArgumentNullException.ThrowIfNull(grid);

        if (start.DistanceTo(goal) <= desiredRange)
        {
            return null;
        }

        var openSet = new PriorityQueue<HexCoord, (int F, int H, int R, int Q)>();
        var cameFrom = new Dictionary<HexCoord, HexCoord>();
        var gScore = new Dictionary<HexCoord, int> { [start] = 0 };
        var closed = new HashSet<HexCoord>();

        int startH = Math.Max(0, start.DistanceTo(goal) - desiredRange);
        openSet.Enqueue(start, (startH, startH, start.R, start.Q));

        HexCoord? bestReached = null;
        int bestReachedDist = start.DistanceTo(goal);

        while (openSet.Count > 0)
        {
            HexCoord current = openSet.Dequeue();
            if (!closed.Add(current))
            {
                continue;
            }

            int distToGoal = current.DistanceTo(goal);
            if (current != start && distToGoal <= desiredRange)
            {
                return ReconstructFirstStep(cameFrom, start, current);
            }

            if (current != start &&
                (distToGoal < bestReachedDist ||
                 (distToGoal == bestReachedDist && bestReached.HasValue && current.CompareTo(bestReached.Value) < 0)))
            {
                bestReachedDist = distToGoal;
                bestReached = current;
            }

            int currentG = gScore[current];
            foreach (HexCoord neighbor in grid.GetValidNeighbors(current))
            {
                if (closed.Contains(neighbor) || grid.IsOccupied(neighbor))
                {
                    continue;
                }

                int tentativeG = currentG + 1;
                if (!gScore.TryGetValue(neighbor, out int existingG) || tentativeG < existingG)
                {
                    cameFrom[neighbor] = current;
                    gScore[neighbor] = tentativeG;
                    int h = Math.Max(0, neighbor.DistanceTo(goal) - desiredRange);
                    openSet.Enqueue(neighbor, (tentativeG + h, h, neighbor.R, neighbor.Q));
                }
            }
        }

        // If exact range tile is blocked by frontline crowd, advance toward the closest reachable hex.
        return bestReached.HasValue ? ReconstructFirstStep(cameFrom, start, bestReached.Value) : null;
    }

    private static HexCoord ReconstructFirstStep(
        Dictionary<HexCoord, HexCoord> cameFrom,
        HexCoord start,
        HexCoord target)
    {
        HexCoord cursor = target;
        while (cameFrom.TryGetValue(cursor, out HexCoord parent) && parent != start)
        {
            cursor = parent;
        }

        return cursor;
    }
}
