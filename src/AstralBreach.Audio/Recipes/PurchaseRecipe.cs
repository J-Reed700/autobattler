using AstralBreach.Audio.Dsp;
using AstralBreach.Audio.Synthesis;

namespace AstralBreach.Audio.Recipes;

/// <summary>Heavy mechanical latch + solid metal slug thud (90ms, zero coin chime).</summary>
internal sealed class PurchaseRecipe : ISfxRecipe
{
    private const double SlugOnsetSeconds = 0.030;

    private readonly WhiteNoise _white = new(0xC3518E7Du);
    private readonly PinkNoise _pink = new();
    private readonly StateVariableFilter _bpLatch = new();
    private readonly OnePoleLowpass _lpSeat = new();
    private readonly PlateKnock _latchMetal = new(410.0, fundamentalWeight: 0.55, overtoneWeight: 0.45, decaySeconds: 0.011, gain: 0.30);
    private readonly Thump _slugThud = new(118.0, 42.0, sweepSeconds: 0.035, drive: 2.1, decaySeconds: 0.022, gain: 0.78);
    private readonly PlateKnock _iron = new(235.0, fundamentalWeight: 0.65, overtoneWeight: 0.35, decaySeconds: 0.017, gain: 0.34);

    public double DurationSeconds => 0.090;

    public double NextSample(SampleTime time)
    {
        double t = time.Seconds;
        double white = _white.Next();
        double pinkN = _pink.Process(white);

        // Heavy mechanical latch click (0ms)
        double latchSnap = _bpLatch.Bandpass(white, 1850.0, 2.0)
                         * Envelope.Decay(t, 0.0042) * 0.68;
        double latchMetal = _latchMetal.Next(t);

        double slug = Slug(pinkN, t);
        return Math.Tanh((latchSnap + latchMetal + slug) * 1.15) * Envelope.EndFade(time.Progress, 0.14) * 0.84;
    }

    /// <summary>Solid metal slug thud (+30ms).</summary>
    private double Slug(double pinkN, double t)
    {
        if (t < SlugOnsetSeconds)
        {
            return 0.0;
        }

        double st = t - SlugOnsetSeconds;
        double thud = _slugThud.Next(st);
        double iron = _iron.Next(st);
        double seatNoise = _lpSeat.Process(pinkN, 640.0) * Envelope.Decay(st, 0.014) * 0.32;
        return thud + iron + seatNoise;
    }
}
