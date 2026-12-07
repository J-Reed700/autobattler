using System.Numerics;
using AstralBreach.Art.Units.Profile;
using PixelForge.Palette;
using PixelForge.Sdf;
using PixelForge.Shading;
using static Kit;
using static MutedStyles;

/// <summary>
/// Drill Sergeant (<c>neutral_drill_sergeant</c>, Neutral Rare Bulwark/Officer): a commanding armored mercenary
/// officer in steel plate and imperial brass trim with glowing amber visor optics, raising a bright steel cavalry
/// saber in the right hand, holding an officer pistol in the left hand, and wearing a field comms pack with a dorsal
/// war-standard. Standard fields a tactical armored sergeant (breastplate, 1-lame pauldrons, gauntlets, tassets,
/// greaves, field bedroll pack, service pistol, and command pennant); Elite promotes to a Battle Captain with 2-lame
/// gilded pauldrons, rerebraces, crimson-plumed war-helm, armored field radio pack with whip antenna, crimson tabard
/// and cloak, gilded war-saber, long-barrel officer revolver, and crimson war banner; Champion ascends to a towering
/// Grand Field Marshal in heroic gilded plate with a high collar, 3-lame pauldrons, armored command relay pack with
/// gilded twin comms aerials, crimson-plumed marshal helm, grand royal battle standard, blazing gilded great-saber,
/// and ornate dual-barrel marshal hand-pistol.
/// </summary>
public static partial class Designs
{
    private static float Pick(bool elite, bool champion, float s, float e, float c) => champion ? c : elite ? e : s;

    private static UnitBuild NeutralDrillSergeant(Tier tier)
    {
        bool elite = tier >= Tier.Elite, champion = tier == Tier.Champion;
        float torso = Pick(elite, champion, 1.18f, 1.26f, 1.34f);
        float spineLen = Pick(elite, champion, 1.10f, 1.16f, 1.22f);
        float limb = Pick(elite, champion, 1.15f, 1.22f, 1.28f);
        var u = DrillSergeantPalette(new UnitBuild(Ual, UnitFaction.Neutral))
            .Standing("Sword_Idle", 0.3f)
            .Body(["head"], ("M_Main", MaterialSlot.Cloth), ("M_Joints", MaterialSlot.Gunmetal))
            .Paint(MaterialSlot.Gunmetal, [.. Hands.Of("hand.L"), .. Hands.Of("hand.R")])
            .Paint(MaterialSlot.Gunmetal, "foot.L", "foot.R", "toe.L", "toe.R")
            .Bones(Pick(elite, champion, 1.12f, 1.16f, 1.22f), spineLen, "spine.001")
            .Bones(torso, spineLen, "spine.002", "spine.003")
            .Bones(Pick(elite, champion, 1.06f, 1.10f, 1.14f), Pick(elite, champion, 1.14f, 1.20f, 1.28f),
                "shoulder.L", "shoulder.R")
            .Bones(limb, Pick(elite, champion, 1.12f, 1.16f, 1.20f), "upper_arm.L", "upper_arm.R", "forearm.L", "forearm.R")
            .Bones(limb, Pick(elite, champion, 1.15f, 1.22f, 1.28f), "thigh.L", "thigh.R", "shin.L", "shin.R")
            .Bones(Pick(elite, champion, 1.24f, 1.28f, 1.32f), Pick(elite, champion, 1.20f, 1.22f, 1.24f),
                [.. Hands.Of("hand.L"), .. Hands.Of("hand.R")])
            .Scaled(Pick(elite, champion, 1.26f, 1.32f, 1.38f) * tier.Size());

        ChestSquare.Level(u);
        TokenStance.Square(u, knees: 12f, headOn: true);
        DrillSergeantPose(u, elite, champion);
        AttachDrillSergeantKit(u, elite, champion);
        return u;
    }

    private static UnitBuild DrillSergeantPalette(UnitBuild u) => u
        .Style(MaterialSlot.Cloth, SurfaceStyle.Matte(Rgb.FromHex("#2c384a")))
        // MaterialSlot.Lava carries deep imperial crimson cloth for officer plume, tabard, banner & cape.
        .Style(MaterialSlot.Lava, SurfaceStyle.Matte(Rgb.FromHex("#9c1e2a")))
        .Style(MaterialSlot.Armor, TwoTone.Of("#647284", 0.09f, 0.05f))
        .Style(MaterialSlot.Plate, SurfaceStyle.Satin(Rgb.FromHex("#a8b4c4")))
        .Style(MaterialSlot.Bone, SurfaceStyle.Satin(Rgb.FromHex("#e4eaf2")))
        .Style(MaterialSlot.Trim, SurfaceStyle.Satin(Rgb.FromHex("#d8a446")))
        .Style(MaterialSlot.Gold, SurfaceStyle.Satin(Rgb.FromHex("#f4c85a")))
        .Style(MaterialSlot.Gunmetal, SurfaceStyle.Satin(Rgb.FromHex("#363c46")))
        .Style(MaterialSlot.Hide, SurfaceStyle.Satin(Rgb.FromHex("#8a5634")))
        .Style(MaterialSlot.Abyss, SurfaceStyle.Matte(Rgb.FromHex("#0e1218")))
        .Style(MaterialSlot.Energy, Capped("#ffb83a"))
        .Glow(Rgb.FromHex("#ffb43a"))
        .Backdropped(Rgb.FromHex("#181e26"));

    private static FaceSet OfficerVisorEyes()
    {
        var ink = Stamp.Palette(('g', "#ffb43a"), ('G', "#fff2cc"));
        Stamp eyes = Stamp.Mirrored(ink, 0, "gG.");
        return new FaceSet([new FaceMark(new Vector3(0f, 1.714f, 0.132f), Vector3.UnitZ, eyes, Small: eyes,
            Skin: MaterialSlot.Abyss, Reach: 0.14f)]);
    }

    private static void DrillSergeantPose(UnitBuild u, bool elite, bool champion)
    {
        Posing.Mirror(u, ".R", "spine.003", "shoulder");
        float outR = champion ? 0.62f : elite ? 0.58f : 0.56f;
        float outL = champion ? 0.68f : elite ? 0.64f : 0.62f;
        Reach.Aim(u, "upper_arm.R", "shoulder.R", new Vector3(-outR, -0.78f, 0.10f));
        Reach.Aim(u, "forearm.R", "upper_arm.R", new Vector3(-0.84f, -0.14f, 0.36f));
        Reach.Aim(u, "upper_arm.L", "shoulder.L", new Vector3(outL, -0.76f, 0.12f));
        Reach.Aim(u, "forearm.L", "upper_arm.L", new Vector3(0.86f, -0.16f, 0.30f));
    }

    private static void AttachDrillSergeantKit(UnitBuild u, bool elite, bool champion)
    {
        AttachOfficerHelmAndArmor(u, elite, champion);
        AttachOfficerFieldPack(u, elite, champion);
        AttachOfficerSaberAndBanner(u, elite, champion);
        AttachOfficerSidearm(u, elite, champion);
        MaterialSlot metal = champion ? MaterialSlot.Plate : MaterialSlot.Armor;
        MaterialSlot trim = elite ? MaterialSlot.Gold : MaterialSlot.Trim;
        u.With(
            new PlatePauldrons
            {
                Seat = Seat.On("shoulder.L"), Plate = metal, Trim = trim,
                Lames = champion ? 3 : elite ? 2 : 1, Size = Pick(elite, champion, 0.94f, 1.06f, 1.18f),
                Tip = 28f, Droop = Pick(elite, champion, 22f, 26f, 30f),
                Offset = new(Pick(elite, champion, 0.016f, 0.030f, 0.044f), Pick(elite, champion, -0.004f, -0.008f, -0.010f), 0f),
            },
            new LimbPlate
            {
                Bone = "forearm.L", Span = new(0.10f, 0.62f), Plate = metal, Rim = elite ? trim : null,
                Radii = new(Pick(elite, champion, 0.058f, 0.064f, 0.068f), Pick(elite, champion, 0.050f, 0.055f, 0.058f)),
            },
            new LimbPlate
            {
                Bone = "forearm.L", Span = new(0.58f, 0.76f), Plate = trim,
                Radii = new(Pick(elite, champion, 0.062f, 0.065f, 0.068f), Pick(elite, champion, 0.064f, 0.067f, 0.070f)),
            });
        AttachOfficerLowerGarb(u, elite, champion);
        AttachOfficerBelt(u, elite, champion);
        AttachOfficerGreavesAndBoots(u, elite, champion);
    }

    private static void AttachOfficerBelt(UnitBuild u, bool elite, bool champion)
    {
        MaterialSlot trim = elite ? MaterialSlot.Gold : MaterialSlot.Trim;
        Vector2 plan = new((champion ? 1.20f : elite ? 1.14f : 1.06f) * 1.08f, 1.08f);
        string[] torso = ["spine.001", "spine.002", "spine.003"];
        Matrix4x4 axis = At(0f, 0f, -0.012f);
        // Continuous unbroken gold officer belt standing cleanly proud of the cuirass & plackart on all sides.
        u.Soft(Shell(MaterialSlot.Gunmetal, [V(0.212f, 0.960f), V(0.212f, 1.050f)], 0.014f, 360f, plan, 90f, 24), axis, torso);
        u.Soft(Shell(trim, [V(0.224f, 0.972f), V(0.224f, 1.038f)], 0.020f, 360f, plan, 90f, 24), axis, torso);
        Matrix4x4 buckle = CenteredOfficerChestFrame(u, 1.005f, champion ? 0.272f : elite ? 0.258f : 0.244f, "spine.001");
        u.Rigid("spine.001", Box(trim, 0.112f, 0.092f, 0.036f, 0.008f), buckle);
        u.Rigid("spine.001", Box(MaterialSlot.Abyss, 0.054f, 0.044f, 0.042f, 0.004f), At(0f, 0f, 0.004f) * buckle);
    }

    private static void AttachOfficerGreavesAndBoots(UnitBuild u, bool elite, bool champion)
    {
        MaterialSlot metal = champion ? MaterialSlot.Plate : MaterialSlot.Armor;
        MaterialSlot trim = elite ? MaterialSlot.Gold : MaterialSlot.Trim;
        float g = champion ? 1.14f : elite ? 1.08f : 1.02f, bs = champion ? 1.06f : elite ? 1.00f : 0.94f;
        Vector2 shinPlan = new(1f, 1.12f);
        Matrix4x4 shin = At(0.089f, 0f, -0.020f);
        // Tapered shin greaves ending in a bold gold cuff above the ankle so boots read cleanly separated from greaves.
        u.Pair("shin.L", Shell(metal, [V(0.056f * g, 0.175f), V(0.065f * g, 0.26f), V(0.072f * g, 0.36f),
            V(0.069f * g, 0.44f), V(0.064f * g, 0.49f)], 0.012f, 360f, shinPlan, 90f, 16), shin);
        u.Pair("shin.L", Shell(trim, [V(0.063f * g, 0.160f), V(0.063f * g, 0.198f)], 0.014f, 360f, shinPlan, 90f, 16), shin);
        if (champion)
        {
            Matrix4x4 knee = Matrix4x4.CreateRotationX(-0.2f) * At(0.089f, 0.53f, 0.058f + ((g - 1f) * 0.18f));
            u.Pair("shin.L", Slab(trim, 0.024f, 0.01f, V(0, 0.1f), V(0.052f, 0.035f), V(0.06f, -0.01f),
                V(0.034f, -0.055f), V(0, -0.08f), V(-0.034f, -0.055f), V(-0.06f, -0.01f), V(-0.052f, 0.035f)), knee);
        }
        else
        {
            u.Pair("shin.L", Dome(trim, 0.062f, 0.044f, seg: 14, ellipse: new(1f, 1.24f), lip: 0.014f).Moved(Rot(78)),
                At(0.089f, 0.525f, 0.058f + ((g - 1f) * 0.12f)));
        }
        u.Pair("shin.L", Shell(MaterialSlot.Gunmetal, [V(0.048f * g, 0.085f), V(0.050f * g, 0.162f)],
            0.012f, 360f, shinPlan, 90f, 14), shin);
        u.Pair("foot.L", Box(MaterialSlot.Abyss, 0.132f * bs, 0.032f, 0.252f, 0.006f), At(0.089f, 0.016f, 0.076f));
        if (champion) return;
        u.Pair("foot.L", Box(MaterialSlot.Gunmetal, 0.120f * bs, 0.072f, 0.206f, 0.022f), Rot(-12f) * At(0.089f, 0.070f, 0.048f));
        u.Pair("foot.L", Box(trim, 0.126f * bs, 0.024f, 0.044f, 0.006f), Rot(-12f) * At(0.089f, 0.092f, 0.098f));
        u.Pair("toe.L", Box(metal, 0.114f * bs, 0.054f, 0.102f, 0.022f), Rot(-16f) * At(0.089f, 0.044f, 0.168f));
        u.Pair("toe.L", Box(trim, 0.112f * bs, 0.046f, 0.074f, 0.018f), Rot(-20f) * At(0.089f, 0.038f, 0.194f));
    }

    private static void AttachOfficerLowerGarb(UnitBuild u, bool elite, bool champion)
    {
        if (!elite)
        {
            u.With(new Tassets { Plate = MaterialSlot.Armor, Trim = MaterialSlot.Trim, Tabard = MaterialSlot.Cloth, Size = 0.94f });
            return;
        }
        u.With(new Rerebraces { Plate = champion ? MaterialSlot.Plate : MaterialSlot.Armor, Trim = MaterialSlot.Gold });
        if (!champion)
        {
            u.With(
                new Tassets { Plate = MaterialSlot.Armor, Trim = MaterialSlot.Gold, Tabard = MaterialSlot.Lava, Size = 1.02f },
                new Cape { Cloth = MaterialSlot.Lava, Trim = MaterialSlot.Gold, Hem = 0.34f, HemHeight = 0.038f, Flare = 1.62f, BackOffset = 0.04f });
            return;
        }
        u.With(
            new BoxTassets { Plate = MaterialSlot.Plate, Edge = MaterialSlot.Gold, Belt = MaterialSlot.Gunmetal, Lames = 3, Width = 1.04f, Offset = 0.016f },
            new Tabard { Top = 1.00f, Hem = 0.28f, Sweep = 52f, Depth = 0.94f, Cloth = MaterialSlot.Lava, Trim = MaterialSlot.Gold, Belt = null },
            new HighCollar { Plate = MaterialSlot.Plate, Trim = MaterialSlot.Gold, Height = 1.58f, Flare = 1.18f, Width = 1.14f },
            new Cape { Cloth = MaterialSlot.Lava, Trim = MaterialSlot.Gold, Hem = 0.14f, HemHeight = 0.056f, Flare = 1.94f, BackOffset = 0.04f });
    }

    private static void AttachOfficerHelmAndArmor(UnitBuild u, bool elite, bool champion)
    {
        u.With(
            new Greathelm
            {
                Metal = champion ? MaterialSlot.Plate : MaterialSlot.Armor,
                Trim = elite ? MaterialSlot.Gold : MaterialSlot.Trim, Hem = MaterialSlot.Gunmetal,
                Dome = champion ? 0.92f : 0.88f, Drop = 0.90f, Flare = champion ? 0.16f : 0.10f, Ridge = true,
                Brow = champion ? 0.032f : elite ? 0.024f : 0.018f,
                Tee = false, Nasal = elite ? MaterialSlot.Gold : null,
                Visor = 0.032f, VisorSweep = 108f, Slit = MaterialSlot.Abyss, Recess = MaterialSlot.Abyss,
            },
            OfficerVisorEyes(),
            new Breastplate
            {
                Plate = champion ? MaterialSlot.Plate : MaterialSlot.Armor,
                Trim = elite ? MaterialSlot.Gold : MaterialSlot.Trim,
                Width = champion ? 1.20f : elite ? 1.14f : 1.06f, BoldCollar = elite, Keel = null,
                Plackart = elite ? (champion ? MaterialSlot.Armor : MaterialSlot.Plate) : MaterialSlot.Gunmetal,
                PlackartTrim = true,
            });
        AttachOfficerInsigniaAndCrest(u, elite, champion);
    }

    private static Matrix4x4 CenteredOfficerChestFrame(UnitBuild u, float y, float forward, string bone = "spine.003")
    {
        Matrix4x4 chest = Symmetry.ChestFrame(u, y, forward, bone);
        Vector3 headAt = StanceSpace.Posed(u, "head", new Vector3(0f, 1.50f, 0f));
        Vector3 mid = (Limbs.Head(u, "upper_arm.L") + Limbs.Head(u, "upper_arm.R")) * 0.5f;
        return At(Vector3.Dot(headAt - mid, ScreenPlane.Across(u)), 0f, 0f) * chest;
    }

    private static void AttachOfficerInsigniaAndCrest(UnitBuild u, bool elite, bool champion)
    {
        Matrix4x4 chest = CenteredOfficerChestFrame(u, 1.345f, champion ? 0.258f : elite ? 0.244f : 0.230f);
        if (!elite)
        {
            u.Rigid("spine.003", Slab(MaterialSlot.Abyss, 0.026f, 0.004f,
                [V(0f, 0.068f), V(0.074f, 0.024f), V(0.058f, -0.048f), V(0f, -0.072f), V(-0.058f, -0.048f), V(-0.074f, 0.024f)]), chest);
            u.Rigid("spine.003", Slab(MaterialSlot.Gold, 0.032f, 0.004f,
                [V(0f, -0.042f), V(0.060f, 0.010f), V(0.050f, 0.038f), V(0f, -0.008f), V(-0.050f, 0.038f), V(-0.060f, 0.010f)]),
                At(0f, 0f, 0.006f) * chest);
            return;
        }
        if (!champion)
        {
            u.Rigid("spine.003", Slab(MaterialSlot.Gold, 0.032f, 0.005f,
                V(0f, 0.088f), V(0.092f, 0f), V(0f, -0.084f), V(-0.092f, 0f)), chest);
            u.Rigid("spine.003", Slab(MaterialSlot.Abyss, 0.038f, 0.004f,
                V(0f, 0.058f), V(0.060f, 0f), V(0f, -0.056f), V(-0.060f, 0f)), At(0f, 0f, 0.005f) * chest);
            u.Rigid("spine.003", Ball(MaterialSlot.Energy, 0.034f, 10), At(0f, 0f, 0.018f) * chest);
        }
        else
        {
            u.Rigid("spine.003", Slab(MaterialSlot.Gold, 0.034f, 0.005f, Polygons.Regular(8, 0.098f)), chest);
            u.Rigid("spine.003", Slab(MaterialSlot.Abyss, 0.040f, 0.004f, Polygons.Regular(8, 0.068f)), At(0f, 0f, 0.005f) * chest);
            u.Rigid("spine.003", Stars.FourPoint(MaterialSlot.Gold, 0.072f, 0.036f, 0.34f), At(0f, 0f, 0.014f) * chest);
            u.Rigid("spine.003", Ball(MaterialSlot.Energy, 0.036f, 12), At(0f, 0f, 0.024f) * chest);
        }
        AttachOfficerPlume(u, champion);
    }

    private static void AttachOfficerPlume(UnitBuild u, bool champion)
    {
        u.With(new BladeCrest { Crown = new(0f, 1.845f, 0.003f), Metal = MaterialSlot.Gold, Height = champion ? 0.24f : 0.16f });
        Matrix4x4 head = ViewerFrame.On(u, "head", new Vector3(0f, 1.86f, -0.02f));
        float ps = champion ? 1.15f : 1.00f;
        Vector3[] plume = [new(0f, 0.02f, 0f), new(0f, 0.16f * ps, -0.04f), new(0f, 0.25f * ps, -0.12f), new(0f, 0.14f * ps, -0.22f)];
        u.Rigid("head", Tube(MaterialSlot.Lava, plume, [0.038f * ps, 0.058f * ps, 0.050f * ps, 0.024f * ps], 8), head);
        if (!champion) return;
        // Grand Field Marshal gilded laurel brow star above the visor (no wings).
        Matrix4x4 brow = ViewerFrame.On(u, "head", new Vector3(0f, 1.79f, 0.128f));
        u.Rigid("head", Stars.FourPoint(MaterialSlot.Gold, 0.058f, 0.024f, 0.36f), brow);
    }

    private static void AttachOfficerFieldPack(UnitBuild u, bool elite, bool champion)
    {
        // Wingless military field comms pack + command radio aerials behind the shoulders.
        Matrix4x4 pack = ViewerFrame.On(u, "spine.003", new Vector3(0f, 1.38f, 0f), behind: 0.22f);
        MaterialSlot shell = champion ? MaterialSlot.Plate : MaterialSlot.Armor;
        MaterialSlot trim = elite ? MaterialSlot.Gold : MaterialSlot.Trim;
        float pw = champion ? 0.38f : elite ? 0.32f : 0.26f, ph = champion ? 0.34f : elite ? 0.28f : 0.24f;
        u.Rigid("spine.003", Box(MaterialSlot.Gunmetal, pw, ph, 0.14f, 0.016f), pack);
        u.Rigid("spine.003", Box(shell, pw + 0.02f, ph * 0.62f, 0.15f, 0.014f), At(0f, ph * 0.14f, -0.006f) * pack);
        u.Rigid("spine.003", Box(trim, pw + 0.03f, 0.042f, 0.16f, 0.008f), At(0f, -ph * 0.18f, 0f) * pack);
        if (!elite)
        {
            u.Rigid("spine.003", Cyl(MaterialSlot.Cloth, 0.062f, 0.34f, 10).Moved(Rot(0f, 0f, 90f)), At(0f, ph * 0.62f, 0.01f) * pack);
            return;
        }
        float antH = champion ? 0.72f : 0.56f, antX = champion ? -0.22f : -0.17f;
        u.Rigid("spine.003", Box(MaterialSlot.Gunmetal, 0.09f, 0.12f, 0.09f, 0.010f), At(antX, ph * 0.48f, 0f) * pack);
        u.Rigid("spine.003", Tube(MaterialSlot.Gunmetal, [new(antX, ph * 0.45f, 0f), new(antX - 0.04f, ph * 0.45f + antH, 0f)], [0.024f, 0.013f], 8), pack);
        u.Rigid("spine.003", Ball(MaterialSlot.Energy, champion ? 0.036f : 0.028f, 8), At(antX - 0.04f, ph * 0.45f + antH + 0.02f, 0f) * pack);
        if (!champion) return;
        u.Rigid("spine.003", Box(MaterialSlot.Gold, 0.20f, 0.028f, 0.028f, 0.005f), At(antX - 0.03f, ph * 0.45f + (antH * 0.68f), 0f) * pack);
        u.Rigid("spine.003", Cyl(MaterialSlot.Gold, 0.056f, 0.12f, 10).Moved(Rot(0f, 0f, 22f)), At(-0.11f, ph * 0.62f, 0.02f) * pack);
        u.Rigid("spine.003", Cyl(MaterialSlot.Gunmetal, 0.044f, 0.04f, 10).Moved(Rot(0f, 0f, 22f)), At(-0.13f, ph * 0.68f, 0.03f) * pack);
    }

    private static void AttachOfficerSaberAndBanner(UnitBuild u, bool elite, bool champion)
    {
        Vector3 saberAim = new(-0.36f, 0.92f, 0.14f);
        Vector3 poleMount = new(Pick(elite, champion, 0.23f, 0.27f, 0.30f), champion ? 1.38f : 1.40f, -0.20f);
        Vector3 poleLean = new(0.08f, 1f, 0f);
        float poleLen = Pick(elite, champion, 0.64f, 0.74f, 0.90f);
        u.With(
            new CrescentSabre
            {
                Hand = "hand.R", Aim = saberAim, EdgeOut = true,
                Length = Pick(elite, champion, 0.68f, 0.80f, 0.88f),
                Bend = Pick(elite, champion, 0.12f, 0.17f, 0.21f),
                Width = Pick(elite, champion, 0.060f, 0.098f, 0.156f),
                Blade = MaterialSlot.Bone, Grip = MaterialSlot.Gunmetal, Fittings = MaterialSlot.Gold,
                Edge = champion ? MaterialSlot.Energy : null, Fuller = elite ? MaterialSlot.Gold : null,
            },
            new BackPole
            {
                Mount = poleMount, Lean = poleLean, Length = poleLen,
                Pole = MaterialSlot.Gunmetal, Fittings = MaterialSlot.Gold,
                Banner = new PoleBanner
                {
                    Width = Pick(elite, champion, 0.22f, 0.28f, 0.32f),
                    Height = Pick(elite, champion, 0.32f, 0.38f, 0.44f),
                    Cloth = elite ? MaterialSlot.Lava : MaterialSlot.Cloth,
                    Bar = MaterialSlot.Gold, Charge = champion ? MaterialSlot.Energy : MaterialSlot.Gold,
                },
            });

        Matrix4x4 poleFrame = LimbFrame.Square(u, "spine.003", poleMount, Vector3.UnitZ, poleLean);
        u.Rigid("spine.003", Tube(MaterialSlot.Gunmetal, [new(0f, -0.04f, 0f), new(0f, poleLen - 0.02f, 0f)], 0.028f, 8), poleFrame);
        if (champion)
        {
            u.Rigid("spine.003", Tube(MaterialSlot.Gunmetal, [new(0.14f, 1.38f, -0.20f), poleMount], 0.026f, 8), Id);
            u.Rigid("spine.003", Spike(MaterialSlot.Gold, 0.046f, 0.13f, 6), At(0f, poleLen, 0f) * poleFrame);
        }
        AttachOfficerSaberGuard(u, saberAim, elite, champion);
    }

    private static void AttachOfficerSaberGuard(UnitBuild u, Vector3 saberAim, bool elite, bool champion)
    {
        Matrix4x4 fist = Hands.Grip(u, "hand.R", saberAim);
        float gw = champion ? 0.25f : elite ? 0.17f : 0.11f;
        Vector2[] guard = [V(-gw, 0.16f), V(-gw * 0.45f, 0.09f), V(gw * 0.45f, 0.09f), V(gw, 0.18f),
            V(gw * 0.85f, 0.07f), V(0f, 0.06f), V(-gw * 0.85f, 0.07f)];
        u.Rigid("hand.R", Slab(MaterialSlot.Gold, champion ? 0.044f : 0.034f, 0.006f, guard), fist);
        if (elite)
        {
            u.Rigid("hand.R", Tube(MaterialSlot.Gold, [new(-gw * 0.72f, 0.09f, 0f), new(-gw * 0.64f, -0.02f, 0f),
                new(0f, -0.13f, 0f)], champion ? 0.018f : 0.015f, 6), fist);
        }
        if (!champion) return;
        u.Rigid("hand.R", Ball(MaterialSlot.Energy, 0.048f, 10), At(0f, 0.13f, 0.024f) * fist);
        u.Rigid("hand.R", Ball(MaterialSlot.Gold, 0.046f, 8), At(0f, -0.14f, 0f) * fist);
    }

    private static void AttachOfficerSidearm(UnitBuild u, bool elite, bool champion)
    {
        // Pistol held cleanly by a swept wooden grip inside a sculpted dark gloved fist, receiver/barrel sitting ABOVE.
        Vector3 gripAim = Vector3.Normalize(ScreenPlane.Mirrored(u, 1f, -0.10f, 0.99f));
        Matrix4x4 grip = StanceSpace.TurnedToward(u, "hand.L", Hands.Grip(u, "hand.L", gripAim), ScreenPlane.Toward(u));
        float barrelLen = champion ? 0.34f : elite ? 0.28f : 0.20f;
        float recH = champion ? 0.084f : elite ? 0.072f : 0.062f;
        float recW = champion ? 0.056f : elite ? 0.048f : 0.042f;
        // Swept walnut pistol grip + small brass butt cap peeking cleanly below the gloved pinky.
        u.Rigid("hand.L", Tube(MaterialSlot.Hide, [new(-0.022f, -0.090f, 0f), new(0.012f, 0.082f, 0f)], 0.026f, 8), grip);
        u.Rigid("hand.L", Box(MaterialSlot.Gold, 0.052f, 0.024f, 0.042f, 0.005f), At(-0.024f, -0.094f, 0f) * grip);
        // Sculpted dark charcoal-iron gloved fist: palm, curled front fingers, upper thumb wrap, & elite knuckle plate.
        u.Rigid("hand.L", Box(MaterialSlot.Gunmetal, 0.084f, 0.092f, 0.080f, 0.022f), At(-0.004f, 0.004f, 0.006f) * grip);
        u.Rigid("hand.L", Box(MaterialSlot.Gunmetal, 0.054f, 0.074f, 0.036f, 0.012f), At(0.022f, 0.002f, 0.034f) * grip);
        if (elite) u.Rigid("hand.L", Box(MaterialSlot.Armor, 0.034f, 0.060f, 0.018f, 0.006f), At(0.026f, 0.006f, 0.046f) * grip);
        u.Rigid("hand.L", Tube(MaterialSlot.Gunmetal, [new(-0.032f, 0.036f, 0.026f), new(0.024f, 0.058f, 0.032f)], 0.020f, 7), grip);
        // Brass trigger guard in front of knuckles + bright steel receiver & hammer sitting squarely ON TOP of the fist.
        u.Rigid("hand.L", Tube(MaterialSlot.Gold, [new(0.036f, 0.014f, 0f), new(0.102f, 0.020f, 0f), new(0.118f, 0.084f, 0f)],
            0.011f, 6), grip);
        u.Rigid("hand.L", Box(MaterialSlot.Plate, 0.15f, recH, recW, 0.008f), At(0.068f, 0.114f, 0f) * grip);
        u.Rigid("hand.L", Box(elite ? MaterialSlot.Gold : MaterialSlot.Plate, 0.042f, 0.038f, 0.026f, 0.005f), At(-0.006f, 0.152f, 0f) * grip);
        AttachSidearmBarrel(u, grip, barrelLen, recW, elite, champion);
    }

    private static void AttachSidearmBarrel(
        UnitBuild u, Matrix4x4 grip, float barrelLen, float recW, bool elite, bool champion)
    {
        Matrix4x4 alongX = Rot(0f, 0f, -90f);
        if (!elite)
        {
            // T1: Officer's service pistol bright steel slide & barrel.
            u.Rigid("hand.L", Box(MaterialSlot.Bone, barrelLen, 0.050f, recW * 0.86f, 0.007f),
                At(0.105f + (barrelLen * 0.5f), 0.122f, 0f) * grip);
            u.Rigid("hand.L", Box(MaterialSlot.Gold, 0.024f, 0.026f, 0.020f, 0.004f),
                At(0.095f + barrelLen, 0.152f, 0f) * grip);
            return;
        }
        // T2/T3: Revolver cylinder + gilded long barrel(s).
        u.Rigid("hand.L", Cyl(MaterialSlot.Gold, 0.044f, 0.078f, 10).Moved(alongX), At(0.105f, 0.120f, 0f) * grip);
        float upperY = champion ? 0.148f : 0.128f;
        u.Rigid("hand.L", Cyl(MaterialSlot.Bone, 0.026f, barrelLen, 8).Moved(alongX),
            At(0.135f + (barrelLen * 0.5f), upperY, 0f) * grip);
        u.Rigid("hand.L", Cyl(MaterialSlot.Gold, 0.034f, 0.036f, 8).Moved(alongX),
            At(0.135f + barrelLen, upperY, 0f) * grip);
        if (!champion) return;
        // T3: Grand Marshal over-under twin-barrel gilded officer pistol with glowing amber sight.
        u.Rigid("hand.L", Cyl(MaterialSlot.Armor, 0.026f, barrelLen * 0.94f, 8).Moved(alongX),
            At(0.135f + (barrelLen * 0.47f), 0.096f, 0f) * grip);
        u.Rigid("hand.L", Cyl(MaterialSlot.Gold, 0.034f, 0.036f, 8).Moved(alongX),
            At(0.135f + (barrelLen * 0.94f), 0.096f, 0f) * grip);
        u.Rigid("hand.L", Box(MaterialSlot.Energy, barrelLen * 0.52f, 0.022f, 0.022f, 0.004f),
            At(0.135f + (barrelLen * 0.52f), 0.182f, 0f) * grip);
    }
}
