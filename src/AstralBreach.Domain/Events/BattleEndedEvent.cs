using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Events;

public readonly record struct BattleEndedEvent(
    int Tick,
    BattleOutcome Outcome,
    int RemainingCommanderHp) : IDomainEvent
{
    public string EventKind => "BattleEnded";
}
