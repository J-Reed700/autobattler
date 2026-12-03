using System.Numerics;
using PixelForge.Sdf;
using static Kit;

/// <summary>
/// An open mechanical armillary torso for an automaton on the standard rig: a waist hub and rear spinal
/// column rising to a shoulder yoke, framing three nested rings set at crossed angles around a tall faceted
/// glowing chronal core. Hide the spine bones beneath it so open sky shows through the rings around the
/// core.
/// </summary>
public sealed record ArmillaryTorso : IPart
{
    /// <summary>The spine bone that carries the armillary frame.</summary>
    public string Bone { get; init; } = "spine.002";

    /// <summary>Centre of the armillary cage in bind space.</summary>
    public Vector3 Centre { get; init; } = new(0f, 1.24f, 0.01f);

    /// <summary>Outer ring major radius in metres.</summary>
    public float Radius { get; init; } = 0.21f;

    /// <summary>Cross-section tube radius of the outer ring.</summary>
    public float RingTube { get; init; } = 0.022f;

    /// <summary>Tall half-height and width of the central faceted chronal core.</summary>
    public Vector2 CoreSize { get; init; } = new(0.052f, 0.115f);

    /// <summary>Adds four cardinal gear lugs around the outer ring when true.</summary>
    public bool Lugs { get; init; }

    /// <summary>The brass armillary rings and collar fittings.</summary>
    public MaterialSlot Ring { get; init; } = MaterialSlot.Trim;

    /// <summary>The darker inner ring and rear structural spine.</summary>
    public MaterialSlot Frame { get; init; } = MaterialSlot.Gunmetal;

    /// <summary>The glowing central chronal core.</summary>
    public MaterialSlot Core { get; init; } = MaterialSlot.Energy;

    public void Attach(UnitBuild u)
    {
        Matrix4x4 view = ViewerFrame.On(u, Bone, Centre, 0f);
        SpineAndYoke(u, view);
        Rings(u, view);
        CoreSpindle(u, view);
    }

    private void SpineAndYoke(UnitBuild u, Matrix4x4 view)
    {
        float yTop = Radius + 0.015f, yBot = -Radius - 0.01f;
        Vector3[] spine =
        [
            new(0f, yBot, -0.04f),
            new(0f, yBot + 0.06f, -0.17f),
            new(0f, 0f, -0.19f),
            new(0f, yTop - 0.06f, -0.17f),
            new(0f, yTop, -0.04f),
        ];
        u.Rigid(Bone, Tube(Frame, spine, [0.036f, 0.042f, 0.046f, 0.042f, 0.036f], 8), view);
        u.Rigid("hips", Cyl(Frame, 0.145f, 0.08f, 14), At(0f, 1.005f, -0.01f));
        u.Rigid("hips", Cyl(Ring, 0.156f, 0.032f, 14), At(0f, 1.038f, -0.01f));
        Vector3 shL = u.Rig.Head[u.Rig["upper_arm.L"]], shR = u.Rig.Head[u.Rig["upper_arm.R"]];
        u.Rigid("spine.003", Tube(Frame, [shR, new(0f, 1.475f, -0.02f), shL], 0.028f, 8), Id);
        u.Rigid("spine.003", Cyl(Ring, 0.115f, 0.042f, 12), At(0f, 1.49f, -0.01f));
        u.Pair("upper_arm.L", Ball(Ring, 0.056f, 10), At(shL));
    }

    private void Rings(UnitBuild u, Matrix4x4 view)
    {
        u.Rigid(Bone, Torus.Of(Ring, Radius, RingTube, 24, 8), Rot(90f, 0f, 0f) * view);
        u.Rigid(Bone, Torus.Of(Frame, Radius * 0.86f, RingTube * 0.86f, 22, 8),
            Rot(90f, 34f, 28f) * view);
        u.Rigid(Bone, Torus.Of(Ring, Radius * 0.78f, RingTube * 0.84f, 20, 8),
            Rot(90f, -34f, -28f) * view);
        if (!Lugs) return;
        foreach (float deg in new[] { 20f, 160f, 215f, 325f })
        {
            float a = deg * MathF.PI / 180f;
            Matrix4x4 lug = Matrix4x4.CreateRotationZ(a)
                * At((Radius + 0.01f) * MathF.Cos(a), (Radius + 0.01f) * MathF.Sin(a), 0f) * view;
            u.Rigid(Bone, Box(Ring, 0.058f, 0.04f, 0.04f, 0.008f), lug);
        }
    }

    private void CoreSpindle(UnitBuild u, Matrix4x4 view)
    {
        float w = CoreSize.X, h = CoreSize.Y;
        u.Rigid(Bone, Ball(Core, w, h, w, 12, 8), At(0f, 0f, 0.02f) * view);
    }
}
