using AstralBreach.Domain.Combat.Entities;
using AstralBreach.Domain.Events;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Combat.Statuses;

/// <summary>
/// Overload: next ability hit consumes Overload stacks to arc Flux damage to up to 2 adjacent enemies.
/// </summary>
public sealed class OverloadHandler : IStatusEffectHandler
{
    public const int ArcDamagePerStack = 8;
    public const int MaxArcTargets = 2;

    public StatusType Status => StatusType.Overload;

    public void OnTick(IBattleCombatContext context, Unit unit, int tick) { }

    public void OnDomainEvent(IBattleCombatContext context, IDomainEvent domainEvent)
    {
        if (domainEvent is not DamageDealtEvent dmg || !dmg.Damage.IsAbilityDamage)
        {
            return;
        }

        Unit? target = context.GetUnit(dmg.TargetId);
        if (target is null)
        {
            return;
        }

        int stacks = target.Statuses.ConsumeAll(StatusType.Overload);
        if (stacks <= 0)
        {
            return;
        }

        // Use TargetPosition captured on the event so Overload still arcs if the ability killed the target.
        HexCoord targetPos = dmg.TargetPosition;

        int arcDamage = stacks * ArcDamagePerStack;
        var adjacentAlliesOfTarget = context.Grid.GetValidNeighbors(targetPos)
            .Select(context.Grid.GetOccupant)
            .Where(id => id.HasValue)
            .Select(id => context.GetUnit(id!.Value))
            .Where(u => u is not null && u.IsAlive && u.Faction == target.Faction)
            .OrderBy(u => u!.Id)
            .Take(MaxArcTargets)
            .ToList();

        foreach (Unit? arcTarget in adjacentAlliesOfTarget)
        {
            // Non-ability flag prevents infinite Overload ping-pong chains.
            context.DealDamage(dmg.SourceId, arcTarget!.Id, arcDamage, DamageType.Flux, isAbilityDamage: false);
        }
    }
}
