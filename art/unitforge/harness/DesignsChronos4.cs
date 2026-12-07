using System.Numerics;
using AstralBreach.Art.Units.Profile;
using PixelForge.Palette;
using PixelForge.Sdf;
using PixelForge.Shading;
using static Kit;
using static MutedStyles;

/// <summary>
/// CHRONOS-4, Temporal Archon (<c>chronos4_temporal_archon</c>): a majestic, imposing clockwork Construct Archon clad
/// in substantial bronze-and-obsidian plate armor with a crisp glowing golden hourglass chest core, a sculpted regal
/// crowned clockwork-helm with burning golden eyes, broad layered bronze-and-gold pauldrons, sweeping precision
/// clockwork armillary rings aligned in the viewer plane, and a commanding escalating temporal halberd. Standard
/// wields an astrolabe temporal spear backed by a single gilded armillary ring and three-spire clockwork crown; Elite
/// upgrades with a high collar, armored tassets, twin-lame pauldrons, a five-spire sundial crown, broader winged
/// armillary rings, a glowing left-hand hourglass catalyst, and a gilded temporal war-halberd; Champion ascends with
/// a monumental grand armillary array, a sovereign clockwork halo crown, a flared split midnight-teal cape, and a
/// towering blazing Temporal Great-Halberd.
/// </summary>
public static partial class Designs
{
    private static UnitBuild Chronos4(Tier tier)
    {
        bool elite = tier >= Tier.Elite, king = tier == Tier.Champion;
        var u = Chronos4Palette(new UnitBuild(Ual, UnitFaction.Chrono)
            .Standing("Idle_Loop", 0.3f)
            .Body(["head"], ("M_Main", MaterialSlot.Cloth), ("M_Joints", MaterialSlot.Gunmetal))
            .Paint(MaterialSlot.Gunmetal, "neck", "thigh.L", "thigh.R")
            .Paint(MaterialSlot.Gold, [.. Hands.Of("hand.R")])
            .Paint(MaterialSlot.Armor, [.. Hands.Of("hand.L")])
            .Bones(king ? 1.24f : elite ? 1.18f : 1.12f, 1.08f, "spine.001")
            .Bones(king ? 1.34f : elite ? 1.26f : 1.18f, 1.10f, "spine.002", "spine.003")
            .Bones(king ? 1.16f : elite ? 1.12f : 1.06f, king ? 1.26f : elite ? 1.20f : 1.12f, "shoulder.L", "shoulder.R")
            .Bones(king ? 1.26f : elite ? 1.20f : 1.14f, 1.12f, "upper_arm.L", "upper_arm.R", "forearm.L", "forearm.R")
            .Bones(king ? 1.26f : elite ? 1.20f : 1.14f, 1.10f, "thigh.L", "thigh.R", "shin.L", "shin.R")
            .Bones(1.12f, 1.12f, "hand.L", "hand.R")
            .Bones(1.24f, 1.10f, [.. Hands.Digits("hand.L"), .. Hands.Digits("hand.R")])
            .Scaled(1.20f * tier.Size()));
        ChestSquare.Level(u);
        TokenStance.Square(u, knees: 12f, headOn: true);
        Chronos4Pose(u);
        Chronos4Helm(u, elite, king);
        Chronos4ChestCore(u, elite, king);
        Chronos4Armor(u, elite, king);
        Chronos4ArmillaryBack(u, elite, king);
        Chronos4Halberd(u, tier);
        return u;
    }

    private static UnitBuild Chronos4Palette(UnitBuild u) => u
        .Style(MaterialSlot.Armor, Dulled("#6e5238", 0.12f))
        .Style(MaterialSlot.Plate, Dulled("#dfd0ae", 0.12f))
        .Style(MaterialSlot.Trim, Dulled("#dba23c", 0.14f))
        .Style(MaterialSlot.Gold, Dulled("#f4c652", 0.14f))
        .Style(MaterialSlot.Cloth, SurfaceStyle.Matte(Rgb.FromHex("#142e36")))
        .Style(MaterialSlot.Gunmetal, Dulled("#263038", 0.10f))
        .Style(MaterialSlot.Abyss, SurfaceStyle.Matte(Rgb.FromHex("#0a0e12")))
        .Style(MaterialSlot.Energy, Capped("#ffd84a"))
        .Glow(Rgb.FromHex("#ffd84a"))
        .Backdropped(Rgb.FromHex("#0e2228"));

    private static void Chronos4Pose(UnitBuild u)
    {
        Posing.Mirror(u, ".R", "spine.003", "shoulder");
        Reach.Aim(u, "upper_arm.R", "shoulder.R", new Vector3(-0.46f, -0.86f, 0.18f));
        Reach.Aim(u, "forearm.R", "upper_arm.R", new Vector3(-0.34f, -0.08f, 0.92f));
        Reach.Aim(u, "upper_arm.L", "shoulder.L", new Vector3(0.64f, -0.74f, 0.16f));
        Reach.Aim(u, "forearm.L", "upper_arm.L", new Vector3(0.56f, -0.10f, 0.80f));
        Hands.Curl(u, "hand.L", 62f);
    }

    private static void Chronos4Helm(UnitBuild u, bool elite, bool king)
    {
        u.With(
            new Greathelm { Metal = MaterialSlot.Gunmetal, Trim = MaterialSlot.Gold, Hem = MaterialSlot.Armor,
                Dome = king ? 0.58f : 0.74f, Flare = 0.16f, Brow = 0.012f, Nasal = MaterialSlot.Gold,
                Slit = MaterialSlot.Abyss, Recess = MaterialSlot.Abyss, Visor = 0.034f, VisorSweep = 104f,
                Tee = false, Ridge = false },
            Faces.ExpVisorEyes(new Vector3(0f, 1.712f, 0.134f), "#ffd84a", "#fffbe6"));
        Matrix4x4 head = ViewerFrame.On(u, "head", new Vector3(0f, 1.80f, 0f));
        float h = king ? 0.24f : elite ? 0.18f : 0.13f;
        Vector2[] center = [V(-0.036f, -0.01f), V(0.036f, -0.01f), V(0.022f, h * 0.70f), V(0f, h),
            V(-0.022f, h * 0.70f)];
        u.Rigid("head", Slab(MaterialSlot.Gold, 0.036f, 0.006f, center), head);
        Vector2[] sideSpire = [V(0.062f, -0.02f), V(0.118f, -0.02f), V(0.145f, h * 0.76f), V(0.088f, h * 0.56f)];
        u.Rigid("head", Slab(MaterialSlot.Gold, 0.034f, 0.006f, sideSpire), head);
        u.Rigid("head", Slab(MaterialSlot.Gold, 0.034f, 0.006f, sideSpire), Mirror * head);
        if (elite)
        {
            Vector2[] outer = [V(0.105f, -0.04f), V(0.24f, 0.09f), V(0.21f, 0.16f), V(0.095f, 0.04f)];
            u.Rigid("head", Slab(MaterialSlot.Trim, 0.030f, 0.006f, outer), At(0f, 0f, -0.02f) * head);
            u.Rigid("head", Slab(MaterialSlot.Trim, 0.030f, 0.006f, outer), Mirror * At(0f, 0f, -0.02f) * head);
            u.Rigid("head", Ball(MaterialSlot.Energy, 0.032f, 10), At(0f, 0.06f, 0.028f) * head);
        }
        if (!king) return;
        Matrix4x4 halo = ViewerFrame.On(u, "head", new Vector3(0f, 1.90f, 0f), 0.24f);
        u.Rigid("head", Torus.Of(MaterialSlot.Gold, 0.34f, 0.032f, 28, 9).Moved(Rot(90f)), halo);
        for (int k = 0; k < 4; k++)
        {
            u.Rigid("head", Box(MaterialSlot.Gold, 0.055f, 0.10f, 0.038f, 0.007f),
                At(0f, 0.36f, 0f) * Rot(0f, 0f, k * 90f) * halo);
        }
    }

    private static void Chronos4ChestCore(UnitBuild u, bool elite, bool king)
    {
        Matrix4x4 core = Symmetry.ChestFrame(u, 1.33f, king ? 0.242f : elite ? 0.230f : 0.216f, "spine.002");
        float cr = king ? 0.132f : elite ? 0.116f : 0.102f;
        u.Rigid("spine.002", Torus.Of(MaterialSlot.Gold, cr, 0.024f, 24, 8).Moved(Rot(90f)), core);
        u.Rigid("spine.002", Slab(MaterialSlot.Abyss, 0.036f, 0.004f, Polygons.Regular(12, cr * 0.82f)), core);
        Vector2[] hourglass = [V(-cr * 0.48f, cr * 0.64f), V(cr * 0.48f, cr * 0.64f), V(cr * 0.15f, 0f),
            V(cr * 0.48f, -cr * 0.64f), V(-cr * 0.48f, -cr * 0.64f), V(-cr * 0.15f, 0f)];
        u.Rigid("spine.002", Slab(MaterialSlot.Energy, 0.048f, 0.004f, hourglass), core);
    }

    private static void Chronos4Armor(UnitBuild u, bool elite, bool king)
    {
        u.With(
            new Breastplate { Plate = MaterialSlot.Armor, Trim = MaterialSlot.Gold, Keel = null,
                Width = king ? 1.22f : elite ? 1.16f : 1.08f, BoldCollar = elite,
                Plackart = elite ? MaterialSlot.Gunmetal : null, PlackartTrim = true },
            new Tabard { Cloth = MaterialSlot.Cloth, Trim = MaterialSlot.Gold,
                Top = elite ? 1.06f : 1.02f, Hem = 0.54f, Sweep = 52f, Belt = MaterialSlot.Gold, Star = elite },
            new PlatePauldrons { Plate = MaterialSlot.Armor, Trim = MaterialSlot.Gold,
                Lames = king ? 3 : elite ? 2 : 1, Size = king ? 1.22f : elite ? 1.12f : 1.00f, Tip = 34f,
                Offset = king ? new Vector3(0.054f, 0.024f, -0.01f)
                    : elite ? new Vector3(0.042f, 0.018f, -0.01f) : new Vector3(0.028f, 0.012f, -0.01f) },
            new Gauntlets { Plate = MaterialSlot.Armor, Trim = MaterialSlot.Gold,
                Size = king ? 1.20f : elite ? 1.12f : 1.04f, Banded = elite,
                Couter = elite ? MaterialSlot.Gold : null, ClosedCuff = true },
            new Greaves { Plate = MaterialSlot.Armor, Trim = MaterialSlot.Gold, Knee = MaterialSlot.Gold,
                Pointed = true, Girth = king ? 1.18f : elite ? 1.12f : 1.06f,
                Sabatons = king ? 1.26f : elite ? 1.18f : 1.10f });
        if (!elite) return;
        u.With(
            new HighCollar { Plate = MaterialSlot.Gunmetal, Trim = MaterialSlot.Gold,
                Height = king ? 1.56f : 1.52f, Flare = king ? 1.14f : 1.08f, Sweep = 148f },
            new Rerebraces { Plate = MaterialSlot.Gunmetal, Trim = MaterialSlot.Gold },
            new BoxTassets { Plate = MaterialSlot.Armor, Edge = MaterialSlot.Gold,
                Lames = king ? 3 : 2, Width = king ? 1.04f : 0.98f, Offset = 0.014f },
            new PalmOrb { Hand = "hand.L", Material = MaterialSlot.Energy, Radius = king ? 0.072f : 0.058f });
        if (!king) return;
        u.With(new Cape { Cloth = MaterialSlot.Cloth, Trim = MaterialSlot.Gold, Collar = false,
            Hem = 0.16f, Flare = 1.84f, Panels = 2, Sweep = 190f, BackOffset = 0.06f });
    }

    private static void Chronos4ArmillaryBack(UnitBuild u, bool elite, bool king)
    {
        Matrix4x4 ringFrame = ViewerFrame.On(u, "spine.003", new Vector3(0f, 1.46f, 0f), 0.24f);
        float r = king ? 0.62f : elite ? 0.52f : 0.42f;
        float tube = king ? 0.038f : elite ? 0.034f : 0.030f;
        u.Rigid("spine.003", Torus.Of(MaterialSlot.Gold, r, tube, 36, 10).Moved(Rot(90f)), ringFrame);
        int lugs = king ? 8 : elite ? 6 : 4;
        for (int k = 0; k < lugs; k++)
        {
            Matrix4x4 lug = At(0f, r + 0.036f, 0f) * Rot(0f, 0f, k * (360f / lugs)) * ringFrame;
            u.Rigid("spine.003", Box(MaterialSlot.Gold, 0.058f, 0.095f, 0.044f, 0.008f), lug);
            if (elite && k % 2 == 0)
            {
                u.Rigid("spine.003", Box(MaterialSlot.Energy, 0.028f, 0.048f, 0.050f, 0.004f),
                    At(0f, 0f, 0.004f) * lug);
            }
        }
        if (!elite) return;
        Matrix4x4 back = Symmetry.ChestFrame(u, 1.48f, -0.20f, "spine.003");
        Vector2[] wing = king
            ? [V(0.22f, 0.02f), V(0.66f, 0.24f), V(0.56f, 0.36f), V(0.20f, 0.16f)]
            : [V(0.20f, 0.02f), V(0.54f, 0.18f), V(0.46f, 0.28f), V(0.18f, 0.14f)];
        Symmetry.Pair(u, "spine.003", Slab(MaterialSlot.Armor, 0.044f, 0.008f, wing), Id, back);
        if (!king) return;
        Vector2[] trim = [V(0.26f, 0.08f), V(0.60f, 0.25f), V(0.54f, 0.31f), V(0.24f, 0.14f)];
        Symmetry.Pair(u, "spine.003", Slab(MaterialSlot.Energy, 0.050f, 0.004f, trim), Id, back);
    }

    private static void Chronos4Halberd(UnitBuild u, Tier tier)
    {
        Vector3 aim = tier == Tier.Champion ? new(-0.14f, 0.98f, 0.14f) : new(-0.16f, 0.98f, 0.14f);
        Matrix4x4 fist = StanceSpace.TurnedToward(u, "hand.R", Hands.Grip(u, "hand.R", aim), ScreenPlane.Toward(u));
        float above = tier == Tier.Champion ? 0.72f : tier == Tier.Elite ? 0.66f : 0.60f;
        float below = tier == Tier.Champion ? 0.64f : 0.58f;
        Vector3[] pts = [new(0, -below, 0), new(0, -0.075f, 0), new(0, -0.055f, 0),
            new(0, 0.055f, 0), new(0, 0.075f, 0), new(0, above, 0)];
        u.Rigid("hand.R", Tube(MaterialSlot.Gunmetal, pts, [0.024f, 0.024f, 0.016f, 0.016f, 0.026f, 0.028f], 8), fist);
        u.Rigid("hand.R", Spike(MaterialSlot.Gold, 0.034f, 0.18f, 6).Moved(Rot(0, 0, 180)), At(0f, -below, 0) * fist);
        u.Rigid("hand.R", Cyl(MaterialSlot.Gold, 0.042f, 0.046f, 10), At(0f, 0.14f, 0f) * fist);
        u.Rigid("hand.R", Cyl(MaterialSlot.Gold, 0.046f, 0.048f, 10), At(0f, above - 0.12f, 0f) * fist);
        Matrix4x4 head = At(0f, above, 0f) * fist;
        if (tier == Tier.Standard) Chronos4AstrolabeSpear(u, head);
        else if (tier == Tier.Elite) Chronos4WarHalberd(u, head);
        else Chronos4GreatHalberd(u, head);
    }

    private static void Chronos4AstrolabeSpear(UnitBuild u, Matrix4x4 head)
    {
        u.Rigid("hand.R", Torus.Of(MaterialSlot.Gold, 0.095f, 0.022f, 18, 7).Moved(Rot(90f)), head);
        u.Rigid("hand.R", Ball(MaterialSlot.Energy, 0.048f, 10), head);
        Vector2[] blade = [V(-0.05f, -0.10f), V(-0.22f, -0.18f), V(-0.26f, 0.02f), V(-0.18f, 0.22f), V(-0.05f, 0.10f)];
        u.Rigid("hand.R", Slab(MaterialSlot.Plate, 0.024f, 0.006f, blade), head);
        u.Rigid("hand.R", Spike(MaterialSlot.Plate, 0.042f, 0.28f, 6), At(0f, 0.09f, 0f) * head);
    }

    private static void Chronos4WarHalberd(UnitBuild u, Matrix4x4 head)
    {
        u.Rigid("hand.R", Torus.Of(MaterialSlot.Gold, 0.115f, 0.026f, 20, 8).Moved(Rot(90f)), head);
        u.Rigid("hand.R", Ball(MaterialSlot.Energy, 0.056f, 10), head);
        Vector2[] blade = [V(-0.06f, -0.18f), V(-0.30f, -0.32f), V(-0.36f, 0.02f), V(-0.26f, 0.34f), V(-0.06f, 0.16f)];
        Vector2[] edge = [V(-0.24f, -0.28f), V(-0.32f, -0.34f), V(-0.39f, 0.02f), V(-0.28f, 0.36f),
            V(-0.22f, 0.28f), V(-0.29f, 0.02f)];
        u.Rigid("hand.R", Slab(MaterialSlot.Plate, 0.026f, 0.006f, blade), head);
        u.Rigid("hand.R", Slab(MaterialSlot.Energy, 0.032f, 0.004f, edge), head);
        u.Rigid("hand.R", Spike(MaterialSlot.Gold, 0.042f, 0.20f, 5).Moved(Rot(0, 0, -90)), At(0.10f, 0f, 0f) * head);
        u.Rigid("hand.R", Spike(MaterialSlot.Plate, 0.046f, 0.34f, 6), At(0f, 0.11f, 0f) * head);
    }

    private static void Chronos4GreatHalberd(UnitBuild u, Matrix4x4 head)
    {
        u.Rigid("hand.R", Torus.Of(MaterialSlot.Gold, 0.150f, 0.032f, 24, 9).Moved(Rot(90f)), head);
        u.Rigid("hand.R", Slab(MaterialSlot.Abyss, 0.044f, 0.005f, Polygons.Regular(12, 0.11f)), head);
        u.Rigid("hand.R", Slab(MaterialSlot.Energy, 0.052f, 0.004f,
            [V(-0.055f, 0.075f), V(0.055f, 0.075f), V(0.018f, 0f),
             V(0.055f, -0.075f), V(-0.055f, -0.075f), V(-0.018f, 0f)]), head);
        Vector2[] blade = [V(-0.08f, -0.22f), V(-0.38f, -0.42f), V(-0.48f, -0.04f),
            V(-0.44f, 0.24f), V(-0.30f, 0.46f), V(-0.08f, 0.18f)];
        Vector2[] glow = [V(-0.32f, -0.38f), V(-0.42f, -0.44f), V(-0.52f, -0.04f),
            V(-0.48f, 0.26f), V(-0.33f, 0.48f), V(-0.26f, 0.40f), V(-0.39f, 0.02f)];
        u.Rigid("hand.R", Slab(MaterialSlot.Plate, 0.030f, 0.007f, blade), head);
        u.Rigid("hand.R", Slab(MaterialSlot.Energy, 0.038f, 0.004f, glow), head);
        Vector2[] back = [V(0.11f, -0.14f), V(0.32f, -0.24f), V(0.36f, 0f), V(0.32f, 0.24f), V(0.11f, 0.14f)];
        u.Rigid("hand.R", Slab(MaterialSlot.Gold, 0.028f, 0.006f, back), head);
        Vector2[] spire = [V(-0.075f, 0.13f), V(0.075f, 0.13f), V(0.045f, 0.30f), V(0f, 0.46f), V(-0.045f, 0.30f)];
        u.Rigid("hand.R", Slab(MaterialSlot.Plate, 0.030f, 0.006f, spire), head);
        u.Rigid("hand.R", Slab(MaterialSlot.Energy, 0.036f, 0.004f, [V(-0.028f, 0.16f), V(0.028f, 0.16f), V(0f, 0.42f)]),
            head);
    }
}
