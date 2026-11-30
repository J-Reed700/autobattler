using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Spatial;

/// <summary>
/// Deterministic A* pathfinder with stable coordinate tie-breaking so simulations never drift.
/// </summary>
public sealed class AStarHexPathfinder : IHexPathfinder
{
    public HexCoord? FindNextStep(IHexGridReadOnly grid, HexCoord start, HexCoord goal, int desiredRange)
    {
        ArgumentNullException.ThrowIfNull(grid);

        return start.DistanceTo(goal) <= desiredRange
            ? null
            : HexPathSearch.FirstStep(grid, start, goal, desiredRange);
    }
}
