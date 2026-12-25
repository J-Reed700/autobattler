namespace AstralBreach.Audio.Dsp;

/// <summary>
/// Zero-delay-feedback (trapezoidal) state-variable filter for stable dynamic lowpass and bandpass shaping. One
/// instance is one filter: use one of its outputs, since each call advances the state.
/// </summary>
public sealed class StateVariableFilter
{
    private double _ic1eq;
    private double _ic2eq;

    public double Lowpass(double input, double cutoffHz, double q)
    {
        Step(input, cutoffHz, q, out double low, out _);
        return low;
    }

    public double Bandpass(double input, double cutoffHz, double q)
    {
        Step(input, cutoffHz, q, out _, out double band);
        return band;
    }

    private void Step(double input, double cutoffHz, double q, out double low, out double band)
    {
        if (!double.IsFinite(q) || q < 0.5)
        {
            throw new ArgumentOutOfRangeException(nameof(q), q, "Filter resonance Q must be finite and at least 0.5.");
        }

        double clampedHz = FilterCutoff.Clamp(cutoffHz);
        double g = Math.Tan(Math.PI * clampedHz * SampleRate.Period);
        double k = 1.0 / q;
        double a1 = 1.0 / (1.0 + (g * (g + k)));
        double a2 = g * a1;
        double a3 = g * a2;

        double v3 = input - _ic2eq;
        double v1 = (a1 * _ic1eq) + (a2 * v3);
        double v2 = _ic2eq + (a2 * _ic1eq) + (a3 * v3);

        _ic1eq = (2.0 * v1) - _ic1eq;
        _ic2eq = (2.0 * v2) - _ic2eq;

        band = v1;
        low = v2;
    }
}
