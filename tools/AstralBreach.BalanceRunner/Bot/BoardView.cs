using System.Collections.Immutable;
using AstralBreach.Application.Snapshots;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.BalanceRunner.Bot;

/// <summary>
/// The battle as the bot reads it for one decision: the snapshot, the board's layout, and the units of each side in
/// the snapshot's order (by id), which every ordering the bot makes starts from.
/// </summary>
internal sealed class BoardView
{
    /// <exception cref="InvalidOperationException">The player's commander is not on the board.</exception>
    public BoardView(BattleSnapshot snapshot, BattleBoardSnapshot grid)
    {
        ArgumentNullException.ThrowIfNull(snapshot);
        ArgumentNullException.ThrowIfNull(grid);
        Snapshot = snapshot;
        Grid = grid;
        Allies = [.. snapshot.Battlefield.Units.Where(u => u.Faction == Faction.Player)];
        Enemies = [.. snapshot.Battlefield.Units.Where(u => u.Faction == Faction.Enemy)];
        NonBannerAllies = [.. Allies.Where(u => u.Profile.UnitClass != UnitClass.Banner)];

        // The commander's death ends the battle, and the bot decides only while the battle is in progress.
        Commander = Allies.FirstOrDefault(u => u.Profile.UnitClass == UnitClass.Commander)
            ?? throw new InvalidOperationException("The player's commander is not on the board, so the battle is over and the bot has nothing to decide.");
    }

    public BattleSnapshot Snapshot { get; }

    public BattleBoardSnapshot Grid { get; }

    public ImmutableArray<UnitSnapshot> Allies { get; }

    public ImmutableArray<UnitSnapshot> Enemies { get; }

    /// <summary>The allies that fight: every ally but the banners. It always holds the commander.</summary>
    public ImmutableArray<UnitSnapshot> NonBannerAllies { get; }

    public UnitSnapshot Commander { get; }

    /// <summary>Whether an enemy stands beside the commander.</summary>
    public bool IsCommanderEngaged => Enemies.Any(e => Commander.Position.DistanceTo(e.Position) <= HexRange.Adjacent);

    /// <summary>Whether a unit of either side stands on <paramref name="hex"/>.</summary>
    public bool IsOccupied(HexCoord hex) => Snapshot.Battlefield.UnitAt(hex) is not null;
}
