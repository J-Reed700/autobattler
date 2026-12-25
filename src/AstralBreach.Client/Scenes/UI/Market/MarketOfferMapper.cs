using AstralBreach.Application.Ports;
using AstralBreach.Application.Snapshots;
using AstralBreach.Client.Presentation;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Client.Scenes.UI.Market;

/// <summary>Turns the market's offers into their tiles, each priced as the shop says the run can or can't pay.</summary>
internal sealed class MarketOfferMapper
{
    private readonly IContentCatalog _catalog;

    /// <summary>Maps offers with their content from <paramref name="catalog"/>.</summary>
    public MarketOfferMapper(IContentCatalog catalog)
    {
        ArgumentNullException.ThrowIfNull(catalog);
        _catalog = catalog;
    }

    /// <summary>The tile of the schematic <paramref name="offer"/> offers.</summary>
    /// <exception cref="KeyNotFoundException">The catalog lacks the schematic's card.</exception>
    public MarketCardOfferModel Card(ShopCardOfferSnapshot offer)
    {
        ArgumentNullException.ThrowIfNull(offer);
        CardDefinition card = _catalog.GetCard(offer.Card.CardDefId);
        CardType type = card.Play.CardType;
        string baseType = BadgeText.For(type);
        string typeBadge = CardStartingTierText.WithBadge(baseType, offer.Card.StartingTier);
        return new MarketCardOfferModel(
            offer.OfferIndex,
            type,
            card.Rarity,
            offer.IsExotic,
            new MarketCardBadgesModel(
                offer.Card.Cost,
                offer.Card.Cost.IsBelowPrintedCost,
                offer.IsExotic ? Faction(card) : null,
                BadgeText.ForCardRarity(card.Rarity),
                typeBadge),
            new MarketCardFaceModel(
                new CardArtSubject(type, card.Play.DeployUnitDefId, card.ArtKind, offer.Card.StartingStage),
                CardNameText.WithUpgrade(card.Name, offer.Card.UpgradeLevel),
                offer.Card.UpgradeLevel > 0,
                card.Description),
            Price(offer.Price, offer.IsPurchased));
    }

    /// <summary>The tile of the gear module <paramref name="offer"/> offers.</summary>
    /// <exception cref="KeyNotFoundException">The catalog lacks the gear module.</exception>
    public MarketGearOfferModel Gear(ShopItemOfferSnapshot offer)
    {
        ArgumentNullException.ThrowIfNull(offer);
        ItemDefinition item = _catalog.GetItem(offer.ItemDefId);
        return new MarketGearOfferModel(
            offer.OfferIndex,
            item.Rarity,
            new MarketEmblemFaceModel(item.Name, item.Description, BadgeText.For(item.Rarity), ArtOf(item)),
            Price(offer.Price, offer.IsPurchased));
    }

    /// <summary>The tile of the relic <paramref name="offer"/> offers.</summary>
    /// <exception cref="KeyNotFoundException">The catalog lacks the relic.</exception>
    public MarketRelicOfferModel Relic(ShopRelicOfferSnapshot offer)
    {
        ArgumentNullException.ThrowIfNull(offer);
        RelicDefinition relic = _catalog.GetRelic(offer.RelicDefId);
        return new MarketRelicOfferModel(
            offer.OfferIndex,
            relic.Rarity,
            new MarketEmblemFaceModel(relic.Name, relic.Description, BadgeText.For(relic.Rarity), ArtOf(relic)),
            Price(offer.Price, offer.IsPurchased));
    }

    private static CardArtKind ArtOf(ItemDefinition item) =>
        item.ArtKind ?? throw new InvalidOperationException($"Item '{item.Id.Value}' has no art kind.");

    private static CardArtKind ArtOf(RelicDefinition relic) =>
        relic.ArtKind ?? throw new InvalidOperationException($"Relic '{relic.Id.Value}' has no art kind.");

    // An exotic schematic names its faction.
    private static MarketFactionBadgeModel Faction(CardDefinition card) =>
        new(FactionText.FullName(card.FactionTag), card.FactionTag);

    private static MarketOfferPriceModel Price(ShopPriceSnapshot price, bool sold)
    {
        bool affordable = !sold && price.IsAffordable;
        MarketOfferState state = sold ? MarketOfferState.Sold
            : affordable ? MarketOfferState.Available
            : MarketOfferState.OutOfReach;
        return new MarketOfferPriceModel(state, VoidMarketText.OfferPrice(price.Amount, sold), VoidMarketText.BuyButton(sold, affordable));
    }
}
