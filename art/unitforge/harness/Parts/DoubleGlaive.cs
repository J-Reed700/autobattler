using System.Numerics;
using PixelForge.Sdf;
using static Kit;

/// <summary>
/// A double-ended clockwork glaive gripped in <see cref="Hand"/> along <see cref="Aim"/>: a gunmetal shaft thinned
/// inside the fist and flared beyond it, shod at both ends with gilt gear collars and symmetrical clock-hand glaive
/// blades turned flat toward <see cref="Swing"/>. The hand grips it (<see cref="Hands.Grip"/>).
/// </summary>
public sealed record DoubleGlaive : IPart
{
    private const float HaftRadius = 0.016f;

    public string Hand { get; init; } = "hand.R";

    /// <summary>The way the shaft runs from lower blade to upper blade, in the unit's stance.</summary>
    public Vector3 Aim { get; init; } = new(-0.55f, 0.8f, 0.15f);

    /// <summary>The edge/flat plane direction in the unit's stance.</summary>
    public Vector3 Swing { get; init; } = new(-1f, 0f, 0.3f);

    /// <summary>Shaft reach above and below the fist before the blades begin.</summary>
    public float Above { get; init; } = 0.48f;

    public float Below { get; init; } = 0.44f;

    /// <summary>Length and width of each clock-hand glaive blade.</summary>
    public Vector2 BladeSize { get; init; } = new(0.32f, 0.09f);

    public MaterialSlot Shaft { get; init; } = MaterialSlot.Gunmetal;

    public MaterialSlot Fittings { get; init; } = MaterialSlot.Trim;

    public MaterialSlot Blade { get; init; } = MaterialSlot.Plate;

    /// <summary>Glowing core inlay down each blade, or null for bare metal.</summary>
    public MaterialSlot? Glow { get; init; } = MaterialSlot.Energy;

    public void Attach(UnitBuild u)
    {
        Matrix4x4 fist = Hands.Grip(u, Hand, Aim);
        Vector3[] pts = [new(0, -Below, 0), new(0, -0.07f, 0), new(0, -0.055f, 0), new(0, 0.055f, 0), new(0, 0.07f, 0),
            new(0, Above, 0)];
        float[] radii = [0.022f, 0.022f, HaftRadius, HaftRadius, 0.022f, 0.022f];
        u.Rigid(Hand, Tube(Shaft, pts, radii, 8), fist);
        Vector3 reach = Vector3.Normalize(LimbFrame.InFrame(u, Hand, fist, Swing) with { Y = 0 });
        Vector3 side = Vector3.Cross(reach, Vector3.UnitY);
        Matrix4x4 plane = new Matrix4x4(reach.X, reach.Y, reach.Z, 0, 0, 1, 0, 0, side.X, side.Y, side.Z, 0, 0, 0, 0,
            1) * fist;
        EndBlade(u, At(0f, Above, 0f) * plane);
        EndBlade(u, Rot(0f, 0f, 180f) * At(0f, -Below, 0f) * plane);
    }

    /// <summary>One end's gilt gear collar and clock-hand glaive blade along local +Y.</summary>
    private void EndBlade(UnitBuild u, Matrix4x4 place)
    {
        u.Rigid(Hand, Cyl(Fittings, 0.036f, 0.04f, 10), place);
        float len = BladeSize.X, w = BladeSize.Y * 0.5f;
        Vector2[] blade =
        [
            V(-w * 0.45f, 0.02f), V(w * 0.45f, 0.02f), V(w * 0.4f, len * 0.52f),
            V(w, len * 0.72f), V(0f, len), V(-w, len * 0.72f), V(-w * 0.4f, len * 0.52f),
        ];
        u.Rigid(Hand, Slab(Blade, 0.02f, 0.006f, blade), place);
        if (Glow is { } glow)
        {
            u.Rigid(Hand, Clockwork.Needle(glow, len * 0.72f, w * 0.56f, 0.026f),
                At(0f, len * 0.14f, 0f) * place);
        }
    }
}
