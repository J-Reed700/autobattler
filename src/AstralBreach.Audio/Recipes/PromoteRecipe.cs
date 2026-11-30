using AstralBreach.Audio.Dsp;
using AstralBreach.Audio.Synthesis;

namespace AstralBreach.Audio.Recipes;

/// <summary>Heavy blacksmith anvil/hydraulic lock strike: low thump + inharmonic steel ring (320/883/1720Hz) + steam vent hiss.</summary>
internal sealed class PromoteRecipe : ISfxRecipe
{
    private const double SteamOnsetSeconds = 0.045;

    private readonly WhiteNoise _white = new(0x4F2A91B7u);
    private readonly PinkNoise _pink = new();
    private readonly StateVariableFilter _bpStrike = new();
    private readonly StateVariableFilter _bpSteam = new();
    private readonly Thump _thump = new(116.0, 36.0, sweepSeconds: 0.055, drive: 2.3, decaySeconds: 0.036, gain: 0.78);

    // Inharmonic steel ring (320Hz / 883Hz / 1720Hz) with tight physical damping
    private readonly ModalRing _steelRing = new(
        new ModalPartial(320.0, 0.072, 0.44),
        new ModalPartial(883.0, 0.048, 0.32),
        new ModalPartial(1720.0, 0.030, 0.18));

    public double DurationSeconds => 0.215;

    public double NextSample(SampleTime time)
    {
        double t = time.Seconds;
        double white = _white.Next();
        double pinkN = _pink.Process(white);

        // Hydraulic hammer thump
        double thump = _thump.Next(t);

        // Crisp steel strike transient
        double strike = _bpStrike.Bandpass(white, 2450.0, 1.5)
                      * Envelope.Decay(t, 0.0045) * 0.72;

        double steelRing = Math.Tanh(_steelRing.Next(t) * 1.45) * 0.65;
        double steam = Steam(white, pinkN, t);
        return (thump + strike + steelRing + steam) * Envelope.EndFade(time.Progress, 0.12) * 0.86;
    }

    /// <summary>Brief pressure/steam vent hiss.</summary>
    private double Steam(double white, double pinkN, double t)
    {
        if (t < SteamOnsetSeconds)
        {
            return 0.0;
        }

        double st = t - SteamOnsetSeconds;
        double su = st / 0.170;
        double steamFreq = Sweep.Exponential(2900.0, 1350.0, su);
        double hiss = _bpSteam.Bandpass((pinkN * 0.6) + (white * 0.4), steamFreq, 1.1);
        double steamEnv = Envelope.Attack(st, 0.012) * Envelope.Decay(st, 0.058);
        return hiss * steamEnv * 0.42;
    }
}
