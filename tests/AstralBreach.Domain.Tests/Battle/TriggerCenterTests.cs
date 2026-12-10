using AstralBreach.Domain.Battle;
using AstralBreach.Domain.Combat.Entities;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Content.Effects;
using AstralBreach.Domain.Content.Effects.Actions;
using AstralBreach.Domain.Content.Effects.Amounts;
using AstralBreach.Domain.Content.Effects.Targeting;
using AstralBreach.Domain.Events;
using AstralBreach.Domain.Primitives;
using AstralBreach.Domain.Tests.Combat;

namespace AstralBreach.Domain.Tests.Battle;

/// <summary>
/// Trigger target hexes and the <see cref="HexAnchor.FrontlineAlly"/> anchor: event triggers center on the event's
/// target rather than the trigger's source, and frontline targeting selects the side's forward-most cluster.
/// </summary>
public sealed class TriggerCenterTests
{
    private const int TriggerDamage = 12;
    private const int TriggerShield = 12;
    private static readonly UnitDefId AllyId = new("unit_net_ally");
    private static readonly UnitDefId EnemyId = BattleBuilder.EnemyId;

    [Fact]
    public void UnitShiftedRelicCenteredOnPrimaryTargetOrTargetHexHitsEnemiesAroundShiftingAllyNotCommander()
    {
        HexCoord commanderAdjacentEnemy = HexCoord.FromOffset(1, 2);
        HexCoord shifterStart = HexCoord.FromOffset(2, 0);
        HexCoord shifterDest = HexCoord.FromOffset(4, 1);
        HexCoord destAdjacentEnemy = HexCoord.FromOffset(5, 1);
        var relic = RelicTrigger(
            "relic_net_shift",
            DomainEventKinds.For<UnitShiftedEvent>(),
            TriggerScope.Allied,
            new WithinRadiusSelector(TargetSide.Enemies, new HexPoint([HexAnchor.TargetHex], null), Radius: 1),
            new DamageAction(DamageType.True, new FlatAmount(TriggerDamage)));
        BattleAggregate battle = new BattleBuilder()
            .WithUnit(AllyDefinition())
            .WithSpawns(
                new EnemySpawnSpec(EnemyId, commanderAdjacentEnemy.ToOffset().Col, commanderAdjacentEnemy.ToOffset().Row, StartingTier: PromotionTiers.Base),
                new EnemySpawnSpec(EnemyId, destAdjacentEnemy.ToOffset().Col, destAdjacentEnemy.ToOffset().Row, StartingTier: PromotionTiers.Base))
            .WithRelic(relic)
            .Build();
        Unit shifter = DeployAlly(battle, shifterStart);
        Assert.True(battle.TryBlinkUnit(shifter.Id, shifterDest));

        battle.NotifyUnitShifted(shifter.Id, shifterStart, shifterDest, wasForced: false);
        battle.EventBus.Flush();

        Unit nearCommander = EnemyAt(battle, commanderAdjacentEnemy);
        Unit nearShifter = EnemyAt(battle, destAdjacentEnemy);
        Assert.Equal(nearCommander.Stats.MaxHp, nearCommander.CurrentHp);
        Assert.Equal(nearShifter.Stats.MaxHp - TriggerDamage, nearShifter.CurrentHp);
    }

    [Fact]
    public void AttackExecutedTriggerCentersOnTargetNotRangedAttacker()
    {
        HexCoord attackerHex = HexCoord.FromOffset(0, 0);
        HexCoord nearAttackerHex = HexCoord.FromOffset(1, 0);
        HexCoord primaryTargetHex = HexCoord.FromOffset(4, 2);
        HexCoord splashVictimHex = HexCoord.FromOffset(5, 2);
        var augmentId = new AugmentDefId("aug_net_splash");
        var augment = new TriggerDefinition(
            augmentId,
            "Net Splash",
            string.Empty,
            new TriggerReaction(
                DomainEventKinds.For<AttackExecutedEvent>(),
                TriggerPriority.Augment,
                TriggerScope.Owner,
                [new TargetedStep(
                    new WithinRadiusSelector(TargetSide.Enemies, new HexPoint([HexAnchor.PrimaryTarget], null), Radius: 1),
                    [new DamageAction(DamageType.True, new FlatAmount(TriggerDamage))],
                    [])],
                AfterActivations: 1,
                FireOnce: false),
            new TriggerAttachment());
        BattleAggregate battle = new BattleBuilder()
            .WithUnit(AllyDefinition())
            .WithAugment(augmentId, augment)
            .WithSpawns(
                new EnemySpawnSpec(EnemyId, nearAttackerHex.ToOffset().Col, nearAttackerHex.ToOffset().Row, StartingTier: PromotionTiers.Base),
                new EnemySpawnSpec(EnemyId, primaryTargetHex.ToOffset().Col, primaryTargetHex.ToOffset().Row, StartingTier: PromotionTiers.Base),
                new EnemySpawnSpec(EnemyId, splashVictimHex.ToOffset().Col, splashVictimHex.ToOffset().Row, StartingTier: PromotionTiers.Base))
            .Build();
        Unit attacker = DeployAlly(battle, attackerHex);
        Assert.True(battle.TryAttachAugment(attacker.Id, augmentId));
        Unit primaryTarget = EnemyAt(battle, primaryTargetHex);

        battle.EventBus.Publish(new AttackExecutedEvent(battle.CurrentTick, attacker.Id, primaryTarget.Id, Damage: 5, IsCritical: false));
        battle.EventBus.Flush();

        Unit nearAttacker = EnemyAt(battle, nearAttackerHex);
        Unit splashVictim = EnemyAt(battle, splashVictimHex);
        Assert.Equal(nearAttacker.Stats.MaxHp, nearAttacker.CurrentHp);
        Assert.Equal(splashVictim.Stats.MaxHp - TriggerDamage, splashVictim.CurrentHp);
    }

    [Fact]
    public void AbilityCastTriggerWithTargetHexCentersOnCastTargetNotCaster()
    {
        HexCoord casterHex = HexCoord.FromOffset(0, 0);
        HexCoord nearCasterHex = HexCoord.FromOffset(1, 0);
        HexCoord castTargetHex = HexCoord.FromOffset(4, 2);
        HexCoord nearTargetHex = HexCoord.FromOffset(5, 2);
        var innate = new TriggerDefinition(
            new AugmentDefId("innate_net_cast_aoe"),
            "Net Cast AoE",
            string.Empty,
            new TriggerReaction(
                DomainEventKinds.For<AbilityCastEvent>(),
                TriggerPriority.Innate,
                TriggerScope.Owner,
                [new TargetedStep(
                    new WithinRadiusSelector(TargetSide.Enemies, new HexPoint([HexAnchor.TargetHex, HexAnchor.PrimaryTarget, HexAnchor.SourceHex], null), Radius: 1),
                    [new DamageAction(DamageType.True, new FlatAmount(TriggerDamage))],
                    [])],
                AfterActivations: 1,
                FireOnce: false),
            new TriggerAttachment());
        UnitDefinition casterDef = new UnitDefinitionBuilder().Named(AllyId, "Net Caster").WithInnateTriggers(innate).Build();
        BattleAggregate battle = new BattleBuilder()
            .WithUnit(casterDef)
            .WithSpawns(
                new EnemySpawnSpec(EnemyId, nearCasterHex.ToOffset().Col, nearCasterHex.ToOffset().Row, StartingTier: PromotionTiers.Base),
                new EnemySpawnSpec(EnemyId, castTargetHex.ToOffset().Col, castTargetHex.ToOffset().Row, StartingTier: PromotionTiers.Base),
                new EnemySpawnSpec(EnemyId, nearTargetHex.ToOffset().Col, nearTargetHex.ToOffset().Row, StartingTier: PromotionTiers.Base))
            .Build();
        Unit caster = DeployAlly(battle, casterHex);
        Unit castTarget = EnemyAt(battle, castTargetHex);

        battle.EventBus.Publish(new AbilityCastEvent(battle.CurrentTick, caster.Id, new AbilityDefId("ab_net"), castTarget.Id));
        battle.EventBus.Flush();

        Assert.Equal(EnemyAt(battle, nearCasterHex).Stats.MaxHp, EnemyAt(battle, nearCasterHex).CurrentHp);
        Assert.Equal(EnemyAt(battle, nearTargetHex).Stats.MaxHp - TriggerDamage, EnemyAt(battle, nearTargetHex).CurrentHp);
    }

    [Fact]
    public void KilledAttackTargetLeavesTargetHexEmptyInsteadOfFallingBackToAttackerHex()
    {
        HexCoord attackerHex = HexCoord.FromOffset(0, 0);
        HexCoord nearAttackerHex = HexCoord.FromOffset(1, 0);
        HexCoord slainTargetHex = HexCoord.FromOffset(5, 2);
        var augmentId = new AugmentDefId("aug_net_target_hex");
        var augment = new TriggerDefinition(
            augmentId,
            "Net Target Hex",
            string.Empty,
            new TriggerReaction(
                DomainEventKinds.For<AttackExecutedEvent>(),
                TriggerPriority.Augment,
                TriggerScope.Owner,
                [new TargetedStep(
                    new WithinRadiusSelector(TargetSide.Enemies, new HexPoint([HexAnchor.TargetHex], null), Radius: 1),
                    [new DamageAction(DamageType.True, new FlatAmount(TriggerDamage))],
                    [])],
                AfterActivations: 1,
                FireOnce: false),
            new TriggerAttachment());
        BattleAggregate battle = new BattleBuilder()
            .WithUnit(AllyDefinition())
            .WithAugment(augmentId, augment)
            .WithSpawns(
                new EnemySpawnSpec(EnemyId, nearAttackerHex.ToOffset().Col, nearAttackerHex.ToOffset().Row, StartingTier: PromotionTiers.Base),
                new EnemySpawnSpec(EnemyId, slainTargetHex.ToOffset().Col, slainTargetHex.ToOffset().Row, StartingTier: PromotionTiers.Base))
            .Build();
        Unit attacker = DeployAlly(battle, attackerHex);
        Assert.True(battle.TryAttachAugment(attacker.Id, augmentId));
        Unit slainTarget = EnemyAt(battle, slainTargetHex);
        battle.DealDamage(attacker.Id, slainTarget.Id, 10_000, DamageType.True, DamageOrigin.Attack);

        battle.EventBus.Publish(new AttackExecutedEvent(battle.CurrentTick, attacker.Id, slainTarget.Id, Damage: 10_000, IsCritical: false));
        battle.EventBus.Flush();

        Unit nearAttacker = EnemyAt(battle, nearAttackerHex);
        Assert.Equal(nearAttacker.Stats.MaxHp, nearAttacker.CurrentHp);
    }

    [Fact]
    public void UnitShiftedEventPreservesLandingHexWhenShifterHasLeftTheBoard()
    {
        HexCoord shifterStart = HexCoord.FromOffset(2, 0);
        HexCoord shifterDest = HexCoord.FromOffset(4, 1);
        HexCoord destAdjacentEnemy = HexCoord.FromOffset(5, 1);
        var relic = RelicTrigger(
            "relic_net_shift_to",
            DomainEventKinds.For<UnitShiftedEvent>(),
            TriggerScope.Allied,
            new WithinRadiusSelector(TargetSide.Enemies, new HexPoint([HexAnchor.TargetHex], null), Radius: 1),
            new DamageAction(DamageType.True, new FlatAmount(TriggerDamage)));
        BattleAggregate battle = new BattleBuilder()
            .WithUnit(AllyDefinition())
            .WithSpawns(new EnemySpawnSpec(EnemyId, destAdjacentEnemy.ToOffset().Col, destAdjacentEnemy.ToOffset().Row, StartingTier: PromotionTiers.Base))
            .WithRelic(relic)
            .Build();
        Unit shifter = DeployAlly(battle, shifterStart);
        battle.DespawnUnit(shifter.Id);

        battle.EventBus.Publish(new UnitShiftedEvent(battle.CurrentTick, shifter.Id, shifterStart, shifterDest, WasForced: false));
        battle.EventBus.Flush();

        Unit nearLanding = EnemyAt(battle, destAdjacentEnemy);
        Assert.Equal(nearLanding.Stats.MaxHp - TriggerDamage, nearLanding.CurrentHp);
    }

    [Fact]
    public void ActorlessPulseStartedRelicStillResolvesTargetHexToCommander()
    {
        var relic = RelicTrigger(
            "relic_net_pulse_commander",
            DomainEventKinds.For<PulseStartedEvent>(),
            TriggerScope.Any,
            new WithinRadiusSelector(TargetSide.Allies, new HexPoint([HexAnchor.TargetHex], null), Radius: 1),
            new GrantShieldAction(new FlatAmount(TriggerShield)));
        BattleAggregate battle = new BattleBuilder()
            .WithUnit(AllyDefinition())
            .WithRelic(relic)
            .Build();
        Unit distantAlly = DeployAlly(battle, HexCoord.FromOffset(2, 5));

        battle.BeginClashPulse(BattleAggregate.DefaultPulseDurationTicks);

        Assert.Equal(TriggerShield, battle.PlayerCommander.Shield);
        Assert.Equal(0, distantAlly.Shield);
    }

    [Fact]
    public void FrontlineAllyAnchorShieldsForwardMostClusterNotBacklineCommander()
    {
        var relic = RelicTrigger(
            "relic_net_frontline",
            DomainEventKinds.For<PulseStartedEvent>(),
            TriggerScope.Any,
            new WithinRadiusSelector(TargetSide.Allies, new HexPoint([HexAnchor.FrontlineAlly], null), Radius: 1),
            new GrantShieldAction(new FlatAmount(TriggerShield)));
        BattleAggregate battle = new BattleBuilder()
            .WithUnit(AllyDefinition())
            .WithRelic(relic)
            .Build();
        Unit loneFront = DeployAlly(battle, HexCoord.FromOffset(2, 0), cardId: 1);
        Unit clusterLead = DeployAlly(battle, HexCoord.FromOffset(2, 4), cardId: 2);
        Unit clusterWing = DeployAlly(battle, HexCoord.FromOffset(2, 5), cardId: 3);

        battle.BeginClashPulse(BattleAggregate.DefaultPulseDurationTicks);

        Assert.Equal(0, battle.PlayerCommander.Shield);
        Assert.Equal(0, loneFront.Shield);
        Assert.Equal(TriggerShield, clusterLead.Shield);
        Assert.Equal(TriggerShield, clusterWing.Shield);
    }

    [Fact]
    public void FrontlineAllyAnchorForEnemySideSelectsLowestColumn()
    {
        var innate = new TriggerDefinition(
            new AugmentDefId("innate_net_enemy_frontline"),
            "Enemy Frontline Shield",
            string.Empty,
            new TriggerReaction(
                DomainEventKinds.For<PulseStartedEvent>(),
                TriggerPriority.Innate,
                TriggerScope.Any,
                [new TargetedStep(
                    new WithinRadiusSelector(TargetSide.Allies, new HexPoint([HexAnchor.FrontlineAlly], null), Radius: 1),
                    [new GrantShieldAction(new FlatAmount(TriggerShield))],
                    [])],
                AfterActivations: 1,
                FireOnce: false),
            new TriggerAttachment());
        UnitDefinition backliner = new UnitDefinitionBuilder().Named(new UnitDefId("unit_net_enemy_back"), "Back").WithInnateTriggers(innate).Build();
        BattleAggregate battle = new BattleBuilder()
            .WithUnit(backliner)
            .WithSpawns(
                new EnemySpawnSpec(backliner.Id, 6, 5, StartingTier: PromotionTiers.Base),
                new EnemySpawnSpec(EnemyId, 4, 1, StartingTier: PromotionTiers.Base))
            .Build();

        battle.BeginClashPulse(BattleAggregate.DefaultPulseDurationTicks);

        Unit frontEnemy = EnemyAt(battle, HexCoord.FromOffset(4, 1));
        Unit backEnemy = EnemyAt(battle, HexCoord.FromOffset(6, 5));
        Assert.Equal(TriggerShield, frontEnemy.Shield);
        Assert.Equal(0, backEnemy.Shield);
    }

    [Fact]
    public void FrontlineAllyAnchorFallsBackToCommanderWhenAlone()
    {
        var relic = RelicTrigger(
            "relic_net_frontline_solo",
            DomainEventKinds.For<PulseStartedEvent>(),
            TriggerScope.Any,
            new WithinRadiusSelector(TargetSide.Allies, new HexPoint([HexAnchor.FrontlineAlly], null), Radius: 1),
            new GrantShieldAction(new FlatAmount(TriggerShield)));
        BattleAggregate battle = new BattleBuilder().WithRelic(relic).Build();

        battle.BeginClashPulse(BattleAggregate.DefaultPulseDurationTicks);

        Assert.Equal(TriggerShield, battle.PlayerCommander.Shield);
    }

    [Fact]
    public void ForwardColumnOrdersHigherColumnsForPlayerLowerForEnemyAndRejectsInvalidFaction()
    {
        HexCoord left = HexCoord.FromOffset(1, 2);
        HexCoord right = HexCoord.FromOffset(5, 2);

        Assert.True(Faction.Player.ForwardColumn(right) > Faction.Player.ForwardColumn(left));
        Assert.True(Faction.Enemy.ForwardColumn(left) > Faction.Enemy.ForwardColumn(right));
        Assert.Throws<ArgumentOutOfRangeException>(() => ((Faction)99).ForwardColumn(left));
    }

    private static UnitDefinition AllyDefinition() => new UnitDefinitionBuilder().Named(AllyId, "Net Ally").Build();

    private static Unit DeployAlly(BattleAggregate battle, HexCoord hex, int cardId = 1) =>
        battle.TryDeployUnitFromCard(AllyId, Faction.Player, hex, new CardInstanceId(cardId), DeployedCardLoadouts.Plain)
            ?? throw new InvalidOperationException($"Failed to deploy test ally at {hex}.");

    private static Unit EnemyAt(BattleAggregate battle, HexCoord hex)
    {
        UnitId id = battle.Grid.GetOccupant(hex) ?? throw new InvalidOperationException($"Expected enemy at {hex}.");
        return battle.GetUnit(id);
    }

    private static RelicDefinition RelicTrigger(
        string id,
        DomainEventKind eventKind,
        TriggerScope scope,
        TargetSelector selector,
        UnitAction action) =>
        new(
            new RelicDefId(id),
            id,
            string.Empty,
            FactionTags.Neutral,
            Trigger: new TriggerDefinition(
                new AugmentDefId($"{id}_trigger"),
                id,
                string.Empty,
                new TriggerReaction(
                    eventKind,
                    TriggerPriority.Relic,
                    scope,
                    [new TargetedStep(selector, [action], [])],
                    AfterActivations: 1,
                    FireOnce: false),
                new TriggerAttachment()));
}
