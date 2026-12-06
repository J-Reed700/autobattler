using System.Numerics;
using PixelForge.Sdf;
using static Kit;

/// <summary>
/// A kinetic mag-lance held in <see cref="Hand"/> along <see cref="Aim"/>: a gunmetal shaft thinned inside the fist,
/// capped at the butt, flaring into a stepped collar and a heavy steel cone ram-head. Options add magnetic coil collars
/// around the neck, side fins for an elite, a glowing spear-tip cone for a champion, or a blunt stepped ram-cone head.
/// </summary>
public sealed record MagLance : IPart
{
    private const float Haft = 0.015f;

    public string Hand { get; init; } = "hand.R";

    /// <summary>The direction from butt to tip in the unit's stance.</summary>
    public Vector3 Aim { get; init; } = new(-0.55f, 0.85f, 0.3f);

    /// <summary>Length of the lance ahead of the fist.</summary>
    public float Above { get; init; } = 0.72f;

    /// <summary>Length of the shaft behind the fist.</summary>
    public float Below { get; init; } = 0.38f;

    /// <summary>Radius of the steel cone ram-head.</summary>
    public float HeadRadius { get; init; } = 0.072f;

    /// <summary>Length of the steel cone ram-head.</summary>
    public float HeadLength { get; init; } = 0.25f;

    /// <summary>Number of orange magnetic coil collars around the neck.</summary>
    public int Coils { get; init; }

    /// <summary>Optional side fins at the head's base, for an elite.</summary>
    public MaterialSlot? Fins { get; init; }

    /// <summary>Optional glowing spear-tip cone overlaid on the ram-head, for a champion.</summary>
    public MaterialSlot? TipGlow { get; init; }

    /// <summary>Draws a blunt stepped kinetic ram-cone instead of a sharp spear point, for an impact lance.</summary>
    public bool Blunt { get; init; }

    public MaterialSlot Shaft { get; init; } = MaterialSlot.Gunmetal;

    public MaterialSlot Head { get; init; } = MaterialSlot.Plate;

    public MaterialSlot Trim { get; init; } = MaterialSlot.Trim;

    public void Attach(UnitBuild u)
    {
        Matrix4x4 grip = Hands.Grip(u, Hand, Vector3.Normalize(Aim));
        float neck = Above - HeadLength;
        u.Rigid(Hand, Tube(Shaft, [new(0, -Below, 0), new(0, -0.078f, 0), new(0, -0.068f, 0), new(0, 0.068f, 0),
            new(0, 0.078f, 0), new(0, neck + 0.02f, 0)], [0.028f, 0.028f, Haft, Haft, 0.03f, 0.036f], 8), grip);
        u.Rigid(Hand, Cyl(Trim, 0.036f, 0.032f, 8), At(0f, -Below, 0f) * grip);
        u.Rigid(Hand, Cyl(Trim, 0.048f, 0.045f, 10), At(0f, neck, 0f) * grip);
        if (Blunt) AttachBluntHead(u, grip, neck);
        else u.Rigid(Hand, Spike(Head, HeadRadius, HeadLength, 10), At(0f, neck + 0.02f, 0f) * grip);
        for (int k = 0; k < Coils; k++)
        {
            float y = neck - 0.06f - (k * 0.07f);
            u.Rigid(Hand, Cyl(Trim, 0.052f, 0.032f, 10), At(0f, y, 0f) * grip);
        }
        if (Fins is { } fins) AttachFins(u, grip, fins, neck);
        if (TipGlow is { } glow && !Blunt) AttachTipGlow(u, grip, glow, neck);
    }

    private void AttachBluntHead(UnitBuild u, Matrix4x4 grip, float neck)
    {
        float y0 = neck + 0.02f;
        u.Rigid(Hand, Tube(Head, [new(0, y0, 0), new(0, y0 + (HeadLength * 0.65f), 0), new(0, y0 + HeadLength, 0)],
            [HeadRadius * 0.65f, HeadRadius, HeadRadius * 0.68f], 12), grip);
        if (TipGlow is { } glow) u.Rigid(Hand, Cyl(glow, HeadRadius * 0.62f, 0.035f, 12), At(0f,
            y0 + HeadLength + 0.01f, 0f) * grip);
    }

    private void AttachFins(UnitBuild u, Matrix4x4 grip, MaterialSlot fins, float neck)
    {
        Vector2[] fin = [V(0.024f, 0f), V(HeadRadius * 1.65f, 0.03f), V(0.024f, HeadLength * 0.68f)];
        foreach (float s in new[] { -1f, 1f })
        {
            Vector2[] side = s < 0f ? [.. fin.Select(p => V(-p.X, p.Y)).Reverse()] : fin;
            u.Rigid(Hand, Slab(fins, 0.018f, 0.004f, side), At(0f, neck + 0.02f, 0f) * grip);
        }
    }

    private void AttachTipGlow(UnitBuild u, Matrix4x4 grip, MaterialSlot glow, float neck)
    {
        u.Rigid(Hand, Spike(glow, HeadRadius * 0.58f, HeadLength * 0.58f, 8),
            At(0f, neck + 0.02f + (HeadLength * 0.55f), 0f) * grip);
    }
}
