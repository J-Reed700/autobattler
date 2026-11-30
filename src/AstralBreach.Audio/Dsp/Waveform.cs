namespace AstralBreach.Audio.Dsp;

/// <summary>Periodic waveforms of a phase in radians.</summary>
public static class Waveform
{
    public const double TwoPi = Math.PI * 2.0;

    /// <summary>Naive (not band-limited) sawtooth in [-1, 1).</summary>
    public static double Saw(double phase)
    {
        double cycles = phase / TwoPi;
        return 2.0 * (cycles - Math.Floor(cycles + 0.5));
    }
}
