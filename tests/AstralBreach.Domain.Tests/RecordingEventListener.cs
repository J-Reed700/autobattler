using AstralBreach.Domain.Events;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Tests;

/// <summary>
/// Records every event a bus dispatches, in dispatch order, for tests that assert on what happened.
/// The production bus keeps no history, so tests that need one register this listener.
/// </summary>
internal sealed class RecordingEventListener : IDomainEventListener
{
    private readonly List<IDomainEvent> _events = [];

    public TriggerPriority Priority => TriggerPriority.Global;
    public bool IsActive => true;
    public IReadOnlyList<IDomainEvent> Events => _events;

    public static RecordingEventListener AttachTo(IDomainEventBus bus)
    {
        var listener = new RecordingEventListener();
        bus.RegisterListener(listener);
        return listener;
    }

    public void OnEvent(IDomainEvent domainEvent) => _events.Add(domainEvent);
}
