using AstralBreach.Application.Ports;
using AstralBreach.Application.Snapshots;
using AstralBreach.Client.Presentation;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Client.Scenes.UI.Market;

/// <summary>
/// Turns the market's offers into their tiles, each priced against the player's Salvage. An offer whose content the
/// catalog lacks is shown by its id, as a Common with no description, and a schematic as a unit.
/// </summary>
internal sealed class MarketOfferMapper
{
    private readonly int _salvage;
    private readonly IContentCatalog _catalog;

    /// <summary>Maps offers priced against <paramref name="salvage"/>, with their content from <paramref name="catalog"/>.</summary>
    public MarketOfferMapper(int salvage, IContentCatalog catalog)
    {
        ArgumentNullException.ThrowIfNull(catalog);
        _salvage = salvage;
        _catalog = catalog;
    }

    public MarketCardOfferModel Card(ShopCardOfferSnapshot offer)
    {
        ArgumentNullException.ThrowIfNull(offer);
        CardDefinition? card = _catalog.Cards.TryGetValue(offer.CardDefId, out CardDefinition? found) ? found : null;
        string name = card?.Name ?? offer.CardDefId.Value;
        string description = card?.Description ?? string.Empty;
        CardType type = card?.Play.CardType ?? CardType.Unit;
        CardRarity rarity = card?.Rarity ?? CardRarity.Common;
        return new MarketCardOfferModel(
            offer.OfferIndex,
            type,
            rarity,
            offer.IsExotic,
            new MarketCardBadgesModel(
                VoidMarketText.OfferCost(offer.Cost),
                card is not null && offer.Cost.IsBelowPrintedCost(card),
                offer.IsExotic ? Faction(card) : null,
                BadgeText.For(rarity),
                BadgeText.For(type)),
            new MarketCardFaceModel(
                new CardArtSubject(type, card?.Play.DeployUnitDefId, name, description),
                CardNameText.WithUpgrade(name, offer.UpgradeLevel),
                offer.UpgradeLevel > 0,
                description),
            Price(offer.Price, offer.IsPurchased));
    }

    public MarketGearOfferModel Gear(ShopItemOfferSnapshot offer)
    {
        ArgumentNullException.ThrowIfNull(offer);
        ItemDefinition? item = _catalog.Items.TryGetValue(offer.ItemDefId, out ItemDefinition? found) ? found : null;
        ItemRarity rarity = item?.Rarity ?? ItemRarity.Common;
        return new MarketGearOfferModel(
            offer.OfferIndex,
            rarity,
            new MarketEmblemFaceModel(item?.Name ?? offer.ItemDefId.Value, item?.Description ?? string.Empty, BadgeText.For(rarity)),
            Price(offer.Price, offer.IsPurchased));
    }

    public MarketRelicOfferModel Relic(ShopRelicOfferSnapshot offer)
    {
        ArgumentNullException.ThrowIfNull(offer);
        RelicDefinition? relic = _catalog.Relics.TryGetValue(offer.RelicDefId, out RelicDefinition? found) ? found : null;
        RelicRarity rarity = relic?.Rarity ?? RelicRarity.Common;
        return new MarketRelicOfferModel(
            offer.OfferIndex,
            rarity,
            new MarketEmblemFaceModel(relic?.Name ?? offer.RelicDefId.Value, relic?.Description ?? string.Empty, BadgeText.For(rarity)),
            Price(offer.Price, offer.IsPurchased));
    }

    // An exotic schematic names its faction, unless the catalog lacks the card or the card has no faction tag.
    private static MarketFactionBadgeModel? Faction(CardDefinition? card) =>
        card is null || string.IsNullOrWhiteSpace(card.FactionTag)
            ? null
            : new MarketFactionBadgeModel(BadgeText.ForFaction(card.FactionTag), card.FactionTag);

    // The shop snapshot doesn't say which offers the player can afford, so the market compares each price with the
    // Salvage.
    private MarketOfferPriceModel Price(int price, bool sold)
    {
        bool affordable = !sold && _salvage >= price;
        MarketOfferState state = sold ? MarketOfferState.Sold
            : affordable ? MarketOfferState.Available
            : MarketOfferState.OutOfReach;
        return new MarketOfferPriceModel(state, VoidMarketText.OfferPrice(price, sold), VoidMarketText.BuyButton(sold, affordable));
    }
}
