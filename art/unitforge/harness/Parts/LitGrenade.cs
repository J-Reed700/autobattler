using System.Numerics;
using PixelForge.Sdf;
using static Kit;

/// <summary>
/// A lit bomb held in a fist, ready to throw: a plain round black shell with a brass fuse cap and a spark burning at the
/// fuse's end, the fuse along <see cref="Aim"/>. The fingers open to cup it and the shell sits in them, set back from the
/// viewer so the fingers show across its front: a shell perched on top of a closed fist read as resting on the wrist,
/// not held. Keep the shell plain: a glowing band round it, held up on a raised fist, read as a torch. <see cref="Straps"/>
/// binds it in two crossed metal bands, a heavier charge; <see cref="Star"/> sets it in a four-point star of metal turned
/// to <see cref="Facing"/>, the viewer by default, its points on the diagonals so none crosses the fuse.
/// </summary>
public sealed record LitGrenade : IPart
{
    public string Hand { get; init; } = "hand.L";

    /// <summary>The way the fuse points, in the stance. Point it back, away from the throw, so the spark trails the bomb.</summary>
    public Vector3 Aim { get; init; } = Vector3.UnitY;

    public float Radius { get; init; } = 0.09f;

    public MaterialSlot Shell { get; init; } = MaterialSlot.Gunmetal;

    public MaterialSlot Cap { get; init; } = MaterialSlot.Trim;

    public MaterialSlot Spark { get; init; } = MaterialSlot.Energy;

    /// <summary>Two crossed bands round the shell, when set.</summary>
    public MaterialSlot? Straps { get; init; }

    /// <summary>A four-point star behind the shell, its points standing out round it, when set.</summary>
    public MaterialSlot? Star { get; init; }

    /// <summary>Which way the star faces, in the unit's stance.</summary>
    public Vector3 Facing { get; init; } = new(0.43f, 0.25f, 0.87f);

    public void Attach(UnitBuild u)
    {
        Matrix4x4 at = At(0, Radius * 0.25f, -Radius * 0.75f) * StanceSpace.TurnedToward(u, Hand, Hands.Grip(u, Hand, Aim), Facing);
        Hands.Curl(u, Hand, 50f);
        u.Rigid(Hand, Ball(Shell, Radius, 14), at);
        if (Straps is { } straps)
        {
            foreach (float turn in new[] { 0f, 90f })
            {
                u.Rigid(Hand, Shell(straps, [V(Radius + 0.004f, -0.014f), V(Radius + 0.004f, 0.014f)], 0.01f, 360f, null, 90f, 16).Moved(Rot(90f, turn, 0)), at);
            }
        }
        if (Star is { } star) u.Rigid(Hand, Stars.FourPoint(star, Radius * 1.75f, Radius * 0.5f, 0.42f).Moved(Rot(0, 0, 45f)), at);
        u.Rigid(Hand, Cyl(Cap, Radius * 0.3f, 0.04f, 8), At(0, Radius + 0.012f, 0) * at);
        u.Rigid(Hand, Ball(Spark, Radius * 0.34f, 8), At(0, Radius + 0.048f, 0) * at);
    }
}
