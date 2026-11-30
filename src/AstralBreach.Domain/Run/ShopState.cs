namespace AstralBreach.Domain.Run;

public sealed record ShopState(
    IReadOnlyList<ShopCardOffer> Cards,
    IReadOnlyList<ShopRelicOffer> Relics,
    int CardRemovalPrice,
    bool CardRemovalUsed,
    IReadOnlyList<ShopItemOffer>? Items = null,
    int RerollPrice = 25,
    int RerollCount = 0);
