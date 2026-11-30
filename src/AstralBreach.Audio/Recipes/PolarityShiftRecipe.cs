using AstralBreach.Audio.Dsp;
using AstralBreach.Audio.Synthesis;

namespace AstralBreach.Audio.Recipes;

/// <summary>Crisp magnetic contactor snap with low-passed polarity flux reversal pulse (125ms).</summary>
internal sealed class PolarityShiftRecipe : ISfxRecipe
{
    // Polarity dip then snap-back flux curve (140Hz -> 78Hz -> 128Hz)
    private static readonly TwoStageSweep FluxCurve = new(140.0, 78.0, 128.0, TurnAt: 0.45, RestSpan: 0.55);

    private readonly WhiteNoise _white = new(0x5EA0CF87u);
    private readonly StateVariableFilter _bpSnap = new();
    private readonly StateVariableFilter _bpArc = new();
    private readonly StateVariableFilter _lpFlux = new();
    private readonly Oscillator _flux = new();

    public double DurationSeconds => 0.125;

    public double NextSample(SampleTime time)
    {
        double t = time.Seconds;
        double u = time.Progress;
        double white = _white.Next();

        double snap = _bpSnap.Bandpass(white, 1780.0, 2.2) * Envelope.Decay(t, 0.0032) * 0.70;

        _flux.Advance(FluxCurve.At(u));
        double rawFlux = (_flux.Saw * 0.58) + (_flux.Sine * 0.42);
        double flux = Math.Tanh(_lpFlux.Lowpass(rawFlux, 480.0, 1.2) * 1.9)
                    * Envelope.Attack(t, 0.006) * Envelope.Decay(t, 0.045) * 0.72;

        double arc = _bpArc.Bandpass(white, 2250.0, 1.6)
                   * Envelope.Attack(t, 0.008) * Envelope.Decay(t, 0.018) * 0.30;

        return (snap + flux + arc) * Envelope.EndFade(u, 0.15) * 0.84;
    }
}
