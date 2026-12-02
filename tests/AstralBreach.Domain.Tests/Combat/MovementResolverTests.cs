using AstralBreach.Domain.Combat.Entities;
using AstralBreach.Domain.Combat.Policies;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Tests.Combat;

/// <summary>Which policy the movement resolver hands each unit to, and who never reaches one.</summary>
public sealed class MovementResolverTests
{
    private static PolicyUnitBuilder NewUnit(int id, Faction faction) => new(id, faction);

    [Fact]
    public void FrozenUnitStaysEvenWhenItsTargetIsOutOfRange()
    {
        var board = new MovementScenario();
        Unit frozenUnit = NewUnit(1, Faction.Player).Moving(MovementArchetype.Vanguard).WithRange(1).Build();
        frozenUnit.Statuses.AddStacks(StatusType.Stasis, 10);
        Assert.True(frozenUnit.Statuses.IsFrozen);
        var actor = board.Place(frozenUnit, HexCoord.FromOffset(0, 2));
        var target = board.Place(NewUnit(2, Faction.Enemy).Build(), HexCoord.FromOffset(5, 2));

        Assert.Equal(MovementActionType.Stay, board.Decide(actor, target, allies: []).Action);
    }

    [Fact]
    public void FrozenCommanderStays()
    {
        var board = new MovementScenario();
        Unit frozenCommander = NewUnit(1, Faction.Player).Moving(MovementArchetype.Skirmisher).OfClass(UnitClass.Commander).WithRange(3).Build();
        frozenCommander.Statuses.AddStacks(StatusType.Stasis, 10);
        Assert.True(frozenCommander.Statuses.IsFrozen);
        var commander = board.Place(frozenCommander, HexCoord.FromOffset(0, 2));
        var enemy = board.Place(NewUnit(2, Faction.Enemy).Build(), HexCoord.FromOffset(6, 2));

        Assert.Equal(MovementActionType.Stay, board.Decide(commander, enemy, allies: []).Action);
    }

    [Theory]
    [InlineData(MovementArchetype.Vanguard)]
    [InlineData(MovementArchetype.Bulwark)]
    [InlineData(MovementArchetype.Swarm)]
    public void ApproachingArchetypesDoNotRetreatFromAnAdjacentTarget(MovementArchetype archetype)
    {
        var board = new MovementScenario();
        var actor = board.Place(NewUnit(1, Faction.Player).Moving(archetype).WithRange(1).Build(), HexCoord.FromOffset(2, 2));
        var enemy = board.Place(NewUnit(2, Faction.Enemy).Build(), HexCoord.FromOffset(3, 2));

        Assert.Equal(MovementActionType.Stay, board.Decide(actor, enemy, allies: []).Action);
    }

    [Fact]
    public void UnmappedArchetypeThrowsNamingIt()
    {
        var board = new MovementScenario();
        var actor = board.Place(NewUnit(1, Faction.Player).Moving((MovementArchetype)999).WithRange(1).Build(), HexCoord.FromOffset(0, 2));
        var enemy = board.Place(NewUnit(2, Faction.Enemy).Build(), HexCoord.FromOffset(5, 2));

        var thrown = Assert.Throws<ArgumentOutOfRangeException>(() => board.Decide(actor, enemy, allies: []));

        Assert.Contains("999", thrown.Message, StringComparison.Ordinal);
    }
}
