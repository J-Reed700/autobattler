using AstralBreach.Application.Ports;
using AstralBreach.Domain.Run;

namespace AstralBreach.Application.Services;

/// <summary>
/// Every content ID a saved run refers to, checked against the current catalog in one place. A save made
/// before content was removed would otherwise resume fine and then throw a KeyNotFoundException mid-run.
/// When <see cref="RunMemento"/> or a nested state type gains a content ID, add it here.
/// </summary>
internal static class SavedRunContentReferences
{
    /// <returns>
    /// Corrupt if a list holds a null entry, Incompatible naming every missing reference, or null when all resolve.
    /// </returns>
    public static SaveProblem? FindProblem(SavedRun savedRun, IContentCatalog catalog)
    {
        var check = new ReferenceCheck(catalog);
        CheckMemento(check, savedRun.Memento);
        CheckMap(check, savedRun.Map);

        if (check.NullEntries.Count > 0)
        {
            return SaveProblem.Corrupt($"Save has null entries in: {string.Join(", ", check.NullEntries)}.");
        }

        return check.Missing.Count > 0
            ? SaveProblem.Incompatible($"Save refers to content that no longer exists: {string.Join("; ", check.Missing)}.")
            : null;
    }

    private static void CheckMemento(ReferenceCheck check, RunMemento memento)
    {
        IContentCatalog catalog = check.Catalog;
        check.Require(catalog.Commanders, memento.CommanderId, "commander");
        check.RequireAll(catalog.Relics, memento.Relics, "relic");
        check.RequireAll(catalog.Items, memento.ItemStash, "stashed item");
        check.RequireAll(catalog.Items, memento.CommanderEquippedItemIds, "commander item");
        check.Require(catalog.AnomalyEvents, memento.ActiveEventId, "active event");
        check.Require(catalog.Cosmetics, memento.VictoryCosmeticReward, "victory cosmetic");

        // RecentlyOfferedCardIds is deliberately skipped: it only lowers the odds of re-offering a card, so a
        // removed card there is harmless and must not block the player from continuing.
        CheckDeck(check, memento.Deck);
        CheckPendingReward(check, memento.PendingReward);
        CheckShop(check, memento.ActiveShop);
        CheckRoomStates(check, memento);
    }

    private static void CheckDeck(ReferenceCheck check, IReadOnlyList<RunCardEntry> deck)
    {
        IContentCatalog catalog = check.Catalog;
        foreach (RunCardEntry? card in deck)
        {
            if (check.IsNullEntry(card, "deck"))
            {
                continue;
            }

            check.Require(catalog.Cards, card.CardDefId, "deck card");
            check.Require(catalog.Enchantments, card.EnchantmentId, "deck card enchantment");
            check.RequireAll(catalog.Items, card.EquippedItemIds, "deck card item");
        }
    }

    /// <summary>Offers held by the act transition, vault and armory screens.</summary>
    private static void CheckRoomStates(ReferenceCheck check, RunMemento memento)
    {
        IContentCatalog catalog = check.Catalog;
        if (memento.PendingActTransition is { } transition)
        {
            check.RequireAll(catalog.Relics, transition.RelicChoices, "act transition relic choice");
            check.Require(catalog.Relics, transition.ClaimedRelicId, "act transition claimed relic");
            check.Require(catalog.Cosmetics, transition.CosmeticReward, "act transition cosmetic");
        }

        if (memento.ActiveVault is { } vault)
        {
            check.Require(catalog.Items, vault.OfferedItemId, "vault item");
            check.Require(catalog.Relics, vault.OfferedRelicId, "vault relic");
        }

        if (memento.ActiveArmory is { } armory)
        {
            check.RequireAll(catalog.Items, armory.GearChoices, "armory item");
            check.RequireAll(catalog.Cards, armory.RequisitionCards, "armory card");
        }
    }

    private static void CheckPendingReward(ReferenceCheck check, BattleRewardState? reward)
    {
        if (reward is null)
        {
            return;
        }

        IContentCatalog catalog = check.Catalog;
        check.RequireAll(catalog.Cards, reward.CardChoices, "reward card choice");
        check.Require(catalog.Relics, reward.RelicReward, "reward relic");
        check.Require(catalog.Items, reward.ItemReward, "reward item");
        check.Require(catalog.Cosmetics, reward.CosmeticReward, "reward cosmetic");
    }

    private static void CheckShop(ReferenceCheck check, ShopState? shop)
    {
        if (shop is null)
        {
            return;
        }

        IContentCatalog catalog = check.Catalog;
        foreach (ShopCardOffer? offer in shop.Cards)
        {
            if (!check.IsNullEntry(offer, "shop cards"))
            {
                check.Require(catalog.Cards, offer.CardDefId, "shop card");
            }
        }

        foreach (ShopRelicOffer? offer in shop.Relics)
        {
            if (!check.IsNullEntry(offer, "shop relics"))
            {
                check.Require(catalog.Relics, offer.RelicDefId, "shop relic");
            }
        }

        foreach (ShopItemOffer? offer in shop.Items ?? [])
        {
            if (!check.IsNullEntry(offer, "shop items"))
            {
                check.Require(catalog.Items, offer.ItemDefId, "shop item");
            }
        }
    }

    private static void CheckMap(ReferenceCheck check, ActMap map)
    {
        foreach (MapNode node in map.Nodes)
        {
            check.Require(check.Catalog.Encounters, node.EncounterId, $"map node {node.Id.Value} encounter");
            check.Require(check.Catalog.AnomalyEvents, node.EventId, $"map node {node.Id.Value} event");
        }
    }

    /// <summary>Accumulates problems so the diagnostic lists every missing reference, not just the first.</summary>
    private sealed class ReferenceCheck(IContentCatalog catalog)
    {
        public IContentCatalog Catalog { get; } = catalog;

        public List<string> Missing { get; } = [];

        public List<string> NullEntries { get; } = [];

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

        public void RequireAll<TId, TDefinition>(
            IReadOnlyDictionary<TId, TDefinition> definitions,
            IEnumerable<TId>? ids,
            string role)
            where TId : struct
        {
            foreach (TId id in ids ?? [])
            {
                Require(definitions, id, role);
            }
        }

        /// <summary>
        /// The serializer rejects null members but not null elements inside a list, so those are caught here.
        /// </summary>
        public bool IsNullEntry<T>([System.Diagnostics.CodeAnalysis.NotNullWhen(false)] T? entry, string listName)
            where T : class
        {
            if (entry is not null)
            {
                return false;
            }

            if (!NullEntries.Contains(listName))
            {
                NullEntries.Add(listName);
            }

            return true;
        }
    }
}
