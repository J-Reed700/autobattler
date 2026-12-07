using System.Globalization;
using AstralBreach.Application.Ports;
using AstralBreach.Application.Snapshots;
using AstralBreach.Client.Presentation;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Client.Scenes.UI.Deck;

/// <summary>Maps the deck to its tiles on the deck tab.</summary>
internal static class DeckCardsMapper
{
    /// <summary>The tiles of the deck's cards that <paramref name="state"/>'s filter admits, in the deck's order.</summary>
    /// <exception cref="KeyNotFoundException">A card deploys a unit, or carries a gear module, the catalog lacks.</exception>
    public static IReadOnlyList<DeckCardTileModel> Map(DeckViewerState state)
    {
        ArgumentNullException.ThrowIfNull(state);
        DeckViewerSource source = state.Source;
        RunInventorySnapshot inventory = source.Run.Inventory;
        return
        [
            .. inventory.Deck
                .Where(card => Admits(state.Filter, card.Definition.Play.CardType))
                .Select(card => Tile(card, state.Selection.Armed, inventory.MaxItemsPerUnit, source.Catalog))
        ];
    }

    /// <summary>Whether <paramref name="filter"/> shows a card of <paramref name="type"/>.</summary>
    public static bool Admits(DeckFilter filter, CardType type) => filter switch
    {
        DeckFilter.All => true,
        DeckFilter.Unit => type == CardType.Unit,
        DeckFilter.Banner => type == CardType.Banner,
        DeckFilter.Order => type == CardType.Order,
        DeckFilter.Augment => type == CardType.Augment,
        _ => throw new ArgumentOutOfRangeException(nameof(filter), filter, "Not a deck filter.")
    };

    private static DeckCardTileModel Tile(RunCardSnapshot card, StashPick? armed, int slots, IContentCatalog catalog)
    {
        CardDefinition definition = card.Definition;
        int upgradeLevel = card.Loadout.UpgradeLevel;
        return new DeckCardTileModel(
            new DeckCardLook(definition.Play.CardType, definition.Rarity, card.IsHero),
            Badges(card),
            Art(card, catalog),
            CardNameText.WithUpgrade(definition.Name, upgradeLevel),
            definition.Description,
            Enchantment(card.Loadout.Enchantment),
            card.Loadout.Gear.CanCarryItems ? Gear(card, armed, slots, catalog) : null);
    }

    private static DeckCardBadges Badges(RunCardSnapshot card)
    {
        CardRarity rarity = card.Definition.Rarity;
        int upgradeLevel = card.Loadout.UpgradeLevel;
        string baseType = BadgeText.For(card.Definition.Play.CardType);
        string type = CardStartingTierText.PromotedBadge(card.Loadout.StartingTier) is { } stars
            ? $"{baseType} · {stars}"
            : baseType;
        return new DeckCardBadges(
            CardCostText.For(card.Cost),
            type,
            BadgeText.ForCardRarity(rarity),
            upgradeLevel > 0 ? string.Create(CultureInfo.InvariantCulture, $"+{upgradeLevel}") : null);
    }

    // A card that deploys a unit shows the unit; any other card shows a banner of its own art.
    private static DeckCardArtModel Art(RunCardSnapshot card, IContentCatalog catalog)
    {
        CardDefinition definition = card.Definition;
        if (definition.Play.DeployUnitDefId is not UnitDefId unit)
        {
            return new DeckCardArtModel(
                new CardArtSubject(definition.Play.CardType, DeployUnit: null, definition.Name, definition.Description),
                Unit: null);
        }

        DeckUnitStatsModel stats = Stats(catalog.GetUnit(unit), card.Loadout.UpgradeLevel);
        return new DeckCardArtModel(Banner: null, new DeckUnitInsetModel(unit, card.Loadout.StartingStage, stats));
    }

    private static DeckUnitStatsModel Stats(UnitDefinition unit, int upgradeLevel)
    {
        UnitStats stats = unit.BaseStats.WithCardUpgradeBonus(upgradeLevel);
        return new DeckUnitStatsModel(
            string.Create(CultureInfo.InvariantCulture, $"HP {stats.MaxHp}  ·  ATK {stats.Offense.Attack}"),
            string.Create(CultureInfo.InvariantCulture, $"FLX {stats.Offense.Flux}  ·  ARM {stats.Armor}  ·  RNG {stats.Range}"));
    }

    private static DeckEnchantmentModel? Enchantment(CardEnchantmentDefinition? enchantment)
    {
        if (enchantment is null || string.IsNullOrEmpty(enchantment.Name))
        {
            return null;
        }

        string? description = string.IsNullOrEmpty(enchantment.Description) ? null : enchantment.Description;
        return new DeckEnchantmentModel(EnchantmentBadgeText.For(enchantment.Name), description);
    }

    private static CardGearModel Gear(RunCardSnapshot card, StashPick? armed, int slots, IContentCatalog catalog)
    {
        int carried = card.Loadout.Gear.EquippedItemIds.Count;
        string header = string.Create(CultureInfo.InvariantCulture, $"GEAR SLOTS  {carried}/{slots}");
        return GearMapper.Card(card, header, armed, catalog);
    }
}
