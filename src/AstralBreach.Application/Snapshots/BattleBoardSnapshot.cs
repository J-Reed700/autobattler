using System.Collections.Frozen;
using System.Collections.Immutable;
using AstralBreach.Domain.Primitives;
using AstralBreach.Domain.Spatial;

namespace AstralBreach.Application.Snapshots;

/// <summary>
/// The battlefield's fixed layout: its size, every hex in the grid's own order, and each side's starting
/// zone. None of it changes during a battle. What may happen on a hex right now is asked of the session.
/// </summary>
public sealed class BattleBoardSnapshot
{
    private readonly FrozenSet<HexCoord> _hexSet;
    private readonly FrozenSet<HexCoord> _playerStartingZone;
    private readonly FrozenSet<HexCoord> _enemyStartingZone;

    private BattleBoardSnapshot(IHexGridReadOnly grid)
    {
        Columns = grid.Columns;
        Rows = grid.Rows;
        Hexes = grid.AllHexes.ToImmutableArray();
        _hexSet = grid.AllHexes.ToFrozenSet();
        _playerStartingZone = grid.AllHexes.Where(h => grid.IsInStartingZone(Faction.Player, h)).ToFrozenSet();
        _enemyStartingZone = grid.AllHexes.Where(h => grid.IsInStartingZone(Faction.Enemy, h)).ToFrozenSet();
    }

    public int Columns { get; }

    public int Rows { get; }

    /// <summary>Every hex on the board, in the grid's order.</summary>
    public IReadOnlyList<HexCoord> Hexes { get; }

    public bool IsInBounds(HexCoord hex) => _hexSet.Contains(hex);

    public bool IsInStartingZone(Faction faction, HexCoord hex) => faction switch
    {
        Faction.Player => _playerStartingZone.Contains(hex),
        Faction.Enemy => _enemyStartingZone.Contains(hex),
        _ => throw new ArgumentOutOfRangeException(nameof(faction), faction, "Unknown faction.")
    };

    internal static BattleBoardSnapshot Of(IHexGridReadOnly grid)
    {
        ArgumentNullException.ThrowIfNull(grid);
        return new BattleBoardSnapshot(grid);
    }
}
