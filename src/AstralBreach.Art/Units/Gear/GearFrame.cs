using System.Numerics;
using PixelForge.Anatomy;
using PixelForge.Rendering;
using PixelForge.Sdf;

namespace AstralBreach.Art.Units.Gear;

/// <summary>
/// A local frame for authoring a prop (weapon, shield, wing) once in its own axes, local +Y along its length,
/// and then placing it anywhere in the model.
/// </summary>
public sealed record GearFrame(ModelBuilder Model, Vector3 Origin, Quaternion Rotation)
{
    /// <summary>A frame with local +Y along <paramref name="aim"/>, turned so the prop's flat face (local +Z) is shown to the portrait camera.</summary>
    public static GearFrame Aimed(ModelBuilder model, Vector3 origin, Vector3 aim) =>
        new(model, origin, Rotations.Broadside(aim, CameraAngle.ThreeQuarter.ToViewer));

    /// <summary>A frame on a closed fist: local +Y up the haft the grip solved, the flat turned to the portrait camera.</summary>
    public static GearFrame Held(ModelBuilder model, HandGrip grip)
    {
        ArgumentNullException.ThrowIfNull(grip);
        return Aimed(model, grip.Center, grip.Axis);
    }

    /// <summary>
    /// A frame strapped to the outside of a forearm, <paramref name="standoff"/> clear of its bone: local +Z faces the
    /// way the body does (<paramref name="facing"/> turns +Z), squared to the forearm, and local +Y stands as near
    /// upright as that allows, so a shield rides the arm instead of hanging off the fist.
    /// </summary>
    public static GearFrame OnForearm(ModelBuilder model, Limb arm, Quaternion facing, float standoff)
    {
        ArgumentNullException.ThrowIfNull(arm);
        Vector3 along = arm.LowerDirection;
        Vector3 front = Vector3.Transform(Vector3.UnitZ, facing);
        Vector3 face = front - (along * Vector3.Dot(front, along));
        face = face.LengthSquared() > 1e-6f ? Vector3.Normalize(face) : front;
        Vector3 up = Vector3.UnitY - (face * Vector3.Dot(Vector3.UnitY, face));
        Quaternion rotation = Rotations.Broadside(up.LengthSquared() > 1e-6f ? up : along, face);
        return new GearFrame(model, arm.AlongLower(0.5f) + (face * standoff), rotation);
    }

    public Vector3 ToWorld(Vector3 local) => Origin + Vector3.Transform(local, Rotation);

    public GearFrame Place(ISdfShape shape, Vector3 local, MaterialSlot material, float blend = 0f) =>
        Place(shape, local, Quaternion.Identity, material, blend);

    public GearFrame Place(ISdfShape shape, Vector3 local, Quaternion localRotation, MaterialSlot material, float blend = 0f)
    {
        Model.Add(new SdfPart(shape, ToWorld(local), Rotation * localRotation, material, blend));
        return this;
    }

    /// <summary>Places the prop and its mirror across the frame's local X axis (both wings, both rails).</summary>
    public GearFrame PlacePair(ISdfShape shape, Vector3 local, Quaternion localRotation, MaterialSlot material)
    {
        ArgumentNullException.ThrowIfNull(shape);
        Place(shape, local, localRotation, material);
        var mirroredRotation = new Quaternion(localRotation.X, -localRotation.Y, -localRotation.Z, localRotation.W);
        return Place(shape.MirroredX(), local with { X = -local.X }, mirroredRotation, material);
    }
}
