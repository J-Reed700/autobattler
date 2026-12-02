using System.Collections.Immutable;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Run;

/// <summary>
/// The unowned relics the Void Market sells, leaning rare from act 2 on. A reroll replaces only the relics not yet
/// bought, each in its own slot, with relics not offered just before when enough are left.
/// </summary>
internal static class ShopRelicStock
{
    private const int OfferCount = 2;

    /// <summary>From this act on, the shop leans to rare relics.</summary>
    private const int RarerRelicsFromAct = 2;

    public static ImmutableArray<ShopRelicOffer> Stock(RunState state, RunContent content, DeterministicRng rng, ShopPricing pricing)
    {
        List<RelicDefinition> relics = RunPickers.UnownedRelics(state, content).Pick(OfferCount, rng, PreferRare(state));
        ImmutableArray<ShopRelicOffer>.Builder offers = ImmutableArray.CreateBuilder<ShopRelicOffer>(relics.Count);
        for (int i = 0; i < relics.Count; i++)
        {
            offers.Add(Offer(i, relics[i], rng, pricing));
        }

        return offers.MoveToImmutable();
    }

    public static ImmutableArray<ShopRelicOffer> Restock(
        IReadOnlyList<ShopRelicOffer> offers, RunState state, RunContent content, DeterministicRng rng, ShopPricing pricing)
    {
        int unsoldCount = offers.Count(static offer => !offer.IsPurchased);
        if (unsoldCount == 0)
        {
            return [.. offers];
        }

        var unsold = offers.Where(static offer => !offer.IsPurchased).Select(static offer => offer.RelicDefId).ToHashSet();
        List<RelicDefinition> fresh = Fresh(state, content, rng, unsoldCount, unsold);
        ImmutableArray<ShopRelicOffer>.Builder restocked = ImmutableArray.CreateBuilder<ShopRelicOffer>(offers.Count);
        int freshIndex = 0;
        foreach (ShopRelicOffer offer in offers)
        {
            restocked.Add(offer.IsPurchased || freshIndex >= fresh.Count
                ? offer
                : Offer(offer.OfferIndex, fresh[freshIndex++], rng, pricing));
        }

        return restocked.MoveToImmutable();
    }

    /// <summary>
    /// As many relics as there are unsold offers, none of them the unsold ones; when too few are left, the rest are made
    /// up from any unowned relic, the unsold ones included.
    /// </summary>
    private static List<RelicDefinition> Fresh(
        RunState state, RunContent content, DeterministicRng rng, int count, IReadOnlySet<RelicDefId> unsold)
    {
        var picker = RunPickers.UnownedRelics(state, content);
        List<RelicDefinition> fresh = picker.Pick(count, rng, PreferRare(state), unsold);
        if (fresh.Count < count)
        {
            var alreadyFresh = fresh.Select(static relic => relic.Id).ToHashSet();
            fresh.AddRange(picker.Pick(count - fresh.Count, rng, PreferRare(state), alreadyFresh));
        }

        return fresh;
    }

    private static bool PreferRare(RunState state) => state.ActNumber >= RarerRelicsFromAct;

    private static ShopRelicOffer Offer(int offerIndex, RelicDefinition relic, DeterministicRng rng, ShopPricing pricing) =>
        new(offerIndex, relic.Id, pricing.Price(ShopPriceRanges.ForRelic(relic.Rarity).Roll(rng)), IsPurchased: false);
}
