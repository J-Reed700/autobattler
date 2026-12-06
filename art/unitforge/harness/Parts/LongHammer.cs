using System.Numerics;
using PixelForge.Sdf;
using static Kit;

/// <summary>
/// A long-hafted hammer held in <see cref="Hand"/>: a haft running along <see cref="Aim"/> from a pommel below the fist,
/// banded where it thickens above the grip and again under the head, and no more, since a run of bands reads as beads, to
/// a rounded block head whose striking faces are capped in
/// <see cref="Bands"/> and point along <see cref="Strike"/>, with a short finial standing off the top. A bell hammer, a
/// maul or a warhammer, by <see cref="Head"/>; a <see cref="Beak"/> swaps the back face for a spike, and a
/// <see cref="Cog"/> sets a gear wheel round the head, flat in the plane of the haft and the strike.
/// </summary>
public sealed record LongHammer : IPart
{
    public string Hand { get; init; } = "hand.R";

    /// <summary>The way the haft runs from the fist toward the head, in the unit's stance.</summary>
    public Vector3 Aim { get; init; } = Vector3.UnitY;

    /// <summary>The way the striking faces point, in the unit's stance; only its part across the haft counts.</summary>
    public Vector3 Strike { get; init; } = Vector3.UnitZ;

    /// <summary>The haft's length from the fist to the head's centre.</summary>
    public float Haft { get; init; } = 0.75f;

    /// <summary>The head's length from face to face.</summary>
    public float Head { get; init; } = 0.2f;

    public MaterialSlot Metal { get; init; } = MaterialSlot.Gunmetal;

    /// <summary>The haft's own material, when set, so a head of light or stone can ride on a steel haft; otherwise the haft is <see cref="Metal"/>.</summary>
    public MaterialSlot? Shaft { get; init; }

    /// <summary>The bands on the haft and the caps on the striking faces.</summary>
    public MaterialSlot Bands { get; init; } = MaterialSlot.Trim;

    /// <summary>The length of a spike standing off the back face in place of its cap, a warhammer's beak; none by default.</summary>
    public float Beak { get; init; }

    /// <summary>The teeth of a gear wheel set round the head in <see cref="Bands"/>; none by default.</summary>
    public int Cog { get; init; }

    /// <summary>A plate mitt of this slot closed over the fingers, when set, so the fist reads as one clean block with the haft standing out of it.</summary>
    public MaterialSlot? Mitt { get; init; }

    /// <summary>Optional glowing core band wrapping the center of the hammer block for Champion/energy warhammers.</summary>
    public MaterialSlot? CoreBand { get; init; }

    public void Attach(UnitBuild u)
    {
        Matrix4x4 fist = Hands.Grip(u, Hand, Aim);
        if (Mitt is { } mitt) u.Rigid(Hand, Ball(mitt, 0.066f, 0.074f, 0.066f, 14, 7), fist);
        u.Rigid(Hand, Tube(Shaft ?? Metal, [new(0, -0.08f, 0), new(0, 0.09f, 0), new(0, 0.13f, 0), new(0, Haft, 0)], [0.016f, 0.016f, 0.021f, 0.021f], 8), fist);
        u.Rigid(Hand, Ball(Bands, 0.03f, 8), At(0, -0.1f, 0) * fist);
        foreach (float y in new[] { 0.13f, Haft - 0.08f }) u.Rigid(Hand, Cyl(Bands, 0.027f, 0.024f, 8), At(0, y, 0) * fist);
        Vector3 across = LimbFrame.InFrame(u, Hand, fist, Strike) with { Y = 0 };
        across = Vector3.Normalize(across);
        Matrix4x4 head = new Matrix4x4(across.X, 0, across.Z, 0, 0, 1, 0, 0, -across.Z, 0, across.X, 0, 0, Haft, 0, 1) * fist;
        float block = Head * 0.55f;
        u.Rigid(Hand, Box(Metal, Head, block, block, block * 0.22f), head);
        if (CoreBand is { } coreBand)
        {
            u.Rigid(Hand, Box(coreBand, Head * 0.24f, block * 1.08f, block * 1.08f, 0.01f), head);
        }
        foreach (float x in Beak > 0f ? new[] { 1f } : new[] { -1f, 1f })
        {
            u.Rigid(Hand, Box(Bands, 0.03f, block * 1.12f, block * 1.12f, 0.01f), At(x * ((Head / 2f) - 0.012f), 0, 0) * head);
        }
        if (Beak > 0f) u.Rigid(Hand, Spike(Metal, block * 0.42f, Beak, 4), Rot(0, 0, 90) * At(-Head / 2f, 0, 0) * head);
        if (Cog > 0) u.Rigid(Hand, Clockwork.Gear(Bands, block * 0.95f, Cog, block * 0.3f, block * 0.5f), head);
        u.Rigid(Hand, Spike(Bands, 0.022f, 0.07f, 6), At(0, block / 2f, 0) * head);
    }
}
