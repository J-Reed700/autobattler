using AstralBreach.Audio.Dsp;
using AstralBreach.Audio.Synthesis;

namespace AstralBreach.Audio.Recipes;

/// <summary>Heavy armored boot drop (120Hz->36Hz saturated sub-thump) + 25ms metallic pneumatic latch clack at +45ms.</summary>
internal sealed class DeployRecipe : ISfxRecipe
{
    private const double LatchOnsetSeconds = 0.045;

    private readonly WhiteNoise _white = new(0x3D81B4E9u);
    private readonly PinkNoise _pink = new();
    private readonly OnePoleLowpass _lpImpact = new();
    private readonly StateVariableFilter _bpLatch = new();
    private readonly OnePoleHighpass _hpAir = new();
    private readonly Thump _sub = new(120.0, 36.0, sweepSeconds: 0.055, drive: 2.2, decaySeconds: 0.036, gain: 0.82);
    private readonly ModalRing _steelClack = ModalRing.Plate(490.0, decaySeconds: (0.014, 0.0085, 0.0050), weights: (0.45, 0.35, 0.20));

    public double DurationSeconds => 0.145;

    public double NextSample(SampleTime time)
    {
        double t = time.Seconds;
        double white = _white.Next();
        double pinkN = _pink.Process(white);

        // Boot/armor drop sub-thump
        double sub = _sub.Next(t);
        double grit = _lpImpact.Process(pinkN, Sweep.OverTime(520.0, 160.0, t, 0.050))
                    * Envelope.Decay(t, 0.018) * 0.42;

        double latch = Latch(white, pinkN, t);
        return (sub + grit + latch) * Envelope.EndFade(time.Progress, 0.12) * 0.88;
    }

    /// <summary>Pneumatic metallic latch clack at +45ms (25ms core window).</summary>
    private double Latch(double white, double pinkN, double t)
    {
        if (t < LatchOnsetSeconds)
        {
            return 0.0;
        }

        double lt = t - LatchOnsetSeconds;
        double clackNoise = _bpLatch.Bandpass(white, 1680.0, 2.1)
                          * Envelope.Decay(lt, 0.0065) * 0.65;
        double steelClack = _steelClack.Next(lt) * 0.50;
        double airVent = _hpAir.Process(pinkN, 2300.0) * Envelope.Decay(lt, 0.020) * 0.16;
        return Math.Tanh((clackNoise + steelClack) * 1.3) + airVent;
    }
}
