using AstralBreach.Application.Snapshots;
using AstralBreach.Application.Tests.GoldenMaster;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Application.Tests.RunCharacterization;

/// <summary>
/// Resolves an anomaly shrine. Choices rotate from visit to visit, skipping ones the run can't pay for after asking
/// for the first of them to see it refused. Runs with an odd rotation take a lethal choice whenever one is on offer,
/// so a shrine can end a run.
/// </summary>
internal sealed class ShrineVisit(ExplorationContext context)
{
    private int _visits = context.Run.RotationOffset;

    public void Play(RunSnapshot snapshot)
    {
        ArgumentNullException.ThrowIfNull(snapshot);
        AnomalyEventDefinition anomaly = RunPhaseState.Require(snapshot.PhaseState.ActiveEvent, snapshot.Phase);
        IReadOnlyList<AnomalyChoiceDefinition> choices = anomaly.Choices;
        int salvage = snapshot.Inventory.Salvage;
        int count = choices.Count;
        context.Recorder.Refused($"anomaly choice {count}", RunOperationError.InvalidChoiceIndex, s => s.ResolveAnomalyChoice(count));
        context.Recorder.Refused($"anomaly choice -1", RunOperationError.InvalidChoiceIndex, s => s.ResolveAnomalyChoice(-1));
        int unaffordable = IndexWhere(choices, c => !Affordable(c, salvage));
        if (unaffordable >= 0)
        {
            context.Recorder.Refused($"anomaly choice {unaffordable} with {salvage} salvage", RunOperationError.InsufficientSalvage,
                s => s.ResolveAnomalyChoice(unaffordable));
        }

        int choice = Choose(choices, salvage, snapshot.Commander.CurrentHp);
        context.Recorder.Do($"anomaly {anomaly.Id} choice {choice}", s => s.ResolveAnomalyChoice(choice));
    }

    private int Choose(IReadOnlyList<AnomalyChoiceDefinition> choices, int salvage, int hp)
    {
        int lethal = IndexWhere(choices, c => Affordable(c, salvage) && hp + c.HpDelta <= 0);
        if (lethal >= 0 && context.Run.RotationOffset % 2 == 1)
        {
            return lethal;
        }

        int start = _visits++ % choices.Count;
        for (int offset = 0; offset < choices.Count; offset++)
        {
            int index = (start + offset) % choices.Count;
            if (Affordable(choices[index], salvage))
            {
                return index;
            }
        }

        throw new InvalidOperationException("No anomaly choice is affordable.");
    }

    private static bool Affordable(AnomalyChoiceDefinition choice, int salvage) =>
        choice.SalvageDelta >= 0 || salvage >= -choice.SalvageDelta;

    private static int IndexWhere(IReadOnlyList<AnomalyChoiceDefinition> choices, Func<AnomalyChoiceDefinition, bool> match)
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
