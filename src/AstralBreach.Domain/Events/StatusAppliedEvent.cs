using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Events;

public readonly record struct StatusAppliedEvent(
    int Tick,
    UnitId? SourceId,
    UnitId TargetId,
    StatusType Status,
    int StacksAdded,
    bool TriggeredFreeze) : IDomainEvent
{
    public string EventKind => "StatusApplied";
}
