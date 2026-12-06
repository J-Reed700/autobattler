using System.Numerics;
using AstralBreach.Art.Units.Profile;
using PixelForge.Palette;
using PixelForge.Sdf;
using PixelForge.Shading;
using static Kit;

/// <summary>
/// Void Tide-Spawn (<c>mythic_tide_spawn</c>): a skittering Leviathan Abyss crustacean/amphibious pack hunter on
/// <see cref="InsectRig"/>. Features a hunched deep-indigo armored crustacean carapace, six articulated legs,
/// oversized snapping abyssal pincers glowing bioluminescent teal-cyan and magenta, glowing cyan predator eyes
/// beneath the armored brow, and dorsal aquatic fin spines. Elite widens the spiked shoulder plates, armours the
/// legs, enlarges the jagged glowing rift-pincers, and raises twin brow horns; Champion erupts a towering flared
/// cyan-magenta abyssal sea-fan dorsal crest, massive crusher pincers, and bioluminescent flank light-nodes.
/// </summary>
public static partial class Designs
{
    private static InsectPlan TideSpawnPlan => new()
    {
        Height = 0.28f,
        Tail = -0.66f,
        Waist = -0.14f,
        Chest = 0.24f,
        Neck = 0.44f,
        Snout = 0.64f,
        Span = 0.24f,
        Pairs = [(0.30f, 24f), (0.04f, 0f), (-0.22f, -24f)],
        Knee = V(0.34f, 0.30f),
        Ankle = V(0.52f, 0.08f),
        Toe = V(0.58f, 0f),
        Brow = new Vector3(0.11f, 0.35f, 0.56f),
        Feeler = new Vector3(0.16f, 0.48f, 0.68f),
    };

    private static UnitBuild MythicTideSpawn(Tier tier)
    {
        bool elite = tier >= Tier.Elite, champion = tier == Tier.Champion;
        var cyanRamp = new RampStyle(3, 0.20f, 0.04f, 6f, 1.25f);
        var magentaRamp = new RampStyle(3, 0.22f, 0.04f, 6f, 1.25f);
        var u = new UnitBuild(new InsectRig(TideSpawnPlan), UnitFaction.Void)
            .Standing(ProceduralRig.Idle, 0f)
            .Faced(-24f)
            .Style(MaterialSlot.Hide, TwoTone.Of("#1a1c3a", 0.10f, 0.05f))
            .Style(MaterialSlot.Armor, TwoTone.Of("#2c3866", 0.10f, 0.05f))
            .Style(MaterialSlot.Plate, TwoTone.Of("#464278", 0.10f, 0.05f))
            .Style(MaterialSlot.Gunmetal, TwoTone.Of("#262b46", 0.09f, 0.04f))
            .Style(MaterialSlot.Bone, TwoTone.Of("#c8dce0", 0.10f, 0.04f))
            .Style(MaterialSlot.Abyss, SurfaceStyle.Matte(Rgb.FromHex("#070614")))
            .Style(MaterialSlot.Energy, new SurfaceStyle(
                PaletteRamp.Create(Rgb.FromHex("#28f0e8"), cyanRamp), 0f, 1f, true))
            .Style(MaterialSlot.Crystal, new SurfaceStyle(
                PaletteRamp.Create(Rgb.FromHex("#e838b8"), magentaRamp), 0f, 1f, true))
            .Glow(Rgb.FromHex("#28f0e8"))
            .Backdropped(Rgb.FromHex("#0e1026"))
            .Scaled(0.68f * tier.Size());

        u.With(new JointedLegs
        {
            Femur = elite ? 0.054f : 0.044f,
            Tibia = elite ? 0.038f : 0.030f,
            Slot = MaterialSlot.Gunmetal,
            Armour = elite ? MaterialSlot.Armor : null,
            Trim = elite ? MaterialSlot.Bone : null,
        });
        AttachTideSpawnCarapace(u, elite, champion);
        AttachTideSpawnHeadAndPincers(u, elite, champion);
        AttachTideSpawnFins(u, elite, champion);
        return u;
    }

    private static void AttachTideSpawnCarapace(UnitBuild u, bool elite, bool champion)
    {
        float g = champion ? 1.16f : elite ? 1.08f : 1f;
        u.Rigid("body", Ball(MaterialSlot.Hide, 0.30f * g, 0.16f * g, 0.44f, 14, 7), At(0f, 0.28f, -0.02f));
        u.Rigid("abdomen", Ball(MaterialSlot.Hide, 0.26f * g, 0.15f * g, 0.30f, 12, 7), At(0f, 0.29f, -0.40f));

        // Layered deep-indigo crustacean carapace segments with bioluminescent flank light-nodes.
        (string Bone, float Z, float W, float Arch, float Len)[] shells =
        [
            ("abdomen", -0.36f, 0.28f * g, 0.17f * g, 0.24f),
            ("body", -0.04f, 0.35f * g, 0.20f * g, 0.26f),
            ("chest", 0.28f, 0.40f * g, 0.22f * g, 0.28f),
        ];
        foreach (var (bone, z, w, arch, len) in shells)
        {
            Vector2[] plate =
            [
                V(-w, 0f), V(-w * 0.78f, arch * 0.84f), V(0f, arch),
                V(w * 0.78f, arch * 0.84f), V(w, 0f), V(w * 0.64f, 0.02f),
                V(0f, 0.04f), V(-w * 0.64f, 0.02f),
            ];
            u.Rigid(bone, Slab(MaterialSlot.Armor, len, 0.028f, plate), At(0f, 0.30f, z));
            u.Rigid(bone, Box(MaterialSlot.Plate, w * 1.48f, 0.048f, len * 0.34f, 0.010f),
                At(0f, 0.30f + (arch * 0.74f), z - (len * 0.36f)));
        }
        // Glowing bioluminescent cyan & magenta nodes along carapace flanks.
        u.Pair("body", Ball(MaterialSlot.Energy, 0.052f * g, 8), At(0.32f * g, 0.36f, -0.06f));
        u.Pair("abdomen", Ball(MaterialSlot.Crystal, 0.056f * g, 8), At(0.26f * g, 0.36f, -0.36f));

        if (!elite) return;
        // Flared spiky crustacean shoulder armor plates.
        Vector2[] wing = [V(0.22f, 0f), V(0.54f * g, -0.02f), V(0.48f * g, 0.14f), V(0.20f, 0.16f)];
        u.Pair("chest", Slab(MaterialSlot.Plate, 0.28f, 0.018f, wing).Moved(Rot(0f, -14f, 0f)),
            At(0.06f, 0.31f, 0.26f));
        u.Pair("chest", Spike(MaterialSlot.Bone, 0.032f, 0.20f * g, 5).Moved(Rot(20f, 0f, -54f)),
            At(0.42f * g, 0.38f, 0.28f));
    }

    private static void AttachTideSpawnHeadAndPincers(UnitBuild u, bool elite, bool champion)
    {
        // Armored crustacean brow overhanging a dark abyssal recess with glowing bioluminescent cyan eyes.
        u.Rigid("head", Box(MaterialSlot.Hide, 0.34f, 0.18f, 0.22f, 0.024f), At(0f, 0.28f, 0.50f));
        u.Rigid("head", Box(MaterialSlot.Abyss, 0.29f, 0.145f, 0.16f, 0.010f), At(0f, 0.26f, 0.56f));
        Vector2[] brow =
        [
            V(-0.25f, 0f), V(-0.18f, 0.13f), V(0f, 0.17f), V(0.18f, 0.13f), V(0.25f, 0f),
            V(0.11f, 0.02f), V(0f, -0.01f), V(-0.11f, 0.02f),
        ];
        u.Rigid("head", Slab(MaterialSlot.Armor, 0.22f, 0.020f, brow), Rot(12f) * At(0f, 0.34f, 0.54f));
        u.With(Faces.AbyssalEyes(new Vector3(0f, 0.302f, 0.646f)) with { Seat = Seat.On("head") });

        if (elite)
        {
            u.Pair("head", Spike(MaterialSlot.Bone, 0.030f, champion ? 0.26f : 0.18f, 5)
                .Moved(Rot(32f, 0f, -26f)), At(0.15f, 0.40f, 0.54f));
        }

        // Oversized snapping abyssal crab pincers extending forward-out from the chest with glowing inner edges.
        float reach = champion ? 1.32f : elite ? 1.15f : 1f;
        float thick = champion ? 1.24f : elite ? 1.12f : 1f;
        Vector3[] arm = [new(0.22f, 0.24f, 0.44f), new(0.42f * reach, 0.22f, 0.62f * reach),
            new(0.38f * reach, 0.22f, 0.80f * reach)];
        u.Pair("chest", Tube(MaterialSlot.Armor, arm, [0.068f * thick, 0.060f * thick, 0.056f * thick], 8), Id);

        // Outer crushing claw blade + inner snapping glowing cyan-magenta claw thumb with a clear V-snap gap.
        Vector3 wrist = arm[^1];
        Vector2[] outerClaw =
        [
            V(-0.04f, -0.06f), V(0.17f * reach, 0.04f), V(0.14f * reach, 0.30f * reach),
            V(-0.04f * reach, 0.38f * reach), V(-0.06f, 0.16f * reach),
        ];
        u.Pair("chest", Slab(MaterialSlot.Plate, 0.070f * thick, 0.016f, outerClaw)
            .Moved(Rot(72f, -22f, 0f) * At(wrist)), Id);
        u.Pair("chest", Spike(MaterialSlot.Energy, 0.038f * thick, 0.28f * reach, 5)
            .Moved(Rot(96f, 28f, 0f) * At(wrist + new Vector3(-0.05f, 0.03f, 0.05f))), Id);
        u.Pair("chest", Ball(MaterialSlot.Crystal, 0.050f * thick, 8), At(wrist + new Vector3(0.02f, 0.06f, 0.02f)));
    }

    private static void AttachTideSpawnFins(UnitBuild u, bool elite, bool champion)
    {
        // Bioluminescent dorsal aquatic fin crest rising along the back ridge.
        float finH = champion ? 1.48f : elite ? 1.18f : 0.86f;
        Vector2[] dorsal =
        [
            V(-0.46f, 0.40f), V(0.32f, 0.42f), V(0.20f, 0.42f + (0.26f * finH)),
            V(0.04f, 0.42f + (0.14f * finH)), V(-0.12f, 0.42f + (0.34f * finH)),
            V(-0.28f, 0.42f + (0.18f * finH)), V(-0.44f, 0.42f + (0.28f * finH)),
        ];
        u.Rigid("body", Slab(MaterialSlot.Energy, 0.044f, 0.010f, dorsal).Moved(Rot(0f, -90f, 0f)), Id);

        Vector2[] finRibs =
        [
            V(-0.42f, 0.40f), V(0.28f, 0.42f), V(0.14f, 0.42f + (0.16f * finH)),
            V(-0.12f, 0.42f + (0.22f * finH)), V(-0.36f, 0.42f + (0.16f * finH)),
        ];
        u.Rigid("body", Slab(MaterialSlot.Plate, 0.058f, 0.008f, finRibs).Moved(Rot(0f, -90f, 0f)), Id);

        if (!champion) return;
        // Champion flared lateral sea-fan fins glowing magenta & cyan behind the shoulders.
        Vector2[] sideFin =
        [
            V(0.22f, 0.40f), V(0.68f, 0.66f), V(0.56f, 0.86f), V(0.26f, 0.68f),
        ];
        u.Pair("body", Slab(MaterialSlot.Crystal, 0.046f, 0.010f, sideFin), At(0f, 0f, -0.14f));
        u.Pair("body", Tube(MaterialSlot.Bone,
            [new(0.24f, 0.42f, -0.12f), new(0.48f, 0.56f, -0.12f), new(0.64f, 0.66f, -0.12f)],
            [0.032f, 0.026f, 0.016f], 6), Id);
    }
}
