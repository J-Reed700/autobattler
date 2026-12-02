using PixelForge.Sdf;
using static Kit;

/// <summary>
/// A banded capacitor drum standing up a bone: a flat-bottomed casing between two end caps, ringed by plate bands with
/// casing showing between them, and a glowing seam set into the casing between each pair of bands. With
/// <see cref="Flare"/> the caps swell into armoured cowl rings standing proud of the drum, and <see cref="Rim"/> runs a
/// trim band round each cap's outer edge. The lid rises in a low faceted dome so its top catches the light and reads as a
/// closed cap rather than the dark mouth of a bucket.
/// </summary>
public sealed record CapacitorDrum : IPart
{
    private const string Bone = "body";

    /// <summary>The height of the drum's foot.</summary>
    public required float From { get; init; }

    /// <summary>The height of the drum's lid.</summary>
    public required float To { get; init; }

    public required float Radius { get; init; }

    private const int Bands = 3;

    /// <summary>The height of each end cap.</summary>
    private const float Cap = 0.07f;

    /// <summary>The casing showing between two bands; the seam runs along its middle.</summary>
    private const float Gap = 0.1f;

    /// <summary>The height of each glowing seam.</summary>
    public float Seam { get; init; } = 0.06f;

    /// <summary>How far the caps stand out past the casing.</summary>
    public float Flare { get; init; } = 0.02f;

    /// <summary>How far the lid's dome rises above its rim.</summary>
    private const float Dome = 0.06f;

    private const int Sides = 12;

    /// <summary>Which way one face looks across the ground (degrees from +X toward +Z).</summary>
    private static float Facing => Faceted.Viewer;

    public MaterialSlot Casing { get; init; } = MaterialSlot.Gunmetal;

    public MaterialSlot Band { get; init; } = MaterialSlot.Plate;

    public MaterialSlot Lid { get; init; } = MaterialSlot.Armor;

    public MaterialSlot Core { get; init; } = MaterialSlot.Energy;

    /// <summary>The band round each cap's outer edge, or none.</summary>
    public MaterialSlot? Rim { get; init; }

    public void Attach(UnitBuild u)
    {
        float r = Radius + Flare, margin = Gap * 0.3f;
        u.Rigid(Bone, Ring(Casing, Radius, From, To, 0f), Id);
        u.Rigid(Bone, Ring(Lid, r, From, From + Cap, 0.015f), Id);
        u.Rigid(Bone, Faceted.Solid(Lid, Sides, Facing, V(0, To - Cap), V(r - 0.015f, To - Cap), V(r, To - Cap + 0.015f), V(r, To - 0.015f), V(r - 0.015f, To), V(r * 0.4f, To + Dome), V(0, To + Dome)), Id);
        if (Rim is MaterialSlot rim)
        {
            u.Rigid(Bone, Faceted.Band(rim, Sides, Facing, r - 0.02f, r + 0.006f, From, From + 0.05f), Id);
            u.Rigid(Bone, Faceted.Band(rim, Sides, Facing, r - 0.02f, r + 0.006f, To - 0.05f, To - 0.012f), Id);
        }
        float band = (To - From - (2f * (Cap + margin)) - ((Bands - 1) * Gap)) / Bands, y = From + Cap + margin;
        for (int k = 0; k < Bands; k++, y += band + Gap)
        {
            u.Rigid(Bone, Ring(Band, Radius + 0.014f, y, y + band, 0.01f), Id);
            if (k > 0) u.Rigid(Bone, Faceted.Band(Core, Sides, Facing, Radius - 0.01f, Radius + 0.004f, y - ((Gap + Seam) * 0.5f), y - ((Gap - Seam) * 0.5f)), Id);
        }
    }

    /// <summary>A solid drum section from <paramref name="y0"/> to <paramref name="y1"/> with both rims chamfered.</summary>
    private Shape Ring(MaterialSlot slot, float r, float y0, float y1, float b) =>
        Faceted.Solid(slot, Sides, Facing, V(0, y0), V(r - b, y0), V(r, y0 + b), V(r, y1 - b), V(r - b, y1), V(0, y1));
}
