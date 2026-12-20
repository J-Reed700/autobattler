using AstralBreach.Domain.Combat.Entities;
using AstralBreach.Domain.Combat.Policies;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Tests.Combat;

/// <summary>The edges of the policy rules: exact ranges, equal distances, and the units a rule must not count.</summary>
public sealed class PolicyBoundaryTests
{
    private static PolicyUnitBuilder NewUnit(int id, Faction faction) => new(id, faction);

    [Theory]
    [InlineData(MovementArchetype.Vanguard)]
    [InlineData(MovementArchetype.Bulwark)]
    [InlineData(MovementArchetype.Swarm)]
    public void ApproachingPoliciesHoldAtExactlyRangeAndStepOneHexFurther(MovementArchetype archetype)
    {
        HexCoord actorPos = HexCoord.FromOffset(0, 2);
        var board = new MovementScenario();
        var actor = board.Place(NewUnit(1, Faction.Player).Moving(archetype).WithRange(2).Build(), actorPos);
        var atRange = board.Place(NewUnit(2, Faction.Enemy).Build(), HexCoord.FromOffset(2, 2));
        Assert.Equal(2, actorPos.DistanceTo(atRange.Pos));

        Assert.Equal(MovementActionType.Stay, board.Decide(actor, atRange, allies: []).Action);

        var board2 = new MovementScenario();
        var actor2 = board2.Place(NewUnit(1, Faction.Player).Moving(archetype).WithRange(2).Build(), actorPos);
        var beyondRange = board2.Place(NewUnit(2, Faction.Enemy).Build(), HexCoord.FromOffset(3, 2));
        Assert.Equal(3, actorPos.DistanceTo(beyondRange.Pos));

        Assert.Equal(MovementActionType.Step, board2.Decide(actor2, beyondRange, allies: []).Action);
    }

    [Fact]
    public void PhaseStalkerBlinksBehindTheLowestIdAmongEquallyFarEnemies()
    {
        var board = new MovementScenario();
        HexCoord stalkerPos = HexCoord.FromOffset(0, 2);
        var stalker = board.Place(NewUnit(1, Faction.Player).Moving(MovementArchetype.PhaseStalker).WithRange(1).Build(), stalkerPos);
        var higherId = board.Place(NewUnit(5, Faction.Enemy).Build(), HexCoord.FromOffset(6, 0));
        var lowerId = board.Place(NewUnit(3, Faction.Enemy).Build(), HexCoord.FromOffset(6, 4));
        Assert.Equal(stalkerPos.DistanceTo(higherId.Pos), stalkerPos.DistanceTo(lowerId.Pos));

        MovementDecision blink = board.DecideAmong(stalker, higherId, [higherId, lowerId], allies: []);

        Assert.Equal(MovementActionType.Blink, blink.Action);
        Assert.Equal(1, blink.Destination!.Value.DistanceTo(lowerId.Pos));
    }

    [Fact]
    public void SkirmisherDoesNotRetreatFromAnEnemyTwoHexesAway()
    {
        var board = new MovementScenario();
        var skirmisher = board.Place(NewUnit(1, Faction.Player).Moving(MovementArchetype.Skirmisher).WithRange(3).Build(), HexCoord.FromOffset(2, 2));
        var enemy = board.Place(NewUnit(2, Faction.Enemy).Build(), HexCoord.FromOffset(4, 2));
        Assert.Equal(2, skirmisher.Pos.DistanceTo(enemy.Pos));

        Assert.Equal(MovementActionType.Stay, board.Decide(skirmisher, enemy, allies: []).Action);
    }

    // Axial hexes. Of the free hexes beside the skirmisher and not beside an enemy, (2,1) comes first in hex order, but only
    // (1,2) and (1,3) keep its target at (-1,4) in range, so it retreats to the lower of those two.
    [Fact]
    public void SkirmisherRetreatsToAHexThatKeepsItsTargetInRange()
    {
        var board = new MovementScenario();
        var skirmisher = board.Place(NewUnit(1, Faction.Player).Moving(MovementArchetype.Skirmisher).WithRange(2).Build(), new HexCoord(2, 2));
        var beside = board.Place(NewUnit(2, Faction.Enemy).Build(), new HexCoord(3, 2));
        var target = board.Place(NewUnit(3, Faction.Enemy).Build(), new HexCoord(-1, 4));

        MovementDecision decision = board.DecideAmong(skirmisher, target, [beside, target], allies: []);

        Assert.Equal(MovementDecision.RetreatTo(new HexCoord(1, 2)), decision);
    }

    [Fact]
    public void SkirmisherHoldsWhenEveryOpenRetreatHexStaysNextToAnEnemy()
    {
        var board = new MovementScenario();
        HexCoord center = HexCoord.FromOffset(3, 2);
        var skirmisher = board.Place(NewUnit(1, Faction.Player).Moving(MovementArchetype.Skirmisher).WithRange(3).Build(), center);
        List<HexCoord> ring = center.GetNeighbors().ToList();
        var enemies = new List<PositionedUnit>();
        for (int i = 0; i < ring.Count - 1; i++)
        {
            enemies.Add(board.Place(NewUnit(10 + i, Faction.Enemy).Build(), ring[i]));
        }

        MovementDecision decision = board.DecideAmong(skirmisher, enemies[0], enemies, allies: []);

        Assert.Equal(MovementActionType.Stay, decision.Action);
    }

    [Fact]
    public void CommanderDoesNotEdgeTowardItsTargetWhileAnotherEnemyIsExactlyInRange()
    {
        var board = new MovementScenario();
        HexCoord commanderPos = HexCoord.FromOffset(0, 2);
        var commander = board.Place(
            NewUnit(1, Faction.Player).Moving(MovementArchetype.Skirmisher).OfClass(UnitClass.Commander).WithRange(3).Build(),
            commanderPos);
        var farTarget = board.Place(NewUnit(2, Faction.Enemy).Build(), HexCoord.FromOffset(5, 2));
        var inRange = board.Place(NewUnit(3, Faction.Enemy).Build(), HexCoord.FromOffset(0, 5));
        Assert.Equal(3, commanderPos.DistanceTo(inRange.Pos));
        Assert.True(commanderPos.DistanceTo(farTarget.Pos) > 3);

        MovementDecision decision = board.DecideAmong(commander, farTarget, [farTarget, inRange], allies: []);

        Assert.Equal(MovementActionType.Stay, decision.Action);
    }

    [Fact]
    public void CommanderDoesNotKiteToAHexNoFurtherFromTheNearestEnemy()
    {
        var board = new MovementScenario();
        HexCoord center = HexCoord.FromOffset(3, 2);
        var commander = board.Place(
            NewUnit(1, Faction.Player).Moving(MovementArchetype.Skirmisher).OfClass(UnitClass.Commander).WithRange(3).Build(),
            center);
        List<HexCoord> ring = center.GetNeighbors().ToList();
        var enemies = new List<PositionedUnit>();
        for (int i = 0; i < ring.Count - 1; i++)
        {
            enemies.Add(board.Place(NewUnit(10 + i, Faction.Enemy).Build(), ring[i]));
        }

        MovementDecision decision = board.DecideAmong(commander, enemies[0], enemies, allies: []);

        Assert.Equal(MovementActionType.Stay, decision.Action);
    }

    [Fact]
    public void CommanderAtExactlySixtyPercentHpKitesFromDistanceTwo()
    {
        var board = new MovementScenario();
        var commander = board.Place(
            NewUnit(1, Faction.Player).Moving(MovementArchetype.Skirmisher).OfClass(UnitClass.Commander).WithRange(3).WithHp(100, 60).Build(),
            HexCoord.FromOffset(1, 2));
        var enemy = board.Place(NewUnit(2, Faction.Enemy).Build(), HexCoord.FromOffset(3, 2));
        Assert.Equal(2, commander.Pos.DistanceTo(enemy.Pos));

        Assert.Equal(MovementActionType.Step, board.Decide(commander, enemy, allies: []).Action);
    }

    [Fact]
    public void WoundedCommanderDoesNotKiteFromDistanceThree()
    {
        var board = new MovementScenario();
        var commander = board.Place(
            NewUnit(1, Faction.Player).Moving(MovementArchetype.Skirmisher).OfClass(UnitClass.Commander).WithRange(3).WithHp(100, 55).Build(),
            HexCoord.FromOffset(1, 2));
        var enemy = board.Place(NewUnit(2, Faction.Enemy).Build(), HexCoord.FromOffset(4, 2));
        Assert.Equal(3, commander.Pos.DistanceTo(enemy.Pos));

        Assert.Equal(MovementActionType.Stay, board.Decide(commander, enemy, allies: []).Action);
    }

    [Fact]
    public void CommanderKiteTieGoesToTheLowestHex()
    {
        var board = new MovementScenario();
        var commander = board.Place(
            NewUnit(1, Faction.Player).Moving(MovementArchetype.Skirmisher).OfClass(UnitClass.Commander).WithRange(3).Build(),
            HexCoord.FromOffset(1, 2));
        var enemy = board.Place(NewUnit(2, Faction.Enemy).Build(), HexCoord.FromOffset(2, 2));

        Assert.Equal(HexCoord.FromOffset(0, 1), board.Decide(commander, enemy, allies: []).Destination);
    }

    [Fact]
    public void SkirmisherRetreatTieGoesToTheLowestHex()
    {
        var board = new MovementScenario();
        var skirmisher = board.Place(NewUnit(1, Faction.Player).Moving(MovementArchetype.Skirmisher).WithRange(3).Build(), HexCoord.FromOffset(2, 2));
        var enemy = board.Place(NewUnit(2, Faction.Enemy).Build(), HexCoord.FromOffset(3, 2));

        Assert.Equal(HexCoord.FromOffset(1, 1), board.Decide(skirmisher, enemy, allies: []).Destination);
    }

    [Fact]
    public void BlinkTieGoesToTheLowestHexOnAnOddRow()
    {
        var board = new MovementScenario();
        var stalker = board.Place(NewUnit(1, Faction.Player).Moving(MovementArchetype.PhaseStalker).WithRange(1).Build(), HexCoord.FromOffset(0, 2));
        var enemy = board.Place(NewUnit(2, Faction.Enemy).Build(), HexCoord.FromOffset(5, 3));

        Assert.Equal(HexCoord.FromOffset(6, 2), board.Decide(stalker, enemy, allies: []).Destination);
    }

    [Fact]
    public void BlinkSkipsAnOccupiedHex()
    {
        var board = new MovementScenario();
        var stalker = board.Place(NewUnit(1, Faction.Player).Moving(MovementArchetype.PhaseStalker).WithRange(1).Build(), HexCoord.FromOffset(0, 2));
        var enemy = board.Place(NewUnit(2, Faction.Enemy).Build(), HexCoord.FromOffset(5, 2));
        board.Place(NewUnit(3, Faction.Enemy).Build(), HexCoord.FromOffset(6, 2));

        Assert.Equal(HexCoord.FromOffset(5, 1), board.Decide(stalker, enemy, allies: []).Destination);
    }

    [Fact]
    public void PhaseStalkerAfterItsOpeningBlinkStepsTowardTheTarget()
    {
        var board = new MovementScenario();
        var stalkerUnit = NewUnit(1, Faction.Player).Moving(MovementArchetype.PhaseStalker).WithRange(1).Build();
        stalkerUnit.MarkOpeningBlink();
        var stalker = board.Place(stalkerUnit, HexCoord.FromOffset(0, 2));
        var enemy = board.Place(NewUnit(2, Faction.Enemy).Build(), HexCoord.FromOffset(2, 2));
        Assert.Equal(2, stalker.Pos.DistanceTo(enemy.Pos));

        HexCoord step = board.Decide(stalker, enemy, allies: []).Destination!.Value;

        Assert.Equal(1, stalker.Pos.DistanceTo(step));
        Assert.Equal(1, step.DistanceTo(enemy.Pos));
    }

    [Fact]
    public void SkirmisherWithRangeOneStepsTowardAnEnemyFourHexesAway()
    {
        var board = new MovementScenario();
        var skirmisher = board.Place(NewUnit(1, Faction.Player).Moving(MovementArchetype.Skirmisher).WithRange(1).Build(), HexCoord.FromOffset(0, 2));
        var enemy = board.Place(NewUnit(2, Faction.Enemy).Build(), HexCoord.FromOffset(4, 2));
        Assert.Equal(4, skirmisher.Pos.DistanceTo(enemy.Pos));

        HexCoord step = board.Decide(skirmisher, enemy, allies: []).Destination!.Value;

        Assert.Equal(1, skirmisher.Pos.DistanceTo(step));
        Assert.Equal(3, step.DistanceTo(enemy.Pos));
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void CommanderKiteTakesTheBestHexUnlessAnAllyStandsOnIt(bool allyOnBestHex)
    {
        var board = new MovementScenario();
        var commander = board.Place(
            NewUnit(1, Faction.Player).Moving(MovementArchetype.Skirmisher).OfClass(UnitClass.Commander).WithRange(3).Build(),
            HexCoord.FromOffset(1, 2));
        var enemy = board.Place(NewUnit(2, Faction.Enemy).Build(), HexCoord.FromOffset(2, 2));
        HexCoord bestKiteHex = HexCoord.FromOffset(0, 1);
        PositionedUnit[] allies = allyOnBestHex ? [board.Place(NewUnit(3, Faction.Player).Build(), bestKiteHex)] : [];

        HexCoord step = board.Decide(commander, enemy, allies).Destination!.Value;

        if (allyOnBestHex)
        {
            Assert.NotEqual(bestKiteHex, step);
            Assert.Equal(2, step.DistanceTo(enemy.Pos));
        }
        else
        {
            Assert.Equal(bestKiteHex, step);
        }
    }
}
