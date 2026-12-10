using AstralBreach.Domain.Combat.Entities;
using AstralBreach.Domain.Combat.Policies;
using AstralBreach.Domain.Combat.Threat;
using AstralBreach.Domain.Primitives;
using AstralBreach.Domain.Spatial;

namespace AstralBreach.Domain.Tests.Combat;

/// <summary>What a movement situation, and the resolvers that read it, refuse to be built or called with.</summary>
public sealed class MovementSituationTests
{
    private static PolicyUnitBuilder NewUnit(int id, Faction faction) => new(id, faction);

    private static PositionedUnit At(int id, Faction faction, int col, int row) =>
        new(NewUnit(id, faction).Build(), HexCoord.FromOffset(col, row));

    [Fact]
    public void AlliesContainingTheActorAreRejected()
    {
        PositionedUnit actor = At(1, Faction.Player, 0, 2);
        PositionedUnit enemy = At(2, Faction.Enemy, 4, 2);

        Assert.Throws<ArgumentException>(() => new MovementSituation(actor, enemy, [enemy], [actor], new BattlefieldGrid(BattlefieldLayout.Standard7x6), EmptyThreatTable.Instance));
    }

    [Fact]
    public void AlliesContainingTheActorAreRejectedEvenAtAnotherPosition()
    {
        PositionedUnit actor = At(1, Faction.Player, 0, 2);
        PositionedUnit enemy = At(2, Faction.Enemy, 4, 2);
        var actorElsewhere = new PositionedUnit(actor.Unit, HexCoord.FromOffset(1, 1));

        Assert.Throws<ArgumentException>(() => new MovementSituation(actor, enemy, [enemy], [actorElsewhere], new BattlefieldGrid(BattlefieldLayout.Standard7x6), EmptyThreatTable.Instance));
    }

    [Fact]
    public void ATargetThatIsNotAmongTheEnemiesIsRejected()
    {
        PositionedUnit actor = At(1, Faction.Player, 0, 2);
        PositionedUnit enemy = At(2, Faction.Enemy, 4, 2);
        PositionedUnit stranger = At(3, Faction.Enemy, 5, 2);

        Assert.Throws<ArgumentException>(() => new MovementSituation(actor, stranger, [enemy], [], new BattlefieldGrid(BattlefieldLayout.Standard7x6), EmptyThreatTable.Instance));
    }

    [Fact]
    public void ATargetListedAtAnotherPositionIsRejected()
    {
        PositionedUnit actor = At(1, Faction.Player, 0, 2);
        PositionedUnit enemy = At(2, Faction.Enemy, 4, 2);
        var enemyElsewhere = new PositionedUnit(enemy.Unit, HexCoord.FromOffset(4, 3));

        Assert.Throws<ArgumentException>(() => new MovementSituation(actor, enemyElsewhere, [enemy], [], new BattlefieldGrid(BattlefieldLayout.Standard7x6), EmptyThreatTable.Instance));
    }

    [Fact]
    public void ASituationWhoseTargetIsOneOfSeveralEnemiesIsAccepted()
    {
        PositionedUnit actor = At(1, Faction.Player, 0, 2);
        PositionedUnit near = At(2, Faction.Enemy, 4, 2);
        PositionedUnit far = At(3, Faction.Enemy, 6, 2);
        PositionedUnit ally = At(4, Faction.Player, 0, 3);

        var situation = new MovementSituation(actor, far, [near, far], [ally], new BattlefieldGrid(BattlefieldLayout.Standard7x6), EmptyThreatTable.Instance);

        Assert.Equal(far, situation.Target);
        Assert.Equal([ally], situation.Allies);
    }

    [Fact]
    public void ClearingTheCallersListsAfterConstructionLeavesTheSituationUnchanged()
    {
        PositionedUnit actor = At(1, Faction.Player, 0, 2);
        PositionedUnit enemy = At(2, Faction.Enemy, 4, 2);
        PositionedUnit ally = At(3, Faction.Player, 0, 3);
        var enemies = new List<PositionedUnit> { enemy };
        var allies = new List<PositionedUnit> { ally };
        var situation = new MovementSituation(actor, enemy, enemies, allies, new BattlefieldGrid(BattlefieldLayout.Standard7x6), EmptyThreatTable.Instance);

        enemies.Clear();
        allies.Add(actor);

        Assert.Equal([enemy], situation.Enemies);
        Assert.Equal([ally], situation.Allies);
    }

    [Fact]
    public void ANullEnemyListIsRejected()
    {
        PositionedUnit actor = At(1, Faction.Player, 0, 2);
        PositionedUnit enemy = At(2, Faction.Enemy, 4, 2);

        var thrown = Assert.Throws<ArgumentNullException>(() => new MovementSituation(actor, enemy, null!, [], new BattlefieldGrid(BattlefieldLayout.Standard7x6), EmptyThreatTable.Instance));

        Assert.Equal("Enemies", thrown.ParamName);
    }

    [Fact]
    public void ANullAllyListIsRejected()
    {
        PositionedUnit actor = At(1, Faction.Player, 0, 2);
        PositionedUnit enemy = At(2, Faction.Enemy, 4, 2);

        var thrown = Assert.Throws<ArgumentNullException>(() => new MovementSituation(actor, enemy, [enemy], null!, new BattlefieldGrid(BattlefieldLayout.Standard7x6), EmptyThreatTable.Instance));

        Assert.Equal("Allies", thrown.ParamName);
    }

    [Fact]
    public void ANullGridIsRejected()
    {
        PositionedUnit actor = At(1, Faction.Player, 0, 2);
        PositionedUnit enemy = At(2, Faction.Enemy, 4, 2);

        var thrown = Assert.Throws<ArgumentNullException>(() => new MovementSituation(actor, enemy, [enemy], [], null!, EmptyThreatTable.Instance));

        Assert.Equal("Grid", thrown.ParamName);
    }

    [Fact]
    public void ANullThreatTableIsRejected()
    {
        PositionedUnit actor = At(1, Faction.Player, 0, 2);
        PositionedUnit enemy = At(2, Faction.Enemy, 4, 2);

        var thrown = Assert.Throws<ArgumentNullException>(() => new MovementSituation(actor, enemy, [enemy], [], new BattlefieldGrid(BattlefieldLayout.Standard7x6), null!));

        Assert.Equal("Threat", thrown.ParamName);
    }

    [Fact]
    public void APositionedUnitWithoutAUnitIsRejected()
    {
        Assert.Throws<ArgumentNullException>(() => new PositionedUnit(null!, HexCoord.FromOffset(0, 0)));
    }

    [Fact]
    public void TheMovementResolverRejectsANullPathfinder()
    {
        Assert.Throws<ArgumentNullException>(() => new MovementPolicyResolver(null!));
    }

    [Fact]
    public void TheMovementResolverRejectsANullSituation()
    {
        var resolver = new MovementPolicyResolver(new AStarHexPathfinder());

        Assert.Throws<ArgumentNullException>(() => resolver.DecideMove(null!));
    }

    [Fact]
    public void TheTargetingResolverRejectsANullEnemyList()
    {
        PositionedUnit actor = At(1, Faction.Player, 0, 2);

        var thrown = Assert.Throws<ArgumentNullException>(() =>
            new TargetingPolicyResolver().SelectTarget(TargetingContext.WithoutThreat(actor, null!)));

        Assert.Equal("Enemies", thrown.ParamName);
    }

    [Fact]
    public void TheTargetingResolverFindsNoTargetAmongNoEnemies()
    {
        PositionedUnit actor = At(1, Faction.Player, 0, 2);

        Assert.Null(new TargetingPolicyResolver().SelectTarget(TargetingContext.WithoutThreat(actor, [])));
    }
}
