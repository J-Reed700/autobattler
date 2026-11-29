using AstralBreach.Domain.Combat.Entities;
using AstralBreach.Domain.Combat.Policies;
using AstralBreach.Domain.Combat.ValueObjects;
using AstralBreach.Domain.Primitives;
using AstralBreach.Domain.Spatial;

namespace AstralBreach.Domain.Tests.Combat;

public sealed class PolicyTests
{
    private static Unit CreateUnit(
        int id,
        Faction faction,
        TargetingPriority targeting = TargetingPriority.Nearest,
        MovementArchetype movement = MovementArchetype.Vanguard,
        UnitClass unitClass = UnitClass.Champion,
        int maxHp = 100,
        int startingHp = 100,
        int range = 1,
        int moveTicks = 10,
        int maxMana = 100)
    {
        var def = new UnitDefinition(
            new UnitDefId($"unit_{id}"),
            $"Unit {id}",
            unitClass,
            movement,
            targeting,
            new UnitStats(
                MaxHp: maxHp,
                Attack: 20,
                Flux: 10,
                Haste: 1.0,
                Armor: 0,
                MaxMana: maxMana,
                ManaRegen: 5.0,
                CritChance: 0.0,
                CritMultiplier: 1.5,
                Leech: 0.0,
                Range: range,
                MoveTicks: moveTicks),
            Reforming: false);

        return new Unit(new UnitId(id), def, faction, startingHp: startingHp);
    }

    [Fact]
    public void TargetingPoliciesNearestLowestHpFurthestHighestManaCommanderHunterSelectExpectedTargets()
    {
        HexCoord actorPos = HexCoord.FromOffset(1, 2);
        Unit nearFull = CreateUnit(1, Faction.Enemy, maxHp: 100, startingHp: 100, maxMana: 100);
        nearFull.AddMana(10);
        HexCoord nearPos = HexCoord.FromOffset(2, 2); // dist 1

        Unit midLowHp = CreateUnit(2, Faction.Enemy, maxHp: 100, startingHp: 25, maxMana: 100);
        midLowHp.AddMana(50);
        HexCoord midPos = HexCoord.FromOffset(3, 2); // dist 2

        Unit farHighMana = CreateUnit(3, Faction.Enemy, maxHp: 100, startingHp: 90, maxMana: 100);
        farHighMana.AddMana(95);
        HexCoord farPos = HexCoord.FromOffset(6, 2); // dist 5

        Unit commander = CreateUnit(4, Faction.Enemy, unitClass: UnitClass.Commander, maxHp: 200, startingHp: 200);
        HexCoord cmdPos = HexCoord.FromOffset(4, 2); // dist 3

        IReadOnlyList<(Unit Unit, HexCoord Pos)> enemies =
        [
            (nearFull, nearPos),
            (midLowHp, midPos),
            (farHighMana, farPos),
            (commander, cmdPos)
        ];

        var resolver = new TargetingPolicyResolver();

        Unit nearestActor = CreateUnit(10, Faction.Player, TargetingPriority.Nearest);
        Unit lowestHpActor = CreateUnit(11, Faction.Player, TargetingPriority.LowestHp);
        Unit furthestActor = CreateUnit(12, Faction.Player, TargetingPriority.Furthest);
        Unit highestManaActor = CreateUnit(13, Faction.Player, TargetingPriority.HighestMana);
        Unit hunterActor = CreateUnit(14, Faction.Player, TargetingPriority.CommanderHunter);

        Assert.Equal(nearFull.Id, resolver.SelectTarget(nearestActor, actorPos, enemies)?.Id);
        Assert.Equal(midLowHp.Id, resolver.SelectTarget(lowestHpActor, actorPos, enemies)?.Id);
        Assert.Equal(farHighMana.Id, resolver.SelectTarget(furthestActor, actorPos, enemies)?.Id);
        Assert.Equal(farHighMana.Id, resolver.SelectTarget(highestManaActor, actorPos, enemies)?.Id);
        Assert.Equal(commander.Id, resolver.SelectTarget(hunterActor, actorPos, enemies)?.Id);
    }

    [Fact]
    public void BulwarkTauntOverridesWithin2HexesAndDoesNotOverrideAtDistance3()
    {
        var resolver = new TargetingPolicyResolver();
        HexCoord actorPos = HexCoord.FromOffset(1, 2);
        Unit furthestHunter = CreateUnit(10, Faction.Player, TargetingPriority.Furthest);

        Unit backlineTarget = CreateUnit(1, Faction.Enemy, maxHp: 100, startingHp: 10);
        HexCoord backlinePos = HexCoord.FromOffset(6, 2);

        Unit bulwarkAt2 = CreateUnit(2, Faction.Enemy, movement: MovementArchetype.Bulwark);
        HexCoord bulwarkAt2Pos = HexCoord.FromOffset(3, 2); // distance 2

        Unit? selectedWithin2 = resolver.SelectTarget(
            furthestHunter,
            actorPos,
            [(backlineTarget, backlinePos), (bulwarkAt2, bulwarkAt2Pos)]);

        Assert.Equal(bulwarkAt2.Id, selectedWithin2?.Id);

        Unit bulwarkAt3 = CreateUnit(3, Faction.Enemy, movement: MovementArchetype.Bulwark);
        HexCoord bulwarkAt3Pos = HexCoord.FromOffset(4, 2); // distance 3

        Unit? selectedAt3 = resolver.SelectTarget(
            furthestHunter,
            actorPos,
            [(backlineTarget, backlinePos), (bulwarkAt3, bulwarkAt3Pos)]);

        Assert.Equal(backlineTarget.Id, selectedAt3?.Id);
    }

    [Fact]
    public void VanguardAndAnchorMovementDecisions()
    {
        var grid = new BattlefieldGrid();
        var resolver = new MovementPolicyResolver(new AStarHexPathfinder());

        HexCoord vanguardPos = HexCoord.FromOffset(1, 2);
        HexCoord anchorPos = HexCoord.FromOffset(1, 3);
        HexCoord enemyPos = HexCoord.FromOffset(4, 2);

        Unit vanguard = CreateUnit(1, Faction.Player, movement: MovementArchetype.Vanguard, range: 1);
        Unit anchor = CreateUnit(2, Faction.Player, movement: MovementArchetype.Anchor, range: 1);
        Unit enemy = CreateUnit(3, Faction.Enemy);

        grid.TryPlace(vanguard.Id, vanguardPos);
        grid.TryPlace(anchor.Id, anchorPos);
        grid.TryPlace(enemy.Id, enemyPos);

        MovementDecision vanguardDecision = resolver.DecideMove(
            vanguard, vanguardPos, enemy, enemyPos, [(enemy, enemyPos)], grid);

        Assert.Equal(MovementActionType.Step, vanguardDecision.Action);
        Assert.NotNull(vanguardDecision.Destination);
        Assert.Equal(1, vanguardPos.DistanceTo(vanguardDecision.Destination.Value));

        MovementDecision anchorDecision = resolver.DecideMove(
            anchor, anchorPos, enemy, enemyPos, [(enemy, enemyPos)], grid);

        Assert.Equal(MovementActionType.Stay, anchorDecision.Action);
        Assert.Null(anchorDecision.Destination);
    }

    [Fact]
    public void PhaseStalkerOpeningBlinkTargetsOpenHexBehindFurthestEnemy()
    {
        var grid = new BattlefieldGrid();
        var resolver = new MovementPolicyResolver(new AStarHexPathfinder());

        HexCoord stalkerPos = HexCoord.FromOffset(0, 2);
        HexCoord frontlinePos = HexCoord.FromOffset(3, 2);
        HexCoord backlinerPos = HexCoord.FromOffset(5, 2);

        Unit stalker = CreateUnit(1, Faction.Player, movement: MovementArchetype.PhaseStalker, range: 1);
        Unit frontline = CreateUnit(2, Faction.Enemy);
        Unit backliner = CreateUnit(3, Faction.Enemy);

        grid.TryPlace(stalker.Id, stalkerPos);
        grid.TryPlace(frontline.Id, frontlinePos);
        grid.TryPlace(backliner.Id, backlinerPos);

        IReadOnlyList<(Unit Unit, HexCoord Pos)> enemies = [(frontline, frontlinePos), (backliner, backlinerPos)];
        MovementDecision blink = resolver.DecideMove(stalker, stalkerPos, frontline, frontlinePos, enemies, grid);

        Assert.Equal(MovementActionType.Blink, blink.Action);
        Assert.NotNull(blink.Destination);
        Assert.Equal(1, backlinerPos.DistanceTo(blink.Destination.Value));
        // Player PhaseStalker prefers highest column neighbor around the furthest enemy.
        Assert.Equal(6, blink.Destination.Value.ToOffset().Col);

        // After opening blink is consumed, PhaseStalker steps normally.
        stalker.HasPerformedOpeningBlink = true;
        MovementDecision postBlink = resolver.DecideMove(stalker, stalkerPos, frontline, frontlinePos, enemies, grid);
        Assert.Equal(MovementActionType.Step, postBlink.Action);
    }

    [Fact]
    public void SkirmisherRetreatsWhenThreatenedInMeleeAndDashReady()
    {
        var grid = new BattlefieldGrid();
        var resolver = new MovementPolicyResolver(new AStarHexPathfinder());

        HexCoord skirmisherPos = HexCoord.FromOffset(2, 2);
        HexCoord meleeEnemyPos = HexCoord.FromOffset(3, 2); // distance 1

        Unit skirmisher = CreateUnit(1, Faction.Player, movement: MovementArchetype.Skirmisher, range: 3);
        Unit meleeEnemy = CreateUnit(2, Faction.Enemy);

        grid.TryPlace(skirmisher.Id, skirmisherPos);
        grid.TryPlace(meleeEnemy.Id, meleeEnemyPos);

        MovementDecision retreat = resolver.DecideMove(
            skirmisher, skirmisherPos, meleeEnemy, meleeEnemyPos, [(meleeEnemy, meleeEnemyPos)], grid);

        Assert.Equal(MovementActionType.Step, retreat.Action);
        Assert.NotNull(retreat.Destination);
        Assert.Equal(1, skirmisherPos.DistanceTo(retreat.Destination.Value));
        Assert.True(retreat.Destination.Value.DistanceTo(meleeEnemyPos) > 1);

        // When dash is on cooldown and target is in range (3), Skirmisher holds position.
        skirmisher.SkirmishDashCooldownTicks = 20;
        MovementDecision holdOnCooldown = resolver.DecideMove(
            skirmisher, skirmisherPos, meleeEnemy, meleeEnemyPos, [(meleeEnemy, meleeEnemyPos)], grid);

        Assert.Equal(MovementActionType.Stay, holdOnCooldown.Action);
    }

    [Fact]
    public void CommanderWithLivingCombatAlliesHoldsBacklineAndDoesNotAdvance()
    {
        var grid = new BattlefieldGrid();
        var resolver = new MovementPolicyResolver(new AStarHexPathfinder());

        HexCoord commanderPos = HexCoord.FromOffset(0, 2);
        HexCoord allyPos = HexCoord.FromOffset(2, 2);
        HexCoord bannerPos = HexCoord.FromOffset(0, 1);
        HexCoord enemyPos = HexCoord.FromOffset(5, 2); // distance 5 > range 3

        Unit commander = CreateUnit(1, Faction.Player, movement: MovementArchetype.Skirmisher, unitClass: UnitClass.Commander, range: 3);
        Unit ally = CreateUnit(2, Faction.Player, movement: MovementArchetype.Vanguard, unitClass: UnitClass.Champion);
        Unit banner = CreateUnit(3, Faction.Player, movement: MovementArchetype.Anchor, unitClass: UnitClass.Banner);
        Unit enemy = CreateUnit(4, Faction.Enemy);

        grid.TryPlace(commander.Id, commanderPos);
        grid.TryPlace(ally.Id, allyPos);
        grid.TryPlace(banner.Id, bannerPos);
        grid.TryPlace(enemy.Id, enemyPos);

        MovementDecision holdWithFrontline = resolver.DecideMove(
            commander,
            commanderPos,
            enemy,
            enemyPos,
            [(enemy, enemyPos)],
            grid,
            allies: [(commander, commanderPos), (ally, allyPos), (banner, bannerPos)]);

        Assert.Equal(MovementActionType.Stay, holdWithFrontline.Action);

        // Banners alone do not count as allied frontline, so Commander may cautiously edge into range.
        MovementDecision stepWithOnlyBanner = resolver.DecideMove(
            commander,
            commanderPos,
            enemy,
            enemyPos,
            [(enemy, enemyPos)],
            grid,
            allies: [(commander, commanderPos), (banner, bannerPos)]);

        Assert.Equal(MovementActionType.Step, stepWithOnlyBanner.Action);
        Assert.NotNull(stepWithOnlyBanner.Destination);
        Assert.True(stepWithOnlyBanner.Destination.Value.DistanceTo(enemyPos) >= commander.Stats.Range);
    }

    [Fact]
    public void CommanderRetreatsFromMeleeAndFromDistanceTwoBelowSixtyPercentHp()
    {
        var grid = new BattlefieldGrid();
        var resolver = new MovementPolicyResolver(new AStarHexPathfinder());

        HexCoord commanderPos = HexCoord.FromOffset(1, 2);
        HexCoord meleeEnemyPos = HexCoord.FromOffset(2, 2); // distance 1

        Unit fullHpCommander = CreateUnit(
            1, Faction.Player, movement: MovementArchetype.Skirmisher, unitClass: UnitClass.Commander, maxHp: 100, startingHp: 100, range: 3);
        Unit enemy = CreateUnit(2, Faction.Enemy);

        grid.TryPlace(fullHpCommander.Id, commanderPos);
        grid.TryPlace(enemy.Id, meleeEnemyPos);

        MovementDecision meleeRetreat = resolver.DecideMove(
            fullHpCommander,
            commanderPos,
            enemy,
            meleeEnemyPos,
            [(enemy, meleeEnemyPos)],
            grid,
            allies: [(fullHpCommander, commanderPos)]);

        Assert.Equal(MovementActionType.Step, meleeRetreat.Action);
        Assert.NotNull(meleeRetreat.Destination);
        Assert.True(meleeRetreat.Destination.Value.DistanceTo(meleeEnemyPos) > 1);
        Assert.Equal(0, meleeRetreat.Destination.Value.ToOffset().Col);

        // At distance 2 with > 60% HP and in attack range (3), Commander holds ground.
        var midRangeGrid = new BattlefieldGrid();
        HexCoord midEnemyPos = HexCoord.FromOffset(3, 2); // distance 2
        midRangeGrid.TryPlace(fullHpCommander.Id, commanderPos);
        midRangeGrid.TryPlace(enemy.Id, midEnemyPos);

        MovementDecision holdAtFullHp = resolver.DecideMove(
            fullHpCommander,
            commanderPos,
            enemy,
            midEnemyPos,
            [(enemy, midEnemyPos)],
            midRangeGrid,
            allies: [(fullHpCommander, commanderPos)]);

        Assert.Equal(MovementActionType.Stay, holdAtFullHp.Action);

        // Below (or at) 60% HP, Commander retreats from distance 2 into safer backline column.
        Unit woundedCommander = CreateUnit(
            3, Faction.Player, movement: MovementArchetype.Skirmisher, unitClass: UnitClass.Commander, maxHp: 100, startingHp: 55, range: 3);
        var woundedGrid = new BattlefieldGrid();
        woundedGrid.TryPlace(woundedCommander.Id, commanderPos);
        woundedGrid.TryPlace(enemy.Id, midEnemyPos);

        MovementDecision retreatWhenWounded = resolver.DecideMove(
            woundedCommander,
            commanderPos,
            enemy,
            midEnemyPos,
            [(enemy, midEnemyPos)],
            woundedGrid,
            allies: [(woundedCommander, commanderPos)]);

        Assert.Equal(MovementActionType.Step, retreatWhenWounded.Action);
        Assert.NotNull(retreatWhenWounded.Destination);
        Assert.True(retreatWhenWounded.Destination.Value.DistanceTo(midEnemyPos) > 2);
        Assert.Equal(0, retreatWhenWounded.Destination.Value.ToOffset().Col);
    }

    [Fact]
    public void CommanderAloneStepsCautiouslyTowardMaxRangeWithoutEnteringMelee()
    {
        var grid = new BattlefieldGrid();
        var resolver = new MovementPolicyResolver(new AStarHexPathfinder());

        HexCoord commanderPos = HexCoord.FromOffset(0, 2);
        HexCoord farEnemyPos = HexCoord.FromOffset(6, 2); // distance 6 > range 3

        Unit commander = CreateUnit(1, Faction.Player, movement: MovementArchetype.Skirmisher, unitClass: UnitClass.Commander, range: 3);
        Unit farEnemy = CreateUnit(2, Faction.Enemy);

        grid.TryPlace(commander.Id, commanderPos);
        grid.TryPlace(farEnemy.Id, farEnemyPos);

        MovementDecision advance = resolver.DecideMove(
            commander,
            commanderPos,
            farEnemy,
            farEnemyPos,
            [(farEnemy, farEnemyPos)],
            grid,
            allies: [(commander, commanderPos)]);

        Assert.Equal(MovementActionType.Step, advance.Action);
        Assert.NotNull(advance.Destination);
        Assert.True(advance.Destination.Value.DistanceTo(farEnemyPos) >= commander.Stats.Range);

        // Once at max range (3), Commander holds position.
        var atRangeGrid = new BattlefieldGrid();
        HexCoord rangePos = HexCoord.FromOffset(3, 2);
        atRangeGrid.TryPlace(commander.Id, rangePos);
        atRangeGrid.TryPlace(farEnemy.Id, farEnemyPos);

        MovementDecision holdAtMaxRange = resolver.DecideMove(
            commander,
            rangePos,
            farEnemy,
            farEnemyPos,
            [(farEnemy, farEnemyPos)],
            atRangeGrid,
            allies: [(commander, rangePos)]);

        Assert.Equal(MovementActionType.Stay, holdAtMaxRange.Action);

        // Even if a Commander has Range 1 and is at distance 2, never step into melee (dist < 2).
        Unit shortRangeCommander = CreateUnit(3, Faction.Player, movement: MovementArchetype.Skirmisher, unitClass: UnitClass.Commander, range: 1);
        var meleeGuardGrid = new BattlefieldGrid();
        HexCoord enemyAtTwoPos = HexCoord.FromOffset(2, 2); // distance 2 from (0,2), distance 1 from (1,2)
        meleeGuardGrid.TryPlace(shortRangeCommander.Id, commanderPos);
        meleeGuardGrid.TryPlace(farEnemy.Id, enemyAtTwoPos);

        MovementDecision refuseMeleeStep = resolver.DecideMove(
            shortRangeCommander,
            commanderPos,
            farEnemy,
            enemyAtTwoPos,
            [(farEnemy, enemyAtTwoPos)],
            meleeGuardGrid,
            allies: [(shortRangeCommander, commanderPos)]);

        Assert.Equal(MovementActionType.Stay, refuseMeleeStep.Action);
    }
}
