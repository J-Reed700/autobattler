using System.Numerics;
using AstralBreach.Art.Units.Profile;
using PixelForge.Palette;
using PixelForge.Sdf;
using PixelForge.Shading;
using static Kit;

/// <summary>
/// Risen Ghoul (<c>mythic_risen_ghoul</c>): a hunched, feral Arch-Lich Court undead swarmer on <c>Ual</c>.
/// Features a pale gray-green gaunt corpse frame, exposed jagged ivory ribs over a dark chest cavity, tattered
/// dark-violet grave-wrappings, oversized wicked bone-iron claws on both lunging hands, and a horrific gaunt ghoul
/// skull with huge hollow sockets, manic staring toxic-green pinprick eyes, and a wide unhinged needle-fanged jaw
/// dripping necrotic bile. Elite sprouts crooked cranial bone-shards, jagged dorsal spines, rusted iron wrist shackles,
/// grave-cloth shoulder rags, and longer venom-tipped claws; Champion erupts a towering arched necromantic rib-cage
/// spine rack glowing with emerald soul-fire, a jagged broken iron brow-shackle crown, and massive blazing talon-scythes.
/// </summary>
public static partial class Designs
{
    private static UnitBuild MythicRisenGhoul(Tier tier)
    {
        bool elite = tier >= Tier.Elite, champion = tier == Tier.Champion;
        var greenRamp = new RampStyle(4, 0.28f, 0.05f, 8f, 1.25f);
        var u = new UnitBuild(Ual, UnitFaction.Ossuary)
            .Standing("Idle_Loop", 0.3f)
            .Body(["head"], ("M_Main", MaterialSlot.Skin), ("M_Joints", MaterialSlot.Hide))
            .Paint(MaterialSlot.Hide, "foot.L", "foot.R", "toe.L", "toe.R")
            .Bones(0.84f, 0.96f, "spine.001", "spine.002", "spine.003")
            .Bones(0.86f, 1.12f, "upper_arm.L", "upper_arm.R", "forearm.L", "forearm.R")
            .Bones(1.20f, 1.20f, [.. Hands.Of("hand.L"), .. Hands.Of("hand.R")])
            .Bones(0.86f, 0.92f, "thigh.L", "thigh.R", "shin.L", "shin.R")
            .Tilt("spine.001", 12f).Tilt("spine.002", 18f).Tilt("spine.003", 14f)
            .Style(MaterialSlot.Skin, TwoTone.Of("#8c9e84", 0.11f, 0.05f))
            .Style(MaterialSlot.Bone, TwoTone.Of("#e2d8be", 0.10f, 0.04f))
            .Style(MaterialSlot.Cloth, TwoTone.Of("#322642", 0.10f, 0.04f))
            .Style(MaterialSlot.Hide, TwoTone.Of("#50445a", 0.09f, 0.04f))
            .Style(MaterialSlot.Gunmetal, TwoTone.Of("#545260", 0.09f, 0.04f))
            .Style(MaterialSlot.Armor, TwoTone.Of("#463858", 0.10f, 0.05f))
            .Style(MaterialSlot.Abyss, SurfaceStyle.Matte(Rgb.FromHex("#0c0a12")))
            .Style(MaterialSlot.Energy, new SurfaceStyle(
                PaletteRamp.Create(Rgb.FromHex("#5eff72"), greenRamp), 0f, 1f, true))
            .Glow(Rgb.FromHex("#5eff72"))
            .Backdropped(Rgb.FromHex("#141a24"))
            .Scaled(0.88f * tier.Size());

        TokenStance.Square(u, knees: 42f, headOn: true);
        PoseGhoulClaws(u);
        AttachGhoulTorsoAndWraps(u, elite, champion);
        AttachGhoulHead(u, elite, champion);
        AttachGhoulClaws(u, elite, champion);
        return u;
    }

    private static void PoseGhoulClaws(UnitBuild u)
    {
        Posing.Mirror(u, ".R", "spine.003", "shoulder");
        Vector3 chest = (Limbs.Head(u, "upper_arm.L") + Limbs.Head(u, "upper_arm.R")) * 0.5f;
        foreach (float side in new[] { 1f, -1f })
        {
            string arm = side > 0f ? ".L" : ".R";
            Vector3 sh = Limbs.Head(u, "upper_arm" + arm);
            float lift = ScreenPlane.Lift(u, sh - chest);
            Vector3 fist = sh + ScreenPlane.Mirrored(u, side, 0.34f, -0.34f + lift)
                + (ScreenPlane.Toward(u) * 0.28f);
            Limbs.Reach(u, arm, fist, ScreenPlane.Mirrored(u, side, 0.56f, -0.45f));
            Hands.Curl(u, "hand" + arm, 48f);
        }
    }

    private static void AttachGhoulTorsoAndWraps(UnitBuild u, bool elite, bool champion)
    {
        // Exposed jagged ivory ribcage seated cleanly below the jutting jaw so the mandible outline stays crisp!
        Matrix4x4 chest = Symmetry.ChestFrame(u, 1.17f, 0.06f);
        u.Rigid("spine.003", Box(MaterialSlot.Abyss, 0.22f, 0.25f, 0.10f, 0.014f), chest);
        foreach (float ry in new[] { 0.075f, 0f, -0.075f })
        {
            Shape rib = Tube(MaterialSlot.Bone,
                [new(0.02f, ry, 0.055f), new(0.11f, ry + 0.01f, 0.045f), new(0.16f, ry - 0.02f, -0.02f)],
                [0.018f, 0.020f, 0.018f], 6);
            Symmetry.Pair(u, "spine.003", rib, Id, chest);
        }

        // Tattered dark-violet grave-wrappings hanging from waist.
        u.With(new ScallopedSkirt
        {
            Cloth = MaterialSlot.Cloth, Belt = MaterialSlot.Hide,
            Hem = 0.42f, Apron = 0.65f, Flare = elite ? 1.26f : 1.12f,
        });

        if (elite) AttachGhoulBackUpgrades(u, champion);
    }

    private static void AttachGhoulBackUpgrades(UnitBuild u, bool champion)
    {
        u.With(new Capelet { Cloth = MaterialSlot.Cloth, Trim = MaterialSlot.Bone });
        Matrix4x4 back = Symmetry.ChestFrame(u, 1.44f, -0.10f);
        Symmetry.Pair(u, "spine.003", [
            Spike(MaterialSlot.Bone, 0.036f, 0.26f, 5).Moved(Rot(-24f, 0f, -26f) * At(0.18f, 0.06f, 0f)),
            Spike(MaterialSlot.Bone, 0.030f, 0.20f, 5).Moved(Rot(-28f, 0f, -44f) * At(0.25f, 0.0f, 0f)),
        ], Id, back);
        if (!champion) return;
        Matrix4x4 rack = Symmetry.ChestFrame(u, 1.48f, -0.14f);
        Vector3[] ribArch = new Curve(
            new(0.16f, -0.02f, 0f), new(0.42f, 0.16f, -0.04f),
            new(0.40f, 0.44f, -0.02f), new(0.18f, 0.56f, 0.02f)).Path(6);
        Symmetry.Pair(u, "spine.003", [
            Tube(MaterialSlot.Bone, ribArch, [0.044f, 0.038f, 0.032f, 0.026f, 0.018f, 0.012f], 7),
            Ball(MaterialSlot.Energy, 0.048f, 8).Moved(At(ribArch[^1])),
        ], Id, rack);
        u.Rigid("spine.003", Flame(MaterialSlot.Energy, new Vector3(0f, 0.10f, 0f),
            new Vector3(0f, 1f, -0.10f), Vector3.UnitZ, 0.44f, 0.095f), rack);
        u.With(new Cape
        {
            Cloth = MaterialSlot.Cloth, Trim = MaterialSlot.Bone, Collar = false,
            Hem = 0.24f, Torn = true, Flare = 1.62f,
        });
    }

    private static void AttachGhoulHead(UnitBuild u, bool elite, bool champion)
    {
        float g = champion ? 1.24f : elite ? 1.18f : 1.14f;
        // Pulled cleanly forward & up from the hunched ribcage so PixelForge's silhouette outline wraps the entire jaw!
        Matrix4x4 head = ViewerFrame.On(u, "head", new Vector3(0f, 1.76f, 0.14f));

        // Gaunt, skeletal undead cranium with low furrowed brow & jutting cheekbones (no smooth tall forehead).
        Vector2[] gauntSkull =
        [
            V(-0.145f * g, 0.045f * g), V(-0.105f * g, 0.112f * g), V(0f, 0.126f * g),
            V(0.105f * g, 0.112f * g), V(0.145f * g, 0.045f * g), V(0.160f * g, -0.015f * g),
            V(0.112f * g, -0.055f * g), V(-0.112f * g, -0.055f * g), V(-0.160f * g, -0.015f * g),
        ];
        u.Rigid("head", Slab(MaterialSlot.Skin, 0.18f * g, 0.020f, gauntSkull), head);
        // Upper skull face plate in Skin sized for the wide hollow-socket stamp.
        u.Rigid("head", Box(MaterialSlot.Skin, 0.230f * g, 0.135f * g, 0.11f * g, 0.016f),
            At(0f, 0.032f * g, 0.072f * g) * head);
        // Exposed pale bone skull-brow crack & sharp gaunt cheekbones.
        u.Rigid("head", Box(MaterialSlot.Bone, 0.145f * g, 0.022f * g, 0.065f * g, 0.006f),
            Rot(0f, 0f, 6f) * At(-0.015f * g, 0.105f * g, 0.075f * g) * head);
        Symmetry.Pair(u, "head", [
            Box(MaterialSlot.Bone, 0.048f * g, 0.032f * g, 0.085f * g, 0.008f)
                .Moved(Rot(0f, 0f, -18f) * At(0.128f * g, -0.014f * g, 0.088f * g)),
            Spike(MaterialSlot.Hide, 0.022f * g, 0.095f * g, 4)
                .Moved(Rot(-18f, 0f, -78f) * At(0.140f * g, 0.030f * g, -0.01f)),
        ], Id, head);

        // High-set huge hollow eye sockets + skeletal nose cleft directly above the gaping unhinged jaw!
        Matrix4x4 faceAt = At(0f, 0.054f * g, 0.130f * g) * head;
        u.With(Faces.RisenGhoul(faceAt.Translation) with { Seat = Seat.On("head") });

        // ONE MASSIVE GAPING UNHINGED SCREAMING JAW with a crisp dark Abyss outer border & jutting mandible!
        float mawW = champion ? 0.195f * g : elite ? 0.178f * g : 0.165f * g;
        float jawDrop = champion ? -0.186f * g : elite ? -0.170f * g : -0.156f * g;
        Matrix4x4 jawPose = Rot(-10f, 0f, -4f) * At(0f, 0f, 0.108f * g) * head;

        // Deep dark Abyss inner throat cavity completely unobstructed behind the needle fangs!
        u.Rigid("head", Box(MaterialSlot.Abyss, mawW * 0.94f, 0.148f * g, 0.135f * g, 0.012f),
            At(0f, -0.092f * g, 0.090f * g) * head);

        // Tapered gaunt skeletal lower mandible built from crisp convex limbs + chin bar so the mouth stays 100% hollow
        // and a bold dark Abyss outer rim wraps cleanly around the entire jawline & chin!
        Vector3 jawTop = new(0.114f * g, -0.026f * g, 0.008f * g);
        Vector3 jawMid = new(0.096f * g, jawDrop * 0.56f, 0.022f * g);
        Vector3 jawBot = new(0.062f * g, jawDrop - (0.004f * g), 0.030f * g);
        Symmetry.Pair(u, "head", [
            Tube(MaterialSlot.Abyss,
                [jawTop + new Vector3(0.014f * g, 0f, -0.014f * g), jawMid + new Vector3(0.015f * g, 0f, -0.014f * g), jawBot + new Vector3(0.014f * g, -0.008f * g, -0.014f * g)],
                [0.036f * g, 0.034f * g, 0.034f * g], 7),
            Tube(MaterialSlot.Skin, [jawTop, jawMid, jawBot], [0.024f * g, 0.022f * g, 0.022f * g], 7),
        ], Id, jawPose);

        // Dark outer chin rim behind the protruding pale bone chin so the bottom jaw contour pops starkly off the ribs!
        Vector2[] chinRim =
        [
            V(-0.096f * g, jawDrop + (0.016f * g)), V(0.096f * g, jawDrop + (0.016f * g)),
            V(0.072f * g, jawDrop - (0.034f * g)), V(0f, jawDrop - (0.052f * g)), V(-0.072f * g, jawDrop - (0.034f * g)),
        ];
        u.Rigid("head", Slab(MaterialSlot.Abyss, 0.088f * g, 0.010f, chinRim), At(0f, 0f, 0.014f * g) * jawPose);
        Vector2[] chinBone =
        [
            V(-0.074f * g, jawDrop + (0.012f * g)), V(0.074f * g, jawDrop + (0.012f * g)),
            V(0.054f * g, jawDrop - (0.022f * g)), V(0f, jawDrop - (0.036f * g)), V(-0.054f * g, jawDrop - (0.022f * g)),
        ];
        u.Rigid("head", Slab(MaterialSlot.Bone, 0.076f * g, 0.010f, chinBone), At(0f, 0f, 0.032f * g) * jawPose);

        // Jagged asymmetrical needle-like ivory teeth erupting across BOTH upper and lower jaws!
        (float x, float len, float rz)[] upperFangs =
            [(-0.068f, 0.082f, 8f), (-0.032f, 0.064f, -5f), (0.004f, 0.074f, 6f), (0.038f, 0.060f, -8f), (0.070f, 0.086f, -10f)];
        foreach (var (x, len, rz) in upperFangs)
        {
            u.Rigid("head", Spike(MaterialSlot.Bone, 0.015f * g, len * g, 4),
                Rot(176f, 0f, rz) * At(x * g, -0.022f * g, 0.162f * g) * head);
        }
        (float x, float len, float rz)[] lowerFangs =
            [(-0.056f, 0.072f, -8f), (-0.018f, 0.078f, 6f), (0.022f, 0.066f, -6f), (0.058f, 0.076f, 10f)];
        foreach (var (x, len, rz) in lowerFangs)
        {
            u.Rigid("head", Spike(MaterialSlot.Bone, 0.014f * g, len * g, 4),
                Rot(4f, 0f, rz) * At(x * g, jawDrop + (0.018f * g), 0.052f * g) * jawPose);
        }

        // Sickly toxic-green necrotic drool oozing from the corner of the screaming maw (kept clear of the chin rim).
        u.Rigid("head", Tube(MaterialSlot.Energy,
            [new(-0.048f * g, -0.086f * g, 0.156f * g), new(-0.056f * g, jawDrop + (0.004f * g), 0.162f * g)],
            [0.014f, 0.008f], 5), head);

        if (elite)
        {
            // Crooked bone-shards erupting asymmetrically from the cranium & torn jaw + second bile strand.
            u.Rigid("head", Spike(MaterialSlot.Bone, 0.022f * g, 0.150f * g, 5),
                Rot(-14f, 0f, 28f) * At(-0.092f * g, 0.098f * g, 0.02f) * head);
            u.Rigid("head", Spike(MaterialSlot.Bone, 0.018f * g, 0.125f * g, 5),
                Rot(-8f, 0f, -52f) * At(0.110f * g, 0.068f * g, 0.03f) * head);
            u.Rigid("head", Spike(MaterialSlot.Bone, 0.016f * g, 0.112f * g, 4),
                Rot(18f, 0f, -72f) * At(0.105f * g, -0.085f * g, 0.088f * g) * head);
            u.Rigid("head", Tube(MaterialSlot.Energy,
                [new(0.046f * g, -0.090f * g, 0.156f * g), new(0.054f * g, jawDrop + (0.002f * g), 0.162f * g)],
                [0.014f, 0.008f], 5), head);
        }
        if (champion)
        {
            // Nightmare cracked skull-crown, jagged bone thorns, iron brow-shackle clear of the sockets, and oozing jaws.
            u.Rigid("head", Shell(MaterialSlot.Gunmetal, [V(0.142f * g, 0.098f * g), V(0.132f * g, 0.134f * g)],
                0.020f, 240f, new(1f, 1.05f), 90f, 14), head);
            Symmetry.Pair(u, "head", [
                Spike(MaterialSlot.Bone, 0.024f * g, 0.185f * g, 5)
                    .Moved(Rot(0f, 0f, -20f) * At(0.080f * g, 0.105f * g, 0.02f)),
                Spike(MaterialSlot.Bone, 0.018f * g, 0.135f * g, 4)
                    .Moved(Rot(14f, 0f, -64f) * At(0.118f * g, -0.068f * g, 0.088f * g)),
            ], Id, head);
            u.Rigid("head", Tube(MaterialSlot.Energy,
                [new(0f, -0.085f * g, 0.154f * g), new(-0.008f * g, jawDrop + (0.004f * g), 0.162f * g)],
                [0.015f, 0.009f], 5), head);
        }
    }

    private static void AttachGhoulClaws(UnitBuild u, bool elite, bool champion)
    {
        float len = champion ? 0.34f : elite ? 0.26f : 0.20f;
        float thick = champion ? 0.028f : elite ? 0.024f : 0.020f;
        MaterialSlot clawSlot = champion ? MaterialSlot.Energy : MaterialSlot.Bone;

        foreach (float side in new[] { 1f, -1f })
        {
            string hand = side > 0f ? "hand.L" : "hand.R";
            string fore = side > 0f ? "forearm.L" : "forearm.R";
            int handIdx = u.Rig[hand], foreIdx = u.Rig[fore];
            Vector3 handOrigin = Vector3.Lerp(u.Rig.Head[handIdx], u.Rig.Tail[handIdx], 0.65f);
            Matrix4x4 fist = LimbFrame.Square(u, hand, handOrigin, ScreenPlane.Toward(u), Vector3.UnitY);
            if (elite)
            {
                Vector3 cuffAt = Vector3.Lerp(u.Rig.Head[foreIdx], u.Rig.Tail[foreIdx], 0.78f);
                u.Rigid(fore, Cyl(MaterialSlot.Gunmetal, 0.068f, 0.095f, 8, 0.01f),
                    LimbFrame.Square(u, fore, cuffAt, ScreenPlane.Toward(u), Vector3.UnitY));
            }
            // Three oversized curved wicked claws fanning downward-outward directly from each hand.
            foreach (var (dx, dz, flare) in new[] { (-0.040f, 0.02f, -0.02f), (0f, 0.035f, 0.03f), (0.040f, 0.02f, 0.07f) })
            {
                Vector3[] talon =
                [
                    new(dx * side, 0.02f, dz),
                    new((dx + (flare * 0.5f)) * side, -len * 0.50f, dz + (len * 0.30f)),
                    new((dx + flare) * side, -len, dz + (len * 0.14f)),
                ];
                u.Rigid(hand, Tube(clawSlot, talon, [thick, thick * 0.82f, 0.008f], 6), fist);
            }
            if (elite)
            {
                u.Rigid(hand, Ball(MaterialSlot.Energy, champion ? 0.048f : 0.036f, 8),
                    At(0f, -0.04f, 0.045f) * fist);
            }
        }
    }
}
