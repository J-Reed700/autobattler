using System.Numerics;
using AstralBreach.Art.Units.Profile;
using PixelForge.Palette;
using PixelForge.Sdf;
using PixelForge.Shading;
using static Kit;
using static MutedStyles;

/// <summary>
/// Temporal Executioner (<c>temporal_executioner</c>): a grim broad-shouldered Chrono headsman clad in dark iron-and-teal
/// armored robes, layered pauldrons, armored greaves, and a hooded forged-iron visor helm with piercing cyan eyes,
/// gripping a properly angled Temporal Executioner's Greataxe upright at his right side and a heavy armored
/// executioner's gauntlet on his left. Elite layers on heavier twin-lame pauldrons, a recessed chronometric chest seal,
/// plated box tassets, and a larger glowing-edged clock-cleaver greataxe; Champion ascends into an ornate peaked
/// Executioner's Greathelm with swept iron crest-fins, a sweeping dark-teal executioner's cloak, heavy three-lame
/// pauldrons, and a monumental blazing Chronal Executioner's Great-Cleaver.
/// </summary>
public static partial class Designs
{
    private static UnitBuild TemporalExecutioner(Tier tier)
    {
        bool elite = tier >= Tier.Elite, king = tier == Tier.Champion;
        float girth = king ? 1.16f : elite ? 1.10f : 1.04f;
        var u = StyleExecutioner(new UnitBuild(Ual, UnitFaction.Chrono))
            .Standing("Sword_Idle", 0.3f)
            .Body(["head"], ("M_Main", MaterialSlot.Cloth), ("M_Joints", MaterialSlot.Gunmetal))
            .Paint(MaterialSlot.Armor, "hips", "thigh.L", "thigh.R")
            .Paint(MaterialSlot.Gunmetal, [.. Hands.Of("hand.L"), .. Hands.Of("hand.R")])
            .Bones(1.06f * girth, 1.02f, "spine.001", "spine.002", "spine.003")
            .Bones(1.04f * girth, 1.08f, "shoulder.L", "shoulder.R")
            .Bones(1.06f * girth, 1.02f, "upper_arm.L", "upper_arm.R", "forearm.L", "forearm.R")
            .Bones(1.08f * girth, 1.02f, "thigh.L", "thigh.R", "shin.L", "shin.R")
            .Bones(1.10f, 1.10f, "hand.L", "hand.R")
            .Scaled(1.06f * tier.Size());
        ChestSquare.Level(u);
        TokenStance.Square(u, knees: 14f, headOn: true);
        ExecutionerPose(u);
        AttachExecutionerArmor(u, elite, king);
        AttachExecutionerHead(u, elite, king);
        AttachExecutionerGreataxe(u, elite, king);
        return u;
    }

    private static UnitBuild StyleExecutioner(UnitBuild u) => u
        .Style(MaterialSlot.Cloth, SurfaceStyle.Matte(Rgb.FromHex("#12262e")))
        .Style(MaterialSlot.Hide, SurfaceStyle.Matte(Rgb.FromHex("#1c323a")))
        .Style(MaterialSlot.Armor, Dulled("#2c5f68", 0.14f))
        .Style(MaterialSlot.Plate, SurfaceStyle.Metal(Rgb.FromHex("#a8b8bc")))
        .Style(MaterialSlot.Trim, Dulled("#d4a84c", 0.12f))
        .Style(MaterialSlot.Gold, Dulled("#eac05e", 0.12f))
        .Style(MaterialSlot.Gunmetal, Dulled("#2e3a42", 0.10f))
        .Style(MaterialSlot.Abyss, SurfaceStyle.Matte(Rgb.FromHex("#070e12")))
        .Style(MaterialSlot.Energy, Capped("#4df8de"))
        .Glow(Rgb.FromHex("#4df8de"))
        .Backdropped(Rgb.FromHex("#0c2026"));

    private static void ExecutionerPose(UnitBuild u)
    {
        Posing.Mirror(u, ".R", "spine.003", "shoulder");
        Reach.Aim(u, "upper_arm.R", "shoulder.R", new Vector3(-0.44f, -0.88f, 0.16f));
        Reach.Aim(u, "forearm.R", "upper_arm.R", new Vector3(-0.46f, -0.18f, 0.86f));
        Reach.Aim(u, "upper_arm.L", "shoulder.L", new Vector3(0.46f, -0.86f, 0.14f));
        Reach.Aim(u, "forearm.L", "upper_arm.L", new Vector3(0.28f, -0.78f, 0.54f));
        Hands.Curl(u, "hand.L", 78f);
        Hands.Curl(u, "hand.R", 78f);
    }

    private static void AttachExecutionerArmor(UnitBuild u, bool elite, bool king)
    {
        u.With(
            new Breastplate { Plate = MaterialSlot.Gunmetal, Trim = MaterialSlot.Trim, Keel = elite ? MaterialSlot.Trim : null,
                Width = king ? 1.16f : elite ? 1.10f : 1.04f, BoldCollar = elite,
                Plackart = elite ? MaterialSlot.Armor : null, PlackartTrim = true },
            new ScallopedSkirt { Cloth = MaterialSlot.Cloth, Belt = MaterialSlot.Gunmetal,
                Buckle = elite ? null : MaterialSlot.Trim,
                Hem = king ? 0.34f : 0.42f, Apron = 0.56f, Flare = king ? 1.32f : 1.18f },
            new Tabard { Cloth = MaterialSlot.Hide, Trim = MaterialSlot.Trim, Belt = null,
                Top = 1.00f, Hem = king ? 0.44f : 0.52f, Sweep = 46f, Star = elite },
            new PlatePauldrons { Plate = MaterialSlot.Armor, Trim = king ? MaterialSlot.Gold : MaterialSlot.Trim,
                Lames = king ? 3 : elite ? 2 : 1, Size = king ? 1.14f : elite ? 1.04f : 0.92f, Tip = 34f,
                Offset = new Vector3(king ? 0.048f : 0.032f, 0.018f, -0.01f) },
            new LimbPlate { Bone = "forearm.L", Span = new(0.14f, 0.88f),
                Radii = new(king ? 0.076f : 0.068f, king ? 0.062f : 0.056f),
                Plate = MaterialSlot.Armor, Rim = MaterialSlot.Trim },
            new Gauntlets { Plate = MaterialSlot.Gunmetal, Trim = MaterialSlot.Trim, Size = elite ? 1.12f : 1.06f,
                ClosedCuff = true },
            new Greaves { Plate = MaterialSlot.Armor, Trim = MaterialSlot.Trim,
                Knee = elite ? MaterialSlot.Gold : MaterialSlot.Gunmetal, Pointed = elite,
                Girth = king ? 1.14f : 1.08f, Sabatons = king ? 1.18f : 1.08f });
        AttachExecutionerUpgrades(u, elite, king);
    }

    private static void AttachExecutionerUpgrades(UnitBuild u, bool elite, bool king)
    {
        if (elite)
        {
            u.With(
                new BoxTassets { Plate = MaterialSlot.Gunmetal, Edge = MaterialSlot.Trim,
                    Lames = king ? 2 : 1, Width = king ? 1.02f : 0.96f, Offset = 0.014f },
                new Rerebraces { Plate = MaterialSlot.Gunmetal, Trim = MaterialSlot.Trim });
            Matrix4x4 seal = Symmetry.ChestFrame(u, 1.35f, king ? 0.228f : 0.214f, "spine.002");
            u.Rigid("spine.002", Torus.Of(MaterialSlot.Gold, 0.068f, 0.016f, 18, 7).Moved(Rot(90f)), seal);
            u.Rigid("spine.002", Cyl(MaterialSlot.Abyss, 0.058f, 0.022f, 14).Moved(Rot(90f)), seal);
            u.Rigid("spine.002", Ball(MaterialSlot.Energy, 0.028f, 8), At(0f, 0f, 0.010f) * seal);
            AttachExecutionerBelt(u, king);
        }
        if (!king) return;
        u.With(
            new HighCollar { Plate = MaterialSlot.Gunmetal, Trim = MaterialSlot.Gold,
                Height = 1.54f, Flare = 1.10f, Sweep = 148f },
            new Cape { Cloth = MaterialSlot.Cloth, Trim = MaterialSlot.Gold, Collar = false,
                Hem = 0.20f, Flare = 1.78f, Panels = 2, BackOffset = 0.05f });
    }

    private static void AttachExecutionerBelt(UnitBuild u, bool king)
    {
        // Proud armored waist belt & chronometric buckle cleanly enclosing the cuirass/skirt/tasset seam on T2 and T3.
        float rx = king ? 0.246f : 0.232f, rz = king ? 0.216f : 0.206f;
        Vector2 plan = new(1f, rz / rx);
        MaterialSlot rim = king ? MaterialSlot.Gold : MaterialSlot.Trim;
        u.Rigid("hips", Shell(MaterialSlot.Abyss, [V(rx, 0.946f), V(rx + 0.008f, 0.960f),
            V(rx + 0.008f, 1.022f), V(rx, 1.036f)], 0.028f, 360f, plan, 90f, 22), Id);
        u.Rigid("hips", Shell(rim, [V(rx + 0.004f, 1.024f), V(rx + 0.012f, 1.034f),
            V(rx + 0.012f, 1.050f), V(rx + 0.004f, 1.056f)], 0.024f, 360f, plan, 90f, 22), Id);
        u.Rigid("hips", Shell(MaterialSlot.Plate, [V(rx + 0.002f, 0.936f), V(rx + 0.008f, 0.944f),
            V(rx + 0.008f, 0.956f), V(rx + 0.002f, 0.962f)], 0.022f, 360f, plan, 90f, 22), Id);
        Matrix4x4 buckle = Symmetry.ChestFrame(u, 0.992f, rz + 0.022f, "hips");
        float bw = king ? 0.104f : 0.094f, bh = king ? 0.088f : 0.080f;
        u.Rigid("hips", Box(rim, bw, bh, 0.028f, 0.006f), buckle);
        u.Rigid("hips", Box(MaterialSlot.Abyss, bw * 0.66f, bh * 0.62f, 0.032f, 0.004f), buckle);
        u.Rigid("hips", Ball(king ? MaterialSlot.Energy : MaterialSlot.Plate, king ? 0.022f : 0.018f, 8),
            At(0f, 0f, 0.016f) * buckle);
    }

    private static void AttachExecutionerHead(UnitBuild u, bool elite, bool king)
    {
        u.With(
            new Greathelm { Metal = MaterialSlot.Gunmetal, Trim = king ? MaterialSlot.Gold : MaterialSlot.Trim,
                Hem = MaterialSlot.Cloth, Dome = king ? 1.04f : 0.84f, Drop = 0.98f, Flare = king ? 0.12f : 0.04f,
                Ridge = true, Brow = king ? 0.014f : 0.010f, Tee = false,
                Nasal = king ? MaterialSlot.Gold : MaterialSlot.Plate,
                Slit = MaterialSlot.Abyss, Visor = 0.030f, VisorSweep = 104f, Recess = MaterialSlot.Abyss },
            Faces.ExpVisorEyes(new Vector3(0f, 1.712f, 0.134f), "#4df8de", "#ecfffc"));
        if (!king)
        {
            Seat hood = Seat.On("head").Resized(new Vector3(0f, 1.54f, -0.015f), elite ? 1.20f : 1.18f);
            u.With(new Hood { Seat = hood, Cloth = MaterialSlot.Cloth,
                Trim = elite ? MaterialSlot.Trim : MaterialSlot.Armor });
            return;
        }
        Matrix4x4 helm = ViewerFrame.On(u, "head", new Vector3(0f, 1.84f, 0.01f));
        Vector2[] crest = [V(-0.034f, -0.02f), V(0.034f, -0.02f), V(0.024f, 0.14f), V(0f, 0.22f), V(-0.024f, 0.14f)];
        u.Rigid("head", Slab(MaterialSlot.Gold, 0.036f, 0.006f, crest), helm);
        u.Rigid("head", Box(MaterialSlot.Energy, 0.016f, 0.09f, 0.042f, 0.004f), At(0f, 0.09f, 0.004f) * helm);
        Vector2[] fin = [V(0.09f, -0.08f), V(0.22f, 0.04f), V(0.26f, 0.14f), V(0.14f, 0.07f), V(0.08f, -0.02f)];
        Symmetry.Pair(u, "head", Slab(MaterialSlot.Plate, 0.026f, 0.006f, fin), Id, helm);
        Symmetry.Pair(u, "head", Box(MaterialSlot.Gold, 0.048f, 0.024f, 0.034f, 0.005f), At(0.11f, -0.05f, 0.004f), helm);
    }

    private static void AttachExecutionerGreataxe(UnitBuild u, bool elite, bool king)
    {
        Vector3 aim = new(-0.18f, 0.96f, 0.18f);
        Matrix4x4 fist = StanceSpace.TurnedToward(u, "hand.R", Hands.Grip(u, "hand.R", aim), ScreenPlane.Toward(u));
        float below = king ? 0.54f : elite ? 0.48f : 0.42f, above = king ? 0.78f : elite ? 0.70f : 0.60f;
        Vector3[] pts = [new(0, -below, 0), new(0, -0.07f, 0), new(0, -0.05f, 0),
            new(0, 0.05f, 0), new(0, 0.07f, 0), new(0, above, 0)];
        u.Rigid("hand.R", Tube(MaterialSlot.Gunmetal, pts, [0.024f, 0.024f, 0.017f, 0.017f, 0.024f, 0.028f], 8), fist);
        u.Rigid("hand.R", Cyl(MaterialSlot.Gold, 0.040f, 0.044f, 10), At(0f, 0.14f, 0f) * fist);
        u.Rigid("hand.R", Spike(MaterialSlot.Trim, 0.032f, 0.16f, 6).Moved(Rot(0, 0, 180)), At(0f, -below, 0f) * fist);
        ExecutionerAxeHead(u, At(0f, above - 0.06f, 0f) * fist, elite, king);
    }

    private static void ExecutionerAxeHead(UnitBuild u, Matrix4x4 head, bool elite, bool king)
    {
        float w = king ? 0.42f : elite ? 0.34f : 0.26f, h = king ? 0.40f : elite ? 0.33f : 0.26f;
        Vector2[] blade = [V(-0.02f, -h * 0.42f), V(-w * 0.78f, -h * 0.96f), V(-w, -h * 0.24f),
            V(-w * 0.96f, h * 0.48f), V(-w * 0.68f, h * 0.96f), V(-0.02f, h * 0.44f)];
        u.Rigid("hand.R", Slab(MaterialSlot.Plate, 0.028f, 0.007f, blade), head);
        u.Rigid("hand.R", Box(MaterialSlot.Gunmetal, 0.095f, h * 0.90f, 0.052f, 0.008f), head);
        u.Rigid("hand.R", Torus.Of(MaterialSlot.Gold, elite ? 0.088f : 0.064f, 0.020f, 18, 7).Moved(Rot(90f)), head);
        if (elite)
        {
            u.Rigid("hand.R", Ball(MaterialSlot.Energy, king ? 0.044f : 0.032f, 10), head);
            Vector2[] edge = [V(-w * 0.66f, -h * 0.86f), V(-w * 0.84f, -h * 1.00f), V(-w * 1.08f, -h * 0.24f),
                V(-w * 1.04f, h * 0.50f), V(-w * 0.74f, h * 1.02f), V(-w * 0.58f, h * 0.86f),
                V(-w * 0.86f, h * 0.38f), V(-w * 0.88f, -h * 0.22f)];
            u.Rigid("hand.R", Slab(MaterialSlot.Energy, 0.034f, 0.004f, edge), head);
        }
        u.Rigid("hand.R", Spike(MaterialSlot.Plate, 0.036f, king ? 0.24f : 0.16f, 5).Moved(Rot(0, 0, -90)),
            At(0.04f, 0f, 0f) * head);
        u.Rigid("hand.R", Spike(king ? MaterialSlot.Energy : MaterialSlot.Plate, 0.038f, king ? 0.32f : 0.20f, 6),
            At(0f, h * 0.44f, 0f) * head);
        if (king) u.Rigid("hand.R", Clockwork.Needle(MaterialSlot.Gold, 0.24f, 0.038f, 0.032f),
            At(-w * 0.36f, 0f, 0.018f) * head);
    }
}
