namespace AstralBreach.Audio.Dsp;

/// <summary>
/// The one rate every cue is synthesized at. Oscillators and filters step by <see cref="Period"/> themselves, so a
/// recipe only says what to play, never how far one sample moves.
/// </summary>
public static class SampleRate
{
    public const int Hertz = 44100;

    /// <summary>Seconds per sample.</summary>
    public const double Period = 1.0 / Hertz;
}
