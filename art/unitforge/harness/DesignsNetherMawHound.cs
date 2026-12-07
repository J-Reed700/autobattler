using System.Numerics;
using AstralBreach.Art.Units.Profile;
using PixelForge.Palette;
using PixelForge.Sdf;
using PixelForge.Shading;
using static Kit;

/// <summary>
/// Chasm Hound (<c>nether_maw_hound</c>): a feral Act 5 Void Dimension abyssal predator on <see cref="BeastRig"/>.
/// Built with broad muscular hunched forelimbs, pitch-obsidian and deep-indigo void-flesh, a jagged pale-bone spine
/// ridge down its back and tail, and a wide gaping pale-fanged split-jaw maw blazing inside with eldritch magenta
/// void-fire. Elite bolts contoured obsidian skull-crest and jaw-plates onto the head, raises larger curved pale-bone
/// spine horns, straps spiked obsidian barding across the shoulders and flanks, and ignites crackling magenta-cyan
/// rift vents; Champion erupts with colossal curved dread-horns, armored obsidian rib-plates, flared split-jaw bone
/// mandibles, and a raging dorsal crest of magenta-and-cyan void-fire along its entire spine and whip-tail.
/// </summary>
public static partial class Designs
{
    private static (float Z, float Y, float W, float H)[] ChasmTorso =>
    [
        (-0.56f, 0.78f, 0.08f, 0.08f), (-0.48f, 0.78f, 0.14f, 0.13f), (-0.34f, 0.77f, 0.155f, 0.145f),
        (-0.16f, 0.78f, 0.13f, 0.12f), (0.02f, 0.79f, 0.17f, 0.20f), (0.18f, 0.79f, 0.21f, 0.28f),
        (0.32f, 0.82f, 0.195f, 0.26f), (0.45f, 0.86f, 0.15f, 0.19f), (0.52f, 0.90f, 0.11f, 0.13f),
    ];

    private static Vector3[] ChasmTail =>
    [
        new(0f, 0.82f, -0.50f), new(0f, 0.80f, -0.70f), new(0f, 0.74f, -0.88f),
        new(0f, 0.66f, -1.02f), new(0f, 0.60f, -1.12f),
    ];

    private static UnitBuild NetherMawHound(Tier tier)
    {
        bool elite = tier >= Tier.Elite, champion = tier == Tier.Champion;
        var magRamp = new RampStyle(4, 0.24f, 0.05f, 8f, 1.25f);
        var cyanRamp = new RampStyle(3, 0.22f, 0.04f, 6f, 1.25f);
        var u = new UnitBuild(new BeastRig(), UnitFaction.Void)
            .Standing("Idle", 0.2f)
            .Faced(-28f)
            .Bones(1.16f, 0.80f, "humerus.L", "humerus.R", "radius.L", "radius.R")
            .Bones(1.06f, 0.80f, "tibia.L", "tibia.R", "meta.L", "meta.R")
            .Bones(1f, 0.78f, "tail1", "tail2", "tail3", "tail4")
            .Bones(1.18f, 1.18f, "head", "jaw")
            .Tilt("neck1", -12f).Tilt("head", 6f).Tilt("jaw", 18f)
            .Style(MaterialSlot.Hide, TwoTone.Of("#24193a", 0.11f, 0.05f))
            .Style(MaterialSlot.Gunmetal, TwoTone.Of("#161124", 0.10f, 0.04f))
            .Style(MaterialSlot.Armor, TwoTone.Of("#4a2c70", 0.11f, 0.05f))
            .Style(MaterialSlot.Plate, TwoTone.Of("#7a58a8", 0.10f, 0.05f))
            .Style(MaterialSlot.Bone, TwoTone.Of("#dcd4e8", 0.10f, 0.04f))
            .Style(MaterialSlot.Trim, TwoTone.Of("#b45cff", 0.12f, 0.05f))
            .Style(MaterialSlot.Abyss, SurfaceStyle.Matte(Rgb.FromHex("#07040d")))
            .Style(MaterialSlot.Energy, new SurfaceStyle(
                PaletteRamp.Create(Rgb.FromHex("#ff2e93"), magRamp), 0f, 1f, true))
            .Style(MaterialSlot.Crystal, new SurfaceStyle(
                PaletteRamp.Create(Rgb.FromHex("#4ef2ff"), cyanRamp), 0f, 1f, true))
            .Glow(Rgb.FromHex("#ff2e93"))
            .Backdropped(Rgb.FromHex("#12081c"))
            .Scaled(1.04f * tier.Size());

        AttachChasmHoundBodyAndLegs(u, elite, champion);
        AttachChasmHoundMawHead(u, elite, champion);
        AttachChasmHoundSpineAndEnergy(u, elite, champion);
        if (elite) AttachChasmHoundBarding(u, champion);
        return u;
    }

    private static void AttachChasmHoundBodyAndLegs(UnitBuild u, bool elite, bool champion)
    {
        float g = champion ? 1.14f : elite ? 1.07f : 1f;
        Vector3[] trunkPath = [.. ChasmTorso.Select(s => new Vector3(0f, s.Y, s.Z))];
        u.Soft(Shape.Sweep(MaterialSlot.Hide, trunkPath, [.. ChasmTorso.Select(s => s.W * g)],
            [.. ChasmTorso.Select(s => s.H * g)], 14, Vector3.UnitY), Id, "pelvis", "spine1", "spine2", "chest");
        Vector3[] neck = [new(0f, 0.86f, 0.36f), new(0f, 0.94f, 0.48f), new(0f, 1.00f, 0.58f), new(0f, 1.03f, 0.65f)];
        u.Soft(Shape.Sweep(MaterialSlot.Hide, neck, [0.16f * g, 0.135f * g, 0.115f, 0.105f],
            [0.20f * g, 0.16f * g, 0.125f, 0.11f], 12, Vector3.UnitY), Id, "chest", "neck1", "neck2", "head");
        u.Soft(Tube(MaterialSlot.Hide, ChasmTail, [0.062f, 0.050f, 0.040f, 0.030f, 0.020f], 8),
            Id, "pelvis", "tail1", "tail2", "tail3", "tail4");

        Vector3[] fore =
        [
            new(0.12f, 0.90f, 0.31f), new(0.16f, 0.70f, 0.41f), new(0.155f, 0.46f, 0.32f),
            new(0.145f, 0.27f, 0.32f), new(0.145f, 0.10f, 0.34f),
        ];
        u.SoftPair(Tube(MaterialSlot.Hide, fore, [0.132f * g, 0.112f * g, 0.074f * g, 0.052f, 0.044f], 10),
            Id, "scap.L", "humerus.L", "radius.L", "fpaw.L");
        Vector3[] hind =
        [
            new(0.10f, 0.86f, -0.42f), new(0.13f, 0.68f, -0.33f), new(0.14f, 0.50f, -0.26f),
            new(0.14f, 0.25f, -0.45f), new(0.135f, 0.08f, -0.41f),
        ];
        u.SoftPair(Tube(MaterialSlot.Hide, hind, [0.140f * g, 0.118f * g, 0.070f, 0.046f, 0.040f], 10),
            Id, "femur.L", "tibia.L", "meta.L", "hpaw.L");
        u.Pair("fpaw.L", Ball(MaterialSlot.Gunmetal, 0.074f, 0.046f, 0.090f, 9, 5), At(0.145f, 0.052f, 0.38f));
        u.Pair("hpaw.L", Ball(MaterialSlot.Gunmetal, 0.066f, 0.042f, 0.082f, 9, 5), At(0.135f, 0.048f, -0.36f));
        foreach (float dx in new[] { -0.028f, 0f, 0.028f })
        {
            u.Pair("fpaw.L", Spike(MaterialSlot.Bone, 0.012f, 0.058f, 4).Moved(Rot(112f)),
                At(0.145f + dx, 0.040f, 0.44f));
            u.Pair("hpaw.L", Spike(MaterialSlot.Bone, 0.010f, 0.046f, 4).Moved(Rot(112f)),
                At(0.135f + dx, 0.036f, -0.30f));
        }
    }

    private static void AttachChasmHoundMawHead(UnitBuild u, bool elite, bool champion)
    {
        // Sculpted abyssal split-jaw maw with wide open jaws revealing a blazing magenta void-fire furnace throat!
        u.Rigid("head", Ball(MaterialSlot.Hide, 0.115f, 0.098f, 0.118f, 12, 7), At(0f, 1.03f, 0.64f));
        Vector3[] snout = [new(0f, 1.028f, 0.69f), new(0f, 1.015f, 0.80f), new(0f, 1.005f, 0.89f), new(0f, 1.00f, 0.94f)];
        u.Rigid("head", Shape.Sweep(MaterialSlot.Hide, snout, [0.086f, 0.074f, 0.062f, 0.048f],
            [0.050f, 0.042f, 0.036f, 0.026f], 10, Vector3.UnitY), Id);

        // Dark Abyss oral cavity packed with a huge glowing magenta void-fire tongue/throat clearly visible in profile.
        u.Rigid("head", Box(MaterialSlot.Abyss, 0.110f, 0.110f, 0.18f, 0.012f), At(0f, 0.948f, 0.76f));
        u.Rigid("head", Ball(MaterialSlot.Energy, 0.072f, 0.062f, 0.105f, 10, 6), At(0f, 0.948f, 0.84f));
        u.Pair("head", Spike(MaterialSlot.Bone, 0.018f, 0.088f, 5).Moved(Rot(168f)), At(0.046f, 0.976f, 0.92f));
        u.Pair("head", Spike(MaterialSlot.Bone, 0.015f, 0.068f, 5).Moved(Rot(170f)), At(0.056f, 0.976f, 0.85f));
        u.Pair("head", Spike(MaterialSlot.Bone, 0.014f, 0.056f, 5).Moved(Rot(170f)), At(0.060f, 0.978f, 0.78f));

        // Wide split-jaw lower mandibles dropped open so the glowing magenta maw fire blazes out between the fangs!
        float flare = champion ? 0.062f : elite ? 0.052f : 0.044f;
        Vector3[] mand = [new(0.032f, 0.930f, 0.68f), new(flare, 0.905f, 0.79f), new(flare * 1.15f, 0.888f, 0.91f)];
        u.Pair("jaw", Tube(MaterialSlot.Hide, mand, [0.042f, 0.036f, 0.026f], 7), Id);
        u.Pair("jaw", Spike(MaterialSlot.Bone, 0.018f, 0.076f, 5).Moved(Rot(-14f, 0f, -12f)),
            At(flare * 1.12f, 0.905f, 0.90f));
        u.Pair("jaw", Spike(MaterialSlot.Bone, 0.015f, 0.058f, 5).Moved(Rot(-14f, 0f, -10f)),
            At(flare * 0.98f, 0.912f, 0.82f));
        u.Rigid("jaw", Ball(MaterialSlot.Energy, 0.056f, 0.038f, 0.088f, 9, 5), At(0f, 0.918f, 0.83f));

        u.With(Faces.NetherMawHoundEyes());
        AttachChasmHoundHornsAndJawPlate(u, elite, champion);
    }

    private static void AttachChasmHoundHornsAndJawPlate(UnitBuild u, bool elite, bool champion)
    {
        float h = champion ? 1.62f : elite ? 1.32f : 0.94f;
        Vector3[] horn =
        [
            new(0.062f, 1.075f, 0.66f), new(0.11f * h, 1.13f + (0.04f * h), 0.56f),
            new(0.15f * h, 1.20f + (0.08f * h), 0.44f), new(0.13f * h, 1.28f + (0.14f * h), 0.34f),
        ];
        u.Pair("head", Tube(MaterialSlot.Bone, horn, [0.036f, 0.030f * h, 0.022f * h, 0.012f], 7), Id);

        if (!elite) return;
        // Sleek swept obsidian snout-plate & armored jaw-plates hugging the skull (never a flat box cap!).
        Vector3[] crest = [new(0f, 1.08f, 0.62f), new(0f, 1.062f, 0.74f), new(0f, 1.042f, 0.86f), new(0f, 1.028f, 0.93f)];
        u.Rigid("head", Shape.Sweep(MaterialSlot.Armor, crest, [0.095f, 0.082f, 0.064f, 0.044f],
            [0.032f, 0.028f, 0.024f, 0.016f], 8, Vector3.UnitY), Id);
        u.Pair("jaw", Slab(MaterialSlot.Armor, 0.032f, 0.008f,
            V(-0.02f, -0.02f), V(0.20f, -0.03f), V(0.24f, 0.035f), V(0.02f, 0.035f))
            .Moved(Rot(0f, 90f, 0f)), At(0.072f, 0.90f, 0.72f));
        if (!champion) return;
        u.Pair("jaw", Spike(MaterialSlot.Bone, 0.024f, 0.15f, 5).Moved(Rot(42f, 0f, -38f)),
            At(0.085f, 0.90f, 0.84f));
    }

    private static void AttachChasmHoundSpineAndEnergy(UnitBuild u, bool elite, bool champion)
    {
        float spineScale = champion ? 1.65f : elite ? 1.35f : 1f;
        (string Bone, float Z, float Y, float Len)[] spines =
        [
            ("neck2", 0.52f, 1.12f, 0.14f), ("neck1", 0.42f, 1.09f, 0.17f), ("chest", 0.28f, 1.08f, 0.20f),
            ("chest", 0.14f, 1.06f, 0.18f), ("spine2", 0.00f, 1.00f, 0.16f),
            ("spine1", -0.18f, 0.92f, 0.14f), ("pelvis", -0.36f, 0.92f, 0.13f),
        ];
        foreach (var (bone, z, y, len) in spines)
        {
            u.Rigid(bone, Spike(MaterialSlot.Bone, 0.028f * (elite ? 1.15f : 1f), len * spineScale, 5)
                .Moved(Rot(-44f)), At(0f, y, z));
        }
        u.Rigid("tail4", Spike(MaterialSlot.Bone, 0.028f, elite ? 0.18f : 0.12f, 5).Moved(Rot(-110f)),
            At(0f, 0.60f, -1.12f));

        if (!elite) return;
        float fireScale = champion ? 1.52f : 1.12f;
        float[] heights = [0.16f, 0.21f, 0.15f, 0.19f, 0.14f, 0.17f];
        for (int k = 0; k < 6; k++)
        {
            float z = 0.42f - (k * 0.15f);
            float y = k < 3 ? 1.05f : 0.94f;
            string bone = k < 2 ? "chest" : k < 4 ? "spine2" : "pelvis";
            MaterialSlot slot = k % 3 == 2 ? MaterialSlot.Crystal : MaterialSlot.Energy;
            u.Rigid(bone, Flame(slot, new Vector3(0f, y, z), new Vector3(0f, 1f, -0.85f), -Vector3.UnitZ,
                heights[k] * fireScale, 0.044f * (champion ? 1.24f : 1f)), Id);
        }
    }

    private static void AttachChasmHoundBarding(UnitBuild u, bool champion)
    {
        u.Pair("chest", Slab(MaterialSlot.Armor, 0.055f, 0.012f,
            V(-0.14f, -0.06f), V(0.16f, -0.08f), V(0.20f, 0.12f), V(-0.10f, 0.14f))
            .Moved(Rot(0f, 90f, 0f)), At(0.21f, 0.86f, 0.24f));
        u.Pair("chest", Spike(MaterialSlot.Bone, 0.032f, champion ? 0.26f : 0.18f, 5)
            .Moved(Rot(-24f, 0f, -52f)), At(0.22f, 0.94f, 0.28f));
        u.Pair("chest", Box(MaterialSlot.Energy, 0.032f, 0.14f, 0.048f, 0.006f), At(0.215f, 0.84f, 0.20f));
        if (!champion) return;
        u.Pair("pelvis", Slab(MaterialSlot.Gunmetal, 0.052f, 0.012f,
            V(-0.14f, -0.06f), V(0.14f, -0.06f), V(0.16f, 0.12f), V(-0.12f, 0.12f))
            .Moved(Rot(0f, 90f, 0f)), At(0.16f, 0.82f, -0.34f));
        u.Pair("pelvis", Spike(MaterialSlot.Bone, 0.028f, 0.20f, 5).Moved(Rot(-30f, 0f, -48f)),
            At(0.17f, 0.88f, -0.36f));
        u.Rigid("tail3", Flame(MaterialSlot.Energy, new Vector3(0f, 0.72f, -0.94f),
            new Vector3(0f, 1f, -1.2f), -Vector3.UnitZ, 0.22f, 0.054f), Id);
    }
}
