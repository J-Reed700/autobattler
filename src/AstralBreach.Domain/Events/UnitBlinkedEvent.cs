using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Events;

public readonly record struct UnitBlinkedEvent(
    int Tick,
    UnitId UnitId,
    HexCoord From,
    HexCoord To) : IDomainEvent
{
    public string EventKind => "UnitBlinked";
}
