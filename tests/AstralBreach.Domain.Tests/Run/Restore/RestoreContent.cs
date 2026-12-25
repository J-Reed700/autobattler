using AstralBreach.Domain.Content;
using AstralBreach.Domain.Content.Stats;
using AstralBreach.Domain.Primitives;
using AstralBreach.Domain.Run;
using AstralBreach.TestSupport;

namespace AstralBreach.Domain.Tests.Run.Restore;

/// <summary>
/// The content <see cref="RestoreFixture"/>'s runs are played with and restored against: a commander with a full
/// starter deck of units, orders and banners, its faction's cards of each kind and rarity, another faction's cards for
/// the Void Market's exotic offer, relics of every rarity, items, an enchantment, cosmetics, and the encounters and
/// events the maps are generated from.
/// </summary>
internal static class RestoreContent
{
    public const FactionTag Faction = FactionTag.Aegis;

    public static readonly CardDefId StarterUnit = new("card_trooper");
    public static readonly CardDefId StarterOrder = new("card_strike");
    public static readonly CardDefId StarterBanner = new("card_rally");
    public static readonly CardDefId FactionUnit = new("card_lancer");
    public static readonly CardDefId ExoticCard = new("card_hexer");
    public static readonly RelicDefId StartingRelic = new("relic_starter");
    public static readonly RelicDefId BossRelic = new("relic_boss_a");
    public static readonly ItemDefId Item = new("item_plating");
    public static readonly EnchantmentDefId Enchantment = new("ench_reactive");

    public static readonly CommanderDefinition Commander = new(
        new CommanderDefId("cmd_vanguard"),
        0,
        new UnitDefId("unit_cmd_vanguard"),
        "Kael",
        Faction,
        new CommanderBlurb("Breach Captain", "Test commander."),
        new StartingKit(
            StartingRelic,
            [.. Enumerable.Repeat(StarterUnit, 4), .. Enumerable.Repeat(StarterOrder, 4), .. Enumerable.Repeat(StarterBanner, 4)]));

    public static readonly UnitDefinition CommanderUnit = new(
        Commander.UnitDefId,
        "Kael",
        new UnitProfile(UnitClass.Commander, MovementArchetype.Vanguard, TargetingPriority.Nearest, Traits: [], Footprint: UnitFootprint.Single),
        new UnitStats(100, new UnitOffense(12, 10, 1.0, 0.0, 1.5), 2, new UnitMana(100, 10.0), 0.0, 1, 12),
        Reforming: false,
        new UnitKit(InnateTriggers: []));

    public static IReadOnlyList<CardDefinition> Cards { get; } =
    [
        CardOf(StarterUnit, CardType.Unit, CardRarity.Starter),
        CardOf(StarterOrder, CardType.Order, CardRarity.Starter),
        CardOf(StarterBanner, CardType.Banner, CardRarity.Starter),
        CardOf(FactionUnit, CardType.Unit, CardRarity.Common),
        CardOf(new CardDefId("card_sentinel"), CardType.Unit, CardRarity.Rare),
        CardOf(new CardDefId("card_warlord"), CardType.Unit, CardRarity.Heroic),
        CardOf(new CardDefId("card_volley"), CardType.Order, CardRarity.Common),
        CardOf(new CardDefId("card_bulwark"), CardType.Order, CardRarity.Rare),
        CardOf(new CardDefId("card_standard"), CardType.Banner, CardRarity.Common),
        CardOf(ExoticCard, CardType.Unit, CardRarity.Common) with { FactionTag = FactionTag.Chrono },
        CardOf(new CardDefId("card_ward"), CardType.Order, CardRarity.Rare) with { FactionTag = FactionTag.Aegis }
    ];

    public static IReadOnlyList<RelicDefinition> Relics { get; } =
    [
        RelicOf(StartingRelic, RelicRarity.Starter),
        RelicOf(new RelicDefId("relic_found"), RelicRarity.Common),
        RelicOf(new RelicDefId("relic_other"), RelicRarity.Common),
        RelicOf(new RelicDefId("relic_rare"), RelicRarity.Rare),
        RelicOf(BossRelic, RelicRarity.Boss),
        RelicOf(new RelicDefId("relic_boss_b"), RelicRarity.Boss),
        RelicOf(new RelicDefId("relic_boss_c"), RelicRarity.Boss)
    ];

    public static IReadOnlyList<ItemDefinition> Items { get; } =
    [
        new(Item, "Plating", "Armor.", ItemRarity.Common, new StatModifier { MaxHp = 10 }),
        new(new ItemDefId("item_scope"), "Scope", "Aim.", ItemRarity.Common, new StatModifier { Attack = 2 }),
        new(new ItemDefId("item_core"), "Core", "Flux.", ItemRarity.Rare, new StatModifier { Flux = 3 }),
        new(new ItemDefId("item_halo"), "Halo", "Armor.", ItemRarity.Mythic, new StatModifier { Armor = 4 })
    ];

    public static IReadOnlyList<HeroCosmeticDefinition> Cosmetics { get; } =
    [
        TestCosmetics.InStyle("cos_crown", CosmeticStyle.HaloTorus).Named("Crown").OfRarity(CosmeticRarity.Uncommon),
        TestCosmetics.InStyle("cos_aura", CosmeticStyle.CoronaRings).Named("Aura").OfRarity(CosmeticRarity.Mythic)
            .InSet(CosmeticSetId.EclipseSolstice).UnlockedBy(new BattleTrophyUnlock(TrophyTier.ActBoss))
    ];

    /// <summary>A skirmish pair, an elite and a boss for each act, as the generator draws them.</summary>
    public static IReadOnlyList<EncounterDefinition> Encounters { get; } =
    [
        .. Enumerable.Range(1, RunActs.Total).SelectMany(static act => new EncounterDefinition[]
        {
            new(new EncounterDefId($"enc_a{act}_skirmish_1"), "Skirmish", [], BattlefieldLayout.Standard7x6, EncounterTier.Skirmish, act),
            new(new EncounterDefId($"enc_a{act}_skirmish_2"), "Skirmish", [], BattlefieldLayout.Standard7x6, EncounterTier.Skirmish, act),
            new(new EncounterDefId($"enc_a{act}_elite"), "Elite", [], BattlefieldLayout.Standard7x6, EncounterTier.Elite, act),
            new(new EncounterDefId($"enc_a{act}_boss"), "Boss", [], BattlefieldLayout.Standard7x6, EncounterTier.Boss, act)
        })
    ];

    /// <summary>Events whose only choice changes nothing, so passing a shrine leaves the run as it was.</summary>
    public static IReadOnlyList<AnomalyEventDefinition> Events { get; } =
    [
        new(new AnomalyEventDefId("evt_altar"), "Altar", "An altar.", [new AnomalyChoiceDefinition("Leave", "You move on.")]),
        new(new AnomalyEventDefId("evt_obelisk"), "Obelisk", "An obelisk.", [new AnomalyChoiceDefinition("Leave", "You move on.")])
    ];

    /// <summary>The content above, with a stand-in for any other encounter or event <paramref name="maps"/> name.</summary>
    public static TestContent For(params ActMap[] maps) => Holding(Cards, maps);

    /// <summary>The content above with only <paramref name="cards"/> for its cards, and a stand-in for any other encounter or event <paramref name="maps"/> name.</summary>
    public static TestContent Holding(IEnumerable<CardDefinition> cards, params ActMap[] maps) => new TestContent(Commander, maps)
    {
        Cards = cards.ToDictionary(static card => card.Id),
        Relics = Relics.ToDictionary(static relic => relic.Id),
        Items = Items.ToDictionary(static item => item.Id),
        Enchantments = new Dictionary<EnchantmentDefId, CardEnchantmentDefinition> { [Enchantment] = new(Enchantment, "Reactive", "Test.") },
        Cosmetics = Cosmetics.ToDictionary(static cosmetic => cosmetic.Id)
    }.WithEncounters(Encounters).WithEvents(Events);

    private static CardDefinition CardOf(CardDefId id, CardType type, CardRarity rarity) =>
        new(
            id,
            id.Value,
            "Test card.",
            FactionTag: Faction,
            new CardCost(1),
            new CardPlay(type, type == CardType.Order ? CardTargetRule.AnyEnemy : CardTargetRule.EmptyDeployHex),
            Rarity: rarity);

    private static RelicDefinition RelicOf(RelicDefId id, RelicRarity rarity) =>
        new(id, id.Value, "Relic.", Faction, Trigger: null, rarity);
}
