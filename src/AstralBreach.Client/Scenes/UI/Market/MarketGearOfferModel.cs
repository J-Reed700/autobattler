using AstralBreach.Domain.Primitives;

namespace AstralBreach.Client.Scenes.UI.Market;

/// <summary>A gear module on offer, as its tile shows it.</summary>
/// <param name="OfferIndex">The offer's index in the shop, which its button buys.</param>
/// <param name="Rarity">The module's rarity, which colors its tile.</param>
/// <param name="Face">The module's name, description and rarity badge.</param>
/// <param name="Price">The offer's price and button.</param>
internal sealed record MarketGearOfferModel(int OfferIndex, ItemRarity Rarity, MarketEmblemFaceModel Face, MarketOfferPriceModel Price);
