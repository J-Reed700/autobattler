using System.Numerics;
using PixelForge.Sdf;
using static Kit;

/// <summary>
/// Curved crescent moon-blade geometry in the X/Y plane: sharp swept horns with a smooth concave inner
/// edge, used for spine fins and whip-tail crescent blades.
/// </summary>
public static class CrescentBlade
{
    /// <summary>
    /// A swept crescent blade-fin rooted at the origin along +Y up to <paramref name="height"/> and curving
    /// sharply back toward -X by <paramref name="sweep"/>, extruded <paramref name="depth"/> thick along Z.
    /// </summary>
    public static Shape Fin(MaterialSlot slot, float height, float sweep, float depth)
    {
        Vector2[] outline =
        [
            V(-sweep * 0.08f, 0f),
            V(sweep * 0.26f, 0f),
            V(sweep * 0.18f, height * 0.32f),
            V(-sweep * 0.14f, height * 0.68f),
            V(-sweep, height),
            V(-sweep * 0.48f, height * 0.56f),
            V(-sweep * 0.22f, height * 0.25f),
        ];
        return Slab(slot, depth, MathF.Min(0.005f, depth * 0.25f), outline);
    }

    /// <summary>
    /// A balanced crescent moon-blade centred around the origin in X/Y with horns pointing along +X, for a
    /// whip tail tip or curved weapon head.
    /// </summary>
    public static Shape Moon(MaterialSlot slot, float radius, float thickness, float depth)
    {
        const int steps = 10;
        var pts = new List<Vector2>();
        for (int i = 0; i <= steps; i++)
        {
            float a = (-115f + (230f * i / steps)) * MathF.PI / 180f;
            pts.Add(V(radius * MathF.Cos(a), radius * MathF.Sin(a)));
        }
        float innerR = radius * (1f - thickness);
        float shift = radius * thickness * 0.85f;
        for (int i = steps - 1; i >= 1; i--)
        {
            float a = (-115f + (230f * i / steps)) * MathF.PI / 180f;
            pts.Add(V((innerR * MathF.Cos(a)) + shift, innerR * MathF.Sin(a)));
        }
        return Slab(slot, depth, MathF.Min(0.004f, depth * 0.25f), [.. pts]);
    }
}
