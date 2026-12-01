using AstralBreach.Application.Snapshots;
using AstralBreach.Client.Presentation;
using AstralBreach.Domain.Content;

namespace AstralBreach.Client.Scenes.UI.Shrine;

/// <summary>
/// Turns the run into what the anomaly shrine shows: the commander's hull and the run's Salvage, and the active anomaly's
/// title, narrative and choices, each choice marked by whether the run can afford it. Without an active anomaly the
/// shrine lies dormant and offers nothing.
/// </summary>
internal static class AnomalyShrineMapper
{
    /// <summary>What the anomaly shrine shows of <paramref name="run"/>.</summary>
    public static AnomalyShrineModel Map(RunSnapshot run)
    {
        ArgumentNullException.ThrowIfNull(run);
        RunCommanderSnapshot commander = run.Commander;
        int salvage = run.Inventory.Salvage;
        AnomalyEventDefinition? anomaly = run.PhaseState.ActiveEvent;
        return new AnomalyShrineModel(
            new ShrineReadoutModel(
                HullReadoutText.For(commander.CurrentHp, commander.MaxHp),
                commander.CurrentHp,
                commander.MaxHp,
                SalvageAmountText.For(salvage)),
            anomaly?.Title ?? "Dormant Shrine",
            anomaly?.Description ?? "The anomaly signal has already dissipated.",
            anomaly is null ? [] : [.. anomaly.Choices.Select((choice, index) => Choice(choice, index, salvage))]);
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
