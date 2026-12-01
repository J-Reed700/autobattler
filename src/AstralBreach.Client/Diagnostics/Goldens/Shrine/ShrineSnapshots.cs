using AstralBreach.Application.Snapshots;
using AstralBreach.Domain.Content;

namespace AstralBreach.Client.Diagnostics.Goldens.Shrine;

/// <summary>
/// Shrine states the seeded run can't reach quickly, each made from the shrine's real snapshot by changing only what
/// the state needs.
/// </summary>
internal static class ShrineSnapshots
{
    // A third of the hull: below the share that turns a hull readout red.
    private const double LowHullShare = 1.0 / 3.0;

    /// <summary>The shrine showing <paramref name="anomaly"/>, an event of the catalog, instead of its own.</summary>
    public static RunSnapshot Showing(RunSnapshot shrine, AnomalyEventDefinition anomaly) =>
        shrine with { PhaseState = shrine.PhaseState with { ActiveEvent = anomaly } };

    /// <summary>The shrine with the run holding <paramref name="salvage"/> Salvage.</summary>
    public static RunSnapshot WithSalvage(RunSnapshot shrine, int salvage) =>
        shrine with { Inventory = shrine.Inventory with { Salvage = salvage } };

    /// <summary>The shrine's own event with its first choice stripped of every change it makes.</summary>
    public static RunSnapshot FirstChoiceChangesNothing(RunSnapshot shrine)
    {
        AnomalyEventDefinition anomaly = Event(shrine);
        AnomalyChoiceDefinition first = anomaly.Choices[0] with { Resources = default, Deck = default, Loadout = default };
        return Showing(shrine, anomaly with { Choices = [first, .. anomaly.Choices.Skip(1)] });
    }

    /// <summary>The shrine with the commander's hull down to a third.</summary>
    public static RunSnapshot LowHull(RunSnapshot shrine) => shrine with
    {
        Commander = shrine.Commander with { CurrentHp = (int)(shrine.Commander.MaxHp * LowHullShare) }
    };

    /// <summary>The shrine screen's snapshot with no event in it.</summary>
    public static RunSnapshot NoEvent(RunSnapshot shrine) => shrine with { PhaseState = shrine.PhaseState with { ActiveEvent = null } };

    private static AnomalyEventDefinition Event(RunSnapshot shrine) =>
        shrine.PhaseState.ActiveEvent ?? throw new InvalidOperationException("The snapshot has no event to change.");
}
