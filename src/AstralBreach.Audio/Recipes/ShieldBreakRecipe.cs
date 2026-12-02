using AstralBreach.Audio.Dsp;
using AstralBreach.Audio.Synthesis;

namespace AstralBreach.Audio.Recipes;

/// <summary>Sharp dry ceramic/plate shatter + pressure blowoff hiss (3 staggered micro-crack transients + band-passed air vent, 170ms).</summary>
internal sealed class ShieldBreakRecipe : ISfxRecipe
{
    private const double VentOnsetSeconds = 0.014;

    private readonly WhiteNoise _white = new(0x91B3C4E7u);
    private readonly PinkNoise _pink = new();
    private readonly StateVariableFilter _bpVent = new();

    // Brief low ceramic plate collapse thud
    private readonly Thump _thud = new(112.0, 42.0, sweepSeconds: 0.045, drive: 1.8, decaySeconds: 0.019, gain: 0.44);

    // Crack 1 at 0ms
    private readonly ShatterCrack _crack1 = new(
        0.0, 3150.0, 1.9, drive: 2.6, decaySeconds: 0.0042, gain: 0.68,
        new PlateKnock(690.0, fundamentalWeight: 0.55, overtoneWeight: 0.45, decaySeconds: 0.009, gain: 0.24));

    // Crack 2 at +22ms
    private readonly ShatterCrack _crack2 = new(
        0.022, 2450.0, 1.8, drive: 2.5, decaySeconds: 0.0052, gain: 0.60,
        new PlateKnock(535.0, fundamentalWeight: 0.55, overtoneWeight: 0.45, decaySeconds: 0.011, gain: 0.22));

    // Crack 3 at +48ms
    private readonly ShatterCrack _crack3 = new(
        0.048, 1900.0, 1.7, drive: 2.3, decaySeconds: 0.0065, gain: 0.52,
        new PlateKnock(415.0, fundamentalWeight: 0.55, overtoneWeight: 0.45, decaySeconds: 0.013, gain: 0.18));

    public double DurationSeconds => 0.170;

    public double NextSample(SampleTime time)
    {
        double t = time.Seconds;
        double white = _white.Next();
        double pinkN = _pink.Process(white);

        double thud = _thud.Next(t);
        double c1 = _crack1.Next(white, t);
        double c2 = _crack2.Next(white, t);
        double c3 = _crack3.Next(white, t);
        double vent = Vent(white, pinkN, t);

        return Math.Tanh((thud + c1 + c2 + c3 + vent) * 1.15) * Envelope.EndFade(time.Progress, 0.12) * 0.88;
    }

    /// <summary>Pressure blowoff air vent hiss.</summary>
    private double Vent(double white, double pinkN, double t)
    {
        if (t < VentOnsetSeconds)
        {
            return 0.0;
        }

        double vt = t - VentOnsetSeconds;
        double vu = vt / 0.156;
        double ventFreq = Sweep.Exponential(2500.0, 920.0, vu);
        double ventBand = _bpVent.Bandpass((pinkN * 0.55) + (white * 0.45), ventFreq, 1.0);
        return ventBand * Envelope.Attack(vt, 0.010) * Envelope.Decay(vt, 0.056) * 0.56;
    }
}
