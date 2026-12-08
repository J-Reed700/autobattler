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
    /// The player commander's cosmetic VFX accent when <paramref name="unitId"/> is the commander the snapshot names, or
    /// null: with no snapshot bound no unit is known to be the commander.
    /// </summary>
    public CommanderVfxAccent? CommanderAccentFor(UnitId unitId) =>
        _commanderAccent is { } accent && _snapshot is { } snapshot && snapshot.Commander.UnitId == unitId ? accent : null;
}
