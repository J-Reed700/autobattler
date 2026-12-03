using AstralBreach.Domain.Combat.Entities;
using AstralBreach.Domain.Events;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Combat.Statuses;

/// <summary>
/// Blight: reduces healing/shields (enforced in Unit) and detonates for AoE Flux damage on death.
/// </summary>
public sealed class BlightHandler : IStatusEffectHandler
{
    public const int DetonationDamagePerStack = 3;

    public StatusType Status => StatusType.Blight;

    public void OnTick(IBattleCombatContext context, Unit unit, int tick) { }

    public void OnDomainEvent(IBattleCombatContext context, IDomainEvent domainEvent)
    {
        if (domainEvent is not UnitDiedEvent died)
        {
            return;
        }

        Unit deadUnit = context.GetUnit(died.UnitId);
        int stacks = deadUnit.Statuses.GetStacks(StatusType.Blight);
        if (stacks <= 0)
        {
            return;
        }

        deadUnit.ClearStatus(StatusType.Blight);
        int detonationDamage = stacks * DetonationDamagePerStack;
        foreach (Unit victim in context.LivingNeighbours(died.LastPosition, died.Faction))
        {
            context.DealDamage(died.KillerId, victim.Id, detonationDamage, DamageType.Flux, DamageOrigin.BlightDetonation);
        }
    }
}
