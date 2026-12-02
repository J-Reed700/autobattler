namespace AstralBreach.Audio.Dsp;

/// <summary>Gentle DC-blocking filter (~22Hz): a first-order highpass that removes offset without touching the punch.</summary>
public sealed class DcBlocker
{
    private const double Pole = 0.9968;

    private double _previousInput;
    private double _previousOutput;

    public double Process(double input)
    {
        double output = input - _previousInput + (Pole * _previousOutput);
        _previousInput = input;
        _previousOutput = output;
        return output;
    }
}
