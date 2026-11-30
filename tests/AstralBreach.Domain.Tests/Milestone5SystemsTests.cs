using AstralBreach.Domain.Battle;
using AstralBreach.Domain.Battle.Modes;
using AstralBreach.Domain.Combat.Abilities.Effects;
using AstralBreach.Domain.Combat.Entities;
using AstralBreach.Domain.Combat.Policies;
using AstralBreach.Domain.Combat.Statuses;
using AstralBreach.Domain.Combat.Traits;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Deck;
using AstralBreach.Domain.Events;
using AstralBreach.Domain.Primitives;
using AstralBreach.Domain.Run;
using AstralBreach.Domain.Spatial;

namespace AstralBreach.Domain.Tests;

public sealed class Milestone5SystemsTests
{
    private static readonly UnitDefId CommanderUnitId = new("commander_vaelis");
    private static readonly UnitDefId AegisBulwarkId = new("aegis_bulwark");
    private static readonly UnitDefId AetherExtractorId = new("aether_extractor");
    private static readonly UnitDefId BoneDroneId = new("bone_drone");
    private static readonly UnitDefId EnemyDummyId = new("enemy_dummy");
    private static readonly UnitDefId EnemyBossId = new("enemy_boss");

    private static UnitStats CreateStats(
        int maxHp = 100,
        int attack = 10,
        int flux = 0,
        double haste = 1.0,
        int armor = 0,
        int maxMana = 100,
        double manaRegen = 0.0,
        int range = 1,
        int moveTicks = 0) =>
        new(maxHp, attack, flux, haste, armor, maxMana, manaRegen, 0.0, 1.5, 0.0, range, moveTicks);

    private static UnitDefinition CreateUnitDef(
        UnitDefId id,
        UnitClass unitClass = UnitClass.Champion,
        UnitStats? stats = null,
        IReadOnlyList<UnitTrait>? traits = null,
        int commandPhaseEnergyBonus = 0,
        bool reforming = false) =>
        new(
            id,
            id.Value,
            unitClass,
            MovementArchetype.Anchor,
            TargetingPriority.Nearest,
            stats ?? CreateStats(),
            Reforming: reforming,
            Traits: traits,
            CommandPhaseEnergyBonus: commandPhaseEnergyBonus);

    private static IReadOnlyList<IStatusEffectHandler> CreateDefaultStatusHandlers() =>
    [
        new PlasmaBurnHandler(),
        new RiftBleedHandler(),
        new StasisHandler(),
        new OverloadHandler(),
        new BlightHandler()
    ];

    private static Dictionary<UnitDefId, UnitDefinition> CreateBaseUnitCatalog() => new()
    {
        [CommanderUnitId] = CreateUnitDef(
            CommanderUnitId,
            UnitClass.Commander,
            CreateStats(maxHp: 100, attack: 10, flux: 0, maxMana: 100),
            traits: [UnitTrait.Aegis, UnitTrait.Flux]),
        [AegisBulwarkId] = CreateUnitDef(
            AegisBulwarkId,
            UnitClass.Champion,
            CreateStats(maxHp: 110, attack: 10, flux: 0, armor: 5, maxMana: 80),
            traits: [UnitTrait.Aegis]),
        [AetherExtractorId] = CreateUnitDef(
            AetherExtractorId,
            UnitClass.Banner,
            CreateStats(maxHp: 80, attack: 0, flux: 12, haste: 0.0, armor: 3, maxMana: 0, range: 0, moveTicks: 0),
            traits: [UnitTrait.Flux, UnitTrait.Aegis],
            commandPhaseEnergyBonus: 1),
        [BoneDroneId] = CreateUnitDef(
            BoneDroneId,
            UnitClass.Swarm,
            CreateStats(maxHp: 30, attack: 8, maxMana: 0),
            traits: [UnitTrait.Swarm],
            reforming: true),
        [EnemyDummyId] = CreateUnitDef(
            EnemyDummyId,
            UnitClass.Champion,
            CreateStats(maxHp: 100, attack: 0, flux: 0, haste: 0.0, maxMana: 0, range: 0, moveTicks: 0)),
        [EnemyBossId] = CreateUnitDef(
            EnemyBossId,
            UnitClass.Boss,
            CreateStats(maxHp: 100, attack: 0, flux: 0, haste: 0.0, maxMana: 0, range: 0, moveTicks: 0))
    };

    private static BattleAggregate CreateBattle(
        IEnumerable<CardInstance>? cards = null,
        EncounterDefinition? encounter = null,
        IReadOnlyDictionary<UnitDefId, UnitDefinition>? unitCatalog = null,
        IReadOnlyDictionary<AugmentDefId, TriggerDefinition>? augmentCatalog = null,
        IReadOnlyList<RelicDefinition>? relics = null,
        int commanderStartingHp = 100,
        IReadOnlyList<ItemDefinition>? commanderItems = null,
        ulong seed = 1001UL)
    {
        var rng = new DeterministicRng(seed);
        var grid = new BattlefieldGrid();
        List<CardInstance> deckCards = cards?.ToList() ?? Enumerable.Range(1, 12)
            .Select(i => new CardInstance(
                new CardInstanceId(i),
                new CardDefinition(new CardDefId($"card_filler_{i}"), $"Filler {i}", "Order", CardType.Order, 1, CardTargetRule.None)))
            .ToList();
        var deck = new DeckAggregate(deckCards, rng);
        var eventBus = new SynchronousDomainEventBus();
        var effectRegistry = new AbilityEffectRegistry();
        IReadOnlyDictionary<UnitDefId, UnitDefinition> units = unitCatalog ?? CreateBaseUnitCatalog();
        IReadOnlyDictionary<AugmentDefId, TriggerDefinition> augments = augmentCatalog ?? new Dictionary<AugmentDefId, TriggerDefinition>();
        EncounterDefinition enc = encounter ?? new EncounterDefinition(
            new EncounterDefId("enc_test"),
            "Test Encounter",
            IsBossEncounter: false,
            [new EnemySpawnSpec(EnemyDummyId, 5, 2)]);

        return new BattleAggregate(
            grid,
            deck,
            eventBus,
            rng,
            effectRegistry,
            CreateDefaultStatusHandlers(),
            units,
            augments,
            enc,
            units[CommanderUnitId],
            commanderStartingHp,
            relics,
            commanderItems: commanderItems);
    }

    private static CombatTickService CreateTickService() =>
        new(new TargetingPolicyResolver(), new MovementPolicyResolver(new AStarHexPathfinder()), new AbilityEffectRegistry());

    // =========================================================================
    // 1. Energy & Pacing
    // =========================================================================

    [Fact]
    public void OpeningCommandPhaseStartsWithFiveEnergySixCardsAndPulseTwoRefillsToFourEnergyFiveCards()
    {
        BattleAggregate battle = CreateBattle();
        var mode = new TacticalPulseModeController(new CardPlayService(new AbilityEffectRegistry()), CreateTickService(), BattleAggregate.DefaultPulseDurationTicks);

        mode.Initialize(battle);

        Assert.Equal(5, BattleAggregate.OpeningCommandEnergy);
        Assert.Equal(6, BattleAggregate.OpeningHandDrawCount);
        Assert.Equal(4, BattleAggregate.BaseCommandEnergy);
        Assert.Equal(5, BattleAggregate.BaseHandDrawCount);
        Assert.Equal(100, BattleAggregate.DefaultPulseDurationTicks);

        Assert.Equal(5.0, battle.Energy);
        Assert.Equal(6, battle.Deck.Hand.Count);

        // Spend 2 Energy, run 100-tick Clash Pulse -> Pulse 2 Command Phase refills to 4 Energy and 5 Cards.
        Assert.True(battle.TrySpendEnergy(2));
        Assert.Equal(3.0, battle.Energy);

        Assert.True(mode.StartClashPulse(battle));
        mode.AdvanceTicks(battle, BattleAggregate.DefaultPulseDurationTicks);

        Assert.Equal(BattlePhase.Command, battle.Phase);
        Assert.Equal(100, battle.CurrentTick);
        Assert.Equal(1, battle.PulseNumber);
        Assert.Equal(4.0, battle.Energy);
        Assert.Equal(5, battle.Deck.Hand.Count);
    }

    [Fact]
    public void BankPlayerEnergyDuringClashPulseCarriesIntoNextCommandPhaseAndResets()
    {
        BattleAggregate battle = CreateBattle();
        battle.BeginCommandPhase();
        battle.BeginClashPulse(BattleAggregate.DefaultPulseDurationTicks);

        battle.BankPlayerEnergy(2);
        Assert.Equal(2, battle.BankedEnergyForNextPhase);
        Assert.Equal(5.0, battle.Energy); // Not added mid-pulse in Tactical mode

        battle.EndClashPulse();

        Assert.Equal(BattlePhase.Command, battle.Phase);
        Assert.Equal(BattleAggregate.BaseCommandEnergy + 2.0, battle.Energy);
        Assert.Equal(0, battle.BankedEnergyForNextPhase);

        // Subsequent pulse without banking refills to BaseCommandEnergy (4).
        battle.BeginClashPulse(BattleAggregate.DefaultPulseDurationTicks);
        battle.EndClashPulse();
        Assert.Equal((double)BattleAggregate.BaseCommandEnergy, battle.Energy);
    }

    [Fact]
    public void CryoCapacitorCarriesUnspentEnergyAcrossPhasesUpToMaxEnergyTwelve()
    {
        var cryoRelic = new RelicDefinition(
            new RelicDefId("cryo_capacitor"),
            "Cryo-Capacitor",
            "Carry unspent Energy and +2 Max Energy.",
            Modifiers: new RelicPassiveModifiers(PreserveUnspentEnergy: true, BonusMaxEnergy: 2));

        BattleAggregate battle = CreateBattle(relics: [cryoRelic]);

        Assert.True(battle.PreserveUnspentEnergy);
        Assert.Equal(12, battle.MaxEnergy);

        // Pulse 1 Command: starts with 5 Energy; spend 1 -> 4 unspent.
        battle.BeginCommandPhase();
        Assert.Equal(5.0, battle.Energy);
        Assert.True(battle.TrySpendEnergy(1));
        Assert.Equal(4.0, battle.Energy);

        // Pulse 2 Command: 4 carried + 4 base = 8 Energy.
        battle.BeginClashPulse(BattleAggregate.DefaultPulseDurationTicks);
        battle.EndClashPulse();
        Assert.Equal(8.0, battle.Energy);

        // Pulse 3 Command: 8 carried + 4 base = 12 Energy (at cap).
        battle.BeginClashPulse(BattleAggregate.DefaultPulseDurationTicks);
        battle.EndClashPulse();
        Assert.Equal(12.0, battle.Energy);

        // Pulse 4 Command: 12 carried + 4 base = 16 -> clamped to MaxEnergy (12).
        battle.BeginClashPulse(BattleAggregate.DefaultPulseDurationTicks);
        battle.EndClashPulse();
        Assert.Equal(12.0, battle.Energy);
    }

    [Fact]
    public void AetherExtractorAddsBonusEnergyEachCommandPhaseWhileAliveAndStopsAfterDying()
    {
        var extractorCardDef = new CardDefinition(
            new CardDefId("card_aether_extractor"),
            "Aether Extractor",
            "Deploy Aether Extractor",
            CardType.Banner,
            EnergyCost: 2,
            CardTargetRule.EmptyDeployHex,
            DeployUnitDefId: AetherExtractorId);

        List<CardInstance> cards = Enumerable.Range(1, 8)
            .Select(i => new CardInstance(new CardInstanceId(i), extractorCardDef))
            .ToList();

        BattleAggregate battle = CreateBattle(cards: cards);
        battle.BeginCommandPhase();
        Assert.Equal(5.0, battle.Energy);

        var cardPlay = new CardPlayService(new AbilityEffectRegistry());
        CardPlayOutcome deploy = cardPlay.PlayCard(battle, battle.Deck.Hand[0].Id, HexCoord.FromOffset(1, 2));
        Assert.True(deploy.Succeeded);
        UnitId extractorId = deploy.AffectedUnitId!.Value;

        // Pulse 2 Command Phase: Aether Extractor alive -> 4 base + 1 bonus = 5 Energy.
        battle.BeginClashPulse(BattleAggregate.DefaultPulseDurationTicks);
        battle.EndClashPulse();
        Assert.Equal(5.0, battle.Energy);

        // Kill Aether Extractor -> Pulse 3 Command Phase refills to base 4 Energy only.
        Unit extractor = battle.GetUnit(extractorId)!;
        battle.DealDamage(null, extractorId, extractor.CurrentHp + 50, DamageType.True, isAbilityDamage: true);
        Assert.False(extractor.IsAlive);

        battle.BeginClashPulse(BattleAggregate.DefaultPulseDurationTicks);
        battle.EndClashPulse();
        Assert.Equal(4.0, battle.Energy);
    }

    // =========================================================================
    // 2. X-Cost & Dark Pact
    // =========================================================================

    [Fact]
    public void AstralNovaXCostSpendsAllEnergyAndUpgradedDealsBonusEvenAtZeroEnergy()
    {
        var astralNovaDef = new CardDefinition(
            new CardDefId("card_astral_nova"),
            "Astral Nova",
            "Spend all Energy (X): Deal 12xX Flux damage + 2 Plasma Burn to ALL enemies.",
            CardType.Order,
            EnergyCost: 0,
            CardTargetRule.None,
            OrderEffects:
            [
                new EffectSpec(
                    "damage_all_enemies_x",
                    Amount: 12,
                    FluxScaling: 0.4,
                    Status: StatusType.PlasmaBurn,
                    StatusStacks: 2,
                    DamageType: DamageType.Flux)
            ],
            IsXCost: true);

        var cards = new List<CardInstance>
        {
            new(new CardInstanceId(1), astralNovaDef, upgradeLevel: 0),
            new(new CardInstanceId(2), astralNovaDef, upgradeLevel: 0),
            new(new CardInstanceId(3), astralNovaDef, upgradeLevel: 1)
        };

        var encounter = new EncounterDefinition(
            new EncounterDefId("enc_two_enemies"),
            "Two Dummies",
            IsBossEncounter: false,
            [new EnemySpawnSpec(EnemyDummyId, 5, 1), new EnemySpawnSpec(EnemyDummyId, 5, 3)]);

        BattleAggregate battle = CreateBattle(cards: cards, encounter: encounter);
        battle.BeginCommandPhase();
        var cardPlay = new CardPlayService(new AbilityEffectRegistry());

        // Spend 2 Energy so 3.0 remains.
        Assert.True(battle.TrySpendEnergy(2));
        Assert.Equal(3.0, battle.Energy);

        CardInstance baseNovaA = battle.Deck.Hand.First(c => c.Id == new CardInstanceId(1));
        CardInstance baseNovaB = battle.Deck.Hand.First(c => c.Id == new CardInstanceId(2));
        CardInstance upgradedNova = battle.Deck.Hand.First(c => c.Id == new CardInstanceId(3));

        // Base Astral Nova spends all 3 Energy and deals 12 * 3 = 36 Flux damage + 2 Plasma Burn to all enemies.
        CardPlayOutcome cast1 = cardPlay.PlayCard(battle, baseNovaA.Id, null);
        Assert.True(cast1.Succeeded);
        Assert.Equal(0.0, battle.Energy);

        List<Unit> enemies = battle.GetAliveUnits(Faction.Enemy).OrderBy(u => u.Id).ToList();
        Assert.Equal(2, enemies.Count);
        Assert.All(enemies, e =>
        {
            Assert.Equal(100 - 36, e.CurrentHp);
            Assert.Equal(2, e.Statuses.GetStacks(StatusType.PlasmaBurn));
        });

        // Unupgraded Astral Nova at 0 Energy must be rejected.
        CardPlayOutcome rejected = cardPlay.PlayCard(battle, baseNovaB.Id, null);
        Assert.False(rejected.Succeeded);

        // Upgraded Astral Nova (UpgradeLevel = 1) succeeds even at 0 Energy with X = 0 + 1 = 1 (12 * 1 = 12 damage).
        CardPlayOutcome castUpgraded = cardPlay.PlayCard(battle, upgradedNova.Id, null);
        Assert.True(castUpgraded.Succeeded);
        Assert.Equal(0.0, battle.Energy);
        Assert.All(enemies, e => Assert.Equal(100 - 36 - 12, e.CurrentHp));
    }

    [Fact]
    public void DamageCommanderSelfGuardRejectsPlayWhenCommanderHpTooLow()
    {
        var darkPactDef = new CardDefinition(
            new CardDefId("card_dark_pact"),
            "Dark Pact",
            "Lose 5 Commander HP. Gain 2 Energy and draw 2 cards.",
            CardType.Order,
            EnergyCost: 0,
            CardTargetRule.None,
            OrderEffects:
            [
                new EffectSpec("damage_commander_self", Amount: 5, DamageType: DamageType.True),
                new EffectSpec("grant_energy_player", Amount: 2),
                new EffectSpec("draw_cards_player", Amount: 2)
            ]);

        List<CardInstance> cards = Enumerable.Range(1, 8)
            .Select(i => new CardInstance(new CardInstanceId(i), darkPactDef))
            .ToList();

        var cardPlay = new CardPlayService(new AbilityEffectRegistry());

        // Commander at exactly 5 HP (<= self-damage 5) -> rejected to prevent self-KO.
        BattleAggregate battleAt5 = CreateBattle(cards: cards, commanderStartingHp: 5);
        battleAt5.BeginCommandPhase();
        CardPlayOutcome at5Result = cardPlay.PlayCard(battleAt5, battleAt5.Deck.Hand[0].Id, null);
        Assert.False(at5Result.Succeeded);
        Assert.Equal(5, battleAt5.PlayerCommander.CurrentHp);
        Assert.True(battleAt5.PlayerCommander.IsAlive);
        Assert.Equal(5.0, battleAt5.Energy);

        // Commander at 3 HP (< self-damage 5) -> rejected.
        BattleAggregate battleAt3 = CreateBattle(cards: cards, commanderStartingHp: 3);
        battleAt3.BeginCommandPhase();
        Assert.False(cardPlay.PlayCard(battleAt3, battleAt3.Deck.Hand[0].Id, null).Succeeded);
        Assert.Equal(3, battleAt3.PlayerCommander.CurrentHp);

        // Commander at 6 HP (> self-damage 5) -> succeeds, leaves Commander at 1 HP, gains +2 Energy.
        BattleAggregate battleAt6 = CreateBattle(cards: cards, commanderStartingHp: 6);
        battleAt6.BeginCommandPhase();
        CardPlayOutcome at6Result = cardPlay.PlayCard(battleAt6, battleAt6.Deck.Hand[0].Id, null);
        Assert.True(at6Result.Succeeded);
        Assert.Equal(1, battleAt6.PlayerCommander.CurrentHp);
        Assert.Equal(7.0, battleAt6.Energy);
    }

    // =========================================================================
    // 3. Passive Relics
    // =========================================================================

    [Fact]
    public void ExecutionDynamoBanksEnergyOnFirstEnemyKillPerPulseOnlyAndResetsNextPulse()
    {
        var dynamo = new RelicDefinition(
            new RelicDefId("execution_dynamo"),
            "Execution Dynamo",
            "First enemy kill each Clash Pulse banks +1 Energy.",
            Modifiers: new RelicPassiveModifiers(FirstKillEnergyBankPerPulse: 1));

        var encounter = new EncounterDefinition(
            new EncounterDefId("enc_three_dummies"),
            "Three Dummies",
            IsBossEncounter: false,
            [
                new EnemySpawnSpec(EnemyDummyId, 5, 1),
                new EnemySpawnSpec(EnemyDummyId, 5, 2),
                new EnemySpawnSpec(EnemyDummyId, 5, 3),
                new EnemySpawnSpec(EnemyDummyId, 5, 4)
            ]);

        BattleAggregate battle = CreateBattle(encounter: encounter, relics: [dynamo]);
        battle.BeginCommandPhase();
        battle.BeginClashPulse(BattleAggregate.DefaultPulseDurationTicks);

        List<Unit> enemies = battle.GetAliveUnits(Faction.Enemy).OrderBy(u => u.Id).ToList();

        // First kill in Pulse 1 banks +1 Energy.
        battle.DealDamage(battle.PlayerCommanderId, enemies[0].Id, 500, DamageType.True);
        Assert.Equal(1, battle.BankedEnergyForNextPhase);

        // Second kill in Pulse 1 must NOT bank additional Energy.
        battle.DealDamage(battle.PlayerCommanderId, enemies[1].Id, 500, DamageType.True);
        Assert.Equal(1, battle.BankedEnergyForNextPhase);

        // Transition to Pulse 2 Command Phase -> Energy is 4 + 1 = 5, Banked resets to 0.
        battle.EndClashPulse();
        Assert.Equal(5.0, battle.Energy);
        Assert.Equal(0, battle.BankedEnergyForNextPhase);

        // Start Pulse 2 -> first kill in Pulse 2 banks +1 Energy again.
        battle.BeginClashPulse(BattleAggregate.DefaultPulseDurationTicks);
        battle.DealDamage(battle.PlayerCommanderId, enemies[2].Id, 500, DamageType.True);
        Assert.Equal(1, battle.BankedEnergyForNextPhase);
    }

    [Fact]
    public void PrismaticLensRefundsOneEnergyAndDrawsOneCardOnFirstAugmentOnly()
    {
        var lens = new RelicDefinition(
            new RelicDefId("prismatic_lens"),
            "Prismatic Lens",
            "First Augment played each battle refunds 1 Energy and draws 1 card.",
            Modifiers: new RelicPassiveModifiers(RefundFirstAugmentPerBattle: true));

        var augId = new AugmentDefId("aug_test_shell");
        var augTrigger = new TriggerDefinition(augId, "Test Shell", "Test", "PulseStarted", TriggerPriority.Augment, true, false, []);
        var augCardDef = new CardDefinition(
            new CardDefId("card_aug_test"),
            "Test Shell",
            "Attach augment",
            CardType.Augment,
            EnergyCost: 2,
            CardTargetRule.AnyAlly,
            AugmentDefId: augId);

        List<CardInstance> cards = Enumerable.Range(1, 10)
            .Select(i => new CardInstance(new CardInstanceId(i), augCardDef))
            .ToList();

        BattleAggregate battle = CreateBattle(
            cards: cards,
            augmentCatalog: new Dictionary<AugmentDefId, TriggerDefinition> { [augId] = augTrigger },
            relics: [lens]);
        battle.BeginCommandPhase();

        var cardPlay = new CardPlayService(new AbilityEffectRegistry());
        HexCoord commanderPos = battle.Grid.GetUnitPosition(battle.PlayerCommanderId)!.Value;

        Assert.Equal(5.0, battle.Energy);
        Assert.Equal(6, battle.Deck.Hand.Count);
        Assert.False(battle.FirstAugmentRefundUsed);

        // First Augment (cost 2): spends 2 (3 left), refunds +1 (4 left), draws +1 card (6 - 1 + 1 = 6 in hand).
        CardPlayOutcome first = cardPlay.PlayCard(battle, battle.Deck.Hand[0].Id, commanderPos);
        Assert.True(first.Succeeded);
        Assert.True(battle.FirstAugmentRefundUsed);
        Assert.Equal(4.0, battle.Energy);
        Assert.Equal(6, battle.Deck.Hand.Count);

        // Second Augment (cost 2): spends 2 (2 left), NO refund, NO draw (6 - 1 = 5 in hand).
        CardPlayOutcome second = cardPlay.PlayCard(battle, battle.Deck.Hand[0].Id, commanderPos);
        Assert.True(second.Succeeded);
        Assert.Equal(2.0, battle.Energy);
        Assert.Equal(5, battle.Deck.Hand.Count);
    }

    [Fact]
    public void AegisAetherCellGrantsStartingCommanderShieldAtBattleStart()
    {
        var aetherCell = new RelicDefinition(
            new RelicDefId("aegis_aether_cell"),
            "Aegis Aether-Cell",
            "Commander starts battle with 20 Shield.",
            Modifiers: new RelicPassiveModifiers(StartingCommanderShield: 20));

        BattleAggregate battle = CreateBattle(relics: [aetherCell]);

        // Only 1 Aegis unit (Commander) is on board, so Aegis Tier 1 is not active -> exact 20 Shield.
        Assert.Equal(20, battle.PlayerCommander.Shield);
    }

    [Fact]
    public void MerchantsCipherAppliesTwentyFivePercentDiscountToAllShopPricesAndRemoval()
    {
        var cipher = new RelicDefinition(
            new RelicDefId("merchants_cipher"),
            "Merchant's Cipher",
            "25% Void Market discount.",
            Rarity: RelicRarity.Common,
            Modifiers: new RelicPassiveModifiers(ShopDiscountPercent: 0.25));

        var starterRelic = new RelicDefinition(
            new RelicDefId("vanguard_core"),
            "Starter",
            "Starter",
            Rarity: RelicRarity.Starter);
        var dummyOwnedRelic = new RelicDefinition(
            new RelicDefId("dummy_owned"),
            "Dummy Owned",
            "No discount.",
            Rarity: RelicRarity.Common);

        var poolRelic1 = new RelicDefinition(new RelicDefId("r_pool_1"), "Pool 1", "Pool 1", Rarity: RelicRarity.Common);
        var poolRelic2 = new RelicDefinition(new RelicDefId("r_pool_2"), "Pool 2", "Pool 2", Rarity: RelicRarity.Rare);

        IReadOnlyList<RelicDefinition> relicPool = [starterRelic, dummyOwnedRelic, cipher, poolRelic1, poolRelic2];

        IReadOnlyList<CardDefinition> cardPool = Enumerable.Range(1, 8)
            .Select(i => new CardDefinition(
                new CardDefId($"c_{i}"),
                $"Card {i}",
                "Desc",
                CardType.Order,
                1,
                CardTargetRule.None,
                Rarity: i % 2 == 0 ? CardRarity.Rare : CardRarity.Common))
            .ToList();

        IReadOnlyList<ItemDefinition> itemPool =
        [
            new(new ItemDefId("i_1"), "Item 1", "Desc", ItemRarity.Common, BonusAttack: 2),
            new(new ItemDefId("i_2"), "Item 2", "Desc", ItemRarity.Rare, BonusAttack: 5)
        ];

        var commander = new CommanderDefinition(
            new CommanderDefId("cmd_test"),
            CommanderUnitId,
            "Vaelis",
            "Commander",
            "aegis",
            "Desc",
            starterRelic.Id,
            cardPool.Take(5).Select(c => c.Id).ToList());
        UnitDefinition commanderUnit = CreateUnitDef(CommanderUnitId, UnitClass.Commander);

        var map = new ActMap(
            1,
            1,
            1,
            [new MapNode(new MapNodeId(1), 0, 0, MapNodeType.VoidMarket, null, null, [])],
            new MapNodeId(1));

        RunAggregate baseRun = RunAggregate.StartNew(commander, commanderUnit, BattleModeKind.TacticalClash, 4242UL, map, itemPool: []);
        RunAggregate fullPriceRun = RunAggregate.FromMemento(
            baseRun.ToMemento() with { Relics = [starterRelic.Id, dummyOwnedRelic.Id] },
            commander,
            map);
        RunAggregate discountedRun = RunAggregate.FromMemento(
            baseRun.ToMemento() with { Relics = [starterRelic.Id, cipher.Id] },
            commander,
            map);

        Assert.Equal(RunOperationError.None, fullPriceRun.SelectNode(new MapNodeId(1), cardPool, relicPool, itemPool));
        Assert.Equal(RunOperationError.None, discountedRun.SelectNode(new MapNodeId(1), cardPool, relicPool, itemPool));

        ShopState fullShop = fullPriceRun.ActiveShop!;
        ShopState discShop = discountedRun.ActiveShop!;

        Assert.Equal(60, fullShop.CardRemovalPrice);
        Assert.Equal(45, discShop.CardRemovalPrice); // 60 * 0.75 = 45

        Assert.Equal(fullShop.Cards.Count, discShop.Cards.Count);
        for (int i = 0; i < fullShop.Cards.Count; i++)
        {
            int expected = (int)Math.Max(10, Math.Round(fullShop.Cards[i].Price * 0.75));
            Assert.Equal(fullShop.Cards[i].CardDefId, discShop.Cards[i].CardDefId);
            Assert.Equal(expected, discShop.Cards[i].Price);
        }

        Assert.NotNull(fullShop.Items);
        Assert.NotNull(discShop.Items);
        for (int i = 0; i < fullShop.Items!.Count; i++)
        {
            int expected = (int)Math.Max(10, Math.Round(fullShop.Items[i].Price * 0.75));
            Assert.Equal(fullShop.Items[i].ItemDefId, discShop.Items![i].ItemDefId);
            Assert.Equal(expected, discShop.Items[i].Price);
        }

        Assert.NotEmpty(fullShop.Relics);
        Assert.NotEmpty(discShop.Relics);
        for (int i = 0; i < Math.Min(fullShop.Relics.Count, discShop.Relics.Count); i++)
        {
            if (fullShop.Relics[i].RelicDefId == discShop.Relics[i].RelicDefId)
            {
                int expected = (int)Math.Max(10, Math.Round(fullShop.Relics[i].Price * 0.75));
                Assert.Equal(expected, discShop.Relics[i].Price);
            }
        }
    }

    [Fact]
    public void ForgeHammerAutoUpgradesDraftedAndBoughtUnitAndBannerCardsLeavingOrdersUnupgraded()
    {
        var forgeHammer = new RelicDefinition(
            new RelicDefId("forge_hammer"),
            "Forge Hammer",
            "Auto-upgrades newly drafted Unit and Banner cards.",
            Rarity: RelicRarity.Rare,
            Modifiers: new RelicPassiveModifiers(UpgradeDraftedUnits: true));

        var unitCard = new CardDefinition(new CardDefId("c_unit"), "Unit", "Desc", CardType.Unit, 1, CardTargetRule.DeployOrPromoteHex, DeployUnitDefId: AegisBulwarkId, Rarity: CardRarity.Common);
        var bannerCard = new CardDefinition(new CardDefId("c_banner"), "Banner", "Desc", CardType.Banner, 2, CardTargetRule.EmptyDeployHex, DeployUnitDefId: AetherExtractorId, Rarity: CardRarity.Common);
        var orderCard = new CardDefinition(new CardDefId("c_order"), "Order", "Desc", CardType.Order, 1, CardTargetRule.None, Rarity: CardRarity.Common);

        IReadOnlyList<CardDefinition> cardPool = [unitCard, bannerCard, orderCard];
        Dictionary<CardDefId, CardDefinition> cardMap = cardPool.ToDictionary(c => c.Id);
        IReadOnlyList<RelicDefinition> relicPool = [forgeHammer];

        var commander = new CommanderDefinition(
            new CommanderDefId("cmd_test"),
            CommanderUnitId,
            "Vaelis",
            "Commander",
            "aegis",
            "Desc",
            forgeHammer.Id,
            [unitCard.Id, orderCard.Id, unitCard.Id, orderCard.Id]);
        UnitDefinition commanderUnit = CreateUnitDef(CommanderUnitId, UnitClass.Commander);

        var map = new ActMap(
            1,
            2,
            1,
            [
                new MapNode(new MapNodeId(1), 0, 0, MapNodeType.Skirmish, new EncounterDefId("enc_1"), null, [new MapNodeId(2)]),
                new MapNode(new MapNodeId(2), 1, 0, MapNodeType.VoidMarket, null, null, [])
            ],
            new MapNodeId(2));

        RunAggregate run = RunAggregate.StartNew(commander, commanderUnit, BattleModeKind.TacticalClash, 777UL, map, itemPool: [], startingSalvage: 500);

        Assert.True(run.ShouldAutoUpgradeDraftedCard(unitCard.Id, relicPool, cardMap));
        Assert.True(run.ShouldAutoUpgradeDraftedCard(bannerCard.Id, relicPool, cardMap));
        Assert.False(run.ShouldAutoUpgradeDraftedCard(orderCard.Id, relicPool, cardMap));

        // Claiming a Unit reward card enters deck with UpgradeLevel == 1.
        Assert.Equal(RunOperationError.None, run.SelectNode(new MapNodeId(1), cardPool, relicPool));
        Assert.Equal(RunOperationError.None, run.CompleteBattle(BattleOutcome.Victory, 90, cardPool, relicPool));
        CardDefId unitRewardChoice = run.PendingReward!.CardChoices.First(id => cardMap[id].CardType == CardType.Unit);
        Assert.Equal(RunOperationError.None, run.ClaimRewardCard(unitRewardChoice, relicPool, cardMap));
        Assert.Equal(1, run.Deck[^1].UpgradeLevel);
        Assert.Equal(RunOperationError.None, run.FinishRewardAndReturnToMap());

        // Buying an Order card at VoidMarket leaves UpgradeLevel == 0, while Banner/Unit enters at 1.
        Assert.Equal(RunOperationError.None, run.SelectNode(new MapNodeId(2), cardPool, relicPool));
        ShopCardOffer orderOffer = run.ActiveShop!.Cards.First(o => cardMap[o.CardDefId].CardType == CardType.Order);
        ShopCardOffer bannerOffer = run.ActiveShop.Cards.First(o => cardMap[o.CardDefId].CardType == CardType.Banner);

        Assert.Equal(RunOperationError.None, run.BuyShopCard(orderOffer.OfferIndex, relicPool, cardMap));
        Assert.Equal(0, run.Deck[^1].UpgradeLevel);

        Assert.Equal(RunOperationError.None, run.BuyShopCard(bannerOffer.OfferIndex, relicPool, cardMap));
        Assert.Equal(1, run.Deck[^1].UpgradeLevel);
    }

    // =========================================================================
    // 4. Equippable Unit Items
    // =========================================================================

    [Fact]
    public void ThornsCarapaceReflectsFluxDamageWithoutInfiniteRecursionWhenBothUnitsHaveThorns()
    {
        var thornsCarapace = new ItemDefinition(
            new ItemDefId("item_thorns_carapace"),
            "Thorns Carapace",
            "+30 Max HP, +4 Armor, and 6 Thorns damage.",
            ItemRarity.Common,
            BonusMaxHp: 30,
            BonusArmor: 4,
            ThornsDamage: 6);

        var bulwarkCardDef = new CardDefinition(
            new CardDefId("card_aegis_bulwark"),
            "Aegis Bulwark",
            "Deploy Bulwark",
            CardType.Unit,
            1,
            CardTargetRule.DeployOrPromoteHex,
            DeployUnitDefId: AegisBulwarkId);

        var cards = new List<CardInstance>
        {
            new(new CardInstanceId(1), bulwarkCardDef, equippedItems: [thornsCarapace])
        };

        BattleAggregate battle = CreateBattle(cards: cards);
        battle.BeginCommandPhase();

        var cardPlay = new CardPlayService(new AbilityEffectRegistry());
        CardPlayOutcome deployed = cardPlay.PlayCard(battle, battle.Deck.Hand[0].Id, HexCoord.FromOffset(2, 2));
        Assert.True(deployed.Succeeded);

        Unit playerBulwark = battle.GetUnit(deployed.AffectedUnitId!.Value)!;
        Unit enemy = battle.GetAliveUnits(Faction.Enemy)[0];
        enemy.ApplyItem(thornsCarapace); // Both units have Thorns = 6!

        Assert.Equal(140, playerBulwark.Stats.MaxHp); // 110 + 30
        Assert.Equal(9, playerBulwark.Stats.Armor);    // 5 + 4
        Assert.Equal(6, playerBulwark.ThornsDamage);
        Assert.Equal(6, enemy.ThornsDamage);

        int enemyHpBefore = enemy.CurrentHp;
        int playerHpBefore = playerBulwark.CurrentHp;

        // Enemy basic attack (isAbilityDamage: false) hits playerBulwark for 12 Kinetic -> mitigated to 3 HP damage (12 - 9 Armor).
        // PlayerBulwark's Thorns reflects 6 Flux back to enemy WITHOUT triggering enemy's Thorns in an infinite loop!
        battle.DealDamage(enemy.Id, playerBulwark.Id, 12, DamageType.Kinetic, isAbilityDamage: false);

        Assert.Equal(playerHpBefore - 3, playerBulwark.CurrentHp);
        Assert.Equal(enemyHpBefore - 6, enemy.CurrentHp);
    }

    [Fact]
    public void ExecutionersEdgeExecutesNonBossAtEighteenPercentAndRespectsHalfThresholdForBosses()
    {
        var execEdge = new ItemDefinition(
            new ItemDefId("item_executioners_edge"),
            "Executioner's Edge",
            "Executes enemies at <= 18% HP.",
            ItemRarity.Rare,
            BonusAttack: 8,
            BonusCritChance: 0.20,
            ExecuteThresholdPercent: 0.18);

        var encounter = new EncounterDefinition(
            new EncounterDefId("enc_exec_test"),
            "Execute Test",
            IsBossEncounter: true,
            [
                new EnemySpawnSpec(EnemyDummyId, 5, 1),
                new EnemySpawnSpec(EnemyBossId, 5, 3)
            ]);

        BattleAggregate battle = CreateBattle(encounter: encounter, commanderItems: [execEdge]);
        Unit commander = battle.PlayerCommander;
        Assert.Equal(0.18, commander.ExecuteThresholdPercent, precision: 6);

        Unit nonBoss = battle.GetAliveUnits(Faction.Enemy).First(u => !u.IsBoss);
        Unit boss = battle.GetAliveUnits(Faction.Enemy).First(u => u.IsBoss);

        // Non-boss (100 MaxHp): hit for 82 -> 18 HP (18% <= 18%) -> executed immediately!
        battle.DealDamage(commander.Id, nonBoss.Id, 82, DamageType.True, isAbilityDamage: false);
        Assert.False(nonBoss.IsAlive);
        Assert.Equal(0, nonBoss.CurrentHp);

        // Boss (100 MaxHp, half threshold = 9%): hit for 85 -> 15 HP (15% > 9%) -> NOT executed!
        battle.DealDamage(commander.Id, boss.Id, 85, DamageType.True, isAbilityDamage: false);
        Assert.True(boss.IsAlive);
        Assert.Equal(15, boss.CurrentHp);

        // Boss hit for 6 more -> 9 HP (9% <= 9%) -> executed immediately!
        battle.DealDamage(commander.Id, boss.Id, 6, DamageType.True, isAbilityDamage: false);
        Assert.False(boss.IsAlive);
        Assert.Equal(0, boss.CurrentHp);
    }

    [Fact]
    public void ManaPrismStartsUnitAtFiftyPercentManaAndBoostsManaRegen()
    {
        var manaPrism = new ItemDefinition(
            new ItemDefId("item_mana_prism"),
            "Mana Prism",
            "+5.0 Mana Regen and starts battle with 50% Mana.",
            ItemRarity.Common,
            BonusManaRegen: 5.0,
            StartingManaPercent: 0.50);

        var unitCardDef = new CardDefinition(
            new CardDefId("card_aegis_bulwark"),
            "Aegis Bulwark",
            "Deploy Bulwark",
            CardType.Unit,
            1,
            CardTargetRule.DeployOrPromoteHex,
            DeployUnitDefId: AegisBulwarkId);

        Dictionary<UnitDefId, UnitDefinition> units = CreateBaseUnitCatalog();
        units[AegisBulwarkId] = units[AegisBulwarkId] with
        {
            BaseStats = units[AegisBulwarkId].BaseStats with { MaxMana = 80, ManaRegen = 2.0 }
        };

        var cards = new List<CardInstance>
        {
            new(new CardInstanceId(1), unitCardDef, equippedItems: [manaPrism])
        };

        BattleAggregate battle = CreateBattle(cards: cards, unitCatalog: units);
        battle.BeginCommandPhase();

        var cardPlay = new CardPlayService(new AbilityEffectRegistry());
        CardPlayOutcome deployed = cardPlay.PlayCard(battle, battle.Deck.Hand[0].Id, HexCoord.FromOffset(2, 2));
        Assert.True(deployed.Succeeded);

        Unit bulwark = battle.GetUnit(deployed.AffectedUnitId!.Value)!;
        Assert.Equal(40.0, bulwark.Mana, precision: 6); // 50% of 80 MaxMana
        Assert.Equal(7.0, bulwark.EffectiveManaRegen, precision: 6); // 2.0 base + 5.0 item
    }

    [Fact]
    public void RunAggregateEnforcesMaxTwoItemsPerTargetAndReturnsItemsToStashOnShopRemoval()
    {
        var item1 = new ItemDefId("item_aegis_core");
        var item2 = new ItemDefId("item_thorns_carapace");
        var item3 = new ItemDefId("item_mana_prism");

        var unitCard = new CardDefinition(new CardDefId("c_unit"), "Unit", "Desc", CardType.Unit, 1, CardTargetRule.DeployOrPromoteHex, DeployUnitDefId: AegisBulwarkId);
        var orderCard = new CardDefinition(new CardDefId("c_order"), "Order", "Desc", CardType.Order, 1, CardTargetRule.None);
        IReadOnlyList<CardDefinition> cardPool = [unitCard, orderCard];
        Dictionary<CardDefId, CardDefinition> cardMap = cardPool.ToDictionary(c => c.Id);
        IReadOnlyList<RelicDefinition> relicPool = [new RelicDefinition(new RelicDefId("r_start"), "Start", "Desc", Rarity: RelicRarity.Starter)];

        var commander = new CommanderDefinition(
            new CommanderDefId("cmd_test"),
            CommanderUnitId,
            "Vaelis",
            "Commander",
            "aegis",
            "Desc",
            relicPool[0].Id,
            [unitCard.Id, unitCard.Id, unitCard.Id, orderCard.Id, orderCard.Id]);

        var map = new ActMap(1, 1, 1, [new MapNode(new MapNodeId(1), 0, 0, MapNodeType.VoidMarket, null, null, [])], new MapNodeId(1));

        RunAggregate baseRun = RunAggregate.StartNew(commander, CreateUnitDef(CommanderUnitId, UnitClass.Commander), BattleModeKind.TacticalClash, 123UL, map, itemPool: [], startingSalvage: 300);
        RunMemento seededMemento = baseRun.ToMemento() with { ItemStash = [item1, item2, item3, item1, item2, item3] };
        RunAggregate run = RunAggregate.FromMemento(seededMemento, commander, map);

        int unitRunCardId = run.Deck[0].RunCardId;
        int orderRunCardId = run.Deck[3].RunCardId;

        // Order cards cannot equip items.
        Assert.Equal(RunOperationError.CardCannotEquipItems, run.EquipItemOnCard(orderRunCardId, item1, cardMap));

        // Unit card accepts up to MaxItemsPerUnit (2), rejects 3rd.
        Assert.Equal(RunOperationError.None, run.EquipItemOnCard(unitRunCardId, item1, cardMap));
        Assert.Equal(RunOperationError.None, run.EquipItemOnCard(unitRunCardId, item2, cardMap));
        Assert.Equal(RunOperationError.ItemSlotsFull, run.EquipItemOnCard(unitRunCardId, item3, cardMap));
        Assert.Equal(2, run.Deck[0].EquippedItemIds!.Count);

        // Commander also enforces MaxItemsPerUnit (2), rejects 3rd.
        Assert.Equal(RunOperationError.None, run.EquipItemOnCommander(item1));
        Assert.Equal(RunOperationError.None, run.EquipItemOnCommander(item2));
        Assert.Equal(RunOperationError.ItemSlotsFull, run.EquipItemOnCommander(item3));
        Assert.Equal(2, run.CommanderEquippedItemIds.Count);

        // Removing the equipped Unit card at VoidMarket returns both its items to ItemStash!
        int stashBeforeRemoval = run.ItemStash.Count;
        Assert.Equal(RunOperationError.None, run.SelectNode(new MapNodeId(1), cardPool, relicPool));
        Assert.Equal(RunOperationError.None, run.RemoveCardAtShop(unitRunCardId));
        Assert.Equal(stashBeforeRemoval + 2, run.ItemStash.Count);
        Assert.Contains(item1, run.ItemStash);
        Assert.Contains(item2, run.ItemStash);
    }

    // =========================================================================
    // 5. Trait Synergies
    // =========================================================================

    [Fact]
    public void TraitSynergyServiceCountsUniqueUnitDefIdsOnly()
    {
        UnitDefinition vaelisDef = CreateUnitDef(CommanderUnitId, UnitClass.Commander, traits: [UnitTrait.Aegis, UnitTrait.Flux]);
        UnitDefinition bulwarkDef = CreateUnitDef(AegisBulwarkId, UnitClass.Champion, traits: [UnitTrait.Aegis]);

        var bulwark1 = new Unit(new UnitId(1), bulwarkDef, Faction.Player);
        var bulwark2 = new Unit(new UnitId(2), bulwarkDef, Faction.Player);
        var vaelis = new Unit(new UnitId(3), vaelisDef, Faction.Player);

        // Two identical Aegis Bulwark units => count 1, NOT 2 (Tier 0).
        IReadOnlyList<ActiveTraitSynergy> duplicateOnly = TraitSynergyService.ComputeActiveTraits([bulwark1, bulwark2]);
        ActiveTraitSynergy aegisDup = Assert.Single(duplicateOnly, t => t.Trait == UnitTrait.Aegis);
        Assert.Equal(1, aegisDup.UniqueUnitCount);
        Assert.Equal(0, aegisDup.ActiveTier);
        Assert.Equal(0, TraitSynergyService.GetTier(duplicateOnly, UnitTrait.Aegis));

        // Commander Vaelis + Aegis Bulwark (+ duplicate) => count 2, Aegis Tier 1!
        IReadOnlyList<ActiveTraitSynergy> withVaelis = TraitSynergyService.ComputeActiveTraits([vaelis, bulwark1, bulwark2]);
        ActiveTraitSynergy aegisActive = Assert.Single(withVaelis, t => t.Trait == UnitTrait.Aegis);
        Assert.Equal(2, aegisActive.UniqueUnitCount);
        Assert.Equal(1, aegisActive.ActiveTier);
        Assert.Equal(1, TraitSynergyService.GetTier(withVaelis, UnitTrait.Aegis));
    }

    [Fact]
    public void AegisTierOneBoostsAlliedShieldingByTwentyFivePercent()
    {
        var bulwarkCardDef = new CardDefinition(
            new CardDefId("card_aegis_bulwark"),
            "Aegis Bulwark",
            "Deploy Bulwark",
            CardType.Unit,
            1,
            CardTargetRule.DeployOrPromoteHex,
            DeployUnitDefId: AegisBulwarkId);

        BattleAggregate battle = CreateBattle(cards: [new CardInstance(new CardInstanceId(1), bulwarkCardDef)]);
        battle.BeginCommandPhase();

        // Before deploying Bulwark: Aegis Tier 0 (only Commander Vaelis) -> 20 Shield grants 20.
        Assert.Equal(0, TraitSynergyService.GetTier(battle.ActivePlayerTraits, UnitTrait.Aegis));
        int shieldBefore = battle.GrantShield(battle.PlayerCommanderId, battle.PlayerCommanderId, 20);
        Assert.Equal(20, shieldBefore);

        // Deploy Aegis Bulwark -> Aegis Tier 1 (+25%) -> 20 Shield grants 25!
        var cardPlay = new CardPlayService(new AbilityEffectRegistry());
        CardPlayOutcome deployed = cardPlay.PlayCard(battle, battle.Deck.Hand[0].Id, HexCoord.FromOffset(1, 2));
        Assert.True(deployed.Succeeded);
        Assert.Equal(1, TraitSynergyService.GetTier(battle.ActivePlayerTraits, UnitTrait.Aegis));

        int shieldWithTier1 = battle.GrantShield(battle.PlayerCommanderId, deployed.AffectedUnitId!.Value, 20);
        Assert.Equal(25, shieldWithTier1);
    }

    [Fact]
    public void ChronoTierOneBoostsAlliedHasteInCombatTicks()
    {
        var chronoUnit1Id = new UnitDefId("chrono_warden");
        var chronoUnit2Id = new UnitDefId("flux_siphon");
        Dictionary<UnitDefId, UnitDefinition> units = CreateBaseUnitCatalog();
        units[chronoUnit1Id] = CreateUnitDef(
            chronoUnit1Id,
            UnitClass.Champion,
            CreateStats(maxHp: 100, attack: 10, haste: 1.0, maxMana: 0, range: 6, moveTicks: 0),
            traits: [UnitTrait.Chrono]);
        units[chronoUnit2Id] = CreateUnitDef(
            chronoUnit2Id,
            UnitClass.Champion,
            CreateStats(maxHp: 100, attack: 10, haste: 1.0, maxMana: 0, range: 6, moveTicks: 0),
            traits: [UnitTrait.Chrono]);

        var c1 = new CardDefinition(new CardDefId("c_chrono_1"), "Chrono 1", "Desc", CardType.Unit, 1, CardTargetRule.DeployOrPromoteHex, DeployUnitDefId: chronoUnit1Id);
        var c2 = new CardDefinition(new CardDefId("c_chrono_2"), "Chrono 2", "Desc", CardType.Unit, 1, CardTargetRule.DeployOrPromoteHex, DeployUnitDefId: chronoUnit2Id);

        BattleAggregate battle = CreateBattle(cards: [new CardInstance(new CardInstanceId(1), c1), new CardInstance(new CardInstanceId(2), c2)], unitCatalog: units);
        battle.BeginCommandPhase();

        var cardPlay = new CardPlayService(new AbilityEffectRegistry());
        CardInstance cardOne = battle.Deck.Hand.First(c => c.Definition.Id == c1.Id);
        CardInstance cardTwo = battle.Deck.Hand.First(c => c.Definition.Id == c2.Id);

        UnitId u1 = cardPlay.PlayCard(battle, cardOne.Id, HexCoord.FromOffset(1, 2)).AffectedUnitId!.Value;
        UnitId u2 = cardPlay.PlayCard(battle, cardTwo.Id, HexCoord.FromOffset(1, 3)).AffectedUnitId!.Value;

        Assert.Equal(1, TraitSynergyService.GetTier(battle.ActivePlayerTraits, UnitTrait.Chrono));
        Assert.Equal(1.15, TraitSynergyService.GetHasteMultiplier(battle.ActivePlayerTraits), precision: 6);

        // Keep Commander out of attack range so only chrono units attack.
        Unit attacker = battle.GetUnit(u1)!;
        RecordingEventListener recorded = RecordingEventListener.AttachTo(battle.EventBus);
        battle.BeginClashPulse(BattleAggregate.DefaultPulseDurationTicks);

        CombatTickService tickService = CreateTickService();
        int firstAttackTick = 0;
        for (int t = 1; t <= 15; t++)
        {
            tickService.StepTick(battle);
            if (recorded.Events.OfType<AttackExecutedEvent>().Any(e => e.AttackerId == u1))
            {
                firstAttackTick = t;
                break;
            }
        }

        Assert.True(firstAttackTick > 0, "Expected attacker to execute opening basic attack.");

        // AttackCooldownTicks = 20 / (1.0 * 1.15) ≈ 17.3913 (faster than base 20.0).
        Assert.Equal(20.0 / 1.15, attacker.AttackCooldownTicks, precision: 4);

        // Advancing 18 ticks (< 20 base ticks) triggers a 2nd attack thanks to Chrono Tier 1 +15% Haste.
        for (int t = 0; t < 18; t++)
        {
            tickService.StepTick(battle);
        }

        int attackCount = recorded.Events.OfType<AttackExecutedEvent>().Count(e => e.AttackerId == u1);
        Assert.Equal(2, attackCount);
        Assert.True(battle.GetUnit(u2)!.IsAlive);
    }

    [Fact]
    public void BlightTierOneTicksThreeFluxPerStackEveryTwentyTicksAndDecaysOneStack()
    {
        var blight1Id = new UnitDefId("blight_spitter");
        var blight2Id = new UnitDefId("plague_harvester");
        Dictionary<UnitDefId, UnitDefinition> units = CreateBaseUnitCatalog();
        units[blight1Id] = CreateUnitDef(blight1Id, UnitClass.Champion, CreateStats(maxHp: 100, attack: 0, maxMana: 0, range: 0), traits: [UnitTrait.Blight]);
        units[blight2Id] = CreateUnitDef(blight2Id, UnitClass.Champion, CreateStats(maxHp: 100, attack: 0, maxMana: 0, range: 0), traits: [UnitTrait.Blight]);

        var c1 = new CardDefinition(new CardDefId("c_b1"), "B1", "Desc", CardType.Unit, 1, CardTargetRule.DeployOrPromoteHex, DeployUnitDefId: blight1Id);
        var c2 = new CardDefinition(new CardDefId("c_b2"), "B2", "Desc", CardType.Unit, 1, CardTargetRule.DeployOrPromoteHex, DeployUnitDefId: blight2Id);

        BattleAggregate battle = CreateBattle(cards: [new CardInstance(new CardInstanceId(1), c1), new CardInstance(new CardInstanceId(2), c2)], unitCatalog: units);
        battle.BeginCommandPhase();

        var cardPlay = new CardPlayService(new AbilityEffectRegistry());
        cardPlay.PlayCard(battle, battle.Deck.Hand.First(c => c.Definition.Id == c1.Id).Id, HexCoord.FromOffset(1, 2));
        cardPlay.PlayCard(battle, battle.Deck.Hand.First(c => c.Definition.Id == c2.Id).Id, HexCoord.FromOffset(1, 3));

        Assert.Equal(1, TraitSynergyService.GetTier(battle.ActivePlayerTraits, UnitTrait.Blight));
        Assert.Equal(3, TraitSynergyService.GetBlightDotPerStack(battle.ActivePlayerTraits));

        Unit enemy = battle.GetAliveUnits(Faction.Enemy)[0];
        battle.ApplyStatus(battle.PlayerCommanderId, enemy.Id, StatusType.Blight, 4);
        battle.BeginClashPulse(BattleAggregate.DefaultPulseDurationTicks);

        CombatTickService tickService = CreateTickService();
        for (int t = 1; t <= 19; t++)
        {
            tickService.StepTick(battle);
        }

        Assert.Equal(100, enemy.CurrentHp);
        Assert.Equal(4, enemy.Statuses.GetStacks(StatusType.Blight));

        // Tick 20 (1.0s): 4 Blight stacks * 3 Flux/stack = 12 Flux damage, then decays 1 stack (4 -> 3).
        tickService.StepTick(battle);
        Assert.Equal(88, enemy.CurrentHp);
        Assert.Equal(3, enemy.Statuses.GetStacks(StatusType.Blight));

        // Tick 40 (2.0s): 3 Blight stacks * 3 Flux/stack = 9 Flux damage, then decays 1 stack (3 -> 2).
        for (int t = 21; t <= 40; t++)
        {
            tickService.StepTick(battle);
        }

        Assert.Equal(79, enemy.CurrentHp);
        Assert.Equal(2, enemy.Statuses.GetStacks(StatusType.Blight));
    }

    [Fact]
    public void SwarmTierOneSummonsBoneDroneOnNonDroneAllyDeathUpToCapTwoPerPulse()
    {
        var swarmHeroId = new UnitDefId("chitin_reaver");
        var allyUnitId = new UnitDefId("breach_ally");
        Dictionary<UnitDefId, UnitDefinition> units = CreateBaseUnitCatalog();
        units[CommanderUnitId] = units[CommanderUnitId] with { Traits = [UnitTrait.Swarm] };
        units[swarmHeroId] = CreateUnitDef(swarmHeroId, UnitClass.Champion, CreateStats(maxHp: 100), traits: [UnitTrait.Swarm]);
        units[allyUnitId] = CreateUnitDef(allyUnitId, UnitClass.Champion, CreateStats(maxHp: 50), traits: null);

        var cSwarm = new CardDefinition(new CardDefId("c_swarm"), "Swarm", "Desc", CardType.Unit, 1, CardTargetRule.DeployOrPromoteHex, DeployUnitDefId: swarmHeroId);
        var cAlly = new CardDefinition(new CardDefId("c_ally"), "Ally", "Desc", CardType.Unit, 1, CardTargetRule.DeployOrPromoteHex, DeployUnitDefId: allyUnitId);

        var cards = new List<CardInstance>
        {
            new(new CardInstanceId(1), cSwarm),
            new(new CardInstanceId(2), cAlly),
            new(new CardInstanceId(3), cAlly),
            new(new CardInstanceId(4), cAlly),
            new(new CardInstanceId(5), cAlly)
        };

        BattleAggregate battle = CreateBattle(cards: cards, unitCatalog: units);
        battle.BeginCommandPhase();

        var cardPlay = new CardPlayService(new AbilityEffectRegistry());
        cardPlay.PlayCard(battle, battle.Deck.Hand.First(c => c.Definition.Id == cSwarm.Id).Id, HexCoord.FromOffset(1, 2));

        List<UnitId> disposableAllies = [];
        HexCoord[] slots = [HexCoord.FromOffset(1, 1), HexCoord.FromOffset(1, 3), HexCoord.FromOffset(2, 2), HexCoord.FromOffset(2, 1)];
        for (int i = 0; i < 4; i++)
        {
            CardInstance allyCard = battle.Deck.Hand.First(c => c.Definition.Id == cAlly.Id);
            disposableAllies.Add(cardPlay.PlayCard(battle, allyCard.Id, slots[i]).AffectedUnitId!.Value);
        }

        Assert.Equal(1, TraitSynergyService.GetTier(battle.ActivePlayerTraits, UnitTrait.Swarm));
        Assert.Equal(2, TraitSynergyService.GetSwarmDeathDroneCapPerPulse(battle.ActivePlayerTraits));

        battle.BeginClashPulse(BattleAggregate.DefaultPulseDurationTicks);

        // 1st non-drone ally death -> summons Bone Drone #1.
        battle.DealDamage(null, disposableAllies[0], 500, DamageType.True);
        Assert.Equal(1, battle.GetAliveUnits(Faction.Player).Count(u => u.Definition.Id == BoneDroneId));

        // 2nd non-drone ally death -> summons Bone Drone #2.
        battle.DealDamage(null, disposableAllies[1], 500, DamageType.True);
        Assert.Equal(2, battle.GetAliveUnits(Faction.Player).Count(u => u.Definition.Id == BoneDroneId));

        // 3rd non-drone ally death in the SAME pulse -> cap 2 reached, NO 3rd Bone Drone summoned!
        battle.DealDamage(null, disposableAllies[2], 500, DamageType.True);
        Assert.Equal(2, battle.GetAliveUnits(Faction.Player).Count(u => u.Definition.Id == BoneDroneId));

        // Next pulse resets the per-pulse cap, AND dying Bone Drone itself must NEVER summon another Bone Drone.
        battle.EndClashPulse();
        battle.BeginClashPulse(BattleAggregate.DefaultPulseDurationTicks);

        Unit existingDrone = battle.GetAliveUnits(Faction.Player).First(u => u.Definition.Id == BoneDroneId);
        battle.DealDamage(null, existingDrone.Id, 500, DamageType.True);
        Assert.Equal(1, battle.GetAliveUnits(Faction.Player).Count(u => u.Definition.Id == BoneDroneId));

        // Non-drone ally death in Pulse 2 DOES summon a new Bone Drone!
        battle.DealDamage(null, disposableAllies[3], 500, DamageType.True);
        Assert.Equal(2, battle.GetAliveUnits(Faction.Player).Count(u => u.Definition.Id == BoneDroneId));
    }

    [Fact]
    public void OrderCardWithExhaustsOnPlayMovesToExhaustedPileInsteadOfDiscardPile()
    {
        var exhaustingOrderDef = new CardDefinition(
            new CardDefId("c_exhaust_order"),
            "Final Decree",
            "Deal 10 Flux damage and exhaust.",
            CardType.Order,
            EnergyCost: 1,
            CardTargetRule.AnyEnemy,
            OrderEffects: [new EffectSpec("damage_target", Amount: 10)],
            ExhaustsOnPlay: true);
        var normalOrderDef = new CardDefinition(
            new CardDefId("c_normal_order"),
            "Pulse Ping",
            "Deal 5 Flux damage.",
            CardType.Order,
            EnergyCost: 1,
            CardTargetRule.AnyEnemy,
            OrderEffects: [new EffectSpec("damage_target", Amount: 5)]);

        var exhaustingCard = new CardInstance(new CardInstanceId(1), exhaustingOrderDef);
        var normalCard = new CardInstance(new CardInstanceId(2), normalOrderDef);

        BattleAggregate battle = CreateBattle(cards: [exhaustingCard, normalCard]);
        battle.BeginCommandPhase();

        Unit enemy = battle.GetAliveUnits(Faction.Enemy)[0];
        HexCoord enemyPos = battle.Grid.GetUnitPosition(enemy.Id)!.Value;
        var cardPlay = new CardPlayService(new AbilityEffectRegistry());

        CardPlayOutcome exhaustOutcome = cardPlay.PlayCard(battle, exhaustingCard.Id, enemyPos);
        Assert.True(exhaustOutcome.Succeeded);
        Assert.Single(battle.Deck.ExhaustedPile);
        Assert.Equal(exhaustingCard.Id, battle.Deck.ExhaustedPile[0].Id);
        Assert.Empty(battle.Deck.DiscardPile);

        CardPlayOutcome normalOutcome = cardPlay.PlayCard(battle, normalCard.Id, enemyPos);
        Assert.True(normalOutcome.Succeeded);
        Assert.Single(battle.Deck.ExhaustedPile);
        Assert.Single(battle.Deck.DiscardPile);
        Assert.Equal(normalCard.Id, battle.Deck.DiscardPile[0].Id);
    }
}
