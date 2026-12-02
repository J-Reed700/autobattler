using System.Numerics;
using PixelForge.Sdf;
using static Kit;

/// <summary>
/// A grim executioner's plague scythe gripped in <see cref="Hand"/> along <see cref="Aim"/>: a gnarled dark
/// iron-and-bone haft thinned inside the fist, capped by a bolster venom reservoir and a sweeping curved blade with
/// a glowing toxic-green cutting edge and dripping venom globules hanging from the blade's underside.
/// </summary>
public sealed record PlagueScythe : IPart
{
    public string Hand { get; init; } = "hand.R";

    /// <summary>Direction of the haft from pommel toward upper socket in the unit's stance.</summary>
    public Vector3 Aim { get; init; } = new(-0.18f, 0.96f, 0.16f);

    /// <summary>Direction the scythe blade sweeps from the haft in the unit's stance.</summary>
    public Vector3 Swing { get; init; } = new(-0.96f, 0.05f, 0.25f);

    /// <summary>Shaft length below and above the fist.</summary>
    public float Below { get; init; } = 0.56f;

    public float Above { get; init; } = 0.78f;

    /// <summary>Drop length and outward sweep width of the curved scythe blade.</summary>
    public Vector2 Blade { get; init; } = new(0.56f, 0.42f);

    public MaterialSlot Shaft { get; init; } = MaterialSlot.Gunmetal;

    public MaterialSlot Metal { get; init; } = MaterialSlot.Plate;

    public MaterialSlot Fittings { get; init; } = MaterialSlot.Armor;

    public MaterialSlot Venom { get; init; } = MaterialSlot.Energy;

    /// <summary>Adds a dorsal reaping spike opposite the blade socket (elite upgrade).</summary>
    public bool Barbed { get; init; }

    /// <summary>Adds an enlarged glowing venom cascade and wider edge glow (champion upgrade).</summary>
    public bool Blazing { get; init; }

    public void Attach(UnitBuild u)
    {
        Matrix4x4 fist = Hands.Grip(u, Hand, Aim);
        float[] ys = [-Below, -0.07f, -0.05f, 0.05f, 0.07f, Above];
        float[] rs = [0.024f, 0.026f, 0.015f, 0.015f, 0.027f, 0.032f];
        u.Rigid(Hand, Tube(Shaft, [.. ys.Select(y => new Vector3(0f, y, 0f))], rs, 8), fist);
        u.Rigid(Hand, Ball(Fittings, 0.030f, 0.042f, 0.030f, 8, 5), At(0f, -Below, 0f) * fist);

        Vector3 reach = Vector3.Normalize(LimbFrame.InFrame(u, Hand, fist, Swing) with { Y = 0f });
        Vector3 side = Vector3.Cross(reach, Vector3.UnitY);
        Matrix4x4 plane = new Matrix4x4(reach.X, reach.Y, reach.Z, 0f, 0f, 1f, 0f, 0f, side.X, side.Y, side.Z, 0f,
            0f, 0f, 0f, 1f) * fist;
        Matrix4x4 socket = At(0f, Above, 0f) * plane;

        u.Rigid(Hand, Cyl(Fittings, 0.046f, 0.085f, 10, 0.008f), socket);
        u.Rigid(Hand, Ball(Venom, Blazing ? 0.056f : 0.044f, 10), At(0f, 0.045f, 0.030f) * socket);
        AttachBladeAndDrips(u, socket);
    }

    private void AttachBladeAndDrips(UnitBuild u, Matrix4x4 socket)
    {
        float len = Blade.X, sweep = Blade.Y;
        Vector2[] outline =
        [
            V(-0.02f, 0.042f), V(sweep * 0.34f, 0.080f), V(sweep * 0.72f, 0.025f),
            V(sweep * 1.02f, -len * 0.16f), V(sweep * 1.06f, -len * 0.44f), V(sweep * 0.86f, -len * 0.76f),
            V(sweep * 0.44f, -len * 0.96f), V(sweep * 0.66f, -len * 0.66f), V(sweep * 0.72f, -len * 0.38f),
            V(sweep * 0.52f, -len * 0.15f), V(0.22f * sweep, -0.042f), V(0.02f, -0.038f),
        ];
        u.Rigid(Hand, Slab(Metal, 0.026f, 0.008f, outline), socket);

        if (Barbed)
        {
            Vector2[] barb = [V(-0.01f, 0.036f), V(-0.20f, 0.11f), V(-0.08f, -0.025f), V(0.01f, -0.035f)];
            u.Rigid(Hand, Slab(Fittings, 0.024f, 0.006f, barb), socket);
        }

        Vector3[] edge =
        [
            new(sweep * 0.24f, -0.045f, 0f), new(sweep * 0.52f, -len * 0.15f, 0f),
            new(sweep * 0.72f, -len * 0.38f, 0f), new(sweep * 0.66f, -len * 0.66f, 0f),
            new(sweep * 0.44f, -len * 0.94f, 0f),
        ];
        u.Rigid(Hand, Tube(Venom, edge, Blazing ? 0.022f : 0.017f, 6, 0.6f, Vector3.UnitZ), socket);

        // Chunky dripping toxic-green venom streams/droplets welded cleanly to the blade edge (>= 3px thick).
        AttachDrip(u, socket, new(sweep * 0.48f, -len * 0.16f, 0f), Blazing ? 0.20f : 0.14f, 0.024f);
        AttachDrip(u, socket, new(sweep * 0.70f, -len * 0.42f, 0f), Blazing ? 0.24f : 0.16f, 0.026f);
        if (Blazing)
        {
            AttachDrip(u, socket, new(sweep * 0.58f, -len * 0.72f, 0f), 0.18f, 0.024f);
        }
    }

    private void AttachDrip(UnitBuild u, Matrix4x4 socket, Vector3 root, float drop, float r)
    {
        Vector3 mid = root + new Vector3(0f, -drop * 0.55f, 0f);
        Vector3 tip = root + new Vector3(0f, -drop, 0f);
        u.Rigid(Hand, Tube(Venom, [root, mid, tip], [r, r * 0.85f, r * 1.25f], 7), socket);
        u.Rigid(Hand, Ball(Venom, r * 1.35f, r * 1.55f, r * 1.35f, 8, 6), At(tip) * socket);
    }
}
