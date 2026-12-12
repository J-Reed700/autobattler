using AstralBreach.Domain.Combat.Entities;

namespace AstralBreach.Domain.Combat.Policies;

/// <summary>
/// Lets a targeting role choose only among the enemies the actor can already strike, and among them all only when it
/// can strike none, so a unit fights what is in front of it instead of turning its back to chase a target out of reach.
/// </summary>
internal sealed class ReachFirstTargetingPolicy(ITargetingPolicy role) : ITargetingPolicy
{
    public TargetSelection? SelectTarget(TargetingContext context)
    {
        ArgumentNullException.ThrowIfNull(context);
        PositionedUnit actor = context.Actor;
        return role.SelectTarget(new TargetingContext(
            actor,
            ReachPreference.InReachOrAll(context.Enemies, actor.CanReach),
            context.Allies,
            context.Threat));
    }
}
