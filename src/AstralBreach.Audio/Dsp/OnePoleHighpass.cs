namespace AstralBreach.Audio.Dsp;

/// <summary>One-pole highpass (6 dB/octave) whose cutoff may change every sample.</summary>
public sealed class OnePoleHighpass
{
    private double _y;
    private double _prevInput;

    public double Process(double input, double cutoffHz)
    {
        double clampedHz = FilterCutoff.Clamp(cutoffHz);
        double alpha = 1.0 / (1.0 + (Waveform.TwoPi * clampedHz * SampleRate.Period));
        _y = alpha * (_y + input - _prevInput);
        _prevInput = input;
        return _y;
    }
}
