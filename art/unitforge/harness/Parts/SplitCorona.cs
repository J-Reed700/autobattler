using System.Numerics;
using PixelForge.Sdf;
using static Kit;

/// <summary>
/// A giant matte-black <see cref="MaterialSlot.Abyss"/> eclipse disc standing square to the viewer behind the head
/// and shoulders, framed by a vertically split spiky corona (<see cref="SolarRay"/> on the <c>+X</c> side and
/// <see cref="UmbralRay"/> on the <c>-X</c> side) and an optional outer concentric twin-phase crescent halo for
/// champion tiers.
/// </summary>
public sealed record SplitCorona : IPart
{
    /// <summary>Skeleton bone to mount the corona on.</summary>
    public string Bone { get; init; } = "spine.003";

    /// <summary>Centre point in <see cref="Bone"/>'s bind space; Z is used as behind-offset.</summary>
    public Vector3 Centre { get; init; } = new(0f, 1.72f, -0.26f);

    /// <summary>Radius of the matte-black eclipse disc.</summary>
    public float Radius { get; init; } = 0.36f;

    /// <summary>Length of the primary corona spikes beyond the disc rim.</summary>
    public float Long { get; init; } = 0.16f;

    /// <summary>Length of the alternating secondary corona spikes beyond the disc rim.</summary>
    public float Short { get; init; } = 0.10f;

    /// <summary>Total number of spiky rays around the disc (even count splits cleanly down the midline).</summary>
    public int RayCount { get; init; } = 16;

    /// <summary>Whether to add a second richer tier of spiky rays and thicker inner rim (elite/champion).</summary>
    public bool Richer { get; init; }

    /// <summary>Whether to surround the corona with an outer concentric twin-phase crescent halo (champion).</summary>
    public bool OuterHalo { get; init; }

    /// <summary>Material slot for the matte-black eclipse disc.</summary>
    public MaterialSlot Disc { get; init; } = MaterialSlot.Abyss;

    /// <summary>Material slot for the primary solar-half corona rays and inner rim.</summary>
    public MaterialSlot SolarRay { get; init; } = MaterialSlot.Lava;

    /// <summary>Material slot for the primary umbral-half corona rays and inner rim.</summary>
    public MaterialSlot UmbralRay { get; init; } = MaterialSlot.Energy;

    /// <summary>Material slot for secondary solar-half trim rays and outer halo arc.</summary>
    public MaterialSlot SolarTrim { get; init; } = MaterialSlot.Gold;

    /// <summary>Material slot for secondary umbral-half trim rays and outer halo arc.</summary>
    public MaterialSlot UmbralTrim { get; init; } = MaterialSlot.Armor;

    /// <summary>Attaches the matte-black disc, split spiky corona, and optional outer halo.</summary>
    public void Attach(UnitBuild u)
    {
        Matrix4x4 frame = u.Rig.Index.ContainsKey("upper_arm.L") && u.Rig.Index.ContainsKey("upper_arm.R")
            ? Symmetry.ChestFrame(u, Centre.Y, Centre.Z, Bone)
            : ViewerFrame.On(u, Bone, Centre with { Z = 0f }, -Centre.Z);
        u.Rigid(Bone, Slab(Disc, 0.020f, 0.004f, Polygons.Regular(28, Radius)), At(0f, 0f, 0.006f) * frame);
        AttachHalfRim(u, frame, +1f, SolarRay, SolarTrim);
        AttachHalfRim(u, frame, -1f, UmbralRay, UmbralTrim);
        AttachRays(u, frame);
        if (OuterHalo) AttachOuterHalo(u, frame);
    }

    private void AttachHalfRim(UnitBuild u, Matrix4x4 frame, float side, MaterialSlot glow, MaterialSlot trim)
    {
        var ringPts = new List<Vector3>();
        float r = Radius + 0.012f;
        for (int k = 0; k <= 16; k++)
        {
            float a = (-MathF.PI * 0.5f) + (MathF.PI * k / 16f);
            ringPts.Add(new Vector3(side * r * MathF.Cos(a), r * MathF.Sin(a), 0f));
        }
        u.Rigid(Bone, Tube(glow, [.. ringPts], Richer ? 0.024f : 0.018f, 7), frame);
        if (!Richer) return;
        var trimPts = ringPts.Select(p => p with { X = p.X * 1.04f, Y = p.Y * 1.04f, Z = -0.008f }).ToArray();
        u.Rigid(Bone, Tube(trim, trimPts, 0.014f, 6), frame);
    }

    private void AttachRays(UnitBuild u, Matrix4x4 frame)
    {
        float root = Radius + 0.004f;
        int half = Math.Max(1, RayCount / 2);
        for (int k = 0; k < half; k++)
        {
            float a = (-MathF.PI * 0.5f) + (MathF.PI * (k + 0.5f) / half);
            float cx = MathF.Cos(a), sy = MathF.Sin(a);
            float len = k % 2 == 0 ? Long : Short;
            bool trim = Richer && k % 2 == 1;
            Shape solar = Slab(trim ? SolarTrim : SolarRay, 0.016f, 0.003f,
                V(-0.044f, 0f), V(0.044f, 0f), V(0f, len));
            Shape umbral = Slab(trim ? UmbralTrim : UmbralRay, 0.016f, 0.003f,
                V(-0.044f, 0f), V(0.044f, 0f), V(0f, len));
            u.Rigid(Bone, solar.Moved(Matrix4x4.CreateRotationZ(a - (MathF.PI / 2f))
                * At(root * cx, root * sy, 0f)), frame);
            u.Rigid(Bone, umbral.Moved(Matrix4x4.CreateRotationZ((MathF.PI / 2f) - a)
                * At(root * -cx, root * sy, 0f)), frame);
        }
    }

    private void AttachOuterHalo(UnitBuild u, Matrix4x4 frame)
    {
        float rOuter = Radius + Long + 0.045f;
        foreach (float side in new[] { 1f, -1f })
        {
            var arc = new List<Vector3>();
            var radii = new List<float>();
            const int Segs = 18;
            for (int k = 0; k <= Segs; k++)
            {
                float t = (float)k / Segs;
                float a = (-MathF.PI * 0.42f) + (MathF.PI * 0.84f * t);
                arc.Add(new Vector3(side * rOuter * MathF.Cos(a), rOuter * MathF.Sin(a), -0.012f));
                radii.Add(0.010f + (0.026f * MathF.Sin(MathF.PI * t)));
            }
            u.Rigid(Bone, Tube(side > 0f ? SolarTrim : UmbralTrim, [.. arc], [.. radii], 7), frame);
            var glowArc = arc.Select(p => p with { X = p.X * 0.96f, Y = p.Y * 0.96f, Z = -0.006f }).ToArray();
            var glowRadii = radii.Select(r => r * 0.65f).ToArray();
            u.Rigid(Bone, Tube(side > 0f ? SolarRay : UmbralRay, glowArc, glowRadii, 6), frame);
        }
    }
}
