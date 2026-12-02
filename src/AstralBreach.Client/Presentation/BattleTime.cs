using AstralBreach.Application.Services;

namespace AstralBreach.Client.Presentation;

/// <summary>Battle ticks as the seconds the player reads them in, at the simulation's fixed tick rate.</summary>
public static class BattleTime
{
    /// <summary>How many seconds of battle <paramref name="tick"/> is from the start.</summary>
    public static double SecondsAt(int tick) => tick / (double)BattlePacing.TicksPerSecond;

    /// <summary>
    /// <paramref name="ticks"/> of battle still to run, as a countdown shows them: whole tenths of a second, rounded up
    /// so the countdown reads zero only once no tick is left.
    /// </summary>
    public static double CountdownSeconds(int ticks) =>
        (((ticks * 10) + BattlePacing.TicksPerSecond - 1) / BattlePacing.TicksPerSecond) / 10.0;
}
