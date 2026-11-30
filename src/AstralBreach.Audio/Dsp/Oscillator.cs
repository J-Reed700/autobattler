namespace AstralBreach.Audio.Dsp;

/// <summary>
/// A phase accumulator. Each sample it advances by the frequency of that sample, so a sweeping frequency glides
/// without phase jumps; it reads out as a sine or a saw.
/// </summary>
public sealed class Oscillator
{
    public double Phase { get; private set; }

    public double Sine => Math.Sin(Phase);

    public double Saw => Waveform.Saw(Phase);

    public void Advance(double hertz) => Phase += Waveform.TwoPi * hertz * SampleRate.Period;
}
