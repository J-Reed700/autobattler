using AstralBreach.Audio.Dsp;
using AstralBreach.Audio.Synthesis;

namespace AstralBreach.Audio.Recipes;

/// <summary>Gritty low-passed cinematic war-horn / industrial klaxon rumble (72Hz + 108Hz detuned saturated sawtooth, 480ms).</summary>
internal sealed class WaveHornRecipe : ISfxRecipe
{
    private static readonly TwoStageSweep HornCutoff = new(210.0, 560.0, 220.0, TurnAt: 0.32, RestSpan: 0.68);

    private readonly WhiteNoise _white = new(0xE19A45B3u);
    private readonly PinkNoise _pink = new();
    private readonly StateVariableFilter _lpHorn = new();
    private readonly StateVariableFilter _bpBreath = new();
    private readonly Oscillator _p72a = new();
    private readonly Oscillator _p72b = new();
    private readonly Oscillator _p108a = new();
    private readonly Oscillator _p108b = new();
    private readonly Oscillator _pSub = new();

    public double DurationSeconds => 0.480;

    public double NextSample(SampleTime time)
    {
        double u = time.Progress;
        double pinkN = _pink.Process(_white.Next());

        AdvanceVoices(u);
        double rawSaw = (_p72a.Saw * 0.36)
                      + (_p72b.Saw * 0.24)
                      + (_p108a.Saw * 0.24)
                      + (_p108b.Saw * 0.16);

        double horn = _lpHorn.Lowpass(rawSaw, HornCutoff.At(u), 1.25);
        double breath = _bpBreath.Bandpass(pinkN, 360.0, 1.2) * 0.14;
        double sub = _pSub.Sine * 0.24;

        double env = Envelope.Attack(time.Seconds, 0.085) * Envelope.EndFade(u, 0.26);
        return Math.Tanh((horn + sub + breath) * 2.05) * env * 0.86;
    }

    private void AdvanceVoices(double u)
    {
        // Subtle brass lip onset swell and tail sag
        double bend = (1.0 - (0.022 * Envelope.Falloff(u, 6.5))) * (1.0 - (0.015 * u * u));
        _p72a.Advance(72.0 * bend);
        _p72b.Advance(72.65 * bend);
        _p108a.Advance(108.0 * bend);
        _p108b.Advance(107.4 * bend);
        _pSub.Advance(36.0 * bend);
    }
}
