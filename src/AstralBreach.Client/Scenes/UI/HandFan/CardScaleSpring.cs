using Godot;

namespace AstralBreach.Client.Scenes.UI.HandFan;

/// <summary>
/// The elastic pop of one card's scale in the hand: a damped spring that pulls the scale toward its pose's and is
/// kicked when the card is newly selected or newly hovered.
/// </summary>
internal sealed class CardScaleSpring
{
    private const float Stiffness = 260.0f;
    private const float Damping = 18.5f;
    private const float HoverPopImpulse = 0.85f;
    private const float SelectPopImpulse = 1.25f;
    private const float SmallestScale = 0.78f;
    private const float LargestScale = 1.22f;
    private const float StretchAtRest = 0.0008f;
    private const float VelocityAtRest = 0.005f;
    private const float DrawnScale = 0.88f;
    private const float DrawnVelocity = 0.65f;

    private float _target = HandFanPose.RestScale;
    private float _velocity;
    private bool _wasHovered;
    private bool _wasSelected;

    private CardScaleSpring()
    {
    }

    /// <summary>The card's scale now.</summary>
    public float Scale { get; private set; } = HandFanPose.RestScale;

    /// <summary>Whether <see cref="Advance"/> would change <see cref="Scale"/>: the spring is not yet at rest on its target.</summary>
    public bool IsMoving => IsSwinging || !Mathf.IsEqualApprox(Scale, _target);

    private bool IsSwinging => Mathf.Abs(_target - Scale) > StretchAtRest || Mathf.Abs(_velocity) > VelocityAtRest;

    /// <summary>The spring of a card just drawn: shrunk and already growing, so it springs into the hand.</summary>
    public static CardScaleSpring Drawn() => new() { Scale = DrawnScale, _velocity = DrawnVelocity };

    /// <summary>
    /// Pulls the spring toward <paramref name="targetScale"/>, kicking it if <paramref name="card"/> has just been
    /// selected, or else just hovered.
    /// </summary>
    public void Aim(float targetScale, HandFanCard card)
    {
        if (card.IsSelected && !_wasSelected)
        {
            _velocity += SelectPopImpulse;
        }
        else if (card.IsHovered && !_wasHovered && !card.IsSelected)
        {
            _velocity += HoverPopImpulse;
        }

        _wasHovered = card.IsHovered;
        _wasSelected = card.IsSelected;
        _target = targetScale;
    }

    /// <summary>
    /// Moves the scale on by <paramref name="stepSeconds"/>: it swings while the spring is stretched or moving, within
    /// 0.78 and 1.22, and then lands exactly on its target.
    /// </summary>
    public void Advance(float stepSeconds)
    {
        if (IsSwinging)
        {
            float displacement = _target - Scale;
            float accel = (displacement * Stiffness) - (_velocity * Damping);
            _velocity += accel * stepSeconds;
            Scale = Mathf.Clamp(Scale + (_velocity * stepSeconds), SmallestScale, LargestScale);
        }
        else if (!Mathf.IsEqualApprox(Scale, _target))
        {
            Scale = _target;
            _velocity = 0.0f;
        }
    }
}
