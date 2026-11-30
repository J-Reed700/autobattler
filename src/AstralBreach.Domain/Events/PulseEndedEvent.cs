namespace AstralBreach.Domain.Events;

public readonly record struct PulseEndedEvent(
    int Tick,
    int PulseNumber) : IDomainEvent
{
    public string EventKind => "PulseEnded";
}
