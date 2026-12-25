using AstralBreach.Domain.Primitives;
using AstralBreach.Domain.Spatial;

namespace AstralBreach.Domain.Battle.Movement;

/// <summary>
/// Walks step-by-step from an origin toward a target hex through open in-bounds neighbors, preferring the neighbor
/// that brings the unit closest and breaking equal distances by lowest coordinate.
/// </summary>
public static class DashPath
{
    public static HexCoord Landing(
        HexCoord origin,
        HexCoord towardHex,
        int maxSteps,
        Func<HexCoord, bool> isInBounds,
        Func<HexCoord, bool> isOccupied,
        int stopWithinDistance = 0)
    {
        ArgumentNullException.ThrowIfNull(isInBounds);
        ArgumentNullException.ThrowIfNull(isOccupied);
        ArgumentOutOfRangeException.ThrowIfNegative(stopWithinDistance);

        HexCoord current = origin;
        for (int step = 0; step < maxSteps && current.DistanceTo(towardHex) > stopWithinDistance; step++)
        {
            if (BestOpenStepToward(current, towardHex, isInBounds, isOccupied) is not { } next)
            {
                break;
            }

            current = next;
        }

        return current;
    }

    /// <summary>The open in-bounds neighbour of <paramref name="current"/> closest to <paramref name="towardHex"/> on <paramref name="grid"/>, lowest of equals; null when none is closer.</summary>
    public static HexCoord? BestOpenStepToward(HexCoord current, HexCoord towardHex, IHexGridReadOnly grid)
    {
        ArgumentNullException.ThrowIfNull(grid);

        HexCoord? best = null;
        int bestDistance = current.DistanceTo(towardHex);
        foreach (HexCoord neighbour in current.GetNeighbors())
        {
            if (!grid.IsInBounds(neighbour) || grid.IsOccupied(neighbour))
            {
                continue;
            }

            int distance = neighbour.DistanceTo(towardHex);
            if (distance < bestDistance || (distance == bestDistance && best.HasValue && neighbour.CompareTo(best.Value) < 0))
            {
                best = neighbour;
                bestDistance = distance;
            }
        }

        return best;
    }

    /// <summary>The open in-bounds neighbour of <paramref name="current"/> closest to <paramref name="towardHex"/>, lowest of equals; null when none is closer.</summary>
    public static HexCoord? BestOpenStepToward(
        HexCoord current,
        HexCoord towardHex,
        Func<HexCoord, bool> isInBounds,
        Func<HexCoord, bool> isOccupied)
    {
        ArgumentNullException.ThrowIfNull(isInBounds);
        ArgumentNullException.ThrowIfNull(isOccupied);

        HexCoord? best = null;
        int bestDistance = current.DistanceTo(towardHex);
        foreach (HexCoord neighbour in current.GetNeighbors())
        {
            if (!isInBounds(neighbour) || isOccupied(neighbour))
            {
                continue;
            }

            int distance = neighbour.DistanceTo(towardHex);
            if (distance < bestDistance || (distance == bestDistance && best.HasValue && neighbour.CompareTo(best.Value) < 0))
            {
                best = neighbour;
                bestDistance = distance;
            }
        }

        return best;
    }
}
