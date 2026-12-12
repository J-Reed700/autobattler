using AstralBreach.Domain.Combat.Entities;
using AstralBreach.Domain.Combat.Policies;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Tests.Combat;

public sealed class PolicyTests
{
    private static PolicyUnitBuilder NewUnit(int id, Faction faction) => new(id, faction);

    private static PolicyUnitBuilder NewSkirmisherCommander(int id, int range) =>
        NewUnit(id, Faction.Player).Moving(MovementArchetype.Skirmisher).OfClass(UnitClass.Commander).WithRange(range);

    /// <summary>Asserts that <paramref name="decision"/> is a step and returns the hex it steps to.</summary>
    private static HexCoord AssertStepDestination(MovementDecision decision) => AssertDestination(decision, MovementActionType.Step);

    /// <summary>Asserts that <paramref name="decision"/> is a move of the kind <paramref name="action"/> and returns the hex it moves to.</summary>
    private static HexCoord AssertDestination(MovementDecision decision, MovementActionType action)
    {
        Assert.Equal(action, decision.Action);
        Assert.NotNull(decision.Destination);
        return decision.Destination.Value;
    }

    [Fact]
    public void TargetingPoliciesNearestLowestHpFurthestHighestManaCommanderHunterSelectExpectedTargets()
    {
        HexCoord actorPos = HexCoord.FromOffset(1, 2);
        Unit nearFull = NewUnit(1, Faction.Enemy).WithHp(maxHp: 100, startingHp: 100).WithMaxMana(100).Build();
        nearFull.AddMana(10);
        HexCoord nearPos = HexCoord.FromOffset(2, 2); // dist 1

        Unit midLowHp = NewUnit(2, Faction.Enemy).WithHp(maxHp: 100, startingHp: 25).WithMaxMana(100).Build();
        midLowHp.AddMana(50);
        HexCoord midPos = HexCoord.FromOffset(3, 2); // dist 2

        Unit farHighMana = NewUnit(3, Faction.Enemy).WithHp(maxHp: 100, startingHp: 90).WithMaxMana(100).Build();
        farHighMana.AddMana(95);
        HexCoord farPos = HexCoord.FromOffset(6, 2); // dist 5

        Unit commander = NewUnit(4, Faction.Enemy).OfClass(UnitClass.Commander).WithHp(maxHp: 200, startingHp: 200).Build();
        HexCoord cmdPos = HexCoord.FromOffset(4, 2); // dist 3

        IReadOnlyList<PositionedUnit> enemies =
        [
            new PositionedUnit(nearFull, nearPos),
            new PositionedUnit(midLowHp, midPos),
            new PositionedUnit(farHighMana, farPos),
            new PositionedUnit(commander, cmdPos)
        ];

        var resolver = new TargetingPolicyResolver();

        // Every enemy is within the role actors' reach, so each role ranks the whole field.
        Unit nearestActor = NewUnit(10, Faction.Player).Targeting(TargetingPriority.Nearest).WithRange(5).Build();
        Unit lowestHpActor = NewUnit(11, Faction.Player).Targeting(TargetingPriority.LowestHp).WithRange(5).Build();
        Unit furthestActor = NewUnit(12, Faction.Player).Targeting(TargetingPriority.Furthest).WithRange(5).Build();
        Unit highestManaActor = NewUnit(13, Faction.Player).Targeting(TargetingPriority.HighestMana).WithRange(5).Build();
        Unit hunterActor = NewUnit(14, Faction.Player).Targeting(TargetingPriority.CommanderHunter).Build();

        Assert.Equal(nearFull.Id, resolver.SelectTarget(TargetingContext.WithoutThreat(new PositionedUnit(nearestActor, actorPos), enemies))?.Target.Unit.Id);
        Assert.Equal(midLowHp.Id, resolver.SelectTarget(TargetingContext.WithoutThreat(new PositionedUnit(lowestHpActor, actorPos), enemies))?.Target.Unit.Id);
        Assert.Equal(farHighMana.Id, resolver.SelectTarget(TargetingContext.WithoutThreat(new PositionedUnit(furthestActor, actorPos), enemies))?.Target.Unit.Id);
        Assert.Equal(farHighMana.Id, resolver.SelectTarget(TargetingContext.WithoutThreat(new PositionedUnit(highestManaActor, actorPos), enemies))?.Target.Unit.Id);
        Assert.Equal(commander.Id, resolver.SelectTarget(TargetingContext.WithoutThreat(new PositionedUnit(hunterActor, actorPos), enemies))?.Target.Unit.Id);
    }

    [Fact]
    public void BulwarkTauntOverridesWithin2HexesAndDoesNotOverrideAtDistance3()
    {
        var resolver = new TargetingPolicyResolver();
        HexCoord actorPos = HexCoord.FromOffset(1, 2);
        Unit furthestHunter = NewUnit(10, Faction.Player).Targeting(TargetingPriority.Furthest).Build();

        Unit backlineTarget = NewUnit(1, Faction.Enemy).WithHp(maxHp: 100, startingHp: 10).Build();
        HexCoord backlinePos = HexCoord.FromOffset(6, 2);

        Unit bulwarkAt2 = NewUnit(2, Faction.Enemy).Moving(MovementArchetype.Bulwark).Build();
        HexCoord bulwarkAt2Pos = HexCoord.FromOffset(3, 2); // distance 2

        TargetSelection? selectedWithin2 = resolver.SelectTarget(
            TargetingContext.WithoutThreat(
                new PositionedUnit(furthestHunter, actorPos),
                [new PositionedUnit(backlineTarget, backlinePos), new PositionedUnit(bulwarkAt2, bulwarkAt2Pos)]));

        Assert.Equal(bulwarkAt2.Id, selectedWithin2?.Target.Unit.Id);

        Unit bulwarkAt3 = NewUnit(3, Faction.Enemy).Moving(MovementArchetype.Bulwark).Build();
        HexCoord bulwarkAt3Pos = HexCoord.FromOffset(4, 2); // distance 3

        TargetSelection? selectedAt3 = resolver.SelectTarget(
            TargetingContext.WithoutThreat(
                new PositionedUnit(furthestHunter, actorPos),
                [new PositionedUnit(backlineTarget, backlinePos), new PositionedUnit(bulwarkAt3, bulwarkAt3Pos)]));

        Assert.Equal(backlineTarget.Id, selectedAt3?.Target.Unit.Id);
    }

    [Fact]
    public void VanguardAndAnchorMovementDecisions()
    {
        var board = new MovementScenario();
        HexCoord vanguardPos = HexCoord.FromOffset(1, 2);
        HexCoord anchorPos = HexCoord.FromOffset(1, 3);
        HexCoord enemyPos = HexCoord.FromOffset(4, 2);

        var vanguard = board.Place(NewUnit(1, Faction.Player).Moving(MovementArchetype.Vanguard).WithRange(1).Build(), vanguardPos);
        var anchor = board.Place(NewUnit(2, Faction.Player).Moving(MovementArchetype.Anchor).WithRange(1).Build(), anchorPos);
        var enemy = board.Place(NewUnit(3, Faction.Enemy).Build(), enemyPos);

        MovementDecision vanguardDecision = board.Decide(vanguard, enemy, allies: []);

        HexCoord vanguardStep = AssertStepDestination(vanguardDecision);
        Assert.Equal(1, vanguardPos.DistanceTo(vanguardStep));

        MovementDecision anchorDecision = board.Decide(anchor, enemy, allies: []);

        Assert.Equal(MovementActionType.Stay, anchorDecision.Action);
        Assert.Null(anchorDecision.Destination);
    }

    [Fact]
    public void PhaseStalkerOpeningBlinkTargetsOpenHexBehindFurthestEnemy()
    {
        var board = new MovementScenario();
        HexCoord backlinerPos = HexCoord.FromOffset(5, 2);

        var stalker = board.Place(
            NewUnit(1, Faction.Player).Moving(MovementArchetype.PhaseStalker).WithRange(1).Build(),
            HexCoord.FromOffset(0, 2));
        var frontline = board.Place(NewUnit(2, Faction.Enemy).Build(), HexCoord.FromOffset(3, 2));
        var backliner = board.Place(NewUnit(3, Faction.Enemy).Build(), backlinerPos);

        IReadOnlyList<PositionedUnit> enemies = [frontline, backliner];
        MovementDecision blink = board.DecideAmong(stalker, frontline, enemies, allies: []);

        Assert.Equal(MovementActionType.Blink, blink.Action);
        Assert.NotNull(blink.Destination);
        Assert.Equal(1, backlinerPos.DistanceTo(blink.Destination.Value));
        // Player PhaseStalker prefers highest column neighbor around the furthest enemy.
        Assert.Equal(6, blink.Destination.Value.ToOffset().Col);

        // After opening blink is consumed, PhaseStalker steps normally.
        stalker.Unit.MarkOpeningBlink();
        MovementDecision postBlink = board.DecideAmong(stalker, frontline, enemies, allies: []);
        Assert.Equal(MovementActionType.Step, postBlink.Action);
    }

    [Fact]
    public void SkirmisherRetreatsWhenThreatenedInMeleeAndDashReady()
    {
        var board = new MovementScenario();
        HexCoord skirmisherPos = HexCoord.FromOffset(2, 2);
        HexCoord meleeEnemyPos = HexCoord.FromOffset(3, 2); // distance 1

        var skirmisher = board.Place(
            NewUnit(1, Faction.Player).Moving(MovementArchetype.Skirmisher).WithRange(3).Build(),
            skirmisherPos);
        var meleeEnemy = board.Place(NewUnit(2, Faction.Enemy).Build(), meleeEnemyPos);

        MovementDecision retreat = board.Decide(skirmisher, meleeEnemy, allies: []);

        HexCoord retreatHex = AssertDestination(retreat, MovementActionType.Retreat);
        Assert.Equal(SkirmisherMovementPolicy.DashHexes, skirmisherPos.DistanceTo(retreatHex));
        Assert.True(retreatHex.DistanceTo(meleeEnemyPos) > 1);

        // When dash is on cooldown and target is in range (3), Skirmisher holds position.
        skirmisher.Unit.StartDashCooldown(20);
        MovementDecision holdOnCooldown = board.Decide(skirmisher, meleeEnemy, allies: []);

        Assert.Equal(MovementActionType.Stay, holdOnCooldown.Action);
    }

    [Fact]
    public void CommanderWithLivingCombatAlliesHoldsBacklineAndDoesNotAdvance()
    {
        var board = new MovementScenario();
        HexCoord enemyPos = HexCoord.FromOffset(5, 2); // distance 5 > range 3

        var commander = board.Place(NewSkirmisherCommander(1, range: 3).Build(), HexCoord.FromOffset(0, 2));
        var ally = board.Place(
            NewUnit(2, Faction.Player).Moving(MovementArchetype.Vanguard).OfClass(UnitClass.Champion).Build(),
            HexCoord.FromOffset(2, 2));
        var banner = board.Place(
            NewUnit(3, Faction.Player).Moving(MovementArchetype.Anchor).OfClass(UnitClass.Banner).Build(),
            HexCoord.FromOffset(0, 1));
        var enemy = board.Place(NewUnit(4, Faction.Enemy).Build(), enemyPos);

        MovementDecision holdWithFrontline = board.Decide(commander, enemy, allies: [ally, banner]);

        Assert.Equal(MovementActionType.Stay, holdWithFrontline.Action);

        // Banners alone do not count as allied frontline, so Commander may cautiously edge into range.
        MovementDecision stepWithOnlyBanner = board.Decide(commander, enemy, allies: [banner]);

        HexCoord stepHex = AssertStepDestination(stepWithOnlyBanner);
        Assert.True(stepHex.DistanceTo(enemyPos) >= commander.Unit.Stats.Range);

        // A fallen ally is no frontline either.
        Unit fallenUnit = NewUnit(5, Faction.Player).Moving(MovementArchetype.Vanguard).OfClass(UnitClass.Champion).Build();
        fallenUnit.ApplyDamage(fallenUnit.Stats.MaxHp, DamageType.True);
        Assert.False(fallenUnit.IsAlive);

        MovementDecision stepWithOnlyFallenAlly = board.Decide(
            commander,
            enemy,
            allies: [banner, new PositionedUnit(fallenUnit, HexCoord.FromOffset(2, 1))]);

        AssertStepDestination(stepWithOnlyFallenAlly);
    }

    [Fact]
    public void CommanderRetreatsFromMeleeAndFromDistanceTwoBelowSixtyPercentHp()
    {
        HexCoord commanderPos = HexCoord.FromOffset(1, 2);
        HexCoord meleeEnemyPos = HexCoord.FromOffset(2, 2); // distance 1
        HexCoord midEnemyPos = HexCoord.FromOffset(3, 2); // distance 2

        Unit fullHpUnit = NewSkirmisherCommander(1, range: 3).WithHp(maxHp: 100, startingHp: 100).Build();
        Unit enemyUnit = NewUnit(2, Faction.Enemy).Build();

        var meleeBoard = new MovementScenario();
        var fullHpCommander = meleeBoard.Place(fullHpUnit, commanderPos);
        var meleeEnemy = meleeBoard.Place(enemyUnit, meleeEnemyPos);

        MovementDecision meleeRetreat = meleeBoard.Decide(fullHpCommander, meleeEnemy, allies: []);

        HexCoord meleeRetreatHex = AssertStepDestination(meleeRetreat);
        Assert.True(meleeRetreatHex.DistanceTo(meleeEnemyPos) > 1);
        Assert.Equal(0, meleeRetreatHex.ToOffset().Col);

        // At distance 2 with > 60% HP and in attack range (3), Commander holds ground.
        var midRangeBoard = new MovementScenario();
        var fullHpAtRange = midRangeBoard.Place(fullHpUnit, commanderPos);
        var midEnemy = midRangeBoard.Place(enemyUnit, midEnemyPos);

        MovementDecision holdAtFullHp = midRangeBoard.Decide(fullHpAtRange, midEnemy, allies: []);

        Assert.Equal(MovementActionType.Stay, holdAtFullHp.Action);

        // Below (or at) 60% HP, Commander retreats from distance 2 into safer backline column.
        Unit woundedUnit = NewSkirmisherCommander(3, range: 3).WithHp(maxHp: 100, startingHp: 55).Build();
        var woundedBoard = new MovementScenario();
        var woundedCommander = woundedBoard.Place(woundedUnit, commanderPos);
        var enemyNearWounded = woundedBoard.Place(enemyUnit, midEnemyPos);

        MovementDecision retreatWhenWounded = woundedBoard.Decide(woundedCommander, enemyNearWounded, allies: []);

        HexCoord woundedRetreatHex = AssertStepDestination(retreatWhenWounded);
        Assert.True(woundedRetreatHex.DistanceTo(midEnemyPos) > 2);
        Assert.Equal(0, woundedRetreatHex.ToOffset().Col);
    }

    [Fact]
    public void CommanderRetreatsIntoBacklineColumnFromMeleeOnAnOddRow()
    {
        // On an even row every farthest retreat hex is in column 0, so the column tie-break never decides.
        // On an odd row they span columns 0 and 1, which is the only place the tie-break picks the backline column.
        var board = new MovementScenario();
        var commander = board.Place(NewSkirmisherCommander(1, range: 3).Build(), HexCoord.FromOffset(1, 3));
        var enemy = board.Place(NewUnit(2, Faction.Enemy).Build(), HexCoord.FromOffset(2, 3));

        MovementDecision retreat = board.Decide(commander, enemy, allies: []);

        HexCoord retreatHex = AssertStepDestination(retreat);
        Assert.True(retreatHex.DistanceTo(enemy.Pos) > 1);
        Assert.Equal(0, retreatHex.ToOffset().Col);
    }

    [Fact]
    public void CommanderAloneOneHexBeyondMaxRangeStepsToExactlyMaxRange()
    {
        var board = new MovementScenario();
        var commander = board.Place(NewSkirmisherCommander(1, range: 3).Build(), HexCoord.FromOffset(0, 2));
        var enemy = board.Place(NewUnit(2, Faction.Enemy).Build(), HexCoord.FromOffset(4, 2)); // distance 4 = range + 1

        MovementDecision advance = board.Decide(commander, enemy, allies: []);

        HexCoord advanceHex = AssertStepDestination(advance);
        Assert.Equal(commander.Unit.Stats.Range, advanceHex.DistanceTo(enemy.Pos));
    }

    [Fact]
    public void CommanderAloneStepsCautiouslyTowardMaxRangeWithoutEnteringMelee()
    {
        HexCoord commanderPos = HexCoord.FromOffset(0, 2);
        HexCoord farEnemyPos = HexCoord.FromOffset(6, 2); // distance 6 > range 3
        Unit commanderUnit = NewSkirmisherCommander(1, range: 3).Build();
        Unit farEnemyUnit = NewUnit(2, Faction.Enemy).Build();

        var approachBoard = new MovementScenario();
        var commander = approachBoard.Place(commanderUnit, commanderPos);
        var farEnemy = approachBoard.Place(farEnemyUnit, farEnemyPos);

        MovementDecision advance = approachBoard.Decide(commander, farEnemy, allies: []);

        HexCoord advanceHex = AssertStepDestination(advance);
        Assert.True(advanceHex.DistanceTo(farEnemyPos) >= commanderUnit.Stats.Range);

        // Once at max range (3), Commander holds position.
        var atRangeBoard = new MovementScenario();
        var commanderAtRange = atRangeBoard.Place(commanderUnit, HexCoord.FromOffset(3, 2));
        var enemyInRange = atRangeBoard.Place(farEnemyUnit, farEnemyPos);

        MovementDecision holdAtMaxRange = atRangeBoard.Decide(commanderAtRange, enemyInRange, allies: []);

        Assert.Equal(MovementActionType.Stay, holdAtMaxRange.Action);

        // Even if a Commander has Range 1 and is at distance 2, never step into melee (dist < 2).
        var meleeGuardBoard = new MovementScenario();
        var shortRangeCommander = meleeGuardBoard.Place(NewSkirmisherCommander(3, range: 1).Build(), commanderPos);
        // Distance 2 from (0,2), distance 1 from (1,2).
        var enemyAtTwo = meleeGuardBoard.Place(farEnemyUnit, HexCoord.FromOffset(2, 2));

        MovementDecision refuseMeleeStep = meleeGuardBoard.Decide(shortRangeCommander, enemyAtTwo, allies: []);

        Assert.Equal(MovementActionType.Stay, refuseMeleeStep.Action);
    }
}
