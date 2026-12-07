using AstralBreach.Domain.Spatial;

namespace AstralBreach.Domain.Combat.Policies;

/// <summary>Steps toward the target until it is within the actor's attack range.</summary>
public sealed class ApproachTargetMovementPolicy(IHexPathfinder pathfinder) : IMovementPolicy
{
    // The pathfinder returns null when the actor is already within range, so no separate range check is needed.
    public MovementDecision DecideMove(MovementSituation situation) =>
        pathfinder.FindNextStep(
            situation.Grid,
            situation.Actor.Pos,
            situation.Target.Pos,
            situation.Target.Footprint,
            situation.Actor.Unit.Stats.Range) is { } next
            ? MovementDecision.StepTo(next)
            : MovementDecision.Stay;
}
