using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Events;

public readonly record struct PolarityShiftedEvent(
    int Tick,
    BattlePolarity NewPolarity,
    int Conduit) : IDomainEvent
{
    public string EventKind => "PolarityShifted";
}
