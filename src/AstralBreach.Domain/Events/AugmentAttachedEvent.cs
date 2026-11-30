using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Events;

public readonly record struct AugmentAttachedEvent(
    int Tick,
    UnitId TargetUnitId,
    AugmentDefId AugmentId) : IDomainEvent
{
    public string EventKind => "AugmentAttached";
}
