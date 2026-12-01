using AstralBreach.Application.Snapshots;
using AstralBreach.Client.Presentation;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Client.Scenes.UI.Battle.Hud;

/// <summary>The phase readout: the blitz wave, the command phase's coming pulse, or the clash pulse and its countdown.</summary>
internal sealed record PhaseReading(string Text, BattleTone Tone)
{
    public static PhaseReading For(BattleFlowSnapshot flow)
    {
        if (flow.Mode == BattleModeKind.RealtimeBlitz)
        {
            return new PhaseReading($"BLITZ · W{flow.PulseNumber}", BattleTone.FluxViolet);
        }

        return flow.Phase == BattlePhase.Command
            ? new PhaseReading($"COMMAND · P{flow.PulseNumber + 1}", BattleTone.PlayerAccent)
            : new PhaseReading($"CLASH {flow.PulseNumber} · {BattleTime.CountdownSeconds(flow.PulseTicksRemaining):F1}s", BattleTone.AccentBrass);
    }
}
