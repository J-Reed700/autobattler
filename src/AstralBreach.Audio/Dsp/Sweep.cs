namespace AstralBreach.Audio.Dsp;

/// <summary>Exponential glides: equal ratios in equal time, which is how a pitch or cutoff sweep sounds even.</summary>
public static class Sweep
{
    /// <summary>From <paramref name="startHz"/> at u = 0 to <paramref name="endHz"/> at u = 1; u is clamped to [0, 1].</summary>
    public static double Exponential(double startHz, double endHz, double u)
    {
        if (!double.IsFinite(startHz) || startHz <= 0.0)
        {
            throw new ArgumentOutOfRangeException(nameof(startHz), startHz, "Start frequency must be finite and positive.");
        }

        if (!double.IsFinite(endHz) || endHz <= 0.0)
        {
            throw new ArgumentOutOfRangeException(nameof(endHz), endHz, "End frequency must be finite and positive.");
        }

        double clamped = Math.Clamp(u, 0.0, 1.0);
        return startHz * Math.Pow(endHz / startHz, clamped);
    }

    /// <summary>Glides over the first <paramref name="seconds"/> of a layer, then holds <paramref name="endHz"/>.</summary>
    public static double OverTime(double startHz, double endHz, double t, double seconds)
    {
        if (!double.IsFinite(seconds) || seconds <= 0.0)
        {
            throw new ArgumentOutOfRangeException(nameof(seconds), seconds, "Sweep duration must be finite and positive.");
        }

        return Exponential(startHz, endHz, Math.Min(1.0, t / seconds));
    }
}
