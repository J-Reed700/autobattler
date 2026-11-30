using Godot;

namespace AstralBreach.Client.Scenes.Board.Standees.Motion;

/// <summary>
/// The kick of a ranged shot: the standee snaps back from its target, its card tilting back and squashing wide, then
/// eases home.
/// </summary>
internal sealed class RangedKick
{
    private const float Duration = 0.18f;
    private const float Distance = 0.18f;

    // How far into the kick its snap back ends, as a share of it.
    private const float SnapEnd = 0.18f;

    private static readonly Vector3 SquashScale = new(1.08f, 0.92f, 1.0f);

    // Seconds into the kick, or below zero when none is playing.
    private float _time = -1.0f;
    private Vector3 _direction = Vector3.Right;

    /// <summary>Starts a kick away from <paramref name="direction"/>, the level unit vector toward the target.</summary>
    public void Start(Vector3 direction)
    {
        _direction = direction;
        _time = 0.0f;
    }

    public void Stop() => _time = -1.0f;

    /// <summary>Plays <paramref name="delta"/> seconds more of the kick, ending it once it has played out.</summary>
    public CardMove Advance(float delta)
    {
        if (_time < 0.0f)
        {
            return CardMove.None;
        }

        _time += delta;
        if (_time >= Duration)
        {
            _time = -1.0f;
            return CardMove.None;
        }

        float u = _time / Duration;
        float envelope = u < SnapEnd
            ? u / SnapEnd
            : Mathf.Pow(1.0f - ((u - SnapEnd) / 0.82f), 2.1f);
        return new CardMove(
            -_direction * (Distance * envelope),
            0.0f,
            -10.0f * envelope,
            _direction.X * 7.0f * envelope,
            Vector3.One.Lerp(SquashScale, envelope));
    }
}
