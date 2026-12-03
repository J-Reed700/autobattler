using System.Numerics;
using PixelForge.Sdf;
using static Kit;

/// <summary>
/// A swinging sun censer on a chain held in <see cref="Hand"/>: a gilded handle gripped inside the fist and extended
/// along <see cref="Aim"/>, a chain of thick oval links hanging from the handle's ring along <see cref="Hang"/>, and a
/// pierced gold censer cradling a blazing solar core. Options add a sun-wheel halo cage and a solar flame finial for
/// higher tiers.
/// </summary>
public sealed record SunCenser : IPart
{
    public string Hand { get; init; } = "hand.R";

    /// <summary>Direction the handle runs from the fist in the unit's stance.</summary>
    public Vector3 Aim { get; init; } = new(-0.55f, 0.72f, 0.42f);

    /// <summary>Direction the chain hangs from the handle's ring in the unit's stance.</summary>
    public Vector3 Hang { get; init; } = new(-0.18f, -1f, 0.08f);

    /// <summary>Length of the handle from the fist's centre to the chain ring.</summary>
    public float Haft { get; init; } = 0.28f;

    public int Links { get; init; } = 4;

    /// <summary>Length of each chain link.</summary>
    public float Link { get; init; } = 0.08f;

    /// <summary>Radius of the censer body.</summary>
    public float Bowl { get; init; } = 0.11f;

    public MaterialSlot Metal { get; init; } = MaterialSlot.Trim;

    public MaterialSlot Chain { get; init; } = MaterialSlot.Gunmetal;

    public MaterialSlot Glow { get; init; } = MaterialSlot.Lava;

    /// <summary>Optional vertical sun-ring halo framing the censer.</summary>
    public bool Ring { get; init; }

    /// <summary>Optional burning solar flame spire rising from the censer's crown.</summary>
    public bool Flame { get; init; }

    public void Attach(UnitBuild u)
    {
        Matrix4x4 fist = Hands.Grip(u, Hand, Aim);
        u.Rigid(Hand, Tube(Metal, [new(0f, -0.09f, 0f), new(0f, Haft, 0f)], [0.016f, 0.016f], 8), fist);
        u.Rigid(Hand, Ball(Metal, 0.025f, 8), At(0f, -0.105f, 0f) * fist);
        u.Rigid(Hand, Cyl(Metal, 0.028f, 0.036f, 10), At(0f, Haft, 0f) * fist);
        Vector3 down = LimbFrame.InFrame(u, Hand, fist, Hang);
        Vector3 across = Vector3.Normalize(Vector3.Cross(down, Vector3.UnitZ));
        if (across.LengthSquared() < 0.01f) across = Vector3.UnitX;
        Vector3 top = new(0f, Haft + 0.015f, 0f);
        for (int k = 0; k < Links; k++)
        {
            Vector3 side = k % 2 == 0 ? across : Vector3.Normalize(Vector3.Cross(down, across));
            u.Rigid(Hand, Loop(top + (down * (Link * 0.72f * (k + 0.5f))), down, side), fist);
        }
        Vector3 centre = top + (down * ((Link * 0.72f * Links) + (Bowl * 0.9f)));
        AttachCenser(u, fist, centre, down);
    }

    private void AttachCenser(UnitBuild u, Matrix4x4 fist, Vector3 centre, Vector3 down)
    {
        Vector3 up = -down;
        Matrix4x4 orient = Matrix4x4.CreateFromQuaternion(Between(Vector3.UnitY, up));
        Matrix4x4 at = orient * At(centre) * fist;
        u.Rigid(Hand, Ball(Glow, Bowl * 0.85f, 12), at);
        u.Rigid(Hand, Dome(Metal, Bowl * 0.92f, Bowl * 0.65f, seg: 12, lip: 0.015f).Moved(Rot(180f)), At(0f,
            -Bowl * 0.22f, 0f) * at);
        u.Rigid(Hand, Dome(Metal, Bowl * 0.82f, Bowl * 0.58f, seg: 12, lip: 0.012f), At(0f, Bowl * 0.36f, 0f) * at);
        u.Rigid(Hand, Spike(Metal, Bowl * 0.24f, Bowl * 0.6f, 6), At(0f, Bowl * 0.9f, 0f) * at);
        foreach (float side in new[] { -1f, 1f })
            u.Rigid(Hand, Spike(Metal, Bowl * 0.22f, Bowl * 0.55f, 5).Moved(Rot(0f, 0f, -90f * side)),
                At(side * Bowl * 0.85f, 0f, 0f) * at);
        if (Ring)
        {
            float r = Bowl * 1.48f;
            Vector3[] halo = [.. Enumerable.Range(0, 17).Select(k => new Vector3(r * MathF.Cos(MathF.Tau * k / 16),
                r * MathF.Sin(MathF.Tau * k / 16), 0f))];
            u.Rigid(Hand, Tube(Metal, halo, 0.017f, 6), at);
            for (int k = 0; k < 8; k++)
            {
                float a = MathF.Tau * k / 8f;
                if (MathF.Abs(MathF.Cos(a)) < 0.2f && MathF.Sin(a) > 0f) continue;
                u.Rigid(Hand, Spike(Metal, 0.016f, Bowl * 0.55f, 4).Moved(Rot(0f, 0f, (a * 180f / MathF.PI) - 90f)),
                    At(r * MathF.Cos(a), r * MathF.Sin(a), 0f) * at);
            }
        }
        if (Flame)
            u.Rigid(Hand, Kit.Flame(Glow, new Vector3(-Bowl * 1.38f, Bowl * 0.1f, 0f), new Vector3(-0.75f, 0.65f, 0f),
                new Vector3(-0.2f, 0.2f, -0.2f), Bowl * 1.35f, Bowl * 0.48f), at);
    }

    private Shape Loop(Vector3 at, Vector3 down, Vector3 side)
    {
        Vector3[] ring = [.. Enumerable.Range(0, 11).Select(k => MathF.Tau * k / 10f)
            .Select(a => at + (down * (Link * 0.52f * MathF.Cos(a))) + (side * (Link * 0.3f * MathF.Sin(a))))];
        return Tube(Chain, ring, 0.013f, 6);
    }
}
