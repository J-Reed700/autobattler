namespace AstralBreach.Application.Snapshots;

/// <summary>
/// The Void Market's stock and prices during a visit, each price with whether the run can pay it, and the discount the
/// run's relics take off the market's prices, as a share from 0 to 1.
/// </summary>
public sealed record ShopSnapshot(
    IReadOnlyList<ShopCardOfferSnapshot> Cards,
    IReadOnlyList<ShopRelicOfferSnapshot> Relics,
    IReadOnlyList<ShopItemOfferSnapshot> Items,
    ShopCardRemovalSnapshot CardRemoval,
    ShopPriceSnapshot RerollPrice,
    int RerollCount,
    double Discount);
