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

    /// <summary>The strap from the left collar to just above the waist belt; its mirror image crosses it.</summary>
    private static Vector3[] Strap => [new(0.15f, 1.36f, 0.12f), new(0.08f, 1.27f, 0.14f), new(0, 1.18f, 0.146f), new(-0.07f, 1.11f, 0.132f), new(-0.11f, 1.065f, 0.110f)];

    public MaterialSlot Leather { get; init; } = MaterialSlot.Hide;

    /// <summary>When set, plates of this material ride each strap above and below the crossing.</summary>
    public MaterialSlot? Plates { get; init; }

    /// <summary>How far the straps stand out from the body: raise it to ride over a breastplate.</summary>
    public float Standoff { get; init; }

    /// <summary>Scales the straps' width: above 1 for a broad bandolier.</summary>
    public float Girth { get; init; } = 1f;

    /// <summary>The straps' span across the chest: below 1 for a lean figure.</summary>
    public float Width { get; init; } = 1f;

    /// <summary>When true, lays the crossed straps symmetrically in <see cref="Symmetry.ChestFrame"/> so the X crossing is dead-center on screen.</summary>
    public bool Centered { get; init; }

    public void Attach(UnitBuild u)
    {
        if (Centered && u.Rig.Index.ContainsKey("upper_arm.L") && u.Rig.Index.ContainsKey("upper_arm.R"))
        {
            Matrix4x4 chest = Symmetry.ChestFrame(u, 1.21f, 0.142f + Standoff, "spine.003");
            Vector3[] half =
            [
                new(0.145f * Width, 0.155f, -0.025f),
                new(0.075f * Width, 0.075f, 0.004f),
                new(0f, 0f, 0.012f),
                new(-0.075f * Width, -0.075f, 0.004f),
                new(-0.115f * Width, -0.125f, -0.016f),
            ];
            foreach (float side in new[] { 1f, -1f })
            {
                Vector3[] path = [.. half.Select(p => new Vector3(p.X * side, p.Y, p.Z))];
                u.Rigid("spine.003", Tube(Leather, path, 0.02f * Girth, 6, 0.35f, Vector3.UnitZ), chest);
                if (Plates is { } plate)
                {
                    foreach (int k in new[] { 0, 3 })
                    {
                        Matrix4x4 lay = Matrix4x4.CreateFromQuaternion(Between(Vector3.UnitY, Vector3.Normalize(path[k + 1] - path[k])))
                            * At(Vector3.Lerp(path[k], path[k + 1], 0.5f) + new Vector3(0f, 0f, 0.012f));
                        u.Rigid("spine.003", Box(plate, 0.056f, Vector3.Distance(path[k], path[k + 1]) * 0.8f, 0.016f, 0.005f), lay * chest);
                    }
                }
            }
            return;
        }
        Vector3 viewer = ScreenPlane.Toward(u);
        Matrix4x4.Invert(StanceSpace.Of(u, "spine.002"), out Matrix4x4 invChest);
        Vector3 dir = Vector3.TransformNormal(viewer, invChest) with { Y = 0f };
        float yaw = dir.LengthSquared() > 1e-6f ? MathF.Atan2(dir.X, dir.Z) : 0f;
        Matrix4x4 turn = Matrix4x4.CreateRotationY(yaw);
        foreach (float side in new[] { 1f, -1f })
        {
            Vector3[] path = Strap.Select(p => Vector3.Transform(new Vector3(p.X * side * Width, p.Y, p.Z + Standoff), turn)).ToArray();
            u.Soft(Tube(Leather, path, 0.02f * Girth, 6, 0.35f, Vector3.TransformNormal(Vector3.UnitZ, turn)), Id, Torso);
            if (Plates is { } plate)
            {
                foreach (int k in new[] { 0, 3 }) Plate(u, plate, path[k], path[k + 1], Vector3.TransformNormal(Vector3.UnitZ, turn));
            }
        }
    }

    /// <summary>A plate laid along the strap between <paramref name="a"/> and <paramref name="b"/>.</summary>
    private static void Plate(UnitBuild u, MaterialSlot plate, Vector3 a, Vector3 b, Vector3 outward)
    {
        Matrix4x4 lay = Matrix4x4.CreateFromQuaternion(Between(Vector3.UnitY, Vector3.Normalize(b - a))) * At(Vector3.Lerp(a, b, 0.5f) + (outward * 0.012f));
        u.Soft(Box(plate, 0.056f, Vector3.Distance(a, b) * 0.8f, 0.016f, 0.005f).Moved(lay), Id, Torso);
    }
}
