using AstralBreach.Audio.Dsp;
using AstralBreach.Audio.Synthesis;

namespace AstralBreach.Audio.Recipes;

/// <summary>Understated dark-sci-fi power-down + warm low fifth bass swell (360ms, zero arpeggio).</summary>
internal sealed class VictoryRecipe : ISfxRecipe
{
    private const double BassOnsetSeconds = 0.015;

    private readonly WhiteNoise _white = new(0x1A6C8B4Fu);
    private readonly PinkNoise _pink = new();
    private readonly StateVariableFilter _bpRelay = new();
    private readonly OnePoleLowpass _lpVent = new();
    private readonly StateVariableFilter _lpBass = new();
    private readonly Oscillator _pRoot = new();
    private readonly Oscillator _pFifth = new();
    private readonly Oscillator _pOct = new();

    public double DurationSeconds => 0.360;

    public double NextSample(SampleTime time)
    {
        double t = time.Seconds;
        double white = _white.Next();
        double pinkN = _pink.Process(white);

        // Understated mechanical power-down lock and exhale
        double relay = _bpRelay.Bandpass(white, 1450.0, 2.0) * Envelope.Decay(t, 0.004) * 0.34;
        double vent = _lpVent.Process(pinkN, Sweep.OverTime(1100.0, 280.0, t, 0.14))
                    * Envelope.Decay(t, 0.045) * 0.22;

        double bass = Bass(t);
        return (relay + vent + bass) * Envelope.EndFade(time.Progress, 0.10) * 0.86;
    }

    /// <summary>Warm low fifth bass swell (D2 + A2 + muted D3).</summary>
    private double Bass(double t)
    {
        if (t < BassOnsetSeconds)
        {
            return 0.0;
        }

        double bt = t - BassOnsetSeconds;
        double bu = bt / 0.345;
        _pRoot.Advance(73.42);
        _pFifth.Advance(110.00);
        _pOct.Advance(146.83);

        double rawBass = (_pRoot.Sine * 0.45)
                       + (_pRoot.Saw * 0.22)
                       + (_pFifth.Sine * 0.25)
                       + (_pFifth.Saw * 0.14)
                       + (_pOct.Sine * 0.12);
        double bassCut = Sweep.Exponential(360.0, 190.0, bu);
        double bassEnv = Envelope.Attack(bt, 0.080) * Envelope.EndFade(bu, 0.36);
        return Math.Tanh(_lpBass.Lowpass(rawBass, bassCut, 0.9) * 1.45) * bassEnv * 0.80;
    }
}
