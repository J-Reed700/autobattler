using System.Numerics;
using PixelForge.Rendering;
using PixelForge.Sdf;
using static Kit;

/// <summary>
/// Flat-faced n-gon solids for structures and machines: hex prisms, stepped plinths, bands and frames with hard edges.
/// Each is turned so one face looks along a <c>facing</c> angle, in degrees from +X toward +Z across the ground;
/// <see cref="Viewer"/> turns a face square to the token's camera.
/// </summary>
public static class Faceted
{
    /// <summary>The token viewer's direction across the ground, in degrees from +X toward +Z: a face turned this way is seen square-on.</summary>
    public static float Viewer => 90f - CameraAngle.ThreeQuarter.YawDegrees;

    /// <summary>The turn that tips a shape's +Y toward the viewer by <paramref name="degrees"/>: a canopy, dish or drum lid shown to the camera.</summary>
    public static Quaternion TowardViewer(float degrees)
    {
        float view = Viewer * MathF.PI / 180f;
        return Quaternion.CreateFromAxisAngle(new Vector3(MathF.Sin(view), 0, -MathF.Cos(view)), degrees * MathF.PI / 180f);
    }

    /// <summary>A (radius, height) profile turned round Y into <paramref name="sides"/> flat faces, one facing <paramref name="facing"/> degrees.</summary>
    public static Shape Solid(MaterialSlot slot, int sides, float facing, params Vector2[] profile) =>
        Shape.Lathe(slot, profile, sides, faceted: true, startDegrees: facing - (180f / sides));

    /// <summary>A flat n-gon band between two circumradii, from <paramref name="y0"/> up to <paramref name="y1"/>: collars, rims, frames.</summary>
    public static Shape Band(MaterialSlot slot, int sides, float facing, float inner, float outer, float y0, float y1) =>
        Solid(slot, sides, facing, V(inner, y0), V(outer, y0), V(outer, y1), V(inner, y1), V(inner, y0));

    /// <summary>A flat n-gon slab of circumradius <paramref name="radius"/> from <paramref name="y0"/> up to <paramref name="y1"/>, its top edge chamfered by <paramref name="bevel"/>.</summary>
    public static Shape Slab(MaterialSlot slot, int sides, float facing, float radius, float y0, float y1, float bevel = 0f) =>
        Solid(slot, sides, facing, V(0, y0), V(radius, y0), V(radius, y1 - bevel), V(radius - bevel, y1), V(0, y1));

    /// <summary>The outward direction across the ground of face <paramref name="k"/> of an n-gon facing <paramref name="facing"/> degrees.</summary>
    public static Vector3 Normal(int sides, float facing, int k)
    {
        float a = (facing + (360f * k / sides)) * MathF.PI / 180f;
        return new Vector3(MathF.Cos(a), 0, MathF.Sin(a));
    }

    /// <summary>The rotation about Y that turns a shape's +Z toward face <paramref name="k"/>'s outward direction.</summary>
    public static Matrix4x4 ToFace(int sides, float facing, int k)
    {
        Vector3 n = Normal(sides, facing, k);
        return Matrix4x4.CreateRotationY(MathF.Atan2(n.X, n.Z));
    }
}
