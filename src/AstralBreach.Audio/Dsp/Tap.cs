namespace AstralBreach.Audio.Dsp;

/// <summary>
/// A small mechanical tap: a clean sine whose pitch drops exponentially over its first moments, decaying. The
/// unsaturated sibling of <see cref="Thump"/>.
/// </summary>
public sealed class Tap
{
    private readonly Oscillator _phase = new();
    private readonly double _startHz;
    private readonly double _endHz;
    private readonly double _sweepSeconds;
    private readonly double _decaySeconds;
    private readonly double _gain;

    public Tap(double startHz, double endHz, double sweepSeconds, double decaySeconds, double gain)
    {
        _startHz = startHz;
        _endHz = endHz;
        _sweepSeconds = sweepSeconds;
        _decaySeconds = decaySeconds;
        _gain = gain;
    }

    /// <summary>Advances one sample and returns the tap at layer time <paramref name="t"/>.</summary>
    public double Next(double t)
    {
        _phase.Advance(Sweep.OverTime(_startHz, _endHz, t, _sweepSeconds));
        return _phase.Sine * Envelope.Decay(t, _decaySeconds) * _gain;
    }
}
