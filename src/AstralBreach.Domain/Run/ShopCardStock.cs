using System.Collections.Immutable;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Primitives;
using AstralBreach.Domain.Run.Picking;

namespace AstralBreach.Domain.Run;

/// <summary>
/// The distinct cards the Void Market sells, priced by rarity, some upgraded at a markup from act 2 on. The offers are
/// recorded in the run's offer history, so later offers lean away from them.
/// </summary>
internal static class ShopCardStock
{
    private const double UpgradedPriceMarkup = 1.20;
    private const double VeteranPriceMarkup = 1.60;

    /// <summary>From this act on, the shop rolls its cards' rarity at elite odds.</summary>
    private const int EliteOddsFromAct = 2;

    public static (ImmutableArray<ShopCardOffer> Offers, CardOfferHistory History) Stock(
        RunState state, RunContent content, DeterministicRng rng, ShopPricing pricing)
    {
        CardOfferPicker picker = RunPickers.CardOffers(state, rng);
        var shelves = ShopCardShelves.Stock(content.CardPool, state.Setup.Faction);
        // The shop rolls rarity at the act's odds without moving the rare pity, which only battle rewards count towards.
        ShopCardSlot[] slots = FillSlots(shelves, picker, eliteOdds: state.ActNumber >= EliteOddsFromAct);
        double upgradeChance = CardUpgradeOdds.ForShop(state.ActNumber);
        double veteranChance = CardStartingTierOdds.ForShop(state.ActNumber);
        ImmutableArray<ShopCardOffer>.Builder offers = ImmutableArray.CreateBuilder<ShopCardOffer>(slots.Length);
        foreach (ShopCardSlot slot in slots)
        {
            offers.Add(Offer(offers.Count, slot, upgradeChance, veteranChance, rng, pricing));
        }

        return (offers.ToImmutable(), picker.History.Recording(offers.Select(static offer => offer.CardDefId)));
    }

    /// <summary>
    /// Fills each slot from its shelf: two units, two orders, one banner or augment, one cross-faction exotic. Content
    /// stocks every shelf (the validator checks it), so a shelf that cannot fill its slot is broken content.
    /// </summary>
    private static ShopCardSlot[] FillSlots(ShopCardShelves shelves, CardOfferPicker picker, bool eliteOdds)
    {
        var slots = new ShopCardSlot[ShopCardShelves.SlotCount];
        var taken = new HashSet<CardDefId>();
        for (int i = 0; i < slots.Length; i++)
        {
            (ImmutableArray<CardDefinition> shelf, bool isExotic) = shelves.ForSlot(i);
            CardDefinition picked = picker.PickAmong(shelf, taken, eliteOdds)
                ?? throw new InvalidOperationException($"Void Market slot {i} has no card left on its shelf; content must stock every shelf.");
            slots[i] = new ShopCardSlot(picked, isExotic);
            taken.Add(picked.Id);
        }

        return slots;
    }

    private static ShopCardOffer Offer(
        int offerIndex,
        ShopCardSlot slot,
        double upgradeChance,
        double veteranChance,
        DeterministicRng rng,
        ShopPricing pricing)
    {
        int basePrice = ShopPriceRanges.ForCard(slot.Card.Rarity).Roll(rng);
        bool upgraded = upgradeChance > 0.0 && rng.NextDouble() < upgradeChance;
        int startingTier = CardStartingTierOdds.RollForUnit(RunCardKinds.CanAscend(slot.Card), veteranChance, rng);
        double markup = (upgraded ? UpgradedPriceMarkup : 1.0) * (startingTier > PromotionTiers.Base ? VeteranPriceMarkup : 1.0);
        int price = (int)Math.Round(basePrice * markup);
        return new ShopCardOffer(
            offerIndex,
            slot.Card.Id,
            pricing.Price(price),
            IsPurchased: false,
            slot.IsExotic,
            upgraded ? CardUpgradeLevel.Upgraded : 0,
            startingTier);
    }
}
