using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Spatial;

public interface IHexPathfinder
{
    /// <summary>
    /// Returns the immediate next open hex step from <paramref name="start"/> on the cheapest path to a hex within
    /// <paramref name="desiredRange"/> of <paramref name="goal"/>, or toward the closest hex reached when no such hex
    /// can be reached. Returns null only when <paramref name="start"/> is already in range, or when no hex closer than
    /// <paramref name="start"/> was reached.
    /// </summary>
    HexCoord? FindNextStep(IHexNavigationGrid grid, HexCoord start, HexCoord goal, int desiredRange);

    /// <summary>
    /// Returns the immediate next open hex step from <paramref name="start"/> on the cheapest path to a hex within
    /// <paramref name="desiredRange"/> of any hex occupied by <paramref name="goalFootprint"/> anchored at
    /// <paramref name="goalAnchor"/>, or toward the closest hex reached when no such hex can be reached.
    /// </summary>
    HexCoord? FindNextStep(IHexNavigationGrid grid, HexCoord start, HexCoord goalAnchor, UnitFootprint goalFootprint, int desiredRange);
}
