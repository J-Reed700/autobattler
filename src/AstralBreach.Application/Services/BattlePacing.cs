using AstralBreach.Domain.Battle;

namespace AstralBreach.Application.Services;

/// <summary>The battle simulation's fixed timing, for the setups, pacers and autopilots that drive a session.</summary>
public static class BattlePacing
{
    /// <summary>The simulation's fixed step rate.</summary>
    public const int TicksPerSecond = BattleAggregate.TicksPerSecond;

    /// <summary>How long a pulse runs at the game's standard pace: a Tactical Clash pulse, or the time between Blitz waves.</summary>
    public const int StandardPulseDurationTicks = BattleAggregate.DefaultPulseDurationTicks;
}
