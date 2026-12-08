using System.Numerics;
using AstralBreach.Art.Units.Profile;
using PixelForge.Palette;
using PixelForge.Sdf;
using PixelForge.Shading;
using static Kit;
using static MutedStyles;

/// <summary>
/// Chrono-Vector Skirmisher (<c>enemy_vector_skirmisher</c>): a sleek tactical Vector Shock-Knight clad in layered
/// dark-steel and gold armor with a visored war-helm, glowing energy sabre, and forearm-mounted shield. Standard is a
/// lean armored shock-trooper with a steel-and-cyan sabre and compact hex buckler; Elite upgrades with 2-lame
/// pauldrons, armored high gorget collar, helm crest, dead-centered cyan chest chevron, gold-trimmed combat half-cape,
/// cyan plasma blade, and energized hex buckler; Champion ascends to a heroic Vector Vanguard Captain with a towering
/// crested gold war-helm, broad 3-lame pauldrons, flowing full dark battle-cape with gold hem trim, grand hardlight
/// Vanguard kite-hex shield, and blazing plasma-gold longsword.
/// </summary>
public static partial class Designs
{
    private static UnitBuild EnemyVectorSkirmisher(Tier tier)
    {
        bool elite = tier >= Tier.Elite, champion = tier == Tier.Champion;
        float torsoW = champion ? 1.18f : elite ? 1.10f : 1.02f;
        float limbW = champion ? 1.14f : elite ? 1.06f : 1.00f;
        var u = StyleChronoVector(new UnitBuild(Ual, UnitFaction.Chrono))
            .Standing("Sword_Idle", 0.3f)
            .Body(["head"], ("M_Main", MaterialSlot.Hide), ("M_Joints", MaterialSlot.Gunmetal))
            .Paint(MaterialSlot.Hide, "neck")
            .Paint(MaterialSlot.Plate, [.. Hands.Of("hand.L"), .. Hands.Of("hand.R")])
            .Bones(torsoW, 1.02f, "spine.001", "spine.002", "spine.003")
            .Bones(champion ? 1.12f : elite ? 1.08f : 1.02f, champion ? 1.24f : elite ? 1.14f : 1.04f,
                "shoulder.L", "shoulder.R")
            .Bones(limbW, 1.02f, "upper_arm.L", "upper_arm.R", "forearm.L", "forearm.R")
            .Bones(limbW, 1.02f, "thigh.L", "thigh.R", "shin.L", "shin.R")
            .Bones(1.12f, 1.12f, [.. Hands.Of("hand.L"), .. Hands.Of("hand.R")])
            .Scaled((champion ? 1.04f : elite ? 1.02f : 1.00f) * tier.Size());

        ChestSquare.Level(u);
        TokenStance.Square(u, knees: 18f, headOn: true);
        VectorSkirmisherPose(u, elite, champion);
        AttachVectorSkirmisherKit(u, tier, elite, champion);
        return u;
    }

    private static UnitBuild StyleChronoVector(UnitBuild u) => u
        .Style(MaterialSlot.Hide, SurfaceStyle.Matte(Rgb.FromHex("#202830")))
        .Style(MaterialSlot.Cloth, SurfaceStyle.Matte(Rgb.FromHex("#1a2632")))
        .Style(MaterialSlot.Gunmetal, SurfaceStyle.Satin(Rgb.FromHex("#3c4854")))
        .Style(MaterialSlot.Armor, SurfaceStyle.Satin(Rgb.FromHex("#566c7e")))
        .Style(MaterialSlot.Plate, SurfaceStyle.Satin(Rgb.FromHex("#a8bcc8")))
        .Style(MaterialSlot.Trim, Dulled("#f0a428", 0.08f))
        .Style(MaterialSlot.Abyss, SurfaceStyle.Matte(Rgb.FromHex("#080e14")))
        .Style(MaterialSlot.Energy, Capped("#38f2ff"))
        .Style(MaterialSlot.Lava, Capped("#ffae28"))
        .Style(MaterialSlot.Crystal, Capped("#70ffff"))
        .Glow(Rgb.FromHex("#38f2ff"))
        .Backdropped(Rgb.FromHex("#0d1822"));

    /// <summary>
    /// Shared chest-emblem frame for Chrono-Vector troopers: aligns <see cref="Symmetry.ChestFrame"/> onto the exact
    /// screen-space midline of the squared head visor so chest cores never drift right under three-quarter yaw.
    /// </summary>
    private static Matrix4x4 VectorChestFrame(UnitBuild u, float y, float forward)
    {
        Matrix4x4 chest = Symmetry.ChestFrame(u, y, forward, "spine.002");
        Vector3 headAt = StanceSpace.Posed(u, "head", new Vector3(0f, 1.71f, 0.13f));
        Vector3 mid = (Limbs.Head(u, "upper_arm.L") + Limbs.Head(u, "upper_arm.R")) * 0.5f;
        float alignX = Vector3.Dot(headAt - mid, ScreenPlane.Across(u));
        return At(alignX, 0f, 0f) * chest;
    }

    private static FaceSet SkirmisherVisorEyes()
    {
        var ink = Stamp.Palette(('G', "#e4ffff"), ('g', "#38f2ff"));
        Stamp eyes = Stamp.Mirrored(ink, 0, "gGG.");
        return new FaceSet([new FaceMark(new Vector3(0f, 1.714f, 0.132f), Vector3.UnitZ, eyes, Small: eyes,
            Skin: MaterialSlot.Abyss, Reach: 0.14f)]);
    }

    private static void VectorSkirmisherPose(UnitBuild u, bool elite, bool champion)
    {
        Posing.Mirror(u, ".R", "spine.003", "shoulder");
        float spread = champion ? 0.60f : elite ? 0.57f : 0.54f;
        Reach.Aim(u, "upper_arm.R", "shoulder.R", new Vector3(-spread, -0.78f, 0.16f));
        Reach.Aim(u, "forearm.R", "upper_arm.R", new Vector3(-0.52f, -0.06f, 0.84f));
        Reach.Aim(u, "upper_arm.L", "shoulder.L", new Vector3(spread, -0.78f, 0.16f));
        Reach.Aim(u, "forearm.L", "upper_arm.L", new Vector3(0.70f, -0.22f, 0.66f));
        Hands.Curl(u, "hand.L", 74f);
    }

    private static void AttachVectorSkirmisherKit(UnitBuild u, Tier tier, bool elite, bool champion)
    {
        u.With(
            new Greathelm
            {
                Metal = MaterialSlot.Armor, Trim = MaterialSlot.Trim, Hem = MaterialSlot.Gunmetal,
                Dome = 0.88f, Drop = 0.90f, Flare = champion ? 0.18f : 0.12f, Ridge = true,
                Brow = champion ? 0.030f : elite ? 0.022f : 0.016f, Tee = false, Nasal = elite ? MaterialSlot.Trim : null,
                Visor = 0.032f, VisorSweep = 112f, Slit = MaterialSlot.Abyss, Recess = MaterialSlot.Abyss,
            },
            SkirmisherVisorEyes(),
            new Breastplate
            {
                Plate = MaterialSlot.Armor, Trim = MaterialSlot.Trim, Width = champion ? 1.18f : elite ? 1.10f : 1.02f,
                Keel = null, BoldCollar = elite, Plackart = MaterialSlot.Gunmetal, PlackartTrim = true,
            },
            new PlatePauldrons
            {
                Plate = MaterialSlot.Armor, Trim = MaterialSlot.Trim, Lames = champion ? 3 : elite ? 2 : 1,
                Size = champion ? 1.18f : elite ? 1.05f : 0.92f, Tip = 34f,
                Offset = champion ? new(0.044f, 0.014f, -0.006f) : elite ? new(0.028f, 0.008f, -0.004f) : new(0.010f, 0.004f, 0f),
            },
            new Gauntlets { Plate = MaterialSlot.Armor, Trim = MaterialSlot.Trim, Size = champion ? 1.14f : elite ? 1.06f : 1.00f, Banded = false, ClosedCuff = true },
            new Tassets { Plate = MaterialSlot.Gunmetal, Trim = MaterialSlot.Trim, Belt = MaterialSlot.Trim, Size = champion ? 0.98f : elite ? 0.92f : 0.86f, Tabard = MaterialSlot.Cloth },
            new Greaves { Plate = MaterialSlot.Armor, Trim = MaterialSlot.Trim, Knee = champion ? MaterialSlot.Trim : MaterialSlot.Plate, Pointed = true, Sabatons = champion ? 1.24f : elite ? 1.14f : 1.00f },
            VectorSkirmisherBlade(tier));

        AttachSkirmisherHelm(u, elite, champion);
        AttachSkirmisherCoreAndCape(u, elite, champion);
        AttachSkirmisherShield(u, elite, champion);
    }

    private static void AttachSkirmisherHelm(UnitBuild u, bool elite, bool champion)
    {
        Matrix4x4 head = ViewerFrame.On(u, "head", new Vector3(0f, 1.71f, 0f));
        Symmetry.Pair(u, "head", [
            Box(MaterialSlot.Gunmetal, 0.030f, 0.090f, 0.070f, 0.006f).Moved(At(0.110f, 0f, 0f)),
            Box(MaterialSlot.Trim, 0.024f, 0.026f, 0.076f, 0.004f).Moved(At(0.114f, 0.026f, 0f)),
        ], Id, head);
        if (!elite) return;

        u.With(
            new VectorCrest
            {
                Crown = new(0f, 1.84f, 0f),
                Metal = champion ? MaterialSlot.Trim : MaterialSlot.Armor,
                Edge = champion ? MaterialSlot.Energy : MaterialSlot.Trim,
                Height = champion ? 0.25f : 0.15f,
                Thickness = champion ? 0.044f : 0.034f,
            },
            new HighCollar
            {
                Plate = MaterialSlot.Gunmetal, Trim = MaterialSlot.Trim,
                Height = champion ? 1.60f : 1.54f, Flare = champion ? 1.16f : 1.08f, Width = champion ? 1.14f : 1.06f,
            });
        if (!champion) return;

        // Clean sculpted gold brow-and-temple trim hugging the Vanguard Captain's war-helm contour.
        Symmetry.Pair(u, "head",
            Box(MaterialSlot.Trim, 0.028f, 0.046f, 0.082f, 0.005f).Moved(At(0.116f, 0.056f, 0f)), Id, head);
    }

    private static void AttachSkirmisherCoreAndCape(UnitBuild u, bool elite, bool champion)
    {
        if (!elite) return;
        Matrix4x4 chest = VectorChestFrame(u, 1.34f, champion ? 0.208f : 0.192f);
        float cw = champion ? 0.106f : 0.084f;
        u.Rigid("spine.002", Slab(MaterialSlot.Trim, 0.032f, 0.005f,
            [V(0f, -cw * 0.95f), V(cw, cw * 0.45f), V(cw * 0.65f, cw * 0.95f), V(0f, cw * 0.18f),
                V(-cw * 0.65f, cw * 0.95f), V(-cw, cw * 0.45f)]), chest);
        u.Rigid("spine.002", Slab(MaterialSlot.Energy, 0.038f, 0.004f,
            [V(0f, -cw * 0.62f), V(cw * 0.66f, cw * 0.34f), V(cw * 0.42f, cw * 0.64f), V(0f, cw * 0.08f),
                V(-cw * 0.42f, cw * 0.64f), V(-cw * 0.66f, cw * 0.34f)]), chest);
        u.With(
            new Rerebraces { Plate = MaterialSlot.Gunmetal, Trim = MaterialSlot.Trim },
            new BoxTassets { Plate = MaterialSlot.Gunmetal, Edge = MaterialSlot.Trim, Lames = champion ? 2 : 1, Width = champion ? 1.00f : 0.94f },
            new Cape
            {
                Cloth = MaterialSlot.Cloth, Trim = MaterialSlot.Trim, Collar = false,
                Hem = champion ? 0.24f : 0.56f, Torn = false,
                Flare = champion ? 2.02f : 1.76f, Panels = 1, BackOffset = 0.04f,
                HemHeight = champion ? 0.044f : 0.040f,
            });
    }

    private static void AttachSkirmisherShield(UnitBuild u, bool elite, bool champion)
    {
        Vector3 mount = new(0.68f, 1.441f, -0.068f);
        Vector3 face = champion ? new(0.32f, 0f, 0.95f) : new(0.38f, 0f, 0.92f);
        float standoff = champion ? 0.22f : 0.20f;
        if (champion)
        {
            AttachVanguardKiteShield(u, mount, face, standoff);
            return;
        }

        float radius = elite ? 0.205f : 0.160f;
        float depth = elite ? 0.030f : 0.026f;
        u.With(new HexTarge
        {
            Arm = "forearm.L", Mount = mount, Face = face, Radius = radius, Depth = depth, Standoff = standoff,
            Board = MaterialSlot.Gunmetal, Rim = MaterialSlot.Trim, RimWidth = elite ? 0.034f : 0.028f, Pointy = true,
        });
        if (!elite) return;
        Matrix4x4 board = At(0f, 0f, standoff + (depth * 0.65f)) * LimbFrame.Square(u, "forearm.L", mount, face, Vector3.UnitY);
        u.Rigid("forearm.L", Box(MaterialSlot.Energy, 0.038f, radius * 1.12f, 0.018f, 0.004f), board);
    }

    private static void AttachVanguardKiteShield(UnitBuild u, Vector3 mount, Vector3 face, float standoff)
    {
        // Grand hardlight-cored Vanguard kite-hex shield stood cleanly in front of the left gauntlet with zero hand clip.
        Matrix4x4 board = At(0f, -0.02f, standoff) * LimbFrame.Square(u, "forearm.L", mount, face, Vector3.UnitY);
        Vector2[] outer = [V(0f, 0.34f), V(0.21f, 0.20f), V(0.23f, -0.04f), V(0f, -0.38f), V(-0.23f, -0.04f), V(-0.21f, 0.20f)];
        Vector2[] inner = [.. outer.Select(p => p * 0.80f)];
        Vector2[] core = [V(0f, 0.20f), V(0.085f, 0.05f), V(0f, -0.22f), V(-0.085f, 0.05f)];
        u.Rigid("forearm.L", Slab(MaterialSlot.Trim, 0.036f, 0.006f, outer), board);
        u.Rigid("forearm.L", Slab(MaterialSlot.Gunmetal, 0.032f, 0.005f, inner), At(0f, 0f, 0.010f) * board);
        u.Rigid("forearm.L", Slab(MaterialSlot.Energy, 0.022f, 0.004f, core), At(0f, 0f, 0.022f) * board);
        u.Rigid("forearm.L", Box(MaterialSlot.Trim, 0.26f, 0.030f, 0.020f, 0.004f), At(0f, 0.05f, 0.026f) * board);
    }

    private static ValkyrieSword VectorSkirmisherBlade(Tier tier) => tier switch
    {
        Tier.Standard => new ValkyrieSword { Aim = new(-0.48f, 0.84f, 0.20f), Length = 0.78f, Width = 0.046f, Below = 0.18f, Quillons = 0.12f, Blade = MaterialSlot.Plate, Fuller = MaterialSlot.Energy, Guard = MaterialSlot.Trim, Haft = MaterialSlot.Gunmetal },
        Tier.Elite => new ValkyrieSword { Aim = new(-0.48f, 0.84f, 0.20f), Length = 0.90f, Width = 0.054f, Below = 0.20f, Quillons = 0.14f, Winged = true, Blade = MaterialSlot.Energy, Fuller = MaterialSlot.Plate, Guard = MaterialSlot.Trim, Haft = MaterialSlot.Gunmetal },
        _ => new ValkyrieSword { Aim = new(-0.48f, 0.84f, 0.20f), Length = 1.02f, Width = 0.064f, Below = 0.22f, Quillons = 0.16f, Winged = true, Blade = MaterialSlot.Energy, Fuller = MaterialSlot.Lava, Guard = MaterialSlot.Trim, Haft = MaterialSlot.Gunmetal },
    };
}
