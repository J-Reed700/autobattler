using AstralBreach.Application.Snapshots;
using AstralBreach.Client.Presentation;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Client.Scenes.UI.MapNavigation;

/// <summary>
/// Turns a run into what the act map's header bar shows: the act, the commander, the hull, Salvage, floor and breach
/// readouts, the relics, and the mode and deck buttons.
/// </summary>
internal static class HudMapper
{
    // From this depth on the breach readout reads in the enemy's red.
    private const int HarshDepth = 3;

    /// <summary>What the header bar shows of <paramref name="run"/>.</summary>
    public static HudModel Map(RunSnapshot run)
    {
        ArgumentNullException.ThrowIfNull(run);
        return new HudModel(
            Act(run.Progress),
            Commander(run.Commander.Definition),
            Telemetry(run),
            [.. run.Inventory.Relics.Select(Relic)],
            Buttons(run.Settings.Mode, run.Inventory));
    }

    private static ActHeaderModel Act(RunProgressSnapshot progress) => new(
        progress.ActNumber,
        StarChartTheme.GetActSubtitle(progress.ActNumber).ToUpperInvariant(),
        $"ACT {progress.ActNumber} / {progress.TotalActs} — {StarChartTheme.GetActTitle(progress.ActNumber)}");

    private static CommanderBadgeModel Commander(CommanderDefinition commander) => new(
        commander.UnitDefId,
        NameInitialText.For(commander.Name),
        commander.Name,
        string.IsNullOrWhiteSpace(commander.Title) ? commander.Name : $"{commander.Name} — {commander.Title}");

    private static TelemetryModel Telemetry(RunSnapshot run) => new(
        new HullReadout(HullReadoutText.For(run.Commander.CurrentHp, run.Commander.MaxHp), run.Commander.CurrentHp, run.Commander.MaxHp),
        SalvageAmountText.For(run.Inventory.Salvage),
        $"FLOOR {FloorNumber(run.Map)} / {run.Map.TotalFloors}",
        Depth(run.Settings.BreachDepth));

    // The floor the commander stands on, counted from 1; 0 before the first jump.
    private static int FloorNumber(ActMapSnapshot map) =>
        map.Route.CurrentNodeId.HasValue && map.TryGetNode(map.Route.CurrentNodeId.Value) is { } current ? current.Placement.Floor + 1 : 0;

    private static DepthReadout? Depth(int depth)
    {
        if (depth <= 0)
        {
            return null;
        }

        BreachDepthModifiers modifiers = BreachDepthModifiers.ForDepth(depth);
        return new DepthReadout($"DEPTH {depth}", depth >= HarshDepth, $"{modifiers.Title}: {string.Join(" ", modifiers.ActiveRuleSummaries)}");
    }

    private static RelicChipModel Relic(RelicDefinition relic) =>
        new(relic.Name, $"{relic.Name} [{relic.Rarity}]\n{relic.Description}", relic.Rarity);

    private static CommandButtonsModel Buttons(BattleModeKind mode, RunInventorySnapshot inventory)
    {
        int stash = inventory.ItemStash.Count;
        return new CommandButtonsModel(
            mode == BattleModeKind.TacticalClash ? "MODE: CLASH" : "MODE: BLITZ",
            stash > 0 ? $"DECK ({inventory.Deck.Count} · {stash} GEAR)" : $"DECK ({inventory.Deck.Count})",
            stash > 0,
            stash > 0
                ? $"Open Command Deck & Cybernetic Armory ({stash} unequipped gear item(s) in stash!)"
                : "Open Command Deck & Cybernetic Armory");
    }
}
