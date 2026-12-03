using System.Numerics;
using PixelForge.Sdf;
using static Kit;

/// <summary>
/// A wide collar-mantle of living anemone tentacles rooted behind the shoulders and curling gracefully outward in the
/// picture plane, each tentacle tapering into a bioluminescent tip. Laid out in <see cref="ViewerFrame"/> on the upper
/// chest so the silhouette reads as a balanced radial mantle from the three-quarter camera.
/// </summary>
public sealed record AnemoneMantle : IPart
{
    /// <summary>Each right-side tentacle as (root, ctrl1, ctrl2, tip, scale) in viewer-frame metres.</summary>
    private static (Vector3 Root, Vector3 C1, Vector3 C2, Vector3 Tip, float Scale)[] Arms =>
    [
        (new(0.08f, 0.03f, -0.02f), new(0.16f, 0.14f, -0.04f), new(0.24f, 0.22f, -0.03f), new(0.32f, 0.18f, -0.01f),
            0.92f),
        (new(0.12f, 0.01f, -0.02f), new(0.24f, 0.09f, -0.04f), new(0.34f, 0.12f, -0.02f), new(0.42f, 0.04f, 0.0f),
            1.0f),
        (new(0.14f, -0.02f, -0.02f), new(0.27f, 0.02f, -0.03f), new(0.38f, -0.03f, -0.02f), new(0.44f, -0.12f, 0.0f),
            1.02f),
        (new(0.12f, -0.06f, -0.02f), new(0.23f, -0.09f, -0.04f), new(0.32f, -0.16f, -0.03f), new(0.36f, -0.25f, -0.01f),
            0.92f),
    ];

    public string Bone { get; init; } = "spine.003";

    public MaterialSlot Flesh { get; init; } = MaterialSlot.Trim;

    public MaterialSlot Collar { get; init; } = MaterialSlot.Cloth;

    public MaterialSlot Tip { get; init; } = MaterialSlot.Energy;

    /// <summary>Scales tentacle thickness: above 1 for elite/champion mass.</summary>
    public float Girth { get; init; } = 1f;

    /// <summary>Scales how far the tentacles reach out from the shoulders.</summary>
    public float Reach { get; init; } = 1f;

    public void Attach(UnitBuild u)
    {
        Matrix4x4 frame = ViewerFrame.On(u, Bone, new Vector3(0, 1.44f, -0.13f));
        u.Rigid(Bone, Ball(Collar, 0.2f, 0.1f, 0.1f, 12, 6), At(0, -0.03f, -0.03f) * frame);
        foreach (float side in new[] { -1f, 1f })
        {
            foreach (var (root, c1, c2, tip, scale) in Arms) Tentacle(u, frame, side, root, c1, c2, tip, scale);
        }
    }

    /// <summary>One S-curved anemone tentacle and its glowing tip bulb on <paramref name="side"/>.</summary>
    private void Tentacle(UnitBuild u, Matrix4x4 frame, float side, Vector3 root, Vector3 c1, Vector3 c2, Vector3 tip,
        float scale)
    {
        Vector3 p0 = new(root.X * side, root.Y, root.Z);
        Vector3 p1 = new Vector3(c1.X * side, c1.Y, c1.Z) * Reach;
        Vector3 p2 = new Vector3(c2.X * side, c2.Y, c2.Z) * Reach;
        Vector3 p3 = new Vector3(tip.X * side, tip.Y, tip.Z) * Reach;
        Vector3[] path = new Curve(p0, p1, p2, p3).Path(8);
        float baseR = 0.036f * Girth * scale, tipR = 0.018f * Girth * scale;
        float[] radii = [.. Enumerable.Range(0, path.Length).Select(k => float.Lerp(baseR, tipR,
            k / (path.Length - 1f)))];
        u.Rigid(Bone, Tube(Flesh, path, radii, 7), frame);
        u.Rigid(Bone, Ball(Tip, tipR * 1.2f, 8), At(p3) * frame);
    }
}
