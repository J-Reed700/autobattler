using System.Collections.Immutable;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Run;

/// <summary>
/// Moving items between the stash and their carriers, the deck's fielded cards and the commander, at any point of a run
/// that hasn't ended. A carrier holds at most <see cref="RunLoadout.MaxItemsPerUnit"/> items. The item to equip is the
/// player's choice, so one the content doesn't define is refused before anything else.
/// </summary>
internal static class LoadoutActions
{
    public static RunChange EquipOnCard(RunState state, RunContent content, RunCardId runCardId, ItemDefId itemId)
    {
        if (!content.Items.ContainsKey(itemId))
        {
            return RunChange.Refused(RunOperationError.UnknownItem);
        }

        if (state.Position.IsOver)
        {
            return RunChange.Refused(RunOperationError.WrongPhase);
        }

        if (state.Deck.Find(runCardId) is not { } card)
        {
            return RunChange.Refused(RunOperationError.RunCardNotFound);
        }

        RunOperationError refusal = !RunCardKinds.CanCarryItems(content.Cards[card.CardDefId]) ? RunOperationError.CardCannotEquipItems
            : !state.Loadout.ItemStash.Contains(itemId) ? RunOperationError.ItemNotInStash
            : !RunLoadout.HasFreeItemSlot(card.EquippedItemIds.Count) ? RunOperationError.ItemSlotsFull
            : RunOperationError.None;
        return refusal != RunOperationError.None
            ? RunChange.Refused(refusal)
            : RunChange.To(state with
            {
                Loadout = state.Loadout.Unstashing(itemId),
                Deck = state.Deck.Replacing(card with { EquippedItemIds = [.. card.EquippedItemIds, itemId] })
            });
    }

    public static RunChange UnequipFromCard(RunState state, RunCardId runCardId, ItemDefId itemId)
    {
        if (state.Position.IsOver)
        {
            return RunChange.Refused(RunOperationError.WrongPhase);
        }

        if (state.Deck.Find(runCardId) is not { } card)
        {
            return RunChange.Refused(RunOperationError.RunCardNotFound);
        }

        if (!card.EquippedItemIds.Contains(itemId))
        {
            return RunChange.Refused(RunOperationError.ItemNotEquipped);
        }

        ImmutableArray<ItemDefId> carried = [.. card.EquippedItemIds];
        return RunChange.To(state with
        {
            Loadout = state.Loadout.Stashing(itemId),
            Deck = state.Deck.Replacing(card with { EquippedItemIds = carried.Remove(itemId) })
        });
    }

    public static RunChange EquipOnCommander(RunState state, RunContent content, ItemDefId itemId)
    {
        RunLoadout loadout = state.Loadout;
        RunOperationError refusal = !content.Items.ContainsKey(itemId) ? RunOperationError.UnknownItem
            : state.Position.IsOver ? RunOperationError.WrongPhase
            : !RunLoadout.HasFreeItemSlot(loadout.CommanderItems.Length) ? RunOperationError.ItemSlotsFull
            : !loadout.ItemStash.Contains(itemId) ? RunOperationError.ItemNotInStash
            : RunOperationError.None;
        return refusal != RunOperationError.None
            ? RunChange.Refused(refusal)
            : RunChange.To(state with
            {
                Loadout = loadout.Unstashing(itemId) with { CommanderItems = loadout.CommanderItems.Add(itemId) }
            });
    }

    public static RunChange UnequipFromCommander(RunState state, ItemDefId itemId)
    {
        RunLoadout loadout = state.Loadout;
        RunOperationError refusal = state.Position.IsOver ? RunOperationError.WrongPhase
            : !loadout.CommanderItems.Contains(itemId) ? RunOperationError.ItemNotEquipped
            : RunOperationError.None;
        return refusal != RunOperationError.None
            ? RunChange.Refused(refusal)
            : RunChange.To(state with
            {
                Loadout = loadout.Stashing(itemId) with { CommanderItems = loadout.CommanderItems.Remove(itemId) }
            });
    }
}
