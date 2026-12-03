using System.Numerics;
using PixelForge.Sdf;
using static Kit;

/// <summary>
/// A radiant semicircle of extruded sun-ray blades fanning behind the shoulders and head, mounted in
/// <see cref="ViewerFrame"/> so the fan stays centred and symmetric on screen regardless of torso twist. A curved yoke
/// connects all rays cleanly behind the shoulders so none floats free, leaving clear sky inside the arc for a crown.
/// </summary>
public sealed record RayCrest : IPart
{
    public string Bone { get; init; } = "spine.003";

    /// <summary>Centre of the semicircle in the bone's bind space (XY); Z is taken behind the shoulders.</summary>
    public Vector3 Centre { get; init; } = new(0, 1.54f, -0.24f);

    /// <summary>Number of ray blades fanned across the semicircle.</summary>
    public int Count { get; init; } = 7;

    /// <summary>Inner radius of the connecting yoke arc.</summary>
    public float Inner { get; init; } = 0.38f;

    /// <summary>Reach of the longer alternating rays from <see cref="Centre"/>.</summary>
    public float Long { get; init; } = 0.74f;

    /// <summary>Reach of the shorter alternating rays from <see cref="Centre"/>.</summary>
    public float Short { get; init; } = 0.6f;

    /// <summary>The ray blade metal.</summary>
    public MaterialSlot Gold { get; init; } = MaterialSlot.Gold;

    /// <summary>Glowing core rib inlaid along each ray blade.</summary>
    public MaterialSlot Glow { get; init; } = MaterialSlot.Energy;

    /// <summary>Total angular span of the semicircle in degrees (centred on 12 o'clock).</summary>
    public float Span { get; init; } = 160f;

    /// <summary>Omits the 12-o'clock ray so a champion crown occupies the top centre cleanly.</summary>
    public bool SkipCentre { get; init; }

    public void Attach(UnitBuild u)
    {
        Matrix4x4 frame = ViewerFrame.On(u, Bone, Centre with { Z = 0 }, -Centre.Z);
        AttachYoke(u, frame);
        for (int k = 0; k < Count; k++)
        {
            if (SkipCentre && Count % 2 == 1 && k == Count / 2) continue;
            float t = Count > 1 ? (2f * k / (Count - 1)) - 1f : 0f;
            float angle = t * (Span * 0.5f) * MathF.PI / 180f;
            float reach = k % 2 == 0 ? Long : Short;
            float root = Inner - 0.02f, len = reach - root;
            Shape blade = Slab(Gold, 0.022f, 0.005f, V(-0.048f, 0), V(0.048f, 0), V(0.03f, len * 0.58f), V(0, len),
                V(-0.03f, len * 0.58f));
            Shape edge = Slab(Glow, 0.03f, 0.004f, V(-0.016f, 0.05f), V(0.016f, 0.05f), V(0.012f, len * 0.42f), V(0,
                len * 0.56f), V(-0.012f, len * 0.42f));
            Matrix4x4 place = Matrix4x4.CreateRotationZ(-angle) * At(root * MathF.Sin(angle), root * MathF.Cos(angle),
                0) * frame;
            u.Rigid(Bone, blade, place);
            u.Rigid(Bone, edge, place);
        }
    }

    private void AttachYoke(UnitBuild u, Matrix4x4 frame)
    {
        float half = Span * 0.54f * MathF.PI / 180f;
        var arc = new List<Vector2>();
        for (int k = 0; k <= 16; k++)
        {
            float a = -half + (2f * half * k / 16f);
            arc.Add(V(Inner * MathF.Sin(a), Inner * MathF.Cos(a)));
        }
        for (int k = 16; k >= 0; k--)
        {
            float a = -half + (2f * half * k / 16f);
            arc.Add(V((Inner - 0.055f) * MathF.Sin(a), (Inner - 0.055f) * MathF.Cos(a)));
        }
        u.Rigid(Bone, Slab(Gold, 0.022f, 0.005f, [.. arc]), frame);
        foreach (float s in new[] { -1f, 1f })
        {
            Vector2[] strut = [V(s * 0.1f, -0.14f), V(s * 0.2f, -0.14f), V(s * (Inner - 0.02f), 0.08f),
                V(s * (Inner - 0.1f), 0.1f)];
            u.Rigid(Bone, Slab(Gold, 0.024f, 0.005f, strut), frame);
        }
    }
}
