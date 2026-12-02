using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Events;

public readonly record struct AbilityCastEvent(
    int Tick,
    UnitId CasterId,
    AbilityDefId AbilityId,
    UnitId? PrimaryTargetId) : IDomainEvent
{
    public string EventKind => "AbilityCast";
}
