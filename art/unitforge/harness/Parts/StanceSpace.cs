using System.Numerics;

/// <summary>
/// Turns between a bone's bind space and the standing pose, so a part riding one bone can be placed by where it has to
/// land once the clip has bent the body: a pack kept upright on a stooped back, a pipe that clears the head whatever the
/// clip does to the chest. Idle clips pitch and lower the torso a long way, so a shape placed in bind space above the
/// shoulders can end up in front of the face.
/// </summary>
public static class StanceSpace
{
    /// <summary>The bone's bind space to the standing pose, presentation turn included.</summary>
    public static Matrix4x4 Of(UnitBuild u, string bone)
    {
        var (clip, phase) = u.Stance ?? throw new InvalidOperationException("Give the unit a stance before placing parts by it.");
        return u.Skin(clip, phase)[u.Rig[bone]] * u.Turn(clip);
    }

    /// <summary>A point given in one bone's bind space, where the stance puts it.</summary>
    public static Vector3 Posed(UnitBuild u, string bone, Vector3 bind) => Vector3.Transform(bind, Of(u, bone));

    /// <summary>The placement, in <paramref name="bone"/>'s bind space, that lands a part at <paramref name="posed"/> in the stance.</summary>
    public static Matrix4x4 Unposed(UnitBuild u, string bone, Matrix4x4 posed)
    {
        Matrix4x4.Invert(Of(u, bone), out Matrix4x4 inv);
        return posed * inv;
    }

    /// <summary>
    /// Turns <paramref name="frame"/>, a placement in <paramref name="bone"/>'s bind space, about its own Y so that once posed
    /// its +Z looks as near <paramref name="facing"/> (in the stance) as that turn allows: a held blade or a wrench turning
    /// its flat to the viewer about its grip.
    /// </summary>
    public static Matrix4x4 TurnedToward(UnitBuild u, string bone, Matrix4x4 frame, Vector3 facing)
    {
        Matrix4x4.Invert(frame * Of(u, bone), out Matrix4x4 toFrame);
        Vector3 view = Vector3.TransformNormal(facing, toFrame);
        return Matrix4x4.CreateRotationY(MathF.Atan2(view.X, view.Z)) * frame;
    }

    /// <summary>The bind-space point on <paramref name="bone"/> that lands on <paramref name="posed"/> in the stance.</summary>
    public static Vector3 Unposed(UnitBuild u, string bone, Vector3 posed)
    {
        Matrix4x4.Invert(Of(u, bone), out Matrix4x4 inv);
        return Vector3.Transform(posed, inv);
    }

    /// <summary>The bind-space points on <paramref name="bone"/> that land on <paramref name="posed"/> in the stance.</summary>
    public static Vector3[] Unposed(UnitBuild u, string bone, IEnumerable<Vector3> posed)
    {
        Matrix4x4.Invert(Of(u, bone), out Matrix4x4 inv);
        return [.. posed.Select(p => Vector3.Transform(p, inv))];
    }
}
