using AstralBreach.Application.Snapshots;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Application.Tests.RunCharacterization;

/// <summary>
/// Equips and unequips items on the map: every item in the stash goes on the commander, then on the first unit
/// that has room, and each act starts by taking one item off the commander and one off a card. Each refusal the
/// loadout commands have is issued once per act, with arguments that also pin which check comes first.
/// </summary>
internal sealed class LoadoutProbes(ExplorationContext context)
{
    private int _fullProbedAct;

    public void ProbeRefusals(RunSnapshot snapshot)
    {
        ArgumentNullException.ThrowIfNull(snapshot);
        RunRecorder recorder = context.Recorder;
        ItemDefId missing = ContentPicks.MissingItem;
        RunCardId firstCard = snapshot.Inventory.Deck[0].RunCardId;
        recorder.Refused($"equip {missing} on commander", RunOperationError.UnknownItem, s => s.EquipItemOnCommander(missing));
        recorder.Refused($"equip {missing} on card {firstCard}", RunOperationError.UnknownItem, s => s.EquipItemOnCard(firstCard, missing));
        if (context.Picks.ItemHeldNowhere(snapshot) is { } nowhere)
        {
            ProbeItemHeldNowhere(snapshot, nowhere);
        }
    }

    private void ProbeItemHeldNowhere(RunSnapshot snapshot, ItemDefId nowhere)
    {
        RunRecorder recorder = context.Recorder;
        RunCardId noCard = ContentPicks.MissingRunCardId;
        bool commanderFull = snapshot.Commander.EquippedItemIds.Count >= snapshot.Inventory.MaxItemsPerUnit;
        recorder.Refused($"equip {nowhere} on commander",
            commanderFull ? RunOperationError.ItemSlotsFull : RunOperationError.ItemNotInStash, s => s.EquipItemOnCommander(nowhere));
        recorder.Refused($"equip {nowhere} on card {noCard}", RunOperationError.RunCardNotFound, s => s.EquipItemOnCard(noCard, nowhere));
        recorder.Refused($"unequip {nowhere} from card {noCard}", RunOperationError.RunCardNotFound, s => s.UnequipItemFromCard(noCard, nowhere));
        recorder.Refused($"unequip {nowhere} from commander", RunOperationError.ItemNotEquipped, s => s.UnequipItemFromCommander(nowhere));

        if (snapshot.Inventory.Deck.FirstOrDefault(static c => !c.Loadout.Gear.CanCarryItems) is { } spell)
        {
            recorder.Refused($"equip {nowhere} on card {spell.RunCardId} ({spell.Definition.Play.CardType})",
                RunOperationError.CardCannotEquipItems, s => s.EquipItemOnCard(spell.RunCardId, nowhere));
        }

        if (snapshot.Inventory.Deck.FirstOrDefault(static c => c.Loadout.Gear.CanCarryItems) is { } unit)
        {
            recorder.Refused($"equip {nowhere} on card {unit.RunCardId}", RunOperationError.ItemNotInStash,
                s => s.EquipItemOnCard(unit.RunCardId, nowhere));
            recorder.Refused($"unequip {nowhere} from card {unit.RunCardId}", RunOperationError.ItemNotEquipped,
                s => s.UnequipItemFromCard(unit.RunCardId, nowhere));
        }
    }

    public void UnequipOne(RunSnapshot snapshot)
    {
        ArgumentNullException.ThrowIfNull(snapshot);
        if (snapshot.Commander.EquippedItemIds.Count > 0)
        {
            ItemDefId item = snapshot.Commander.EquippedItemIds[0];
            context.Recorder.Do($"unequip {item} from commander", s => s.UnequipItemFromCommander(item));
        }

        if (snapshot.Inventory.Deck.FirstOrDefault(static c => c.Loadout.Gear.EquippedItemIds.Count > 0) is { } card)
        {
            ItemDefId item = card.Loadout.Gear.EquippedItemIds[^1];
            context.Recorder.Do($"unequip {item} from card {card.RunCardId}", s => s.UnequipItemFromCard(card.RunCardId, item));
        }
    }

    /// <summary>Equips the first stashed item where it fits; false when the stash is empty or nothing has room.</summary>
    public bool EquipFromStash(RunSnapshot snapshot)
    {
        ArgumentNullException.ThrowIfNull(snapshot);
        if (snapshot.Inventory.ItemStash.Count == 0)
        {
            return false;
        }

        ItemDefId item = snapshot.Inventory.ItemStash[0];
        int slots = snapshot.Inventory.MaxItemsPerUnit;
        if (snapshot.Commander.EquippedItemIds.Count < slots)
        {
            context.Recorder.Do($"equip {item} on commander", s => s.EquipItemOnCommander(item));
            return true;
        }

        ProbeFullSlots(snapshot, item);
        RunCardSnapshot? holder = snapshot.Inventory.Deck.FirstOrDefault(c => c.Loadout.Gear.CanCarryItems && c.Loadout.Gear.EquippedItemIds.Count < slots);
        if (holder is null)
        {
            return false;
        }

        context.Recorder.Do($"equip {item} on card {holder.RunCardId}", s => s.EquipItemOnCard(holder.RunCardId, item));
        return true;
    }

    private void ProbeFullSlots(RunSnapshot snapshot, ItemDefId item)
    {
        if (_fullProbedAct == snapshot.Progress.ActNumber)
        {
            return;
        }

        _fullProbedAct = snapshot.Progress.ActNumber;
        context.Recorder.Refused($"equip {item} on commander (full)", RunOperationError.ItemSlotsFull, s => s.EquipItemOnCommander(item));
        int slots = snapshot.Inventory.MaxItemsPerUnit;
        if (snapshot.Inventory.Deck.FirstOrDefault(c => c.Loadout.Gear.EquippedItemIds.Count >= slots) is { } full)
        {
            context.Recorder.Refused($"equip {item} on card {full.RunCardId} (full)", RunOperationError.ItemSlotsFull,
                s => s.EquipItemOnCard(full.RunCardId, item));
        }
    }
}
