using System.Numerics;
using PixelForge.Sdf;
using static Kit;

/// <summary>
/// A raider's bones on the standard rig: a ridged spine, four broad ribs round a dark chest with a blight core glowing
/// inside, collarbones and shoulder blades, a pelvis under an iron belt and hide flaps, paired arm and shin bones, and
/// clawed bony hands and feet. Top it with a <see cref="SkullHead"/>.
/// </summary>
public sealed record SkeletonBody : IPart
{
    public MaterialSlot Material { get; init; } = MaterialSlot.Bone;

    /// <summary>The spores glowing in the ribcage, when set.</summary>
    public MaterialSlot? Spores { get; init; } = MaterialSlot.Energy;

    /// <summary>The hollow behind the ribs, so each rib reads against the dark.</summary>
    public MaterialSlot Cavity { get; init; } = MaterialSlot.Abyss;

    public MaterialSlot Belt { get; init; } = MaterialSlot.Gunmetal;

    public MaterialSlot Loincloth { get; init; } = MaterialSlot.Hide;

    /// <summary>
    /// When true, omits the torso ribcage and clavicles for units wearing a closed robe over the chest.
    /// </summary>
    public bool Covered { get; init; }

    public void Attach(UnitBuild u)
    {
        Spine(u);
        if (!Covered) Ribs(u);
        Pelvis(u);
        Arms(u);
        HandBones(u);
        Legs(u);
    }

    private void Spine(UnitBuild u)
    {
        (string Bone, float Y0, float Y1, float Z)[] runs =
        [
            ("hips", 0.99f, 1.05f, -0.07f), ("spine.001", 1.06f, 1.17f, -0.075f),
            ("spine.002", 1.18f, 1.31f, -0.085f), ("spine.003", 1.32f, 1.48f, -0.085f),
            ("neck", 1.49f, 1.56f, -0.035f),
        ];
        foreach (var (bone, y0, y1, z) in runs)
        {
            u.Rigid(bone, Tube(Material, [new(0, y0 - 0.01f, z), new(0, y1 + 0.01f, z)], 0.025f, 7), Id);
            for (float y = y0; y <= y1 + 1e-4f; y += 0.044f)
            {
                u.Rigid(bone, Box(Material, 0.014f, 0.02f, 0.038f, 0.004f).Moved(Rot(-24)), At(0, y, z - 0.028f));
            }
        }
    }

    private void Ribs(UnitBuild u)
    {
        float[] ys = [1.45f, 1.38f, 1.31f, 1.24f];
        for (int i = 0; i < ys.Length; i++)
        {
            float w = 0.13f + (0.04f * MathF.Sin(MathF.PI * (i + 1f) / (ys.Length + 1))), end = i < 3 ? 0.86f : 0.7f;
            var path = new List<Vector3>();
            for (int k = 0; k <= 9; k++)
            {
                float a = MathF.PI * (0.1f + ((end - 0.1f) * k / 9f));
                path.Add(new Vector3(w * MathF.Sin(a),
                    ys[i] - (0.075f * MathF.Pow(a / MathF.PI, 1.4f)), -0.012f - (0.098f * MathF.Cos(a))));
            }
            u.Pair(i < 3 ? "spine.003" : "spine.002", Tube(Material, path.ToArray(), 0.018f, 6, 1.25f), Id);
        }
        u.Rigid("spine.003", Box(Material, 0.046f, 0.086f, 0.024f, 0.006f).Moved(Rot(-12)), At(0, 1.42f, 0.095f));
        u.Rigid("spine.003", Ball(Cavity, 0.118f, 0.13f, 0.082f, 12, 6), At(0, 1.33f, -0.02f));
        if (Spores is { } spores)
            u.Rigid("spine.003", Ball(spores, 0.042f, 0.075f, 0.036f, 10, 5), At(0f, 1.36f, 0.045f));
        Vector3[] collar = [new(0.025f, 1.47f, 0.07f), new(0.1f, 1.482f, 0.04f), new(0.18f, 1.475f, -0.03f)];
        u.Pair("spine.003", Tube(Material, collar, 0.017f, 6), Id);
        Shape scapula = Slab(Material, 0.012f, 0.004f,
            V(-0.04f, 0.06f), V(0.065f, 0.05f), V(0.005f, -0.085f));
        u.Pair("spine.003", scapula, At(0.085f, 1.4f, -0.13f));
    }

    private void Pelvis(UnitBuild u)
    {
        Shape ilium = Slab(Material, 0.014f, 0.005f,
            V(-0.05f, -0.04f), V(0.06f, -0.03f), V(0.075f, 0.05f), V(0.005f, 0.075f), V(-0.06f, 0.04f));
        u.Pair("hips", ilium.Moved(Rot(0, 62)), At(0.085f, 1f, -0.012f));
        u.Rigid("hips", Box(Material, 0.065f, 0.085f, 0.03f, 0.008f), At(0, 0.975f, -0.075f));
        Vector3[] pubis = [new(-0.075f, 0.93f, 0.03f), new(0, 0.905f, 0.07f), new(0.075f, 0.93f, 0.03f)];
        u.Rigid("hips", Tube(Material, pubis, 0.013f, 6), Id);
        Vector3[] belt =
        [
            new(-0.12f, 0.99f, -0.02f), new(-0.09f, 0.975f, 0.08f), new(0, 0.965f, 0.105f),
            new(0.09f, 0.975f, 0.08f), new(0.12f, 0.99f, -0.02f),
        ];
        u.Rigid("hips", Tube(Belt, belt, 0.016f, 6, 0.6f), Id);
        Shape flap = Slab(Loincloth, 0.008f, 0.002f, V(-0.075f, 0), V(0.075f, 0), V(0.07f, -0.2f),
            V(0.03f, -0.16f), V(0.0f, -0.27f), V(-0.035f, -0.18f), V(-0.07f, -0.24f));
        u.Soft(flap, At(0, 0.97f, 0.11f), "hips", "thigh.L", "thigh.R");
        u.Soft(flap, Rot(0, 180) * At(0, 0.97f, -0.1f), "hips", "thigh.L", "thigh.R");
    }

    private void Arms(UnitBuild u)
    {
        u.Pair("upper_arm.L", LongBone(Material,
            Hd(u, "upper_arm.L") + new Vector3(0.03f, 0, 0),
            Tl(u, "upper_arm.L") - new Vector3(0.018f, 0, 0), 0.024f), Id);
        foreach (float dz in new[] { -0.015f, 0.015f })
        {
            u.Pair("forearm.L", LongBone(Material,
                Hd(u, "forearm.L") + new Vector3(0.015f, 0, dz),
                Tl(u, "forearm.L") - new Vector3(0.006f, 0, dz * 0.4f), 0.0145f), Id);
        }
    }

    private void HandBones(UnitBuild u)
    {
        Vector3 wrist = Hd(u, "hand.L");
        u.Pair("hand.L", Box(Material, 0.034f, 0.026f, 0.052f, 0.009f), At(wrist + new Vector3(0.014f, 0, 0)));
        foreach (string f in Hands.Fingers)
        {
            Vector3 knuckle = Hd(u, $"{f}.01.L");
            Vector3 mid = wrist + new Vector3(0.026f, 0, (knuckle.Z - wrist.Z) * 0.5f);
            u.Pair("hand.L", Tube(Material, [mid, knuckle], [0.0085f, 0.0095f], 5), Id);
        }
        foreach (string f in Hands.Fingers.Append("thumb"))
        {
            for (int k = 1; k <= 3; k++)
            {
                string bone = $"{f}.0{k}.L";
                u.Pair(bone, Tube(Material, [Hd(u, bone), Tl(u, bone)], [0.0095f, 0.0075f], 5), Id);
                if (k == 3)
                {
                    var dir = Vector3.Normalize(Tl(u, bone) - Hd(u, bone));
                    u.Pair(bone, Spike(Material, 0.006f, 0.022f, 4)
                        .Moved(Matrix4x4.CreateFromQuaternion(Between(Vector3.UnitY, dir))), At(Tl(u, bone)));
                }
            }
        }
    }

    private void Legs(UnitBuild u)
    {
        u.Pair("thigh.L", LongBone(Material,
            Hd(u, "thigh.L") + new Vector3(0.012f, -0.03f, 0),
            Tl(u, "thigh.L") + new Vector3(0, 0.03f, 0), 0.028f), Id);
        u.Pair("shin.L", Ball(Material, 0.022f, 0.026f, 0.014f), At(Hd(u, "shin.L") + new Vector3(0, 0.0f, 0.04f)));
        u.Pair("shin.L", LongBone(Material,
            Hd(u, "shin.L") + new Vector3(0, -0.03f, 0.008f),
            Tl(u, "shin.L") + new Vector3(0, 0.035f, 0.005f), 0.022f), Id);
        u.Pair("shin.L", LongBone(Material,
            Hd(u, "shin.L") + new Vector3(0.026f, -0.04f, -0.012f),
            Tl(u, "shin.L") + new Vector3(0.024f, 0.05f, -0.012f), 0.011f), Id);
        u.Pair("foot.L", Box(Material, 0.05f, 0.045f, 0.07f, 0.01f),
            At(Hd(u, "foot.L") + new Vector3(0, -0.02f, -0.015f)));
        foreach (float dx in new[] { -0.02f, 0f, 0.02f })
        {
            u.Pair("foot.L", Tube(Material,
                [Hd(u, "foot.L") + new Vector3(dx, -0.02f, 0.02f), Hd(u, "toe.L") + new Vector3(dx * 1.3f, 0, 0)],
                [0.008f, 0.007f], 5), Id);
            u.Pair("toe.L", Tube(Material,
                [Hd(u, "toe.L") + new Vector3(dx * 1.3f, 0, 0),
                 Hd(u, "toe.L") + new Vector3(dx * 1.4f, -0.008f, 0.05f)],
                [0.007f, 0.004f], 5), Id);
        }
    }

    private static Vector3 Hd(UnitBuild u, string bone) => u.Rig.Head[u.Rig[bone]];

    private static Vector3 Tl(UnitBuild u, string bone) => u.Rig.Tail[u.Rig[bone]];
}
