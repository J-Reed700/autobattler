using AstralBreach.Domain.Combat.Entities;
using AstralBreach.Domain.Events;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Combat.Statuses;

public sealed class PlasmaBurnHandler : IStatusEffectHandler
{
    /// <summary>The ticks between one burn and the next.</summary>
    public static readonly int TickInterval = BattleTempo.Ticks(1.0);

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

        context.DealDamage(null, unit.Id, stacks * DamagePerStack, DamageType.Flux, DamageOrigin.PlasmaBurn);
        unit.ConsumeStatusStacks(StatusType.PlasmaBurn, StacksShedPerTick);
    }

    public void OnDomainEvent(IBattleCombatContext context, IDomainEvent domainEvent) { }
}
