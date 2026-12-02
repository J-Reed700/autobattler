using AstralBreach.Audio.Dsp;
using AstralBreach.Audio.Synthesis;

namespace AstralBreach.Audio.Recipes;

/// <summary>Heavy reactor seal power-down + deep warm low fifth bass swell (480ms, zero arpeggio).</summary>
internal sealed class ActClearRecipe : ISfxRecipe
{
    private const double BassOnsetSeconds = 0.030;

    private readonly WhiteNoise _white = new(0x2B7D9C51u);
    private readonly PinkNoise _pink = new();
    private readonly OnePoleLowpass _lpVent = new();
    private readonly StateVariableFilter _lpBass = new();
    private readonly Oscillator _pRoot = new();
    private readonly Oscillator _pRootDetune = new();
    private readonly Oscillator _pFifth = new();
    private readonly Oscillator _pOct = new();

    // Heavy reactor bulkhead seal thump
    private readonly Thump _seal = new(92.0, 30.0, sweepSeconds: 0.095, drive: 2.0, decaySeconds: 0.052, gain: 0.56);

    public double DurationSeconds => 0.480;

    public double NextSample(SampleTime time)
    {
        double t = time.Seconds;
        double pinkN = _pink.Process(_white.Next());

        double seal = _seal.Next(t);

        // Depressurization hiss
        double vent = _lpVent.Process(pinkN, Sweep.OverTime(1350.0, 320.0, t, 0.16))
                    * Envelope.Attack(t, 0.010) * Envelope.Decay(t, 0.062) * 0.24;

        double bass = Bass(t);
        return Math.Tanh((seal + vent + bass) * 1.05) * Envelope.EndFade(time.Progress, 0.10) * 0.88;
    }

    /// <summary>Deep warm low fifth bass swell (C2 + detuned C2 + G2 + muted C3).</summary>
    private double Bass(double t)
    {
        if (t < BassOnsetSeconds)
        {
            return 0.0;
        }

        double bt = t - BassOnsetSeconds;
        double bu = bt / 0.450;
        _pRoot.Advance(65.41);
        _pRootDetune.Advance(65.74);
        _pFifth.Advance(98.00);
        _pOct.Advance(130.81);

        double rawBass = (_pRoot.Sine * 0.40)
                       + (_pRoot.Saw * 0.22)
                       + (_pRootDetune.Saw * 0.14)
                       + (_pFifth.Sine * 0.24)
                       + (_pFifth.Saw * 0.14)
                       + (_pOct.Sine * 0.10);
        double bassCut = Sweep.Exponential(410.0, 185.0, bu);
        double bassEnv = Envelope.Attack(bt, 0.095) * Envelope.EndFade(bu, 0.34);
        return Math.Tanh(_lpBass.Lowpass(rawBass, bassCut, 0.95) * 1.55) * bassEnv * 0.84;
    }
}
