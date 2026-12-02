using AstralBreach.Domain.Primitives;
using AstralBreach.Domain.Run;

namespace AstralBreach.Infrastructure.Persistence.RunSaves;

/// <summary>Save-file shape of a <see cref="ShopItemOffer"/>.</summary>
internal sealed class ShopItemOfferDto
{
    public required int OfferIndex { get; init; }
    public required ItemDefId ItemDefId { get; init; }
    public required int Price { get; init; }
    public required bool IsPurchased { get; init; }

    public static ShopItemOfferDto FromDomain(ShopItemOffer offer)
    {
        ArgumentNullException.ThrowIfNull(offer);
        return new ShopItemOfferDto
        {
            OfferIndex = offer.OfferIndex,
            ItemDefId = offer.ItemDefId,
            Price = offer.Price,
            IsPurchased = offer.IsPurchased
        };
    }

    public ShopItemOffer ToDomain() => new(OfferIndex, ItemDefId, Price, IsPurchased);
}
