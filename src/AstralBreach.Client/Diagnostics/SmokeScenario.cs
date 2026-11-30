namespace AstralBreach.Client.Diagnostics;

/// <summary>
/// The smoke run's script: new run, overlays, first node, save &amp; continue, the rest of act one in Tactical
/// Clash up to the act transition, then one Realtime Blitz battle. A lost run is restarted from the title, and the
/// route planner remembers which screens earlier runs showed, so a retry heads for the ones still missing.
/// </summary>
public sealed class SmokeScenario
{
    // An act has twelve floors and the walk stops at the act transition, so this only trips on a broken map flow.
    private const int MaxNodesPerAct = 14;

    // Each run takes a few seconds; three tries reach the act transition on most seeds without nearing the watchdog.
    private const int MaxActOneAttempts = 3;

    private readonly SmokeContext _ctx;
    private readonly MapWalker _walker;

    public SmokeScenario(SmokeContext ctx)
    {
        _ctx = ctx ?? throw new ArgumentNullException(nameof(ctx));
        _walker = new MapWalker(ctx);
    }

    public async Task RunAsync()
    {
        _ctx.Step(_ctx.Screenshots.Status);
        await new NewRunStep(_ctx).RunAsync();
        await new OverlayStep(_ctx).RunAsync();

        // Save after a fight rather than on the empty opening map, so the save carries visited nodes and rewards.
        NodeOutcome firstNode = await _walker.VisitNextNodeAsync();
        await RestartIfEndedAsync(firstNode);
        await new SaveContinueStep(_ctx).RunAsync();

        for (int attempt = 1; attempt <= MaxActOneAttempts; attempt++)
        {
            NodeOutcome actEnd = await WalkToActEndAsync();
            await RestartIfEndedAsync(actEnd);
            if (actEnd != NodeOutcome.RunEnded)
            {
                break;
            }
        }

        await new BlitzBattleStep(_ctx, _walker).RunAsync();

        _ctx.Step(_ctx.Coverage.Describe());
        _ctx.Coverage.EnsureRequiredCovered();
    }

    private async Task<NodeOutcome> WalkToActEndAsync()
    {
        for (int visited = 0; visited < MaxNodesPerAct; visited++)
        {
            NodeOutcome outcome = await _walker.VisitNextNodeAsync();
            if (outcome != NodeOutcome.BackOnMap)
            {
                return outcome;
            }
        }

        throw new SmokeTestFailure($"act did not end within {MaxNodesPerAct} map nodes");
    }

    private async Task RestartIfEndedAsync(NodeOutcome outcome)
    {
        if (outcome != NodeOutcome.RunEnded)
        {
            return;
        }

        _ctx.Step("return to title from the run summary to start over");
        _ctx.Screens.RunEnd.SmokeReturnToTitle();
        await new NewRunStep(_ctx).RunAsync();
    }
}
