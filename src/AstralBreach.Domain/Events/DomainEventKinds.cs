using System.Collections.Frozen;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Events;

/// <summary>
/// The kinds of event content triggers can answer, one for each event the battle publishes. Content names a kind by
/// its <see cref="DomainEventKind.Name"/> and is read once at load, so a trigger is matched to an event by type.
/// </summary>
public static class DomainEventKinds
{
    private static readonly FrozenDictionary<Type, Entry> ByType = new[]
    {
        Targeting<AbilityCastEvent>(e => e.CasterId, e => e.PrimaryTargetId),
        Targeting<AttackExecutedEvent>(e => e.AttackerId, e => e.TargetId),
        Targeting<AugmentAttachedEvent>(e => e.TargetUnitId, e => e.TargetUnitId),
        Targeting<DamageDealtEvent>(e => e.TargetId, e => e.TargetId),
        Targeting<ShieldGainedEvent>(e => e.TargetId, e => e.TargetId),
        Targeting<UnitPromotedEvent>(e => e.UnitId, e => e.UnitId),
        Targeting<UnitShiftedEvent>(e => e.UnitId, e => e.UnitId),
        ActorOnly<UnitDeployedEvent>(e => e.UnitId),
        ActorOnly<UnitDespawnedEvent>(e => e.UnitId),
        ActorOnly<UnitDiedEvent>(e => e.UnitId),
        ActorOnly<BossPhaseShiftedEvent>(e => e.BossId),
        Actorless<BattleEndedEvent>(),
        Actorless<CommanderDamagedEvent>(),
        Actorless<HealAppliedEvent>(),
        Actorless<ManaChangedEvent>(),
        Actorless<PolarityShiftedEvent>(),
        Actorless<PulseEndedEvent>(),
        Actorless<PulseStartedEvent>(),
        Actorless<StatusAppliedEvent>(),
        Actorless<UnitBlinkedEvent>(),
        Actorless<UnitMovedEvent>(),
    }.ToFrozenDictionary(entry => entry.Kind.EventType);

    private static readonly FrozenDictionary<string, DomainEventKind> ByName =
        ByType.Values.Select(entry => entry.Kind).ToFrozenDictionary(kind => kind.Name, StringComparer.Ordinal);

    /// <summary>Every kind of event there is.</summary>
    public static IReadOnlyCollection<DomainEventKind> All { get; } = [.. ByType.Values.Select(entry => entry.Kind)];

    /// <summary>The kind named <paramref name="name"/>; none when no event has that name.</summary>
    public static bool TryParse(string name, out DomainEventKind kind) =>
        ByName.TryGetValue(name, out kind!);

    /// <summary>The kind of <typeparamref name="TEvent"/> events.</summary>
    /// <exception cref="InvalidOperationException">The event type has no kind.</exception>
    public static DomainEventKind For<TEvent>()
        where TEvent : IDomainEvent => ForType(typeof(TEvent));

    /// <summary>The kind of the events of <paramref name="eventType"/>.</summary>
    /// <exception cref="InvalidOperationException">The event type has no kind.</exception>
    public static DomainEventKind ForType(Type eventType) => EntryOf(eventType).Kind;

    /// <summary>Whether events of <paramref name="kind"/> are about a unit, which a trigger can be scoped by.</summary>
    public static bool HasActor(DomainEventKind kind) => EntryOf(kind.EventType).Actor is not null;

    /// <summary>The unit <paramref name="domainEvent"/>, an event of <paramref name="kind"/>, is about.</summary>
    /// <exception cref="InvalidOperationException">Events of this kind are about no unit.</exception>
    public static UnitId ActorOf(DomainEventKind kind, IDomainEvent domainEvent) =>
        (EntryOf(kind.EventType).Actor
            ?? throw new InvalidOperationException($"{kind.Name} events name no unit they are about, so no trigger can be scoped by it."))(domainEvent);

    /// <summary>The unit <paramref name="domainEvent"/>, an event of <paramref name="kind"/>, is aimed at, if it is aimed at one.</summary>
    public static UnitId? TargetOf(DomainEventKind kind, IDomainEvent domainEvent) =>
        EntryOf(kind.EventType).Target?.Invoke(domainEvent);

    private static Entry EntryOf(Type eventType) =>
        ByType.TryGetValue(eventType, out Entry? entry)
            ? entry
            : throw new InvalidOperationException($"{eventType.Name} is not a published kind of event.");

    private sealed record Entry(DomainEventKind Kind, Func<IDomainEvent, UnitId>? Actor, Func<IDomainEvent, UnitId?>? Target);

    private static Entry Targeting<TEvent>(Func<TEvent, UnitId> actor, Func<TEvent, UnitId?> target)
        where TEvent : IDomainEvent =>
        new(new DomainEventKind(typeof(TEvent)), e => actor((TEvent)e), e => target((TEvent)e));

    private static Entry ActorOnly<TEvent>(Func<TEvent, UnitId> actor)
        where TEvent : IDomainEvent =>
        new(new DomainEventKind(typeof(TEvent)), e => actor((TEvent)e), Target: null);

    private static Entry Actorless<TEvent>()
        where TEvent : IDomainEvent =>
        new(new DomainEventKind(typeof(TEvent)), Actor: null, Target: null);
}
