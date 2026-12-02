using Godot;

namespace AstralBreach.Client.Scenes.Board.Standees.Motion;

/// <summary>
/// A standee's drop onto the board as its unit deploys: it falls from <see cref="Height"/> above its hex, starting at
/// <see cref="StartScale"/>, and swells past full size as it lands before settling.
/// </summary>
internal sealed class SpawnDrop
{
    /// <summary>How high above its hex a dropping standee starts.</summary>
    public const float Height = 1.35f;

    /// <summary>The scale a dropping standee starts at.</summary>
    public const float StartScale = 0.72f;

    private const float Duration = 0.28f;
    private const float PeakScale = 1.05f;

    // How far into the drop the standee swells to its peak, as a share of it.
    private const float SwellEnd = 0.72f;

    // The share of the drop still to fall: 1 as it starts, 0 once landed.
    private float _left;

    public bool IsDropping => _left > 0.0f;

    public void Start() => _left = 1.0f;

    /// <summary>
    /// Plays <paramref name="delta"/> seconds more of the drop: how high above its hex the standee is, and its scale.
    /// A standee that is not dropping stands on its hex at full size.
    /// </summary>
    public (float Height, float Scale) Advance(float delta)
    {
        if (_left <= 0.0f)
        {
            return (0.0f, 1.0f);
        }

        _left = Mathf.Max(0.0f, _left - (delta / Duration));
        float p = 1.0f - _left;
        float scale = p < SwellEnd
            ? Mathf.Lerp(StartScale, PeakScale, Mathf.Clamp(p / SwellEnd, 0.0f, 1.0f))
            : Mathf.Lerp(PeakScale, 1.0f, Mathf.Clamp((p - SwellEnd) / 0.28f, 0.0f, 1.0f));
        return (Height * _left * _left, scale);
    }
}
