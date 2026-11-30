using Godot;

namespace AstralBreach.Client.Scenes.Board.Standees.Motion;

/// <summary>The swell of an ability cast: the card levitates in a hop and swells, then settles.</summary>
internal sealed class CastSwell
{
    private const float Duration = 0.26f;
    private const float PeakHop = 0.24f;

    private static readonly Vector3 SwellScale = new(1.12f, 1.12f, 1.0f);

    // Seconds into the cast, or below zero when none is playing.
    private float _time = -1.0f;

    public void Start() => _time = 0.0f;

    /// <summary>Plays <paramref name="delta"/> seconds more of the cast, ending it once it has played out.</summary>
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
        float hopEnvelope = Mathf.Sin(Mathf.Pow(u, 0.72f) * Mathf.Pi);
        float swellEnvelope = Mathf.Sin(Mathf.Pow(u, 0.65f) * Mathf.Pi);
        return new CardMove(Vector3.Zero, PeakHop * hopEnvelope, 0.0f, 0.0f, Vector3.One.Lerp(SwellScale, swellEnvelope));
    }
}
