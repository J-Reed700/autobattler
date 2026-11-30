using AstralBreach.Domain.Combat.Entities;
using AstralBreach.Domain.Primitives;
using AstralBreach.Domain.Spatial;

namespace AstralBreach.Domain.Combat.Policies;

public sealed class MovementPolicyResolver : IMovementPolicyResolver
{
    private readonly IHexPathfinder _pathfinder;
    private readonly Dictionary<MovementArchetype, IMovementPolicy> _policies;
    private readonly IMovementPolicy _fallback = new VanguardMovementPolicy();
    private readonly CommanderBacklineMovementPolicy _commanderPolicy = new();

    public MovementPolicyResolver(IHexPathfinder pathfinder, IEnumerable<IMovementPolicy>? policies = null)
    {
        _pathfinder = pathfinder ?? throw new ArgumentNullException(nameof(pathfinder));

        IEnumerable<IMovementPolicy> source = policies ??
        [
            new VanguardMovementPolicy(),
            new BulwarkMovementPolicy(),
            new SwarmMovementPolicy(),
            new AnchorMovementPolicy(),
            new PhaseStalkerMovementPolicy(),
            new SkirmisherMovementPolicy()
        ];

        _policies = source.ToDictionary(p => p.Archetype);
    }

    public MovementDecision DecideMove(
        Unit actor,
        HexCoord actorPos,
        Unit target,
        HexCoord targetPos,
        IReadOnlyList<(Unit Unit, HexCoord Pos)> enemies,
        IHexGridReadOnly grid,
        IReadOnlyList<(Unit Unit, HexCoord Pos)>? allies = null)
    {
        ArgumentNullException.ThrowIfNull(actor);
        if (actor.IsImmobile || actor.Statuses.IsFrozen)
        {
            return MovementDecision.Stay;
        }

        if (actor.IsCommander)
        {
            return _commanderPolicy.DecideMove(actor, actorPos, target, targetPos, enemies, grid, _pathfinder, allies);
        }

        IMovementPolicy policy = _policies.TryGetValue(actor.Definition.MovementArchetype, out IMovementPolicy? found)
            ? found
            : _fallback;

        return policy.DecideMove(actor, actorPos, target, targetPos, enemies, grid, _pathfinder, allies);
    }
}
