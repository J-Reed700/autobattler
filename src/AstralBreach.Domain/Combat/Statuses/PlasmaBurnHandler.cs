using AstralBreach.Domain.Combat.Entities;
using AstralBreach.Domain.Events;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Combat.Statuses;

public sealed class PlasmaBurnHandler : IStatusEffectHandler
{
    public const int TickInterval = 20; // Once per second at 20Hz
    public const int DamagePerStack = 3;
    public const int StacksShedPerTick = 1;

    public StatusType Status => StatusType.PlasmaBurn;

    public void OnTick(IBattleCombatContext context, Unit unit, int tick)
    {
        if (tick <= 0 || tick % TickInterval != 0 || !unit.IsAlive)
        {
            return;
        }

        int stacks = unit.Statuses.GetStacks(StatusType.PlasmaBurn);
        if (stacks <= 0)
        {
            return;
        }

        context.DealDamage(null, unit.Id, stacks * DamagePerStack, DamageType.Flux, isAbilityDamage: false);
        unit.Statuses.ConsumeStacks(StatusType.PlasmaBurn, StacksShedPerTick);
    }

    public void OnDomainEvent(IBattleCombatContext context, IDomainEvent domainEvent) { }
}
