using AstralBreach.Audio.Dsp;
using AstralBreach.Audio.Synthesis;

namespace AstralBreach.Audio.Recipes;

/// <summary>Heavy anti-materiel cannon crack + deep 95Hz->28Hz sub-drop + harsh band-limited metallic armor breach crunch (180ms).</summary>
internal sealed class CriticalHitRecipe : ISfxRecipe
{
    private const double SecondCrunchOnsetSeconds = 0.018;

    private readonly WhiteNoise _white = new(0x6C19D4E3u);
    private readonly PinkNoise _pink = new();
    private readonly StateVariableFilter _bpCrunch = new();
    private readonly Oscillator _sub = new();

    // Anti-materiel shockwave crack
    private readonly Crack _crack = new(880.0, 6800.0, drive: 4.5, decaySeconds: 0.0048, gain: 0.92);

    // Damped inharmonic armor plate clang
    private readonly ModalRing _armorClang = ModalRing.Plate(285.0, decaySeconds: (0.044, 0.026, 0.016), weights: (0.45, 0.35, 0.20));

    public double DurationSeconds => 0.180;

    public double NextSample(SampleTime time)
    {
        double t = time.Seconds;
        double u = time.Progress;
        double white = _white.Next();
        double pinkN = _pink.Process(white);

        double crack = _crack.Next(white, t);
        double sub = SubDrop(t);
        double crunch = Crunch(white, pinkN, t, u);
        double armorClang = _armorClang.Next(t) * 0.48;

        return Math.Tanh((crack + sub + crunch + armorClang) * 1.18) * Envelope.EndFade(u, 0.12) * 0.92;
    }

    /// <summary>Deep 95Hz -> 28Hz sub-drop.</summary>
    private double SubDrop(double t)
    {
        _sub.Advance(Sweep.OverTime(95.0, 28.0, t, 0.115));
        double subWave = _sub.Sine + (0.28 * Math.Sin(_sub.Phase * 2.0));
        return Math.Tanh(subWave * 2.4) * Envelope.Decay(t, 0.058) * 0.90;
    }

    /// <summary>Harsh band-limited metallic crunch + armor breach tearing.</summary>
    private double Crunch(double white, double pinkN, double t, double u)
    {
        double crunchCut = Sweep.Exponential(1500.0, 520.0, u);
        double crunchNoise = _bpCrunch.Bandpass((white * 0.62) + (pinkN * 0.38), crunchCut, 1.7);
        double crunchPulse = Envelope.Decay(t, 0.044) + SecondCrunchPulse(t);
        return Math.Tanh(crunchNoise * 2.8) * crunchPulse * 0.56;
    }

    private static double SecondCrunchPulse(double t) =>
        t >= SecondCrunchOnsetSeconds ? 0.55 * Envelope.Decay(t - SecondCrunchOnsetSeconds, 0.022) : 0.0;
}
