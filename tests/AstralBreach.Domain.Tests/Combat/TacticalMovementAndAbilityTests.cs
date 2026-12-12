using AstralBreach.Domain.Battle;
using AstralBreach.Domain.Battle.Setup;
using AstralBreach.Domain.Combat.Abilities;
using AstralBreach.Domain.Combat.Abilities.Execution;
using AstralBreach.Domain.Combat.Entities;
using AstralBreach.Domain.Combat.Policies;
using AstralBreach.Domain.Combat.Threat;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Content.Effects;
using AstralBreach.Domain.Content.Effects.Actions;
using AstralBreach.Domain.Content.Effects.Amounts;
using AstralBreach.Domain.Content.Effects.Targeting;
using AstralBreach.Domain.Deck;
using AstralBreach.Domain.Events;
using AstralBreach.Domain.Primitives;
using AstralBreach.Domain.Spatial;

namespace AstralBreach.Domain.Tests.Combat;

/// <summary>
/// Mutant-killing coverage for HighestMana readiness, PhaseStalker, Skirmisher, BulwarkMovementPolicy,
/// AbilityTactics gating/geometry, blocked-melee fallback, and LowestHealthChooser Commander screening.
/// </summary>
public sealed class TacticalMovementAndAbilityTests
{
    private static PolicyUnitBuilder NewUnit(int id, Faction faction) => new(id, faction);

    [Fact]
    public void HighestManaPrioritizesUnfrozenCastReadyOverFrozenFullMana()
    {
        var dummyAbility = new AbilityDefinition(new AbilityDefId("cast"), "Cast", "d", []);
        Unit frozenReady = NewUnit(1, Faction.Enemy).WithMaxMana(100).WithAbility(dummyAbility).Build();
        frozenReady.AddMana(100);
        frozenReady.AddStatusStacks(StatusType.Stasis, StatusContainer.StasisFreezeThreshold);

        Unit activeReady = NewUnit(2, Faction.Enemy).WithMaxMana(50).WithAbility(dummyAbility).Build();
        activeReady.AddMana(50);

        Unit highestRawManaNotReady = NewUnit(3, Faction.Enemy).WithMaxMana(120).WithAbility(dummyAbility).Build();
        highestRawManaNotReady.AddMana(115);

        // All three are within the actor's reach, so the role alone ranks them.
        Unit actor = NewUnit(99, Faction.Player).Targeting(TargetingPriority.HighestMana).WithRange(3).Build();
        TargetSelection? picked = new TargetingPolicyResolver().SelectTarget(TargetingContext.WithoutThreat(
            new PositionedUnit(actor, HexCoord.FromOffset(0, 2)),
            [
                new PositionedUnit(frozenReady, HexCoord.FromOffset(1, 2)),
                new PositionedUnit(highestRawManaNotReady, HexCoord.FromOffset(2, 2)),
                new PositionedUnit(activeReady, HexCoord.FromOffset(3, 2))
            ]));

        Assert.Equal(activeReady.Id, picked?.Target.Unit.Id);
    }

    [Fact]
    public void PhaseStalkerCommanderHunterBlinksBehindUnitClosestToCommanderNotCommanderDirectly()
    {
        var grid = new BattlefieldGrid(BattlefieldLayout.Standard7x6);
        var policy = new PhaseStalkerMovementPolicy(new ApproachTargetMovementPolicy(new AStarHexPathfinder()));
        Unit hunter = NewUnit(1, Faction.Enemy).Moving(MovementArchetype.PhaseStalker).Targeting(TargetingPriority.CommanderHunter).Build();
        Unit cmd = NewUnit(2, Faction.Player).OfClass(UnitClass.Commander).Build();
        Unit innerGuard = NewUnit(3, Faction.Player).Build();
        Unit frontBulwark = NewUnit(4, Faction.Player).Moving(MovementArchetype.Bulwark).Build();

        HexCoord cmdPos = HexCoord.FromOffset(0, 2);
        HexCoord innerPos = HexCoord.FromOffset(2, 2);
        HexCoord frontBulPos = HexCoord.FromOffset(4, 2);
        grid.TryPlace(hunter.Id, HexCoord.FromOffset(6, 2), UnitFootprint.Single);
        grid.TryPlace(cmd.Id, cmdPos, UnitFootprint.Single);
        grid.TryPlace(innerGuard.Id, innerPos, UnitFootprint.Single);
        grid.TryPlace(frontBulwark.Id, frontBulPos, UnitFootprint.Single);

        MovementDecision blink = policy.DecideMove(new MovementSituation(
            new PositionedUnit(hunter, HexCoord.FromOffset(6, 2)),
            new PositionedUnit(cmd, cmdPos),
            [new PositionedUnit(cmd, cmdPos), new PositionedUnit(innerGuard, innerPos), new PositionedUnit(frontBulwark, frontBulPos)],
            [],
            grid,
            EmptyThreatTable.Instance));

        Assert.Equal(MovementActionType.Blink, blink.Action);
        // Anchors on innerGuard (closest non-Commander to Commander), landing behind it and outside Bulwark taunt.
        Assert.Equal(1, innerPos.DistanceTo(blink.Destination!.Value));
        Assert.True(blink.Destination.Value.ToOffset().Col < innerPos.ToOffset().Col);
        Assert.True(blink.Destination.Value.DistanceTo(frontBulPos) > ThreatTuning.BulwarkTauntRadius);

        TargetSelection? huntsPastFrontline = new TargetingPolicyResolver().SelectTarget(TargetingContext.WithoutThreat(
            new PositionedUnit(hunter, blink.Destination.Value),
            [new PositionedUnit(cmd, cmdPos), new PositionedUnit(innerGuard, innerPos), new PositionedUnit(frontBulwark, frontBulPos)]));
        Assert.Equal(cmd.Id, huntsPastFrontline?.Target.Unit.Id);
        Assert.Equal(TargetReason.CommanderHunt, huntsPastFrontline?.Reason);

        TargetSelection? tauntedByNearbyBulwark = new TargetingPolicyResolver().SelectTarget(TargetingContext.WithoutThreat(
            new PositionedUnit(hunter, blink.Destination.Value),
            [new PositionedUnit(cmd, cmdPos), new PositionedUnit(frontBulwark, HexCoord.FromOffset(2, 2))]));
        Assert.Equal(frontBulwark.Id, tauntedByNearbyBulwark?.Target.Unit.Id);
        Assert.Equal(TargetReason.Taunted, tauntedByNearbyBulwark?.Reason);
    }

    [Fact]
    public void PhaseStalkerNonHunterSkipsCommanderAndMinBulwarkDistanceBreaksTie()
    {
        var grid = new BattlefieldGrid(BattlefieldLayout.Standard7x6);
        var policy = new PhaseStalkerMovementPolicy(new ApproachTargetMovementPolicy(new AStarHexPathfinder()));
        Unit stalker = NewUnit(1, Faction.Enemy).Moving(MovementArchetype.PhaseStalker).Targeting(TargetingPriority.LowestHp).Build();
        Unit cmd = NewUnit(2, Faction.Player).OfClass(UnitClass.Commander).WithHp(100, 5).Build();
        Unit woundedAlly = NewUnit(3, Faction.Player).WithHp(100, 20).Build();
        Unit distantBulwark = NewUnit(4, Faction.Player).Moving(MovementArchetype.Bulwark).Build();

        HexCoord allyPos = HexCoord.FromOffset(4, 2);
        HexCoord bulPos = HexCoord.FromOffset(1, 2);
        grid.TryPlace(stalker.Id, HexCoord.FromOffset(6, 2), UnitFootprint.Single);
        grid.TryPlace(cmd.Id, HexCoord.FromOffset(0, 2), UnitFootprint.Single);
        grid.TryPlace(woundedAlly.Id, allyPos, UnitFootprint.Single);
        grid.TryPlace(distantBulwark.Id, bulPos, UnitFootprint.Single);

        MovementDecision blink = policy.DecideMove(new MovementSituation(
            new PositionedUnit(stalker, HexCoord.FromOffset(6, 2)),
            new PositionedUnit(woundedAlly, allyPos),
            [new PositionedUnit(cmd, HexCoord.FromOffset(0, 2)), new PositionedUnit(woundedAlly, allyPos), new PositionedUnit(distantBulwark, bulPos)],
            [],
            grid,
            EmptyThreatTable.Instance));

        Assert.Equal(MovementActionType.Blink, blink.Action);
        Assert.Equal(1, allyPos.DistanceTo(blink.Destination!.Value));
        Assert.Equal(4, bulPos.DistanceTo(blink.Destination.Value));
    }

    [Fact]
    public void SkirmisherRetreatsToSafeOutOfRangeHexWhenInRangeHexesAreAdjacentToThreat()
    {
        var grid = new BattlefieldGrid(BattlefieldLayout.Standard7x6);
        var policy = new SkirmisherMovementPolicy(new ApproachTargetMovementPolicy(new AStarHexPathfinder()));
        Unit skirmisher = NewUnit(1, Faction.Player).Moving(MovementArchetype.Skirmisher).WithRange(2).Build();
        Unit threatA = NewUnit(2, Faction.Enemy).Build();
        Unit threatB = NewUnit(3, Faction.Enemy).Build();

        HexCoord skPos = HexCoord.FromOffset(1, 2);
        grid.TryPlace(skirmisher.Id, skPos, UnitFootprint.Single);
        grid.TryPlace(threatA.Id, HexCoord.FromOffset(1, 1), UnitFootprint.Single);
        grid.TryPlace(threatB.Id, HexCoord.FromOffset(3, 2), UnitFootprint.Single);

        MovementDecision retreat = policy.DecideMove(new MovementSituation(
            new PositionedUnit(skirmisher, skPos),
            new PositionedUnit(threatB, HexCoord.FromOffset(3, 2)),
            [new PositionedUnit(threatA, HexCoord.FromOffset(1, 1)), new PositionedUnit(threatB, HexCoord.FromOffset(3, 2))],
            [],
            grid,
            EmptyThreatTable.Instance));

        Assert.Equal(MovementActionType.Retreat, retreat.Action);
        Assert.True(retreat.Destination!.Value.DistanceTo(HexCoord.FromOffset(1, 1)) > 1);
        Assert.True(retreat.Destination.Value.DistanceTo(HexCoord.FromOffset(3, 2)) > 1);
    }

    [Fact]
    public void BulwarkMovementInterceptsThreatenedCommanderWhenNotAlreadyTaunting()
    {
        var grid = new BattlefieldGrid(BattlefieldLayout.Standard7x6);
        var pathfinder = new AStarHexPathfinder();
        var policy = new BulwarkMovementPolicy(pathfinder, new ApproachTargetMovementPolicy(pathfinder));

        Unit bulwark = NewUnit(1, Faction.Player).Moving(MovementArchetype.Bulwark).Build();
        Unit cmd = NewUnit(2, Faction.Player).OfClass(UnitClass.Commander).Build();
        Unit assassin = NewUnit(3, Faction.Enemy).Build();

        HexCoord cmdPos = HexCoord.FromOffset(3, 2);
        HexCoord foePos = HexCoord.FromOffset(5, 2);
        HexCoord farBulPos = HexCoord.FromOffset(0, 2);
        Assert.Equal(2, cmdPos.DistanceTo(foePos));
        Assert.True(farBulPos.DistanceTo(foePos) > ThreatTuning.BulwarkTauntRadius);
        grid.TryPlace(bulwark.Id, farBulPos, UnitFootprint.Single);
        grid.TryPlace(cmd.Id, cmdPos, UnitFootprint.Single);
        grid.TryPlace(assassin.Id, foePos, UnitFootprint.Single);

        MovementDecision intercept = policy.DecideMove(new MovementSituation(
            new PositionedUnit(bulwark, farBulPos),
            new PositionedUnit(assassin, foePos),
            [new PositionedUnit(assassin, foePos)],
            [new PositionedUnit(cmd, cmdPos)],
            grid,
            EmptyThreatTable.Instance));
        Assert.Equal(MovementActionType.Step, intercept.Action);
        Assert.True(intercept.Destination!.Value.DistanceTo(cmdPos) < farBulPos.DistanceTo(cmdPos));
    }

    [Fact]
    public void BulwarkMovementHoldsFrontlineWhenAlreadyTauntingThreat()
    {
        var grid = new BattlefieldGrid(BattlefieldLayout.Standard7x6);
        var pathfinder = new AStarHexPathfinder();
        var policy = new BulwarkMovementPolicy(pathfinder, new ApproachTargetMovementPolicy(pathfinder));

        Unit bulwark = NewUnit(1, Faction.Player).Moving(MovementArchetype.Bulwark).Build();
        Unit cmd = NewUnit(2, Faction.Player).OfClass(UnitClass.Commander).Build();
        Unit assassin = NewUnit(3, Faction.Enemy).Build();

        HexCoord bulPos = HexCoord.FromOffset(3, 0);
        HexCoord cmdPos = HexCoord.FromOffset(1, 2);
        HexCoord foePos = HexCoord.FromOffset(3, 2);
        Assert.True(bulPos.DistanceTo(foePos) <= ThreatTuning.BulwarkTauntRadius);
        grid.TryPlace(bulwark.Id, bulPos, UnitFootprint.Single);
        grid.TryPlace(cmd.Id, cmdPos, UnitFootprint.Single);
        grid.TryPlace(assassin.Id, foePos, UnitFootprint.Single);

        MovementDecision engage = policy.DecideMove(new MovementSituation(
            new PositionedUnit(bulwark, bulPos),
            new PositionedUnit(assassin, foePos),
            [new PositionedUnit(assassin, foePos)],
            [new PositionedUnit(cmd, cmdPos)],
            grid,
            EmptyThreatTable.Instance));
        Assert.Equal(MovementActionType.Step, engage.Action);
        Assert.Equal(1, engage.Destination!.Value.DistanceTo(foePos));
    }

    [Fact]
    public void AbilityTacticsGatesEmptySelfAoeAndFullHealAndAlignsLineAndSplashTargets()
    {
        Unit caster = NewUnit(1, Faction.Enemy).WithRange(4).Build();
        Unit primary = NewUnit(2, Faction.Player).Build();
        Unit linedUp = NewUnit(3, Faction.Player).Build();
        Unit clumped = NewUnit(4, Faction.Player).Build();

        var selfAoe = new AbilityDefinition(new AbilityDefId("a1"), "Spin", "d",
            [new TargetedStep(new WithinRadiusSelector(TargetSide.Enemies, new HexPoint([HexAnchor.SourceHex], null), 1), [], [])]);
        Assert.False(AbilityTactics.ShouldCast(selfAoe, new AbilityCastContext(
            new PositionedUnit(caster, HexCoord.FromOffset(0, 2)), [new PositionedUnit(primary, HexCoord.FromOffset(3, 2))], [], BattlePolarity.Solar)));

        var healAlly = new AbilityDefinition(new AbilityDefId("a2"), "Mend", "d",
            [new TargetedStep(new AllSelector(TargetSide.Allies), [new HealAction(new FlatAmount(10))], [])]);
        Assert.False(AbilityTactics.ShouldCast(healAlly, new AbilityCastContext(
            new PositionedUnit(caster, HexCoord.FromOffset(0, 2)), [], [new PositionedUnit(primary, HexCoord.FromOffset(1, 2))], BattlePolarity.Solar)));

        var beam = new AbilityDefinition(new AbilityDefId("a3"), "Beam", "d",
            [new TargetedStep(new HexLineSelector(TargetSide.Enemies, 4), [], [])]);
        var ctx = new AbilityCastContext(
            new PositionedUnit(caster, HexCoord.FromOffset(0, 2)),
            [new PositionedUnit(primary, HexCoord.FromOffset(1, 0)), new PositionedUnit(linedUp, HexCoord.FromOffset(2, 2)), new PositionedUnit(clumped, HexCoord.FromOffset(4, 2))],
            [],
            BattlePolarity.Solar);
        Assert.Equal(clumped.Id, AbilityTactics.ChooseCastTarget(beam, ctx, new PositionedUnit(primary, HexCoord.FromOffset(1, 0))).Unit.Id);

        var splash = new AbilityDefinition(new AbilityDefId("a4"), "Mortar", "d",
            [new TargetedStep(new WithinRadiusSelector(TargetSide.Enemies, new HexPoint([HexAnchor.TargetHex], null), 1), [], [])]);
        var splashCtx = new AbilityCastContext(
            new PositionedUnit(caster, HexCoord.FromOffset(0, 2)),
            [new PositionedUnit(primary, HexCoord.FromOffset(1, 0)), new PositionedUnit(linedUp, HexCoord.FromOffset(3, 2)), new PositionedUnit(clumped, HexCoord.FromOffset(4, 2))],
            [],
            BattlePolarity.Solar);
        Assert.Equal(linedUp.Id, AbilityTactics.ChooseCastTarget(splash, splashCtx, new PositionedUnit(primary, HexCoord.FromOffset(1, 0))).Unit.Id);
    }

    [Fact]
    public void AbilityTacticsBoundsUnboundedHexLineTargetToCasterRange()
    {
        Unit shortCaster = NewUnit(5, Faction.Enemy).WithRange(2).Build();
        Unit nearEnemy = NewUnit(6, Faction.Player).Build();
        Unit farEnemy = NewUnit(7, Faction.Player).Build();

        var boundedBeam = new AbilityDefinition(new AbilityDefId("a3b"), "BoundedBeam", "d",
            [new TargetedStep(new HexLineSelector(TargetSide.Enemies, null), [], [])]);
        var ctx = new AbilityCastContext(
            new PositionedUnit(shortCaster, HexCoord.FromOffset(0, 2)),
            [new PositionedUnit(nearEnemy, HexCoord.FromOffset(2, 2)), new PositionedUnit(farEnemy, HexCoord.FromOffset(4, 2))],
            [],
            BattlePolarity.Solar);

        Assert.Equal(nearEnemy.Id, AbilityTactics.ChooseCastTarget(boundedBeam, ctx, new PositionedUnit(nearEnemy, HexCoord.FromOffset(2, 2))).Unit.Id);
    }

    [Fact]
    public void AbilityTacticsHoldsCombinedHealAndCleanseUntilAnAllyIsHurtOrDebuffed()
    {
        Unit medic = NewUnit(10, Faction.Player).Build();
        Unit ally = NewUnit(11, Faction.Player).Build();
        var triagePulse = new AbilityDefinition(
            new AbilityDefId("ab_triage"),
            "Triage Pulse",
            "d",
            [
                new TargetedStep(
                    new WithinRadiusSelector(TargetSide.Allies, new HexPoint([HexAnchor.SourceHex], null), 2),
                    [new HealAction(new FlatAmount(14))],
                    []),
                new TargetedStep(
                    new LowestHealthRatioSelector(TargetSide.Allies),
                    [new CleanseAction(), new HealAction(new FlatAmount(10))],
                    [])
            ]);

        AbilityCastContext context = new(
            new PositionedUnit(medic, HexCoord.FromOffset(0, 2)),
            [],
            [new PositionedUnit(ally, HexCoord.FromOffset(1, 2))],
            BattlePolarity.Solar);

        Assert.False(AbilityTactics.ShouldCast(triagePulse, context));

        ally.AddStatusStacks(StatusType.Blight, 1);
        Assert.True(AbilityTactics.ShouldCast(triagePulse, context));

        ally.CleanseNegativeStatuses();
        Assert.False(AbilityTactics.ShouldCast(triagePulse, context));

        ally.ApplyDamage(15, DamageType.True);
        Assert.True(AbilityTactics.ShouldCast(triagePulse, context));
    }

    [Fact]
    public void BlockedMeleeUnitFallsBackToAdjacentLivingEnemyAndIdenticalRunsMatchHash()
    {
        ulong RunBlockedBattle()
        {
            UnitDefinition cmdDef = new UnitDefinitionBuilder().Named(new UnitDefId("cmd"), "Cmd").OfClass(UnitClass.Commander).WithMaxMana(0).Build();
            UnitDefinition bruiserDef = new UnitDefinitionBuilder().Named(new UnitDefId("b"), "B").Targeting(TargetingPriority.Furthest).WithRange(1).WithAttack(12).WithMaxMana(0).Build();
            UnitDefinition wallDef = new UnitDefinitionBuilder().Named(new UnitDefId("w"), "W").OfClass(UnitClass.Champion).WithMaxHp(200).WithRange(1).WithAttack(0).WithMaxMana(0).Build();
            BattleAggregate battle = BuildMinimalBattle(cmdDef, bruiserDef, wallDef);

            battle.TryDeployUnitFromCard(bruiserDef.Id, Faction.Player, HexCoord.FromOffset(1, 2), new CardInstanceId(1), DeployedCardLoadouts.Plain);
            battle.BeginClashPulse(BattleAggregate.DefaultPulseDurationTicks);
            var tickService = new CombatTickService(new TargetingPolicyResolver(), new MovementPolicyResolver(new AStarHexPathfinder()), new EffectExecutor());
            for (int i = 0; i < 40; i++)
            {
                tickService.StepTick(battle);
            }

            Assert.Contains(battle.GetAliveUnits(Faction.Enemy), e => e.CurrentHp < e.Stats.MaxHp);
            return StateHasher.ComputeHash(battle);
        }

        Assert.Equal(RunBlockedBattle(), RunBlockedBattle());
    }

    [Fact]
    public void LowestHealthChooserScreensEnemyCommanderBehindAllies()
    {
        UnitDefinition playerCmd = new UnitDefinitionBuilder().Named(new UnitDefId("pc"), "PC").OfClass(UnitClass.Commander).Build();
        UnitDefinition enemyCmd = new UnitDefinitionBuilder().Named(new UnitDefId("ec"), "EC").OfClass(UnitClass.Commander).WithMaxHp(200).Build();
        UnitDefinition enemyAlly = new UnitDefinitionBuilder().Named(new UnitDefId("ea"), "EA").OfClass(UnitClass.Champion).WithMaxHp(200).Build();
        var units = new Dictionary<UnitDefId, UnitDefinition> { [playerCmd.Id] = playerCmd, [enemyCmd.Id] = enemyCmd, [enemyAlly.Id] = enemyAlly };
        var rng = new DeterministicRng(7UL);
        var battle = new BattleAggregate(
            new BattleServices(new BattlefieldGrid(BattlefieldLayout.Standard7x6), new DeckAggregate([], rng), new SynchronousDomainEventBus(), rng, new EffectExecutor(), []),
            new BattleSetup(
                new EncounterDefinition(new EncounterDefId("e2"), "E2", [new EnemySpawnSpec(enemyCmd.Id, 4, 2, StartingTier: PromotionTiers.Base), new EnemySpawnSpec(enemyAlly.Id, 3, 2, StartingTier: PromotionTiers.Base)], BattlefieldLayout.Standard7x6, EncounterTier.Skirmish),
                new BattleSector(1, 0, 0, SectorModifier.None),
                new BattleCommander(playerCmd, 80, 80, []),
                [],
                units,
                new Dictionary<AugmentDefId, TriggerDefinition>()));

        Unit caster = battle.GetAliveUnits(Faction.Player)[0];
        Unit cmdUnit = battle.GetAliveUnits(Faction.Enemy).Single(u => u.IsCommander);
        Unit allyUnit = battle.GetAliveUnits(Faction.Enemy).Single(u => !u.IsCommander);
        battle.DealDamage(null, cmdUnit.Id, 190, DamageType.True, DamageOrigin.Ability);
        int cmdHpBefore = cmdUnit.CurrentHp;
        var step = new TargetedStep(new LowestHealthSelector(TargetSide.Enemies), [new DamageAction(DamageType.Flux, new FlatAmount(5))], []);
        new EffectExecutor().Execute([step], new EffectContext(battle, caster, Faction.Player, allyUnit, null, null, 0));

        Assert.Equal(cmdHpBefore, cmdUnit.CurrentHp);
        Assert.True(allyUnit.CurrentHp < allyUnit.Stats.MaxHp);
    }

    private static BattleAggregate BuildMinimalBattle(UnitDefinition cmdDef, UnitDefinition playerDef, UnitDefinition enemyDef)
    {
        var rng = new DeterministicRng(12345UL);
        var units = new Dictionary<UnitDefId, UnitDefinition> { [cmdDef.Id] = cmdDef, [playerDef.Id] = playerDef, [enemyDef.Id] = enemyDef };
        return new BattleAggregate(
            new BattleServices(new BattlefieldGrid(BattlefieldLayout.Standard7x6), new DeckAggregate([], rng), new SynchronousDomainEventBus(), rng, new EffectExecutor(), []),
            new BattleSetup(
                new EncounterDefinition(new EncounterDefId("enc"), "Enc", [new EnemySpawnSpec(enemyDef.Id, 2, 1, StartingTier: PromotionTiers.Base), new EnemySpawnSpec(enemyDef.Id, 2, 2, StartingTier: PromotionTiers.Base), new EnemySpawnSpec(enemyDef.Id, 6, 2, StartingTier: PromotionTiers.Base)], BattlefieldLayout.Standard7x6, EncounterTier.Skirmish),
                new BattleSector(1, 0, 0, SectorModifier.None),
                new BattleCommander(cmdDef, 80, 80, []),
                [],
                units,
                new Dictionary<AugmentDefId, TriggerDefinition>()));
    }
}
