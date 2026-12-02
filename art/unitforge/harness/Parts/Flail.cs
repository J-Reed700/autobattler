using System.Numerics;
using PixelForge.Sdf;
using static Kit;

/// <summary>
/// A flail in <see cref="Hand"/>: a short haft gripped along <see cref="Aim"/> in the unit's stance, capped by a ring,
/// and a chain of oval links hanging plumb (or along <see cref="Hang"/>) from the ring to either a spiked iron ball or
/// a cracked blazing meteor rock (<see cref="Cracks"/>). Each link turns a quarter round from the last, as a real chain
/// does. Optional <see cref="Guard"/> adds a plated collar over the haft tip, and <see cref="Crown"/> bands a meteor.
/// </summary>
public sealed record Flail : IPart
{
    public string Hand { get; init; } = "hand.R";

    /// <summary>The way the haft runs from the fist to the ring, in the unit's stance.</summary>
    public Vector3 Aim { get; init; } = new(0.4f, -0.3f, 0.6f);

    /// <summary>Optional chain hang direction in the unit's stance; defaults to straight down.</summary>
    public Vector3? Hang { get; init; }

    /// <summary>The haft from the fist's centre to the ring.</summary>
    public float Haft { get; init; } = 0.4f;

    public int Links { get; init; } = 4;

    /// <summary>Each link's length, end to end.</summary>
    public float Link { get; init; } = 0.075f;

    /// <summary>Tube radius of each chain link.</summary>
    public float LinkWidth { get; init; } = 0.011f;

    /// <summary>The ball's radius; its spikes or rock facets stand out beyond it.</summary>
    public float Ball { get; init; } = 0.1f;

    public MaterialSlot Shaft { get; init; } = MaterialSlot.Wood;

    public MaterialSlot Grip { get; init; } = MaterialSlot.Hide;

    /// <summary>The ring, the chain, and the ball or meteor rock.</summary>
    public MaterialSlot Iron { get; init; } = MaterialSlot.Gunmetal;

    /// <summary>
    /// When set, draws a blazing cracked meteor head with glowing veins in this slot instead of a smooth spiked ball.
    /// </summary>
    public MaterialSlot? Cracks { get; init; }

    /// <summary>Optional plated chain guard around the upper haft and ring.</summary>
    public MaterialSlot? Guard { get; init; }

    /// <summary>Optional gilded collar/bands around the meteor head.</summary>
    public MaterialSlot? Crown { get; init; }

    /// <summary>
    /// The spike directions: the six faces and eight corners of a cube, so the ball bristles evenly from every side.
    /// </summary>
    private static Vector3[] Bristle =>
    [
        Vector3.UnitX, -Vector3.UnitX, Vector3.UnitY, -Vector3.UnitY, Vector3.UnitZ, -Vector3.UnitZ,
        .. new[] { -1f, 1f }.SelectMany(x => new[] { -1f, 1f }.SelectMany(y => new[] { -1f,
            1f }.Select(z => Vector3.Normalize(new Vector3(x, y, z))))),
    ];

    public void Attach(UnitBuild u)
    {
        Matrix4x4 fist = Hands.Grip(u, Hand, Aim);
        u.Rigid(Hand, Tube(Grip, [new(0, -0.09f, 0), new(0, 0.08f, 0)], 0.016f, 7), fist);
        u.Rigid(Hand, Tube(Shaft, [new(0, 0.08f, 0), new(0, Haft, 0)], [0.019f, 0.022f], 8), fist);
        u.Rigid(Hand, Ball(Iron, 0.024f, 8), At(0, -0.105f, 0) * fist);
        u.Rigid(Hand, Cyl(Iron, 0.03f, 0.04f, 8), At(0, Haft, 0) * fist);
        if (Guard is { } guard)
        {
            u.Rigid(Hand, Shell(guard, [V(0.036f, Haft - 0.16f), V(0.068f, Haft - 0.04f), V(0.052f, Haft + 0.03f)],
                0.018f, 360f, null, 90f, 12), fist);
        }
        Vector3 dir = Vector3.Normalize(Hang ?? -Vector3.UnitY);
        Vector3 down = LimbFrame.InFrame(u, Hand, fist, dir);
        Vector3 refVec = MathF.Abs(Vector3.Dot(down, Vector3.UnitX)) > 0.9f ? Vector3.UnitZ : Vector3.UnitX;
        Vector3 across = Vector3.Normalize(Vector3.Cross(down, refVec));
        Vector3 top = new(0, Haft + 0.02f, 0);
        for (int k = 0; k < Links; k++)
        {
            Vector3 side = k % 2 == 0 ? across : Vector3.Normalize(Vector3.Cross(down, across));
            u.Rigid(Hand, Loop(top + (down * (Link * 0.8f * (k + 0.5f))), down, side), fist);
        }
        Vector3 centre = top + (down * ((Link * 0.8f * Links) + (Ball * 0.9f)));
        if (Cracks is { } cracks) AttachMeteor(u, centre, cracks, fist);
        else AttachSpikedBall(u, centre, fist);
    }

    private void AttachSpikedBall(UnitBuild u, Vector3 centre, Matrix4x4 fist)
    {
        u.Rigid(Hand, Ball(Iron, Ball, 12), At(centre) * fist);
        foreach (Vector3 way in Bristle)
        {
            Matrix4x4 spike = Matrix4x4.CreateFromQuaternion(Between(Vector3.UnitY,
                way)) * At(centre + (way * Ball * 0.8f));
            u.Rigid(Hand, Spike(Iron, Ball * 0.3f, Ball * 0.7f, 5), spike * fist);
        }
    }

    private void AttachMeteor(UnitBuild u, Vector3 centre, MaterialSlot cracks, Matrix4x4 fist)
    {
        u.Rigid(Hand, Ball(cracks, Ball * 0.84f, 12), At(centre) * fist);
        foreach (Vector3 way in Bristle.Take(8))
        {
            Matrix4x4 chunk = Matrix4x4.CreateFromQuaternion(Between(Vector3.UnitY,
                way)) * At(centre + (way * Ball * 0.56f));
            u.Rigid(Hand, Box(Iron, Ball * 0.86f, Ball * 0.68f, Ball * 0.86f, Ball * 0.16f), chunk * fist);
        }
        if (Crown is { } crown)
        {
            u.Rigid(Hand, Torus.Of(crown, Ball * 1.08f, Ball * 0.16f, 14, 6), Rot(18f, 0, 12f) * At(centre) * fist);
            u.Rigid(Hand, Torus.Of(crown, Ball * 1.08f, Ball * 0.16f, 14, 6), Rot(98f, 0, -14f) * At(centre) * fist);
        }
    }

    /// <summary>
    /// One oval link centred on <paramref name="at"/>, long along <paramref name="down"/>, lying in the plane it shares
    /// with <paramref name="side"/>.
    /// </summary>
    private Shape Loop(Vector3 at, Vector3 down, Vector3 side)
    {
        Vector3[] ring =
        [
            .. Enumerable.Range(0, 11).Select(k => MathF.Tau * k / 10f)
                .Select(a => at + (down * (Link * 0.5f * MathF.Cos(a))) + (side * (Link * 0.28f * MathF.Sin(a)))),
        ];
        return Tube(Iron, ring, LinkWidth, 6);
    }
}
