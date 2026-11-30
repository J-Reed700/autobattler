using AstralBreach.Domain.Primitives;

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
    /// deck of <see cref="RunAggregate.MinimumDeckSize"/>.
    /// </summary>
    private static void CheckDeckSize(RunMemento memento) =>
        UnreachableStateException.ThrowUnless(
            memento.Deck.Count >= RunAggregate.MinimumDeckSize,
            $"Saved deck holds {memento.Deck.Count} cards; a deck never drops below {RunAggregate.MinimumDeckSize}.");

    /// <summary>
    /// Each card joining the deck takes the next run-card ID, counting up from <see cref="RunCardEntry.FirstRunCardId"/>,
    /// so IDs are unique and all below the next one; a card leaving the deck never gives its ID back.
    /// </summary>
    private static void CheckRunCardIds(RunMemento memento)
    {
        UnreachableStateException.ThrowUnless(
            memento.NextRunCardId >= RunCardEntry.FirstRunCardId,
            $"Saved run's next run-card ID is {memento.NextRunCardId}; IDs count up from {RunCardEntry.FirstRunCardId}.");
        var seen = new HashSet<int>();
        foreach (RunCardEntry card in memento.Deck)
        {
            UnreachableStateException.ThrowUnless(
                card.RunCardId >= RunCardEntry.FirstRunCardId,
                $"Saved deck card {card.RunCardId} has an ID below {RunCardEntry.FirstRunCardId}, the first one given out.");
            UnreachableStateException.ThrowUnless(
                card.RunCardId < memento.NextRunCardId,
                $"Saved deck card {card.RunCardId} has an ID not yet given out; the next one is {memento.NextRunCardId}.");
            UnreachableStateException.ThrowUnless(seen.Add(card.RunCardId), $"Saved deck holds run-card ID {card.RunCardId} twice.");
        }
    }

    /// <summary>The commander and each card take at most <see cref="RunAggregate.MaxItemsPerUnit"/> items.</summary>
    private static void CheckItems(RunMemento memento)
    {
        UnreachableStateException.ThrowUnless(
            memento.CommanderEquippedItemIds.Count <= RunAggregate.MaxItemsPerUnit,
            $"Saved commander carries {memento.CommanderEquippedItemIds.Count} items; a unit carries at most {RunAggregate.MaxItemsPerUnit}.");
        foreach (RunCardEntry card in memento.Deck)
        {
            UnreachableStateException.ThrowUnless(
                card.EquippedItemIds.Count <= RunAggregate.MaxItemsPerUnit,
                $"Saved deck card {card.RunCardId} carries {card.EquippedItemIds.Count} items; a unit carries at most {RunAggregate.MaxItemsPerUnit}.");
        }
    }

    /// <summary>
    /// A relic is only added when it isn't owned yet. A card offered again moves to the end of the offer history, which
    /// keeps only the latest <see cref="RunAggregate.MaxRecentOfferedCards"/>.
    /// </summary>
    private static void CheckRelicsAndOffers(RunMemento memento)
    {
        UnreachableStateException.ThrowUnless(
            memento.Relics.Distinct().Count() == memento.Relics.Count,
            "Saved run owns a relic twice.");
        UnreachableStateException.ThrowUnless(
            memento.RecentlyOfferedCardIds.Distinct().Count() == memento.RecentlyOfferedCardIds.Count,
            "Saved offer history holds a card twice.");
        UnreachableStateException.ThrowUnless(
            memento.RecentlyOfferedCardIds.Count <= RunAggregate.MaxRecentOfferedCards,
            $"Saved offer history holds {memento.RecentlyOfferedCardIds.Count} cards; it keeps the latest {RunAggregate.MaxRecentOfferedCards}.");
    }
}
