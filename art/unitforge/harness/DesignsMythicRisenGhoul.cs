using System.Numerics;
using AstralBreach.Art.Units.Profile;
using PixelForge.Palette;
using PixelForge.Sdf;
using PixelForge.Shading;
using static Kit;
using static MutedStyles;

/// <summary>
/// Risen Ghoul (<c>mythic_risen_ghoul</c>): a lean, feral hunched Ossuary undead predator aligned with
/// <c>boss_malakor</c>'s Arch-Lich Court aesthetic. Built with a gaunt sinewy corpse-ash frame, tattered burial
/// arm-wraps and narrow ragged loin-strips under a rusted grave-iron belt, an exposed ivory ribcage over a dark
/// hollow cavity, a sleek predatory skull with blazing emerald eyes inside deep sunken sockets, and wicked curved
/// bone talons held in a dynamic asymmetric slashing crouch. Elite grafts scavenged grave-armor pauldrons, rusted
/// iron wrist shackles, crooked cranial horns, jagged dorsal bone spines, and longer soulfire-tipped claws; Champion
/// ascends into an armored Crypt Horror with a towering arched dorsal rib-cathedra, a billowing torn grave-shroud,
/// a horned iron-shackled skull crown, and glowing soulfire rib-tips and reaper claws.
/// </summary>
public static partial class Designs
{
    private static UnitBuild MythicRisenGhoul(Tier tier)
    {
        bool elite = tier >= Tier.Elite, champion = tier == Tier.Champion;
        float girth = elite ? 1.07f : 1f;
        var u = GhoulPalette(new UnitBuild(Ual, UnitFaction.Ossuary))
            .Standing("Idle_Loop", 0.3f)
            .Body(["head"], ("M_Main", MaterialSlot.Skin), ("M_Joints", MaterialSlot.Hide))
            .Paint(MaterialSlot.Hide, "foot.L", "foot.R", "toe.L", "toe.R")
            .Paint(MaterialSlot.Bone, [.. Hands.Of("hand.L"), .. Hands.Of("hand.R")])
            .Bones(0.86f * girth, 0.98f, "spine.001", "spine.002", "spine.003")
            .Bones(0.84f * girth, 1.08f, "upper_arm.L", "upper_arm.R", "forearm.L", "forearm.R")
            .Bones(1.12f, 1.12f, [.. Hands.Of("hand.L"), .. Hands.Of("hand.R")])
            .Bones(0.88f * girth, 0.96f, "thigh.L", "thigh.R", "shin.L", "shin.R")
            .Tilt("spine.001", 8f).Tilt("spine.002", 12f).Tilt("spine.003", 10f)
            .Scaled(0.96f * tier.Size());

        ChestSquare.Level(u);
        TokenStance.Square(u, knees: 38f, headOn: true);
        PoseGhoulPredator(u);
        AttachGhoulTorsoAndRags(u, elite, champion);
        AttachGhoulSkull(u, elite, champion);
        AttachGhoulClawsAndShackles(u, elite, champion);
        AttachGhoulCryptHorrorUpgrades(u, elite, champion);
        return u;
    }

    private static UnitBuild GhoulPalette(UnitBuild u)
    {
        var emeraldRamp = new RampStyle(4, 0.28f, 0.06f, 6f, 1.25f);
        var violetRamp = new RampStyle(4, 0.26f, 0.06f, 6f, 1.25f);
        return u
            .Style(MaterialSlot.Skin, TwoTone.Of("#5d685c", 0.11f, 0.05f))
            .Style(MaterialSlot.Hide, TwoTone.Of("#362b42", 0.10f, 0.04f))
            .Style(MaterialSlot.Cloth, TwoTone.Of("#241736", 0.10f, 0.04f))
            .Style(MaterialSlot.Bone, TwoTone.Of("#e6dcc2", 0.11f, 0.05f))
            .Style(MaterialSlot.Gunmetal, Dulled("#464654", 0.12f))
            .Style(MaterialSlot.Armor, Dulled("#4e3b66", 0.12f))
            .Style(MaterialSlot.Trim, Dulled("#b89444", 0.12f))
            .Style(MaterialSlot.Abyss, SurfaceStyle.Matte(Rgb.FromHex("#09070f")))
            .Style(MaterialSlot.Energy, new SurfaceStyle(
                PaletteRamp.Create(Rgb.FromHex("#2ef09c"), emeraldRamp), 0f, 1f, true))
            .Style(MaterialSlot.Crystal, new SurfaceStyle(
                PaletteRamp.Create(Rgb.FromHex("#a452ff"), violetRamp), 0f, 1f, true))
            .Glow(Rgb.FromHex("#2ef09c"))
            .Backdropped(Rgb.FromHex("#120c1e"));
    }

    private static void PoseGhoulPredator(UnitBuild u)
    {
        Posing.Mirror(u, ".R", "spine.003", "shoulder");
        Vector3 toward = ScreenPlane.Toward(u);
        Vector3 shR = Limbs.Head(u, "upper_arm.R"), shL = Limbs.Head(u, "upper_arm.L");
        // Dynamic asymmetric feral slashing crouch: right claw cocked high-outward to rake, left claw braced low-forward.
        Limbs.Reach(u, ".R", shR + ScreenPlane.Mirrored(u, -1f, 0.34f, 0.04f) + (toward * 0.28f),
            ScreenPlane.Mirrored(u, -1f, 0.62f, -0.54f));
        Limbs.Reach(u, ".L", shL + ScreenPlane.Mirrored(u, 1f, 0.32f, -0.24f) + (toward * 0.32f),
            ScreenPlane.Mirrored(u, 1f, 0.56f, -0.44f));
        Hands.Curl(u, "hand.R", 42f);
        Hands.Curl(u, "hand.L", 46f);
    }

    private static void AttachGhoulTorsoAndRags(UnitBuild u, bool elite, bool champion)
    {
        // Exposed pale ivory ribcage & sternum wrapping a hollow Abyss cavity (glowing soul-rift on Elite/Champion).
        Matrix4x4 chest = Symmetry.ChestFrame(u, 1.21f, 0.11f);
        u.Rigid("spine.003", Box(MaterialSlot.Abyss, 0.20f, 0.24f, 0.07f, 0.014f), chest);
        if (elite)
        {
            u.Rigid("spine.003", Box(MaterialSlot.Energy, champion ? 0.056f : 0.036f, 0.15f, 0.045f, 0.010f),
                At(0f, 0f, 0.026f) * chest);
        }
        u.Rigid("spine.003", Box(MaterialSlot.Bone, 0.030f, 0.24f, 0.032f, 0.006f), At(0f, 0f, 0.040f) * chest);
        foreach (float ry in new[] { 0.076f, 0f, -0.076f })
        {
            Vector3[] rib = [new(0.016f, ry, 0.044f), new(0.105f, ry + 0.012f, 0.032f), new(0.165f, ry - 0.016f, -0.026f)];
            Symmetry.Pair(u, "spine.003", Tube(MaterialSlot.Bone, rib, [0.016f, 0.018f, 0.014f], 6), Id, chest);
        }

        AttachGhoulRagsAndLimbs(u, elite);
    }

    private static void AttachGhoulRagsAndLimbs(UnitBuild u, bool elite)
    {
        // Narrow ragged burial-shroud loin-strips & rusted grave-iron waist belt (replaces flat purple diaper!).
        Matrix4x4 waist = Symmetry.ChestFrame(u, 0.95f, 0.10f, "hips");
        u.Rigid("hips", Box(MaterialSlot.Gunmetal, 0.27f, 0.048f, 0.15f, 0.012f), waist);
        u.Rigid("hips", Ball(elite ? MaterialSlot.Energy : MaterialSlot.Bone, 0.030f, 8), At(0f, 0f, 0.078f) * waist);
        Vector2[] frontStrip = [V(-0.076f, 0.01f), V(0.076f, 0.01f), V(0.092f, -0.24f), V(0.038f, -0.30f),
            V(-0.005f, -0.44f), V(-0.052f, -0.28f), V(-0.090f, -0.34f)];
        u.Rigid("hips", Slab(MaterialSlot.Cloth, 0.038f, 0.006f, frontStrip), Rot(-10f) * At(0f, -0.02f, 0.068f) * waist);
        Vector2[] flankStrip = [V(0.095f, 0.01f), V(0.165f, -0.01f), V(0.20f, -0.28f), V(0.125f, -0.22f)];
        Symmetry.Pair(u, "hips", Slab(MaterialSlot.Cloth, 0.036f, 0.006f, flankStrip).Moved(At(0f, -0.02f, 0.01f)),
            Id, waist);

        // Tattered dark burial-cloth forearm wraps & rusted iron shin-splints on exposed sinewy undead limbs.
        u.With(
            new LimbPlate
            {
                Bone = "forearm.L", Span = new(0.18f, 0.72f), Radii = new(0.056f, 0.048f),
                Plate = MaterialSlot.Cloth, Rim = MaterialSlot.Hide,
            },
            new LimbPlate
            {
                Bone = "shin.L", Span = new(0.24f, 0.86f), Radii = new(0.064f, 0.052f),
                Plate = MaterialSlot.Gunmetal, Rim = MaterialSlot.Bone,
            });
    }

    private static void AttachGhoulSkull(UnitBuild u, bool elite, bool champion)
    {
        // Properly proportioned, gaunt predatory undead skull with crisp horizontal fanged grin (no giant circle head!).
        Matrix4x4 head = ViewerFrame.On(u, "head", new Vector3(0f, 1.66f, 0.08f));
        u.Rigid("head", Ball(MaterialSlot.Bone, 0.118f, 0.122f, 0.132f, 12, 8), At(0f, 0.034f, -0.004f) * head);
        Vector2[] brow = [V(-0.124f, 0.018f), V(-0.090f, 0.082f), V(0f, 0.064f), V(0.090f, 0.082f), V(0.124f, 0.018f),
            V(0.048f, 0.030f), V(0f, 0.008f), V(-0.048f, 0.030f)];
        u.Rigid("head", Slab(MaterialSlot.Bone, 0.098f, 0.010f, brow), At(0f, 0.052f, 0.056f) * head);
        u.Rigid("head", Box(MaterialSlot.Abyss, 0.168f, 0.062f, 0.084f, 0.008f), At(0f, 0.018f, 0.104f) * head);
        Symmetry.Pair(u, "head", Ball(MaterialSlot.Bone, 0.050f, 0.034f, 0.064f, 8, 5)
            .Moved(At(0.078f, -0.024f, 0.084f)), Id, head);

        Vector3 eyeAt = Vector3.Transform(new Vector3(0f, 0.020f, 0.150f), head);
        Vector3 eyeDir = Vector3.Normalize(Vector3.TransformNormal(Vector3.UnitZ, head));
        u.Face("head", eyeAt, eyeDir, Faces.ExpVisorEyes(Vector3.Zero, "#2ef09c", "#d8fff0").Marks[0].Draw);

        // Clean sculpted upper maxilla, recessed dark fang-grin slit, and solid tapered bone jawbone below.
        u.Rigid("head", Box(MaterialSlot.Bone, 0.104f, 0.026f, 0.076f, 0.006f), At(0f, -0.028f, 0.100f) * head);
        u.Rigid("head", Box(MaterialSlot.Abyss, 0.092f, 0.034f, 0.068f, 0.006f), At(0f, -0.056f, 0.096f) * head);
        Vector2[] chin = [V(-0.058f, -0.066f), V(0.058f, -0.066f), V(0.040f, -0.104f), V(0f, -0.116f), V(-0.040f, -0.104f)];
        u.Rigid("head", Slab(MaterialSlot.Bone, 0.064f, 0.008f, chin), At(0f, 0f, 0.098f) * head);
        Symmetry.Pair(u, "head", Spike(MaterialSlot.Bone, 0.014f, 0.044f, 4)
            .Moved(Rot(162f, 0f, -8f) * At(0.032f, -0.034f, 0.130f)), Id, head);

        if (elite)
        {
            Vector3[] horn = [new(0.076f, 0.090f, 0.01f), new(0.155f, 0.165f, -0.03f), new(0.180f, 0.28f, -0.05f)];
            Symmetry.Pair(u, "head", Tube(MaterialSlot.Bone, horn, [0.024f, 0.019f, 0.007f], 6), Id, head);
        }
        if (champion)
        {
            u.Rigid("head", Box(MaterialSlot.Gunmetal, 0.21f, 0.028f, 0.09f, 0.006f), At(0f, 0.108f, 0.042f) * head);
            u.Rigid("head", Spike(MaterialSlot.Bone, 0.026f, 0.22f, 5).Moved(Rot(-12f)), At(0f, 0.118f, 0.032f) * head);
        }
    }

    private static void AttachGhoulClawsAndShackles(UnitBuild u, bool elite, bool champion)
    {
        float len = champion ? 0.34f : elite ? 0.27f : 0.21f;
        float thick = champion ? 0.022f : elite ? 0.019f : 0.016f;
        foreach (float side in new[] { 1f, -1f })
        {
            string hand = side > 0f ? "hand.L" : "hand.R";
            string fore = side > 0f ? "forearm.L" : "forearm.R";
            int handIdx = u.Rig[hand], foreIdx = u.Rig[fore];
            Vector3 handOrigin = Vector3.Lerp(u.Rig.Head[handIdx], u.Rig.Tail[handIdx], 0.65f);
            Matrix4x4 fist = LimbFrame.Square(u, hand, handOrigin, ScreenPlane.Toward(u), Vector3.UnitY);

            // Rusted iron grave-shackle cuff around each wrist.
            Vector3 cuffAt = Vector3.Lerp(u.Rig.Head[foreIdx], u.Rig.Tail[foreIdx], 0.78f);
            Matrix4x4 cuffF = LimbFrame.Square(u, fore, cuffAt, ScreenPlane.Toward(u), Vector3.UnitY);
            u.Rigid(fore, Cyl(MaterialSlot.Gunmetal, elite ? 0.066f : 0.056f, elite ? 0.090f : 0.064f, 8, 0.008f), cuffF);

            // Three wicked, scythe-curved elongated pale-bone talons fanning diagonally outward & hooking inward!
            foreach (var (splay, drop, dz) in new[] { (0.35f, 0.86f, 0.012f), (0.68f, 1.00f, 0.026f), (0.98f, 0.72f, 0.014f) })
            {
                Vector3 p0 = new(side * 0.02f, 0.01f, dz);
                Vector3 p1 = new(side * len * splay * 0.78f, -len * drop * 0.42f, dz + (len * 0.32f));
                Vector3 p2 = new(side * len * splay * 0.52f, -len * drop, dz + (len * 0.16f));
                u.Rigid(hand, Tube(MaterialSlot.Bone, [p0, p1, p2], [thick, thick * 0.74f, 0.005f], 6), fist);
                if (champion)
                {
                    u.Rigid(hand, Tube(MaterialSlot.Energy, [Vector3.Lerp(p1, p2, 0.48f), p2],
                        [thick * 0.54f, 0.007f], 5), fist);
                }
            }
        }
    }

    private static void AttachGhoulCryptHorrorUpgrades(UnitBuild u, bool elite, bool champion)
    {
        if (!elite) return;
        // Screen-aligned grave-armor pauldrons + jagged dorsal bone spine-blades on Elite/Champion.
        u.With(new DomePauldrons
        {
            Screen = true, Plate = MaterialSlot.Armor, Size = champion ? 1.12f : 0.96f,
        });
        Matrix4x4 sh = Symmetry.ChestFrame(u, 1.44f, 0f);
        Symmetry.Pair(u, "spine.003", [
            Spike(MaterialSlot.Bone, 0.032f, champion ? 0.28f : 0.21f, 5)
                .Moved(Rot(-20f, 0f, -32f) * At(0.22f, 0.09f, -0.05f)),
            Spike(MaterialSlot.Bone, 0.026f, champion ? 0.22f : 0.16f, 5)
                .Moved(Rot(-22f, 0f, -50f) * At(0.29f, 0.02f, -0.05f)),
        ], Id, sh);

        if (!champion) return;
        // Champion Crypt Horror: towering arched bone rib-cathedra with glowing soulfire tips + torn grave-shroud!
        u.With(new Cape
        {
            Cloth = MaterialSlot.Cloth, Trim = MaterialSlot.Bone, Collar = false,
            Hem = 0.20f, Torn = true, Flare = 1.84f,
        });
        Matrix4x4 back = Symmetry.ChestFrame(u, 1.48f, -0.14f);
        foreach (var (y0, spread, height, orb) in new[] { (0.04f, 0.48f, 0.48f, true), (-0.08f, 0.54f, 0.26f, false) })
        {
            Vector3[] arch = new Curve(
                new(0.14f, y0, 0f), new(spread * 0.80f, y0 + (height * 0.45f), -0.05f),
                new(spread, y0 + (height * 0.88f), -0.03f), new(spread * 0.68f, y0 + height, 0.02f)).Path(6);
            Symmetry.Pair(u, "spine.003", Tube(MaterialSlot.Bone, arch,
                [0.036f, 0.032f, 0.026f, 0.022f, 0.015f, 0.008f], 6), Id, back);
            if (orb)
            {
                Symmetry.Pair(u, "spine.003", Ball(MaterialSlot.Energy, 0.036f, 8).Moved(At(arch[^1])), Id, back);
            }
        }
    }
}
