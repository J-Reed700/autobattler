using System.Numerics;
using PixelForge.Sdf;
using static Kit;

/// <summary>
/// A radial fan of clock-hand vanes spread behind the shoulders like a dial, laid out in <see cref="ViewerFrame"/> so
/// the left and right wings land as mirror images on screen. An optional central <see cref="HeadGap"/> parts the upper
/// vanes into twin winged arcs so a helm's crests or a champion crown stand against clear sky.
/// </summary>
public sealed record DialWings : IPart
{
    public string Bone { get; init; } = "spine.003";

    /// <summary>The hub's centre on <see cref="Bone"/> in bind space.</summary>
    public Vector3 Centre { get; init; } = new(0f, 1.38f, 0f);

    /// <summary>How far behind the centre line the fan stands, in metres.</summary>
    public float Behind { get; init; } = 0.16f;

    /// <summary>Total angular span of the fan centred on straight up, in degrees.</summary>
    public float Span { get; init; } = 230f;

    /// <summary>Degrees kept open at twelve o'clock so helm wings and crowns stay clear.</summary>
    public float HeadGap { get; init; } = 68f;

    /// <summary>Number of clock-hand vanes per wing half.</summary>
    public int PerSide { get; init; } = 4;

    /// <summary>Base vane length; upper vanes sweep a little longer than lower ones.</summary>
    public float Length { get; init; } = 0.56f;

    /// <summary>Width of each clock-hand vane at its spade flare.</summary>
    public float Width { get; init; } = 0.068f;

    public MaterialSlot Vane { get; init; } = MaterialSlot.Trim;

    public MaterialSlot Hub { get; init; } = MaterialSlot.Gunmetal;

    /// <summary>Glowing inlay down each vane's face, or null for solid metal.</summary>
    public MaterialSlot? Glow { get; init; } = MaterialSlot.Energy;

    public void Attach(UnitBuild u)
    {
        Matrix4x4 frame = ViewerFrame.On(u, Bone, Centre, Behind);
        u.Rigid(Bone, Clockwork.Gear(Hub, 0.13f, 8, 0.025f, 0.024f), At(0f, 0f, -0.01f) * frame);
        float start = HeadGap / 2f, end = Span / 2f;
        foreach (float side in new[] { 1f, -1f })
        {
            for (int k = 0; k < PerSide; k++)
            {
                float t = PerSide > 1 ? k / (float)(PerSide - 1) : 0.5f;
                float deg = side * float.Lerp(start, end, t);
                float rad = deg * MathF.PI / 180f;
                float len = Length * float.Lerp(1.06f, 0.78f, t);
                Matrix4x4 pose = Matrix4x4.CreateRotationZ(-rad) * At(0f, 0f, 0.008f) * frame;
                u.Rigid(Bone, Clockwork.Hand(Vane, len, Width, 0.022f), pose);
                if (Glow is { } glow)
                {
                    u.Rigid(Bone, Clockwork.Needle(glow, len * 0.54f, Width * 0.48f, 0.014f),
                        At(0f, len * 0.34f, 0.013f) * pose);
                }
            }
        }
    }
}
