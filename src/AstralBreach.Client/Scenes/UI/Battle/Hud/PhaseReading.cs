using AstralBreach.Application.Snapshots;
using AstralBreach.Client.Presentation;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Client.Scenes.UI.Battle.Hud;

/// <summary>The phase readout: the blitz wave, the command phase's coming pulse, or the clash pulse and its countdown.</summary>
internal sealed record PhaseReading(string Text, BattleTone Tone)
{
    public static PhaseReading For(BattleFlowSnapshot flow) => flow.Mode switch
    {
        BattleModeKind.RealtimeBlitz => new PhaseReading($"BLITZ · W{flow.Pulse.Number}", BattleTone.FluxViolet),
        BattleModeKind.TacticalClash => flow.Phase switch
        {
            BattlePhase.Command => new PhaseReading($"COMMAND · P{flow.Pulse.Number + 1}", BattleTone.PlayerAccent),
            BattlePhase.ClashPulse => new PhaseReading($"CLASH {flow.Pulse.Number} · {BattleTime.CountdownSeconds(flow.Pulse.TicksRemaining):F1}s", BattleTone.AccentBrass),
            BattlePhase.Ended => new PhaseReading($"ENDED · P{flow.Pulse.Number}", BattleTone.TextDim),
            _ => throw new ArgumentOutOfRangeException(nameof(flow), flow.Phase, "Unsupported battle phase.")
        },
        _ => throw new ArgumentOutOfRangeException(nameof(flow), flow.Mode, "Unsupported battle mode.")
    };
}
