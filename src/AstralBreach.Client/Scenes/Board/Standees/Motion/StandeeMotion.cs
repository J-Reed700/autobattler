using AstralBreach.Domain.Primitives;
using Godot;

namespace AstralBreach.Client.Scenes.Board.Standees.Motion;

/// <summary>
/// Everything that moves a standee: its glide between hexes and the player's hold, its drop onto the board, the way it
/// faces, the strikes, kicks, casts and hits it plays, a promotion's burst and its idle bob. Advanced each frame, it poses the
/// standee and its card.
/// </summary>
internal sealed class StandeeMotion
{
    /// <summary>How far, in degrees, a standee's cutout pitches back toward the camera at rest.</summary>
    public const float CardTiltDegrees = -26.0f;

    // How far a held standee swells, as a share of its size, once fully lifted.
    private const float HeldSwell = 0.18f;

    // How high the card bobs as it idles, and how fast in radians a second.
    private const float BobHeight = 0.016f;
    private const float BobSpeed = 2.5f;
    private const float BreathSpeed = 2.2f;

    // How strong a burst a blink lands with, against a promotion's full one.
    private const float BlinkBurst = 0.65f;

    // How a unit's id spreads the phases of standees side by side.
    private const float PhaseSpread = 1.37f;

    private readonly StandeeGlide _glide = new();
    private readonly SpawnDrop _drop = new();
    private readonly MeleeStrike _strike = new();
    private readonly RangedKick _kick = new();
    private readonly CastSwell _cast = new();
    private readonly HitTilt _tilt = new();
    private readonly PromoteBurst _burst = new();
    private float _time;
    private float _phase;
    private StandeeFacing? _facing;

    public StandeeBeat Beat => new(_time, _phase);

    public bool IsDropping => _drop.IsDropping;

    /// <summary>The way the standee faces, which it has once it is first faced.</summary>
    public StandeeFacing Facing => _facing ?? throw new InvalidOperationException("A standee faces no way until it is faced.");

    /// <summary>Where a drop starts: <see cref="SpawnDrop.Height"/> above where the standee stands, knock and all.</summary>
    public Vector3 DropStart => _glide.Base + _glide.Knock + new Vector3(0.0f, SpawnDrop.Height, 0.0f);

    /// <summary>Takes <paramref name="unit"/>'s phase and glides toward <paramref name="floor"/>, its unit's hex.</summary>
    public void Track(UnitId unit, Vector3 floor)
    {
        _phase = (unit.Value * PhaseSpread) % Mathf.Tau;
        _glide.GlideTo(floor);
    }

    /// <summary>Stands where the standee glides to at once.</summary>
    public void Settle() => _glide.Settle();

    public void Hold(bool held, Vector3? preview) => _glide.Hold(held, preview);

    /// <summary>Faces the standee <paramref name="facing"/>.</summary>
    public void Face(StandeeFacing facing) => _facing = facing;

    /// <summary>Turns the standee to face <paramref name="point"/>, as <see cref="StandeeFacing.Toward"/> turns it from where it stands.</summary>
    public void TurnToward(Vector3 point) => _facing = Facing.Toward(point - _glide.Base);

    /// <summary>Strikes toward <paramref name="target"/>, along <see cref="StandeeHeading.Along"/>.</summary>
    public void Strike(Vector3 target, bool critical) =>
        _strike.Start(StandeeHeading.Along(target - _glide.Base, Facing), critical);

    /// <summary>Kicks back from <paramref name="target"/>, along <see cref="StandeeHeading.Along"/>.</summary>
    public void Kick(Vector3 target) => _kick.Start(StandeeHeading.Along(target - _glide.Base, Facing));

    public void Cast() => _cast.Start();

    /// <summary>
    /// Takes a hit from <paramref name="source"/>, knocked <paramref name="strength"/> away from it along
    /// <see cref="StandeeHeading.Along"/>.
    /// </summary>
    public void TakeHit(Vector3 source, float strength, bool critical)
    {
        Vector3 away = StandeeHeading.Along(_glide.Base - source, Facing);
        _glide.KnockBy(away * strength);
        _tilt.Start(away, critical);
    }

    public void Drop() => _drop.Start();

    /// <summary>Stands at <paramref name="floor"/> at once with a burst, its knock, strike and kick cut short.</summary>
    public void BlinkTo(Vector3 floor)
    {
        _glide.JumpTo(floor);
        _strike.Stop();
        _kick.Stop();
        _burst.Start(BlinkBurst);
    }

    public void Promote() => _burst.Start(1.0f);

    /// <summary>
    /// Plays <paramref name="delta"/> seconds more of every motion and poses the standee for the frame, its card resting
    /// <paramref name="cardRest"/> above the floor before it bobs or moves.
    /// </summary>
    public StandeePose Advance(float delta, float cardRest)
    {
        _time += delta;
        _glide.Advance(delta);
        (float dropHeight, float dropScale) = _drop.Advance(delta);
        CardMove strike = _strike.Advance(delta);
        CardMove kick = _kick.Advance(delta);
        CardMove cast = _cast.Advance(delta);
        CardMove tilt = _tilt.Advance(delta);

        Vector3 position = _glide.Base + _glide.Knock + strike.Offset + kick.Offset + new Vector3(0.0f, dropHeight + _glide.Lift, 0.0f);
        Vector3 scale = Vector3.One * (dropScale * (1.0f + (HeldSwell * _glide.Lift)));
        var cardPosition = new Vector3(0.0f, cardRest + (BobHeight * Beat.Wave(BobSpeed)) + strike.Hop + cast.Hop, 0.0f);
        var cardRotation = new Vector3(
            CardTiltDegrees + strike.PitchDegrees + kick.PitchDegrees + tilt.PitchDegrees,
            0.0f,
            strike.RollDegrees + kick.RollDegrees + tilt.RollDegrees);
        Vector3 cardScale = Vector3.One * _burst.Advance(delta);
        float breath = Beat.Wave(BreathSpeed);
        cardScale *= new Vector3(1.0f - (0.012f * breath), 1.0f + (0.018f * breath), 1.0f);
        cardScale *= strike.Scale;
        cardScale *= kick.Scale;
        cardScale *= cast.Scale;
        cardScale *= tilt.Scale;
        return new StandeePose(position, scale, cardPosition, cardRotation, cardScale);
    }
}
