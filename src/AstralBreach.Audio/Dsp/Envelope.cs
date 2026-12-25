namespace AstralBreach.Audio.Dsp;

/// <summary>Gain curves over a layer's time t (seconds) or a cue's progress u (0 at the first sample, 1 at the last).</summary>
public static class Envelope
{
    /// <summary>Exponential decay with time constant <paramref name="seconds"/>.</summary>
    public static double Decay(double t, double seconds) => Math.Exp(-t / seconds);

    /// <summary>
    /// Exponential fall at <paramref name="rate"/> e-folds per unit of <paramref name="x"/>, usually progress u. It
    /// multiplies rather than divides, so it is not <see cref="Decay"/> with a reciprocal: the two round differently.
    /// </summary>
    public static double Falloff(double x, double rate) => Math.Exp(-x * rate);

    /// <summary>Raised-cosine fade-in over the first <paramref name="attackSeconds"/>, then 1.</summary>
    public static double Attack(double t, double attackSeconds)
    {
        if (!double.IsFinite(attackSeconds) || attackSeconds < 0.0)
        {
            throw new ArgumentOutOfRangeException(nameof(attackSeconds), attackSeconds, "Attack duration must be finite and non-negative.");
        }

        if (attackSeconds == 0.0 || t >= attackSeconds)
        {
            return 1.0;
        }

        double x = Math.Clamp(t / attackSeconds, 0.0, 1.0);
        return RaisedCosine.Rise(x);
    }

    /// <summary>Raised-cosine rise until <paramref name="riseEnd"/>, 1 until <paramref name="fallStart"/>, then a raised-cosine fall to u = 1.</summary>
    public static double Window(double u, double riseEnd, double fallStart)
    {
        if (!double.IsFinite(riseEnd) || riseEnd <= 0.0)
        {
            throw new ArgumentOutOfRangeException(nameof(riseEnd), riseEnd, "Window rise end must be positive.");
        }

        if (!double.IsFinite(fallStart) || fallStart >= 1.0 || fallStart < riseEnd)
        {
            throw new ArgumentOutOfRangeException(nameof(fallStart), fallStart, "Window fall start must lie in [riseEnd, 1).");
        }

        double t = Math.Clamp(u, 0.0, 1.0);
        if (t < riseEnd)
        {
            return RaisedCosine.Rise(t / riseEnd);
        }

        if (t > fallStart)
        {
            return RaisedCosine.Fall((t - fallStart) / (1.0 - fallStart));
        }

        return 1.0;
    }

    /// <summary>Raised-cosine fade-out over the last <paramref name="tailFraction"/> of u (in [0.01, 0.5]).</summary>
    public static double EndFade(double u, double tailFraction)
    {
        if (!double.IsFinite(tailFraction) || tailFraction is < 0.01 or > 0.5)
        {
            throw new ArgumentOutOfRangeException(nameof(tailFraction), tailFraction, "Tail fraction must be in [0.01, 0.5].");
        }

        double start = 1.0 - tailFraction;
        if (u <= start)
        {
            return 1.0;
        }

        double x = (u - start) / (1.0 - start);
        return RaisedCosine.Fall(x);
    }
}
