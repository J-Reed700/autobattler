using System.Collections.Immutable;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Deck;
using AstralBreach.Domain.Primitives;
using AstralBreach.Domain.Run.Picking;

namespace AstralBreach.Domain.Run;

/// <summary>
/// The distinct cards the Void Market sells, priced by rarity, some upgraded at a markup from act 2 on. The offers are
/// recorded in the run's offer history, so later offers lean away from them.
/// </summary>
internal static class ShopCardStock
{
    private const int SlotCount = 6;
    private const double UpgradedPriceMarkup = 1.20;

    /// <summary>From this act on, the shop rolls its cards' rarity at elite odds.</summary>
    private const int EliteOddsFromAct = 2;

    public static (ImmutableArray<ShopCardOffer> Offers, CardOfferHistory History) Stock(
        RunState state, RunContent content, DeterministicRng rng, ShopPricing pricing)
    {
        CardOfferPicker picker = RunPickers.CardOffers(state, rng);
        var shelves = ShopCardShelves.Stock(content.CardPool, state.Setup.Faction);
        // Shops use Act-scaled rarity odds without modifying the combat rare pity timer (StS standard).
        ShopCardSlot?[] slots = FillSlots(shelves, picker, eliteOdds: state.ActNumber >= EliteOddsFromAct);
        double upgradeChance = UpgradeChance(state.ActNumber);
        ImmutableArray<ShopCardOffer>.Builder offers = ImmutableArray.CreateBuilder<ShopCardOffer>(slots.Length);
        foreach (ShopCardSlot? slot in slots)
        {
            if (slot is not null)
            {
                offers.Add(Offer(offers.Count, slot, upgradeChance, rng, pricing));
            }
        }

        return (offers.ToImmutable(), picker.History.Recording(offers.Select(static offer => offer.CardDefId)));
    }

    private static ShopCardSlot?[] FillSlots(ShopCardShelves shelves, CardOfferPicker picker, bool eliteOdds)
    {
        var slots = new ShopCardSlot?[Math.Min(SlotCount, shelves.All.Length)];
        var taken = new HashSet<CardDefId>();

        // Pass 1: Curated slot roles (2 Units, 2 Orders, 1 Banner/Augment, 1 Cross-Faction Exotic).
        for (int i = 0; i < slots.Length; i++)
        {
            (ImmutableArray<CardDefinition> shelf, bool isExotic) = shelves.ForSlot(i);
            if (picker.PickAmong(shelf, taken, eliteOdds) is { } picked)
            {
                slots[i] = new ShopCardSlot(picked, isExotic);
                taken.Add(picked.Id);
            }
        }

        // Pass 2: a slot whose shelf ran out takes another card no slot took (see Fallback). The shipped content stocks
        // every shelf of every commander's faction, so only thinner content, such as a new faction's, gets here.
        for (int i = 0; i < slots.Length; i++)
        {
            if (slots[i] is null && Fallback(shelves, picker, taken, eliteOdds) is { } fallback)
            {
                slots[i] = new ShopCardSlot(fallback, IsExotic: false);
                taken.Add(fallback.Id);
            }
        }

        return slots;
    }

    private static CardDefinition? Fallback(ShopCardShelves shelves, CardOfferPicker picker, HashSet<CardDefId> taken, bool eliteOdds) =>
        picker.PickAmong(shelves.FactionNonStarter, taken, eliteOdds) ??
        picker.PickAmong(shelves.AllNonStarter, taken, eliteOdds) ??
        picker.PickAmong(shelves.All, taken, eliteOdds);

    /// <summary>The chance a card on sale comes upgraded, by act: none in act 1, then growing with the act, a little behind a battle reward's.</summary>
    private static double UpgradeChance(int actNumber) => actNumber switch
    {
        1 => 0.0,
        2 => 0.25,
        _ => 0.45
    };

    private static ShopCardOffer Offer(int offerIndex, ShopCardSlot slot, double upgradeChance, DeterministicRng rng, ShopPricing pricing)
    {
        int basePrice = ShopPriceRanges.ForCard(slot.Card.Rarity).Roll(rng);
        bool upgraded = upgradeChance > 0.0 && rng.NextDouble() < upgradeChance;
        int price = upgraded ? (int)Math.Round(basePrice * UpgradedPriceMarkup) : basePrice;
        return new ShopCardOffer(
            offerIndex,
            slot.Card.Id,
            pricing.Price(price),
            IsPurchased: false,
            slot.IsExotic,
            upgraded ? CardInstance.UpgradedLevel : 0);
    }
}
