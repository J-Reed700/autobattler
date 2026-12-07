using System.Numerics;
using AstralBreach.Art.Units.Profile;
using PixelForge.Palette;
using PixelForge.Sdf;
using PixelForge.Shading;
using static Kit;

/// <summary>
/// Bone Drone (<c>bone_drone</c>): a sharp Ossuary skeletal bio-spore crawler on <see cref="SpiderRig"/>. Six
/// wide-planted articulated dark-chitin and bleached-bone legs carry a segmented dark-chitin carapace laced with
/// ivory bone ribs and a raised veined toxic-lime bio-spore canister caged in curved bone arches, fronted by a
/// sculpted bone skull-drone mask with glowing toxic predator eyes and curved serrated mandibles. Escalates across
/// Standard, Elite, and Champion with bone-plated legs, flared spiked shoulder plates, swept skull-horns, twin flank
/// spore pods, giant serrated mandibles, wide bone wing-carapace plates, and twin dorsal glowing bio-spore chimneys.
/// </summary>
public static partial class Designs
{
    private static LegPlan BoneDroneLegs => new(
        [22f, 124f, -8f, 156f, -44f, 190f],
        Hip: V(0.24f, 0.34f),
        Knee: V(0.64f, 0.54f),
        Ankle: V(0.84f, 0.16f),
        Toe: V(0.90f, 0f));

    private static UnitBuild SporeSkitterer(Tier tier)
    {
        bool elite = tier >= Tier.Elite, champion = tier == Tier.Champion;
        var u = StyleBoneDrone(new UnitBuild(new SpiderRig(BoneDroneLegs, 0.34f, 0.78f), UnitFaction.Ossuary))
            .Standing(ProceduralRig.Idle, 0f)
            .Faced(-16f)
            .Scaled(0.96f * tier.Size());

        u.With(new JointedLegs
        {
            Femur = champion ? 0.060f : elite ? 0.054f : 0.046f,
            Tibia = champion ? 0.040f : elite ? 0.036f : 0.030f,
            Slot = MaterialSlot.Gunmetal,
            Armour = elite ? MaterialSlot.Bone : MaterialSlot.Armor,
            Trim = MaterialSlot.Bone,
        });
        AttachBoneDroneCarapace(u, elite, champion);
        AttachBoneDroneSporeCanister(u, elite, champion);
        AttachBoneDroneSkullHead(u, elite, champion);
        if (champion) AttachBoneDroneApexCrest(u);
        return u;
    }

    private static UnitBuild StyleBoneDrone(UnitBuild u)
    {
        var sporeRamp = new RampStyle(3, 0.24f, 0.06f, 6f, 1.25f);
        var limeRamp = new RampStyle(2, 0.14f, 0.06f, 6f, 1.20f);
        return u
            .Style(MaterialSlot.Abyss, SurfaceStyle.Matte(Rgb.FromHex("#09070e")))
            .Style(MaterialSlot.Hide, TwoTone.Of("#2c2232", 0.10f, 0.05f))
            .Style(MaterialSlot.Gunmetal, TwoTone.Of("#3b3344", 0.09f, 0.04f))
            .Style(MaterialSlot.Armor, TwoTone.Of("#584a5e", 0.10f, 0.05f))
            .Style(MaterialSlot.Plate, TwoTone.Of("#cfc4aa", 0.09f, 0.05f))
            .Style(MaterialSlot.Bone, TwoTone.Of("#efe6cc", 0.10f, 0.04f))
            .Style(MaterialSlot.Trim, TwoTone.Of("#7c6e82", 0.09f, 0.04f))
            .Style(MaterialSlot.Crystal, new SurfaceStyle(
                PaletteRamp.Create(Rgb.FromHex("#44c822"), sporeRamp), 0f, 1f, true))
            .Style(MaterialSlot.Energy, new SurfaceStyle(
                PaletteRamp.Create(Rgb.FromHex("#9cff4a"), limeRamp), 0f, 1f, true))
            .Glow(Rgb.FromHex("#88ee3a"))
            .Backdropped(Rgb.FromHex("#0c1c12"));
    }

    private static void AttachBoneDroneCarapace(UnitBuild u, bool elite, bool champion)
    {
        float g = champion ? 1.18f : elite ? 1.09f : 1f;
        Vector3[] trunk = [new(0f, 0.36f, -0.44f), new(0f, 0.39f, -0.10f), new(0f, 0.40f, 0.18f), new(0f, 0.36f, 0.38f)];
        u.Rigid("body", Shape.Sweep(MaterialSlot.Hide, trunk,
            [0.20f * g, 0.29f * g, 0.30f * g, 0.20f * g],
            [0.14f * g, 0.19f * g, 0.19f * g, 0.13f * g], 12, Vector3.UnitY), Id);

        // Segmented overlapping dark-chitin carapace plates with curved ivory bone spine-ribs!
        for (int k = 0; k < 3; k++)
        {
            float z = -0.14f + (k * 0.18f);
            float w = (0.26f + (k * 0.032f)) * g;
            float arch = (0.14f + (k * 0.016f)) * g;
            Vector2[] plate =
            [
                V(-w, 0f), V(-w * 0.76f, arch * 0.84f), V(0f, arch),
                V(w * 0.76f, arch * 0.84f), V(w, 0f), V(0f, 0.02f),
            ];
            u.Rigid("body", Slab(MaterialSlot.Armor, 0.17f, 0.024f, plate), At(0f, 0.41f, z));
            Vector3[] rib = [new(0.05f, 0.41f + (arch * 0.96f), z),
                new(w * 0.72f, 0.41f + (arch * 0.62f), z), new(w * 0.96f, 0.42f, z + 0.02f)];
            u.Pair("body", Tube(MaterialSlot.Bone, rib, [0.028f, 0.026f, 0.018f], 6), Id);
        }

        if (!elite) return;
        // Flared spiked bone shoulder guards + glowing lateral spore glands flanking the thorax.
        Matrix4x4 sh = ViewerFrame.On(u, "body", new Vector3(0f, 0.43f, 0.16f));
        Vector2[] guard = [V(0.22f, -0.05f), V(0.46f * g, 0.02f), V(0.42f * g, 0.20f), V(0.22f, 0.16f)];
        Symmetry.Pair(u, "body", [
            Slab(MaterialSlot.Plate, 0.14f, 0.016f, guard),
            Spike(MaterialSlot.Bone, 0.034f, 0.24f * g, 5).Moved(Rot(0f, 0f, -58f) * At(0.40f * g, 0.12f, 0.02f)),
            Ball(MaterialSlot.Energy, 0.068f * g, 9).Moved(At(0.32f * g, 0.04f, -0.10f)),
        ], Id, sh);
    }

    private static void AttachBoneDroneSporeCanister(UnitBuild u, bool elite, bool champion)
    {
        float m = champion ? 1.24f : elite ? 1.12f : 1f;
        Matrix4x4 back = ViewerFrame.On(u, "body", new Vector3(0f, 0.56f, -0.26f));

        // Swollen veined bio-spore canister rising proudly behind the thorax inside a dark chitin cradle!
        u.Rigid("body", Ball(MaterialSlot.Hide, 0.30f * m, 0.20f * m, 0.28f * m, 14, 7),
            At(0f, -0.06f, -0.04f) * back);
        u.Rigid("body", Ball(MaterialSlot.Crystal, 0.28f * m, 0.26f * m, 0.26f * m, 14, 8),
            At(0f, 0.10f * m, -0.04f) * back);
        u.Rigid("body", Ball(MaterialSlot.Energy, 0.17f * m, 0.16f * m, 0.17f * m, 10, 6),
            At(0f, 0.16f * m, 0.04f) * back);

        // Interlocking curved ivory bone ribs caging the glowing spore canister!
        Vector3[] outerRib =
        [
            new(0.08f * m, 0.34f * m, -0.02f),
            new(0.27f * m, 0.22f * m, 0.08f * m),
            new(0.31f * m, 0.02f, 0.04f),
            new(0.22f * m, -0.10f, -0.04f),
        ];
        Symmetry.Pair(u, "body", Tube(MaterialSlot.Bone, outerRib, [0.032f, 0.034f, 0.030f, 0.024f], 7), Id, back);
        Vector3[] innerRib =
        [
            new(0.05f * m, 0.36f * m, 0.04f),
            new(0.16f * m, 0.22f * m, 0.16f * m),
            new(0.18f * m, 0.02f, 0.16f * m),
        ];
        Symmetry.Pair(u, "body", Tube(MaterialSlot.Bone, innerRib, [0.028f, 0.028f, 0.022f], 6), Id, back);

        // Central bone dorsal spine rising from the top of the spore rib-cage.
        u.Rigid("body", Spike(MaterialSlot.Bone, 0.044f * m, (elite ? 0.26f : 0.16f) * m, 5),
            At(0f, 0.34f * m, -0.02f) * back);
        if (elite)
        {
            Symmetry.Pair(u, "body", Spike(MaterialSlot.Bone, 0.034f * m, 0.22f * m, 5)
                .Moved(Rot(0f, 0f, -34f) * At(0.20f * m, 0.28f * m, -0.02f)), Id, back);
        }
    }

    private static void AttachBoneDroneSkullHead(UnitBuild u, bool elite, bool champion)
    {
        Matrix4x4 frame = ViewerFrame.On(u, "body", new Vector3(0f, 0.39f, 0.42f));
        // Dark chitin cranium + unobstructed deep Abyss orbital cavity + sculpted ivory bone skull-drone brow!
        u.Rigid("body", Ball(MaterialSlot.Hide, 0.17f, 0.125f, 0.13f, 12, 7), frame);
        u.Rigid("body", Box(MaterialSlot.Abyss, 0.24f, 0.095f, 0.12f, 0.010f), At(0f, 0.01f, 0.09f) * frame);
        Vector2[] skullBrow =
        [
            V(-0.22f, 0.045f), V(-0.15f, 0.16f), V(0f, 0.21f), V(0.15f, 0.16f), V(0.22f, 0.045f),
            V(0.11f, 0.064f), V(0f, 0.042f), V(-0.11f, 0.064f),
        ];
        u.Rigid("body", Slab(MaterialSlot.Bone, 0.14f, 0.016f, skullBrow), At(0f, 0.022f, 0.045f) * frame);

        Vector3 eyeAt = Vector3.Transform(new Vector3(0f, 0.012f, 0.154f), frame);
        Vector3 eyeDir = Vector3.Normalize(Vector3.TransformNormal(Vector3.UnitZ, frame));
        var eyes = Faces.ScuttlerEyes(Vector3.Zero);
        u.Face("body", eyeAt, eyeDir, eyes.Marks[0].Draw);

        // Swept bone mandibles curving forward-down from the cheeks with glowing toxic tips!
        float s = champion ? 1.32f : elite ? 1.15f : 1f;
        Vector3[] mandible =
        [
            new(0.12f, -0.02f, 0.08f),
            new(0.24f * s, -0.05f, 0.20f * s),
            new(0.18f * s, -0.10f, 0.32f * s),
            new(0.06f * s, -0.12f, 0.36f * s),
        ];
        Symmetry.Pair(u, "body", [
            Tube(MaterialSlot.Bone, mandible, [0.036f * s, 0.032f * s, 0.024f * s, 0.010f], 7),
            Ball(MaterialSlot.Energy, 0.028f * s, 7).Moved(At(mandible[^1])),
        ], Id, frame);

        if (!elite) return;
        // Swept curved ivory skull-horns arcing cleanly above the brow!
        Vector3[] browHorn = [new(0.11f, 0.14f, 0.02f), new(0.22f * s, 0.24f * s, -0.02f), new(0.28f * s, 0.36f * s, -0.04f)];
        Symmetry.Pair(u, "body", Tube(MaterialSlot.Bone, browHorn, [0.030f, 0.024f, 0.010f], 6), Id, frame);
    }

    private static void AttachBoneDroneApexCrest(UnitBuild u)
    {
        // Champion: wide jagged bone carapace wing-plates + twin glowing dorsal bio-spore chimneys!
        Matrix4x4 crest = ViewerFrame.On(u, "body", new Vector3(0f, 0.54f, -0.12f), behind: 0.06f);
        Vector2[] wing =
        [
            V(0.14f, -0.04f), V(0.50f, 0.04f), V(0.66f, 0.34f),
            V(0.46f, 0.44f), V(0.26f, 0.26f), V(0.14f, 0.14f),
        ];
        Symmetry.Pair(u, "body", [
            Slab(MaterialSlot.Bone, 0.046f, 0.010f, wing),
            Spike(MaterialSlot.Bone, 0.036f, 0.28f, 5).Moved(Rot(0f, 0f, -46f) * At(0.46f, 0.22f, 0.01f)),
        ], Id, crest);

        // Twin glowing bio-spore chimney vents rising cleanly flanking the central bone spike!
        Vector3[] stack = [new(0.28f, 0.12f, -0.10f), new(0.40f, 0.38f, -0.14f), new(0.46f, 0.56f, -0.16f)];
        Symmetry.Pair(u, "body", [
            Tube(MaterialSlot.Armor, stack, [0.064f, 0.056f, 0.050f], 8),
            Torus.Of(MaterialSlot.Bone, 0.056f, 0.018f, 10, 5).Moved(Rot(0f, 0f, -18f) * At(stack[^1])),
            Ball(MaterialSlot.Energy, 0.072f, 9).Moved(At(stack[^1] + new Vector3(0.02f, 0.05f, 0.02f))),
        ], Id, crest);
    }
}
