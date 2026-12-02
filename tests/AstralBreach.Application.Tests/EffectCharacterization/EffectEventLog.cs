using AstralBreach.Domain.Events;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Application.Tests.EffectCharacterization;

/// <summary>
/// Records every event the bus dispatches, in dispatch order. The bus dispatches each queued event to all
/// listeners before the next, so the log holds the full dispatch sequence wherever it sits among the listeners.
/// </summary>
internal sealed class EffectEventLog : IDomainEventListener
{
    private readonly List<IDomainEvent> _events = [];

    public TriggerPriority Priority => TriggerPriority.Innate;

    public bool IsActive => true;

    public IReadOnlyList<IDomainEvent> Events => _events;

    public void OnEvent(IDomainEvent domainEvent) => _events.Add(domainEvent);
}
