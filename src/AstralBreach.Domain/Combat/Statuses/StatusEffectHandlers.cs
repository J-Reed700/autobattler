using AstralBreach.Domain.Combat.Entities;
using AstralBreach.Domain.Events;
using AstralBreach.Domain.Primitives;
using AstralBreach.Domain.Spatial;

namespace AstralBreach.Domain.Combat.Statuses;

public interface IStatusEffectHandler
{
    StatusType Status { get; }
    void OnTick(IBattleCombatContext context, Unit unit, int tick);
    void OnDomainEvent(IBattleCombatContext context, IDomainEvent domainEvent);
}

public sealed class PlasmaBurnHandler : IStatusEffectHandler
{
    public const int TickInterval = 20; // Once per second at 20Hz
    public const int DamagePerStack = 3;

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
        unit.Statuses.ConsumeStacks(StatusType.PlasmaBurn, 1);
    }

    public void OnDomainEvent(IBattleCombatContext context, IDomainEvent domainEvent) { }
}

public sealed class RiftBleedHandler : IStatusEffectHandler
{
    public const int DamagePerStack = 2;

    public StatusType Status => StatusType.RiftBleed;

    public void OnTick(IBattleCombatContext context, Unit unit, int tick) { }

    public void OnDomainEvent(IBattleCombatContext context, IDomainEvent domainEvent)
    {
        UnitId? afflictedId = domainEvent switch
        {
            UnitMovedEvent moved => moved.UnitId,
            AttackExecutedEvent attack => attack.AttackerId,
            _ => null
        };

        if (!afflictedId.HasValue)
        {
            return;
        }

        Unit? unit = context.GetUnit(afflictedId.Value);
        if (unit is null || !unit.IsAlive)
        {
            return;
        }

        int stacks = unit.Statuses.GetStacks(StatusType.RiftBleed);
        if (stacks > 0)
        {
            context.DealDamage(null, unit.Id, stacks * DamagePerStack, DamageType.True, isAbilityDamage: false);
            unit.Statuses.ConsumeStacks(StatusType.RiftBleed, 1);
        }
    }
}

public sealed class StasisHandler : IStatusEffectHandler
{
    public StatusType Status => StatusType.Stasis;

    public void OnTick(IBattleCombatContext context, Unit unit, int tick)
    {
        unit.Statuses.TickFreeze();
    }

    public void OnDomainEvent(IBattleCombatContext context, IDomainEvent domainEvent) { }
}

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
        if (domainEvent is not DamageDealtEvent dmg || !dmg.IsAbilityDamage)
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

/// <summary>
/// Event-bus bridge registering all IStatusEffectHandler strategies cleanly under TriggerPriority.Status.
/// </summary>
public sealed class StatusEventListener : IDomainEventListener
{
    private readonly IBattleCombatContext _context;
    private readonly IReadOnlyList<IStatusEffectHandler> _handlers;

    public StatusEventListener(IBattleCombatContext context, IReadOnlyList<IStatusEffectHandler> handlers)
    {
        _context = context ?? throw new ArgumentNullException(nameof(context));
        _handlers = handlers ?? throw new ArgumentNullException(nameof(handlers));
    }

    public TriggerPriority Priority => TriggerPriority.Status;
    public bool IsActive => true;

    public void OnEvent(IDomainEvent domainEvent)
    {
        for (int i = 0; i < _handlers.Count; i++)
        {
            _handlers[i].OnDomainEvent(_context, domainEvent);
        }
    }
}
