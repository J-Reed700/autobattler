using System.Numerics;

namespace PixelForge.Anatomy;

/// <summary>A solved two-bone limb: shoulder or hip, elbow or knee, wrist or ankle.</summary>
public sealed record Limb(Vector3 Root, Vector3 Joint, Vector3 End)
{
    public Vector3 UpperDirection => Vector3.Normalize(Joint - Root);

    public Vector3 LowerDirection => Vector3.Normalize(End - Joint);

    /// <summary>The way the joint bends: from the line between root and end toward the joint. +Z for a dead-straight limb.</summary>
    public Vector3 Bend
    {
        get
        {
            Vector3 axis = End - Root;
            Vector3 toJoint = Joint - Root;
            float lengthSquared = axis.LengthSquared();
            Vector3 offset = lengthSquared > 1e-12f ? toJoint - (axis * (Vector3.Dot(toJoint, axis) / lengthSquared)) : Vector3.Zero;
            return offset.LengthSquared() > 1e-12f ? Vector3.Normalize(offset) : Vector3.UnitZ;
        }
    }

    /// <summary>A point on the upper bone, 0 at the root and 1 at the joint.</summary>
    public Vector3 AlongUpper(float t) => Vector3.Lerp(Root, Joint, t);

    /// <summary>A point on the lower bone, 0 at the joint and 1 at the end.</summary>
    public Vector3 AlongLower(float t) => Vector3.Lerp(Joint, End, t);

    /// <summary>The point <paramref name="distance"/> past the end along the lower bone: the palm, the grip.</summary>
    public Vector3 Beyond(float distance) => End + (LowerDirection * distance);
}
