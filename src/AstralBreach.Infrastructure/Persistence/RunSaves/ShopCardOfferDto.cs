using AstralBreach.Domain.Primitives;
using AstralBreach.Domain.Run;

namespace AstralBreach.Infrastructure.Persistence.RunSaves;

/// <summary>
/// Save-file shape of a <see cref="ShopCardOffer"/>.
/// </summary>
internal sealed class ShopCardOfferDto
{
    public required int OfferIndex { get; init; }
    public required CardDefId CardDefId { get; init; }
    public required int Price { get; init; }
    public required bool IsPurchased { get; init; }
    public required bool IsExotic { get; init; }
    public required int UpgradeLevel { get; init; }
    public required int StartingTier { get; init; }

    public static ShopCardOfferDto FromDomain(ShopCardOffer offer)
    {
        ArgumentNullException.ThrowIfNull(offer);
        return new ShopCardOfferDto
        {
            OfferIndex = offer.OfferIndex,
            CardDefId = offer.CardDefId,
            Price = offer.Price,
            IsPurchased = offer.IsPurchased,
            IsExotic = offer.IsExotic,
            UpgradeLevel = offer.UpgradeLevel,
            StartingTier = offer.StartingTier
        };
    }

    public ShopCardOffer ToDomain() => new(OfferIndex, CardDefId, Price, IsPurchased, IsExotic, UpgradeLevel, StartingTier);
}
