using AstralBreach.Application.Services;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Client.Scenes.UI.Battle.Flow;

/// <summary>
/// How fast a clash plays on the battle screen: the speed the player picked, the hitstop that holds the action still
/// after a heavy hit, and the clock that turns frame time into battle ticks.
/// </summary>
internal sealed class BattlePace
{
    private const float FastSpeed = 2.0f;
    private const float NormalSpeed = 1.0f;
    private const float MinHitstop = 0.02f;
    private const float MaxHitstop = 0.11f;

    private readonly BattleClock _clock = new();

    public float SpeedMultiplier { get; private set; } = NormalSpeed;

    /// <summary>The seconds of hitstop left.</summary>
    public float Hitstop { get; private set; }

    /// <summary>Whether a hitstop holds the action still.</summary>
    public bool IsHeld => Hitstop > 0.0f;

    /// <summary>The speed as its button shows it.</summary>
    public string SpeedText => $"{SpeedMultiplier:F0}x";

    /// <summary>Switches between normal and double speed.</summary>
    public void ToggleSpeed() => SpeedMultiplier = SpeedMultiplier < 1.5f ? FastSpeed : NormalSpeed;

    /// <summary>Holds the action still for <paramref name="duration"/> seconds, kept to a short beat, unless a longer hold is on.</summary>
    public void Hold(float duration) => Hitstop = MathF.Max(Hitstop, Math.Clamp(duration, MinHitstop, MaxHitstop));

    /// <summary>Spends <paramref name="delta"/> seconds of the hitstop, down to none left.</summary>
    public void SpendHitstop(float delta) => Hitstop = MathF.Max(0.0f, Hitstop - delta);

    /// <summary>
    /// Moves the clock on by <paramref name="elapsedSeconds"/> of frame time at the picked speed, and returns the
    /// battle ticks that time plays; time short of a tick stays banked for the next frame.
    /// </summary>
    public int AdvanceClock(double elapsedSeconds, BattleModeKind mode, bool cardFocused) =>
        _clock.Advance(elapsedSeconds, SpeedMultiplier, mode, cardFocused);

    /// <summary>Drops the clock's banked time, as a new clash pulse does.</summary>
    public void RestartClock() => _clock.Reset();

    /// <summary>Drops the banked time and any hitstop, as a battle starting afresh does. The picked speed stays.</summary>
    public void Reset()
    {
        _clock.Reset();
        Hitstop = 0.0f;
    }
}
