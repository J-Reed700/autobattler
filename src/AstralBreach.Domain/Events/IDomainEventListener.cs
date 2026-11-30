using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Events;

public interface IDomainEventListener
{
    TriggerPriority Priority { get; }
    bool IsActive { get; }
    void OnEvent(IDomainEvent domainEvent);
}
