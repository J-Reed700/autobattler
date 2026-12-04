using AstralBreach.Domain.Content;
using AstralBreach.Domain.Deck;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Run;

/// <summary>
/// Every card in a run, in the deck or on an offer, is unupgraded or at <see cref="CardUpgradeLevel.Upgraded"/>: the
/// forge, the drops and the offers only ever set those levels. See <see cref="RunRestoreRules"/>.
/// </summary>
internal static class RunUpgradeLevelRules
{
    /// <summary>
    /// The card rules refuse any other level, so a run holding one would crash the first time it showed the card's cost.
    /// </summary>
    /// <exception cref="UnreachableStateException">A card in the memento is at a level the card rules don't have.</exception>
    public static void Check(RunMemento memento)
    {
        foreach ((string holder, int level) in SavedUpgradeLevels(memento))
        {
            UnreachableStateException.ThrowUnless(
                CardInstance.IsUpgradeLevel(level),
                $"Saved {holder} is at upgrade level {level}; a card is at 0 to {CardUpgradeLevel.Upgraded}.");
        }
    }

    private static IEnumerable<(string Holder, int Level)> SavedUpgradeLevels(RunMemento memento)
    {
        foreach (RunCardEntry card in memento.Deck.Cards)
        {
            yield return ($"deck card {card.RunCardId}", card.UpgradeLevel);
        }

        if (memento.Position.Room.PendingReward is { } reward)
        {
            for (int i = 0; i < reward.CardDraft.UpgradeLevels.Count; i++)
            {
                yield return ($"reward card choice {i}", reward.CardDraft.UpgradeLevel(i));
            }
        }

        if (memento.Position.Room.ActiveShop is { } shop)
        {
            foreach (ShopCardOffer offer in shop.Cards)
            {
                yield return ($"Void Market card offer {offer.OfferIndex}", offer.UpgradeLevel);
            }
        }

        if (memento.Position.Room.ActiveArmory is { } armory)
        {
            yield return ("armory requisition", armory.RequisitionUpgradeLevel);
        }
    }
}
