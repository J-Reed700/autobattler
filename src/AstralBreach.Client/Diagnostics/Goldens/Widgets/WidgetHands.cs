using AstralBreach.Application.Ports;
using AstralBreach.Application.Services;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Client.Diagnostics.Goldens.Widgets;

/// <summary>
/// Four seeded battles whose six-card decks are drawn whole into the opening hand, so between them the hands hold
/// every kind of card a hand shows: unit, order, augment with and without a slot, banner, X-cost plain and upgraded,
/// Ember cost, Ember granted, Heroic, legendary hero, reforming, every target rule a card carries, and an upgrade, an
/// enchantment and items, alone and together.
/// </summary>
internal static class WidgetHands
{
    private const string Commander = "vaelis";
    private const string Encounter = "enc_01_skirmish";

    /// <summary>Orders that pay in Energy, Ember or both, a geared unit, a slotted augment and a banner.</summary>
    public static WidgetBattle Payments(IContentCatalog catalog) => Battle(catalog, 0x5A11D001UL,
    [
        Plain("card_forge_stoke_bellows"),
        Plain("card_hammer_of_dawn"),
        new BattleDeckCard(new CardDefId("card_aegis_bulwark"), UpgradeLevel: 1, PromotionTiers.Base, new EnchantmentDefId("ench_vampiric"), [new ItemDefId("item_aegis_core")]),
        Plain("card_astral_nova"),
        Plain("card_arm_starforged_glaive"),
        Plain("card_hardlight_pylon"),
    ]);

    /// <summary>A legendary hero, a Heroic order, a reforming unit and the commander, unit and hex target rules.</summary>
    public static WidgetBattle Heroes(IContentCatalog catalog) => Battle(catalog, 0x5A11D002UL,
    [
        Plain("card_seraphina_solar_vanguard"),
        Plain("card_orbital_barrage"),
        Plain("card_phase_step"),
        Plain("card_solar_flare"),
        Plain("card_aegis_dome"),
        Plain("card_bone_drone"),
    ]);

    /// <summary>An unslotted augment, an Ember-cost hero unit, an upgraded X-cost, Ember granted, an enchantment and items.</summary>
    public static WidgetBattle Loadouts(IContentCatalog catalog) => Battle(catalog, 0x5A11D003UL,
    [
        Plain("card_hardlight_link"),
        Plain("card_forge_hyperion_dreadnought"),
        new BattleDeckCard(new CardDefId("card_bastion_protocol"), UpgradeLevel: 1, PromotionTiers.Base, EnchantmentId: null, EquippedItemIds: []),
        Plain("card_celestial_hoard"),
        new BattleDeckCard(new CardDefId("card_flux_battery"), UpgradeLevel: 0, PromotionTiers.Base, new EnchantmentDefId("ench_bastion"), []),
        new BattleDeckCard(new CardDefId("card_railgunner"), UpgradeLevel: 0, PromotionTiers.Base, EnchantmentId: null, [new ItemDefId("item_vampiric_fang"), new ItemDefId("item_thorns_carapace")]),
    ]);

    /// <summary>The other augment slots, an ally and an enemy order, a unit that grants Ember and an ally order with an Ember cost.</summary>
    public static WidgetBattle Armory(IContentCatalog catalog) => Battle(catalog, 0x5A11D004UL,
    [
        Plain("card_arm_gilded_plate"),
        Plain("card_arm_solar_aura_core"),
        Plain("card_ritual_sacrifice"),
        Plain("card_siphon_surge"),
        Plain("card_forge_sunblade_duelist"),
        Plain("card_forge_masterwork_temper"),
    ]);

    private static BattleDeckCard Plain(string cardId) => BattleDeckCard.Unmodified(new CardDefId(cardId));

    private static WidgetBattle Battle(IContentCatalog catalog, ulong seed, IReadOnlyList<BattleDeckCard> deck) =>
        WidgetBattle.Create(catalog, Commander, Encounter, deck, seed);
}
