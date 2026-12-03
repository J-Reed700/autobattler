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

        Unit target = context.GetUnit(dmg.TargetId);
        int stacks = target.Statuses.GetStacks(StatusType.Overload);
        if (stacks <= 0)
        {
            return;
        }

        target.ClearStatus(StatusType.Overload);

        // Use TargetPosition captured on the event so Overload still arcs if the ability killed the target.
        HexCoord targetPos = dmg.TargetPosition;

        int arcDamage = stacks * ArcDamagePerStack;
        foreach (Unit arcTarget in context.LivingNeighbours(targetPos, target.Faction).Take(MaxArcTargets))
        {
            // An arc is not ability damage, so it cannot set Overload arcing again.
            context.DealDamage(dmg.SourceId, arcTarget.Id, arcDamage, DamageType.Flux, DamageOrigin.OverloadArc);
        }
    }
}
