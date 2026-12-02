using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Combat.Policies;

public readonly record struct MovementDecision(MovementActionType Action, HexCoord? Destination = null)
{
    public static MovementDecision Stay => new(MovementActionType.Stay);
    public static MovementDecision StepTo(HexCoord hex) => new(MovementActionType.Step, hex);
    public static MovementDecision BlinkTo(HexCoord hex) => new(MovementActionType.Blink, hex);
    public static MovementDecision RetreatTo(HexCoord hex) => new(MovementActionType.Retreat, hex);
}
