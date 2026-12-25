using AstralBreach.Domain.Content;
using AstralBreach.Domain.Events;
using AstralBreach.Domain.Content.Stats;
using AstralBreach.Domain.Primitives;
using AstralBreach.Domain.Run;

namespace AstralBreach.Domain.Tests.Run;

/// <summary>
/// The content the run aggregate's rooms are played against: a vanguard commander whose starter deck is a unit, a banner,
/// an order and an augment (the unit and the order twice), the cards, relics and items the rooms can offer, and the
/// enchantment the forge applies.
/// </summary>
internal static class VanguardWorld
{
    public const int StartingMaxHp = 100;

    public static readonly RelicDefId StartingRelicId = new("relic_starter");
    public static readonly EnchantmentDefId EnchantmentId = new("ench_reactive");
    public static readonly CardDefId UnitCardId = new("card_unit_trooper");
    public static readonly CardDefId BannerCardId = new("card_banner_aegis");
    public static readonly CardDefId OrderCardId = new("card_order_strike");
    public static readonly CardDefId AugmentCardId = new("card_augment_shell");
    public static readonly RelicDefId BossRelic1Id = new("relic_boss_1");
    public static readonly RelicDefId BossRelic2Id = new("relic_boss_2");

    private static readonly CommanderDefId CommanderId = new("cmd_vanguard");
    private static readonly UnitDefId CommanderUnitId = new("unit_cmd_vanguard");

    /// <summary>The commander with the starter deck of a unit, a banner, an order, an augment, a unit and an order.</summary>
    public static CommanderDefinition Commander() =>
        Commander([UnitCardId, BannerCardId, OrderCardId, AugmentCardId, UnitCardId, OrderCardId]);

    public static CommanderDefinition Commander(IReadOnlyList<CardDefId> starterDeck) =>
        new(
            CommanderId,
            0,
            CommanderUnitId,
            "Kael",
            FactionTag.Aegis,
            new CommanderBlurb("Breach Captain", "Test commander."),
            new StartingKit(StartingRelicId, starterDeck));

    public static UnitDefinition CommanderUnit(int maxHp) =>
        new(
            CommanderUnitId,
            "Kael",
            new UnitProfile(UnitClass.Commander, MovementArchetype.Vanguard, TargetingPriority.Nearest, Traits: [], Footprint: UnitFootprint.Single),
            new UnitStats(maxHp, new UnitOffense(12, 10, 1.0, 0.0, 1.5), 2, new UnitMana(100, 10.0), 0.0, 1, 12),
            Reforming: false,
            new UnitKit(InnateTriggers: []));

    public static IReadOnlyList<CardDefinition> CardPool() =>
    [
        new CardDefinition(UnitCardId, "Trooper", "Deploy trooper", FactionTag: FactionTag.Aegis, new CardCost(1),
            new CardPlay(CardType.Unit, CardTargetRule.DeployOrPromoteHex, new UnitDefId("u_trooper")), Rarity: CardRarity.Starter),
        new CardDefinition(BannerCardId, "Aegis Banner", "Deploy banner", FactionTag: FactionTag.Aegis, new CardCost(1),
            new CardPlay(CardType.Banner, CardTargetRule.EmptyDeployHex, new UnitDefId("u_banner")), Rarity: CardRarity.Common),
        new CardDefinition(OrderCardId, "Tactical Strike", "Order", FactionTag: FactionTag.Aegis, new CardCost(1),
            new CardPlay(CardType.Order, CardTargetRule.AnyEnemy), Rarity: CardRarity.Starter),
        new CardDefinition(AugmentCardId, "Reactive Shell", "Augment", FactionTag.Neutral, new CardCost(1),
            new CardPlay(CardType.Augment, CardTargetRule.AnyAlly, AugmentDefId: new AugmentDefId("aug_shell")), Rarity: CardRarity.Common),
        new CardDefinition(new CardDefId("card_common_1"), "Skirmisher", "Deploy skirmisher", FactionTag: FactionTag.Aegis, new CardCost(1),
            new CardPlay(CardType.Unit, CardTargetRule.DeployOrPromoteHex, new UnitDefId("u_skirmisher")), Rarity: CardRarity.Common),
        new CardDefinition(new CardDefId("card_common_2"), "Pulse Surge", "Order", FactionTag.Neutral, new CardCost(1),
            new CardPlay(CardType.Order, CardTargetRule.AnyAlly), Rarity: CardRarity.Common),
        new CardDefinition(new CardDefId("card_rare_1"), "Solar Lance", "Rare Order", FactionTag: FactionTag.Aegis, new CardCost(2),
            new CardPlay(CardType.Order, CardTargetRule.AnyEnemy), Rarity: CardRarity.Rare),
        new CardDefinition(new CardDefId("card_common_3"), "Bulwark Guard", "Unit", FactionTag.Neutral, new CardCost(2),
            new CardPlay(CardType.Unit, CardTargetRule.DeployOrPromoteHex, new UnitDefId("u_guard")), Rarity: CardRarity.Common),
        new CardDefinition(new CardDefId("card_common_4"), "Beacon Ward", "Banner", FactionTag: FactionTag.Aegis, new CardCost(1),
            new CardPlay(CardType.Banner, CardTargetRule.EmptyDeployHex, new UnitDefId("u_ward")), Rarity: CardRarity.Common)
    ];

    /// <summary>The cards of <paramref name="commander"/>'s starter deck as starter cards, which are never offered, for a test with a pool of its own.</summary>
    public static IEnumerable<CardDefinition> StarterDeckCards(CommanderDefinition commander) =>
        CardPool().Where(card => commander.StartingKit.DeckCardIds.Contains(card.Id)).Select(static card => card with { Rarity = CardRarity.Starter });

    public static IReadOnlyList<RelicDefinition> RelicPool()
    {
        TriggerDefinition dummyTrigger = RelicTrigger();
        return
        [
            new RelicDefinition(StartingRelicId, "Starter Core", "Starter", FactionTag.Aegis, dummyTrigger, RelicRarity.Starter),
            new RelicDefinition(new RelicDefId("relic_pool_1"), "Alloy Plating", "Common", FactionTag.Aegis, dummyTrigger, RelicRarity.Common),
            new RelicDefinition(new RelicDefId("relic_pool_2"), "Flux Capacitor", "Rare", FactionTag.Neutral, dummyTrigger, RelicRarity.Rare),
            new RelicDefinition(new RelicDefId("relic_pool_3"), "Void Lens", "Common", FactionTag.Neutral, dummyTrigger, RelicRarity.Common)
        ];
    }

    /// <summary>The relic pool plus two Boss relics and a Rare, so an act transition has a full choice of relics.</summary>
    public static IReadOnlyList<RelicDefinition> CampaignRelicPool()
    {
        TriggerDefinition dummyTrigger = RelicTrigger();
        return
        [
            .. RelicPool(),
            new RelicDefinition(BossRelic1Id, "Boss Crown", "Boss", FactionTag.Neutral, dummyTrigger, RelicRarity.Boss),
            new RelicDefinition(BossRelic2Id, "Boss Reactor", "Boss", FactionTag.Neutral, dummyTrigger, RelicRarity.Boss),
            new RelicDefinition(new RelicDefId("relic_rare_extra"), "Rare Prism", "Rare", FactionTag.Neutral, dummyTrigger, RelicRarity.Rare)
        ];
    }

    /// <summary>One item of each rarity a room can offer.</summary>
    public static IReadOnlyList<ItemDefinition> ItemPool() =>
    [
        new ItemDefinition(new ItemDefId("item_a"), "Arc Core", "Bonus attack", ItemRarity.Common, new StatModifier { Attack = 4 }),
        new ItemDefinition(new ItemDefId("item_b"), "Aegis Matrix", "Bonus shield", ItemRarity.Rare, Opening: new LoadoutOpening(StartingShield: 15)),
        new ItemDefinition(new ItemDefId("item_c"), "Singularity Coil", "Mythic boost", ItemRarity.Mythic, new StatModifier { Flux = 12 })
    ];

    /// <summary>Content of <paramref name="commander"/> with a unit of <see cref="StartingMaxHp"/>, the card and relic pools (the cards stocking every shop shelf too), on <paramref name="map"/>.</summary>
    public static TestContent Content(CommanderDefinition commander, ActMap map) => Content(commander, map, StartingMaxHp);

    /// <summary>Content of <paramref name="commander"/> with a unit of <paramref name="maxHp"/>, the card and relic pools, on <paramref name="map"/>.</summary>
    public static TestContent Content(CommanderDefinition commander, ActMap map, int maxHp) =>
        TestContent.ForRun(commander, CommanderUnit(maxHp), CardPool(), RelicPool(), map).WithStockedShelves(commander.FactionTag) with
        {
            Enchantments = new Dictionary<EnchantmentDefId, CardEnchantmentDefinition> { [EnchantmentId] = new(EnchantmentId, "Reactive", "Test.") }
        };

    private static TriggerDefinition RelicTrigger() =>
        new(new AugmentDefId("aug_relic"), "Relic Trigger", "Trigger", new TriggerReaction(DomainEventKinds.For<PulseStartedEvent>(), TriggerPriority.Relic, TriggerScope.Any, [], AfterActivations: 1, FireOnce: false), new TriggerAttachment());
}
