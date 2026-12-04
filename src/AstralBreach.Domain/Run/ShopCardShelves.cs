using System.Collections.Immutable;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Primitives;
using AstralBreach.Domain.Run.Picking;

namespace AstralBreach.Domain.Run;

/// <summary>
/// The card pool sorted onto the Void Market's shelves, each in pool order. The commander's faction and neutral cards
/// fill the unit, order and support shelves; cards of any other faction are the exotics. Starter cards are on no shelf.
/// Content stocks every shelf of every commander's faction (see <see cref="ShortShelves"/>), so a slot is never left bare.
/// </summary>
internal sealed record ShopCardShelves(
    ImmutableArray<CardDefinition> FactionUnits,
    ImmutableArray<CardDefinition> FactionOrders,
    ImmutableArray<CardDefinition> FactionSupport,
    ImmutableArray<CardDefinition> Exotic)
{
    /// <summary>The cards the Void Market sells at once: one per slot.</summary>
    public const int SlotCount = 6;

    public static ShopCardShelves Stock(ImmutableArray<CardDefinition> cardPool, CommanderFaction faction)
    {
        ImmutableArray<CardDefinition> nonStarter = [.. cardPool.Where(static card => !card.IsStarter)];
        ImmutableArray<CardDefinition> factionCards = [.. nonStarter.Where(card => faction.Fits(card.FactionTag))];
        return new ShopCardShelves(
            FactionUnits: [.. factionCards.Where(static card => card.Play.CardType == CardType.Unit)],
            FactionOrders: [.. factionCards.Where(static card => card.Play.CardType == CardType.Order)],
            FactionSupport: [.. factionCards.Where(static card => card.Play.CardType is CardType.Banner or CardType.Augment)],
            Exotic: [.. nonStarter.Where(card => !faction.Fits(card.FactionTag))]);
    }

    /// <summary>
    /// The shelf a slot is filled from: two units, two orders, one banner or augment, and in
    /// <see cref="ShopState.ExoticCardSlot"/> an exotic, the only offer marked exotic.
    /// </summary>
    public (ImmutableArray<CardDefinition> Shelf, bool IsExotic) ForSlot(int slot)
    {
        ShopShelf shelf = ShelfOf(slot);
        return shelf switch
        {
            ShopShelf.FactionUnits => (FactionUnits, false),
            ShopShelf.FactionOrders => (FactionOrders, false),
            ShopShelf.FactionSupport => (FactionSupport, false),
            ShopShelf.Exotic => (Exotic, true),
            _ => throw new ArgumentOutOfRangeException(nameof(slot), shelf, "No such shelf.")
        };
    }

    /// <summary>The shelves holding fewer cards than the slots filled from them take, as a card sells in one slot at most.</summary>
    public IEnumerable<ShopShelf> ShortShelves() => Enum.GetValues<ShopShelf>()
        .Where(shelf => CountOn(shelf) < Enumerable.Range(0, SlotCount).Count(slot => ShelfOf(slot) == shelf));

    private int CountOn(ShopShelf shelf) => shelf switch
    {
        ShopShelf.FactionUnits => FactionUnits.Length,
        ShopShelf.FactionOrders => FactionOrders.Length,
        ShopShelf.FactionSupport => FactionSupport.Length,
        ShopShelf.Exotic => Exotic.Length,
        _ => throw new ArgumentOutOfRangeException(nameof(shelf), shelf, "No such shelf.")
    };

    private static ShopShelf ShelfOf(int slot) => slot switch
    {
        0 or 1 => ShopShelf.FactionUnits,
        2 or 3 => ShopShelf.FactionOrders,
        ShopState.ExoticCardSlot => ShopShelf.Exotic,
        4 => ShopShelf.FactionSupport,
        _ => throw new ArgumentOutOfRangeException(nameof(slot), slot, "A Void Market has no such card slot.")
    };
}
