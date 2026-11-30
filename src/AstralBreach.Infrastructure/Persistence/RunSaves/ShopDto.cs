using AstralBreach.Domain.Run;

namespace AstralBreach.Infrastructure.Persistence.RunSaves;

/// <summary>
/// Save-file shape of the open Void Market (<see cref="ShopState"/>).
/// </summary>
internal sealed class ShopDto
{
    public required IReadOnlyList<ShopCardOfferDto> Cards { get; init; }
    public required IReadOnlyList<ShopRelicOfferDto> Relics { get; init; }
    public required int CardRemovalPrice { get; init; }
    public required bool CardRemovalUsed { get; init; }
    public required IReadOnlyList<ShopItemOfferDto> Items { get; init; }
    public required int RerollPrice { get; init; }
    public required int RerollCount { get; init; }

    public static ShopDto FromDomain(ShopState shop)
    {
        ArgumentNullException.ThrowIfNull(shop);
        return new ShopDto
        {
            Cards = [.. shop.Cards.Select(ShopCardOfferDto.FromDomain)],
            Relics = [.. shop.Relics.Select(ShopRelicOfferDto.FromDomain)],
            CardRemovalPrice = shop.CardRemovalPrice,
            CardRemovalUsed = shop.CardRemovalUsed,
            Items = [.. (shop.Items ?? []).Select(ShopItemOfferDto.FromDomain)],
            RerollPrice = shop.RerollPrice,
            RerollCount = shop.RerollCount
        };
    }

    /// <exception cref="InvalidDataException">An offer list contains a null entry.</exception>
    public ShopState ToDomain() => new(
        SaveDtoLists.ToDomain(Cards, static offer => offer.ToDomain(), "shop cards"),
        SaveDtoLists.ToDomain(Relics, static offer => offer.ToDomain(), "shop relics"),
        CardRemovalPrice,
        CardRemovalUsed,
        SaveDtoLists.ToDomain(Items, static offer => offer.ToDomain(), "shop items"),
        RerollPrice,
        RerollCount);
}
