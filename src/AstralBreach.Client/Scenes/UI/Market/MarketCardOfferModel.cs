using AstralBreach.Domain.Primitives;

namespace AstralBreach.Client.Scenes.UI.Market;

/// <summary>A schematic on offer, as its tile shows it.</summary>
/// <param name="OfferIndex">The offer's index in the shop, which its button buys.</param>
/// <param name="Type">The card's type, which colors its art banner and type badge.</param>
/// <param name="Rarity">The card's rarity, which colors its rarity badge and, unless it's exotic, its tile's accent.</param>
/// <param name="Exotic">Whether the schematic comes from outside the commander's faction, which shows its EXOTIC badge.</param>
/// <param name="Badges">The badges along the top of the tile.</param>
/// <param name="Face">The card's art, name and description.</param>
/// <param name="Price">The offer's price and button.</param>
internal sealed record MarketCardOfferModel(
    int OfferIndex,
    CardType Type,
    CardRarity Rarity,
    bool Exotic,
    MarketCardBadgesModel Badges,
    MarketCardFaceModel Face,
    MarketOfferPriceModel Price);
