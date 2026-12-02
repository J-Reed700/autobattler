using AstralBreach.Domain.Combat.Entities;
using AstralBreach.Domain.Events;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Combat.Statuses;

public interface IStatusEffectHandler
{
    StatusType Status { get; }
    void OnTick(IBattleCombatContext context, Unit unit, int tick);
    void OnDomainEvent(IBattleCombatContext context, IDomainEvent domainEvent);
}
