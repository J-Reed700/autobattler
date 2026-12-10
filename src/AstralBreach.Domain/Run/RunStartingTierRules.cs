using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Run;

/// <summary>
/// Every card in a run, in the deck or on an offer, starts at a tier within <see cref="PromotionTiers.Base"/> to
/// <see cref="PromotionTiers.Apex"/>. Whether that card's kind may start promoted is judged once its definition is
/// loaded, in <see cref="RunCardKindRules"/>; see <see cref="RunRestoreRules"/>.
/// </summary>
internal static class RunStartingTierRules
{
    /// <summary>
    /// The card rules refuse any other starting tier, so a run holding one would crash before play or display.
    /// </summary>
    /// <exception cref="UnreachableStateException">A card in the memento has a starting tier outside the promotion range.</exception>
    public static void Check(RunMemento memento)
    {
        foreach ((string holder, int startingTier) in SavedStartingTiers(memento))
        {
            UnreachableStateException.ThrowUnless(
                PromotionTiers.IsStartingTier(startingTier),
                $"Saved {holder} is at starting tier {startingTier}; valid tiers are {PromotionTiers.Base} to {PromotionTiers.Apex}.");
        }
    }

    private static IEnumerable<(string Holder, int StartingTier)> SavedStartingTiers(RunMemento memento)
    {
        foreach (RunCardEntry card in memento.Deck.Cards)
        {
            yield return ($"deck card {card.RunCardId}", card.StartingTier);
        }

        if (memento.Position.Room.PendingReward is { } reward)
        {
            for (int i = 0; i < reward.CardDraft.StartingTiers.Count; i++)
            {
                yield return ($"reward card choice {i}", reward.CardDraft.StartingTier(i));
            }
        }

        if (memento.Position.Room.Stops.Shop is { } shop)
        {
            foreach (ShopCardOffer offer in shop.Cards)
            {
                yield return ($"Void Market card offer {offer.OfferIndex}", offer.StartingTier);
            }
        }

        if (memento.Position.Room.Stops.Armory is { } armory)
        {
            for (int i = 0; i < armory.RequisitionStartingTiers.Count; i++)
            {
                yield return ($"armory requisition card {i}", armory.StartingTier(i));
            }
        }
    }
}
