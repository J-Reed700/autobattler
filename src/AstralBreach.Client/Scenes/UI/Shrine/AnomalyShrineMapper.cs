using AstralBreach.Application.Snapshots;
using AstralBreach.Client.Presentation;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Client.Scenes.UI.Shrine;

/// <summary>
/// Turns the run into what the anomaly shrine shows: the commander's hull and the run's Salvage, and the active anomaly's
/// title, narrative and choices, each choice carrying the Domain's own eligibility answer.
/// </summary>
internal static class AnomalyShrineMapper
{
    /// <summary>What the anomaly shrine shows of <paramref name="run"/>.</summary>
    /// <exception cref="InvalidOperationException">The run has no active anomaly.</exception>
    public static AnomalyShrineModel Map(RunSnapshot run)
    {
        ArgumentNullException.ThrowIfNull(run);
        AnomalyEventSnapshot anomaly = run.PhaseState.ActiveEvent ?? throw new InvalidOperationException(
            $"The anomaly shrine needs an active anomaly, but the run is in {run.Phase}.");

        return new AnomalyShrineModel(
            HullSalvageMapper.For(run),
            anomaly.Definition.Title,
            anomaly.Definition.Description,
            [.. anomaly.Choices.Select(Choice)]);
    }

    /// <summary>The card of <paramref name="choice"/>, carrying its Domain refusal into button wording and token tone.</summary>
    public static ShrineChoiceModel Choice(AnomalyChoiceSnapshot choice)
    {
        ArgumentNullException.ThrowIfNull(choice);
        bool salvageAffordable = choice.Refusal != ShrineChoiceRefusal.InsufficientSalvage;
        return new ShrineChoiceModel(
            choice.Index,
            choice.Definition.Label,
            choice.CanChoose,
            ShrineChoiceText.ButtonFor(choice.Definition, choice.Refusal),
            ShrineOutcomeTokens.For(choice.Definition, salvageAffordable));
    }
}
