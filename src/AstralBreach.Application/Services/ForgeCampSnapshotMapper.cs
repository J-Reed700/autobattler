using AstralBreach.Application.Snapshots;
using AstralBreach.Domain.Primitives;
using AstralBreach.Domain.Run;

namespace AstralBreach.Application.Services;

/// <summary>
/// Projects the open Astral Forge Camp's priced tributes into a <see cref="ForgeCampSnapshot"/>. Every cost, eligible
/// sacrifice and affordability verdict is the Domain's, so the Client never re-derives a rule.
/// </summary>
internal static class ForgeCampSnapshotMapper
{
    public static ForgeCampSnapshot ToSnapshot(IReadOnlyList<ForgeAscensionOffer> offers) =>
        new([.. offers.Select(Offer)]);

    private static ForgeAscensionOfferSnapshot Offer(ForgeAscensionOffer offer) => new(
        offer.Tribute,
        Price(offer.VeteranQuote),
        Price(offer.ApexQuote),
        [.. offer.Targets.Select(target => new ForgeAscensionOptionSnapshot(
            target.CardId,
            Price(target.Quote),
            target.CardSacrifices,
            target.CanAscendNow))],
        new ForgeAscensionSacrificesSnapshot(
            offer.Sacrifice, ForgeAscensionTributeKinds.DestroysNothing(offer.Tribute), offer.EligibleGear, offer.EligibleRelics));

    private static ForgeAscensionTierPriceSnapshot Price(ForgeAscensionQuote quote) => new(
        quote.TargetTier,
        quote.Cost.Salvage,
        quote.Cost.HullHp,
        quote.Cost.MaxHp,
        quote.CanAffordResources,
        new ForgeAscensionResourcesSnapshot(quote.ResourcesAfter.Salvage, quote.ResourcesAfter.CurrentHp, quote.ResourcesAfter.MaxHp));
}
