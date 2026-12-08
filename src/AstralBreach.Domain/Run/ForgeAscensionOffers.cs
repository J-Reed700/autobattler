using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Run;

/// <summary>Prices the open forge camp's tributes against the run as it stands, so every screen shows the rule's own answers.</summary>
internal static class ForgeAscensionOffers
{
    public static IReadOnlyList<ForgeAscensionOffer> Of(RunState state, RunContent content, ForgeCampState forge) =>
        [.. forge.AscensionTributes.Select(tribute => Offer(tribute, state, content))];

    private static ForgeAscensionOffer Offer(ForgeAscensionTributeKind tribute, RunState state, RunContent content)
    {
        ForgeSacrificeKind sacrifice = ForgeAscensionTributeKinds.SacrificeOf(tribute);
        return new ForgeAscensionOffer(
            tribute,
            sacrifice,
            Quote(tribute, PromotionTiers.Veteran, state.Resources),
            Quote(tribute, PromotionTiers.Apex, state.Resources),
            [.. state.Deck.Cards
                .Where(card => card.CanAscend(content.Cards[card.CardDefId]))
                .Select(card => Target(tribute, card, state, content))],
            sacrifice == ForgeSacrificeKind.Gear ? ForgeSacrificeRules.EligibleGear(state) : [],
            sacrifice == ForgeSacrificeKind.Relic ? ForgeSacrificeRules.EligibleRelics(state) : []);
    }

    private static ForgeAscensionTarget Target(ForgeAscensionTributeKind tribute, RunCardEntry card, RunState state, RunContent content)
    {
        ForgeAscensionQuote quote = Quote(tribute, card.AscendedTier, state.Resources);
        IReadOnlyList<RunCardId> cardSacrifices = ForgeAscensionTributeKinds.SacrificeOf(tribute) == ForgeSacrificeKind.Card
            ? ForgeSacrificeRules.EligibleCards(tribute, card, state.Deck, content)
            : [];
        return new ForgeAscensionTarget(
            card.RunCardId,
            quote,
            cardSacrifices,
            quote.CanAffordResources && ForgeSacrificeRules.HasSacrifice(tribute, card, state, content));
    }

    private static ForgeAscensionQuote Quote(ForgeAscensionTributeKind tribute, int targetTier, RunResources resources)
    {
        ForgeAscensionCost cost = ForgeAscensionRules.CostOf(tribute, targetTier);
        return new ForgeAscensionQuote(targetTier, cost, cost.CanAfford(resources), cost.Paid(resources));
    }
}
