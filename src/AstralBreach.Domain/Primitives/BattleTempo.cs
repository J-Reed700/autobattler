namespace AstralBreach.Domain.Primitives;

/// <summary>The battle's tempo: how many ticks make a second, and the whole ticks a span of seconds comes to.</summary>
public static class BattleTempo
{
    public const int TicksPerSecond = 20;

    /// <summary>The whole ticks nearest <paramref name="seconds"/>.</summary>
    public static int Ticks(double seconds) => (int)Math.Round(seconds * TicksPerSecond);
}
