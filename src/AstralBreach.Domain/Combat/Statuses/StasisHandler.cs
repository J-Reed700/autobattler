using AstralBreach.Domain.Combat.Entities;
using AstralBreach.Domain.Events;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Combat.Statuses;

public sealed class StasisHandler : IStatusEffectHandler
{
    public StatusType Status => StatusType.Stasis;

    public void OnTick(IBattleCombatContext context, Unit unit, int tick)
    {
        unit.Statuses.TickFreeze();
    }

    public void OnDomainEvent(IBattleCombatContext context, IDomainEvent domainEvent) { }
}
