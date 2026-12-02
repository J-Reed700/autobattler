using System.Numerics;
using PixelForge.Sdf;

/// <summary>Ring shapes turned round Y: coil windings, collars and floating rings.</summary>
public static class Torus
{
    /// <summary>A ring of <paramref name="radius"/> (to the middle of its tube) and tube radius <paramref name="tube"/>, lying flat round Y at the origin.</summary>
    public static Shape Of(MaterialSlot slot, float radius, float tube, int segments = 16, int sides = 8)
    {
        Vector2[] circle = [.. Enumerable.Range(0, sides + 1).Select(k => new Vector2(radius + (tube * MathF.Cos(MathF.Tau * k / sides)), tube * MathF.Sin(MathF.Tau * k / sides)))];
        return Shape.Lathe(slot, circle, segments, smoothProfile: true);
    }
}
