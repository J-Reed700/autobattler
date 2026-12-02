/// <summary>
/// The bare skull of a <see cref="HumanHead"/> as level slices from chin to crown, its jaw and cheeks narrowed by
/// <see cref="Jaw"/>. Hair and beards are laid over it as bands: at each height, the stretch of skull they cover, given
/// as two angles round from the middle of the face (0°) past the ear (about 100°) to the back of the head (180°), and how
/// far they stand proud of it there. Each band's front and back edges are solved from the skull itself, so a hairline or
/// the edge of a beard lands where its table says on any jaw, and the mass never sinks into the head it covers.
/// </summary>
public sealed record HumanSkull(float Jaw)
{
    /// <summary>Chin to crown: (height, front edge, back edge, half width), in the head's bind space.</summary>
    private static (float Y, float Front, float Back, float Half)[] Bare =>
    [
        (1.6f, 0.066f, 0.03f, 0.022f), (1.61f, 0.079f, 0.015f, 0.04f), (1.632f, 0.088f, -0.008f, 0.056f),
        (1.662f, 0.088f, -0.032f, 0.064f), (1.697f, 0.083f, -0.055f, 0.068f), (1.733f, 0.075f, -0.071f, 0.068f),
        (1.765f, 0.06f, -0.076f, 0.062f), (1.788f, 0.038f, -0.066f, 0.046f), (1.8f, 0.014f, -0.046f, 0.026f),
        (1.805f, -0.006f, -0.028f, 0.008f),
    ];

    /// <summary>The top of the jaw and cheeks: slices below it are narrowed by <see cref="Jaw"/>.</summary>
    private const float Cheekbone = 1.68f;

    /// <summary>Band heights closer than this to a skull slice stand in for it, so no two rings nearly coincide.</summary>
    private const float Merge = 0.003f;

    /// <summary>The skull's own slices, chin to crown.</summary>
    public (float Y, float Front, float Back, float Half)[] Slices() =>
        Bare.Select(s => (s.Y, s.Front, s.Back, s.Y < Cheekbone ? s.Half * Jaw : s.Half)).ToArray();

    /// <summary>
    /// A mass over the skull from its bands, (height, from°, to°, proud) in any order. It is sampled at every band height
    /// and at every skull slice between them, so it follows the skull exactly. <paramref name="lift"/> reads the skull that
    /// much lower, so a cap of hair thickens over the crown as well as round the sides.
    /// </summary>
    public (float Y, float Front, float Back, float Half)[] Banded((float Y, float From, float To, float Proud)[] bands, float lift = 0f)
    {
        var sorted = bands.OrderBy(b => b.Y).ToArray();
        float lo = sorted[0].Y, hi = sorted[^1].Y;
        var skull = Bare.Select(s => s.Y + lift).Where(y => y > lo && y < hi && sorted.All(b => MathF.Abs(b.Y - y) > Merge));
        return sorted.Select(b => b.Y).Concat(skull).OrderByDescending(y => y).Select(y => Band(y, At(y - lift), Between(sorted, y))).ToArray();
    }

    /// <summary>The skull's edges at a height, along the straight line its mesh draws between slices; clamped at both ends.</summary>
    private (float Front, float Back, float Half) At(float y)
    {
        var s = Slices();
        int k = 0;
        while (k < s.Length - 2 && s[k + 1].Y < y) k++;
        float t = Math.Clamp((y - s[k].Y) / (s[k + 1].Y - s[k].Y), 0f, 1f);
        return (float.Lerp(s[k].Front, s[k + 1].Front, t), float.Lerp(s[k].Back, s[k + 1].Back, t), float.Lerp(s[k].Half, s[k + 1].Half, t));
    }

    /// <summary>The band at a height, interpolated between the two table rows either side of it.</summary>
    private static (float From, float To, float Proud) Between((float Y, float From, float To, float Proud)[] sorted, float y)
    {
        int k = 0;
        while (k < sorted.Length - 2 && sorted[k + 1].Y < y) k++;
        var (a, b) = (sorted[k], sorted[k + 1]);
        float t = Math.Clamp((y - a.Y) / (b.Y - a.Y), 0f, 1f);
        return (float.Lerp(a.From, b.From, t), float.Lerp(a.To, b.To, t), float.Lerp(a.Proud, b.Proud, t));
    }

    /// <summary>
    /// One level slice of a band: an ellipse standing <c>Proud</c> clear of the skull's sides that crosses the skin exactly
    /// at the two angles and passes under it beyond them. A band from 0° covers the face's centre line; one to 180° covers
    /// the back of the head.
    /// </summary>
    private static (float Y, float Front, float Back, float Half) Band(float y, (float Front, float Back, float Half) s, (float From, float To, float Proud) b)
    {
        float half = s.Half + b.Proud;
        float front = s.Front + b.Proud, back = s.Back - b.Proud;
        if (b.From <= 0f && b.To >= 180f) return (y, front, back, half);
        var (za, ka) = Edge(s, half, b.From);
        var (zb, kb) = Edge(s, half, b.To);
        if (b.From <= 0f) return (y, front, front - (2f * (front - zb) / (1f + kb)), half);
        if (b.To >= 180f) return (y, back + (2f * (za - back) / (1f + ka)), back, half);
        float depth = (za - zb) / (ka + kb), centre = za - (ka * depth);
        return (y, centre + depth, centre - depth, half);
    }

    /// <summary>
    /// The skull's surface at an angle round from the front: its depth, and how far that point sits from the band's widest
    /// line as a fraction of the band's half depth.
    /// </summary>
    private static (float Z, float K) Edge((float Front, float Back, float Half) s, float half, float degrees)
    {
        float a = degrees * MathF.PI / 180f, x = s.Half * MathF.Sin(a) / half;
        return (((s.Front + s.Back) * 0.5f) + ((s.Front - s.Back) * 0.5f * MathF.Cos(a)), MathF.Sqrt(MathF.Max(0f, 1f - (x * x))));
    }
}
