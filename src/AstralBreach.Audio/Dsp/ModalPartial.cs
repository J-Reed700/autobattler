namespace AstralBreach.Audio.Dsp;

/// <summary>One sine partial of a <see cref="ModalRing"/>: its frequency, decay time constant and mix weight.</summary>
public readonly record struct ModalPartial(double Hertz, double DecaySeconds, double Weight);
