using System.Numerics;
using PixelForge.Sdf;

/// <summary>
/// A long ribbon of cloth streaming from a point on a bone through a smooth curve drawn in the unit's stance: a plain band
/// of even width that twists as it goes, so its faces and edges turn to the light in turn, ending in a swallowtail notch.
/// An even band with a notched tail reads as cloth; one that narrows to a point reads as a tentacle. A dark seam or trim
/// along its edges reads as a stray line at board size, but a glowing <see cref="Hem"/> reads as the ribbon's own light. The curve is drawn in the stance, so a ribbon can whip round the body
/// however the pose needs; keep it clear of the body, where it would only hide the figure.
/// </summary>
public sealed record Ribbon : IPart
{
    private const int Samples = 28;

    public string Bone { get; init; } = "hand.L";

    /// <summary>Where the ribbon leaves the bone, in the bone's bind space; by default the bone's tail (a hand's knuckles).</summary>
    public Vector3? Root { get; init; }

    /// <summary>The curve's later points, as offsets from the root in the unit's stance; the ribbon passes through each.</summary>
    public IReadOnlyList<Vector3> Path { get; init; } = [];

    public float Width { get; init; } = 0.15f;

    /// <summary>How deep the swallowtail notch cuts into the tail, as a share of the ribbon's length.</summary>
    public float Notch { get; init; } = 0.1f;

    /// <summary>The way the band's width first runs, in the unit's stance; it is squared up across the curve.</summary>
    public Vector3 Across { get; init; } = Vector3.UnitY;

    /// <summary>Degrees the band turns about the curve from root to tail.</summary>
    public float Twist { get; init; } = 180f;

    public MaterialSlot Cloth { get; init; } = MaterialSlot.Cloth;

    /// <summary>A thin hem along both long edges, or none: give it a glowing material.</summary>
    public MaterialSlot? Hem { get; init; }

    public void Attach(UnitBuild u)
    {
        Matrix4x4 place = LimbFrame.FromStance(u, Bone);
        Matrix4x4.Invert(place, out Matrix4x4 posed);
        Vector3 root = Vector3.Transform(Root ?? u.Rig.Tail[u.Rig[Bone]], posed);
        Vector3[] curve = Curve([root, .. Path.Select(p => root + p)]);
        var (lead, trail) = Edges(curve);
        int apex = (int)MathF.Round((curve.Length - 1) * (1f - Notch));
        u.Rigid(Bone, Drape.Sheet(Cloth, [.. curve.Select((c, k) => new[] { lead[k], k > apex ? curve[apex] : c, trail[k] })]), place);
        if (Hem is { } hem) foreach (Vector3[] edge in new[] { lead, trail }) u.Rigid(Bone, Kit.Tube(hem, edge, Width * 0.07f, 5), place);
    }

    /// <summary>The band's two edges along <paramref name="curve"/>: its width squared up across the curve and turning.</summary>
    private (Vector3[] Lead, Vector3[] Trail) Edges(Vector3[] curve)
    {
        var lead = new Vector3[curve.Length];
        var trail = new Vector3[curve.Length];
        Vector3 across = Across;
        for (int k = 0; k < curve.Length; k++)
        {
            Vector3 along = Vector3.Normalize(curve[Math.Min(k + 1, curve.Length - 1)] - curve[Math.Max(k - 1, 0)]);
            across = Vector3.Normalize(across - (Vector3.Dot(across, along) * along));
            float angle = Twist * k / (curve.Length - 1f) * MathF.PI / 180f, half = Width / 2f;
            Vector3 turned = Vector3.Transform(across, Quaternion.CreateFromAxisAngle(along, angle));
            lead[k] = curve[k] + (turned * half);
            trail[k] = curve[k] - (turned * half);
        }
        return (lead, trail);
    }

    /// <summary>A smooth curve through <paramref name="points"/> (a Catmull-Rom spline), sampled evenly by segment.</summary>
    private static Vector3[] Curve(Vector3[] points)
    {
        int segments = points.Length - 1, per = Math.Max(2, Samples / segments);
        var curve = new List<Vector3>();
        for (int s = 0; s < segments; s++)
        {
            Vector3 p0 = points[Math.Max(s - 1, 0)], p1 = points[s], p2 = points[s + 1], p3 = points[Math.Min(s + 2, segments)];
            for (int k = 0; k < per; k++) curve.Add(CatmullRom(p0, p1, p2, p3, k / (float)per));
        }
        curve.Add(points[^1]);
        return [.. curve];
    }

    /// <summary>The point <paramref name="t"/> of the way from <paramref name="b"/> to <paramref name="c"/> on a Catmull-Rom spline.</summary>
    private static Vector3 CatmullRom(Vector3 a, Vector3 b, Vector3 c, Vector3 d, float t) =>
        0.5f * ((2f * b) + ((c - a) * t) + (((2f * a) - (5f * b) + (4f * c) - d) * t * t) + (((3f * b) - a - (3f * c) + d) * t * t * t));
}
