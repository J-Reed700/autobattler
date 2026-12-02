using System.Numerics;
using PixelForge.Sdf;
using static Kit;

/// <summary>
/// A heavy hooked bone scythe gripped in <see cref="Hand"/> along <see cref="Aim"/>: a gnarled bone shaft extending
/// low toward the ground with a wide curved reaping blade hooking forward-left from its lower end (or top), with
/// optional dorsal spurs for an elite rank and a bioluminescent spore edge/pod for a champion.
/// </summary>
public sealed record HookScythe : IPart
{
    public string Hand { get; init; } = "hand.R";

    /// <summary>Direction of the haft from pommel toward upper tip in the unit's stance.</summary>
    public Vector3 Aim { get; init; } = new(-0.16f, 0.96f, 0.2f);

    /// <summary>Direction the hooked blade sweeps from the haft, in the unit's stance.</summary>
    public Vector3 Swing { get; init; } = new(-1f, 0f, 0.15f);

    /// <summary>Shaft length below the fist to the blade bolster, and above the fist.</summary>
    public float Below { get; init; } = 0.72f;

    public float Above { get; init; } = 0.65f;

    /// <summary>Length and sweep width of the hooked blade.</summary>
    public Vector2 Blade { get; init; } = new(0.56f, 0.34f);

    public MaterialSlot Bone { get; init; } = MaterialSlot.Bone;

    public MaterialSlot Bindings { get; init; } = MaterialSlot.Armor;

    public MaterialSlot? Glow { get; init; }

    /// <summary>Adds a dorsal bone spur and heavier collar (elite upgrade).</summary>
    public bool Barbed { get; init; }

    /// <summary>Adds a glowing blight edge and spore bolster node (champion upgrade).</summary>
    public bool Blighted { get; init; }

    public void Attach(UnitBuild u)
    {
        Matrix4x4 fist = Hands.Grip(u, Hand, Aim);
        float[] ys = [-Below, -0.07f, -0.05f, 0.05f, 0.07f, Above];
        float[] rs = [0.028f, 0.028f, 0.015f, 0.015f, 0.028f, 0.028f];
        u.Rigid(Hand, Tube(Bone, [.. ys.Select(y => new Vector3(0, y, 0))], rs, 8), fist);
        u.Rigid(Hand, Ball(Bindings, 0.032f, 0.042f, 0.032f, 8, 5), At(0, Above, 0) * fist);
        Vector3 reach = Vector3.Normalize(LimbFrame.InFrame(u, Hand, fist, Swing) with { Y = 0 });
        Vector3 side = Vector3.Cross(reach, Vector3.UnitY);
        Matrix4x4 plane = new Matrix4x4(reach.X, reach.Y, reach.Z, 0, 0, 1, 0, 0, side.X, side.Y, side.Z, 0, 0, 0, 0,
            1) * fist;
        Matrix4x4 socket = At(0, -Below, 0) * plane;
        u.Rigid(Hand, Ball(Bindings, 0.044f, 0.056f, 0.042f, 10, 6), socket);
        ScytheBlade(u, socket);
    }

    /// <summary>The curved bone scythe blade sweeping out and hooking back at its tip.</summary>
    private void ScytheBlade(UnitBuild u, Matrix4x4 socket)
    {
        float len = Blade.X, sweep = Blade.Y;
        Vector2[] outline =
        [
            V(-0.04f, -0.04f), V(sweep * 0.28f, -0.06f), V(sweep * 0.72f, len * 0.05f),
            V(sweep, len * 0.34f), V(sweep * 0.88f, len * 0.66f), V(sweep * 0.48f, len * 0.88f),
            V(sweep * 0.14f, len * 0.76f), V(sweep * 0.56f, len * 0.56f), V(sweep * 0.66f, len * 0.34f),
            V(sweep * 0.42f, len * 0.12f), V(0.02f, 0.06f),
        ];
        u.Rigid(Hand, Slab(Bone, 0.026f, 0.008f, outline), socket);
        if (Barbed)
        {
            Vector2[] barb = [V(-0.02f, 0.04f), V(-0.15f, -0.04f), V(-0.11f, -0.14f), V(0.02f, -0.04f)];
            u.Rigid(Hand, Slab(Bone, 0.022f, 0.006f, barb), socket);
        }
        if (!Blighted || Glow is not { } glow) return;
        Vector3[] edge =
        [
            new(sweep * 0.3f, -0.05f, 0), new(sweep * 0.74f, len * 0.05f, 0),
            new(sweep, len * 0.34f, 0), new(sweep * 0.88f, len * 0.66f, 0),
            new(sweep * 0.5f, len * 0.86f, 0),
        ];
        u.Rigid(Hand, Tube(glow, edge, 0.015f, 5, 0.55f, Vector3.UnitZ), socket);
        u.Rigid(Hand, Ball(glow, 0.042f, 10), At(0.02f, 0.02f, 0.015f) * socket);
    }
}
