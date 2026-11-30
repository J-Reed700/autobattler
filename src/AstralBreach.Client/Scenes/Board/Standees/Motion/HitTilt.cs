using Godot;

namespace AstralBreach.Client.Scenes.Board.Standees.Motion;

/// <summary>
/// The tilt of a hit: the card pitches and rolls away from the blow and squashes flat, then eases upright. A critical
/// hit tilts it further and for longer.
/// </summary>
internal sealed class HitTilt
{
    private const float Duration = 0.20f;
    private const float CriticalDuration = 0.26f;
    private const float Tilt = 14.0f;
    private const float CriticalTilt = 20.0f;

    // How far into the tilt its jolt ends, as a share of it.
    private const float JoltEnd = 0.15f;

    private static readonly Vector3 SquashScale = new(1.16f, 0.85f, 1.0f);

    // Seconds into the tilt, or below zero when none is playing.
    private float _time = -1.0f;
    private float _duration = Duration;
    private Vector3 _away = Vector3.Back;
    private float _tilt = Tilt;

    /// <summary>Starts a tilt along <paramref name="away"/>, the level unit vector away from the blow.</summary>
    public void Start(Vector3 away, bool critical)
    {
        _away = away;
        _tilt = critical ? CriticalTilt : Tilt;
        _duration = critical ? CriticalDuration : Duration;
        _time = 0.0f;
    }

    /// <summary>Plays <paramref name="delta"/> seconds more of the tilt, ending it once it has played out.</summary>
    public CardMove Advance(float delta)
    {
        if (_time < 0.0f)
        {
            return CardMove.None;
        }

        _time += delta;
        if (_time >= _duration)
        {
            _time = -1.0f;
            return CardMove.None;
        }

        float u = _time / _duration;
        float envelope = u < JoltEnd
            ? u / JoltEnd
            : Mathf.Pow(1.0f - ((u - JoltEnd) / 0.85f), 2.0f);
        return new CardMove(
            Vector3.Zero,
            0.0f,
            ((_away.Z * _tilt) - (0.35f * _tilt)) * envelope,
            -_away.X * _tilt * envelope,
            Vector3.One.Lerp(SquashScale, envelope));
    }
}
