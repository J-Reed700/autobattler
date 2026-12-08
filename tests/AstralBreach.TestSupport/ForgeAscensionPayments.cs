using AstralBreach.Application.Snapshots;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.TestSupport;

/// <summary>How a test's run policy pays a Forge Ascension tribute the snapshot says it can pay.</summary>
public static class ForgeAscensionPayments
{
    /// <summary>A payment that destroys the card <paramref name="cardId"/>.</summary>
    public static ForgeAscensionPayment WithCard(ForgeAscensionTributeKind tribute, RunCardId cardId) => new(tribute, ForgeSacrifice.OfCard(cardId));

    /// <summary>A payment that smelts <paramref name="gear"/>.</summary>
    public static ForgeAscensionPayment WithGear(ForgeAscensionTributeKind tribute, GearSacrificeTarget gear) => new(tribute, ForgeSacrifice.OfGear(gear));

    /// <summary>A payment that dismantles the relic <paramref name="relicId"/>.</summary>
    public static ForgeAscensionPayment WithRelic(ForgeAscensionTributeKind tribute, RelicDefId relicId) => new(tribute, ForgeSacrifice.OfRelic(relicId));

    /// <summary>The payment of <paramref name="offer"/> for <paramref name="option"/> that destroys the first eligible asset.</summary>
    /// <exception cref="InvalidOperationException">The option can't ascend now, so no asset is eligible.</exception>
    public static ForgeAscensionPayment ForFirstSacrifice(ForgeAscensionOfferSnapshot offer, ForgeAscensionOptionSnapshot option)
    {
        ArgumentNullException.ThrowIfNull(offer);
        ArgumentNullException.ThrowIfNull(option);
        if (!option.CanAscendNow)
        {
            throw new InvalidOperationException($"Card {option.TargetCardId} can't ascend now under {offer.Tribute}.");
        }

        return offer.Sacrifices.Required switch
        {
            ForgeSacrificeKind.None => ForgeAscensionPayment.ResourceOnly(offer.Tribute),
            ForgeSacrificeKind.Card => ForgeAscensionPayments.WithCard(offer.Tribute, option.EligibleSacrificeCardIds[0]),
            ForgeSacrificeKind.Gear => ForgeAscensionPayments.WithGear(offer.Tribute, offer.Sacrifices.EligibleGear[0]),
            ForgeSacrificeKind.Relic => ForgeAscensionPayments.WithRelic(offer.Tribute, offer.Sacrifices.EligibleRelics[0]),
            _ => throw new ArgumentOutOfRangeException(nameof(offer), offer.Sacrifices.Required, "Unknown sacrifice kind.")
        };
    }
}
