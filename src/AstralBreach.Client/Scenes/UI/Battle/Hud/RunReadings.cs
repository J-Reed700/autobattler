using AstralBreach.Application.Snapshots;
using AstralBreach.Client.Presentation;

namespace AstralBreach.Client.Scenes.UI.Battle.Hud;

/// <summary>The top bar's run readouts: the act, brass from the final act on, and the breach depth when the run has one.</summary>
internal sealed record RunReadings(string Act, BattleTone ActTone, RunDepthReading? Depth)
{
    public static RunReadings For(RunSnapshot run)
    {
        int act = run.Progress.ActNumber;
        int finalAct = run.Progress.TotalActs;
        return new RunReadings(
            $"{act}/{finalAct}",
            act >= finalAct ? BattleTone.AccentBrass : BattleTone.TextPrimary,
            RunTelemetryMapper.Depth(run.Settings.BreachDepth));
    }
}
