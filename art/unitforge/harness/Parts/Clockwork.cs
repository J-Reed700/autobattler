using System.Numerics;
using PixelForge.Sdf;
using static Kit;

/// <summary>
/// Shape makers for clockwork motifs, drawn flat in X/Y and extruded along Z like <see cref="Kit.Slab"/>: toothed gears and
/// half-gears, tapering spade hands and plain needles. Parts place them on any seat, so a crest, a pauldron rim and a dial share one drawing.
/// </summary>
public static class Clockwork
{
    /// <summary>
    /// A toothed wheel of <paramref name="teeth"/> square teeth round <paramref name="radius"/>, the teeth
    /// <paramref name="tooth"/> deep. A <paramref name="span"/> under 360 degrees leaves a toothed fan centred on +Y whose
    /// flat side runs through the centre (a half-gear crest at 180).
    /// </summary>
    public static Shape Gear(MaterialSlot slot, float radius, int teeth, float tooth, float depth, float span = 360f)
    {
        var rim = new List<Vector2>();
        float start = (90f - (span / 2f)) * MathF.PI / 180f, step = span * MathF.PI / 180f / teeth;
        for (int k = 0; k < teeth; k++)
        {
            float a = start + (k * step);
            rim.Add(Polar(radius, a));
            rim.Add(Polar(radius, a + (step * 0.25f)));
            rim.Add(Polar(radius + tooth, a + (step * 0.32f)));
            rim.Add(Polar(radius + tooth, a + (step * 0.68f)));
            rim.Add(Polar(radius, a + (step * 0.75f)));
        }
        if (span < 360f) rim.AddRange([Polar(radius, start + (span * MathF.PI / 180f)), Vector2.Zero]);
        return Slab(slot, depth, MathF.Min(0.004f, depth * 0.3f), [.. rim]);
    }

    /// <summary>A clock hand along +Y from the hub at the origin: a short tail, a waisted shaft and a spade tip.</summary>
    public static Shape Hand(MaterialSlot slot, float length, float width, float depth) =>
        Slab(slot, depth, MathF.Min(0.003f, depth * 0.3f),
            V(0, -length * 0.16f), V(width * 0.5f, -length * 0.06f), V(width * 0.35f, length * 0.55f), V(width, length * 0.74f),
            V(0, length), V(-width, length * 0.74f), V(-width * 0.35f, length * 0.55f), V(-width * 0.5f, -length * 0.06f));

    /// <summary>
    /// A plain needle along +Y from the hub at the origin: a straight shaft to a short point, with no tail and no spade, so
    /// it stays one clean stroke on a small dial where a spade's shoulders read as a cross-guard.
    /// </summary>
    public static Shape Needle(MaterialSlot slot, float length, float width, float depth)
    {
        float w = width / 2f;
        return Slab(slot, depth, MathF.Min(0.003f, depth * 0.3f), V(-w, 0), V(w, 0), V(w, length - w), V(0, length), V(-w, length - w));
    }

    private static Vector2 Polar(float r, float a) => new(r * MathF.Cos(a), r * MathF.Sin(a));
}
