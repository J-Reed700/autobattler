using System.Numerics;
using PixelForge.Sdf;
using static Kit;

/// <summary>
/// A gilded clockwork harp-staff gripped in <see cref="Hand"/> along <see cref="Aim"/>: a dark shaft thinned inside
/// the fist and thickened outside it, reaching to the ground and crowned by a harp-shaped frame strung with three
/// glowing light-strings over a dark backing so the strings read crisply at board size.
/// </summary>
public sealed record ChronoHarpStaff : IPart
{
    private const float HaftRadius = 0.016f;
    private const float ShaftRadius = 0.022f;
    private const float FistHalf = 0.05f;

    public string Hand { get; init; } = "hand.L";

    /// <summary>The direction the shaft runs upward from the fist, in the unit's stance.</summary>
    public Vector3 Aim { get; init; } = new(0.12f, 1f, 0.08f);

    /// <summary>The direction the harp head faces toward, in the unit's stance.</summary>
    public Vector3 Face { get; init; } = Vector3.UnitZ;

    /// <summary>Total height of the staff from the ground to the harp head's crown.</summary>
    public float Length { get; init; } = 1.98f;

    /// <summary>Width and height of the harp frame atop the shaft.</summary>
    public Vector2 HeadSize { get; init; } = new(0.36f, 0.46f);

    /// <summary>Thickness of the harp frame bars.</summary>
    public float FrameRadius { get; init; } = 0.02f;

    public MaterialSlot Shaft { get; init; } = MaterialSlot.Gunmetal;

    public MaterialSlot Frame { get; init; } = MaterialSlot.Trim;

    public MaterialSlot Corners { get; init; } = MaterialSlot.Gold;

    public MaterialSlot Light { get; init; } = MaterialSlot.Energy;

    /// <summary>Dark backing inside the harp frame so the glowing strings stay sharp without speckle.</summary>
    public MaterialSlot? Backing { get; init; } = MaterialSlot.Abyss;

    /// <summary>Optional armoured sleeve below the harp head for upgraded ranks.</summary>
    public MaterialSlot? Sleeve { get; init; }

    /// <summary>Adds shaft bands and a toothed gear crest at the harp's top horn.</summary>
    public bool Ornate { get; init; }

    public void Attach(UnitBuild u)
    {
        Vector3 aim = Vector3.Normalize(Aim);
        Matrix4x4 fist = Hands.Grip(u, Hand, aim);
        Matrix4x4.Invert(fist, out Matrix4x4 toFist);
        Vector3 grip = StanceSpace.Posed(u, Hand, fist.Translation);
        Vector3 foot = grip - (aim * (MathF.Max(0f, grip.Y - 0.04f) / MathF.Max(0.1f, aim.Y)));
        float Along(Vector3 stance) => Vector3.Transform(StanceSpace.Unposed(u, Hand, stance), toFist).Y;
        float below = Along(foot), top = Along(foot + (aim * (Length - HeadSize.Y)));
        float[] along = [below, -FistHalf - 0.01f, -FistHalf, FistHalf, FistHalf + 0.01f, top];
        float[] radii = [ShaftRadius, ShaftRadius, HaftRadius, HaftRadius, ShaftRadius, ShaftRadius];
        u.Rigid(Hand, Tube(Shaft, [.. along.Select(y => new Vector3(0, y, 0))], radii, 8), fist);
        u.Rigid(Hand, Cyl(Frame, 0.03f, 0.045f, 8), At(0, below + 0.02f, 0) * fist);
        if (Sleeve is { } sleeve) u.Rigid(Hand, Cyl(sleeve, ShaftRadius + 0.01f, 0.24f, 10), At(0, top - 0.14f,
            0) * fist);
        if (Ornate) u.Rigid(Hand, Cyl(Frame, 0.032f, 0.04f, 10), At(0, (below + top) * 0.45f, 0) * fist);
        HarpHead(u, LimbFrame.Square(u, Hand, Vector3.Transform(new Vector3(0, top, 0), fist), Face, aim));
    }

    /// <summary>
    /// The harp frame, dark backing, corner orbs, and three glowing light-strings at the top of the shaft.
    /// </summary>
    private void HarpHead(UnitBuild u, Matrix4x4 baseFrame)
    {
        u.Rigid(Hand, Cyl(Frame, 0.036f, 0.055f, 10), baseFrame);
        float w = HeadSize.X / 2f, h = HeadSize.Y;
        Matrix4x4 head = At(w * 0.35f, h * 0.5f, 0f) * baseFrame;
        Vector3[] rim =
        [
            new(-w * 0.35f, -h * 0.46f, 0), new(-w * 0.65f, h * 0.45f, 0),
            new(0f, h * 0.38f, 0), new(w * 0.78f, h * 0.52f, 0),
            new(w * 0.68f, -0.04f * h, 0), new(w * 0.35f, -h * 0.38f, 0),
            new(-w * 0.35f, -h * 0.46f, 0),
        ];
        if (Backing is { } back)
        {
            u.Rigid(Hand, Slab(back, 0.014f, 0.004f, [.. rim[..^1].Select(p => V(p.X, p.Y))]),
                At(0f, 0f, -0.012f) * head);
        }
        u.Rigid(Hand, Tube(Frame, rim, FrameRadius, 8), head);
        u.Rigid(Hand, Ball(Corners, FrameRadius * 1.5f, 8), At(rim[1]) * head);
        u.Rigid(Hand, Ball(Corners, FrameRadius * 1.5f, 8), At(rim[3]) * head);
        if (Ornate)
        {
            u.Rigid(Hand, Clockwork.Gear(Corners, FrameRadius * 2.1f, 6, FrameRadius * 0.65f, 0.022f),
                At(rim[3] + new Vector3(0f, 0.01f, -0.01f)) * head);
        }
        Strings(u, head, w, h);
    }

    /// <summary>Three crisp vertical glowing strings spanning the open harp frame.</summary>
    private void Strings(UnitBuild u, Matrix4x4 head, float w, float h)
    {
        for (int k = 0; k < 3; k++)
        {
            float t = k / 2f;
            float x = float.Lerp(-w * 0.32f, w * 0.42f, t);
            float top = h * float.Lerp(0.35f, 0.42f, t);
            float bot = -h * float.Lerp(0.37f, 0.27f, t);
            u.Rigid(Hand, Tube(Light, [new(x, bot, 0.002f), new(x, top, 0.002f)], 0.018f, 6), head);
        }
    }
}
