using System.Numerics;
using AstralBreach.Art.Units.Profile;
using PixelForge.Palette;
using PixelForge.Sdf;
using PixelForge.Shading;
using static Kit;

/// <summary>
/// Abyssal Hulker (<c>nether_abyssal_hulker</c>): a hulking, asymmetrical Act 5 Void Dimension abyssal crab-behemoth /
/// living-obsidian rift-golem on <see cref="SpiderRig"/>. A massive low-slung, hunched boulder-carapace body cracked
/// with glowing void fissures sits on four heavy armored crustacean limbs, featuring a sunken glowing furnace-maw
/// lined with razor pale-bone fangs and glinting brow eyes embedded directly into its broad craggy carapace front,
/// erupting dorsal magenta-and-cyan void-crystal clusters bursting through cracked obsidian plates along its back,
/// one enormous raised asymmetrical crystallized abyssal crusher-claw / volcanic pincer, and a smaller jagged rending
/// shard-claw on the opposite side. Escalates across Standard, Elite, and Champion with thicker layered obsidian
/// carapace armor, larger erupting dorsal crystal formations, a wider roaring furnace-maw, and a gargantuan blazing
/// crystallized crusher-claw.
/// </summary>
public static partial class Designs
{
    private static LegPlan AbyssalHulkerLegs => new(
        Angles: [36f, 144f, -38f, -142f],
        Hip: V(0.32f, 0.46f),
        Knee: V(0.62f, 0.50f),
        Ankle: V(0.78f, 0.20f),
        Toe: V(0.86f, 0f));

    private static UnitBuild NetherAbyssalHulker(Tier tier)
    {
        bool elite = tier >= Tier.Elite, champion = tier == Tier.Champion;
        var magRamp = new RampStyle(4, 0.22f, 0.05f, 7f, 1.25f);
        var cyanRamp = new RampStyle(3, 0.22f, 0.04f, 6f, 1.24f);
        var u = new UnitBuild(new SpiderRig(AbyssalHulkerLegs, hub: 0.46f, top: 1.28f), UnitFaction.Void)
            .Standing(ProceduralRig.Idle, 0f)
            .Faced(-16f)
            .Style(MaterialSlot.Gunmetal, TwoTone.Of("#151024", 0.10f, 0.04f))
            .Style(MaterialSlot.Hide, TwoTone.Of("#26193e", 0.10f, 0.05f))
            .Style(MaterialSlot.Armor, TwoTone.Of("#40276a", 0.11f, 0.05f))
            .Style(MaterialSlot.Plate, TwoTone.Of("#7a5aa4", 0.10f, 0.05f))
            .Style(MaterialSlot.Bone, TwoTone.Of("#e4dcf2", 0.10f, 0.04f))
            .Style(MaterialSlot.Trim, TwoTone.Of("#a854ff", 0.12f, 0.05f))
            .Style(MaterialSlot.Abyss, SurfaceStyle.Matte(Rgb.FromHex("#06030c")))
            .Style(MaterialSlot.Energy, new SurfaceStyle(
                PaletteRamp.Create(Rgb.FromHex("#ff2e93"), magRamp), 0f, 1f, true))
            .Style(MaterialSlot.Crystal, new SurfaceStyle(
                PaletteRamp.Create(Rgb.FromHex("#4cf4ff"), cyanRamp), 0f, 1f, true))
            .Glow(Rgb.FromHex("#ff2e93"))
            .Backdropped(Rgb.FromHex("#11071c"))
            .Scaled(1.12f * tier.Size());

        AttachHulkerCrustaceanLegs(u, elite, champion);
        AttachHulkerBoulderCarapace(u, elite, champion);
        AttachHulkerFurnaceMawAndEyes(u, elite, champion);
        AttachHulkerDorsalCrystals(u, elite, champion);
        AttachHulkerAsymmetricalClaws(u, elite, champion);
        return u;
    }

    private static void AttachHulkerCrustaceanLegs(UnitBuild u, bool elite, bool champion)
    {
        float g = champion ? 1.18f : elite ? 1.09f : 1f;
        // Heavy armored crustacean legs tapering down to sharp pale-bone crab-claws (never blunt marshmallows!).
        for (int k = 1; k <= 4; k++)
        {
            string thigh = LegBones.Thigh(k), shin = LegBones.Shin(k), foot = LegBones.Foot(k);
            Vector3 hip = u.Rig.Head[u.Rig[thigh]];
            Vector3 knee = u.Rig.Head[u.Rig[shin]];
            Vector3 ankle = u.Rig.Head[u.Rig[foot]];
            Vector3 toe = u.Rig.Tail[u.Rig[foot]];
            float side = knee.X >= 0f ? 1f : -1f;

            u.Rigid(thigh, Tube(MaterialSlot.Hide, [hip, knee], [0.108f * g, 0.098f * g], 8), Id);
            u.Rigid(thigh, Ball(MaterialSlot.Gunmetal, 0.125f * g, 0.105f * g, 0.125f * g, 9, 6), At(knee));
            u.Rigid(shin, Tube(MaterialSlot.Gunmetal, [knee, ankle], [0.094f * g, 0.068f * g], 8), Id);
            u.Rigid(foot, Tube(MaterialSlot.Armor, [ankle, toe], [0.068f * g, 0.026f], 7), Id);
            u.Rigid(foot, Spike(MaterialSlot.Bone, 0.036f * g, 0.10f * g, 5)
                .Moved(Rot(0f, 0f, -side * 155f)), At(ankle + new Vector3(side * 0.02f, -0.04f, 0f)));

            if (elite)
            {
                u.Rigid(shin, Spike(MaterialSlot.Bone, 0.044f * g, champion ? 0.24f : 0.17f, 5)
                    .Moved(Rot(0f, 0f, -side * 34f)), At(knee + new Vector3(side * 0.03f, 0.06f, 0f)));
            }
        }
    }

    private static void AttachHulkerBoulderCarapace(UnitBuild u, bool elite, bool champion)
    {
        float g = champion ? 1.14f : elite ? 1.07f : 1f;
        // Massive low-slung, hunched boulder-carapace body (NO neck, NO helmet!) cracked with glowing rift-fissures!
        u.Rigid("body", Ball(MaterialSlot.Hide, 0.56f * g, 0.44f * g, 0.52f * g, 16, 10), At(0f, 0.74f, -0.02f));

        // Layered cracked obsidian tectonic boulder-plates with glowing magenta fissures peeking right between them!
        Vector2[] upperDome =
        [
            V(-0.58f * g, 0f), V(-0.48f * g, 0.34f * g), V(-0.14f * g, 0.48f * g),
            V(0.18f * g, 0.46f * g), V(0.50f * g, 0.30f * g), V(0.60f * g, -0.02f),
            V(0.32f * g, 0.08f), V(0f, 0.12f), V(-0.32f * g, 0.08f),
        ];
        u.Rigid("body", Slab(MaterialSlot.Gunmetal, 0.58f * g, 0.034f, upperDome), Rot(-12f) * At(0f, 0.82f, -0.06f));
        u.Rigid("body", Slab(MaterialSlot.Armor, 0.50f * g, 0.024f,
            V(-0.44f * g, 0.06f), V(-0.30f * g, 0.34f * g), V(0.18f * g, 0.36f * g), V(0.44f * g, 0.10f)),
            Rot(-16f) * At(0f, 0.90f, -0.14f));

        // Glowing jagged magenta tectonic rift-cracks running visibly across the front-upper obsidian shell!
        Vector3[] fissureL = [new(-0.38f * g, 0.94f, 0.22f), new(-0.18f * g, 1.06f * g, 0.24f), new(-0.04f, 1.12f * g, 0.16f)];
        Vector3[] fissureR = [new(0.36f * g, 0.92f, 0.20f), new(0.18f * g, 1.04f * g, 0.24f), new(0.06f, 1.12f * g, 0.16f)];
        u.Rigid("body", Tube(MaterialSlot.Energy, fissureL, [0.026f, 0.032f, 0.024f], 6), Id);
        u.Rigid("body", Tube(MaterialSlot.Energy, fissureR, [0.024f, 0.030f, 0.022f], 6), Id);

        // Heavy overhanging craggy obsidian brow-plate shading the sunken carapace furnace-maw!
        Vector2[] brow =
        [
            V(-0.46f * g, 0f), V(-0.34f * g, 0.20f * g), V(0f, 0.24f * g), V(0.34f * g, 0.20f * g), V(0.46f * g, 0f),
            V(0.18f * g, 0.04f), V(0f, 0.01f), V(-0.18f * g, 0.04f),
        ];
        u.Rigid("body", Slab(MaterialSlot.Gunmetal, 0.28f * g, 0.024f, brow), Rot(16f) * At(0f, 0.88f, 0.36f * g));
        u.Rigid("body", Tube(MaterialSlot.Armor,
            [new(-0.40f * g, 0.94f, 0.44f * g), new(0f, 1.04f * g, 0.48f * g), new(0.40f * g, 0.94f, 0.44f * g)],
            [0.038f, 0.048f, 0.038f], 7), Id);

        if (elite)
        {
            u.Pair("body", Spike(MaterialSlot.Bone, 0.058f, champion ? 0.34f : 0.22f, 5)
                .Moved(Rot(24f, 0f, -34f)), At(0.36f * g, 1.02f, 0.24f));
        }
    }

    private static void AttachHulkerFurnaceMawAndEyes(UnitBuild u, bool elite, bool champion)
    {
        float g = champion ? 1.16f : elite ? 1.08f : 1f;
        Matrix4x4 front = At(0f, 0.68f, 0.44f * g);

        // Sunken Abyss furnace-maw embedded directly into the broad hunched carapace front!
        Vector2[] mawHole =
        [
            V(-0.32f * g, 0.08f * g), V(-0.22f * g, 0.17f * g), V(0f, 0.19f * g), V(0.22f * g, 0.17f * g),
            V(0.32f * g, 0.08f * g), V(0.24f * g, -0.15f * g), V(0f, -0.19f * g), V(-0.24f * g, -0.15f * g),
        ];
        Vector2[] furnaceGlow = mawHole.Select(p => p * 0.72f).ToArray();
        u.Rigid("body", Slab(MaterialSlot.Abyss, 0.18f, 0.016f, mawHole), front);
        u.Rigid("body", Slab(MaterialSlot.Energy, 0.10f, 0.010f, furnaceGlow), At(0f, 0f, 0.08f) * front);
        if (champion)
        {
            u.Rigid("body", Slab(MaterialSlot.Crystal, 0.08f, 0.008f, mawHole.Select(p => p * 0.42f).ToArray()),
                At(0f, 0f, 0.12f) * front);
        }

        // Heavy armored lower jaw rim + jagged interlocking upper & lower razor pale-bone fangs!
        u.Rigid("body", Tube(MaterialSlot.Armor,
            [new(-0.34f * g, 0.02f, 0.08f), new(-0.18f * g, -0.18f * g, 0.12f),
                new(0.18f * g, -0.18f * g, 0.12f), new(0.34f * g, 0.02f, 0.08f)],
            [0.056f, 0.068f, 0.068f, 0.056f], 7), front);
        foreach (float x in new[] { -0.22f, -0.11f, 0f, 0.11f, 0.22f })
        {
            float len = (MathF.Abs(x) < 0.05f ? 0.14f : 0.17f) * g;
            u.Rigid("body", Spike(MaterialSlot.Bone, 0.032f * g, len, 5).Moved(Rot(170f)),
                At(x * g, 0.17f * g, 0.13f) * front);
            if (MathF.Abs(x) > 0.04f)
            {
                u.Rigid("body", Spike(MaterialSlot.Bone, 0.030f * g, len * 0.90f, 5).Moved(Rot(12f)),
                    At(x * g * 0.92f, -0.15f * g, 0.14f) * front);
            }
        }

        // Glinting cyan/magenta predator brow eyes tucked menacingly under the craggy obsidian carapace brow!
        u.Pair("body", Ball(MaterialSlot.Abyss, 0.064f * g, 0.044f * g, 0.046f, 8, 5),
            At(0.18f * g, 0.92f, 0.48f * g));
        u.Pair("body", Slab(MaterialSlot.Crystal, 0.032f, 0.005f,
            V(-0.054f * g, 0.022f), V(0.050f * g, -0.018f), V(0.026f * g, -0.030f), V(-0.044f * g, 0f)),
            At(0.18f * g, 0.92f, 0.525f * g));
        if (elite)
        {
            u.Pair("body", Ball(MaterialSlot.Energy, 0.032f * g, 7), At(0.31f * g, 0.89f, 0.44f * g));
        }
    }

    private static void AttachHulkerDorsalCrystals(UnitBuild u, bool elite, bool champion)
    {
        float h = champion ? 1.56f : elite ? 1.28f : 1.04f;
        // Bold faceted dorsal void-crystal clusters erupting through cracked obsidian carapace craters!
        AttachCrystalSpire(u, At(0.04f, 1.12f, -0.08f), Rot(-10f, 8f, -6f), 0.115f, 0.50f * h, MaterialSlot.Energy);
        AttachCrystalSpire(u, At(-0.22f, 1.06f, -0.14f), Rot(-14f, 0f, 24f), 0.098f, 0.44f * h, MaterialSlot.Crystal);
        AttachCrystalSpire(u, At(0.28f, 1.02f, -0.12f), Rot(-12f, 0f, -26f), 0.094f, 0.38f * h, MaterialSlot.Energy);

        if (!elite) return;
        AttachCrystalSpire(u, At(-0.40f, 0.96f, 0.02f), Rot(-6f, 0f, 44f), 0.084f, 0.36f * h, MaterialSlot.Energy);
        AttachCrystalSpire(u, At(0.42f, 0.94f, -0.02f), Rot(-8f, 0f, -46f), 0.086f, 0.36f * h, MaterialSlot.Crystal);

        if (!champion) return;
        AttachCrystalSpire(u, At(-0.08f, 1.10f, -0.26f), Rot(-26f, 0f, 12f), 0.118f, 0.60f * h, MaterialSlot.Crystal);
        AttachCrystalSpire(u, At(0.18f, 1.08f, -0.24f), Rot(-24f, 0f, -18f), 0.108f, 0.54f * h, MaterialSlot.Energy);
    }

    private static void AttachCrystalSpire(
        UnitBuild u, Matrix4x4 pos, Matrix4x4 tilt, float r, float height, MaterialSlot slot)
    {
        Vector2[] crystal = [V(0f, 0f), V(r, height * 0.24f), V(r * 0.78f, height * 0.68f), V(0f, height)];
        u.Rigid("top", Shape.Lathe(MaterialSlot.Gunmetal, [V(0f, -0.04f), V(r * 1.24f, 0f), V(r * 0.92f, height * 0.26f), V(0f, height * 0.22f)],
            6, faceted: true), tilt * pos);
        u.Rigid("top", Shape.Lathe(slot, crystal, 5, faceted: true), tilt * pos);
    }

    private static void AttachHulkerAsymmetricalClaws(UnitBuild u, bool elite, bool champion)
    {
        float s = champion ? 1.22f : elite ? 1.12f : 1.02f;

        // ENORMOUS RAISED ASYMMETRICAL CRYSTALLIZED ABYSSAL CRUSHER-CLAW (+X, viewer-right kaiju pincer)!
        // Raised high & wide OUTWARD with wide-open serrated volcanic jaws so its silhouette is 100% iconic!
        Vector3 rSh = new(0.46f, 0.76f, 0.14f);
        Vector3 rEl = new(0.86f * s, 0.84f, 0.18f);
        Vector3 rWr = new(1.04f * s, 1.00f * s, 0.34f);
        u.Rigid("body", Ball(MaterialSlot.Gunmetal, 0.18f * s, 0.16f * s, 0.18f * s, 10, 6), At(rSh));
        u.Rigid("body", Tube(MaterialSlot.Hide, [rSh, rEl, rWr], [0.145f * s, 0.155f * s, 0.160f * s], 8), Id);
        u.Rigid("body", Ball(MaterialSlot.Armor, 0.175f * s, 10), At(rEl));
        u.Rigid("body", Spike(MaterialSlot.Bone, 0.048f * s, 0.24f * s, 5)
            .Moved(Rot(0f, 0f, -54f)), At(rEl + new Vector3(0.08f, 0.04f, 0f)));

        // Massive wide-open volcanic crusher pincer: huge arched obsidian upper dome + curved serrated lower jaw!
        Matrix4x4 claw = Rot(8f, -12f, 26f) * At(rWr);
        Vector2[] upperPincer =
        [
            V(-0.18f * s, -0.02f), V(-0.04f * s, 0.30f * s), V(0.30f * s, 0.44f * s),
            V(0.62f * s, 0.34f * s), V(0.72f * s, 0.10f * s), V(0.56f * s, 0.04f),
            V(0.34f * s, 0.18f * s), V(0.06f * s, 0.10f * s),
        ];
        Vector2[] lowerPincer =
        [
            V(-0.14f * s, -0.08f * s), V(0.16f * s, -0.14f * s), V(0.48f * s, -0.22f * s),
            V(0.62f * s, -0.08f * s), V(0.44f * s, -0.34f * s), V(0.12f * s, -0.36f * s),
            V(-0.14f * s, -0.24f * s),
        ];
        u.Rigid("body", Slab(MaterialSlot.Gunmetal, 0.26f * s, 0.026f, upperPincer), claw);
        u.Rigid("body", Slab(MaterialSlot.Armor, 0.28f * s, 0.016f,
            V(0.00f, 0.12f * s), V(0.28f * s, 0.36f * s), V(0.54f * s, 0.28f * s), V(0.62f * s, 0.12f * s), V(0.24f * s, 0.16f * s)), claw);
        u.Rigid("body", Slab(MaterialSlot.Gunmetal, 0.20f * s, 0.020f, lowerPincer), claw);

        // Glowing blazing magenta & cyan rift-veins + serrated pale-bone crusher fangs gleaming inside the open jaws!
        u.Rigid("body", Slab(MaterialSlot.Energy, 0.29f * s, 0.008f,
            V(0.08f * s, 0.18f * s), V(0.32f * s, 0.30f * s), V(0.54f * s, 0.22f * s), V(0.28f * s, 0.18f * s)), claw);
        u.Rigid("body", Slab(MaterialSlot.Crystal, 0.22f * s, 0.006f,
            V(0.14f * s, -0.26f * s), V(0.42f * s, -0.26f * s), V(0.54f * s, -0.14f * s), V(0.36f * s, -0.31f * s)), claw);
        foreach (float cx in new[] { 0.18f, 0.36f, 0.52f })
        {
            u.Rigid("body", Spike(MaterialSlot.Bone, 0.036f * s, 0.13f * s, 5).Moved(Rot(176f)),
                At(cx * s, 0.14f * s, 0f) * claw);
            u.Rigid("body", Spike(MaterialSlot.Bone, 0.032f * s, 0.12f * s, 5),
                At(cx * s, -0.20f * s, 0f) * claw);
        }

        // Erupting void-crystal barbs bursting straight out of the colossal crusher-claw's back!
        u.Rigid("body", Spike(MaterialSlot.Crystal, 0.056f * s, champion ? 0.42f : elite ? 0.30f : 0.20f, 5)
            .Moved(Rot(0f, 0f, -18f)), At(0.24f * s, 0.36f * s, 0f) * claw);
        if (elite)
        {
            u.Rigid("body", Spike(MaterialSlot.Energy, 0.050f * s, champion ? 0.34f : 0.22f, 5)
                .Moved(Rot(0f, 0f, -44f)), At(0.46f * s, 0.30f * s, 0f) * claw);
        }

        // SMALLER JAGGED RENDING SHARD-CLAW on the left (-X, viewer-left) for sharp asymmetrical silhouette!
        Vector3 lSh = new(-0.46f, 0.68f, 0.16f);
        Vector3 lEl = new(-0.74f * s, 0.60f, 0.26f);
        Vector3 lWr = new(-0.82f * s, 0.50f, 0.46f * s);
        u.Rigid("body", Tube(MaterialSlot.Hide, [lSh, lEl, lWr], [0.115f * s, 0.105f * s, 0.095f * s], 7), Id);
        u.Rigid("body", Ball(MaterialSlot.Armor, 0.115f * s, 8), At(lEl));
        Matrix4x4 shardClaw = Rot(14f, 18f, 18f) * At(lWr);
        Vector2[] shearTop = [V(0.06f, 0.04f), V(-0.18f * s, 0.14f * s), V(-0.46f * s, -0.02f), V(-0.16f * s, -0.04f)];
        Vector2[] shearBot = [V(0.04f, -0.04f), V(-0.16f * s, -0.14f * s), V(-0.38f * s, -0.22f * s), V(-0.10f * s, -0.18f * s)];
        u.Rigid("body", Slab(MaterialSlot.Gunmetal, 0.11f * s, 0.014f, shearTop), shardClaw);
        u.Rigid("body", Slab(MaterialSlot.Crystal, 0.065f * s, 0.008f, shearTop.Select(p => p * 0.92f).ToArray()),
            At(-0.04f, 0.02f, 0.02f) * shardClaw);
        u.Rigid("body", Slab(MaterialSlot.Bone, 0.09f * s, 0.010f, shearBot), shardClaw);
    }
}
