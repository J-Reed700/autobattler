using AstralBreach.Application.Snapshots;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Client.Diagnostics.Goldens.Shrine;

/// <summary>
/// Shrine states the seeded run can't reach quickly, each made from the shrine's real snapshot by setting only the
/// snapshot fields that state needs.
/// </summary>
internal static class ShrineSnapshots
{
    // A third of the hull: below the share that turns a hull readout red.
    private const double LowHullShare = 1.0 / 3.0;

    /// <summary>The shrine showing <paramref name="anomaly"/>, an event of the catalog, with every choice selectable.</summary>
    public static RunSnapshot Showing(RunSnapshot shrine, AnomalyEventDefinition anomaly) => shrine with
    {
        PhaseState = shrine.PhaseState with
        {
            ActiveEvent = new AnomalyEventSnapshot(
                anomaly,
                [.. anomaly.Choices.Select((choice, index) => new AnomalyChoiceSnapshot(index, choice, Refusal: null, SalvageAffordable: true))])
        }
    };

    /// <summary>The shrine with the run holding <paramref name="salvage"/> Salvage and choice <paramref name="refusedChoiceIndex"/> refused for Salvage.</summary>
    public static RunSnapshot WithSalvageShortfall(RunSnapshot shrine, int salvage, int refusedChoiceIndex) =>
        WithChoiceRefused(
            shrine with { Inventory = shrine.Inventory with { Salvage = salvage } },
            refusedChoiceIndex,
            ShrineChoiceRefusal.InsufficientSalvage);

    /// <summary>The shrine with choice <paramref name="choiceIndex"/> marked refused by <paramref name="refusal"/>.</summary>
    public static RunSnapshot WithChoiceRefused(RunSnapshot shrine, int choiceIndex, ShrineChoiceRefusal refusal)
    {
        AnomalyEventSnapshot active = ActiveEvent(shrine);
        return shrine with
        {
            PhaseState = shrine.PhaseState with
            {
                ActiveEvent = active with
                {
                    Choices =
                    [
                        .. active.Choices.Select(choice =>
                            choice.Index == choiceIndex ? choice with { Refusal = refusal } : choice)
                    ]
                }
            }
        };
    }

    /// <summary>The shrine's own event with its first choice stripped of every change it makes.</summary>
    public static RunSnapshot FirstChoiceChangesNothing(RunSnapshot shrine)
    {
        AnomalyEventDefinition anomaly = ActiveEvent(shrine).Definition;
        AnomalyChoiceDefinition first = anomaly.Choices[0] with { Resources = default, Deck = default, Loadout = default };
        return Showing(shrine, anomaly with { Choices = [first, .. anomaly.Choices.Skip(1)] });
    }

    /// <summary>The shrine with the commander's hull down to a third.</summary>
    public static RunSnapshot LowHull(RunSnapshot shrine) => shrine with
    {
        Commander = shrine.Commander with { CurrentHp = (int)(shrine.Commander.MaxHp * LowHullShare) }
    };

    private static AnomalyEventSnapshot ActiveEvent(RunSnapshot shrine) =>
        shrine.PhaseState.ActiveEvent ?? throw new InvalidOperationException("The snapshot has no event to change.");
}
