using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Events;

public readonly record struct CommanderDamagedEvent(
    int Tick,
    UnitId CommanderId,
    int HpDamage,
    int RemainingHp) : IDomainEvent
{
    public string EventKind => "CommanderDamaged";
}
