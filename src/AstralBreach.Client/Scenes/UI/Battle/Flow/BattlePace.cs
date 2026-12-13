using System.Collections.Immutable;
using AstralBreach.Application.Services;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Client.Scenes.UI.Battle.Flow;

/// <summary>
/// How fast a clash plays on the battle screen: the speed tier the player picked, whether a tactical freeze holds the
/// simulation still, the hitstop that holds the action after a heavy hit, and the clock that turns frame time into
/// battle ticks.
/// </summary>
internal sealed class BattlePace
{
    /// <summary>The battle speed multipliers the player can step between, slowest to fastest.</summary>
    public static readonly ImmutableArray<float> SpeedTiers = [1.0f, 2.0f, 3.0f, 4.0f];

    private const float MinHitstop = 0.02f;
    private const float MaxHitstop = 0.11f;

    private readonly BattleClock _clock = new();

    private int _speedIndex;

    public float SpeedMultiplier => SpeedTiers[_speedIndex];

    /// <summary>Whether the player has frozen the clash to inspect units or step tick by tick.</summary>
    public bool IsPaused { get; private set; }

    /// <summary>The seconds of hitstop left.</summary>
    public float Hitstop { get; private set; }

    /// <summary>Whether a hitstop holds the action still.</summary>
    public bool IsHeld => Hitstop > 0.0f;

    /// <summary>The speed as its button shows it.</summary>
    public string SpeedText => $"{SpeedMultiplier:F0}x";

    /// <summary>Steps to the next speed tier, wrapping back to normal speed after the fastest.</summary>
    public void CycleSpeed() => _speedIndex = (_speedIndex + 1) % SpeedTiers.Length;

    /// <summary>Picks speed tier <paramref name="tierIndex"/> from <see cref="SpeedTiers"/>.</summary>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="tierIndex"/> is outside <see cref="SpeedTiers"/>.</exception>
    public void SetSpeedTier(int tierIndex)
    {
        if (tierIndex < 0 || tierIndex >= SpeedTiers.Length)
        {
            throw new ArgumentOutOfRangeException(nameof(tierIndex), tierIndex, "Speed tier index is outside the available speed tiers.");
        }

        _speedIndex = tierIndex;
    }

    /// <summary>Freezes the running clash until resumed.</summary>
    public void Pause() => IsPaused = true;

    /// <summary>Releases a tactical freeze so the clash continues.</summary>
    public void Resume() => IsPaused = false;

    /// <summary>Switches between frozen and running.</summary>
    public void TogglePause() => IsPaused = !IsPaused;

    /// <summary>Holds the action still for <paramref name="duration"/> seconds, kept to a short beat, unless a longer hold is on.</summary>
    public void Hold(float duration) => Hitstop = MathF.Max(Hitstop, Math.Clamp(duration, MinHitstop, MaxHitstop));

    /// <summary>Spends <paramref name="delta"/> seconds of the hitstop, down to none left.</summary>
    public void SpendHitstop(float delta) => Hitstop = MathF.Max(0.0f, Hitstop - delta);

    /// <summary>
    /// Moves the clock on by <paramref name="elapsedSeconds"/> of frame time at the picked speed, and returns the
    /// battle ticks that time plays; time short of a tick stays banked for the next frame. While paused, no time is
    /// banked and zero ticks play.
    /// </summary>
    public int AdvanceClock(double elapsedSeconds, BattleModeKind mode, bool cardFocused) =>
        IsPaused ? 0 : _clock.Advance(elapsedSeconds, SpeedMultiplier, mode, cardFocused);

    /// <summary>Drops the clock's banked time and releases any pause, as a new clash pulse does.</summary>
    public void RestartClock()
    {
        _clock.Reset();
        IsPaused = false;
    }

    /// <summary>Drops the banked time, any pause and any hitstop, as a battle starting afresh does. The picked speed stays.</summary>
    public void Reset()
    {
        _clock.Reset();
        Hitstop = 0.0f;
        IsPaused = false;
    }
}
