using AstralBreach.Domain.Primitives;
using AstralBreach.Domain.Spatial;

namespace AstralBreach.Domain.Combat.Policies;

/// <summary>
/// Picks the policy that decides a unit's move from its class and movement archetype. It also owns the rule that
/// an immobile or frozen unit stays put, so no individual policy needs to check for it.
/// </summary>
public sealed class MovementPolicyResolver : IMovementPolicy
{
    private readonly CommanderBacklineMovementPolicy _commander;
    private readonly ApproachTargetMovementPolicy _approach;
    private readonly BulwarkMovementPolicy _bulwark;
    private readonly PhaseStalkerMovementPolicy _phaseStalker;
    private readonly SkirmisherMovementPolicy _skirmisher;

    public MovementPolicyResolver(IHexPathfinder pathfinder)
    {
        ArgumentNullException.ThrowIfNull(pathfinder);

        _commander = new CommanderBacklineMovementPolicy(pathfinder);
        _approach = new ApproachTargetMovementPolicy(pathfinder);
        _bulwark = new BulwarkMovementPolicy(pathfinder, _approach);
        _phaseStalker = new PhaseStalkerMovementPolicy(_approach);
        _skirmisher = new SkirmisherMovementPolicy(_approach);
    }

    public MovementDecision DecideMove(MovementSituation situation)
    {
        ArgumentNullException.ThrowIfNull(situation);

        var actor = situation.Actor.Unit;
        if (actor.IsImmobile || actor.Statuses.IsFrozen)
        {
            return MovementDecision.Stay;
        }

        return actor.IsCommander
            ? _commander.DecideMove(situation)
            : PolicyFor(actor.Definition.Profile.MovementArchetype).DecideMove(situation);
    }

    private IMovementPolicy PolicyFor(MovementArchetype archetype) => archetype switch
    {
        MovementArchetype.Vanguard => _approach,
        MovementArchetype.Bulwark => _bulwark,
        MovementArchetype.Swarm => _approach,
        MovementArchetype.PhaseStalker => _phaseStalker,
        MovementArchetype.Skirmisher => _skirmisher,
        // An Anchor is immobile, so DecideMove returns before it asks for a policy.
        MovementArchetype.Anchor => throw new InvalidOperationException(
            $"{archetype} units are immobile and never reach a movement policy."),
        _ => throw new ArgumentOutOfRangeException(nameof(archetype), archetype, "No movement policy is mapped for this archetype.")
    };
}
