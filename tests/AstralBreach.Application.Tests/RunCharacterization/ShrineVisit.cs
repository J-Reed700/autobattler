using AstralBreach.Application.Snapshots;
using AstralBreach.Application.Tests.GoldenMaster;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Application.Tests.RunCharacterization;

/// <summary>
/// Resolves an anomaly shrine. Choices rotate from visit to visit, skipping ones the run refuses after asking for the
/// first unaffordable one to see it refused. Runs with an odd rotation take a lethal choice whenever one is on offer,
/// so a shrine can end a run.
/// </summary>
internal sealed class ShrineVisit(ExplorationContext context)
{
    private int _visits = context.Run.RotationOffset;

    public void Play(RunSnapshot snapshot)
    {
        ArgumentNullException.ThrowIfNull(snapshot);
        AnomalyEventSnapshot anomaly = RunPhaseState.Require(snapshot.PhaseState.ActiveEvent, snapshot.Phase);
        IReadOnlyList<AnomalyChoiceSnapshot> choices = anomaly.Choices;
        int salvage = snapshot.Inventory.Salvage;
        int count = choices.Count;
        context.Recorder.Refused($"anomaly choice {count}", RunOperationError.InvalidChoiceIndex, s => s.ResolveAnomalyChoice(count));
        context.Recorder.Refused($"anomaly choice -1", RunOperationError.InvalidChoiceIndex, s => s.ResolveAnomalyChoice(-1));
        int unaffordable = IndexWhere(choices, static c => c.Refusal == ShrineChoiceRefusal.InsufficientSalvage);
        if (unaffordable >= 0)
        {
            context.Recorder.Refused($"anomaly choice {unaffordable} with {salvage} salvage", RunOperationError.InsufficientSalvage,
                s => s.ResolveAnomalyChoice(unaffordable));
        }

        int choice = Choose(choices, snapshot.Commander.CurrentHp);
        context.Recorder.Do($"anomaly {anomaly.Definition.Id} choice {choice}", s => s.ResolveAnomalyChoice(choice));
    }

    private int Choose(IReadOnlyList<AnomalyChoiceSnapshot> choices, int hp)
    {
        int lethal = IndexWhere(choices, c => c.CanChoose && hp + c.Definition.Resources.HpDelta <= 0);
        if (lethal >= 0 && context.Run.RotationOffset % 2 == 1)
        {
            return lethal;
        }

        int start = _visits++ % choices.Count;
        for (int offset = 0; offset < choices.Count; offset++)
        {
            int index = (start + offset) % choices.Count;
            if (choices[index].CanChoose)
            {
                return index;
            }
        }

        throw new InvalidOperationException("No anomaly choice is selectable.");
    }

    private static int IndexWhere(IReadOnlyList<AnomalyChoiceSnapshot> choices, Func<AnomalyChoiceSnapshot, bool> match)
    {
        for (int i = 0; i < choices.Count; i++)
        {
            if (match(choices[i]))
            {
                return i;
            }
        }

        return -1;
    }
}
