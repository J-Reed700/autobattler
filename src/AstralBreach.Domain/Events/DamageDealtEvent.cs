using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Events;

public readonly record struct DamageDealtEvent(
    int Tick,
    UnitId? SourceId,
    UnitId TargetId,
    HexCoord TargetPosition,
    int FinalAmount,
    int ShieldAbsorbed,
    int HpDamage,
    DamageType DamageType,
    bool IsAbilityDamage) : IDomainEvent
{
    public string EventKind => "DamageDealt";
}
