namespace AstralBreach.Domain.Run;

public sealed record ShopState(
    IReadOnlyList<ShopCardOffer> Cards,
    IReadOnlyList<ShopRelicOffer> Relics,
    int CardRemovalPrice,
    bool CardRemovalUsed,
    IReadOnlyList<ShopItemOffer> Items,
    int RerollPrice,
    int RerollCount)
{
    /// <summary>The card slot the Void Market fills from other factions' cards; no other slot offers an exotic card.</summary>
    public const int ExoticCardSlot = 5;
}
