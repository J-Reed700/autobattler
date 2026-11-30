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

        _ctx.Step($"act map restored from the save: act {after.ActNumber}, {after.VisitedNodeIds.Count} nodes visited, " +
                  $"HP {after.CurrentHp}, {after.Salvage} salvage, {after.Relics.Count} relics");
        _ctx.Coverage.Mark(SmokeCheckpoint.SaveAndContinue);
    }

    private static void RequireSamePosition(RunSnapshot before, RunSnapshot after)
    {
        SmokeContext.Require(after.RunId == before.RunId, $"continued run {after.RunId}, expected {before.RunId}");
        SmokeContext.Require(
            after.CurrentNodeId == before.CurrentNodeId,
            $"continued run is at node {after.CurrentNodeId}, expected {before.CurrentNodeId}");
        SmokeContext.Require(
            after.VisitedNodeIds.SequenceEqual(before.VisitedNodeIds),
            $"continued run visited [{string.Join(", ", after.VisitedNodeIds)}], " +
            $"expected [{string.Join(", ", before.VisitedNodeIds)}]");
    }

    // Cheap checks that catch a save restoring the right position with the wrong run state.
    private static void RequireSameState(RunSnapshot before, RunSnapshot after)
    {
        SmokeContext.Require(after.CurrentHp == before.CurrentHp, $"continued run has {after.CurrentHp} HP, expected {before.CurrentHp}");
        SmokeContext.Require(after.Salvage == before.Salvage, $"continued run has {after.Salvage} salvage, expected {before.Salvage}");
        SmokeContext.Require(after.Relics.Count == before.Relics.Count, $"continued run has {after.Relics.Count} relics, expected {before.Relics.Count}");
        SmokeContext.Require(after.Deck.Count == before.Deck.Count, $"continued deck has {after.Deck.Count} cards, expected {before.Deck.Count}");
    }
}
