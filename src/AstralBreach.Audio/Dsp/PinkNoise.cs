namespace AstralBreach.Audio.Dsp;

/// <summary>Paul Kellet 3-pole economy pink noise shaper for natural dry friction, rubble, and air-vent acoustics.</summary>
public sealed class PinkNoise
{
    private double _b0;
    private double _b1;
    private double _b2;

    /// <summary>Feeds one white-noise sample through the shaper and returns the pink sample.</summary>
    public double Process(double white)
    {
        _b0 = (0.99765 * _b0) + (white * 0.0990460);
        _b1 = (0.96300 * _b1) + (white * 0.2965164);
        _b2 = (0.57000 * _b2) + (white * 1.0526913);
        return (_b0 + _b1 + _b2 + (white * 0.1848)) * 0.24;
    }
}
