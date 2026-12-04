using AstralBreach.Application.Snapshots;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Application.Tests.RunCharacterization;

/// <summary>
/// Issues commands in phases they don't belong to: the first time any run enters a phase, every other phase's
/// commands; the first time a run ends in victory and in defeat, every command there is, the loadout's included, all
/// of which it must refuse (including setting the mode after the run has ended).
/// </summary>
internal sealed class PhaseProbes(ExplorationContext context, ISet<RunPhase> probed)
{
    public void OnEnter(RunSnapshot snapshot)
    {
        ArgumentNullException.ThrowIfNull(snapshot);
        if (!probed.Add(snapshot.Phase))
        {
            return;
        }

        foreach (PhaseCommand command in PhaseCommands.All(snapshot, context.Picks).Where(c => c.Owner != snapshot.Phase))
        {
            context.Recorder.Refused(command.Label, command.Refusal, command.Action);
        }
    }

    public void AfterEnd(RunSnapshot snapshot)
    {
        ArgumentNullException.ThrowIfNull(snapshot);
        if (!probed.Add(snapshot.Phase))
        {
            return;
        }

        RunRecorder recorder = context.Recorder;
        foreach (PhaseCommand command in PhaseCommands.All(snapshot, context.Picks))
        {
            recorder.Refused(command.Label, command.Refusal, command.Action);
        }

        if (context.Picks.ItemNotIn([]) is { } item)
        {
            ProbeLoadout(snapshot, item);
        }

        BattleModeKind mode = snapshot.Settings.Mode;
        recorder.Refused($"set mode {mode} after the end", RunOperationError.WrongPhase, s => s.SetMode(mode));
    }

    private void ProbeLoadout(RunSnapshot snapshot, ItemDefId item)
    {
        RunRecorder recorder = context.Recorder;
        RunCardId card = snapshot.Inventory.Deck[0].RunCardId;
        const RunOperationError ended = RunOperationError.WrongPhase;
        recorder.Refused($"equip {item} on commander", ended, s => s.EquipItemOnCommander(item));
        recorder.Refused($"equip {item} on card {card}", ended, s => s.EquipItemOnCard(card, item));
        recorder.Refused($"unequip {item} from commander", ended, s => s.UnequipItemFromCommander(item));
        recorder.Refused($"unequip {item} from card {card}", ended, s => s.UnequipItemFromCard(card, item));
    }
}
