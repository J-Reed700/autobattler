using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Events;

public readonly record struct UnitMovedEvent(
    int Tick,
    UnitId UnitId,
    HexCoord From,
    HexCoord To) : IDomainEvent
{
    public string EventKind => "UnitMoved";
}
