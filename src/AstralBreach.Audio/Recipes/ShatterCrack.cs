using AstralBreach.Audio.Dsp;

namespace AstralBreach.Audio.Recipes;

/// <summary>
/// One micro-crack of a shattering plate: a saturated noise band and a dull plate knock, both starting at the
/// crack's onset. <see cref="ShieldBreakRecipe"/> staggers three of them.
/// </summary>
internal sealed class ShatterCrack
{
    private readonly StateVariableFilter _band = new();
    private readonly double _onsetSeconds;
    private readonly double _bandHz;
    private readonly double _q;
    private readonly double _drive;
    private readonly double _decaySeconds;
    private readonly double _gain;
    private readonly PlateKnock _knock;

    public ShatterCrack(double onsetSeconds, double bandHz, double q, double drive, double decaySeconds, double gain, PlateKnock knock)
    {
        _onsetSeconds = onsetSeconds;
        _bandHz = bandHz;
        _q = q;
        _drive = drive;
        _decaySeconds = decaySeconds;
        _gain = gain;
        _knock = knock;
    }

    /// <summary>Silent before the onset; from then on advances one sample and returns the crack.</summary>
    public double Next(double white, double t)
    {
        if (t < _onsetSeconds)
        {
            return 0.0;
        }

        double ct = t - _onsetSeconds;
        double crack = Math.Tanh(_band.Bandpass(white, _bandHz, _q) * _drive)
                     * Envelope.Decay(ct, _decaySeconds) * _gain;
        return crack + _knock.Next(ct);
    }
}
