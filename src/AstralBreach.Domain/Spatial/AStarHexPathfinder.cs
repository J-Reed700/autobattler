using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Spatial;

/// <summary>
/// Deterministic A* pathfinder with stable coordinate tie-breaking so simulations never drift.
/// </summary>
public sealed class AStarHexPathfinder : IHexPathfinder
{
    public HexCoord? FindNextStep(IHexNavigationGrid grid, HexCoord start, HexCoord goal, int desiredRange) =>
        FindNextStep(grid, start, goal, UnitFootprint.Single, desiredRange);

    public HexCoord? FindNextStep(IHexNavigationGrid grid, HexCoord start, HexCoord goalAnchor, UnitFootprint goalFootprint, int desiredRange)
    {
        ArgumentNullException.ThrowIfNull(grid);
        ArgumentOutOfRangeException.ThrowIfNegative(desiredRange);
        if (!Enum.IsDefined(goalFootprint))
        {
            throw new ArgumentOutOfRangeException(nameof(goalFootprint), goalFootprint, "Undefined unit footprint.");
        }

        return UnitFootprints.DistanceToHex(goalFootprint, goalAnchor, start) <= desiredRange
            ? null
            : HexPathSearch.FirstStep(grid, start, goalAnchor, goalFootprint, desiredRange);
    }
}
