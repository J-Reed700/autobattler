using AstralBreach.Domain.Content;

namespace AstralBreach.Domain.Run;

/// <summary>
/// Every content ID a restored run refers to, checked against the content in one place. A save made before content was
/// removed would otherwise restore fine and then throw a KeyNotFoundException mid-run. When <see cref="RunMemento"/>
/// or a nested state type gains a content ID, add it here.
/// </summary>
internal static class RunContentReferences
{
    /// <exception cref="UnknownContentException">A reference doesn't resolve; the message names every one that doesn't.</exception>
    public static void Check(RunMemento memento, ActMap map, IContentDefinitions content)
    {
        var check = new ReferenceCheck(content);
        CheckMemento(check, memento);
        CheckMap(check, map);
        if (check.Missing.Count > 0)
        {
            throw new UnknownContentException($"Save refers to content that no longer exists: {string.Join("; ", check.Missing)}.");
        }
    }

    private static void CheckMemento(ReferenceCheck check, RunMemento memento)
    {
        IContentDefinitions content = check.Content;
        check.Require(content.Commanders, memento.CommanderId, "commander");
        check.RequireAll(content.Relics, memento.Relics, "relic");
        check.RequireAll(content.Items, memento.ItemStash, "stashed item");
        check.RequireAll(content.Items, memento.CommanderEquippedItemIds, "commander item");
        check.Require(content.AnomalyEvents, memento.ActiveEventId, "active event");

        // RecentlyOfferedCardIds is deliberately skipped: it only lowers the odds of re-offering a card, so a
        // removed card there is harmless and must not block the player from continuing.
        CheckDeck(check, memento.Deck);
        CheckPendingReward(check, memento.PendingReward);
        CheckShop(check, memento.ActiveShop);
        CheckRoomStates(check, memento);
    }

    private static void CheckDeck(ReferenceCheck check, IReadOnlyList<RunCardEntry> deck)
    {
        IContentDefinitions content = check.Content;
        foreach (RunCardEntry card in deck)
        {
            check.Require(content.Cards, card.CardDefId, "deck card");
            check.Require(content.Enchantments, card.EnchantmentId, "deck card enchantment");
            check.RequireAll(content.Items, card.EquippedItemIds, "deck card item");
        }
    }

    /// <summary>Offers held by the act transition, vault and armory screens.</summary>
    private static void CheckRoomStates(ReferenceCheck check, RunMemento memento)
    {
        IContentDefinitions content = check.Content;
        if (memento.PendingActTransition is { } transition)
        {
            check.RequireAll(content.Relics, transition.RelicChoices, "act transition relic choice");
            check.Require(content.Relics, transition.ClaimedRelicId, "act transition claimed relic");
            check.Require(content.Cosmetics, transition.CosmeticReward, "act transition cosmetic");
        }

        if (memento.ActiveVault is { } vault)
        {
            check.Require(content.Items, vault.OfferedItemId, "vault item");
            check.Require(content.Relics, vault.OfferedRelicId, "vault relic");
        }

        if (memento.ActiveArmory is { } armory)
        {
            check.RequireAll(content.Items, armory.GearChoices, "armory item");
            check.RequireAll(content.Cards, armory.RequisitionCards, "armory card");
        }
    }

    private static void CheckPendingReward(ReferenceCheck check, BattleRewardState? reward)
    {
        if (reward is null)
        {
            return;
        }

        IContentDefinitions content = check.Content;
        check.RequireAll(content.Cards, reward.CardChoices, "reward card choice");
        check.Require(content.Relics, reward.RelicReward, "reward relic");
        check.Require(content.Items, reward.ItemReward, "reward item");
        check.Require(content.Cosmetics, reward.CosmeticReward, "reward cosmetic");
    }

    private static void CheckShop(ReferenceCheck check, ShopState? shop)
    {
        if (shop is null)
        {
            return;
        }

        IContentDefinitions content = check.Content;
        check.RequireAll(content.Cards, shop.Cards.Select(static offer => offer.CardDefId), "shop card");
        check.RequireAll(content.Relics, shop.Relics.Select(static offer => offer.RelicDefId), "shop relic");
        check.RequireAll(content.Items, shop.Items.Select(static offer => offer.ItemDefId), "shop item");
    }

    private static void CheckMap(ReferenceCheck check, ActMap map)
    {
        foreach (MapNode node in map.Nodes)
        {
            check.Require(check.Content.Encounters, node.EncounterId, $"map node {node.Id.Value} encounter");
            check.Require(check.Content.AnomalyEvents, node.EventId, $"map node {node.Id.Value} event");
        }
    }

    /// <summary>Accumulates problems so the message lists every missing reference, not just the first.</summary>
    private sealed class ReferenceCheck(IContentDefinitions content)
    {
        public IContentDefinitions Content { get; } = content;

        public List<string> Missing { get; } = [];

        public void Require<TId, TDefinition>(IReadOnlyDictionary<TId, TDefinition> definitions, TId id, string role)
            where TId : struct
        {
            if (!definitions.ContainsKey(id))
            {
                Missing.Add($"{role} {id}");
            }
        }

        public void Require<TId, TDefinition>(IReadOnlyDictionary<TId, TDefinition> definitions, TId? id, string role)
            where TId : struct
        {
            if (id is { } present)
            {
                Require(definitions, present, role);
            }
        }

        public void RequireAll<TId, TDefinition>(IReadOnlyDictionary<TId, TDefinition> definitions, IEnumerable<TId> ids, string role)
            where TId : struct
        {
            foreach (TId id in ids)
            {
                Require(definitions, id, role);
            }
        }
    }
}
