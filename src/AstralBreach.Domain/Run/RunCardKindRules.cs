using AstralBreach.Domain.Content;
using AstralBreach.Domain.Primitives;
using AstralBreach.Domain.Run.Picking;

namespace AstralBreach.Domain.Run;

/// <summary>
/// The rules on which cards carry gear and which cards a run offers, judged by each card's definition through
/// <see cref="RunCardKinds"/> and <see cref="RewardCardPicks"/>; see <see cref="RunRestoreRules"/>. A card the content no longer defines is left to
/// <see cref="RunContentReferences"/>.
/// </summary>
internal static class RunCardKindRules
{
    /// <exception cref="UnreachableStateException">A card breaks one of the rules.</exception>
    public static void Check(RunMemento memento, IContentDefinitions content)
    {
        CheckGear(memento.Deck.Cards, content);
        CheckSpoils(memento, content);
    }

    /// <summary>Equipping an item and the forge's enchantment both refuse a card that can't take them.</summary>
    private static void CheckGear(IReadOnlyList<RunCardEntry> deck, IContentDefinitions content)
    {
        foreach (RunCardEntry card in deck)
        {
            if (!content.Cards.TryGetValue(card.CardDefId, out CardDefinition? definition))
            {
                continue;
            }

            UnreachableStateException.ThrowUnless(
                card.EquippedItemIds.Count == 0 || RunCardKinds.CanCarryItems(definition),
                $"Saved deck card {card.RunCardId} carries items, but {definition.Play.CardType} cards can't.");
            UnreachableStateException.ThrowUnless(
                card.EnchantmentId is null || RunCardKinds.CanTakeEnchantment(definition),
                $"Saved deck card {card.RunCardId} is enchanted, but {definition.Play.CardType} cards can't be.");
        }
    }

    /// <summary>
    /// A battle reward's card choices and an armory's requisition cards come from the spoils picker, which only offers a
    /// starter card when the content has no other.
    /// </summary>
    private static void CheckSpoils(RunMemento memento, IContentDefinitions content)
    {
        if (!RewardCardPicks.ContentOffersSpoils(content.Cards.Values))
        {
            return;
        }

        IEnumerable<(string Holder, CardDefId Card)> offered =
        [
            .. (memento.Position.Room.PendingReward?.CardDraft.Choices ?? []).Select(static card => ("reward card choice", card)),
            .. (memento.Position.Room.ActiveArmory?.RequisitionCards ?? []).Select(static card => ("armory requisition card", card))
        ];
        foreach ((string holder, CardDefId cardId) in offered)
        {
            UnreachableStateException.ThrowUnless(
                !content.Cards.TryGetValue(cardId, out CardDefinition? definition) || RewardCardPicks.IsOfferedAsSpoil(definition),
                $"Saved {holder} {cardId} is a starter card, which spoils never offer.");
        }
    }
}
