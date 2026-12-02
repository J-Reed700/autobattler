using AstralBreach.Domain.Primitives;

namespace AstralBreach.Client.Diagnostics;

/// <summary>
/// Switches the run to Realtime Blitz with the act map's mode pill, fights one battle in that mode, and switches
/// back to Tactical Clash when the run survives.
/// </summary>
public sealed class BlitzBattleStep
{
    // Battle nodes appear on most floors, so a couple of hops always reach one on a valid map.
    private const int MaxNodesToReachBattle = 3;

    private readonly SmokeContext _ctx;
    private readonly MapWalker _walker;

    public BlitzBattleStep(SmokeContext ctx, MapWalker walker)
    {
        _ctx = ctx ?? throw new ArgumentNullException(nameof(ctx));
        _walker = walker ?? throw new ArgumentNullException(nameof(walker));
    }

    public async Task RunAsync()
    {
        await ToggleModeAsync(BattleModeKind.RealtimeBlitz);
        for (int hop = 0; hop < MaxNodesToReachBattle && !_ctx.Coverage.IsCovered(SmokeCheckpoint.BlitzBattle); hop++)
        {
            if (await _walker.VisitNextBattleAsync() == NodeOutcome.RunEnded)
            {
                break;
            }
        }

        SmokeContext.Require(
            _ctx.Coverage.IsCovered(SmokeCheckpoint.BlitzBattle),
            $"no Realtime Blitz battle was reached within {MaxNodesToReachBattle} map nodes");
        if (_ctx.Screens.Current == PrimaryScreen.ActMap)
        {
            await ToggleModeAsync(BattleModeKind.TacticalClash);
        }
    }

    private async Task ToggleModeAsync(BattleModeKind expected)
    {
        await _ctx.WaitForScreenAsync(PrimaryScreen.ActMap);
        _ctx.Step($"switch the run to {expected} with the act map mode pill");
        _ctx.Screens.ActMap.SmokeToggleMode();
        BattleModeKind actual = _ctx.Probe.Run.Settings.Mode;
        SmokeContext.Require(actual == expected, $"mode pill switched the run to {actual}, expected {expected}");
    }
}
