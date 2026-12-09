using AstralBreach.Domain.Content;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Run;

/// <summary>
/// Every content ID a run refers to, checked against the content in one place: what a new run starts with, the map
/// each next act is played on, and everything a restored run holds. A reference that doesn't resolve would otherwise be
/// taken and then throw a KeyNotFoundException mid-run. When <see cref="RunMemento"/> or a nested state type gains a
/// content ID, add it here.
/// </summary>
internal static class RunContentReferences
{
    /// <summary>Checks a new run's commander, with its unit, starter deck and starting relic, and the first act's map.</summary>
    /// <exception cref="UnknownContentException">A reference doesn't resolve; the message names every one that doesn't.</exception>
    public static void CheckStart(CommanderDefinition commander, ActMap map, IContentDefinitions content)
    {
        var check = new ReferenceCheck();
        check.Require(content.Commanders, commander.Id, "commander");
        check.Require(content.Units, commander.UnitDefId, "commander unit");
        check.RequireAll(content.Cards, commander.StartingKit.DeckCardIds.Distinct(), "starter deck card");
        check.Require(content.Relics, commander.StartingKit.RelicId, "starting relic");
        CheckMap(check, map, content.Encounters, content.AnomalyEvents);
        check.ThrowIfMissing("A new run refers to content that doesn't exist");
    }

    /// <summary>Checks the map the run's next act is played on.</summary>
    /// <exception cref="UnknownContentException">A reference doesn't resolve; the message names every one that doesn't.</exception>
    public static void CheckNextAct(ActMap map, RunContent content)
    {
        var check = new ReferenceCheck();
        CheckMap(check, map, content.Encounters, content.AnomalyEvents);
        check.ThrowIfMissing($"Act {map.ActNumber}'s map refers to content that doesn't exist");
    }

    /// <summary>Checks a restored run and the map it is played on.</summary>
    /// <exception cref="UnknownContentException">A reference doesn't resolve; the message names every one that doesn't.</exception>
    public static void Check(RunMemento memento, ActMap map, IContentDefinitions content)
    {
        var check = new ReferenceCheck();
        CheckMemento(check, memento, content);
        CheckMap(check, map, content.Encounters, content.AnomalyEvents);
        check.ThrowIfMissing("Save refers to content that no longer exists");
    }

    private static void CheckMemento(ReferenceCheck check, RunMemento memento, IContentDefinitions content)
    {
        check.Require(content.Commanders, memento.Identity.CommanderId, "commander");
        check.RequireAll(content.Relics, memento.Loadout.Relics, "relic");
        check.RequireAll(content.Items, memento.Loadout.ItemStash, "stashed item");
        check.RequireAll(content.Items, memento.Loadout.CommanderItems, "commander item");
        check.Require(content.AnomalyEvents, memento.Position.Room.ActiveEventId, "active event");

        // The offer history's recent cards are deliberately skipped: they only lower the odds of re-offering a card, so a
        // removed card there is harmless and must not block the player from continuing.
        CheckDeck(check, memento.Deck.Cards, content);
        CheckPendingReward(check, memento.Position.Room.PendingReward, content);
        CheckShop(check, memento.Position.Room.Stops.Shop, content);
        CheckRoomStates(check, memento, content);
    }

    private static void CheckDeck(ReferenceCheck check, IReadOnlyList<RunCardEntry> deck, IContentDefinitions content)
    {
        foreach (RunCardEntry card in deck)
        {
            check.Require(content.Cards, card.CardDefId, "deck card");
            check.Require(content.Enchantments, card.EnchantmentId, "deck card enchantment");
            check.RequireAll(content.Items, card.EquippedItemIds, "deck card item");
        }
    }

    /// <summary>Offers held by the act transition, vault and armory screens.</summary>
    private static void CheckRoomStates(ReferenceCheck check, RunMemento memento, IContentDefinitions content)
    {
        if (memento.Position.Room.PendingActTransition is { } transition)
        {
            check.RequireAll(content.Relics, transition.RelicChoices, "act transition relic choice");
            check.Require(content.Relics, transition.ClaimedRelicId, "act transition claimed relic");
            check.Require(content.Relics, transition.Awards.AwakenedBounty?.RelicId, "act transition bounty relic");
            check.Require(content.Cosmetics, transition.CosmeticReward, "act transition cosmetic");
        }

        if (memento.Position.Room.Stops.Vault is { } vault)
        {
            check.Require(content.Items, vault.OfferedItemId, "vault item");
            check.Require(content.Relics, vault.OfferedRelicId, "vault relic");
        }

        if (memento.Position.Room.Stops.Armory is { } armory)
        {
            check.RequireAll(content.Items, armory.GearChoices, "armory item");
            check.RequireAll(content.Cards, armory.RequisitionCards, "armory card");
        }
    }

    private static void CheckPendingReward(ReferenceCheck check, BattleRewardState? reward, IContentDefinitions content)
    {
        if (reward is null)
        {
            return;
        }

        check.RequireAll(content.Cards, reward.CardDraft.Choices, "reward card choice");
        check.Require(content.Relics, reward.MajorSpoils.Relic, "reward relic");
        check.Require(content.Items, reward.MajorSpoils.Item, "reward item");
        check.Require(content.Cosmetics, reward.CosmeticReward, "reward cosmetic");
    }

    private static void CheckShop(ReferenceCheck check, ShopState? shop, IContentDefinitions content)
    {
        if (shop is null)
        {
            return;
        }

        check.RequireAll(content.Cards, shop.Cards.Select(static offer => offer.CardDefId), "shop card");
        check.RequireAll(content.Relics, shop.Relics.Select(static offer => offer.RelicDefId), "shop relic");
        check.RequireAll(content.Items, shop.Items.Select(static offer => offer.ItemDefId), "shop item");
    }

    private static void CheckMap(
        ReferenceCheck check,
        ActMap map,
        IReadOnlyDictionary<EncounterDefId, EncounterDefinition> encounters,
        IReadOnlyDictionary<AnomalyEventDefId, AnomalyEventDefinition> events)
    {
        foreach (MapNode node in map.Nodes)
        {
            check.Require(encounters, node.EncounterId, $"map node {node.Id.Value} encounter");
            check.Require(events, node.EventId, $"map node {node.Id.Value} event");
        }
    }

    /// <summary>Accumulates problems so the message lists every missing reference, not just the first.</summary>
    private sealed class ReferenceCheck
    {
        private readonly List<string> _missing = [];

        /// <exception cref="UnknownContentException">A reference didn't resolve; the message is <paramref name="problem"/>, then every one that didn't.</exception>
        public void ThrowIfMissing(string problem)
        {
            if (_missing.Count > 0)
            {
                throw new UnknownContentException($"{problem}: {string.Join("; ", _missing)}.");
            }
        }

        public void Require<TId, TDefinition>(IReadOnlyDictionary<TId, TDefinition> definitions, TId id, string role)
            where TId : struct
        {
            if (!definitions.ContainsKey(id))
            {
                _missing.Add($"{role} {id}");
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
