using AstralBreach.Audio.Dsp;
using AstralBreach.Audio.Synthesis;

namespace AstralBreach.Audio.Recipes;

/// <summary>42ms dry matte cardstock slide/snap (sweeping high-passed friction noise, zero chime).</summary>
internal sealed class CardSelectRecipe : ISfxRecipe
{
    private const double FlickOnsetSeconds = 0.018;

    private readonly WhiteNoise _white = new(0x29A7C51Du);
    private readonly PinkNoise _pink = new();
    private readonly OnePoleHighpass _hpSweep = new();
    private readonly OnePoleLowpass _lpMatte = new();
    private readonly StateVariableFilter _bpFlick = new();
    private readonly Tap _flex = new(145.0, 78.0, sweepSeconds: 0.014, decaySeconds: 0.0050, gain: 0.14);

    public double DurationSeconds => 0.042;

    public double NextSample(SampleTime time)
    {
        double u = time.Progress;
        double white = _white.Next();
        double noise = (_pink.Process(white) * 0.58) + (white * 0.42);

        double hpCutoff = Sweep.Exponential(850.0, 2450.0, u);
        double slide = _lpMatte.Process(_hpSweep.Process(noise, hpCutoff), 5600.0);
        double slideEnv = Envelope.Window(u, 0.14, 0.55) * Envelope.Falloff(u, 1.6);

        double flick = Flick(white, time.Seconds);
        return ((slide * slideEnv * 0.85) + flick) * Envelope.EndFade(u, 0.18) * 0.78;
    }

    private double Flick(double white, double t)
    {
        if (t < FlickOnsetSeconds)
        {
            return 0.0;
        }

        double ft = t - FlickOnsetSeconds;
        double edgeSnap = _bpFlick.Bandpass(white, 1850.0, 1.4);
        double flick = edgeSnap * Envelope.Decay(ft, 0.0045) * 0.52;
        return flick + _flex.Next(ft);
    }
}
