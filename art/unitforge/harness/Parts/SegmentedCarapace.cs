using System.Numerics;
using PixelForge.Sdf;
using static Kit;

/// <summary>
/// A crawler's back of overlapping shell plates from tail to neck, like a louse or trilobite: each plate an arched loaf
/// across the body with chamfered edges, growing from the tail to a broad front shield. Up close the laps step the
/// outline and the edge pass draws a faint seam at each; at board size the steps are under a pixel and the back reads as
/// one smooth shell, which it should: a groove, pale lip or tilted lap across every plate reads as stray lines all over
/// the shell, and so do crest spikes, which the house camera sees across the front plates as dark scratches while those
/// under a sac hide in it. Each plate rides whichever of <see cref="Bones"/> spans its place along the body.
/// </summary>
public sealed record SegmentedCarapace : IPart
{
    /// <summary>The bones the plates ride, each taking the plates within its span along z.</summary>
    private static readonly string[] Bones = ["abdomen", "body", "chest"];

    private const int Plates = 5;

    /// <summary>Where the rearmost plate ends (z).</summary>
    public required float From { get; init; }

    /// <summary>Where the front plate ends (z).</summary>
    public required float To { get; init; }

    /// <summary>The height of the plates' lower edges, along the flanks.</summary>
    public required float Base { get; init; }

    /// <summary>The arch's height above the base, on the front plate.</summary>
    public required float Arch { get; init; }

    /// <summary>The half-width of the front plate, the widest.</summary>
    public required float Width { get; init; }

    /// <summary>
    /// The rearmost plate's size as a share of the front one's, the plates growing evenly between: each step stays within
    /// the <see cref="Chamfer"/>, as a steeper taper's would not at the tail.
    /// </summary>
    private const float Taper = 0.65f;

    /// <summary>How much longer each plate is than its share of the run, so it laps over its neighbour.</summary>
    private const float Overlap = 0.4f;

    /// <summary>
    /// How deep each plate's edges are chamfered: deeper than the step to the plate behind it, so each lap meets the next
    /// plate as a sloped shoulder, where a square step folds into a dark crease line across the shell at board size. Much
    /// deeper, the chamfers show as dark bands of their own.
    /// </summary>
    private const float Chamfer = 0.05f;

    public MaterialSlot Shell { get; init; } = MaterialSlot.Armor;

    public void Attach(UnitBuild u)
    {
        float share = (To - From) / Plates, length = share * (1f + Overlap);
        for (int k = 0; k < Plates; k++)
        {
            float z = From + (share * (k + 0.5f)), swell = float.Lerp(Taper, 1f, k / (Plates - 1f));
            float w = Width * swell, a = Arch * (0.6f + (0.4f * swell));
            Matrix4x4 place = At(0, Base, z);
            u.Rigid(BoneAt(u, z), Slab(Shell, length, Chamfer, Section(w, a)), place);
        }
    }

    /// <summary>A plate's arched cross-section: a half-ellipse standing on its base line.</summary>
    private static Vector2[] Section(float w, float a) =>
        [.. Enumerable.Range(0, 13).Select(i => V(w * MathF.Cos(MathF.PI * i / 12f), a * MathF.Sin(MathF.PI * i / 12f)))];

    /// <summary>The first of <see cref="Bones"/> whose span along z holds <paramref name="z"/>, or the last.</summary>
    private static string BoneAt(UnitBuild u, float z)
    {
        foreach (string bone in Bones)
        {
            float a = u.Rig.Head[u.Rig[bone]].Z, b = u.Rig.Tail[u.Rig[bone]].Z;
            if (z >= MathF.Min(a, b) && z <= MathF.Max(a, b)) return bone;
        }
        return Bones[^1];
    }
}
