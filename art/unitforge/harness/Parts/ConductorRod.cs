using System.Numerics;
using PixelForge.Sdf;
using static Kit;

/// <summary>
/// A handheld conduit rod or caster baton gripped in <see cref="Hand"/> along <see cref="Aim"/>: a distinct haft
/// extending both below and above the closed fist, wound with brass coil rings below a glowing energy node and
/// optional emitter prongs.
/// </summary>
public sealed record ConductorRod : IPart
{
    public string Hand { get; init; } = "hand.R";

    public Vector3 Aim { get; init; } = Vector3.UnitY;

    public float Roll { get; init; }

    public Vector3? Facing { get; init; }

    /// <summary>Shaft reach below the fist centre to the pommel cap.</summary>
    public float Below { get; init; } = 0.16f;

    /// <summary>Shaft reach above the fist centre to the emitter tip.</summary>
    public float Above { get; init; } = 0.26f;

    /// <summary>Number of coil rings wound along the upper shaft.</summary>
    public int Coils { get; init; } = 2;

    /// <summary>Radius of the glowing emitter orb at the tip.</summary>
    public float Node { get; init; } = 0.036f;

    public MaterialSlot Haft { get; init; } = MaterialSlot.Wood;

    public MaterialSlot Fittings { get; init; } = MaterialSlot.Trim;

    public MaterialSlot Collar { get; init; } = MaterialSlot.Gunmetal;

    public MaterialSlot Core { get; init; } = MaterialSlot.Energy;

    /// <summary>Draws twin emitter prongs flanking the tip node when true.</summary>
    public bool Prongs { get; init; }

    /// <summary>Returns the tip node position in the unit's stance after gripping.</summary>
    public Vector3 TipInStance(UnitBuild u, Matrix4x4 grip) =>
        StanceSpace.Posed(u, Hand, Vector3.Transform(new Vector3(0f, Above + Node, 0f), grip));

    public Matrix4x4 AttachGrip(UnitBuild u)
    {
        Matrix4x4 grip = Hands.Grip(u, Hand, Aim, Roll);
        if (Facing is { } facing) grip = StanceSpace.TurnedToward(u, Hand, grip, facing);
        float[] ys = [-Below, -0.055f, -0.045f, 0.045f, 0.055f, Above];
        float[] rs = [0.02f, 0.02f, 0.015f, 0.015f, 0.02f, 0.02f];
        u.Rigid(Hand, Tube(Haft, [.. ys.Select(y => new Vector3(0f, y, 0f))], rs, 8), grip);
        u.Rigid(Hand, Cyl(Fittings, 0.028f, 0.026f, 10, 0.005f), At(0f, -Below, 0f) * grip);
        u.Rigid(Hand, Cyl(Collar, 0.032f, 0.04f, 10, 0.006f), At(0f, Above - 0.015f, 0f) * grip);
        AttachCoils(u, grip);
        u.Rigid(Hand, Ball(Core, Node, 10), At(0f, Above + Node, 0f) * grip);
        if (Prongs) AttachProngs(u, grip);
        return grip;
    }

    public void Attach(UnitBuild u) => AttachGrip(u);

    private void AttachCoils(UnitBuild u, Matrix4x4 grip)
    {
        for (int k = 0; k < Coils; k++)
        {
            float t = Coils > 1 ? k / (float)(Coils - 1) : 0.5f;
            float y = float.Lerp(0.105f, Above - 0.055f, t);
            u.Rigid(Hand, Cyl(Fittings, 0.036f, 0.028f, 12, 0.005f), At(0f, y, 0f) * grip);
        }
    }

    private void AttachProngs(UnitBuild u, Matrix4x4 grip)
    {
        foreach (float side in new[] { -1f, 1f })
        {
            Vector3[] path =
            [
                new(side * 0.026f, Above - 0.01f, 0f),
                new(side * 0.056f, Above + (Node * 0.6f), 0f),
            ];
            u.Rigid(Hand, Tube(Fittings, path, [0.016f, 0.012f], 6), grip);
        }
    }
}
