using System.Numerics;
using AstralBreach.Art.Units.Profile;
using PixelForge.Palette;
using PixelForge.Sdf;
using PixelForge.Shading;
using static Kit;

/// <summary>
/// Brood Spark (<c>enemy_brood_spark</c>): a compact skittering Swarm-Flux bio-electric chitin crawler on
/// <see cref="InsectRig"/>. Features layered iridescent dark-teal carapace plates over six articulated legs, a
/// bulbous glowing violet-blue flux abdomen sac cinched in dark chitin ribs, swept bio-electric antennae, luminous
/// electric-cyan eyes beneath an armored brow, and curved spark-mandibles tipped with crackling cyan arcs. Elite adds
/// flared teal shoulder wings, armored legs, brow horns, twin flank spark-nodes, and an electric arc bridging the
/// mandibles; Champion erupts a towering bio-electric dorsal Tesla crest with twin horn-coils arcing cyan lightning
/// above a triple-sac violet flux core and massive flanged spark-mandibles.
/// </summary>
public static partial class Designs
{
    private static InsectPlan BroodSparkPlan => new()
    {
        Height = 0.27f,
        Tail = -0.68f,
        Waist = -0.14f,
        Chest = 0.22f,
        Neck = 0.42f,
        Snout = 0.64f,
        Span = 0.22f,
        Pairs = [(0.30f, 24f), (0.04f, 0f), (-0.22f, -24f)],
        Knee = V(0.32f, 0.30f),
        Ankle = V(0.50f, 0.08f),
        Toe = V(0.56f, 0f),
        Brow = new Vector3(0.10f, 0.34f, 0.56f),
        Feeler = new Vector3(0.14f, 0.46f, 0.66f),
    };

    /// <summary>Shared iridescent dark-teal chitin and crackling violet-cyan bio-electric palette for Swarm-Flux Brood.</summary>
    private static UnitBuild SwarmFluxPalette(UnitBuild u)
    {
        var cyanRamp = new RampStyle(3, 0.18f, 0.05f, 6f, 1.25f);
        var violetRamp = new RampStyle(3, 0.22f, 0.06f, 6f, 1.25f);
        return u
            .Style(MaterialSlot.Abyss, SurfaceStyle.Matte(Rgb.FromHex("#060912")))
            .Style(MaterialSlot.Hide, TwoTone.Of("#13262e", 0.10f, 0.05f))
            .Style(MaterialSlot.Gunmetal, TwoTone.Of("#1b303c", 0.09f, 0.04f))
            .Style(MaterialSlot.Armor, TwoTone.Of("#1e5462", 0.11f, 0.06f))
            .Style(MaterialSlot.Plate, TwoTone.Of("#3b8a96", 0.10f, 0.05f))
            .Style(MaterialSlot.Bone, TwoTone.Of("#b8e6ee", 0.09f, 0.04f))
            .Style(MaterialSlot.Trim, TwoTone.Of("#6848a8", 0.10f, 0.05f))
            .Style(MaterialSlot.Cloth, TwoTone.Of("#162c38", 0.09f, 0.04f))
            .Style(MaterialSlot.Crystal, new SurfaceStyle(
                PaletteRamp.Create(Rgb.FromHex("#a446ff"), violetRamp), 0f, 1f, true))
            .Style(MaterialSlot.Energy, new SurfaceStyle(
                PaletteRamp.Create(Rgb.FromHex("#3ce8ff"), cyanRamp), 0f, 1f, true))
            .Glow(Rgb.FromHex("#3ce8ff"))
            .Backdropped(Rgb.FromHex("#0b1824"));
    }

    private static UnitBuild EnemyBroodSpark(Tier tier)
    {
        bool elite = tier >= Tier.Elite, champion = tier == Tier.Champion;
        var u = SwarmFluxPalette(new UnitBuild(new InsectRig(BroodSparkPlan), UnitFaction.Ossuary))
            .Standing(ProceduralRig.Idle, 0f)
            .Faced(-24f)
            .Scaled(0.64f * tier.Size());

        u.With(new JointedLegs
        {
            Femur = elite ? 0.054f : 0.044f,
            Tibia = elite ? 0.038f : 0.030f,
            Slot = MaterialSlot.Gunmetal,
            Armour = elite ? MaterialSlot.Armor : null,
            Trim = elite ? MaterialSlot.Plate : null,
        });
        AttachBroodSparkCarapace(u, elite, champion);
        AttachBroodSparkAbdomen(u, elite, champion);
        AttachBroodSparkHead(u, elite, champion);
        if (champion) AttachBroodSparkTeslaCrest(u);
        return u;
    }

    private static void AttachBroodSparkCarapace(UnitBuild u, bool elite, bool champion)
    {
        float g = champion ? 1.16f : elite ? 1.08f : 1f;
        u.Rigid("body", Ball(MaterialSlot.Hide, 0.28f * g, 0.15f * g, 0.42f, 14, 7), At(0f, 0.27f, 0.02f));

        (string Bone, float Z, float W, float Arch, float Len)[] plates =
        [
            ("body", -0.02f, 0.32f * g, 0.18f * g, 0.26f),
            ("chest", 0.26f, 0.36f * g, 0.20f * g, 0.26f),
        ];
        foreach (var (bone, z, w, arch, len) in plates)
        {
            Vector2[] shell =
            [
                V(-w, 0f), V(-w * 0.76f, arch * 0.82f), V(0f, arch),
                V(w * 0.76f, arch * 0.82f), V(w, 0f), V(w * 0.64f, 0.02f),
                V(0f, 0.04f), V(-w * 0.64f, 0.02f),
            ];
            u.Rigid(bone, Slab(MaterialSlot.Armor, len, 0.026f, shell), At(0f, 0.29f, z));
            u.Rigid(bone, Box(MaterialSlot.Plate, w * 1.44f, 0.046f, len * 0.34f, 0.010f),
                At(0f, 0.29f + (arch * 0.74f), z - (len * 0.34f)));
        }

        if (!elite) return;
        Vector2[] wing = [V(0.18f, 0f), V(0.50f * g, -0.02f), V(0.45f * g, 0.14f), V(0.18f, 0.15f)];
        u.Pair("chest", Slab(MaterialSlot.Plate, 0.26f, 0.018f, wing).Moved(Rot(0f, -14f, 0f)),
            At(0.06f, 0.30f, 0.24f));
        u.Pair("chest", Spike(MaterialSlot.Bone, 0.028f, 0.18f * g, 5).Moved(Rot(24f, 0f, -54f)),
            At(0.39f * g, 0.37f, 0.26f));
    }

    private static void AttachBroodSparkAbdomen(UnitBuild u, bool elite, bool champion)
    {
        float m = champion ? 1.24f : elite ? 1.12f : 1f;
        // Swollen glowing violet-cyan bio-electric flux abdomen cinched in dark chitin bands.
        u.Rigid("abdomen", Ball(MaterialSlot.Crystal, 0.25f * m, 0.21f * m, 0.32f * m, 14, 8),
            At(0f, 0.35f, -0.44f));
        u.Rigid("abdomen", Ball(MaterialSlot.Energy, 0.14f * m, 0.12f * m, 0.14f * m, 10, 6),
            At(0f, 0.38f, -0.66f * m));
        for (int k = 0; k < 2; k++)
        {
            float z = -0.32f - (k * 0.18f);
            float r = (k == 0 ? 0.24f : 0.21f) * m;
            u.Rigid("abdomen", Torus.Of(MaterialSlot.Hide, r, 0.032f, 16, 6).Moved(Rot(82f)),
                At(0f, 0.35f, z));
        }

        if (!elite) return;
        u.Pair("body", Ball(MaterialSlot.Hide, 0.105f * m, 0.085f * m, 0.115f * m, 9, 5),
            At(0.28f * m, 0.34f, -0.14f));
        u.Pair("body", Ball(MaterialSlot.Energy, 0.086f * m, 0.088f * m, 0.102f * m, 9, 5),
            At(0.31f * m, 0.36f, -0.14f));
    }

    private static void AttachBroodSparkHead(UnitBuild u, bool elite, bool champion)
    {
        u.Rigid("head", Box(MaterialSlot.Hide, 0.32f, 0.18f, 0.22f, 0.024f), At(0f, 0.27f, 0.50f));
        u.Rigid("head", Box(MaterialSlot.Abyss, 0.28f, 0.145f, 0.16f, 0.010f), At(0f, 0.255f, 0.555f));
        Vector2[] brow =
        [
            V(-0.24f, 0f), V(-0.18f, 0.13f), V(0f, 0.17f), V(0.18f, 0.13f), V(0.24f, 0f),
            V(0.10f, 0.02f), V(0f, -0.01f), V(-0.10f, 0.02f),
        ];
        u.Rigid("head", Slab(MaterialSlot.Plate, 0.20f, 0.020f, brow), Rot(12f) * At(0f, 0.335f, 0.54f));
        u.With(Faces.BroodInsectEyes(new Vector3(0f, 0.298f, 0.642f)) with { Seat = Seat.On("head") });

        // Swept bio-electric antennae rising from the brow.
        float antH = champion ? 1.38f : elite ? 1.18f : 1f;
        Vector3[] feeler =
        [
            new(0.11f, 0.39f, 0.54f),
            new(0.20f * antH, 0.52f * antH, 0.44f),
            new(0.26f * antH, 0.62f * antH, 0.30f),
        ];
        u.Pair("head", Tube(MaterialSlot.Trim, feeler, [0.024f, 0.020f, 0.012f], 6), Id);
        u.Pair("head", Ball(MaterialSlot.Energy, 0.032f * antH, 8), At(feeler[^1]));

        AttachBroodSparkMandibles(u, elite, champion);
    }

    private static void AttachBroodSparkMandibles(UnitBuild u, bool elite, bool champion)
    {
        float reach = champion ? 1.34f : elite ? 1.15f : 1f;
        float thick = champion ? 1.24f : elite ? 1.12f : 1f;
        Vector3[] fang =
        [
            new(0.15f, 0.19f, 0.54f),
            new(0.27f * reach, 0.18f, 0.70f * reach),
            new(0.21f * reach, 0.19f, 0.85f * reach),
            new(0.08f * reach, 0.20f, 0.90f * reach),
        ];
        u.Pair("head", Tube(MaterialSlot.Bone, fang,
            [0.038f * thick, 0.034f * thick, 0.026f * thick, 0.010f], 7), Id);
        u.Pair("head", Ball(MaterialSlot.Energy, 0.030f * thick, 7), At(fang[^1]));

        if (!elite) return;
        // Crackling cyan bio-electric spark bolt jumping between mandible tips.
        Vector3 tip = fang[^1];
        Vector3[] arc =
        [
            new(-tip.X, tip.Y, tip.Z),
            new(-tip.X * 0.35f, tip.Y + 0.045f, tip.Z + 0.04f),
            new(tip.X * 0.35f, tip.Y - 0.02f, tip.Z + 0.03f),
            new(tip.X, tip.Y, tip.Z),
        ];
        u.Rigid("head", Tube(MaterialSlot.Energy, arc, [0.014f, 0.022f, 0.022f, 0.014f], 6), Id);
    }

    private static void AttachBroodSparkTeslaCrest(UnitBuild u)
    {
        // Towering dorsal bio-electric Tesla fin-crest + twin coil horns arcing cyan lightning over triple brood sacs.
        Vector2[] crest =
        [
            V(-0.46f, 0.42f), V(0.32f, 0.42f), V(0.20f, 0.72f), V(0.04f, 0.54f),
            V(-0.14f, 0.78f), V(-0.28f, 0.56f), V(-0.44f, 0.68f),
        ];
        u.Rigid("body", Slab(MaterialSlot.Plate, 0.056f, 0.012f, crest).Moved(Rot(0f, -90f, 0f)), Id);
        Vector2[] web = [V(-0.40f, 0.42f), V(0.26f, 0.42f), V(0.08f, 0.58f), V(-0.30f, 0.58f)];
        u.Rigid("body", Slab(MaterialSlot.Trim, 0.068f, 0.008f, web).Moved(Rot(0f, -90f, 0f)), Id);

        Vector3[] coil = [new(0.18f, 0.44f, -0.22f), new(0.34f, 0.66f, -0.24f), new(0.38f, 0.84f, -0.26f)];
        u.Pair("body", Tube(MaterialSlot.Armor, coil, [0.036f, 0.030f, 0.022f], 7), Id);
        u.Pair("body", Ball(MaterialSlot.Energy, 0.048f, 8), At(coil[^1]));

        Vector3 top = coil[^1];
        Vector3[] bolt =
        [
            new(-top.X, top.Y, top.Z),
            new(-0.12f, top.Y + 0.14f, top.Z),
            new(0.12f, top.Y - 0.04f, top.Z),
            new(top.X, top.Y, top.Z),
        ];
        u.Rigid("body", Tube(MaterialSlot.Energy, bolt, [0.016f, 0.028f, 0.028f, 0.016f], 6), Id);
        u.Pair("abdomen", Ball(MaterialSlot.Crystal, 0.125f, 10), At(0.24f, 0.48f, -0.46f));
    }
}
