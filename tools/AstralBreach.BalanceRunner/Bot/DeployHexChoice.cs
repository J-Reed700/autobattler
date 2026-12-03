using System.Collections.Immutable;
using AstralBreach.Application.Snapshots;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.BalanceRunner.Bot;

/// <summary>
/// Where the bot deploys: the first open hex of the deployment zone, trying its columns in a preferred order and each
/// column from the middle row outwards, then any open hex of the board in the board's order. The rows and columns come
/// from the board the battle is played on and the zone it gives the player.
/// </summary>
internal sealed class DeployHexChoice(IPlayerDeployZone zone, BattleBoardSnapshot grid)
{
    private readonly ImmutableArray<int> _zoneColumns = ZoneColumns(grid);

    /// <summary>The rows of a column from the middle outwards, the upper of the two middle rows first.</summary>
    public ImmutableArray<int> MiddleFirstRows { get; } =
        [.. Enumerable.Range(0, grid.Rows).OrderBy(row => Math.Abs((2 * row) - (grid.Rows - 1))).ThenBy(row => row)];

    /// <summary>The deployment zone's columns from the front: for units that fight up close.</summary>
    public ImmutableArray<int> FrontlineColumns => [.. _zoneColumns.OrderByDescending(col => col)];

    /// <summary>The deployment zone's columns with the middle first: for units that fight from range, and banners.</summary>
    public ImmutableArray<int> BacklineColumns =>
        [.. _zoneColumns.OrderBy(col => Math.Abs((2 * col) - (_zoneColumns[0] + _zoneColumns[^1]))).ThenBy(col => col)];

    /// <summary>Where a frontline unit would go first: the front column's middle hex, which a full zone still aims at.</summary>
    public HexCoord FullZoneAim => HexCoord.FromOffset(_zoneColumns[^1], MiddleFirstRows[0]);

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

    private static ImmutableArray<int> ZoneColumns(BattleBoardSnapshot grid) =>
        [.. grid.Hexes.Where(hex => grid.IsInStartingZone(Faction.Player, hex)).Select(hex => hex.ToOffset().Col).Distinct().Order()];
}
