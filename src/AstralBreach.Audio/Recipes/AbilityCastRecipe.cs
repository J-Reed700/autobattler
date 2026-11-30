using AstralBreach.Audio.Dsp;
using AstralBreach.Audio.Synthesis;

namespace AstralBreach.Audio.Recipes;

/// <summary>Heavy plasma/reactor discharge: filtered low-mid roar (90Hz->260Hz) + saturated broadband crackle burst (220ms).</summary>
internal sealed class AbilityCastRecipe : ISfxRecipe
{
    private static readonly TwoStageSweep RoarCutoff = new(360.0, 1180.0, 420.0, TurnAt: 0.45, RestSpan: 0.55);

    private readonly WhiteNoise _white = new(0xA47E319Bu);
    private readonly PinkNoise _pink = new();
    private readonly StateVariableFilter _lpRoar = new();
    private readonly StateVariableFilter _bpCrackle = new();
    private readonly Oscillator _p1 = new();
    private readonly Oscillator _p2 = new();

    // Ignition sub-punch
    private readonly Thump _ignition = new(105.0, 40.0, sweepSeconds: 0.045, drive: 2.2, decaySeconds: 0.026, gain: 0.54);

    public double DurationSeconds => 0.220;

    public double NextSample(SampleTime time)
    {
        double t = time.Seconds;
        double u = time.Progress;
        double white = _white.Next();
        double pinkN = _pink.Process(white);

        double ignition = _ignition.Next(t);
        double roar = Roar(t, u);
        double crackle = Crackle(white, pinkN, u);

        return (ignition + roar + crackle) * Envelope.EndFade(u, 0.14) * 0.88;
    }

    /// <summary>Filtered low-mid reactor roar sweeping 90Hz -> 260Hz.</summary>
    private double Roar(double t, double u)
    {
        double roarFreq = Sweep.Exponential(90.0, 260.0, Math.Pow(u, 0.85));
        _p1.Advance(roarFreq);
        _p2.Advance(roarFreq * 1.013);
        double rawRoar = (_p1.Saw * 0.55) + (_p2.Saw * 0.45);
        double roar = Math.Tanh(_lpRoar.Lowpass(rawRoar, RoarCutoff.At(u), 1.25) * 2.1);
        double roarEnv = Envelope.Attack(t, 0.018) * Envelope.Falloff(u, 1.85);
        return roar * roarEnv * 0.68;
    }

    /// <summary>Saturated broadband plasma crackle burst.</summary>
    private double Crackle(double white, double pinkN, double u)
    {
        double spike = Math.Abs(white) > 0.78 ? white * 2.6 : white * 0.55;
        double crackleFreq = Sweep.Exponential(1550.0, 720.0, u);
        double crackle = Math.Tanh(_bpCrackle.Bandpass((spike * 0.6) + (pinkN * 0.4), crackleFreq, 1.15) * 2.2);
        double crackleEnv = Envelope.Window(u, 0.12, 0.48) * Envelope.Falloff(u, 1.9);
        return crackle * crackleEnv * 0.58;
    }
}
