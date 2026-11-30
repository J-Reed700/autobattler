using AstralBreach.Domain.Primitives;
using AstralBreach.Domain.Run;

namespace AstralBreach.Infrastructure.Persistence.RunSaves;

/// <summary>Save-file shape of a <see cref="ShopRelicOffer"/>.</summary>
internal sealed class ShopRelicOfferDto
{
    public required int OfferIndex { get; init; }
    public required RelicDefId RelicDefId { get; init; }
    public required int Price { get; init; }
    public required bool IsPurchased { get; init; }

    public static ShopRelicOfferDto FromDomain(ShopRelicOffer offer)
    {
        ArgumentNullException.ThrowIfNull(offer);
        return new ShopRelicOfferDto
        {
            OfferIndex = offer.OfferIndex,
            RelicDefId = offer.RelicDefId,
            Price = offer.Price,
            IsPurchased = offer.IsPurchased
        };
    }

    public ShopRelicOffer ToDomain() => new(OfferIndex, RelicDefId, Price, IsPurchased);
}
