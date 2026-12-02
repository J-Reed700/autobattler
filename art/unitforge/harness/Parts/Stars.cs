using System.Numerics;
using PixelForge.Sdf;
using static Kit;

/// <summary>
/// The Forge's four-point star, the faction's mark: four long points on the axes with a narrow waist between them, as a
/// bevelled slab in the X/Y plane facing +Z. For furnace windows, a held star, crown points, shield nails and welded badges.
/// </summary>
public static class Stars
{
    /// <summary>
    /// A star whose points reach <paramref name="radius"/> from its centre, <paramref name="depth"/> thick. The waist, as a
    /// fraction of the radius, sets how slender the points are: 0.3 is the faction's sharp star, 0.45 a stubby one.
    /// </summary>
    public static Shape FourPoint(MaterialSlot slot, float radius, float depth, float waist = 0.3f)
    {
        float w = radius * waist * MathF.Sqrt(0.5f);
        Vector2[] outline = [V(0, radius), V(w, w), V(radius, 0), V(w, -w), V(0, -radius), V(-w, -w), V(-radius, 0), V(-w, w)];
        return Slab(slot, depth, MathF.Min(depth * 0.3f, radius * 0.08f), outline);
    }

    /// <summary>
    /// A star of <paramref name="points"/> points, the first straight up, reaching <paramref name="radius"/>. Every other point
    /// is cut to <paramref name="minor"/> of that (1 keeps them even), and the valleys between points sit at
    /// <paramref name="waist"/> of the radius. An eight-point rose with minor 0.75 is the Forge's spiked star shield.
    /// </summary>
    public static Shape Rose(MaterialSlot slot, int points, float radius, float depth, float minor = 1f, float waist = 0.5f)
    {
        var outline = new Vector2[points * 2];
        for (int k = 0; k < outline.Length; k++)
        {
            float a = (MathF.PI / 2f) - (k * MathF.PI / points);
            float r = k % 2 == 1 ? radius * waist : k % 4 == 2 ? radius * minor : radius;
            outline[k] = V(r * MathF.Cos(a), r * MathF.Sin(a));
        }
        return Slab(slot, depth, MathF.Min(depth * 0.3f, radius * 0.03f), outline);
    }
}
