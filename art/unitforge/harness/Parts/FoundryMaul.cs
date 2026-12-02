using System.Numerics;
using PixelForge.Sdf;
using static Kit;

/// <summary>
/// A foundry maul gripped in <see cref="Hand"/> and raised along <see cref="Aim"/>: a thick iron haft with a flared
/// collar above the fist, and at its top a big block head of cast iron, its long axis across the haft and leading
/// toward the enemy, split by glowing <see cref="Seams"/> of slag. A <see cref="Banded"/> maul straps the head and the
/// haft with <see cref="Bands"/>, and <see cref="Molten"/> sets a glowing core in the head's faces and a spiked cap on
/// each end. Also a sledge, by its slots and sizes.
/// </summary>
public sealed record FoundryMaul : IPart
{
    public string Hand { get; init; } = "hand.R";

    /// <summary>The way the haft runs from the fist toward the head, in the unit's stance.</summary>
    public Vector3 Aim { get; init; } = new(-0.2f, 1f, 0.25f);

    /// <summary>
    /// The way the head's long axis points, in the unit's stance; only its part across the haft counts.
    /// </summary>
    public Vector3 Strike { get; init; } = new(-1f, 0, 0);

    /// <summary>The haft's length from the fist to the head's centre.</summary>
    public float Haft { get; init; } = 0.75f;

    /// <summary>The head's length from face to face.</summary>
    public float Head { get; init; } = 0.3f;

    public MaterialSlot Metal { get; init; } = MaterialSlot.Gunmetal;

    /// <summary>The glowing slag seams in the head.</summary>
    public MaterialSlot Seams { get; init; } = MaterialSlot.Lava;

    /// <summary>The straps round the head and the haft's collar.</summary>
    public MaterialSlot Bands { get; init; } = MaterialSlot.Armor;

    /// <summary>When set, straps run round the head and the haft.</summary>
    public bool Banded { get; init; }

    /// <summary>When set, the head glows through a molten core and carries a spiked cap on each end.</summary>
    public bool Molten { get; init; }

    public void Attach(UnitBuild u)
    {
        Matrix4x4 fist = Hands.Grip(u, Hand, Aim);
        u.Rigid(Hand, Tube(Metal, [new(0, -0.08f, 0), new(0, 0.1f, 0), new(0, 0.14f, 0), new(0, Haft, 0)], [0.016f,
            0.016f, 0.022f, 0.022f], 8), fist);
        u.Rigid(Hand, Ball(Bands, 0.03f, 8), At(0, -0.1f, 0) * fist);
        u.Rigid(Hand, Cyl(Bands, 0.029f, 0.03f, 8), At(0, 0.14f, 0) * fist);
        Vector3 across = LimbFrame.InFrame(u, Hand, fist, Strike) with { Y = 0 };
        across = Vector3.Normalize(across);
        Matrix4x4 head = new Matrix4x4(across.X, 0, across.Z, 0, 0, 1, 0, 0, -across.Z, 0, across.X, 0, 0, Haft, 0, 1)
            * fist;
        float block = Head * 0.62f, depth = block * 0.9f;
        u.Rigid(Hand, Box(Metal, Head, block, depth, 0.014f), head);
        float seam = Molten ? 0.026f : 0.016f;
        foreach (float x in new[] { -0.22f, 0.22f })
        {
            u.Rigid(Hand, Box(Seams, seam, block * 1.02f, depth + 0.016f, 0.002f), At(x * Head, 0, 0) * head);
        }
        u.Rigid(Hand, Box(Seams, Head * 0.6f, seam, depth + 0.016f, 0.002f), head);
        if (Banded) Straps(u, head, block, depth);
        if (Molten) Caps(u, head);
    }

    /// <summary>The straps: a band round each end of the head, and a collar of them on the haft below it.</summary>
    private void Straps(UnitBuild u, Matrix4x4 head, float block, float depth)
    {
        foreach (float x in new[] { -0.4f, 0.4f })
        {
            u.Rigid(Hand, Box(Bands, 0.034f, block * 1.1f, depth + 0.03f, 0.004f), At(x * Head, 0, 0) * head);
        }
        u.Rigid(Hand, Cyl(Bands, 0.03f, 0.034f, 8), At(0, -block * 0.62f, 0) * head);
    }

    /// <summary>A spiked cap on each end of the head.</summary>
    private void Caps(UnitBuild u, Matrix4x4 head)
    {
        u.Rigid(Hand, Spike(Bands, 0.05f, 0.09f, 6), Rot(0, 0, 90) * At(-Head / 2f, 0, 0) * head);
        u.Rigid(Hand, Spike(Bands, 0.05f, 0.09f, 6), Rot(0, 0, -90) * At(Head / 2f, 0, 0) * head);
    }
}
