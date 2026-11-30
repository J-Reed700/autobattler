namespace AstralBreach.Domain.Events;

public interface IDomainEvent
{
    int Tick { get; }
    string EventKind { get; }
}
