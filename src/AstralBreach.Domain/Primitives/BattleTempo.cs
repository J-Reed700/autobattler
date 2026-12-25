namespace AstralBreach.Domain.Primitives;

/// <summary>The battle's tempo: how many ticks make a second, and the whole ticks a span of seconds comes to.</summary>
public static class BattleTempo
{
    public const int TicksPerSecond = 20;

    /// <summary>The whole ticks nearest <paramref name="seconds"/>.</summary>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="seconds"/> is negative or not finite.</exception>
    public static int Ticks(double seconds)
    {
        if (!double.IsFinite(seconds) || seconds < 0.0)
        {
            throw new ArgumentOutOfRangeException(nameof(seconds), seconds, "Duration in seconds must be finite and non-negative.");
        }

        return (int)Math.Round(seconds * TicksPerSecond);
    }
}
