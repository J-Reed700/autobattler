using System.Numerics;
using PixelForge.Sdf;
using static Kit;

/// <summary>
/// A flail in <see cref="Hand"/>: a short haft gripped along <see cref="Aim"/> in the unit's stance, capped by a ring,
/// and a chain of oval links hanging plumb from the ring to a spiked iron ball, so the ball hangs straight down whatever
/// the arm does. Each link turns a quarter round from the last, as a real chain does, and is drawn thick enough to stay
/// one unbroken line at board size. A morning-star flail, a censer, a wrecking ball.
/// </summary>
public sealed record Flail : IPart
{
    public string Hand { get; init; } = "hand.R";

    /// <summary>The way the haft runs from the fist to the ring, in the unit's stance.</summary>
    public Vector3 Aim { get; init; } = new(0.4f, -0.3f, 0.6f);

    /// <summary>The haft from the fist's centre to the ring.</summary>
    public float Haft { get; init; } = 0.4f;

    public int Links { get; init; } = 4;

    /// <summary>Each link's length, end to end.</summary>
    public float Link { get; init; } = 0.075f;

    /// <summary>The ball's radius; its spikes stand out a little more than half of it.</summary>
    public float Ball { get; init; } = 0.1f;

    public MaterialSlot Shaft { get; init; } = MaterialSlot.Wood;

    public MaterialSlot Grip { get; init; } = MaterialSlot.Hide;

    /// <summary>The ring, the chain, the ball and its spikes.</summary>
    public MaterialSlot Iron { get; init; } = MaterialSlot.Gunmetal;

    /// <summary>The spike directions: the six faces and eight corners of a cube, so the ball bristles evenly from every side.</summary>
    private static Vector3[] Bristle =>
    [
        Vector3.UnitX, -Vector3.UnitX, Vector3.UnitY, -Vector3.UnitY, Vector3.UnitZ, -Vector3.UnitZ,
        .. new[] { -1f, 1f }.SelectMany(x => new[] { -1f, 1f }.SelectMany(y => new[] { -1f, 1f }.Select(z => Vector3.Normalize(new Vector3(x, y, z))))),
    ];

    public void Attach(UnitBuild u)
    {
        Matrix4x4 fist = Hands.Grip(u, Hand, Aim);
        u.Rigid(Hand, Tube(Grip, [new(0, -0.09f, 0), new(0, 0.08f, 0)], 0.016f, 7), fist);
        u.Rigid(Hand, Tube(Shaft, [new(0, 0.08f, 0), new(0, Haft, 0)], [0.019f, 0.022f], 8), fist);
        u.Rigid(Hand, Ball(Iron, 0.024f, 8), At(0, -0.105f, 0) * fist);
        u.Rigid(Hand, Cyl(Iron, 0.03f, 0.04f, 8), At(0, Haft, 0) * fist);
        Vector3 down = LimbFrame.InFrame(u, Hand, fist, -Vector3.UnitY), across = Vector3.Normalize(Vector3.Cross(down, Vector3.UnitX));
        Vector3 top = new(0, Haft + 0.02f, 0);
        for (int k = 0; k < Links; k++)
        {
            Vector3 side = k % 2 == 0 ? across : Vector3.Normalize(Vector3.Cross(down, across));
            u.Rigid(Hand, Loop(top + (down * (Link * 0.8f * (k + 0.5f))), down, side), fist);
        }
        Vector3 centre = top + (down * ((Link * 0.8f * Links) + (Ball * 0.9f)));
        u.Rigid(Hand, Ball(Iron, Ball, 12), At(centre) * fist);
        foreach (Vector3 way in Bristle)
        {
            Matrix4x4 spike = Matrix4x4.CreateFromQuaternion(Between(Vector3.UnitY, way)) * At(centre + (way * Ball * 0.8f));
            u.Rigid(Hand, Spike(Iron, Ball * 0.3f, Ball * 0.7f, 5), spike * fist);
        }
    }

    /// <summary>One oval link centred on <paramref name="at"/>, long along <paramref name="down"/>, lying in the plane it shares with <paramref name="side"/>.</summary>
    private Shape Loop(Vector3 at, Vector3 down, Vector3 side)
    {
        Vector3[] ring = [.. Enumerable.Range(0, 11).Select(k => MathF.Tau * k / 10f).Select(a => at + (down * (Link * 0.5f * MathF.Cos(a))) + (side * (Link * 0.28f * MathF.Sin(a))))];
        return Tube(Iron, ring, 0.011f, 6);
    }
}
