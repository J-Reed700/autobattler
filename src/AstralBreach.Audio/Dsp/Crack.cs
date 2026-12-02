namespace AstralBreach.Audio.Dsp;

/// <summary>
/// A ballistic shockwave crack: white noise band-limited by a highpass then a lowpass, hard-saturated through tanh,
/// and decaying within a few milliseconds.
/// </summary>
public sealed class Crack
{
    private readonly OnePoleHighpass _highpass = new();
    private readonly OnePoleLowpass _lowpass = new();
    private readonly double _highpassHz;
    private readonly double _lowpassHz;
    private readonly double _drive;
    private readonly double _decaySeconds;
    private readonly double _gain;

    public Crack(double highpassHz, double lowpassHz, double drive, double decaySeconds, double gain)
    {
        _highpassHz = highpassHz;
        _lowpassHz = lowpassHz;
        _drive = drive;
        _decaySeconds = decaySeconds;
        _gain = gain;
    }

    /// <summary>Filters one white-noise sample and returns the crack at layer time <paramref name="t"/>.</summary>
    public double Next(double white, double t)
    {
        double band = _lowpass.Process(_highpass.Process(white, _highpassHz), _lowpassHz);
        return Math.Tanh(band * _drive) * Envelope.Decay(t, _decaySeconds) * _gain;
    }
}
