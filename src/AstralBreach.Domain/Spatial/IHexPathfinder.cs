using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Spatial;

public interface IHexPathfinder
{
    /// <summary>
    /// Returns the immediate next open hex step from <paramref name="start"/> toward getting within
    /// <paramref name="desiredRange"/> of <paramref name="goal"/>, or null if unreachable or already in range.
    /// </summary>
    HexCoord? FindNextStep(IHexGridReadOnly grid, HexCoord start, HexCoord goal, int desiredRange);
}
