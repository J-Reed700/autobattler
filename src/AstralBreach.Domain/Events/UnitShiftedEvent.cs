using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Events;

public readonly record struct UnitShiftedEvent(
    int Tick,
    UnitId UnitId,
    HexCoord From,
    HexCoord To,
    bool WasForced) : IDomainEvent
{
    public string EventKind => "UnitShifted";
}
