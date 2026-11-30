using AstralBreach.Audio.Dsp;
using AstralBreach.Audio.Synthesis;

namespace AstralBreach.Audio.Recipes;

/// <summary>Visceral kinetic rifle/railgun crack: 4ms clipped broadband transient + 150Hz->42Hz ballistic punch + 30ms filtered gunshot tail.</summary>
internal sealed class AttackRecipe : ISfxRecipe
{
    private const double BoltOnsetSeconds = 0.016;

    private readonly WhiteNoise _white = new(0x5A3E77C1u);
    private readonly PinkNoise _pink = new();
    private readonly OnePoleLowpass _lpTail = new();
    private readonly StateVariableFilter _bpBolt = new();

    // 4ms razor-sharp clipped broadband transient
    private readonly Crack _crack = new(1150.0, 7600.0, drive: 4.2, decaySeconds: 0.0024, gain: 0.92);

    // 150Hz -> 42Hz ballistic punch
    private readonly Thump _punch = new(150.0, 42.0, sweepSeconds: 0.032, drive: 2.5, decaySeconds: 0.022, gain: 0.78);

    public double DurationSeconds => 0.110;

    public double NextSample(SampleTime time)
    {
        double t = time.Seconds;
        double white = _white.Next();
        double pinkN = _pink.Process(white);

        double crack = _crack.Next(white, t);
        double punch = _punch.Next(t);

        // 30ms core filtered gunshot tail
        double tailNoise = (pinkN * 0.65) + (white * 0.35);
        double tailCut = Sweep.OverTime(3600.0, 480.0, t, 0.065);
        double tail = _lpTail.Process(tailNoise, tailCut) * Envelope.Decay(t, 0.025) * 0.68;

        double bolt = Bolt(white, t);
        return Math.Tanh((crack + punch + tail + bolt) * 1.15) * Envelope.EndFade(time.Progress, 0.14) * 0.90;
    }

    /// <summary>Subtle dry mechanical bolt snap.</summary>
    private double Bolt(double white, double t)
    {
        if (t < BoltOnsetSeconds)
        {
            return 0.0;
        }

        double bt = t - BoltOnsetSeconds;
        return _bpBolt.Bandpass(white, 2050.0, 2.2) * Envelope.Decay(bt, 0.0045) * 0.22;
    }
}
