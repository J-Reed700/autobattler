using AstralBreach.Application.Snapshots;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Client.Scenes.Board.Effects;

/// <summary>One batch of battle events being shown, and what its effects share: the units on the board and the snapshot after the batch.</summary>
internal sealed class EffectBatch
{
    private readonly BattleSnapshot? _snapshot;

    public EffectBatch(IBoardUnits units, BattleSnapshot? snapshot)
    {
        Units = units;
        _snapshot = snapshot;
    }

    public IBoardUnits Units { get; }

    /// <summary>The unit as the snapshot after the batch shows it, or null when it is gone or nothing is bound.</summary>
    public UnitSnapshot? SnapshotOf(UnitId unit) => _snapshot?.Battlefield.Units.FirstOrDefault(u => u.Id == unit);
}
