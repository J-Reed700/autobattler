using System.Numerics;

/// <summary>
/// Orients props strapped to a limb or hung from a held haft by directions seen in the unit's stance, so a tall shield
/// stands upright and a pendulum hangs plumb whatever the pose. <see cref="Kit.Aimed"/> fixes one axis; this fixes two.
/// </summary>
public static class LimbFrame
{
    /// <summary>Where <paramref name="world"/>, a direction in the unit's stance, points in <paramref name="bone"/>'s bind space.</summary>
    public static Vector3 ToBind(UnitBuild u, string bone, Vector3 world)
    {
        Matrix4x4.Invert(StanceSpace.Of(u, bone), out Matrix4x4 inverse);
        return Vector3.Normalize(Vector3.TransformNormal(Vector3.Normalize(world), inverse));
    }

    /// <summary>Where <paramref name="world"/> points in a prop frame carried by <paramref name="bone"/> (such as a grip frame).</summary>
    public static Vector3 InFrame(UnitBuild u, string bone, Matrix4x4 frame, Vector3 world)
    {
        Matrix4x4.Invert(frame, out Matrix4x4 inverse);
        return Vector3.Normalize(Vector3.TransformNormal(ToBind(u, bone, world), inverse));
    }

    /// <summary>
    /// The bind-space placement on <paramref name="bone"/> of a shape drawn in the unit's stance, so the shape sits exactly
    /// where it was drawn and rides the bone from there: for cloth flaring in the pose, or a trail behind it.
    /// </summary>
    public static Matrix4x4 FromStance(UnitBuild u, string bone)
    {
        Matrix4x4.Invert(StanceSpace.Of(u, bone), out Matrix4x4 inverse);
        return inverse;
    }

    /// <summary>
    /// A bind-space frame on <paramref name="bone"/> at <paramref name="origin"/> whose +Y runs exactly along
    /// <paramref name="along"/> and whose +Z turns as near <paramref name="face"/> as it can, both seen in the stance: a
    /// blade laid along a forearm, its flat turned to the viewer.
    /// </summary>
    public static Matrix4x4 Along(UnitBuild u, string bone, Vector3 origin, Vector3 along, Vector3 face)
    {
        Vector3 y = ToBind(u, bone, along), z = ToBind(u, bone, face);
        z = Vector3.Normalize(z - (Vector3.Dot(z, y) * y));
        Vector3 x = Vector3.Cross(y, z);
        return new Matrix4x4(x.X, x.Y, x.Z, 0, y.X, y.Y, y.Z, 0, z.X, z.Y, z.Z, 0, origin.X, origin.Y, origin.Z, 1);
    }

    /// <summary>
    /// A bind-space frame on <paramref name="bone"/> at <paramref name="origin"/> whose +Z faces <paramref name="face"/> and
    /// whose +Y runs as near <paramref name="up"/> as it can, both seen in the stance. A slab drawn in X/Y lies flat on it.
    /// </summary>
    public static Matrix4x4 Facing(UnitBuild u, string bone, Vector3 origin, Vector3 face, Vector3 up)
    {
        Vector3 z = ToBind(u, bone, face), y = ToBind(u, bone, up);
        y = Vector3.Normalize(y - (Vector3.Dot(y, z) * z));
        Vector3 x = Vector3.Cross(y, z);
        return new Matrix4x4(x.X, x.Y, x.Z, 0, y.X, y.Y, y.Z, 0, z.X, z.Y, z.Z, 0, origin.X, origin.Y, origin.Z, 1);
    }

    /// <summary>
    /// As <see cref="Facing"/>, but square in the stance instead of in bind space, so a bone's thickness edit neither skews
    /// nor stretches the prop: it stands exactly along <paramref name="face"/> and <paramref name="up"/>, at its own size,
    /// with its origin where <paramref name="anchor"/> (in bind space) lands. For a pole or mast, which must stand true on
    /// a thickened back.
    /// </summary>
    public static Matrix4x4 Square(UnitBuild u, string bone, Vector3 anchor, Vector3 face, Vector3 up)
    {
        Vector3 z = Vector3.Normalize(face), x = Vector3.Normalize(Vector3.Cross(up, z)), y = Vector3.Cross(z, x), o = StanceSpace.Posed(u, bone, anchor);
        return StanceSpace.Unposed(u, bone, new Matrix4x4(x.X, x.Y, x.Z, 0, y.X, y.Y, y.Z, 0, z.X, z.Y, z.Z, 0, o.X, o.Y, o.Z, 1));
    }
}
