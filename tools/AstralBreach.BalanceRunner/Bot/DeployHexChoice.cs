using System.Collections.Immutable;
using AstralBreach.Application.Snapshots;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.BalanceRunner.Bot;

/// <summary>
/// Where the bot deploys: the first open hex of the deployment zone, trying its columns in a preferred order and each
/// column from the middle row outwards, then any open hex of the board in the board's order.
/// </summary>
internal sealed class DeployHexChoice(IPlayerDeployZone zone, BattleBoardSnapshot grid)
{
    /// <summary>The rows of a column from the middle outwards.</summary>
    public static readonly ImmutableArray<int> MiddleFirstRows = [2, 3, 1, 4, 0, 5];

    /// <summary>The deployment zone's columns from the front: for units that fight up close.</summary>
    public static readonly ImmutableArray<int> FrontlineColumns = [2, 1, 0];

    /// <summary>The deployment zone's columns with the middle first: for units that fight from range, and banners.</summary>
    public static readonly ImmutableArray<int> BacklineColumns = [1, 0, 2];

    /// <summary>The first open deploy hex in <paramref name="columns"/> order; null when the deployment zone is full.</summary>
    public HexCoord? FirstOpen(ImmutableArray<int> columns)
    {
        foreach (int col in columns)
        {
            foreach (int row in MiddleFirstRows)
            {
                var hex = HexCoord.FromOffset(col, row);
                if (zone.IsOpen(hex))
                {
                    return hex;
                }
            }
        }

        foreach (HexCoord hex in grid.Hexes)
        {
            if (zone.IsOpen(hex))
            {
                return hex;
            }
        }

        return null;
    }
}
