using AstralBreach.Domain.Combat.Entities;
using AstralBreach.Domain.Combat.Policies;
using AstralBreach.Domain.Primitives;
using AstralBreach.Domain.Spatial;

namespace AstralBreach.Domain.Tests.Combat;

/// <summary>One battlefield on which units are placed and a movement decision is asked for one of them.</summary>
internal sealed class MovementScenario
{
    private readonly BattlefieldGrid _grid = new();
    private readonly MovementPolicyResolver _resolver = new(new AStarHexPathfinder());

    /// <summary>
    /// Puts <paramref name="unit"/> on <paramref name="position"/> and returns the pair the decision calls take.
    /// The position must be free, so a mistyped coordinate fails the test instead of testing another board.
    /// </summary>
    public (Unit Unit, HexCoord Pos) Place(Unit unit, HexCoord position)
    {
        Assert.True(_grid.TryPlace(unit.Id, position));
        return (unit, position);
    }

    /// <summary>
    /// The decision <paramref name="actor"/> makes against <paramref name="target"/>, the only enemy on the board.
    /// <paramref name="allies"/> is every unit on the actor's side, the actor included; it is empty when the actor's
    /// allies do not matter to the policy.
    /// </summary>
    public MovementDecision Decide(
        (Unit Unit, HexCoord Pos) actor,
        (Unit Unit, HexCoord Pos) target,
        IReadOnlyList<(Unit Unit, HexCoord Pos)> allies) =>
        DecideAmong(actor, target, [target], allies);

    /// <summary>The decision <paramref name="actor"/> makes against <paramref name="target"/> with several enemies on the board.</summary>
    public MovementDecision DecideAmong(
        (Unit Unit, HexCoord Pos) actor,
        (Unit Unit, HexCoord Pos) target,
        IReadOnlyList<(Unit Unit, HexCoord Pos)> enemies,
        IReadOnlyList<(Unit Unit, HexCoord Pos)> allies) =>
        _resolver.DecideMove(actor.Unit, actor.Pos, target.Unit, target.Pos, enemies, _grid, allies);
}
