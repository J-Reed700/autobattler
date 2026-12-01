using AstralBreach.Application.Snapshots;
using AstralBreach.Client.Presentation;
using AstralBreach.Domain.Content;

namespace AstralBreach.Client.Scenes.UI.Shrine;

/// <summary>
/// Turns the run into what the anomaly shrine shows: the commander's hull and the run's Salvage, and the active anomaly's
/// title, narrative and choices, each choice marked by whether the run can afford it.
/// </summary>
internal static class AnomalyShrineMapper
{
    /// <summary>What the anomaly shrine shows of <paramref name="run"/>.</summary>
    /// <exception cref="InvalidOperationException">The run has no active anomaly.</exception>
    public static AnomalyShrineModel Map(RunSnapshot run)
    {
        ArgumentNullException.ThrowIfNull(run);
        AnomalyEventDefinition anomaly = run.PhaseState.ActiveEvent ?? throw new InvalidOperationException(
            $"The anomaly shrine needs an active anomaly, but the run is in {run.Phase}.");

        RunCommanderSnapshot commander = run.Commander;
        int salvage = run.Inventory.Salvage;
        return new AnomalyShrineModel(
            new ShrineReadoutModel(
                HullReadoutText.For(commander.CurrentHp, commander.MaxHp),
                commander.CurrentHp,
                commander.MaxHp,
                SalvageAmountText.For(salvage)),
            anomaly.Title,
            anomaly.Description,
            [.. anomaly.Choices.Select((choice, index) => Choice(choice, index, salvage))]);
    }

    /// <summary>The card of <paramref name="choice"/>, the anomaly's choice at <paramref name="index"/>, for a run holding <paramref name="salvage"/>.</summary>
    public static ShrineChoiceModel Choice(AnomalyChoiceDefinition choice, int index, int salvage)
    {
        ArgumentNullException.ThrowIfNull(choice);
        bool affordable = choice.Resources.IsAffordableWith(salvage);
        return new ShrineChoiceModel(
            index,
            choice.Label,
            affordable,
            affordable ? "CHOOSE" : "NEED " + SalvageAmountText.For(-choice.Resources.SalvageDelta),
            ShrineOutcomeTokens.For(choice, affordable));
    }
}
