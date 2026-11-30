namespace AstralBreach.Domain.Events;

public readonly record struct PulseStartedEvent(
    int Tick,
    int PulseNumber) : IDomainEvent
{
    public string EventKind => "PulseStarted";
}
