namespace AstralBreach.Audio.Dsp;

/// <summary>
/// An exponential glide from <see cref="StartHz"/> to <see cref="TurnHz"/> while u is below <see cref="TurnAt"/>,
/// then on to <see cref="EndHz"/> over the rest. <see cref="RestSpan"/> is that rest written out rather than
/// derived as 1 - TurnAt, because the two differ in floating point (1 - 0.32 is not 0.68) and the cues were
/// tuned with the written values.
/// </summary>
public readonly record struct TwoStageSweep
{
    public TwoStageSweep(double StartHz, double TurnHz, double EndHz, double TurnAt, double RestSpan)
    {
        ThrowIfNotPositive(StartHz, nameof(StartHz));
        ThrowIfNotPositive(TurnHz, nameof(TurnHz));
        ThrowIfNotPositive(EndHz, nameof(EndHz));
        ThrowIfNotPositive(TurnAt, nameof(TurnAt));
        ThrowIfNotPositive(RestSpan, nameof(RestSpan));
        this.StartHz = StartHz;
        this.TurnHz = TurnHz;
        this.EndHz = EndHz;
        this.TurnAt = TurnAt;
        this.RestSpan = RestSpan;
    }

    public double StartHz { get; }

    public double TurnHz { get; }

    public double EndHz { get; }

    public double TurnAt { get; }

    public double RestSpan { get; }

    public double At(double u) =>
        u < TurnAt
            ? Sweep.Exponential(StartHz, TurnHz, u / TurnAt)
            : Sweep.Exponential(TurnHz, EndHz, (u - TurnAt) / RestSpan);

    private static void ThrowIfNotPositive(double value, string paramName)
    {
        if (!double.IsFinite(value) || value <= 0.0)
        {
            throw new ArgumentOutOfRangeException(paramName, value, "Sweep parameters must be finite and positive.");
        }
    }
}
