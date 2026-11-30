using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Events;

public readonly record struct HealAppliedEvent(
    int Tick,
    UnitId? SourceId,
    UnitId TargetId,
    int Amount) : IDomainEvent
{
    public string EventKind => "HealApplied";
}
