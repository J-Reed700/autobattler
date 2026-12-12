using AstralBreach.Domain.Combat.Entities;
using AstralBreach.Domain.Combat.Policies;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Tests.Combat;

/// <summary>Whether a unit can strike another, and the narrowing of a choice to the enemies it can strike.</summary>
public sealed class ReachTests
{
    private static PolicyUnitBuilder NewUnit(int id, Faction faction) => new(id, faction);

    [Fact]
    public void AUnitReachesAnEnemyAtItsRangeButNotOneHexBeyond()
    {
        PositionedUnit actor = new(NewUnit(1, Faction.Player).WithRange(3).Build(), HexCoord.FromOffset(1, 2));
        PositionedUnit atRange = new(NewUnit(2, Faction.Enemy).Build(), HexCoord.FromOffset(4, 2));
        PositionedUnit beyond = new(NewUnit(3, Faction.Enemy).Build(), HexCoord.FromOffset(5, 2));
        Assert.Equal(3, actor.DistanceTo(atRange));

        Assert.True(actor.CanReach(atRange));
        Assert.False(actor.CanReach(beyond));
    }

    [Fact]
    public void TheChoiceNarrowsToTheEnemiesInReachOrStaysWholeWhenNoneIs()
    {
        PositionedUnit actor = new(NewUnit(1, Faction.Player).WithRange(1).Build(), HexCoord.FromOffset(2, 2));
        PositionedUnit beside = new(NewUnit(2, Faction.Enemy).Build(), HexCoord.FromOffset(3, 2));
        PositionedUnit far = new(NewUnit(3, Faction.Enemy).Build(), HexCoord.FromOffset(6, 2));

        Assert.Equal([beside], ReachPreference.InReachOrAll([beside, far], actor.CanReach));
        Assert.Equal([far], ReachPreference.InReachOrAll([far], actor.CanReach));
    }
}
