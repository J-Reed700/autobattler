using System.Numerics;
using PixelForge.Sdf;
using static Kit;

/// <summary>
/// A heavy hooked bone scythe gripped in <see cref="Hand"/> along <see cref="Aim"/>: a gnarled bone shaft topped
/// by a heavy bolster socket and a wide curved reaping blade sweeping outward and hooking downward to a tapered
/// tip, with a ferrule cap at the bottom, an optional dorsal spur for an elite rank, and a bioluminescent spore
/// edge/pod for a champion.
/// </summary>
public sealed record HookScythe : IPart
{
    public string Hand { get; init; } = "hand.R";

    /// <summary>Direction of the haft from pommel toward upper tip in the unit's stance.</summary>
    public Vector3 Aim { get; init; } = new(-0.16f, 0.96f, 0.2f);

    /// <summary>Direction the hooked blade sweeps from the haft, in the unit's stance.</summary>
    public Vector3 Swing { get; init; } = new(-1f, 0f, 0.15f);

    /// <summary>Shaft length below the fist to the bottom ferrule, and above the fist to the blade bolster.</summary>
    public float Below { get; init; } = 0.56f;

    public float Above { get; init; } = 0.76f;

    /// <summary>Drop length and outward sweep width of the hooked blade.</summary>
    public Vector2 Blade { get; init; } = new(0.54f, 0.36f);

    public MaterialSlot Bone { get; init; } = MaterialSlot.Bone;

    public MaterialSlot Bindings { get; init; } = MaterialSlot.Armor;

    public MaterialSlot? Glow { get; init; }

    /// <summary>Adds a dorsal bone spur opposite the top blade socket (elite upgrade).</summary>
    public bool Barbed { get; init; }

    /// <summary>
    /// Adds a glowing blight edge and spore bolster node along the top scythe blade (champion upgrade).
    /// </summary>
    public bool Blighted { get; init; }

    public void Attach(UnitBuild u)
    {
        Matrix4x4 fist = Hands.Grip(u, Hand, Aim);
        float[] ys = [-Below, -0.07f, -0.05f, 0.05f, 0.07f, Above];
        float[] rs = [0.024f, 0.027f, 0.015f, 0.015f, 0.028f, 0.032f];
        u.Rigid(Hand, Tube(Bone, [.. ys.Select(y => new Vector3(0, y, 0))], rs, 8), fist);
        u.Rigid(Hand, Ball(Bindings, 0.029f, 0.040f, 0.029f, 8, 5), At(0, -Below, 0) * fist);
        Vector3 reach = Vector3.Normalize(LimbFrame.InFrame(u, Hand, fist, Swing) with { Y = 0 });
        Vector3 side = Vector3.Cross(reach, Vector3.UnitY);
        Matrix4x4 plane = new Matrix4x4(reach.X, reach.Y, reach.Z, 0, 0, 1, 0, 0, side.X, side.Y, side.Z, 0, 0, 0, 0,
            1) * fist;
        Matrix4x4 socket = At(0, Above, 0) * plane;
        u.Rigid(Hand, Ball(Bindings, 0.048f, 0.058f, 0.046f, 10, 6), socket);
        ScytheBlade(u, socket);
    }

    /// <summary>The curved bone scythe blade sweeping outward from the top socket and hooking downward.</summary>
    private void ScytheBlade(UnitBuild u, Matrix4x4 socket)
    {
        float len = Blade.X, sweep = Blade.Y;
        Vector2[] outline =
        [
            V(-0.02f, 0.035f), V(sweep * 0.30f, 0.07f), V(sweep * 0.68f, 0.02f),
            V(sweep * 0.98f, -len * 0.16f), V(sweep * 1.04f, -len * 0.44f), V(sweep * 0.86f, -len * 0.74f),
            V(sweep * 0.42f, -len * 0.96f), V(sweep * 0.64f, -len * 0.66f), V(sweep * 0.72f, -len * 0.40f),
            V(sweep * 0.54f, -len * 0.16f), V(sweep * 0.24f, -0.04f), V(0.02f, -0.035f),
        ];
        u.Rigid(Hand, Slab(Bone, 0.026f, 0.008f, outline), socket);
        if (Barbed)
        {
            Vector2[] barb = [V(-0.01f, 0.03f), V(-0.17f, 0.09f), V(-0.07f, -0.02f), V(0.01f, -0.03f)];
            u.Rigid(Hand, Slab(Bone, 0.022f, 0.006f, barb), socket);
        }
        if (!Blighted || Glow is not { } glow) return;
        Vector3[] edge =
        [
            new(sweep * 0.25f, -0.04f, 0), new(sweep * 0.54f, -len * 0.16f, 0),
            new(sweep * 0.72f, -len * 0.40f, 0), new(sweep * 0.64f, -len * 0.66f, 0),
            new(sweep * 0.44f, -len * 0.92f, 0),
        ];
        u.Rigid(Hand, Tube(glow, edge, 0.015f, 5, 0.55f, Vector3.UnitZ), socket);
        u.Rigid(Hand, Ball(glow, 0.040f, 10), At(0.03f, 0.005f, 0.038f) * socket);
    }
}
