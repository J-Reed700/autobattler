using AstralBreach.Domain.Battle;
using AstralBreach.Domain.Combat.Abilities.Effects;
using AstralBreach.Domain.Combat.Entities;
using AstralBreach.Domain.Combat.Statuses;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Deck;
using AstralBreach.Domain.Events;
using AstralBreach.Domain.Primitives;
using AstralBreach.Domain.Spatial;

namespace AstralBreach.Domain.Tests.Combat;

public sealed class EnchantmentAndOssuaryTests
{
    private static readonly UnitDefId CommanderDefId = new("unit_commander");
    private static readonly UnitDefId TrooperDefId = new("unit_trooper");
    private static readonly UnitDefId SwarmDefId = new("unit_bone_thrall");
    private static readonly UnitDefId EnemyGruntDefId = new("unit_enemy_grunt");
    private static readonly UnitDefId EnemyTankDefId = new("unit_enemy_tank");
    private static readonly AugmentDefId VolatileReactorId = new("aug_volatile_reactor");
    private static readonly AugmentDefId PulseBarrierId = new("aug_pulse_barrier");

    private static UnitStats BaseStats(int maxHp = 100, int attack = 20, int flux = 20, int armor = 0, double haste = 1.0, double leech = 0.0) =>
        new(maxHp, attack, flux, haste, armor, MaxMana: 100, ManaRegen: 5.0, CritChance: 0.0, CritMultiplier: 1.5, leech, Range: 1, MoveTicks: 10);

    private static UnitDefinition CreateUnitDef(UnitDefId id, UnitClass unitClass, UnitStats stats, bool reforming = false) =>
        new(
            id,
            id.Value,
            unitClass,
            MovementArchetype.Vanguard,
            TargetingPriority.Nearest,
            stats,
            reforming);

    private static IReadOnlyList<IStatusEffectHandler> CreateDefaultStatusHandlers() =>
    [
        new PlasmaBurnHandler(),
        new RiftBleedHandler(),
        new StasisHandler(),
        new OverloadHandler(),
        new BlightHandler()
    ];

    private static Dictionary<UnitDefId, UnitDefinition> CreateUnitCatalog() => new()
    {
        [CommanderDefId] = CreateUnitDef(CommanderDefId, UnitClass.Commander, BaseStats(120, 15, 15)),
        [TrooperDefId] = CreateUnitDef(TrooperDefId, UnitClass.Champion, BaseStats(100, 20, 20)),
        [SwarmDefId] = CreateUnitDef(SwarmDefId, UnitClass.Swarm, BaseStats(40, 10, 0), reforming: true),
        [EnemyGruntDefId] = CreateUnitDef(EnemyGruntDefId, UnitClass.Champion, BaseStats(80, 10, 0)),
        [EnemyTankDefId] = CreateUnitDef(EnemyTankDefId, UnitClass.Champion, BaseStats(160, 10, 0))
    };

    private static Dictionary<AugmentDefId, TriggerDefinition> CreateAugmentCatalog() => new()
    {
        [VolatileReactorId] = new TriggerDefinition(
            VolatileReactorId,
            "Volatile Reactor",
            "On death, deal 20 Flux damage to adjacent enemies.",
            "UnitDied",
            TriggerPriority.Augment,
            OwnerOnly: true,
            AlliedOnly: false,
            Effects: [new EffectSpec("damage_adjacent_enemies", Amount: 20, Radius: 1, DamageType: DamageType.Flux)]),
        [PulseBarrierId] = new TriggerDefinition(
            PulseBarrierId,
            "Pulse Barrier",
            "On PulseStarted, grant 12 shield to self.",
            "PulseStarted",
            TriggerPriority.Augment,
            OwnerOnly: false,
            AlliedOnly: false,
            Effects: [new EffectSpec("grant_shield_self", Amount: 12)])
    };

    // Registered before the battle is built so construction-time events are recorded too.
    private readonly RecordingEventListener _recordedEvents = new();

    private BattleAggregate CreateBattle(
        IEnumerable<CardInstance> cards,
        EncounterDefinition? encounter = null,
        IReadOnlyDictionary<UnitDefId, UnitDefinition>? unitCatalog = null,
        IReadOnlyDictionary<AugmentDefId, TriggerDefinition>? augmentCatalog = null)
    {
        var rng = new DeterministicRng(12345UL);
        var grid = new BattlefieldGrid();
        var deck = new DeckAggregate(cards, rng);
        var bus = new SynchronousDomainEventBus();
        bus.RegisterListener(_recordedEvents);
        var registry = new AbilityEffectRegistry();
        IReadOnlyDictionary<UnitDefId, UnitDefinition> units = unitCatalog ?? CreateUnitCatalog();
        IReadOnlyDictionary<AugmentDefId, TriggerDefinition> augments = augmentCatalog ?? CreateAugmentCatalog();
        EncounterDefinition enc = encounter ?? new EncounterDefinition(
            new EncounterDefId("enc_test"),
            "Test Encounter",
            false,
            [new EnemySpawnSpec(EnemyGruntDefId, 6, 3)]);

        return new BattleAggregate(
            grid,
            deck,
            bus,
            rng,
            registry,
            CreateDefaultStatusHandlers(),
            units,
            augments,
            enc,
            units[CommanderDefId],
            units[CommanderDefId].BaseStats.MaxHp);
    }

    [Fact]
    public void UnitStatsWithEnchantmentAndWithCardUpgradeBonusApplyExpectedBonuses()
    {
        UnitStats baseStats = BaseStats(maxHp: 100, attack: 20, flux: 0, armor: 2, haste: 1.0, leech: 0.10);

        // Card upgrade level 0 makes no change.
        Assert.Equal(baseStats, baseStats.WithCardUpgradeBonus(0));

        // Card upgrade level 1 scales MaxHp, Attack (>0), and preserves Flux == 0.
        UnitStats upgraded = baseStats.WithCardUpgradeBonus(1);
        Assert.Equal(115, upgraded.MaxHp);
        Assert.Equal(23, upgraded.Attack);
        Assert.Equal(0, upgraded.Flux);
        Assert.Equal(2, upgraded.Armor);
        Assert.Equal(1.0, upgraded.Haste, precision: 3);

        // Enchantment adds flat bonuses and clamps boundaries cleanly.
        var enchantment = new CardEnchantmentDefinition(
            new EnchantmentDefId("ench_blood_forge"),
            "Blood Forge",
            "Boosts stats",
            BonusMaxHp: 25,
            BonusAttack: 5,
            BonusFlux: 12,
            BonusArmor: 3,
            BonusHaste: 0.25,
            BonusLeech: 0.90);

        UnitStats enchanted = upgraded.WithEnchantment(enchantment);
        Assert.Equal(140, enchanted.MaxHp);
        Assert.Equal(28, enchanted.Attack);
        Assert.Equal(12, enchanted.Flux);
        Assert.Equal(5, enchanted.Armor);
        Assert.Equal(1.25, enchanted.Haste, precision: 3);
        Assert.Equal(0.95, enchanted.Leech, precision: 3);

        // Zero haste stays zero; negative deltas clamp to minimum valid bounds.
        UnitStats immobile = BaseStats(maxHp: 10, attack: 3, flux: 2, armor: 1, haste: 0.0, leech: 0.0);
        var penalty = new CardEnchantmentDefinition(
            new EnchantmentDefId("ench_cursed"),
            "Cursed",
            "Penalty",
            BonusMaxHp: -50,
            BonusAttack: -10,
            BonusFlux: -10,
            BonusArmor: -5,
            BonusHaste: 0.5,
            BonusLeech: -0.5);

        UnitStats clamped = immobile.WithEnchantment(penalty);
        Assert.Equal(1, clamped.MaxHp);
        Assert.Equal(0, clamped.Attack);
        Assert.Equal(0, clamped.Flux);
        Assert.Equal(0, clamped.Armor);
        Assert.Equal(0.0, clamped.Haste, precision: 3);
        Assert.Equal(0.0, clamped.Leech, precision: 3);
    }

    [Fact]
    public void DeployUnitFromCardWithUpgradeAndEnchantmentGrantsStatsShieldAndAugmentTrigger()
    {
        BattleAggregate battle = CreateBattle([]);
        var enchantment = new CardEnchantmentDefinition(
            new EnchantmentDefId("ench_barrier"),
            "Barrier Core",
            "Grants stats, starting shield, and Pulse Barrier.",
            BonusMaxHp: 25,
            BonusAttack: 5,
            BonusFlux: 10,
            BonusArmor: 4,
            BonusHaste: 0.20,
            BonusLeech: 0.15,
            StartingShield: 18,
            GrantedAugmentId: PulseBarrierId);

        HexCoord deployHex = HexCoord.FromOffset(1, 2);
        Unit? unit = battle.DeployUnitFromCard(
            TrooperDefId,
            Faction.Player,
            deployHex,
            new CardInstanceId(1),
            cardUpgradeLevel: 1,
            enchantment: enchantment);

        Assert.NotNull(unit);
        Assert.Equal(140, unit.Stats.MaxHp); // 100 * 1.15 + 25
        Assert.Equal(140, unit.CurrentHp);
        Assert.Equal(28, unit.Stats.Attack); // 20 * 1.15 + 5
        Assert.Equal(33, unit.Stats.Flux);   // 20 * 1.15 + 10
        Assert.Equal(4, unit.Stats.Armor);
        Assert.Equal(1.20, unit.Stats.Haste, precision: 3);
        Assert.Equal(0.15, unit.Stats.Leech, precision: 3);
        Assert.Equal(18, unit.Shield);

        TriggerDefinition attached = Assert.Single(unit.AttachedAugments);
        Assert.Equal(PulseBarrierId, attached.Id);
        Assert.Contains(_recordedEvents.Events, e => e is AugmentAttachedEvent ae && ae.TargetUnitId == unit.Id && ae.AugmentId == PulseBarrierId);

        // Trigger PulseStarted -> attached Pulse Barrier augment executes and adds +12 shield.
        battle.BeginClashPulse(BattleAggregate.DefaultPulseDurationTicks);
        Assert.Equal(30, unit.Shield);
    }

    [Fact]
    public void VolatileReactorFiresCenteredOnDyingUnitsLastPositionAfterRemovalFromGrid()
    {
        var encounter = new EncounterDefinition(
            new EncounterDefId("enc_reactor"),
            "Reactor Test",
            false,
            [
                new EnemySpawnSpec(EnemyGruntDefId, 3, 2), // Adjacent to (2, 2)
                new EnemySpawnSpec(EnemyTankDefId, 6, 5)   // Distant from (2, 2)
            ]);

        BattleAggregate battle = CreateBattle([], encounter);
        HexCoord dyingUnitPos = HexCoord.FromOffset(2, 2);
        var enchantment = new CardEnchantmentDefinition(
            new EnchantmentDefId("ench_reactor"),
            "Volatile Core",
            "Attaches Volatile Reactor",
            GrantedAugmentId: VolatileReactorId);

        Unit? reactorUnit = battle.DeployUnitFromCard(
            TrooperDefId,
            Faction.Player,
            dyingUnitPos,
            new CardInstanceId(1),
            enchantment: enchantment);

        Assert.NotNull(reactorUnit);

        Unit adjacentEnemy = battle.GetUnit(battle.Grid.GetOccupant(HexCoord.FromOffset(3, 2))!.Value)!;
        Unit distantEnemy = battle.GetUnit(battle.Grid.GetOccupant(HexCoord.FromOffset(6, 5))!.Value)!;
        int adjHpBefore = adjacentEnemy.CurrentHp;
        int distantHpBefore = distantEnemy.CurrentHp;

        // Kill the reactor unit.
        battle.DealDamage(adjacentEnemy.Id, reactorUnit.Id, reactorUnit.CurrentHp + 50, DamageType.True);
        battle.EventBus.Flush();

        Assert.False(reactorUnit.IsAlive);
        Assert.Null(battle.Grid.GetUnitPosition(reactorUnit.Id));

        UnitDiedEvent diedEvent = Assert.Single(_recordedEvents.Events.OfType<UnitDiedEvent>(), e => e.UnitId == reactorUnit.Id);
        Assert.Equal(dyingUnitPos, diedEvent.LastPosition);

        // Adjacent enemy took 20 Flux damage centered on LastPosition; distant enemy was untouched.
        Assert.Equal(adjHpBefore - 20, adjacentEnemy.CurrentHp);
        Assert.Equal(distantHpBefore, distantEnemy.CurrentHp);
    }

    [Fact]
    public void DetonateBlightTargetConsumesStacksDealsScaledFluxAndSplashesHalfToAdjacentEnemies()
    {
        var encounter = new EncounterDefinition(
            new EncounterDefId("enc_blight_target"),
            "Blight Target",
            false,
            [
                new EnemySpawnSpec(EnemyGruntDefId, 4, 2), // Primary target
                new EnemySpawnSpec(EnemyTankDefId, 5, 2),  // Adjacent to primary (distance 1)
                new EnemySpawnSpec(EnemyTankDefId, 6, 5)   // Distant (distance > 1)
            ]);

        var detonateCardDef = new CardDefinition(
            new CardDefId("card_blight_burst"),
            "Necrotic Detonation",
            "Detonate Blight on target.",
            CardType.Order,
            1,
            CardTargetRule.AnyEnemy,
            OrderEffects: [new EffectSpec("detonate_blight_target", Amount: 6, Radius: 1, DamageType: DamageType.Flux)]);

        var detonateCard = new CardInstance(new CardInstanceId(1), detonateCardDef);
        BattleAggregate battle = CreateBattle([detonateCard], encounter);
        battle.BeginCommandPhase();

        Unit primary = battle.GetUnit(battle.Grid.GetOccupant(HexCoord.FromOffset(4, 2))!.Value)!;
        Unit adjacent = battle.GetUnit(battle.Grid.GetOccupant(HexCoord.FromOffset(5, 2))!.Value)!;
        Unit distant = battle.GetUnit(battle.Grid.GetOccupant(HexCoord.FromOffset(6, 5))!.Value)!;

        battle.ApplyStatus(battle.PlayerCommanderId, primary.Id, StatusType.Blight, 5);
        int primaryHpBefore = primary.CurrentHp; // 80
        int adjacentHpBefore = adjacent.CurrentHp; // 160
        int distantHpBefore = distant.CurrentHp; // 160

        var cardPlay = new CardPlayService(new AbilityEffectRegistry());
        CardPlayOutcome outcome = cardPlay.PlayCard(battle, detonateCard.Id, HexCoord.FromOffset(4, 2));

        Assert.True(outcome.Succeeded);
        Assert.Equal(0, primary.Statuses.GetStacks(StatusType.Blight));

        // 5 stacks * Amount 6 = 30 Flux damage to primary; half (15) splashed to adjacent.
        Assert.Equal(primaryHpBefore - 30, primary.CurrentHp);
        Assert.Equal(adjacentHpBefore - 15, adjacent.CurrentHp);
        Assert.Equal(distantHpBefore, distant.CurrentHp);
    }

    [Fact]
    public void DetonateBlightAllEnemiesDamagesAfflictedEnemiesAndHalvesStacks()
    {
        var encounter = new EncounterDefinition(
            new EncounterDefId("enc_blight_all"),
            "Blight All",
            false,
            [
                new EnemySpawnSpec(EnemyTankDefId, 4, 1), // 4 stacks -> dmg 20, consume (4+1)/2 = 2 -> 2 left
                new EnemySpawnSpec(EnemyTankDefId, 5, 2), // 5 stacks -> dmg 25, consume (5+1)/2 = 3 -> 2 left
                new EnemySpawnSpec(EnemyGruntDefId, 6, 4) // 0 stacks -> untouched
            ]);

        var plagueCardDef = new CardDefinition(
            new CardDefId("card_pandemic_burst"),
            "Pandemic Rupture",
            "Detonate all blighted enemies.",
            CardType.Order,
            1,
            CardTargetRule.None,
            OrderEffects: [new EffectSpec("detonate_blight_all_enemies", Amount: 5, DamageType: DamageType.Flux)]);

        var plagueCard = new CardInstance(new CardInstanceId(1), plagueCardDef);
        BattleAggregate battle = CreateBattle([plagueCard], encounter);
        battle.BeginCommandPhase();

        Unit enemyEven = battle.GetUnit(battle.Grid.GetOccupant(HexCoord.FromOffset(4, 1))!.Value)!;
        Unit enemyOdd = battle.GetUnit(battle.Grid.GetOccupant(HexCoord.FromOffset(5, 2))!.Value)!;
        Unit enemyClean = battle.GetUnit(battle.Grid.GetOccupant(HexCoord.FromOffset(6, 4))!.Value)!;

        battle.ApplyStatus(battle.PlayerCommanderId, enemyEven.Id, StatusType.Blight, 4);
        battle.ApplyStatus(battle.PlayerCommanderId, enemyOdd.Id, StatusType.Blight, 5);

        int cleanHpBefore = enemyClean.CurrentHp;

        var cardPlay = new CardPlayService(new AbilityEffectRegistry());
        CardPlayOutcome outcome = cardPlay.PlayCard(battle, plagueCard.Id, null);

        Assert.True(outcome.Succeeded);
        Assert.Equal(160 - 20, enemyEven.CurrentHp);
        Assert.Equal(2, enemyEven.Statuses.GetStacks(StatusType.Blight));

        Assert.Equal(160 - 25, enemyOdd.CurrentHp);
        Assert.Equal(2, enemyOdd.Statuses.GetStacks(StatusType.Blight));

        Assert.Equal(cleanHpBefore, enemyClean.CurrentHp);
        Assert.Equal(0, enemyClean.Statuses.GetStacks(StatusType.Blight));
    }

    [Fact]
    public void SacrificeAllyForBurstKillsReformingAllyHealsCommanderDamagesLowestEnemyAndRejectsCommanderTarget()
    {
        var encounter = new EncounterDefinition(
            new EncounterDefId("enc_sacrifice"),
            "Sacrifice Test",
            false,
            [
                new EnemySpawnSpec(EnemyGruntDefId, 5, 2), // Lower HP: 80
                new EnemySpawnSpec(EnemyTankDefId, 6, 4)   // Higher HP: 160
            ]);

        var swarmCardDef = new CardDefinition(
            new CardDefId("card_bone_thrall"),
            "Bone Thrall",
            "Reforming swarm",
            CardType.Unit,
            1,
            CardTargetRule.DeployOrPromoteHex,
            DeployUnitDefId: SwarmDefId);

        var sacrificeCardDef = new CardDefinition(
            new CardDefId("card_dark_ritual"),
            "Ossuary Offering",
            "Sacrifice ally, heal Commander, burst lowest-HP enemy.",
            CardType.Order,
            1,
            CardTargetRule.AnyAlly,
            OrderEffects:
            [
                new EffectSpec(
                    "sacrifice_ally_for_burst",
                    Amount: 25,
                    Range: 12,
                    DamageType: DamageType.Flux,
                    Status: StatusType.Blight,
                    StatusStacks: 2)
            ]);

        var swarmCard = new CardInstance(new CardInstanceId(1), swarmCardDef);
        var sacrificeCard = new CardInstance(new CardInstanceId(2), sacrificeCardDef);

        BattleAggregate battle = CreateBattle([swarmCard, sacrificeCard], encounter);
        battle.BeginCommandPhase(energyRefill: 5, drawCount: 5);

        // Damage Commander so heal is observable (120 -> 100).
        battle.DealDamage(null, battle.PlayerCommanderId, 20, DamageType.True);
        battle.EventBus.Flush();
        Assert.Equal(100, battle.PlayerCommander.CurrentHp);

        var cardPlay = new CardPlayService(new AbilityEffectRegistry());

        // Deploy reforming Swarm ally.
        HexCoord allyHex = HexCoord.FromOffset(1, 3);
        CardPlayOutcome deployOutcome = cardPlay.PlayCard(battle, swarmCard.Id, allyHex);
        Assert.True(deployOutcome.Succeeded);
        Unit deployedAlly = battle.GetUnit(deployOutcome.AffectedUnitId!.Value)!;
        Assert.Contains(swarmCard, battle.Deck.DeployedPile);

        // CardPlayService MUST reject targeting Player Commander with sacrifice card.
        HexCoord commanderHex = battle.Grid.GetUnitPosition(battle.PlayerCommanderId)!.Value;
        double energyBeforeReject = battle.Energy;
        CardPlayOutcome rejected = cardPlay.PlayCard(battle, sacrificeCard.Id, commanderHex);
        Assert.False(rejected.Succeeded);
        Assert.Equal(energyBeforeReject, battle.Energy, precision: 6);
        Assert.True(battle.PlayerCommander.IsAlive);
        Assert.Contains(sacrificeCard, battle.Deck.Hand);

        // Now sacrifice the Reforming Swarm ally.
        Unit lowEnemy = battle.GetUnit(battle.Grid.GetOccupant(HexCoord.FromOffset(5, 2))!.Value)!;
        Unit highEnemy = battle.GetUnit(battle.Grid.GetOccupant(HexCoord.FromOffset(6, 4))!.Value)!;

        CardPlayOutcome sacOutcome = cardPlay.PlayCard(battle, sacrificeCard.Id, allyHex);
        Assert.True(sacOutcome.Succeeded);

        // Ally died, removed from grid, UnitDiedEvent emitted, and Reforming card recycled to DiscardPile.
        Assert.False(deployedAlly.IsAlive);
        Assert.Null(battle.Grid.GetUnitPosition(deployedAlly.Id));
        Assert.Contains(_recordedEvents.Events, e => e is UnitDiedEvent ud && ud.UnitId == deployedAlly.Id);
        Assert.DoesNotContain(swarmCard, battle.Deck.DeployedPile);
        Assert.DoesNotContain(swarmCard, battle.Deck.FracturedPile);
        Assert.Contains(swarmCard, battle.Deck.DiscardPile);

        // Commander healed by Range (12): 100 -> 112.
        Assert.Equal(112, battle.PlayerCommander.CurrentHp);

        // Lowest-HP enemy took 25 Flux damage (80 -> 55) + 2 Blight; higher-HP enemy untouched.
        Assert.Equal(80 - 25, lowEnemy.CurrentHp);
        Assert.Equal(2, lowEnemy.Statuses.GetStacks(StatusType.Blight));
        Assert.Equal(160, highEnemy.CurrentHp);
        Assert.Equal(0, highEnemy.Statuses.GetStacks(StatusType.Blight));
    }

    [Fact]
    public void BoneTideAnyHexSummonsUnitsNearClickedTargetHexNotNextToCommander()
    {
        var boneTideDef = new CardDefinition(
            new CardDefId("card_bone_tide"),
            "Bone Tide",
            "Summon 2 Bone Thralls near target hex.",
            CardType.Order,
            2,
            CardTargetRule.AnyHex,
            OrderEffects: [new EffectSpec("summon_unit", Amount: 2, SummonUnitDefId: SwarmDefId)]);

        var boneTideCard = new CardInstance(new CardInstanceId(1), boneTideDef);
        BattleAggregate battle = CreateBattle([boneTideCard]);
        battle.BeginCommandPhase(energyRefill: 5, drawCount: 5);

        HexCoord commanderPos = battle.Grid.GetUnitPosition(battle.PlayerCommanderId)!.Value;
        HexCoord clickedTargetHex = HexCoord.FromOffset(5, 2);
        Assert.True(commanderPos.DistanceTo(clickedTargetHex) >= 4);

        var cardPlay = new CardPlayService(new AbilityEffectRegistry());
        CardPlayOutcome outcome = cardPlay.PlayCard(battle, boneTideCard.Id, clickedTargetHex);

        Assert.True(outcome.Succeeded);

        List<Unit> summoned = battle.GetAliveUnits(Faction.Player)
            .Where(u => u.Definition.Id == SwarmDefId)
            .ToList();

        Assert.Equal(2, summoned.Count);
        foreach (Unit thrall in summoned)
        {
            HexCoord? pos = battle.Grid.GetUnitPosition(thrall.Id);
            Assert.NotNull(pos);
            Assert.True(clickedTargetHex.DistanceTo(pos.Value) <= 1, $"Expected summon near {clickedTargetHex}, but placed at {pos.Value}.");
            Assert.True(commanderPos.DistanceTo(pos.Value) > 1, $"Summon at {pos.Value} should NOT be adjacent to Commander at {commanderPos}.");
        }

        // First summoned unit should occupy the clicked TargetHex itself since it was empty.
        Assert.True(battle.Grid.IsOccupied(clickedTargetHex));
        UnitId occupantId = battle.Grid.GetOccupant(clickedTargetHex)!.Value;
        Assert.Equal(SwarmDefId, battle.GetUnit(occupantId)!.Definition.Id);
    }
}
