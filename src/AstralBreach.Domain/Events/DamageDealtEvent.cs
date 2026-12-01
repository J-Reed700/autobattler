using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Events;

public readonly record struct DamageDealtEvent(
    int Tick,
    UnitId? SourceId,
    UnitId TargetId,
    HexCoord TargetPosition,
    LandedDamage Damage) : IDomainEvent
{
    public string EventKind => "DamageDealt";
}
