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
        if (attackSeconds <= 0.0 || t >= attackSeconds)
        {
            return 1.0;
        }

        double x = Math.Clamp(t / attackSeconds, 0.0, 1.0);
        return RaisedCosine.Rise(x);
    }

    /// <summary>Raised-cosine rise until <paramref name="riseEnd"/>, 1 until <paramref name="fallStart"/>, then a raised-cosine fall to u = 1.</summary>
    public static double Window(double u, double riseEnd, double fallStart)
    {
        double t = Math.Clamp(u, 0.0, 1.0);
        if (t < riseEnd)
        {
            double x = t / Math.Max(1e-5, riseEnd);
            return RaisedCosine.Rise(x);
        }

        if (t > fallStart)
        {
            double x = (t - fallStart) / Math.Max(1e-5, 1.0 - fallStart);
            return RaisedCosine.Fall(x);
        }

        return 1.0;
    }

    /// <summary>Raised-cosine fade-out over the last <paramref name="tailFraction"/> of u (clamped to 1%-50%).</summary>
    public static double EndFade(double u, double tailFraction)
    {
        double start = 1.0 - Math.Clamp(tailFraction, 0.01, 0.5);
        if (u <= start)
        {
            return 1.0;
        }

        double x = (u - start) / (1.0 - start);
        return RaisedCosine.Fall(x);
    }
}
