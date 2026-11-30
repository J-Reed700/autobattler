using AstralBreach.Domain.Content;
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
            CommanderUnitId,
            "Kael",
            "Breach Captain",
            "vanguard",
            "Test commander.",
            StartingRelicId,
            starterDeck);

    public static UnitDefinition CommanderUnit(int maxHp) =>
        new(
            CommanderUnitId,
            "Kael",
            UnitClass.Commander,
            MovementArchetype.Vanguard,
            TargetingPriority.Nearest,
            new UnitStats(maxHp, 12, 10, 1.0, 2, 100, 10.0, 0.0, 1.5, 0.0, 1, 12),
            Reforming: false, InnateTriggers: []);

    public static IReadOnlyList<CardDefinition> CardPool() =>
    [
        new CardDefinition(UnitCardId, "Trooper", "Deploy trooper", CardType.Unit, 1, CardTargetRule.DeployOrPromoteHex, DeployUnitDefId: new UnitDefId("u_trooper"), FactionTag: "vanguard", Rarity: CardRarity.Starter),
        new CardDefinition(BannerCardId, "Aegis Banner", "Deploy banner", CardType.Banner, 1, CardTargetRule.EmptyDeployHex, DeployUnitDefId: new UnitDefId("u_banner"), FactionTag: "vanguard", Rarity: CardRarity.Common),
        new CardDefinition(OrderCardId, "Tactical Strike", "Order", CardType.Order, 1, CardTargetRule.AnyEnemy, FactionTag: "vanguard", Rarity: CardRarity.Starter),
        new CardDefinition(AugmentCardId, "Reactive Shell", "Augment", CardType.Augment, 1, CardTargetRule.AnyAlly, AugmentDefId: new AugmentDefId("aug_shell"), FactionTag: FactionTags.Neutral, Rarity: CardRarity.Common),
        new CardDefinition(new CardDefId("card_common_1"), "Skirmisher", "Deploy skirmisher", CardType.Unit, 1, CardTargetRule.DeployOrPromoteHex, DeployUnitDefId: new UnitDefId("u_skirmisher"), FactionTag: "vanguard", Rarity: CardRarity.Common),
        new CardDefinition(new CardDefId("card_common_2"), "Pulse Surge", "Order", CardType.Order, 1, CardTargetRule.AnyAlly, FactionTag: FactionTags.Neutral, Rarity: CardRarity.Common),
        new CardDefinition(new CardDefId("card_rare_1"), "Solar Lance", "Rare Order", CardType.Order, 2, CardTargetRule.AnyEnemy, FactionTag: "vanguard", Rarity: CardRarity.Rare),
        new CardDefinition(new CardDefId("card_common_3"), "Bulwark Guard", "Unit", CardType.Unit, 2, CardTargetRule.DeployOrPromoteHex, DeployUnitDefId: new UnitDefId("u_guard"), FactionTag: FactionTags.Neutral, Rarity: CardRarity.Common),
        new CardDefinition(new CardDefId("card_common_4"), "Beacon Ward", "Banner", CardType.Banner, 1, CardTargetRule.EmptyDeployHex, DeployUnitDefId: new UnitDefId("u_ward"), FactionTag: "vanguard", Rarity: CardRarity.Common)
    ];

    /// <summary>The cards of <paramref name="commander"/>'s starter deck as starter cards, which are never offered, for a test with a pool of its own.</summary>
    public static IEnumerable<CardDefinition> StarterDeckCards(CommanderDefinition commander) =>
        CardPool().Where(card => commander.StarterDeckCardIds.Contains(card.Id)).Select(static card => card with { Rarity = CardRarity.Starter });

    public static IReadOnlyList<RelicDefinition> RelicPool()
    {
        TriggerDefinition dummyTrigger = RelicTrigger();
        return
        [
            new RelicDefinition(StartingRelicId, "Starter Core", "Starter", "vanguard", dummyTrigger, RelicRarity.Starter),
            new RelicDefinition(new RelicDefId("relic_pool_1"), "Alloy Plating", "Common", "vanguard", dummyTrigger, RelicRarity.Common),
            new RelicDefinition(new RelicDefId("relic_pool_2"), "Flux Capacitor", "Rare", FactionTags.Neutral, dummyTrigger, RelicRarity.Rare),
            new RelicDefinition(new RelicDefId("relic_pool_3"), "Void Lens", "Common", FactionTags.Neutral, dummyTrigger, RelicRarity.Common)
        ];
    }

    /// <summary>The relic pool plus two Boss relics and a Rare, so an act transition has a full choice of relics.</summary>
    public static IReadOnlyList<RelicDefinition> CampaignRelicPool()
    {
        TriggerDefinition dummyTrigger = RelicTrigger();
        return
        [
            .. RelicPool(),
            new RelicDefinition(BossRelic1Id, "Boss Crown", "Boss", FactionTags.Neutral, dummyTrigger, RelicRarity.Boss),
            new RelicDefinition(BossRelic2Id, "Boss Reactor", "Boss", FactionTags.Neutral, dummyTrigger, RelicRarity.Boss),
            new RelicDefinition(new RelicDefId("relic_rare_extra"), "Rare Prism", "Rare", FactionTags.Neutral, dummyTrigger, RelicRarity.Rare)
        ];
    }

    /// <summary>One item of each rarity a room can offer.</summary>
    public static IReadOnlyList<ItemDefinition> ItemPool() =>
    [
        new ItemDefinition(new ItemDefId("item_a"), "Arc Core", "Bonus attack", ItemRarity.Common, BonusAttack: 4),
        new ItemDefinition(new ItemDefId("item_b"), "Aegis Matrix", "Bonus shield", ItemRarity.Rare, StartingShield: 15),
        new ItemDefinition(new ItemDefId("item_c"), "Singularity Coil", "Mythic boost", ItemRarity.Mythic, BonusFlux: 12)
    ];

    /// <summary>Content of <paramref name="commander"/> with a unit of <see cref="StartingMaxHp"/>, the card and relic pools, on <paramref name="map"/>.</summary>
    public static TestContent Content(CommanderDefinition commander, ActMap map) => Content(commander, map, StartingMaxHp);

    /// <summary>Content of <paramref name="commander"/> with a unit of <paramref name="maxHp"/>, the card and relic pools, on <paramref name="map"/>.</summary>
    public static TestContent Content(CommanderDefinition commander, ActMap map, int maxHp) =>
        TestContent.ForRun(commander, CommanderUnit(maxHp), CardPool(), RelicPool(), map) with
        {
            Enchantments = new Dictionary<EnchantmentDefId, CardEnchantmentDefinition> { [EnchantmentId] = new(EnchantmentId, "Reactive", "Test.") }
        };

    private static TriggerDefinition RelicTrigger() =>
        new(new AugmentDefId("aug_relic"), "Relic Trigger", "Trigger", "PulseStarted", TriggerPriority.Relic, false, false, []);
}
