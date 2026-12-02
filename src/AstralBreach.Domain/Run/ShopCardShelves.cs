using System.Collections.Immutable;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Primitives;
using AstralBreach.Domain.Run.Picking;

namespace AstralBreach.Domain.Run;

/// <summary>
/// The card pool sorted onto the Void Market's shelves, each in pool order. The commander's faction and neutral cards
/// fill the unit, order and support shelves; cards of any other faction are the exotics. Starter cards are on no shelf:
/// only <see cref="All"/> holds them, which the shop falls back to once every other card is offered.
/// </summary>
internal sealed record ShopCardShelves(
    ImmutableArray<CardDefinition> FactionUnits,
    ImmutableArray<CardDefinition> FactionOrders,
    ImmutableArray<CardDefinition> FactionSupport,
    ImmutableArray<CardDefinition> FactionNonStarter,
    ImmutableArray<CardDefinition> Exotic,
    ImmutableArray<CardDefinition> AllNonStarter,
    ImmutableArray<CardDefinition> All)
{
    public static ShopCardShelves Stock(ImmutableArray<CardDefinition> cardPool, CommanderFaction faction)
    {
        ImmutableArray<CardDefinition> nonStarter = [.. cardPool.Where(static card => card.Rarity != CardRarity.Starter)];
        ImmutableArray<CardDefinition> factionCards = [.. nonStarter.Where(card => faction.Fits(card.FactionTag))];
        return new ShopCardShelves(
            FactionUnits: [.. factionCards.Where(static card => card.Play.CardType == CardType.Unit)],
            FactionOrders: [.. factionCards.Where(static card => card.Play.CardType == CardType.Order)],
            FactionSupport: [.. factionCards.Where(static card => card.Play.CardType is CardType.Banner or CardType.Augment)],
            FactionNonStarter: factionCards,
            Exotic: [.. nonStarter.Where(card => !faction.Fits(card.FactionTag))],
            AllNonStarter: nonStarter,
            All: cardPool);
    }

    /// <summary>
    /// The shelf a slot is first filled from: two units, two orders, one banner or augment, and in
    /// <see cref="ShopState.ExoticCardSlot"/> an exotic, the only offer marked exotic.
    /// </summary>
    public (ImmutableArray<CardDefinition> Shelf, bool IsExotic) ForSlot(int slot) => slot switch
    {
        0 or 1 => (FactionUnits, false),
        2 or 3 => (FactionOrders, false),
        ShopState.ExoticCardSlot => (Exotic, true),
        _ => (FactionSupport, false)
    };
}
