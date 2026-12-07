using AstralBreach.Application.Snapshots;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Client.Scenes.Board.Effects;

/// <summary>
/// One batch of battle events being shown, and what its effects share: the units on the board, the snapshot after the
/// batch, and any equipped cosmetic accent colors on the player's commander.
/// </summary>
internal sealed class EffectBatch
{
    private readonly BattleSnapshot? _snapshot;
    private readonly CommanderVfxAccent? _commanderAccent;

    public EffectBatch(IBoardUnits units, BattleSnapshot? snapshot, CommanderVfxAccent? commanderAccent)
    {
        Units = units;
        _snapshot = snapshot;
        _commanderAccent = commanderAccent;
    }

    public IBoardUnits Units { get; }

    /// <summary>The unit as the snapshot after the batch shows it, or null when it is gone or nothing is bound.</summary>
    public UnitSnapshot? SnapshotOf(UnitId unit) => _snapshot?.Battlefield.Units.FirstOrDefault(u => u.Id == unit);

    /// <summary>
    /// The player commander's cosmetic VFX accent when <paramref name="unitId"/> is the player commander, or null.
    /// </summary>
    public CommanderVfxAccent? CommanderAccentFor(UnitId unitId)
    {
        if (_commanderAccent is not { } accent)
        {
            return null;
        }

        if (_snapshot is not null)
        {
            return _snapshot.Commander.UnitId == unitId ? accent : null;
        }

        return Units.TryGetStandee(unitId, out BoardUnit unit)
            && unit.Snapshot.Faction == Faction.Player
            && unit.Snapshot.Profile.UnitClass == UnitClass.Commander
            ? accent
            : null;
    }
}
