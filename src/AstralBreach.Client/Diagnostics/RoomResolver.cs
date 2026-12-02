using AstralBreach.Application.Snapshots;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Client.Diagnostics;

/// <summary>
/// After a map node is selected, works through whatever screens it opens (battle, reward, forge, market,
/// shrine, vault, armory, act transition) until the client is back on the act map or the run has ended.
/// Each room is left through its own primary action, so every phase screen is exercised once per visit.
/// </summary>
public sealed class RoomResolver
{
    // A node opens at most a battle followed by its aftermath screen; more means the flow is looping.
    private const int MaxScreensPerNode = 4;

    private readonly SmokeContext _ctx;
    private readonly BattleStep _battle;

    public RoomResolver(SmokeContext ctx)
    {
        _ctx = ctx ?? throw new ArgumentNullException(nameof(ctx));
        _battle = new BattleStep(ctx);
    }

    public async Task<NodeOutcome> ResolveUntilMapAsync(int actNumber)
    {
        for (int screenIndex = 0; screenIndex < MaxScreensPerNode; screenIndex++)
        {
            PrimaryScreen screen = _ctx.Screens.Current;
            switch (screen)
            {
                case PrimaryScreen.ActMap:
                    return _ctx.Probe.Run.Progress.ActNumber > actNumber ? NodeOutcome.NextAct : NodeOutcome.BackOnMap;
                case PrimaryScreen.RunEnd:
                    await _ctx.ReachAsync(SmokeCheckpoint.RunEnd, "run-end");
                    _ctx.Step($"run summary shown: {_ctx.Probe.Run.Phase} in act {_ctx.Probe.Run.Progress.ActNumber}");
                    return NodeOutcome.RunEnded;
                case PrimaryScreen.Battle:
                    await _battle.RunAsync();
                    break;
                default:
                    await ResolveRoomAsync(screen);
                    break;
            }
        }

        throw new SmokeTestFailure($"map node did not return to the act map within {MaxScreensPerNode} screens");
    }

    private Task ResolveRoomAsync(PrimaryScreen screen) => screen switch
    {
        PrimaryScreen.ForgeCamp => LeaveRoomAsync(
            screen, SmokeCheckpoint.ForgeCamp, "forge camp: repair hull", () => _ctx.Screens.ForgeCamp.SmokeRest()),
        PrimaryScreen.VoidMarket => LeaveRoomAsync(
            screen, SmokeCheckpoint.VoidMarket, "void market: leave", () => _ctx.Screens.VoidMarket.SmokeLeave()),
        PrimaryScreen.ReliquaryVault => LeaveRoomAsync(
            screen, SmokeCheckpoint.ReliquaryVault, "reliquary vault: extract the salvage cache",
            () => _ctx.Screens.ReliquaryVault.SmokeClaimSalvageCache()),
        PrimaryScreen.ArmoryRelay => LeaveRoomAsync(
            screen, SmokeCheckpoint.ArmoryRelay, "armory relay: leave", () => _ctx.Screens.ArmoryRelay.SmokeLeave()),
        PrimaryScreen.AnomalyShrine => ResolveShrineAsync(),
        PrimaryScreen.ActTransition => ResolveActTransitionAsync(),
        _ => throw new SmokeTestFailure($"unexpected {screen} screen while resolving a map node")
    };

    private async Task LeaveRoomAsync(PrimaryScreen screen, SmokeCheckpoint checkpoint, string action, Action press)
    {
        await _ctx.ReachAsync(checkpoint, ScreenshotLabel(checkpoint));
        _ctx.Step(action);
        press();
        await _ctx.WaitUntilAsync(() => _ctx.Screens.Current != screen, $"'{action}' to leave the {screen} screen");
    }

    private async Task ResolveShrineAsync()
    {
        await _ctx.ReachAsync(SmokeCheckpoint.AnomalyShrine, ScreenshotLabel(SmokeCheckpoint.AnomalyShrine));
        int choiceCount = _ctx.Probe.Run.PhaseState.ActiveEvent?.Choices.Count
            ?? throw new SmokeTestFailure("the anomaly shrine is showing without an active event");

        // Choices the run cannot afford are refused by the run and leave the shrine open, so try them in order.
        for (int choice = 0; choice < choiceCount; choice++)
        {
            _ctx.Step($"anomaly shrine: choose option {choice + 1} of {choiceCount}");
            _ctx.Screens.AnomalyShrine.SmokeChoose(choice);
            if (_ctx.Screens.Current != PrimaryScreen.AnomalyShrine)
            {
                return;
            }
        }

        throw new SmokeTestFailure($"the anomaly shrine accepted none of its {choiceCount} choices");
    }

    private async Task ResolveActTransitionAsync()
    {
        await _ctx.ReachAsync(SmokeCheckpoint.ActTransition, ScreenshotLabel(SmokeCheckpoint.ActTransition));
        RunSnapshot run = _ctx.Probe.Run;
        IReadOnlyList<RelicDefId> relics = run.PhaseState.PendingActTransition?.RelicChoices
            ?? throw new SmokeTestFailure("the act transition screen is showing without a pending transition");
        if (relics.Count > 0)
        {
            _ctx.Step($"act transition: claim relic {relics[0]}");
            _ctx.Screens.ActTransition.SmokeClaimRelic(relics[0]);
            SmokeContext.Require(
                _ctx.Probe.Run.PhaseState.PendingActTransition?.ClaimedRelicId == relics[0],
                $"claiming relic {relics[0]} on the act transition screen had no effect");
        }

        _ctx.Step($"act transition: proceed to act {run.Progress.ActNumber + 1}");
        _ctx.Screens.ActTransition.SmokeProceed();
        await _ctx.WaitForScreenAsync(PrimaryScreen.ActMap);
    }

    private static string ScreenshotLabel(SmokeCheckpoint checkpoint) => checkpoint.ToString().ToLowerInvariant();
}
