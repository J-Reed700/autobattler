using AstralBreach.Domain.Combat.Entities;
using AstralBreach.Domain.Events;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Combat.Statuses;

public sealed class StasisHandler : IStatusEffectHandler
{
    public StatusType Status => StatusType.Stasis;

    public void OnTick(IStatusCombatContext context, Unit unit, int tick)
    {
        unit.TickFreeze();
    }

    public void OnDomainEvent(IStatusCombatContext context, IDomainEvent domainEvent) { }
}
