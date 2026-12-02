using System.Numerics;
using PixelForge.Sdf;
using static Kit;

/// <summary>
/// Two leather straps crossed over the belly of the standard rig, from under the collar to the hips, the crossing left
/// bare for a badge; <see cref="Plates"/> armours the straps. A small vial buckling the crossing reads as a stray gold
/// tab at board size. The straps bend with the spine.
/// </summary>
public sealed record CrossedStraps : IPart
{
    private static string[] Torso => ["spine.001", "spine.002", "spine.003", "hips"];

    /// <summary>The strap from the left collar to the right hip; its mirror image crosses it.</summary>
    private static Vector3[] Strap => [new(0.15f, 1.36f, 0.12f), new(0.08f, 1.27f, 0.14f), new(0, 1.17f, 0.146f), new(-0.08f, 1.07f, 0.136f), new(-0.13f, 1f, 0.12f)];

    public MaterialSlot Leather { get; init; } = MaterialSlot.Hide;

    /// <summary>When set, plates of this material ride each strap above and below the crossing.</summary>
    public MaterialSlot? Plates { get; init; }

    /// <summary>How far the straps stand out from the body: raise it to ride over a breastplate.</summary>
    public float Standoff { get; init; }

    /// <summary>Scales the straps' width: above 1 for a broad bandolier.</summary>
    public float Girth { get; init; } = 1f;

    /// <summary>The straps' span across the chest: below 1 for a lean figure.</summary>
    public float Width { get; init; } = 1f;

    public void Attach(UnitBuild u)
    {
        foreach (float side in new[] { 1f, -1f })
        {
            Vector3[] path = Strap.Select(p => new Vector3(p.X * side * Width, p.Y, p.Z + Standoff)).ToArray();
            u.Soft(Tube(Leather, path, 0.02f * Girth, 6, 0.35f, Vector3.UnitZ), Id, Torso);
            if (Plates is { } plate)
            {
                foreach (int k in new[] { 0, 3 }) Plate(u, plate, path[k], path[k + 1]);
            }
        }
    }

    /// <summary>A plate laid along the strap between <paramref name="a"/> and <paramref name="b"/>.</summary>
    private static void Plate(UnitBuild u, MaterialSlot plate, Vector3 a, Vector3 b)
    {
        Matrix4x4 lay = Matrix4x4.CreateFromQuaternion(Between(Vector3.UnitY, Vector3.Normalize(b - a))) * At(Vector3.Lerp(a, b, 0.5f) + new Vector3(0, 0, 0.012f));
        u.Soft(Box(plate, 0.056f, Vector3.Distance(a, b) * 0.8f, 0.016f, 0.005f).Moved(lay), Id, Torso);
    }
}
