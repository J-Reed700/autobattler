using AstralBreach.Audio.Dsp;
using AstralBreach.Audio.Synthesis;

namespace AstralBreach.Audio.Recipes;

/// <summary>Deep sub-bass drop + heavy bulkhead hydraulic slam + dark low brass horn drone (380ms).</summary>
internal sealed class HeroDeployRecipe : ISfxRecipe
{
    private const double HissOnsetSeconds = 0.042;
    private const double HornOnsetSeconds = 0.022;

    private static readonly TwoStageSweep BrassCutoff = new(240.0, 440.0, 195.0, TurnAt: 0.35, RestSpan: 0.65);

    private readonly WhiteNoise _white = new(0xD74F62C5u);
    private readonly PinkNoise _pink = new();
    private readonly OnePoleLowpass _lpSlam = new();
    private readonly StateVariableFilter _bpHiss = new();
    private readonly StateVariableFilter _lpBrass = new();
    private readonly Oscillator _h1 = new();
    private readonly Oscillator _h2 = new();
    private readonly Oscillator _h5 = new();

    // Deep sub-bass drop
    private readonly Thump _sub = new(105.0, 28.0, sweepSeconds: 0.165, drive: 2.3, decaySeconds: 0.088, gain: 0.82);
    private readonly ModalRing _bulkheadClang = ModalRing.Plate(210.0, decaySeconds: (0.055, 0.034, 0.020), weights: (0.48, 0.34, 0.18));

    public double DurationSeconds => 0.380;

    public double NextSample(SampleTime time)
    {
        double t = time.Seconds;
        double white = _white.Next();
        double pinkN = _pink.Process(white);

        double sub = _sub.Next(t);

        // Heavy bulkhead hydraulic slam
        double slamNoise = _lpSlam.Process((pinkN * 0.6) + (white * 0.4), Sweep.OverTime(1050.0, 240.0, t, 0.12))
                         * Envelope.Decay(t, 0.036) * 0.62;
        double bulkheadClang = _bulkheadClang.Next(t) * 0.42;
        double hydraulicHiss = HydraulicHiss(pinkN, t);
        double horn = Horn(t);

        return Math.Tanh((sub + slamNoise + bulkheadClang + hydraulicHiss + horn) * 1.08)
             * Envelope.EndFade(time.Progress, 0.12) * 0.90;
    }

    private double HydraulicHiss(double pinkN, double t)
    {
        if (t < HissOnsetSeconds)
        {
            return 0.0;
        }

        double ht = t - HissOnsetSeconds;
        return _bpHiss.Bandpass(pinkN, 1750.0, 1.1)
             * Envelope.Attack(ht, 0.010) * Envelope.Decay(ht, 0.052) * 0.28;
    }

    /// <summary>Dark low brass horn drone (C2 + detuned C2 + G2, heavily low-passed).</summary>
    private double Horn(double t)
    {
        if (t < HornOnsetSeconds)
        {
            return 0.0;
        }

        double bt = t - HornOnsetSeconds;
        double bu = bt / 0.358;
        double bend = 1.0 - (0.018 * Envelope.Decay(bt, 0.045));
        _h1.Advance(65.41 * bend);
        _h2.Advance(65.92 * bend);
        _h5.Advance(98.00 * bend);

        double rawBrass = (_h1.Saw * 0.44) + (_h2.Saw * 0.30) + (_h5.Saw * 0.26);
        double brassEnv = Envelope.Attack(bt, 0.045) * Envelope.Falloff(bu, 1.15);
        return Math.Tanh(_lpBrass.Lowpass(rawBrass, BrassCutoff.At(bu), 1.15) * 1.95) * brassEnv * 0.66;
    }
}
