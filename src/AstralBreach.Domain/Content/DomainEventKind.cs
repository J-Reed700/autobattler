namespace AstralBreach.Domain.Content;

/// <summary>
/// A kind of event a content trigger can answer, identified by the type of the event it is. Only the kinds in
/// <c>DomainEventKinds</c> exist, so one that reaches a trigger is known to be an event the battle publishes.
/// </summary>
public sealed class DomainEventKind
{
    internal DomainEventKind(Type eventType) => EventType = eventType;

    /// <summary>The name content states the kind by, such as UnitDied.</summary>
    public string Name => EventType.Name[..^"Event".Length];

    /// <summary>The type of the events of this kind.</summary>
    public Type EventType { get; }
}
