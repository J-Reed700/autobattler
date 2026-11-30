using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Events;

public readonly record struct ManaChangedEvent(
    int Tick,
    UnitId? SourceId,
    UnitId TargetId,
    double Delta,
    double NewMana) : IDomainEvent
{
    public string EventKind => "ManaChanged";
}
