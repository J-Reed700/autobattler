using AstralBreach.Domain.Combat.Entities;
using AstralBreach.Domain.Events;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Combat.Statuses;

public sealed class RiftBleedHandler : IStatusEffectHandler
{
    public const int DamagePerStack = 2;
    public const int StacksShedPerTrigger = 1;

    public StatusType Status => StatusType.RiftBleed;

    public void OnTick(IBattleCombatContext context, Unit unit, int tick) { }

    public void OnDomainEvent(IBattleCombatContext context, IDomainEvent domainEvent)
    {
        UnitId? afflictedId = domainEvent switch
        {
            UnitMovedEvent moved => moved.UnitId,
            AttackExecutedEvent attack => attack.AttackerId,
            _ => null
        };

        if (!afflictedId.HasValue)
        {
            return;
        }

        Unit unit = context.GetUnit(afflictedId.Value);
        if (!unit.IsAlive)
        {
            return;
        }

        int stacks = unit.Statuses.GetStacks(StatusType.RiftBleed);
        if (stacks > 0)
        {
            context.DealDamage(null, unit.Id, stacks * DamagePerStack, DamageType.True, DamageOrigin.RiftBleed);
            unit.ConsumeStatusStacks(StatusType.RiftBleed, StacksShedPerTrigger);
        }
    }
}
