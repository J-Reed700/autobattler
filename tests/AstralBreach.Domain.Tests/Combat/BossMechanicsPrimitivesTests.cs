using System.Collections.Immutable;
using AstralBreach.Domain.Battle;
using AstralBreach.Domain.Battle.Setup;
using AstralBreach.Domain.Combat.Abilities;
using AstralBreach.Domain.Combat.Abilities.Execution;
using AstralBreach.Domain.Combat.Entities;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Content.Effects;
using AstralBreach.Domain.Content.Effects.Actions;
using AstralBreach.Domain.Content.Effects.Targeting;
using AstralBreach.Domain.Deck;
using AstralBreach.Domain.Events;
using AstralBreach.Domain.Primitives;
using AstralBreach.Domain.Spatial;

namespace AstralBreach.Domain.Tests.Combat;

public sealed class BossMechanicsPrimitivesTests
{
    private static readonly UnitDefId CmdId = new("prim_cmd");
    private static readonly UnitDefId TrooperId = new("prim_trooper");
    private static readonly UnitDefId BroodlingId = new("prim_broodling");
    private static readonly UnitDefId EggId = new("prim_egg");
    private static readonly UnitDefId BossId = new("prim_boss");

    [Fact]
    public void DrainManaActionReducesTargetManaClampedAtZeroAndPublishesEvent()
    {
        BattleAggregate battle = BuildBattle([new EnemySpawnSpec(TrooperId, 6, 3, StartingTier: PromotionTiers.Base)], BattlefieldLayout.Colossal9x7, out RecordingEventListener events);
        Unit target = battle.GetAliveUnits(Faction.Enemy).Single();
        battle.GrantMana(null, target.Id, 30);
        battle.EventBus.Flush();

        var executor = new EffectExecutor();
        var ctx = new EffectContext(battle, battle.PlayerCommander, Faction.Player, target, battle.Grid.GetUnitPosition(target.Id), null, 0);
        executor.Execute([new TargetedStep(new PrimaryTargetSelector(), [new DrainManaAction(20)], [])], ctx);
        battle.EventBus.Flush();
        Assert.Equal(10, target.Mana);

        executor.Execute([new TargetedStep(new PrimaryTargetSelector(), [new DrainManaAction(50)], [])], ctx);
        battle.EventBus.Flush();
        Assert.Equal(0, target.Mana);
        Assert.Contains(events.Events.OfType<ManaChangedEvent>(), e => e.TargetId == target.Id && e.Delta == -20);
        Assert.Contains(events.Events.OfType<ManaChangedEvent>(), e => e.TargetId == target.Id && e.Delta == -10);
    }

    [Fact]
    public void TriggerCountdownFiresOnNthActivationAndDespawnRemovesUnitWithoutKillEventsOrRewards()
    {
        BattleAggregate battle = BuildBattle(
            [new EnemySpawnSpec(EggId, 6, 3, StartingTier: PromotionTiers.Base), new EnemySpawnSpec(BossId, 6, 5, StartingTier: PromotionTiers.Base)],
            BattlefieldLayout.Colossal9x7,
            out RecordingEventListener events,
            eggTrigger: HatchTrigger(),
            relics: [FirstKillBountyRelic()]);

        Unit egg = battle.GetAliveUnits(Faction.Enemy).Single(u => u.Definition.Id == EggId);
        HexCoord eggHex = battle.Grid.GetUnitPosition(egg.Id)!.Value;

        // Activation 1: countdown not met yet.
        battle.BeginClashPulse(10);
        Assert.True(egg.IsAlive);
        Assert.DoesNotContain(battle.GetAliveUnits(Faction.Enemy), u => u.Definition.Id == BroodlingId);

        // Activation 2: hatches, despawns cleanly without UnitDiedEvent or kill bounty, spawns broodling on vacated hex.
        battle.EndClashPulse();
        battle.BeginClashPulse(10);
        Assert.False(egg.IsAlive);
        Assert.True(egg.IsDespawned);
        Assert.DoesNotContain(events.Events, e => e is UnitDiedEvent);
        Assert.Contains(events.Events.OfType<UnitDespawnedEvent>(), e => e.UnitId == egg.Id && e.LastPosition == eggHex);
        Assert.Equal(0, battle.BankedEnergyForNextPhase);

        Unit broodling = Assert.Single(battle.GetAliveUnits(Faction.Enemy), u => u.Definition.Id == BroodlingId);
        Assert.Equal(eggHex, battle.Grid.GetUnitPosition(broodling.Id));

        // Activation 3: the despawned egg is no longer alive and cannot hatch a second time.
        battle.EndClashPulse();
        battle.BeginClashPulse(10);
        Assert.Single(battle.GetAliveUnits(Faction.Enemy), u => u.Definition.Id == BroodlingId);
    }

    [Fact]
    public void FireOnceTriggerOnLivingUnitFiresOnlyOnceAcrossSubsequentActivations()
    {
        var oneShotTrigger = new TriggerDefinition(
            new AugmentDefId("living_once"),
            "One-Shot Pulse",
            "On 2nd pulse, drains 10 mana from enemies once while staying alive.",
            new TriggerReaction(
                DomainEventKinds.For<PulseStartedEvent>(),
                TriggerPriority.Innate,
                TriggerScope.Any,
                [new TargetedStep(new AllSelector(TargetSide.Enemies), [new DrainManaAction(10)], [])],
                AfterActivations: 2,
                FireOnce: true),
            new TriggerAttachment(ArmamentSlot.Augment, default));

        BattleAggregate battle = BuildBattle(
            [new EnemySpawnSpec(EggId, 6, 3, StartingTier: PromotionTiers.Base)],
            BattlefieldLayout.Colossal9x7,
            out _,
            eggTrigger: oneShotTrigger);

        Unit commander = battle.GetUnit(battle.PlayerCommanderId);
        commander.AddMana(50);

        // Pulse 1: countdown not met.
        battle.BeginClashPulse(10);
        Assert.Equal(50.0, commander.Mana);

        // Pulse 2: fires once, draining 10 mana while the egg remains alive.
        battle.EndClashPulse();
        battle.BeginClashPulse(10);
        Assert.Equal(40.0, commander.Mana);
        Assert.True(battle.GetAliveUnits(Faction.Enemy).Single(u => u.Definition.Id == EggId).IsAlive);

        // Pulse 3: FireOnce latches so the living unit does not fire a second time.
        battle.EndClashPulse();
        battle.BeginClashPulse(10);
        Assert.Equal(40.0, commander.Mana);
    }

    [Fact]
    public void CountdownWithoutFireOnceFiresAtThresholdAndEveryActivationThereafter()
    {
        var repeatingTrigger = new TriggerDefinition(
            new AugmentDefId("living_repeating"),
            "Repeating Countdown Pulse",
            "Starting on 2nd pulse, drains 10 mana from enemies on every pulse.",
            new TriggerReaction(
                DomainEventKinds.For<PulseStartedEvent>(),
                TriggerPriority.Innate,
                TriggerScope.Any,
                [new TargetedStep(new AllSelector(TargetSide.Enemies), [new DrainManaAction(10)], [])],
                AfterActivations: 2,
                FireOnce: false),
            new TriggerAttachment(ArmamentSlot.Augment, default));

        BattleAggregate battle = BuildBattle(
            [new EnemySpawnSpec(EggId, 6, 3, StartingTier: PromotionTiers.Base)],
            BattlefieldLayout.Colossal9x7,
            out _,
            eggTrigger: repeatingTrigger);

        Unit commander = battle.GetUnit(battle.PlayerCommanderId);
        commander.AddMana(50);

        // Pulse 1: countdown not met yet.
        battle.BeginClashPulse(10);
        Assert.Equal(50.0, commander.Mana);

        // Pulse 2: reaches threshold and fires.
        battle.EndClashPulse();
        battle.BeginClashPulse(10);
        Assert.Equal(40.0, commander.Mana);

        // Pulse 3: FireOnce is false, so subsequent matching activations keep firing.
        battle.EndClashPulse();
        battle.BeginClashPulse(10);
        Assert.Equal(30.0, commander.Mana);
    }

    [Fact]
    public void DespawnDeactivatesOwnersDeathTrigger()
    {
        var deathTrigger = new TriggerDefinition(
            new AugmentDefId("owner_death"),
            "Last Gasp",
            "On owner death, drains 10 mana from enemies.",
            new TriggerReaction(
                DomainEventKinds.For<UnitDiedEvent>(),
                TriggerPriority.Innate,
                TriggerScope.Owner,
                [new TargetedStep(new AllSelector(TargetSide.Enemies), [new DrainManaAction(10)], [])],
                AfterActivations: 1,
                FireOnce: false),
            new TriggerAttachment(ArmamentSlot.Augment, default));

        BattleAggregate battle = BuildBattle(
            [new EnemySpawnSpec(EggId, 6, 3, StartingTier: PromotionTiers.Base)],
            BattlefieldLayout.Colossal9x7,
            out _);

        Unit egg = battle.GetAliveUnits(Faction.Enemy).Single(u => u.Definition.Id == EggId);
        var listener = new DomainTriggerListener(battle, new EffectExecutor(), deathTrigger.Reaction!, egg.Id, Faction.Enemy);
        Assert.True(listener.IsActive);

        battle.DespawnUnit(egg.Id);

        Assert.False(listener.IsActive);
    }

    [Fact]
    public void DespawnRecountsSynergiesForDespawnedUnitsFaction()
    {
        UnitDefinition cmd = PlainUnit(CmdId, UnitClass.Commander, maxHp: 300);
        UnitDefinition chronoA = PlainUnit(TrooperId, UnitClass.Champion, maxHp: 120, traits: [UnitTrait.Chrono]);
        UnitDefinition chronoB = PlainUnit(BroodlingId, UnitClass.Champion, maxHp: 120, traits: [UnitTrait.Chrono]);
        UnitDefinition enemy = PlainUnit(EggId, UnitClass.Champion, maxHp: 120);
        var encounter = new EncounterDefinition(
            new EncounterDefId("enc_syn"), "Synergy Despawn", [new EnemySpawnSpec(EggId, 5, 2, StartingTier: PromotionTiers.Base)], BattlefieldLayout.Standard7x6);

        var bus = new SynchronousDomainEventBus();
        var rng = new DeterministicRng(7);
        var battle = new BattleAggregate(
            new BattleServices(new BattlefieldGrid(BattlefieldLayout.Standard7x6), new DeckAggregate([], rng), bus, rng, new EffectExecutor(), []),
            new BattleSetup(
                encounter,
                new BattleSector(1, 0, 0, SectorModifier.None),
                new BattleCommander(cmd, 300, 300, []),
                [],
                new Dictionary<UnitDefId, UnitDefinition> { [cmd.Id] = cmd, [chronoA.Id] = chronoA, [chronoB.Id] = chronoB, [enemy.Id] = enemy },
                new Dictionary<AugmentDefId, TriggerDefinition>()));

        Unit first = DeployPlayer(battle, TrooperId, HexCoord.FromOffset(1, 1));
        DeployPlayer(battle, BroodlingId, HexCoord.FromOffset(1, 2));
        Assert.Equal(2, battle.SynergiesOf(Faction.Player).Active.Single(s => s.Trait == UnitTrait.Chrono).UniqueUnitCount);

        battle.DespawnUnit(first.Id);
        Assert.Equal(1, battle.SynergiesOf(Faction.Player).Active.Single(s => s.Trait == UnitTrait.Chrono).UniqueUnitCount);
        Assert.Throws<InvalidOperationException>(() => battle.DespawnUnit(first.Id));
    }

    private static TriggerDefinition HatchTrigger() => new(
        new AugmentDefId("egg_hatch"),
        "Clutch Hatch",
        "Hatches on 2nd pulse.",
        new TriggerReaction(
            DomainEventKinds.For<PulseStartedEvent>(),
            TriggerPriority.Innate,
            TriggerScope.Any,
            [
                new TargetedStep(new SelfSelector(), [new DespawnAction()], []),
                new SummonStep(BroodlingId, Count: 1, At: new HexPoint([HexAnchor.SourceHex], null))
            ],
            AfterActivations: 2,
            FireOnce: true),
        new TriggerAttachment(ArmamentSlot.Augment, default));

    private static RelicDefinition FirstKillBountyRelic() => new(
        new RelicDefId("relic_first_kill"),
        "Bounty",
        "Banks 2 energy on first kill.",
        "Neutral",
        Trigger: null,
        Rarity: RelicRarity.Common,
        Modifiers: new RelicPassiveModifiers(Command: new RelicCommandModifiers(FirstKillEnergyBankPerPulse: 2)));

    [Fact]
    public void DomainTriggerListenerRejectsNonPositiveAfterActivations()
    {
        BattleAggregate battle = BuildBattle([new EnemySpawnSpec(TrooperId, 6, 3, StartingTier: PromotionTiers.Base)], BattlefieldLayout.Standard7x6, out _);
        var invalid = new TriggerReaction(
            DomainEventKinds.For<PulseStartedEvent>(),
            TriggerPriority.Innate,
            TriggerScope.Any,
            [new GrantEnergyStep(1)],
            AfterActivations: 0,
            FireOnce: false);

        Assert.Throws<ArgumentOutOfRangeException>(() =>
            new DomainTriggerListener(battle, new EffectExecutor(), invalid, null, Faction.Player));
    }

    [Fact]
    public void RelocateDensestEnemyRowMovesColossalBossAndDisplacesSingleHexOccupantsDeterministically()
    {
        HexCoord bossStart = HexCoord.FromOffset(6, 6);
        BattleAggregate battle = BuildBattle([new EnemySpawnSpec(BossId, 6, 6, StartingTier: PromotionTiers.Base)], BattlefieldLayout.Colossal9x7, out RecordingEventListener events);
        Unit boss = battle.GetAliveUnits(Faction.Enemy).Single();

        // Cluster 3 player units on row 1 so the boss relocates to cover row 1 on the enemy half.
        DeployPlayer(battle, TrooperId, HexCoord.FromOffset(1, 1));
        DeployPlayer(battle, TrooperId, HexCoord.FromOffset(2, 1));
        DeployPlayer(battle, TrooperId, HexCoord.FromOffset(3, 1));

        // Put two single-hex enemy units across the top enemy rows where the boss may land.
        Unit blockerA = battle.TrySummonUnitNear(TrooperId, Faction.Enemy, HexCoord.FromOffset(5, 1))!;
        Unit blockerB = battle.TrySummonUnitNear(TrooperId, Faction.Enemy, HexCoord.FromOffset(6, 1))!;
        ImmutableArray<HexCoord> oldBossHexes = battle.Grid.OccupiedHexesOf(boss.Id);

        var executor = new EffectExecutor();
        var ctx = new EffectContext(battle, boss, Faction.Enemy, boss, bossStart, bossStart, 0);
        executor.Execute([new TargetedStep(new SelfSelector(), [new RelocateAction(RelocateStrategy.DensestEnemyRow)], [])], ctx);
        battle.EventBus.Flush();

        HexCoord newAnchor = battle.Grid.GetUnitPosition(boss.Id)!.Value;
        Assert.NotEqual(bossStart, newAnchor);
        ImmutableArray<HexCoord> newBossHexes = battle.Grid.OccupiedHexesOf(boss.Id);
        Assert.Equal(4, newBossHexes.Length);
        Assert.Contains(newBossHexes, h => h.ToOffset().Row == 1);

        // Old hexes that are no longer part of the footprint are free of the boss.
        foreach (HexCoord oldHex in oldBossHexes.Where(h => !newBossHexes.Contains(h)))
        {
            Assert.NotEqual(boss.Id, battle.Grid.GetOccupant(oldHex));
        }

        // Every displaced unit still stands on a valid, distinct open hex outside the boss's new footprint.
        HexCoord posA = battle.Grid.GetUnitPosition(blockerA.Id)!.Value;
        HexCoord posB = battle.Grid.GetUnitPosition(blockerB.Id)!.Value;
        Assert.DoesNotContain(posA, newBossHexes);
        Assert.DoesNotContain(posB, newBossHexes);
        Assert.NotEqual(posA, posB);
        Assert.Contains(events.Events.OfType<UnitBlinkedEvent>(), e => e.UnitId == boss.Id && e.From == bossStart && e.To == newAnchor);
    }

    [Fact]
    public void RelocateDensestEnemyRowAvoidsImmovableUnitAndNeverOverlapsItsFootprint()
    {
        BattleAggregate battle = BuildBattle([new EnemySpawnSpec(BossId, 6, 6, StartingTier: PromotionTiers.Base)], BattlefieldLayout.Colossal9x7, out _);
        Unit boss = battle.GetAliveUnits(Faction.Enemy).Single();
        DeployPlayer(battle, TrooperId, HexCoord.FromOffset(1, 1));
        DeployPlayer(battle, TrooperId, HexCoord.FromOffset(2, 1));

        // Second immovable boss occupies the top-left of the enemy zone around row 1.
        Unit secondBoss = battle.TrySummonUnitNear(BossId, Faction.Enemy, HexCoord.FromOffset(5, 1))!;
        ImmutableArray<HexCoord> secondBossHexes = battle.Grid.OccupiedHexesOf(secondBoss.Id);

        Assert.True(battle.TryRelocateUnit(boss.Id, RelocateStrategy.DensestEnemyRow));
        ImmutableArray<HexCoord> movedBossHexes = battle.Grid.OccupiedHexesOf(boss.Id);
        Assert.Empty(movedBossHexes.Intersect(secondBossHexes));
        Assert.Equal<HexCoord>(secondBossHexes, battle.Grid.OccupiedHexesOf(secondBoss.Id));
    }

    private static Unit DeployPlayer(BattleAggregate battle, UnitDefId defId, HexCoord hex) =>
        battle.TryDeployUnitFromCard(defId, Faction.Player, hex, new CardInstanceId(50), DeployedCardLoadouts.Plain)
        ?? throw new InvalidOperationException($"Could not deploy at {hex}.");

    private static BattleAggregate BuildBattle(
        IReadOnlyList<EnemySpawnSpec> spawns,
        BattlefieldLayout layout,
        out RecordingEventListener events,
        TriggerDefinition? eggTrigger = null,
        IReadOnlyList<RelicDefinition>? relics = null)
    {
        UnitDefinition cmd = PlainUnit(CmdId, UnitClass.Commander, maxHp: 300);
        UnitDefinition trooper = PlainUnit(TrooperId, UnitClass.Champion, maxHp: 120);
        UnitDefinition broodling = PlainUnit(BroodlingId, UnitClass.Champion, maxHp: 60);
        UnitDefinition egg = PlainUnit(EggId, UnitClass.Champion, maxHp: 80, innate: eggTrigger is null ? [] : [eggTrigger]);
        UnitDefinition boss = PlainUnit(BossId, UnitClass.Boss, maxHp: 500, footprint: UnitFootprint.ColossalDiamond);

        var encounter = new EncounterDefinition(
            new EncounterDefId("enc_prim"),
            "Primitives Test",
            spawns,
            layout,
            spawns.Any(s => s.UnitDefId == BossId) ? EncounterTier.Boss : EncounterTier.Skirmish);

        var bus = new SynchronousDomainEventBus();
        events = RecordingEventListener.AttachTo(bus);
        var rng = new DeterministicRng(11);
        return new BattleAggregate(
            new BattleServices(new BattlefieldGrid(layout), new DeckAggregate([], rng), bus, rng, new EffectExecutor(), []),
            new BattleSetup(
                encounter,
                new BattleSector(1, 0, 0, SectorModifier.None),
                new BattleCommander(cmd, 300, 300, []),
                relics ?? [],
                new Dictionary<UnitDefId, UnitDefinition>
                {
                    [cmd.Id] = cmd,
                    [trooper.Id] = trooper,
                    [broodling.Id] = broodling,
                    [egg.Id] = egg,
                    [boss.Id] = boss
                },
                new Dictionary<AugmentDefId, TriggerDefinition>()));
    }

    private static UnitDefinition PlainUnit(
        UnitDefId id,
        UnitClass unitClass,
        int maxHp,
        UnitFootprint footprint = UnitFootprint.Single,
        IReadOnlyList<TriggerDefinition>? innate = null,
        ImmutableArray<UnitTrait> traits = default) =>
        new(
            id,
            id.Value,
            new UnitProfile(unitClass, MovementArchetype.Vanguard, TargetingPriority.Nearest, traits.IsDefault ? [] : traits, Footprint: footprint),
            new UnitStats(maxHp, new UnitOffense(15, 10, 1.0, 0.0, 1.5), 0, new UnitMana(100, 0), 0.0, 1, 5),
            Reforming: false,
            new UnitKit(InnateTriggers: innate ?? []));
}
