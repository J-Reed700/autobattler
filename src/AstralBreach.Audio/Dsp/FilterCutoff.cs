namespace AstralBreach.Audio.Dsp;

/// <summary>
/// The cutoff range every filter accepts. Sweeps are clamped into it, so a curve that overshoots never pushes a
/// filter below audibility or up against Nyquist, where its coefficients stop behaving.
/// </summary>
public static class FilterCutoff
{
    public const double MinHertz = 20.0;

    public const double MaxHertz = SampleRate.Hertz * 0.45;

    public static double Clamp(double hertz) => Math.Clamp(hertz, MinHertz, MaxHertz);
}
