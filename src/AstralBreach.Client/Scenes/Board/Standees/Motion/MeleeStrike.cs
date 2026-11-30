using Godot;

namespace AstralBreach.Client.Scenes.Board.Standees.Motion;

/// <summary>
/// A melee strike in three beats: a wind-up back from the target, a snap strike toward it with a hop, and a springy
/// follow-through home. A critical strike reaches further and hops higher.
/// </summary>
internal sealed class MeleeStrike
{
    private const float Duration = 0.26f;
    private const float WindUpEnd = 0.05f;
    private const float StrikeEnd = 0.13f;

    private static readonly Vector3 WindUpScale = new(1.06f, 0.92f, 1.0f);
    private static readonly Vector3 StrikeScale = new(0.90f, 1.14f, 1.0f);

    // Seconds into the strike, or below zero when none is playing.
    private float _time = -1.0f;
    private Vector3 _direction = Vector3.Right;
    private bool _critical;

    /// <summary>Starts a strike along <paramref name="direction"/>, a level unit vector.</summary>
    public void Start(Vector3 direction, bool critical)
    {
        _direction = direction;
        _critical = critical;
        _time = 0.0f;
    }

    public void Stop() => _time = -1.0f;

    /// <summary>Plays <paramref name="delta"/> seconds more of the strike, ending it once it has played out.</summary>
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

        float reach = _critical ? 0.64f : 0.50f;
        float peakHop = _critical ? 0.09f : 0.06f;
        return _time < WindUpEnd ? WindUp() : _time < StrikeEnd ? Strike(reach, peakHop) : FollowThrough(reach, peakHop);
    }

    private CardMove WindUp()
    {
        float t = _time / WindUpEnd;
        float ease = 1.0f - ((1.0f - t) * (1.0f - t));
        return new CardMove(
            _direction * Mathf.Lerp(0.0f, -0.14f, ease),
            Mathf.Lerp(0.0f, -0.02f, ease),
            Mathf.Lerp(0.0f, -10.0f, ease),
            Mathf.Lerp(0.0f, _direction.X * 8.0f, ease),
            Vector3.One.Lerp(WindUpScale, ease));
    }

    private CardMove Strike(float reach, float peakHop)
    {
        float t = (_time - WindUpEnd) / (StrikeEnd - WindUpEnd);
        float ease = 1.0f - Mathf.Pow(1.0f - t, 3.0f);
        return new CardMove(
            _direction * Mathf.Lerp(-0.14f, reach, ease),
            Mathf.Lerp(-0.02f, peakHop, ease),
            Mathf.Lerp(-10.0f, 14.0f, ease),
            Mathf.Lerp(_direction.X * 8.0f, -_direction.X * 11.0f, ease),
            WindUpScale.Lerp(StrikeScale, ease));
    }

    private CardMove FollowThrough(float reach, float peakHop)
    {
        float t = (_time - StrikeEnd) / (Duration - StrikeEnd);
        float spring = Mathf.Exp(-5.5f * t) * Mathf.Cos(t * Mathf.Pi * 1.5f);
        return new CardMove(
            _direction * (reach * spring),
            peakHop * Mathf.Max(0.0f, spring),
            14.0f * spring,
            -_direction.X * 11.0f * spring,
            Vector3.One + ((StrikeScale - Vector3.One) * spring));
    }
}
