using AstralBreach.Domain.Primitives;

namespace AstralBreach.Application.Services;

/// <summary>
/// Paces a live battle against real time. Frame time accumulates and is paid out as whole fixed-step
/// simulation ticks at <see cref="BattleTempo.TicksPerSecond"/>, scaled by the player's speed setting and slowed by
/// bullet time. The caller decides when combat is running, feeds it frame deltas and executes the ticks.
/// </summary>
public sealed class BattleClock
{
    /// <summary>Mode 2 Bullet-Time: how far hovering or selecting a card slows real-time combat.</summary>
    public const float BulletTimeFactor = 0.2f;

    /// <summary>
    /// Ticks paid out per frame at most, so one long frame cannot jump the fight ahead; the excess stays
    /// banked and is paid out over the following frames.
    /// </summary>
    public const int MaxTicksPerFrame = 6;

    private const double TickIntervalSeconds = 1.0 / BattleTempo.TicksPerSecond;

    private double _bankedSeconds;

    /// <summary>
    /// Banks <paramref name="elapsedSeconds"/> of real time and returns how many ticks to simulate now.
    /// Bullet time applies only in <see cref="BattleModeKind.RealtimeBlitz"/>, while a card is focused.
    /// </summary>
    public int Advance(double elapsedSeconds, float speedMultiplier, BattleModeKind mode, bool cardFocused)
    {
        if (!double.IsFinite(elapsedSeconds) || elapsedSeconds < 0.0)
        {
            throw new ArgumentOutOfRangeException(nameof(elapsedSeconds), elapsedSeconds, "Elapsed seconds must be finite and non-negative.");
        }

        if (!float.IsFinite(speedMultiplier) || speedMultiplier < 0.0f)
        {
            throw new ArgumentOutOfRangeException(nameof(speedMultiplier), speedMultiplier, "Speed multiplier must be finite and non-negative.");
        }

        float bulletTimeFactor = mode switch
        {
            BattleModeKind.RealtimeBlitz => cardFocused ? BulletTimeFactor : 1.0f,
            BattleModeKind.TacticalClash => 1.0f,
            _ => throw new ArgumentOutOfRangeException(nameof(mode), mode, "Unknown battle mode.")
        };
        _bankedSeconds += elapsedSeconds * speedMultiplier * bulletTimeFactor;

        int ticks = (int)(_bankedSeconds / TickIntervalSeconds);
        if (ticks <= 0)
        {
            return 0;
        }

        ticks = Math.Min(ticks, MaxTicksPerFrame);
        _bankedSeconds -= ticks * TickIntervalSeconds;
        return ticks;
    }

    /// <summary>Drops banked time, so a new pulse or battle starts from a clean step boundary.</summary>
    public void Reset() => _bankedSeconds = 0.0;
}
