using AstralBreach.Domain.Battle;
using AstralBreach.Domain.Combat.Abilities;
using AstralBreach.Domain.Combat.Abilities.Effects;
using AstralBreach.Domain.Combat.Entities;
using AstralBreach.Domain.Combat.Statuses;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Deck;
using AstralBreach.Domain.Events;
using AstralBreach.Domain.Primitives;
using AstralBreach.Domain.Spatial;

namespace AstralBreach.Domain.Tests.Combat;

public sealed class ExpansionMechanicsTests
{
    private static readonly UnitDefId CommanderDefId = new("unit_test_commander");
    private static readonly UnitDefId ForgeColossusDefId = new("forge_colossus_construct");
    private static readonly UnitDefId AllyBulwarkDefId = new("unit_ally_bulwark");
    private static readonly UnitDefId AllyKineticADefId = new("unit_kinetic_a");
    private static readonly UnitDefId AllyKineticBDefId = new("unit_kinetic_b");
    private static readonly UnitDefId EnemyDummyDefId = new("unit_enemy_dummy");
    private static readonly AugmentDefId Tier2BulwarkId = new("tier2_bulwark_bastion");
    private static readonly AugmentDefId Tier3ApexSurgeId = new("tier3_apex_surge");
    private static readonly AugmentDefId ArmamentGildedPlateId = new("aug_arm_test_plate");

    private static UnitStats CreateStats(
        int maxHp = 100,
        int attack = 15,
        int flux = 10,
        int armor = 0,
        double haste = 1.0,
        int maxMana = 100,
        double manaRegen = 5.0,
        int range = 1) =>
        new(
            MaxHp: maxHp,
            Attack: attack,
            Flux: flux,
            Haste: haste,
            Armor: armor,
            MaxMana: maxMana,
            ManaRegen: manaRegen,
            CritChance: 0.0,
            CritMultiplier: 1.5,
            Leech: 0.0,
            Range: range,
            MoveTicks: 10);

    private static IReadOnlyList<IStatusEffectHandler> CreateStatusHandlers() =>
    [
        new PlasmaBurnHandler(),
        new RiftBleedHandler(),
        new StasisHandler(),
        new OverloadHandler(),
        new BlightHandler()
    ];

    private static Dictionary<UnitDefId, UnitDefinition> CreateUnitCatalog() => new()
    {
        [CommanderDefId] = new UnitDefinition(
            CommanderDefId,
            "Test Commander",
            UnitClass.Commander,
            MovementArchetype.Skirmisher,
            TargetingPriority.Nearest,
            CreateStats(maxHp: 100, attack: 12, flux: 16, range: 3),
            Reforming: false),
        [ForgeColossusDefId] = new UnitDefinition(
            ForgeColossusDefId,
            "Forge Colossus",
            UnitClass.Champion,
            MovementArchetype.Bulwark,
            TargetingPriority.Nearest,
            CreateStats(maxHp: 140, attack: 14, flux: 10, armor: 4),
            Reforming: false,
            Traits: [UnitTrait.Forge]),
        [AllyBulwarkDefId] = new UnitDefinition(
            AllyBulwarkDefId,
            "Ally Bulwark",
            UnitClass.Champion,
            MovementArchetype.Bulwark,
            TargetingPriority.Nearest,
            CreateStats(maxHp: 120, attack: 12, flux: 10, armor: 2),
            Reforming: false),
        [AllyKineticADefId] = new UnitDefinition(
            AllyKineticADefId,
            "Kinetic Rammer",
            UnitClass.Champion,
            MovementArchetype.Vanguard,
            TargetingPriority.Nearest,
            CreateStats(maxHp: 110, attack: 14, flux: 8),
            Reforming: false,
            Traits: [UnitTrait.Kinetic]),
        [AllyKineticBDefId] = new UnitDefinition(
            AllyKineticBDefId,
            "Kinetic Lancer",
            UnitClass.Champion,
            MovementArchetype.Skirmisher,
            TargetingPriority.Nearest,
            CreateStats(maxHp: 90, attack: 12, flux: 8, range: 3),
            Reforming: false,
            Traits: [UnitTrait.Kinetic]),
        [EnemyDummyDefId] = new UnitDefinition(
            EnemyDummyDefId,
            "Enemy Dummy",
            UnitClass.Champion,
            MovementArchetype.Vanguard,
            TargetingPriority.Nearest,
            CreateStats(maxHp: 200, attack: 10, flux: 0, armor: 0),
            Reforming: false)
    };

    private static Dictionary<AugmentDefId, TriggerDefinition> CreateAugmentCatalog() => new()
    {
        [Tier2BulwarkId] = new TriggerDefinition(
            Tier2BulwarkId,
            "Veteran Bastion",
            "On PulseStarted, grant 15 Shield to self.",
            "PulseStarted",
            TriggerPriority.Innate,
            OwnerOnly: false,
            AlliedOnly: false,
            Effects: [new EffectSpec("grant_shield_self", Amount: 15)]),
        [Tier3ApexSurgeId] = new TriggerDefinition(
            Tier3ApexSurgeId,
            "Apex Surge",
            "On PulseStarted, grant 25 Mana to self.",
            "PulseStarted",
            TriggerPriority.Innate,
            OwnerOnly: false,
            AlliedOnly: false,
            Effects: [new EffectSpec("grant_shield_self", Amount: 10)]),
        [ArmamentGildedPlateId] = new TriggerDefinition(
            ArmamentGildedPlateId,
            "Gilded Plate",
            "Heavy forged armor plate.",
            string.Empty,
            TriggerPriority.Augment,
            OwnerOnly: true,
            AlliedOnly: false,
            Effects: [],
            SlotCategory: "Armor",
            BonusMaxHp: 35,
            BonusAttack: 6,
            BonusArmor: 4,
            BonusThorns: 5,
            GrantShieldOnAttach: 20)
    };

    // Registered before the battle is built so construction-time events are recorded too.
    private readonly RecordingEventListener _recordedEvents = new();

    private BattleAggregate CreateBattle(
        IEnumerable<CardInstance> cards,
        EncounterDefinition? encounter = null,
        IReadOnlyDictionary<UnitDefId, UnitDefinition>? unitCatalog = null,
        IReadOnlyDictionary<AugmentDefId, TriggerDefinition>? augmentCatalog = null,
        IReadOnlyList<RelicDefinition>? relics = null)
    {
        var rng = new DeterministicRng(20260707UL);
        var grid = new BattlefieldGrid();
        var deck = new DeckAggregate(cards, rng);
        var bus = new SynchronousDomainEventBus();
        bus.RegisterListener(_recordedEvents);
        var registry = new AbilityEffectRegistry();
        IReadOnlyDictionary<UnitDefId, UnitDefinition> units = unitCatalog ?? CreateUnitCatalog();
        IReadOnlyDictionary<AugmentDefId, TriggerDefinition> augments = augmentCatalog ?? CreateAugmentCatalog();
        EncounterDefinition enc = encounter ?? new EncounterDefinition(
            new EncounterDefId("enc_expansion_test"),
            "Expansion Test",
            false,
            [new EnemySpawnSpec(EnemyDummyDefId, 6, 3)]);

        return new BattleAggregate(
            grid,
            deck,
            bus,
            rng,
            registry,
            CreateStatusHandlers(),
            units,
            augments,
            enc,
            units[CommanderDefId],
            units[CommanderDefId].BaseStats.MaxHp,
            relics: relics);
    }

    // -------------------------------------------------------------------------
    // Persistent Stars & Forging
    // -------------------------------------------------------------------------

    [Fact]
    public void StarsPersistAcrossCommandPhasesAndStarCostBlocksAndDeductsAndStarsGrantedAwardsStars()
    {
        var starGrantCardDef = new CardDefinition(
            new CardDefId("card_test_hoard"),
            "Celestial Hoard",
            "Gain 2 Stars.",
            CardType.Order,
            EnergyCost: 0,
            CardTargetRule.None,
            StarsGranted: 2);

        var starSpendCardDef = new CardDefinition(
            new CardDefId("card_test_star_strike"),
            "Star Strike",
            "Spend 2 Stars to deal 25 Flux damage.",
            CardType.Order,
            EnergyCost: 1,
            CardTargetRule.AnyEnemy,
            OrderEffects: [new EffectSpec("damage_target", Amount: 25, DamageType: DamageType.Flux)],
            StarCost: 2);

        var hoardCard = new CardInstance(new CardInstanceId(1), starGrantCardDef);
        var spendCard = new CardInstance(new CardInstanceId(2), starSpendCardDef);

        BattleAggregate battle = CreateBattle([hoardCard, spendCard]);
        battle.BeginCommandPhase(energyRefill: 5, drawCount: 5);

        Assert.Equal(0, battle.Stars);

        var cardPlay = new CardPlayService(new AbilityEffectRegistry());
        HexCoord enemyHex = HexCoord.FromOffset(6, 3);
        Unit enemy = battle.GetUnit(battle.Grid.GetOccupant(enemyHex)!.Value)!;
        int enemyHpBefore = enemy.CurrentHp;

        // Insufficient Stars (need 2, have 0) -> play is blocked and Energy/Hand remain intact.
        double energyBeforeReject = battle.Energy;
        CardPlayOutcome rejected = cardPlay.PlayCard(battle, spendCard.Id, enemyHex);
        Assert.False(rejected.Succeeded);
        Assert.Equal(BattleCommandError.NotEnoughStars, rejected.Error);
        Assert.Equal(0, battle.Stars);
        Assert.Equal(energyBeforeReject, battle.Energy, precision: 6);
        Assert.Contains(spendCard, battle.Deck.Hand);
        Assert.Equal(enemyHpBefore, enemy.CurrentHp);

        // Play StarsGranted card -> awards +2 Stars.
        CardPlayOutcome hoardRes = cardPlay.PlayCard(battle, hoardCard.Id, null);
        Assert.True(hoardRes.Succeeded);
        Assert.Equal(2, battle.Stars);

        // Transition through Clash Pulse into next Command Phase -> Stars MUST persist (while Energy resets).
        battle.BeginClashPulse(BattleAggregate.DefaultPulseDurationTicks);
        battle.EndClashPulse();
        Assert.Equal(BattlePhase.Command, battle.Phase);
        Assert.Equal(2, battle.Stars);
        Assert.Equal(BattleAggregate.BaseCommandEnergy, battle.Energy, precision: 6);

        // Find spendCard in hand (deck only has 2 cards, draw count is 5 -> always in hand).
        Assert.Contains(spendCard, battle.Deck.Hand);

        // Playing spendCard succeeds, deducts 2 Stars, and deals 25 Flux damage.
        CardPlayOutcome spendRes = cardPlay.PlayCard(battle, spendCard.Id, enemyHex);
        Assert.True(spendRes.Succeeded);
        Assert.Equal(0, battle.Stars);
        Assert.Equal(enemyHpBefore - 25, enemy.CurrentHp);
    }

    [Fact]
    public void ForgeConstructDeploysWhenAbsentBuffsOnFirstForgeAndAutoPromotesToTier2OnSecondForge()
    {
        var forgeCardDef = new CardDefinition(
            new CardDefId("card_test_stoke"),
            "Stoke the Forge",
            "Forge Colossus and gain 1 Star.",
            CardType.Order,
            EnergyCost: 1,
            CardTargetRule.None,
            OrderEffects: [new EffectSpec("forge_construct", Amount: 5, Range: 18)],
            StarsGranted: 1);

        var forge1 = new CardInstance(new CardInstanceId(1), forgeCardDef);
        var forge2 = new CardInstance(new CardInstanceId(2), forgeCardDef);
        var forge3 = new CardInstance(new CardInstanceId(3), forgeCardDef);

        BattleAggregate battle = CreateBattle([forge1, forge2, forge3]);
        battle.BeginCommandPhase(energyRefill: 5, drawCount: 5);

        var cardPlay = new CardPlayService(new AbilityEffectRegistry());

        // 1st play (Colossus absent): deploys forge_colossus_construct with 18 Shield, Tier 1, ForgeCount == 0.
        Assert.True(cardPlay.PlayCard(battle, forge1.Id, null).Succeeded);
        Assert.Equal(1, battle.Stars);

        Unit colossus = Assert.Single(battle.GetAliveUnits(Faction.Player), u => u.Definition.Id == ForgeColossusDefId);
        Assert.Equal(1, colossus.Tier);
        Assert.Equal(0, colossus.ForgeCount);
        Assert.Equal(18, colossus.Shield);
        int baseAtk = colossus.Stats.Attack;
        int baseMaxHp = colossus.Stats.MaxHp;

        // 2nd play (1st forge on existing): buffs +5 ATK, +10 MaxHP, +18 Shield, ForgeCount == 1, still Tier 1.
        Assert.True(cardPlay.PlayCard(battle, forge2.Id, null).Succeeded);
        Assert.Equal(2, battle.Stars);
        Assert.Equal(1, colossus.Tier);
        Assert.Equal(1, colossus.ForgeCount);
        Assert.Equal(baseAtk + 5, colossus.Stats.Attack);
        Assert.Equal(baseMaxHp + 10, colossus.Stats.MaxHp);
        Assert.Equal(36, colossus.Shield);

        // 3rd play (2nd forge on existing): buffs and auto-promotes Colossus to Tier 2!
        Assert.True(cardPlay.PlayCard(battle, forge3.Id, null).Succeeded);
        Assert.Equal(3, battle.Stars);
        Assert.Equal(2, colossus.ForgeCount);
        Assert.Equal(2, colossus.Tier);
        Assert.Contains(
            _recordedEvents.Events.OfType<UnitPromotedEvent>(),
            e => e.UnitId == colossus.Id && e.NewTier == 2);
    }

    // -------------------------------------------------------------------------
    // Eclipse Polarity & Conduit
    // -------------------------------------------------------------------------

    [Fact]
    public void EclipsePolarityStartsSolarOnPulse1AndAutoFlipsToUmbralOnPulse2()
    {
        BattleAggregate battle = CreateBattle([]);

        Assert.Equal(BattlePolarity.Solar, battle.Polarity);

        // Pulse 1 remains Solar and does not emit a polarity shift.
        battle.BeginClashPulse(BattleAggregate.DefaultPulseDurationTicks);
        Assert.Equal(1, battle.PulseNumber);
        Assert.Equal(BattlePolarity.Solar, battle.Polarity);
        Assert.DoesNotContain(_recordedEvents.Events, e => e is PolarityShiftedEvent);

        // Pulse 2 auto-flips to Umbral and emits PolarityShiftedEvent.
        battle.EndClashPulse();
        battle.BeginClashPulse(BattleAggregate.DefaultPulseDurationTicks);
        Assert.Equal(2, battle.PulseNumber);
        Assert.Equal(BattlePolarity.Umbral, battle.Polarity);
        PolarityShiftedEvent shifted = Assert.Single(_recordedEvents.Events.OfType<PolarityShiftedEvent>());
        Assert.Equal(BattlePolarity.Umbral, shifted.NewPolarity);
    }

    [Fact]
    public void ShiftPolarityFlipsImmediatelyAndGrantsConduit()
    {
        var shiftCardDef = new CardDefinition(
            new CardDefId("card_test_phase_shift"),
            "Phase Shift",
            "Shift Polarity and gain 3 Conduit.",
            CardType.Order,
            EnergyCost: 0,
            CardTargetRule.None,
            OrderEffects: [new EffectSpec("shift_polarity", Amount: 3)]);

        var shift1 = new CardInstance(new CardInstanceId(1), shiftCardDef);
        var shift2 = new CardInstance(new CardInstanceId(2), shiftCardDef);

        BattleAggregate battle = CreateBattle([shift1, shift2]);
        battle.BeginCommandPhase(energyRefill: 5, drawCount: 5);

        Assert.Equal(BattlePolarity.Solar, battle.Polarity);
        Assert.Equal(0, battle.Conduit);

        var cardPlay = new CardPlayService(new AbilityEffectRegistry());

        Assert.True(cardPlay.PlayCard(battle, shift1.Id, null).Succeeded);
        Assert.Equal(BattlePolarity.Umbral, battle.Polarity);
        Assert.Equal(3, battle.Conduit);

        Assert.True(cardPlay.PlayCard(battle, shift2.Id, null).Succeeded);
        Assert.Equal(BattlePolarity.Solar, battle.Polarity);
        Assert.Equal(6, battle.Conduit);

        List<PolarityShiftedEvent> shiftEvents = _recordedEvents.Events.OfType<PolarityShiftedEvent>().ToList();
        Assert.Equal(2, shiftEvents.Count);
        Assert.Equal(BattlePolarity.Umbral, shiftEvents[0].NewPolarity);
        Assert.Equal(3, shiftEvents[0].Conduit);
        Assert.Equal(BattlePolarity.Solar, shiftEvents[1].NewPolarity);
        Assert.Equal(6, shiftEvents[1].Conduit);
    }

    [Fact]
    public void EclipsePolarityStrikeDealsAmountPlusConduitAndBurnInSolarAndShieldPlusManaInUmbral()
    {
        var strikeCardDef = new CardDefinition(
            new CardDefId("card_test_solar_flare"),
            "Solar Flare",
            "Solar: Flux damage + Plasma Burn. Umbral: Shield + Mana.",
            CardType.Order,
            EnergyCost: 1,
            CardTargetRule.AnyEnemy,
            OrderEffects:
            [
                new EffectSpec(
                    "eclipse_polarity_strike",
                    Amount: 16,
                    Range: 18,
                    Radius: 0,
                    Status: StatusType.PlasmaBurn,
                    StatusStacks: 3)
            ]);

        var strike1 = new CardInstance(new CardInstanceId(1), strikeCardDef);
        var strike2 = new CardInstance(new CardInstanceId(2), strikeCardDef);

        BattleAggregate battle = CreateBattle([strike1, strike2]);
        battle.BeginCommandPhase(energyRefill: 5, drawCount: 5);
        battle.AddConduit(5);

        HexCoord enemyHex = HexCoord.FromOffset(6, 3);
        Unit enemy = battle.GetUnit(battle.Grid.GetOccupant(enemyHex)!.Value)!;
        int enemyHpBefore = enemy.CurrentHp;

        var cardPlay = new CardPlayService(new AbilityEffectRegistry());

        // In Solar: deals Amount (16) + Conduit (5) = 21 Flux damage + 3 PlasmaBurn.
        Assert.Equal(BattlePolarity.Solar, battle.Polarity);
        Assert.True(cardPlay.PlayCard(battle, strike1.Id, enemyHex).Succeeded);
        Assert.Equal(enemyHpBefore - 21, enemy.CurrentHp);
        Assert.Equal(3, enemy.Statuses.GetStacks(StatusType.PlasmaBurn));

        // Flip to Umbral (+4 Conduit -> total Conduit = 9).
        battle.ShiftPolarity(bonusConduit: 4);
        Assert.Equal(BattlePolarity.Umbral, battle.Polarity);
        Assert.Equal(9, battle.Conduit);

        // Commander is the sole living ally (MaxMana = 100, Mana = 0, Shield = 0).
        Unit commander = battle.PlayerCommander;
        Assert.Equal(0, commander.Shield);
        Assert.Equal(0.0, commander.Mana, precision: 6);

        // In Umbral: grants Amount (16) + Conduit (9) = 25 Shield + Range (18) Mana to lowest-HP ally.
        Assert.True(cardPlay.PlayCard(battle, strike2.Id, enemyHex).Succeeded);
        Assert.Equal(25, commander.Shield);
        Assert.Equal(18.0, commander.Mana, precision: 6);
    }

    [Fact]
    public void DetonatePlasmaBurnConsumesStacksDealsConduitScaledFluxAndSplashesAdjacentEnemies()
    {
        var encounter = new EncounterDefinition(
            new EncounterDefId("enc_plasma_detonate"),
            "Plasma Detonate",
            false,
            [
                new EnemySpawnSpec(EnemyDummyDefId, 4, 2), // Primary target
                new EnemySpawnSpec(EnemyDummyDefId, 5, 2), // Adjacent (distance 1)
                new EnemySpawnSpec(EnemyDummyDefId, 6, 5)  // Distant
            ]);

        var detonateDef = new CardDefinition(
            new CardDefId("card_test_corona_detonation"),
            "Corona Detonation",
            "Detonate Plasma Burn and splash.",
            CardType.Order,
            EnergyCost: 1,
            CardTargetRule.AnyEnemy,
            OrderEffects: [new EffectSpec("detonate_plasma_burn", Amount: 6, Radius: 1)]);

        var detonateCard = new CardInstance(new CardInstanceId(1), detonateDef);
        BattleAggregate battle = CreateBattle([detonateCard], encounter);
        battle.BeginCommandPhase(energyRefill: 5, drawCount: 5);
        battle.AddConduit(4); // perStack = 6 + (4 / 2) = 8

        Unit primary = battle.GetUnit(battle.Grid.GetOccupant(HexCoord.FromOffset(4, 2))!.Value)!;
        Unit adjacent = battle.GetUnit(battle.Grid.GetOccupant(HexCoord.FromOffset(5, 2))!.Value)!;
        Unit distant = battle.GetUnit(battle.Grid.GetOccupant(HexCoord.FromOffset(6, 5))!.Value)!;

        battle.ApplyStatus(battle.PlayerCommanderId, primary.Id, StatusType.PlasmaBurn, 5);

        var cardPlay = new CardPlayService(new AbilityEffectRegistry());
        Assert.True(cardPlay.PlayCard(battle, detonateCard.Id, HexCoord.FromOffset(4, 2)).Succeeded);

        // 5 stacks * (6 + 4/2) = 40 primary Flux damage; 40 / 2 = 20 splash to adjacent; 0 to distant.
        Assert.Equal(0, primary.Statuses.GetStacks(StatusType.PlasmaBurn));
        Assert.Equal(200 - 40, primary.CurrentHp);
        Assert.Equal(200 - 20, adjacent.CurrentHp);
        Assert.Equal(200, distant.CurrentHp);
    }

    // -------------------------------------------------------------------------
    // Kinetic Shift & Knockback Collisions
    // -------------------------------------------------------------------------

    [Fact]
    public void SwapAlliesAndBuffSwapsUnitsEmitsUnitShiftedForBothAndAppliesShieldAndAttack()
    {
        var swapDef = new CardDefinition(
            new CardDefId("card_test_vector_swap"),
            "Vector Swap",
            "Swap ally with Commander and buff both.",
            CardType.Order,
            EnergyCost: 1,
            CardTargetRule.AnyAlly,
            OrderEffects: [new EffectSpec("swap_allies_and_buff", Amount: 16, Range: 3)]);

        var swapCard = new CardInstance(new CardInstanceId(1), swapDef);
        BattleAggregate battle = CreateBattle([swapCard]);
        battle.BeginCommandPhase(energyRefill: 5, drawCount: 5);

        HexCoord commanderStart = battle.Grid.GetUnitPosition(battle.PlayerCommanderId)!.Value;
        HexCoord allyStart = HexCoord.FromOffset(2, 2);
        Unit ally = battle.DeployUnitFromCard(AllyBulwarkDefId, Faction.Player, allyStart, new CardInstanceId(99))!;

        int commanderAtkBefore = battle.PlayerCommander.Stats.Attack;
        int allyAtkBefore = ally.Stats.Attack;

        var cardPlay = new CardPlayService(new AbilityEffectRegistry());
        Assert.True(cardPlay.PlayCard(battle, swapCard.Id, allyStart).Succeeded);

        // Positions swapped.
        Assert.Equal(allyStart, battle.Grid.GetUnitPosition(battle.PlayerCommanderId));
        Assert.Equal(commanderStart, battle.Grid.GetUnitPosition(ally.Id));

        // UnitShiftedEvent emitted for both units with WasForced == false.
        List<UnitShiftedEvent> shiftedEvents = _recordedEvents.Events.OfType<UnitShiftedEvent>().ToList();
        Assert.Contains(shiftedEvents, e => e.UnitId == ally.Id && e.From == allyStart && e.To == commanderStart && !e.WasForced);
        Assert.Contains(shiftedEvents, e => e.UnitId == battle.PlayerCommanderId && e.From == commanderStart && e.To == allyStart && !e.WasForced);

        // Both units gained +16 Shield and +3 Attack.
        Assert.Equal(16, battle.PlayerCommander.Shield);
        Assert.Equal(16, ally.Shield);
        Assert.Equal(commanderAtkBefore + 3, battle.PlayerCommander.Stats.Attack);
        Assert.Equal(allyAtkBefore + 3, ally.Stats.Attack);
    }

    [Fact]
    public void KnockbackTargetDealsCollisionDamageOnBoardEdgeAndWhenSlammingIntoAnotherEnemy()
    {
        var encounter = new EncounterDefinition(
            new EncounterDefId("enc_knockback_collisions"),
            "Knockback Collisions",
            false,
            [
                new EnemySpawnSpec(EnemyDummyDefId, 6, 3), // On right board edge (col 6 of 0..6)
                new EnemySpawnSpec(EnemyDummyDefId, 4, 3), // Will be pushed East into (5, 3)
                new EnemySpawnSpec(EnemyDummyDefId, 5, 3)  // Blocker enemy at (5, 3)
            ]);

        var knockbackDef = new CardDefinition(
            new CardDefId("card_test_shockwave"),
            "Shockwave Pulse",
            "Knock enemy back 2 hexes with 20 collision damage.",
            CardType.Order,
            EnergyCost: 1,
            CardTargetRule.AnyEnemy,
            OrderEffects: [new EffectSpec("knockback_target", Amount: 20, Range: 2)]);

        var knockEdge = new CardInstance(new CardInstanceId(1), knockbackDef);
        var knockSlam = new CardInstance(new CardInstanceId(2), knockbackDef);

        BattleAggregate battle = CreateBattle([knockEdge, knockSlam], encounter);
        battle.BeginCommandPhase(energyRefill: 5, drawCount: 5);

        Unit edgeEnemy = battle.GetUnit(battle.Grid.GetOccupant(HexCoord.FromOffset(6, 3))!.Value)!;
        Unit frontEnemy = battle.GetUnit(battle.Grid.GetOccupant(HexCoord.FromOffset(4, 3))!.Value)!;
        Unit blockerEnemy = battle.GetUnit(battle.Grid.GetOccupant(HexCoord.FromOffset(5, 3))!.Value)!;

        var cardPlay = new CardPlayService(new AbilityEffectRegistry());

        // Case 1: Board edge collision -> 20 collision damage + 10 base kinetic damage = 30 total.
        Assert.True(cardPlay.PlayCard(battle, knockEdge.Id, HexCoord.FromOffset(6, 3)).Succeeded);
        Assert.Equal(200 - 30, edgeEnemy.CurrentHp);

        // Case 2: Slamming frontEnemy at (4, 3) East into blockerEnemy at (5, 3).
        // frontEnemy takes 20 collision + 10 base = 30; blockerEnemy takes 20 collision!
        Assert.True(cardPlay.PlayCard(battle, knockSlam.Id, HexCoord.FromOffset(4, 3)).Succeeded);
        Assert.Equal(200 - 30, frontEnemy.CurrentHp);
        Assert.Equal(200 - 20, blockerEnemy.CurrentHp);
    }

    [Fact]
    public void PerPulseShiftBuffCapPreventsInfiniteScalingAndResetsOnNextPulse()
    {
        BattleAggregate battle = CreateBattle([]);
        battle.BeginCommandPhase();

        // Deploy 2 unique Kinetic units -> activates Kinetic Tier 1 (+6 Shield, +1 ATK per shift, capped at 4/pulse).
        Unit kineticA = battle.DeployUnitFromCard(AllyKineticADefId, Faction.Player, HexCoord.FromOffset(1, 2), new CardInstanceId(10))!;
        _ = battle.DeployUnitFromCard(AllyKineticBDefId, Faction.Player, HexCoord.FromOffset(1, 4), new CardInstanceId(11))!;

        battle.BeginClashPulse(BattleAggregate.DefaultPulseDurationTicks);

        int atkStart = kineticA.Stats.Attack;
        int shieldStart = kineticA.Shield;
        HexCoord hexA = HexCoord.FromOffset(1, 2);
        HexCoord hexB = HexCoord.FromOffset(2, 2);

        // Shift 6 times within Pulse 1 -> only the first MaxShiftBuffsPerUnitPerPulse (4) grant stats/shield.
        for (int i = 0; i < BattleAggregate.MaxShiftBuffsPerUnitPerPulse + 2; i++)
        {
            HexCoord from = i % 2 == 0 ? hexA : hexB;
            HexCoord to = i % 2 == 0 ? hexB : hexA;
            battle.NotifyUnitShifted(kineticA.Id, from, to, wasForced: false);
        }

        Assert.Equal(atkStart + BattleAggregate.MaxShiftBuffsPerUnitPerPulse, kineticA.Stats.Attack);
        Assert.Equal(shieldStart + (BattleAggregate.MaxShiftBuffsPerUnitPerPulse * 6), kineticA.Shield);

        // Next pulse resets the per-pulse cap so shifting grants buffs again.
        battle.EndClashPulse();
        battle.BeginClashPulse(BattleAggregate.DefaultPulseDurationTicks);

        int atkPulse2Start = kineticA.Stats.Attack;
        int shieldPulse2Start = kineticA.Shield;
        battle.NotifyUnitShifted(kineticA.Id, hexA, hexB, wasForced: false);

        Assert.Equal(atkPulse2Start + 1, kineticA.Stats.Attack);
        Assert.Equal(shieldPulse2Start + 6, kineticA.Shield);
    }

    // -------------------------------------------------------------------------
    // Unit Tier Ascensions & Armaments
    // -------------------------------------------------------------------------

    [Fact]
    public void PromoteToTier2UnlocksVeteranArchetypeBonusAndAttachesSilentTier2Passive()
    {
        BattleAggregate battle = CreateBattle([]);
        Unit bulwark = battle.DeployUnitFromCard(AllyBulwarkDefId, Faction.Player, HexCoord.FromOffset(2, 2), new CardInstanceId(50))!;

        Assert.Equal(1, bulwark.Tier);
        Assert.Equal(0, bulwark.ThornsDamage);
        Assert.Empty(bulwark.AttachedAugments);

        bool promoted = battle.PromoteUnit(bulwark.Id);
        Assert.True(promoted);

        // Veteran Bulwark bonus: +6 Thorns, Tier == 2, summary set.
        Assert.Equal(2, bulwark.Tier);
        Assert.Equal(6, bulwark.ThornsDamage);
        Assert.False(string.IsNullOrWhiteSpace(bulwark.UnlockedTierSummary));

        // Silent tier2_bulwark_bastion passive attached without emitting AugmentAttachedEvent.
        Assert.Contains(bulwark.AttachedAugments, a => a.Id == Tier2BulwarkId);
        Assert.DoesNotContain(
            _recordedEvents.Events.OfType<AugmentAttachedEvent>(),
            e => e.TargetUnitId == bulwark.Id && e.AugmentId == Tier2BulwarkId);
        Assert.Contains(
            _recordedEvents.Events.OfType<UnitPromotedEvent>(),
            e => e.UnitId == bulwark.Id && e.NewTier == 2);

        // Passive trigger actually fires on PulseStarted -> grants 15 Shield.
        Assert.Equal(0, bulwark.Shield);
        battle.BeginClashPulse(BattleAggregate.DefaultPulseDurationTicks);
        Assert.Equal(15, bulwark.Shield);

        // Verify Veteran archetype bonuses across the remaining movement archetypes directly.
        var vanguard = new Unit(new UnitId(201), CreateArchetypeDef(MovementArchetype.Vanguard), Faction.Player);
        vanguard.Promote();
        Assert.Equal(0.12, vanguard.Stats.Leech, precision: 6);

        var skirmisher = new Unit(new UnitId(202), CreateArchetypeDef(MovementArchetype.Skirmisher, range: 3), Faction.Player);
        skirmisher.Promote();
        Assert.Equal(4, skirmisher.Stats.Range);

        var stalker = new Unit(new UnitId(203), CreateArchetypeDef(MovementArchetype.PhaseStalker), Faction.Player);
        stalker.Promote();
        Assert.Equal(0.15, stalker.ExecuteThresholdPercent, precision: 6);

        var swarm = new Unit(new UnitId(204), CreateArchetypeDef(MovementArchetype.Swarm, haste: 1.0), Faction.Player);
        swarm.Promote();
        Assert.Equal(1.25, swarm.Stats.Haste, precision: 3); // 1.0 * 1.10 + 0.15 = 1.25

        var anchor = new Unit(new UnitId(205), CreateArchetypeDef(MovementArchetype.Anchor, maxHp: 100), Faction.Player);
        anchor.Promote();
        Assert.Equal(170, anchor.Stats.MaxHp); // 100 * 1.45 + 25 = 170
    }

    [Fact]
    public void PromoteToTier3SetsApexAbilityMultiplierAndScalesActiveAbilityDamage()
    {
        BattleAggregate battle = CreateBattle([]);
        Unit caster = battle.DeployUnitFromCard(AllyBulwarkDefId, Faction.Player, HexCoord.FromOffset(2, 2), new CardInstanceId(60))!;
        Unit enemy = battle.GetUnit(battle.Grid.GetOccupant(HexCoord.FromOffset(6, 3))!.Value)!;

        Assert.Equal(1.0, caster.ApexAbilityMultiplier, precision: 6);

        Assert.True(battle.PromoteUnit(caster.Id)); // Tier 2
        Assert.Equal(2, caster.Tier);
        Assert.Equal(1.0, caster.ApexAbilityMultiplier, precision: 6);

        Assert.True(battle.PromoteUnit(caster.Id)); // Tier 3
        Assert.Equal(3, caster.Tier);
        Assert.Equal(1.35, caster.ApexAbilityMultiplier, precision: 6);
        Assert.Contains(caster.AttachedAugments, a => a.Id == Tier3ApexSurgeId);

        // Execute an active ability effect (Amount 20, FluxScaling 0.0) -> scaled by 1.35 => 27 Flux damage.
        var registry = new AbilityEffectRegistry();
        var spec = new EffectSpec("damage_target", Amount: 20, FluxScaling: 0.0, DamageType: DamageType.Flux);
        var ctx = new EffectExecutionContext(
            Battle: battle,
            SourceUnit: caster,
            SourceFaction: Faction.Player,
            PrimaryTarget: enemy,
            TargetHex: HexCoord.FromOffset(6, 3),
            IsAbilityEffect: true);

        int hpBefore = enemy.CurrentHp;
        registry.ExecuteEffects([spec], ctx);

        Assert.Equal(hpBefore - 27, enemy.CurrentHp);
    }

    [Fact]
    public void AttachingArmamentImmediatelyRaisesUnitStatsThornsAndShield()
    {
        BattleAggregate battle = CreateBattle([]);
        Unit target = battle.DeployUnitFromCard(AllyBulwarkDefId, Faction.Player, HexCoord.FromOffset(2, 2), new CardInstanceId(70))!;

        int baseAtk = target.Stats.Attack;
        int baseArmor = target.Stats.Armor;
        int baseMaxHp = target.Stats.MaxHp;
        int baseCurrentHp = target.CurrentHp;
        int baseThorns = target.ThornsDamage;
        int baseShield = target.Shield;

        bool attached = battle.AttachAugment(target.Id, ArmamentGildedPlateId);
        battle.EventBus.Flush();

        Assert.True(attached);
        Assert.Equal(baseAtk + 6, target.Stats.Attack);
        Assert.Equal(baseArmor + 4, target.Stats.Armor);
        Assert.Equal(baseMaxHp + 35, target.Stats.MaxHp);
        Assert.Equal(baseCurrentHp + 35, target.CurrentHp);
        Assert.Equal(baseThorns + 5, target.ThornsDamage);
        Assert.Equal(baseShield + 20, target.Shield);
        Assert.Contains(
            _recordedEvents.Events.OfType<AugmentAttachedEvent>(),
            e => e.TargetUnitId == target.Id && e.AugmentId == ArmamentGildedPlateId);
    }

    [Fact]
    public void DamageTargetPerShieldScalesWithShieldWithoutMixingFlux()
    {
        BattleAggregate battle = CreateBattle([]);
        Unit ally = battle.DeployUnitFromCard(AllyBulwarkDefId, Faction.Player, HexCoord.FromOffset(2, 2), new CardInstanceId(80))!;
        Unit enemy = battle.GetAliveUnits(Faction.Enemy)[0];
        battle.GrantShield(ally.Id, ally.Id, 40);

        var registry = new AbilityEffectRegistry();
        var spec = new EffectSpec("damage_target_per_shield", Amount: 10, FluxScaling: 0.75, DamageType: DamageType.Kinetic);
        var ctx = new EffectExecutionContext(battle, ally, Faction.Player, ally, null, IsAbilityEffect: true);

        int hpBefore = enemy.CurrentHp;
        registry.ExecuteEffects([spec], ctx);

        Assert.Equal(hpBefore - 40, enemy.CurrentHp);
    }

    [Fact]
    public void DamageAllEnemiesPerBlightDoesNotConsumeBlightStacks()
    {
        BattleAggregate battle = CreateBattle([]);
        Unit enemy = battle.GetAliveUnits(Faction.Enemy)[0];
        battle.ApplyStatus(battle.PlayerCommanderId, enemy.Id, StatusType.Blight, 4);

        var registry = new AbilityEffectRegistry();
        var spec = new EffectSpec("damage_all_enemies_per_blight", Amount: 5, Radius: 3, DamageType: DamageType.Flux);
        var ctx = new EffectExecutionContext(battle, battle.PlayerCommander, Faction.Player, null, null, IsAbilityEffect: true);

        int hpBefore = enemy.CurrentHp;
        registry.ExecuteEffects([spec], ctx);

        Assert.Equal(hpBefore - 17, enemy.CurrentHp);
        Assert.Equal(4, enemy.Statuses.GetStacks(StatusType.Blight));
    }

    [Fact]
    public void HasteAndManaAndConduitSurgeEffectsExecuteCleanly()
    {
        BattleAggregate battle = CreateBattle([]);
        Unit ally = battle.DeployUnitFromCard(AllyBulwarkDefId, Faction.Player, HexCoord.FromOffset(2, 2), new CardInstanceId(81))!;
        Unit enemy = battle.GetAliveUnits(Faction.Enemy)[0];

        var registry = new AbilityEffectRegistry();
        double hasteBefore = ally.Stats.Haste;
        registry.ExecuteEffects(
            [new EffectSpec("haste_and_mana_all_allies", Amount: 25, FluxScaling: 0.20, StatusStacks: 10)],
            new EffectExecutionContext(battle, battle.PlayerCommander, Faction.Player, null, null, IsAbilityEffect: true));

        Assert.Equal(Math.Round(hasteBefore + 0.20, 3), ally.Stats.Haste);
        Assert.Equal(25.0, ally.Mana);
        Assert.Equal(10, ally.Shield);

        battle.AddConduit(3);
        BattlePolarity beforePol = battle.Polarity;
        int enemyHpBefore = enemy.CurrentHp;
        registry.ExecuteEffects(
            [new EffectSpec("conduit_surge_damage_all", Amount: 10, Radius: 2)],
            new EffectExecutionContext(battle, battle.PlayerCommander, Faction.Player, null, null, IsAbilityEffect: true));

        Assert.Equal(enemyHpBefore - 16, enemy.CurrentHp);
        Assert.NotEqual(beforePol, battle.Polarity);
    }

    [Fact]
    public void ForgeShieldPullAndCarryBuffEffectsExecuteCleanly()
    {
        BattleAggregate battle = CreateBattle([]);
        Unit ally = battle.DeployUnitFromCard(AllyBulwarkDefId, Faction.Player, HexCoord.FromOffset(2, 2), new CardInstanceId(82))!;
        battle.ForgeConstruct(ForgeColossusDefId, 3, 10, 10);
        battle.ForgeConstruct(ForgeColossusDefId, 3, 10, 10);

        var registry = new AbilityEffectRegistry();
        int allyShieldBefore = ally.Shield;
        registry.ExecuteEffects(
            [new EffectSpec("shield_all_allies_per_forge", Amount: 4, Radius: 3)],
            new EffectExecutionContext(battle, battle.PlayerCommander, Faction.Player, null, null, IsAbilityEffect: true));
        Assert.Equal(allyShieldBefore + 7, ally.Shield);

        Unit enemy = battle.GetAliveUnits(Faction.Enemy)[0];
        HexCoord farHex = battle.Grid.GetUnitPosition(enemy.Id)!.Value;
        HexCoord center = HexCoord.FromOffset(2, 2);
        registry.ExecuteEffects(
            [new EffectSpec("pull_all_enemies_to_center", Amount: 8, Range: 1, DamageType: DamageType.Kinetic)],
            new EffectExecutionContext(battle, battle.PlayerCommander, Faction.Player, null, center, IsAbilityEffect: true));
        HexCoord afterHex = battle.Grid.GetUnitPosition(enemy.Id)!.Value;
        Assert.True(afterHex.DistanceTo(center) <= farHex.DistanceTo(center));

        int atkBefore = ally.Stats.Attack;
        double leechBefore = ally.Stats.Leech;
        registry.ExecuteEffects(
            [new EffectSpec("buff_target_crit_and_leech", Amount: 5, Radius: 4, Range: 15, FluxScaling: 0.10, StatusStacks: 8)],
            new EffectExecutionContext(battle, battle.PlayerCommander, Faction.Player, ally, null, IsAbilityEffect: true));
        Assert.Equal(atkBefore + 5, ally.Stats.Attack);
        Assert.Equal(Math.Round(leechBefore + 0.15, 3), Math.Round(ally.Stats.Leech, 3));
    }

    private static UnitDefinition CreateArchetypeDef(
        MovementArchetype archetype,
        int maxHp = 100,
        double haste = 1.0,
        int range = 1) =>
        new(
            new UnitDefId($"unit_arch_{archetype}"),
            archetype.ToString(),
            UnitClass.Champion,
            archetype,
            TargetingPriority.Nearest,
            CreateStats(maxHp: maxHp, haste: haste, range: range),
            Reforming: false);
}
