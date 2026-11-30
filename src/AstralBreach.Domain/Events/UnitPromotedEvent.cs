using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Events;

public readonly record struct UnitPromotedEvent(
    int Tick,
    UnitId UnitId,
    int NewTier,
    HexCoord Position) : IDomainEvent
{
    public string EventKind => "UnitPromoted";
}
