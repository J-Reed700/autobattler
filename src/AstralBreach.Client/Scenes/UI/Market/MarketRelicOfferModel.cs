using AstralBreach.Domain.Primitives;

namespace AstralBreach.Client.Scenes.UI.Market;

/// <summary>An Astral Relic on offer, as its tile shows it.</summary>
/// <param name="OfferIndex">The offer's index in the shop, which its button buys.</param>
/// <param name="Rarity">The relic's rarity, which colors its tile.</param>
/// <param name="Face">The relic's name, description and rarity badge.</param>
/// <param name="Price">The offer's price and button.</param>
internal sealed record MarketRelicOfferModel(int OfferIndex, RelicRarity Rarity, MarketEmblemFaceModel Face, MarketOfferPriceModel Price);
