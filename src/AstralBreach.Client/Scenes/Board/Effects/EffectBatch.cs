using AstralBreach.Application.Snapshots;
using AstralBreach.Domain.Events;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Client.Scenes.Board.Effects;

/// <summary>
/// One batch of battle events being shown, and what its effects share: the units on the board, the snapshot after the
/// batch, which hits were critical, and which shields have already shattered.
/// </summary>
internal sealed class EffectBatch
{
    private readonly HashSet<(int Tick, UnitId SourceId, UnitId TargetId)> _criticalHits = [];
    private readonly HashSet<UnitId> _brokenShields = [];
    private readonly BattleSnapshot? _snapshot;

    public EffectBatch(IReadOnlyList<IDomainEvent> events, IBoardUnits units, BattleSnapshot? snapshot)
    {
        Units = units;
        _snapshot = snapshot;

        // The damage an attack deals arrives as its own event, which doesn't say the hit was critical.
        foreach (IDomainEvent ev in events)
        {
            if (ev is AttackExecutedEvent { IsCritical: true } attack)
            {
                _criticalHits.Add((attack.Tick, attack.AttackerId, attack.TargetId));
            }
        }
    }

    public IBoardUnits Units { get; }

    public bool IsCriticalHit(int tick, UnitId source, UnitId target) => _criticalHits.Contains((tick, source, target));

    /// <summary>Whether the unit's shield already shattered earlier in this batch, so it shatters on screen only once.</summary>
    public bool IsShieldBroken(UnitId unit) => _brokenShields.Contains(unit);

    public void BreakShield(UnitId unit) => _brokenShields.Add(unit);

    /// <summary>The unit as the snapshot after the batch shows it, or null when it is gone or nothing is bound.</summary>
    public UnitSnapshot? SnapshotOf(UnitId unit) => _snapshot?.Battlefield.Units.FirstOrDefault(u => u.Id == unit);
}
