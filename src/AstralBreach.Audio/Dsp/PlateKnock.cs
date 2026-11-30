namespace AstralBreach.Audio.Dsp;

/// <summary>
/// A dull plate knock: the first two <see cref="PlateModes"/> mixed under one shared decay. Shorter and duller than
/// a <see cref="ModalRing"/>, for latches, plates and cracks rather than clangs.
/// </summary>
public sealed class PlateKnock
{
    private readonly Oscillator _fundamental = new();
    private readonly Oscillator _overtone = new();
    private readonly double _fundamentalHz;
    private readonly double _overtoneHz;
    private readonly double _fundamentalWeight;
    private readonly double _overtoneWeight;
    private readonly double _decaySeconds;
    private readonly double _gain;

    public PlateKnock(double fundamentalHz, double fundamentalWeight, double overtoneWeight, double decaySeconds, double gain)
    {
        _fundamentalHz = fundamentalHz;
        _overtoneHz = fundamentalHz * PlateModes.Second;
        _fundamentalWeight = fundamentalWeight;
        _overtoneWeight = overtoneWeight;
        _decaySeconds = decaySeconds;
        _gain = gain;
    }

    /// <summary>Advances both partials one sample and returns the knock at layer time <paramref name="t"/>.</summary>
    public double Next(double t)
    {
        _fundamental.Advance(_fundamentalHz);
        _overtone.Advance(_overtoneHz);
        double mix = (_fundamental.Sine * _fundamentalWeight) + (_overtone.Sine * _overtoneWeight);
        return mix * Envelope.Decay(t, _decaySeconds) * _gain;
    }
}
