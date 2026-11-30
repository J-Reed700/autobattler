namespace AstralBreach.Application.Snapshots;

/// <summary>The Void Market's stock and prices during a visit.</summary>
public sealed record ShopSnapshot(
    IReadOnlyList<ShopCardOfferSnapshot> Cards,
    IReadOnlyList<ShopRelicOfferSnapshot> Relics,
    IReadOnlyList<ShopItemOfferSnapshot> Items,
    int CardRemovalPrice,
    bool CardRemovalUsed,
    int RerollPrice,
    int RerollCount);
