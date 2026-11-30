using AstralBreach.Audio.Dsp;
using AstralBreach.Audio.Synthesis;

namespace AstralBreach.Audio.Recipes;

/// <summary>18ms crisp tactile micro-switch click (bandpass noise transient + tiny 160Hz mechanical tap).</summary>
internal sealed class UiClickRecipe : ISfxRecipe
{
    private const double ReboundOnsetSeconds = 0.0055;

    private readonly WhiteNoise _white = new(0x10C4F1A3u);
    private readonly StateVariableFilter _click = new();
    private readonly StateVariableFilter _rebound = new();
    private readonly Tap _tap = new(165.0, 92.0, sweepSeconds: 0.010, decaySeconds: 0.0045, gain: 0.36);

    public double DurationSeconds => 0.018;

    public double NextSample(SampleTime time)
    {
        double t = time.Seconds;
        double raw = _white.Next();
        double clickBand = _click.Bandpass(raw, 2650.0, 1.7);
        double clickEnv = Envelope.Decay(t, 0.0022);
        double tap = _tap.Next(t);
        double rebound = Rebound(raw, t);

        double sig = Math.Tanh((clickBand * clickEnv * 1.45) + tap + rebound);
        return sig * Envelope.EndFade(time.Progress, 0.22) * 0.72;
    }

    private double Rebound(double raw, double t)
    {
        if (t < ReboundOnsetSeconds)
        {
            return 0.0;
        }

        double rt = t - ReboundOnsetSeconds;
        double rbBand = _rebound.Bandpass(raw, 3400.0, 2.0);
        return rbBand * Envelope.Decay(rt, 0.0016) * 0.24;
    }
}
