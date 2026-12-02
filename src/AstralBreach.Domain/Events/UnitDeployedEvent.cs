using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Events;

public readonly record struct UnitDeployedEvent(
    int Tick,
    UnitId UnitId,
    UnitDefId UnitDefId,
    Faction Faction,
    HexCoord Position) : IDomainEvent
{
    public string EventKind => "UnitDeployed";
}
