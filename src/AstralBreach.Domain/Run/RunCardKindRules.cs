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
        CheckOfferedStartingTiers(memento, content);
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
            UnreachableStateException.ThrowUnless(
                PromotionTiers.IsDeckStartingTier(card.StartingTier),
                $"Saved deck card {card.RunCardId} is at starting tier {card.StartingTier}; valid tiers are {PromotionTiers.Base} to {PromotionTiers.Apex}.");
            UnreachableStateException.ThrowUnless(
                card.StartingTier == PromotionTiers.Base || RunCardKinds.CanAscend(definition),
                $"Saved deck card {card.RunCardId} is at starting tier {card.StartingTier}, but {definition.Play.CardType} cards can't ascend.");
        }
    }

    /// <summary>
    /// A battle reward's card choices, an armory's requisition cards, and Void Market card offers come from the spoils
    /// picker, which never offers a starter card.
    /// </summary>
    private static void CheckSpoils(RunMemento memento, IContentDefinitions content)
    {
        IEnumerable<(string Holder, CardDefId Card)> offered =
        [
            .. (memento.Position.Room.PendingReward?.CardDraft.Choices ?? []).Select(static card => ("reward card choice", card)),
            .. (memento.Position.Room.ActiveArmory?.RequisitionCards ?? []).Select(static card => ("armory requisition card", card)),
            .. (memento.Position.Room.ActiveShop?.Cards ?? []).Select(static offer => ("Void Market card offer", offer.CardDefId))
        ];
        foreach ((string holder, CardDefId cardId) in offered)
        {
            UnreachableStateException.ThrowUnless(
                !content.Cards.TryGetValue(cardId, out CardDefinition? definition) || !definition.IsStarter,
                $"Saved {holder} {cardId} is a starter card, which spoils never offer.");
        }
    }

    private static void CheckOfferedStartingTiers(RunMemento memento, IContentDefinitions content)
    {
        if (memento.Position.Room.PendingReward is { } reward)
        {
            for (int i = 0; i < reward.CardDraft.Choices.Count; i++)
            {
                CheckStartingTier($"reward card choice {i}", reward.CardDraft.Choices[i], reward.CardDraft.StartingTier(i), content);
            }
        }

        if (memento.Position.Room.ActiveShop is { } shop)
        {
            foreach (ShopCardOffer offer in shop.Cards)
            {
                CheckStartingTier($"Void Market card offer {offer.OfferIndex}", offer.CardDefId, offer.StartingTier, content);
            }
        }
    }

    private static void CheckStartingTier(string holder, CardDefId cardId, int startingTier, IContentDefinitions content)
    {
        UnreachableStateException.ThrowUnless(
            PromotionTiers.IsDeckStartingTier(startingTier),
            $"Saved {holder} is at starting tier {startingTier}; valid tiers are {PromotionTiers.Base} to {PromotionTiers.Apex}.");
        if (content.Cards.TryGetValue(cardId, out CardDefinition? definition))
        {
            UnreachableStateException.ThrowUnless(
                startingTier == PromotionTiers.Base || RunCardKinds.CanAscend(definition),
                $"Saved {holder} is at starting tier {startingTier}, but {definition.Play.CardType} cards can't ascend.");
        }
    }
}
