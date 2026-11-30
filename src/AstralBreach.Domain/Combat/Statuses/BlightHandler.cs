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

        Unit? deadUnit = context.GetUnit(died.UnitId);
        if (deadUnit is null)
        {
            return;
        }

        int stacks = deadUnit.Statuses.ConsumeAll(StatusType.Blight);
        if (stacks <= 0)
        {
            return;
        }

        int detonationDamage = stacks * DetonationDamagePerStack;
        var nearby = context.Grid.GetValidNeighbors(died.LastPosition)
            .Select(context.Grid.GetOccupant)
            .Where(id => id.HasValue)
            .Select(id => context.GetUnit(id!.Value))
            .Where(u => u is not null && u.IsAlive && u.Faction == died.Faction)
            .OrderBy(u => u!.Id)
            .ToList();

        foreach (Unit? victim in nearby)
        {
            context.DealDamage(died.KillerId, victim!.Id, detonationDamage, DamageType.Flux, isAbilityDamage: false);
        }
    }
}
