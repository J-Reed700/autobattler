using AstralBreach.Application.Snapshots;
using AstralBreach.Client.Presentation;
using AstralBreach.Domain.Content;

namespace AstralBreach.Client.Scenes.UI.MapNavigation;

/// <summary>
/// Turns a run into what the act map's header bar shows: the act, the commander, the hull, Salvage, floor and breach
/// readouts, the relics, and the mode and deck buttons.
/// </summary>
internal static class HudMapper
{
    /// <summary>What the header bar shows of <paramref name="run"/>.</summary>
    public static HudModel Map(RunSnapshot run) => Map(run, CommanderCosmeticLook.Empty);

    /// <summary>What the header bar shows of <paramref name="run"/> with <paramref name="cosmetics"/>.</summary>
    public static HudModel Map(RunSnapshot run, CommanderCosmeticLook cosmetics)
    {
        ArgumentNullException.ThrowIfNull(run);
        ArgumentNullException.ThrowIfNull(cosmetics);
        return new HudModel(
            Act(run.Progress),
            Commander(run.Commander.Definition, cosmetics),
            Telemetry(run),
            [.. run.Inventory.Relics.Select(RunTelemetryMapper.Relic)],
            new CommandButtonsModel(BattleModeText.TopBarReading(run.Settings.Mode), RunTelemetryMapper.Deck(run.Inventory)));
    }

    private static ActHeaderModel Act(RunProgressSnapshot progress) => new(
        progress.ActNumber,
        StarChartTheme.GetActSubtitle(progress.ActNumber).ToUpperInvariant(),
        $"ACT {progress.ActNumber} / {progress.TotalActs} — {StarChartTheme.GetActTitle(progress.ActNumber)}");

    private static CommanderBadgeModel Commander(CommanderDefinition commander, CommanderCosmeticLook cosmetics) => new(
        commander.UnitDefId,
        commander.Name,
        CommanderText.NameAndTitle(commander),
        cosmetics);

    private static TelemetryModel Telemetry(RunSnapshot run) => new(
        HullSalvageMapper.For(run),
        $"FLOOR {FloorNumber(run.Map)} / {run.Map.TotalFloors}",
        RunTelemetryMapper.Depth(run.Settings.BreachDepth));

    // The floor the commander stands on, counted from 1; 0 before the first jump.
    private static int FloorNumber(ActMapSnapshot map) =>
        map.Route.CurrentNodeId is { } at ? map.GetNode(at).Placement.Floor + 1 : 0;
}
