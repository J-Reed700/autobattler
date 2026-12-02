using AstralBreach.Application.Snapshots;

namespace AstralBreach.Client.Diagnostics;

/// <summary>
/// From the act map, saves and returns to the title, continues the saved run, and checks that the act map
/// comes back showing the same run at the same position with the same state.
/// </summary>
public sealed class SaveContinueStep
{
    private readonly SmokeContext _ctx;

    public SaveContinueStep(SmokeContext ctx)
    {
        _ctx = ctx ?? throw new ArgumentNullException(nameof(ctx));
    }

    public async Task RunAsync()
    {
        SmokeContext.Require(_ctx.Screens.Current == PrimaryScreen.ActMap, "save & continue starts from the act map");
        RunSnapshot before = _ctx.Probe.Run;

        _ctx.Step("save & return to title from the act map menu");
        _ctx.Screens.ActMap.SmokeSaveAndReturnToTitle();
        await _ctx.WaitForScreenAsync(PrimaryScreen.Title);

        _ctx.Step("continue the saved run from the title");
        _ctx.Screens.Title.SmokeContinue();
        await _ctx.WaitForScreenAsync(PrimaryScreen.ActMap);

        RunSnapshot after = _ctx.Probe.Run;
        RequireSamePosition(before, after);
        RequireSameState(before, after);

        _ctx.Step($"act map restored from the save: act {after.Progress.ActNumber}, {after.Map.Route.VisitedNodeIds.Count} nodes visited, " +
                  $"HP {after.Commander.CurrentHp}, {after.Inventory.Salvage} salvage, {after.Inventory.Relics.Count} relics");
        _ctx.Coverage.Mark(SmokeCheckpoint.SaveAndContinue);
    }

    private static void RequireSamePosition(RunSnapshot before, RunSnapshot after)
    {
        SmokeContext.Require(after.Settings.RunId == before.Settings.RunId, $"continued run {after.Settings.RunId}, expected {before.Settings.RunId}");
        SmokeContext.Require(
            after.Map.Route.CurrentNodeId == before.Map.Route.CurrentNodeId,
            $"continued run is at node {after.Map.Route.CurrentNodeId}, expected {before.Map.Route.CurrentNodeId}");
        SmokeContext.Require(
            after.Map.Route.VisitedNodeIds.SequenceEqual(before.Map.Route.VisitedNodeIds),
            $"continued run visited [{string.Join(", ", after.Map.Route.VisitedNodeIds)}], " +
            $"expected [{string.Join(", ", before.Map.Route.VisitedNodeIds)}]");
    }

    // Cheap checks that catch a save restoring the right position with the wrong run state.
    private static void RequireSameState(RunSnapshot before, RunSnapshot after)
    {
        SmokeContext.Require(after.Commander.CurrentHp == before.Commander.CurrentHp, $"continued run has {after.Commander.CurrentHp} HP, expected {before.Commander.CurrentHp}");
        SmokeContext.Require(after.Inventory.Salvage == before.Inventory.Salvage, $"continued run has {after.Inventory.Salvage} salvage, expected {before.Inventory.Salvage}");
        SmokeContext.Require(after.Inventory.Relics.Count == before.Inventory.Relics.Count, $"continued run has {after.Inventory.Relics.Count} relics, expected {before.Inventory.Relics.Count}");
        SmokeContext.Require(after.Inventory.Deck.Count == before.Inventory.Deck.Count, $"continued deck has {after.Inventory.Deck.Count} cards, expected {before.Inventory.Deck.Count}");
    }
}
