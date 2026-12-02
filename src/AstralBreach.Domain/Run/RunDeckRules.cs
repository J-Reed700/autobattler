using AstralBreach.Domain.Primitives;
using AstralBreach.Domain.Run.Picking;

namespace AstralBreach.Domain.Run;

/// <summary>The rules a run's deck, relics, items and offer history keep; see <see cref="RunRestoreRules"/>.</summary>
internal static class RunDeckRules
{
    /// <exception cref="UnreachableStateException">The memento breaks one of the rules.</exception>
    public static void Check(RunMemento memento)
    {
        CheckDeckSize(memento);
        CheckRunCardIds(memento);
        CheckItems(memento);
        CheckRelicsAndOffers(memento);
    }

    /// <summary>
    /// Every commander starts with a full starter deck, and neither the Void Market nor a shrine removes a card from a
    /// deck of <see cref="RunDeck.MinimumSize"/>.
    /// </summary>
    private static void CheckDeckSize(RunMemento memento) =>
        UnreachableStateException.ThrowUnless(
            memento.Deck.Cards.Length >= RunDeck.MinimumSize,
            $"Saved deck holds {memento.Deck.Cards.Length} cards; a deck never drops below {RunDeck.MinimumSize}.");

    /// <summary>
    /// Each card joining the deck takes the next run-card ID, counting up from <see cref="RunCardEntry.FirstRunCardId"/>,
    /// so IDs are unique and all below the next one; a card leaving the deck never gives its ID back.
    /// </summary>
    private static void CheckRunCardIds(RunMemento memento)
    {
        UnreachableStateException.ThrowUnless(
            memento.Deck.NextRunCardId >= RunCardEntry.FirstRunCardId,
            $"Saved run's next run-card ID is {memento.Deck.NextRunCardId}; IDs count up from {RunCardEntry.FirstRunCardId}.");
        var seen = new HashSet<int>();
        foreach (RunCardEntry card in memento.Deck.Cards)
        {
            UnreachableStateException.ThrowUnless(
                card.RunCardId >= RunCardEntry.FirstRunCardId,
                $"Saved deck card {card.RunCardId} has an ID below {RunCardEntry.FirstRunCardId}, the first one given out.");
            UnreachableStateException.ThrowUnless(
                card.RunCardId < memento.Deck.NextRunCardId,
                $"Saved deck card {card.RunCardId} has an ID not yet given out; the next one is {memento.Deck.NextRunCardId}.");
            UnreachableStateException.ThrowUnless(seen.Add(card.RunCardId), $"Saved deck holds run-card ID {card.RunCardId} twice.");
        }
    }

    /// <summary>The commander and each card take at most <see cref="RunLoadout.MaxItemsPerUnit"/> items.</summary>
    private static void CheckItems(RunMemento memento)
    {
        UnreachableStateException.ThrowUnless(
            memento.Loadout.CommanderItems.Length <= RunLoadout.MaxItemsPerUnit,
            $"Saved commander carries {memento.Loadout.CommanderItems.Length} items; a unit carries at most {RunLoadout.MaxItemsPerUnit}.");
        foreach (RunCardEntry card in memento.Deck.Cards)
        {
            UnreachableStateException.ThrowUnless(
                card.EquippedItemIds.Count <= RunLoadout.MaxItemsPerUnit,
                $"Saved deck card {card.RunCardId} carries {card.EquippedItemIds.Count} items; a unit carries at most {RunLoadout.MaxItemsPerUnit}.");
        }
    }

    /// <summary>
    /// A relic is only added when it isn't owned yet. A card offered again moves to the end of the offer history, which
    /// keeps only the latest <see cref="CardOfferHistory.MaxRecentlyOffered"/>.
    /// </summary>
    private static void CheckRelicsAndOffers(RunMemento memento)
    {
        UnreachableStateException.ThrowUnless(
            memento.Loadout.Relics.Distinct().Count() == memento.Loadout.Relics.Length,
            "Saved run owns a relic twice.");
        UnreachableStateException.ThrowUnless(
            memento.Offers.RecentlyOffered.Distinct().Count() == memento.Offers.RecentlyOffered.Length,
            "Saved offer history holds a card twice.");
        UnreachableStateException.ThrowUnless(
            memento.Offers.RecentlyOffered.Length <= CardOfferHistory.MaxRecentlyOffered,
            $"Saved offer history holds {memento.Offers.RecentlyOffered.Length} cards; it keeps the latest {CardOfferHistory.MaxRecentlyOffered}.");
    }
}
