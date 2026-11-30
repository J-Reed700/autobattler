namespace AstralBreach.Domain.Events;

public interface IDomainEventBus
{
    int MaxEventsPerFlush { get; }
    void RegisterListener(IDomainEventListener listener);
    void UnregisterListener(IDomainEventListener listener);
    void Publish(IDomainEvent domainEvent);
    void Flush();
    IReadOnlyList<IDomainEvent> DrainPendingVisualEvents();
}
