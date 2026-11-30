using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Events;

public readonly record struct UnitDiedEvent(
    int Tick,
    UnitId UnitId,
    UnitId? KillerId,
    Faction Faction,
    HexCoord LastPosition) : IDomainEvent
{
    public string EventKind => "UnitDied";
}
