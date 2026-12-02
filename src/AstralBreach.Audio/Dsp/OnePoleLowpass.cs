namespace AstralBreach.Audio.Dsp;

/// <summary>One-pole lowpass (6 dB/octave) whose cutoff may change every sample.</summary>
public sealed class OnePoleLowpass
{
    private double _y;

    public double Process(double input, double cutoffHz)
    {
        double clampedHz = FilterCutoff.Clamp(cutoffHz);
        double alpha = 1.0 - Math.Exp(-Waveform.TwoPi * clampedHz * SampleRate.Period);
        _y += alpha * (input - _y);
        return _y;
    }
}
