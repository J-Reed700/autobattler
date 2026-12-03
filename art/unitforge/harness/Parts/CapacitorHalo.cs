using System.Numerics;
using PixelForge.Sdf;
using static Kit;

/// <summary>
/// A broken ring of glowing capacitor spheres floating in two open arcs above a storm crown in the viewer's plane:
/// each sphere glows with an energy shell ringed by a brass band, strung on twin broken energy arcs.
/// </summary>
public sealed record CapacitorHalo : IPart
{
    public string Bone { get; init; } = "head";

    public int Count { get; init; } = 6;

    public float Radius { get; init; } = 0.53f;

    public float Span { get; init; } = 92f;

    public float Sphere { get; init; } = 0.05f;

    public MaterialSlot Core { get; init; } = MaterialSlot.Energy;

    public MaterialSlot Ring { get; init; } = MaterialSlot.Trim;

    public void Attach(UnitBuild u)
    {
        Matrix4x4 frame = ViewerFrame.On(u, Bone, new Vector3(0f, 1.82f, 0f), behind: 0.02f);
        int half = Count / 2;
        foreach (float side in new[] { -1f, 1f })
        {
            var pts = new Vector3[half];
            for (int i = 0; i < half; i++)
            {
                float t = 0.22f + (0.78f * i / Math.Max(1, half - 1));
                float a = side * (Span * 0.5f) * t * MathF.PI / 180f;
                pts[i] = new Vector3(-Radius * MathF.Sin(a), Radius * MathF.Cos(a), 0f);
                Matrix4x4 at = At(pts[i]) * frame;
                u.Rigid(Bone, Ball(Core, Sphere, 10), at);
                u.Rigid(Bone, Cyl(Ring, Sphere * 1.12f, Sphere * 0.48f, 12, 0.005f), at);
            }
            if (pts.Length > 1) u.Rigid(Bone, Tube(Core, pts, 0.016f, 6), frame);
        }
    }
}
