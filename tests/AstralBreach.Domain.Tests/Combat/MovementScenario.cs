using AstralBreach.Domain.Combat.Entities;
using AstralBreach.Domain.Combat.Policies;
using AstralBreach.Domain.Combat.Threat;
using AstralBreach.Domain.Primitives;
using AstralBreach.Domain.Spatial;

namespace AstralBreach.Domain.Tests.Combat;

/// <summary>One battlefield on which units are placed and a movement decision is asked for one of them.</summary>
internal sealed class MovementScenario
{
    private readonly BattlefieldGrid _grid = new(BattlefieldLayout.Standard7x6);
    private readonly MovementPolicyResolver _resolver = new(new AStarHexPathfinder());

    /// <summary>
    /// Puts <paramref name="unit"/> on <paramref name="position"/> and returns the pair the decision calls take.
    /// The position must be free, so a mistyped coordinate fails the test instead of testing another board.
    /// </summary>
    public PositionedUnit Place(Unit unit, HexCoord position)
    {
        Assert.True(_grid.TryPlace(unit.Id, position, UnitFootprint.Single));
        return new PositionedUnit(unit, position);
    }

    /// <summary>
    /// The decision <paramref name="actor"/> makes against <paramref name="target"/>, the only enemy on the board.
    /// <paramref name="allies"/> is the other units on the actor's side, the actor not among them; it is empty when
    /// the actor's allies do not matter to the policy.
    /// </summary>
    public MovementDecision Decide(
        PositionedUnit actor,
        PositionedUnit target,
        IReadOnlyList<PositionedUnit> allies) =>
        DecideAmong(actor, target, [target], allies);

    /// <summary>The decision <paramref name="actor"/> makes against <paramref name="target"/> with several enemies on the board.</summary>
    public MovementDecision DecideAmong(
        PositionedUnit actor,
        PositionedUnit target,
        IReadOnlyList<PositionedUnit> enemies,
        IReadOnlyList<PositionedUnit> allies) =>
        _resolver.DecideMove(new MovementSituation(actor, target, enemies, allies, _grid, EmptyThreatTable.Instance));
}
