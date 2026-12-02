namespace AstralBreach.Audio.Dsp;

/// <summary>
/// An exponential glide from <see cref="StartHz"/> to <see cref="TurnHz"/> while u is below <see cref="TurnAt"/>,
/// then on to <see cref="EndHz"/> over the rest. <see cref="RestSpan"/> is that rest written out rather than
/// derived as 1 - TurnAt, because the two differ in floating point (1 - 0.32 is not 0.68) and the cues were
/// tuned with the written values.
/// </summary>
public readonly record struct TwoStageSweep(double StartHz, double TurnHz, double EndHz, double TurnAt, double RestSpan)
{
    public double At(double u) =>
        u < TurnAt
            ? Sweep.Exponential(StartHz, TurnHz, u / TurnAt)
            : Sweep.Exponential(TurnHz, EndHz, (u - TurnAt) / RestSpan);
}
