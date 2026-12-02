namespace AstralBreach.Audio.Dsp;

/// <summary>
/// A struck resonance: three sine partials, each decaying at its own rate, so the high partials die first the way
/// struck metal does.
/// </summary>
public sealed class ModalRing
{
    private readonly ModalPartial _first;
    private readonly ModalPartial _second;
    private readonly ModalPartial _third;
    private readonly Oscillator _firstPhase = new();
    private readonly Oscillator _secondPhase = new();
    private readonly Oscillator _thirdPhase = new();

    public ModalRing(ModalPartial first, ModalPartial second, ModalPartial third)
    {
        _first = first;
        _second = second;
        _third = third;
    }

    /// <summary>
    /// A ring tuned to <see cref="PlateModes"/>: the partials sit at 1, 2.756 and 5.404 times
    /// <paramref name="fundamentalHz"/>, with the given decay time constants and weights.
    /// </summary>
    public static ModalRing Plate(
        double fundamentalHz,
        (double First, double Second, double Third) decaySeconds,
        (double First, double Second, double Third) weights) =>
        new(
            new ModalPartial(fundamentalHz, decaySeconds.First, weights.First),
            new ModalPartial(fundamentalHz * PlateModes.Second, decaySeconds.Second, weights.Second),
            new ModalPartial(fundamentalHz * PlateModes.Third, decaySeconds.Third, weights.Third));

    /// <summary>Advances every partial one sample and returns their weighted sum at layer time <paramref name="t"/>.</summary>
    public double Next(double t)
    {
        _firstPhase.Advance(_first.Hertz);
        _secondPhase.Advance(_second.Hertz);
        _thirdPhase.Advance(_third.Hertz);
        return Ring(_firstPhase, _first, t) + Ring(_secondPhase, _second, t) + Ring(_thirdPhase, _third, t);
    }

    private static double Ring(Oscillator phase, ModalPartial partial, double t) =>
        phase.Sine * Envelope.Decay(t, partial.DecaySeconds) * partial.Weight;
}
