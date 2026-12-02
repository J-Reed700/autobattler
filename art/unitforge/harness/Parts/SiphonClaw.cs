using System.Numerics;
using PixelForge.Sdf;
using static Kit;

/// <summary>
/// A handheld three-pronged siphon staff/emitter gripped in <see cref="Hand"/> along <see cref="Aim"/>: a distinct
/// haft extending both below and above the closed fist to a brass-ringed emitter collar, glowing core, and three
/// curved prongs, with an optional ribbed hose feeding the lower shaft coupling from a back tank outlet.
/// </summary>
public sealed record SiphonClaw : IPart
{
    public string Hand { get; init; } = "hand.R";

    /// <summary>Direction the held siphon staff points in the unit's stance.</summary>
    public Vector3 Aim { get; init; } = new(-0.28f, 0.94f, 0.18f);

    public float Roll { get; init; }

    public Vector3? Facing { get; init; } = new(0.25f, 0f, 1f);

    /// <summary>Shaft length extending below the fist centre to the hose coupling.</summary>
    public float ShaftBelow { get; init; } = 0.36f;

    /// <summary>Shaft length extending above the fist centre to the emitter collar.</summary>
    public float ShaftAbove { get; init; } = 0.22f;

    /// <summary>Length of the hooked prongs past the collar.</summary>
    public float ProngLength { get; init; } = 0.22f;

    /// <summary>Overall scale of the claw head and prongs.</summary>
    public float Size { get; init; } = 1f;

    public MaterialSlot Haft { get; init; } = MaterialSlot.Wood;

    public MaterialSlot Collar { get; init; } = MaterialSlot.Gunmetal;

    public MaterialSlot Prongs { get; init; } = MaterialSlot.Trim;

    public MaterialSlot Core { get; init; } = MaterialSlot.Energy;

    /// <summary>
    /// Tank outlet position in the stance; when set, draws a ribbed hose from it to the lower coupling.
    /// </summary>
    public Vector3? Feed { get; init; }

    public MaterialSlot Hose { get; init; } = MaterialSlot.Gunmetal;

    public void Attach(UnitBuild u)
    {
        Matrix4x4 grip = Hands.Grip(u, Hand, Aim, Roll);
        if (Facing is { } facing) grip = StanceSpace.TurnedToward(u, Hand, grip, facing);
        float[] ys = [-ShaftBelow, -0.055f, -0.045f, 0.045f, 0.055f, ShaftAbove];
        float[] rs = [0.022f, 0.022f, 0.015f, 0.015f, 0.022f, 0.022f];
        u.Rigid(Hand, Tube(Haft, [.. ys.Select(y => new Vector3(0f, y, 0f))], rs, 8), grip);
        u.Rigid(Hand, Cyl(Collar, 0.032f, 0.045f, 10, 0.006f), At(0f, -ShaftBelow, 0f) * grip);
        u.Rigid(Hand, Cyl(Prongs, 0.035f, 0.024f, 10, 0.005f), At(0f, -ShaftBelow + 0.03f, 0f) * grip);
        Matrix4x4 head = Matrix4x4.CreateScale(Size, new Vector3(0f, ShaftAbove, 0f)) * grip;
        u.Rigid(Hand, Cyl(Collar, 0.04f, 0.055f, 10, 0.006f), At(0f, ShaftAbove, 0f) * head);
        u.Rigid(Hand, Cyl(Prongs, 0.052f, 0.034f, 12, 0.006f), At(0f, ShaftAbove + 0.042f, 0f) * head);
        u.Rigid(Hand, Ball(Core, 0.04f, 0.048f, 0.04f, 10, 6), At(0f, ShaftAbove + 0.086f, 0f) * head);
        AttachProngs(u, head);
        if (Feed is { } feed) AttachHose(u, feed, grip);
    }

    private void AttachProngs(UnitBuild u, Matrix4x4 head)
    {
        float len = ProngLength, baseY = ShaftAbove + 0.042f;
        for (int k = 0; k < 3; k++)
        {
            float a = (60f + (k * 120f)) * MathF.PI / 180f;
            Vector3 radial = new(MathF.Cos(a), 0f, MathF.Sin(a));
            Vector3[] path =
            [
                (radial * 0.046f) + new Vector3(0f, baseY, 0f),
                (radial * 0.096f) + new Vector3(0f, baseY + (len * 0.42f), 0f),
                (radial * 0.084f) + new Vector3(0f, baseY + (len * 0.78f), 0f),
                (radial * 0.03f) + new Vector3(0f, baseY + len, 0f),
            ];
            u.Rigid(Hand, Tube(Prongs, path, [0.018f, 0.017f, 0.013f, 0.006f], 6), head);
        }
    }

    private void AttachHose(UnitBuild u, Vector3 feed, Matrix4x4 grip)
    {
        Vector3 butt = StanceSpace.Posed(u, Hand, Vector3.Transform(new Vector3(0f, -ShaftBelow - 0.01f, 0f), grip));
        Vector3 mid1 = Vector3.Lerp(feed, butt, 0.35f) + new Vector3(-0.08f, -0.22f, -0.02f);
        Vector3 mid2 = Vector3.Lerp(feed, butt, 0.7f) + new Vector3(-0.04f, -0.18f, 0.05f);
        Vector3[] posed = SampleCurve(feed, mid1, mid2, butt);
        Vector3[] bind = StanceSpace.Unposed(u, "spine.003", posed);
        u.Rigid("spine.003", Tube(Hose, bind, 0.022f, 8), Id);
        for (int i = 3; i < bind.Length - 2; i += 4)
        {
            Vector3 dir = Vector3.Normalize(bind[i + 1] - bind[i - 1]);
            u.Rigid("spine.003", Tube(Hose, [bind[i] - (dir * 0.02f), bind[i] + (dir * 0.02f)], 0.029f, 8), Id);
        }
    }

    private static Vector3[] SampleCurve(Vector3 p0, Vector3 p1, Vector3 p2, Vector3 p3)
    {
        const int Steps = 16;
        var pts = new Vector3[Steps + 1];
        for (int i = 0; i <= Steps; i++)
        {
            float t = i / (float)Steps, u = 1f - t;
            pts[i] = (u * u * u * p0) + (3f * u * u * t * p1) + (3f * u * t * t * p2) + (t * t * t * p3);
        }
        return pts;
    }
}
