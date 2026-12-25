using AstralBreach.Domain.Combat.Entities;
using AstralBreach.Domain.Events;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Combat.Statuses;

/// <summary>
/// Overload: next ability hit consumes Overload stacks to arc Flux damage to adjacent allies of the target,
/// up to <see cref="MaxArcTargets"/>.
/// </summary>
public sealed class OverloadHandler : IStatusEffectHandler
{
    public const int ArcDamagePerStack = 8;
    public const int MaxArcTargets = 2;

    public StatusType Status => StatusType.Overload;

    public void OnTick(IStatusCombatContext context, Unit unit, int tick) { }

    public void OnDomainEvent(IStatusCombatContext context, IDomainEvent domainEvent)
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
        IReadOnlyList<Unit> neighbours = context.LivingNeighbours(targetPos, target.Faction);
        int count = Math.Min(MaxArcTargets, neighbours.Count);
        for (int i = 0; i < count; i++)
        {
            // An arc is not ability damage, so it cannot set Overload arcing again.
            context.DealDamage(dmg.SourceId, neighbours[i].Id, arcDamage, DamageType.Flux, DamageOrigin.OverloadArc);
        }
    }
}
