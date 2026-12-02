using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Events;

public readonly record struct AttackExecutedEvent(
    int Tick,
    UnitId AttackerId,
    UnitId TargetId,
    int Damage,
    bool IsCritical) : IDomainEvent
{
    public string EventKind => "AttackExecuted";
}
