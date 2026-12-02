using Godot;

namespace AstralBreach.Client.Scenes.Board.Standees.Motion;

/// <summary>
/// Where a standee stands as it glides: its base eases toward its unit's hex, or toward the drag preview while the
/// player holds it up, quicker then; it lifts while held; and a knock it takes eases back to nothing.
/// </summary>
internal sealed class StandeeGlide
{
    private const float Speed = 14.0f;
    private const float HeldSpeed = 18.0f;
    private const float LiftSpeed = 14.0f;
    private const float KnockSpeed = 16.0f;

    // How high a held standee lifts.
    private const float HeldLift = 0.38f;

    // The squared distance within which the base snaps onto where it glides to, and a knock to nothing.
    private const float SnapSquared = 0.0001f;

    // How near the lift snaps onto the height it eases to.
    private const float LiftSnap = 0.002f;

    private Vector3 _target;
    private bool _held;
    private Vector3? _preview;

    /// <summary>Where the standee stands before it is knocked, lifted or moved by a move.</summary>
    public Vector3 Base { get; private set; }

    /// <summary>How far a knock carries the standee from its base.</summary>
    public Vector3 Knock { get; private set; }

    /// <summary>How high the player's hold lifts the standee.</summary>
    public float Lift { get; private set; }

    /// <summary>Glides toward <paramref name="floor"/> from now on.</summary>
    public void GlideTo(Vector3 floor) => _target = floor;

    /// <summary>Puts the base where the standee glides to at once.</summary>
    public void Settle() => Base = _target;

    /// <summary>Stands at <paramref name="floor"/> at once, the knock gone.</summary>
    public void JumpTo(Vector3 floor)
    {
        _target = floor;
        Base = floor;
        Knock = Vector3.Zero;
    }

    public void KnockBy(Vector3 offset) => Knock = offset;

    /// <summary>Holds the standee up over <paramref name="preview"/>, or lets it go when not <paramref name="held"/>.</summary>
    public void Hold(bool held, Vector3? preview)
    {
        _held = held;
        _preview = held ? preview : null;
    }

    /// <summary>Glides, lifts and recovers for <paramref name="delta"/> seconds more.</summary>
    public void Advance(float delta)
    {
        Vector3 destination = _held && _preview is { } preview ? preview : _target;
        float glide = Ease(delta, _held ? HeldSpeed : Speed);
        Base = Base.DistanceSquaredTo(destination) > SnapSquared ? Base.Lerp(destination, glide) : destination;

        float lift = _held ? HeldLift : 0.0f;
        Lift = Mathf.Lerp(Lift, lift, Ease(delta, LiftSpeed));
        if (Mathf.Abs(Lift - lift) < LiftSnap)
        {
            Lift = lift;
        }

        float recovery = Ease(delta, KnockSpeed);
        Knock = Knock.LengthSquared() > SnapSquared ? Knock.Lerp(Vector3.Zero, recovery) : Vector3.Zero;
    }

    // The share of the way left that easing at speed covers in delta seconds, all of it at most.
    private static float Ease(float delta, float speed) => Mathf.Clamp(delta * speed, 0.0f, 1.0f);
}
