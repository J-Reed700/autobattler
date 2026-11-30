using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Run;

/// <summary>Between acts, after a boss before the last: taking the boss's spoils before moving on.</summary>
internal sealed record ActTransitionRoom(ActTransitionState Transition) : RunRoom
{
    public override RunPhase Phase => RunPhase.ActTransition;
}
