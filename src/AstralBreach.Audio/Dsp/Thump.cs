namespace AstralBreach.Audio.Dsp;

/// <summary>
/// The body of an impact: a sine whose pitch drops exponentially over its first moments, saturated through tanh
/// so it lands with weight, and decaying.
/// </summary>
public sealed class Thump
{
    private readonly Oscillator _phase = new();
    private readonly double _startHz;
    private readonly double _endHz;
    private readonly double _sweepSeconds;
    private readonly double _drive;
    private readonly double _decaySeconds;
    private readonly double _gain;

    public Thump(double startHz, double endHz, double sweepSeconds, double drive, double decaySeconds, double gain)
    {
        _startHz = startHz;
        _endHz = endHz;
        _sweepSeconds = sweepSeconds;
        _drive = drive;
        _decaySeconds = decaySeconds;
        _gain = gain;
    }

    /// <summary>Advances one sample and returns the thump at layer time <paramref name="t"/>.</summary>
    public double Next(double t)
    {
        _phase.Advance(Sweep.OverTime(_startHz, _endHz, t, _sweepSeconds));
        return Math.Tanh(_phase.Sine * _drive) * Envelope.Decay(t, _decaySeconds) * _gain;
    }
}
