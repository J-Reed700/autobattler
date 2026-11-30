using AstralBreach.Application.Snapshots;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Client.Diagnostics;

/// <summary>
/// From the title screen, embarks on a new run with the title's default selections (first commander,
/// Tactical Clash, no breach depth) and the smoke seed, then waits for the act map.
/// </summary>
public sealed class NewRunStep
{
    private readonly SmokeContext _ctx;

    public NewRunStep(SmokeContext ctx)
    {
        _ctx = ctx ?? throw new ArgumentNullException(nameof(ctx));
    }

    public async Task RunAsync()
    {
        await _ctx.WaitForScreenAsync(PrimaryScreen.Title);
        await _ctx.ReachAsync(SmokeCheckpoint.Title, "title");

        _ctx.Step($"embark on a new run (first commander, Tactical Clash, seed {_ctx.Seed})");
        _ctx.Screens.Title.SmokeEmbark(_ctx.Seed);
        await _ctx.WaitForScreenAsync(PrimaryScreen.ActMap);

        RunSnapshot run = _ctx.Probe.Run;
        SmokeContext.Require(run.Settings.Seed == _ctx.Seed, $"run started with seed {run.Settings.Seed}, expected {_ctx.Seed}");
        SmokeContext.Require(
            run.Settings.Mode == BattleModeKind.TacticalClash,
            $"new run started in {run.Settings.Mode}, expected the title's default Tactical Clash");
        _ctx.Step($"act map shown: {run.Commander.Definition.Name}, act {run.Progress.ActNumber}, {run.Settings.Mode}, {run.Inventory.Deck.Count} cards");
        await _ctx.ReachAsync(SmokeCheckpoint.ActMap, "act-map");
    }
}
