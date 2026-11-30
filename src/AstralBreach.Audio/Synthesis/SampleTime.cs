namespace AstralBreach.Audio.Synthesis;

/// <summary>
/// Where a sample sits in its cue: <see cref="Seconds"/> since the first sample, and <see cref="Progress"/> from 0 at
/// the first sample to 1 at the last.
/// </summary>
public readonly record struct SampleTime(double Seconds, double Progress);
