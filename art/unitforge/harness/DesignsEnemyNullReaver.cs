using System.Numerics;
using AstralBreach.Art.Units.Profile;
using PixelForge.Palette;
using PixelForge.Sdf;
using PixelForge.Shading;
using static Kit;
using static MutedStyles;

/// <summary>
/// Null Reaver (<c>enemy_null_reaver</c>): a heavy Void/Null assassin-reaver clad in angular dark obsidian plate armor
/// with magenta-violet void-trim, layered shoulder pauldrons from Standard up, armored greaves, a tattered void mantle,
/// and a menacing split-visor obsidian reaver helm with twin burning magenta eyes, wielding dual jagged void-reaver
/// blades. Elite crowns the split-visor helm with swept crescent obsidian horns, adds heavy plated box tassets,
/// twin-lame pauldrons, a glowing magenta chest rift-core, and longer hooked void-reaver blades; Champion erupts with
/// double-swept crescent void horns, a billowing tattered void mantle, and massive twin blazing jagged void-reaver
/// war-blades.
/// </summary>
public static partial class Designs
{
    private static UnitBuild EnemyNullReaver(Tier tier)
    {
        bool elite = tier >= Tier.Elite, king = tier == Tier.Champion;
        float girth = king ? 1.16f : elite ? 1.10f : 1.04f;
        var u = StyleNullReaver(new UnitBuild(Ual, UnitFaction.Void))
            .Standing("Sword_Idle", 0.3f)
            .Body(["head"], ("M_Main", MaterialSlot.Hide), ("M_Joints", MaterialSlot.Abyss))
            .Paint(MaterialSlot.Armor, "hips", "thigh.L", "thigh.R")
            .Paint(MaterialSlot.Plate, [.. Hands.Of("hand.L"), .. Hands.Of("hand.R")])
            .Bones(1.06f * girth, 1.02f, "spine.001", "spine.002", "spine.003")
            .Bones(1.04f * girth, 1.06f, "shoulder.L", "shoulder.R")
            .Bones(1.06f * girth, 1.02f, "upper_arm.L", "upper_arm.R", "forearm.L", "forearm.R")
            .Bones(1.08f * girth, 1.02f, "thigh.L", "thigh.R", "shin.L", "shin.R")
            .Bones(1.10f, 1.10f, "hand.L", "hand.R")
            .Scaled(1.04f * tier.Size());
        ChestSquare.Level(u);
        TokenStance.Square(u, knees: 16f, headOn: true);
        NullReaverPose(u);
        AttachNullReaverArmor(u, elite, king);
        AttachNullReaverHelm(u, elite, king);
        AttachNullReaverBlades(u, tier);
        return u;
    }

    private static UnitBuild StyleNullReaver(UnitBuild u) => u
        .Style(MaterialSlot.Cloth, SurfaceStyle.Matte(Rgb.FromHex("#181122")))
        .Style(MaterialSlot.Hide, SurfaceStyle.Matte(Rgb.FromHex("#241b30")))
        .Style(MaterialSlot.Armor, SurfaceStyle.Metal(Rgb.FromHex("#2c253a")))
        .Style(MaterialSlot.Plate, SurfaceStyle.Metal(Rgb.FromHex("#b8b2c8")))
        .Style(MaterialSlot.Trim, Dulled("#c44288", 0.10f))
        .Style(MaterialSlot.Gold, Dulled("#e26ab0", 0.10f))
        .Style(MaterialSlot.Gunmetal, Dulled("#201c2a", 0.10f))
        .Style(MaterialSlot.Abyss, SurfaceStyle.Matte(Rgb.FromHex("#0a0810")))
        .Style(MaterialSlot.Energy, Capped("#ff3a94"))
        .Glow(Rgb.FromHex("#ff3a94"))
        .Backdropped(Rgb.FromHex("#1a0a1e"));

    private static void NullReaverPose(UnitBuild u)
    {
        Posing.Mirror(u, ".R", "spine.003", "shoulder");
        Vector3 toward = ScreenPlane.Toward(u);
        Reach.Aim(u, "upper_arm.R", "shoulder.R", ScreenPlane.Mirrored(u, -1f, 0.40f, -0.88f) + (toward * 0.16f));
        Reach.Aim(u, "forearm.R", "upper_arm.R", ScreenPlane.Mirrored(u, -1f, 0.62f, -0.26f) + (toward * 0.44f));
        Reach.Aim(u, "upper_arm.L", "shoulder.L", ScreenPlane.Mirrored(u, 1f, 0.40f, -0.88f) + (toward * 0.16f));
        Reach.Aim(u, "forearm.L", "upper_arm.L", ScreenPlane.Mirrored(u, 1f, 0.62f, -0.26f) + (toward * 0.44f));
        Hands.Curl(u, "hand.L", 78f);
        Hands.Curl(u, "hand.R", 78f);
    }

    private static void AttachNullReaverArmor(UnitBuild u, bool elite, bool king)
    {
        u.With(
            new Breastplate { Plate = MaterialSlot.Armor, Trim = MaterialSlot.Trim, Keel = null,
                Width = king ? 1.18f : elite ? 1.12f : 1.06f, BoldCollar = false,
                Plackart = elite ? MaterialSlot.Gunmetal : null, PlackartTrim = true },
            new Tassets { Plate = MaterialSlot.Armor, Trim = MaterialSlot.Trim, Belt = MaterialSlot.Gunmetal,
                Size = king ? 1.06f : 0.98f, Tabard = MaterialSlot.Cloth },
            new PlatePauldrons { Plate = MaterialSlot.Armor, Trim = king ? MaterialSlot.Gold : MaterialSlot.Trim,
                Lames = king ? 3 : elite ? 2 : 1, Size = king ? 1.18f : elite ? 1.06f : 0.94f, Tip = 38f,
                Offset = new Vector3(king ? 0.048f : 0.034f, 0.020f, -0.01f) },
            new LimbPlate { Bone = "forearm.L", Span = new(0.14f, 0.88f),
                Radii = new(king ? 0.074f : 0.066f, king ? 0.060f : 0.054f),
                Plate = MaterialSlot.Armor, Rim = MaterialSlot.Trim },
            new Gauntlets { Plate = MaterialSlot.Armor, Trim = MaterialSlot.Plate, Size = elite ? 1.12f : 1.06f,
                ClosedCuff = true },
            new Greaves { Plate = MaterialSlot.Armor, Trim = MaterialSlot.Trim,
                Knee = elite ? MaterialSlot.Plate : MaterialSlot.Trim, Pointed = true,
                Girth = king ? 1.16f : 1.10f, Sabatons = king ? 1.20f : 1.10f },
            new Cape { Cloth = MaterialSlot.Cloth, Trim = king ? MaterialSlot.Energy : MaterialSlot.Trim,
                Collar = false, Torn = true, Hem = king ? 0.18f : elite ? 0.30f : 0.44f,
                Flare = king ? 2.15f : elite ? 1.78f : 1.48f });
        AttachNullReaverUpgrades(u, elite, king);
    }

    private static Matrix4x4 CenteredReaverChest(UnitBuild u, float y, float forward)
    {
        Matrix4x4 chest = Symmetry.ChestFrame(u, y, forward, "spine.002");
        Vector3 headAt = StanceSpace.Posed(u, "head", new Vector3(0f, 1.714f, 0.135f));
        Vector3 mid = (Limbs.Head(u, "upper_arm.L") + Limbs.Head(u, "upper_arm.R")) * 0.5f;
        return At(Vector3.Dot(headAt - mid, ScreenPlane.Across(u)), 0f, 0f) * chest;
    }

    private static void AttachNullReaverUpgrades(UnitBuild u, bool elite, bool king)
    {
        Matrix4x4 chest = CenteredReaverChest(u, 1.365f, king ? 0.244f : elite ? 0.228f : 0.214f);
        Vector2[] plate = [V(0f, 0.090f), V(0.084f, 0.014f), V(0f, -0.090f), V(-0.084f, 0.014f)];
        u.Rigid("spine.002", Slab(MaterialSlot.Trim, 0.034f, 0.006f, plate), chest);
        u.Rigid("spine.002", Slab(MaterialSlot.Abyss, 0.042f, 0.004f,
            [V(0f, 0.064f), V(0.056f, 0.010f), V(0f, -0.064f), V(-0.056f, 0.010f)]), chest);
        if (elite)
        {
            u.Rigid("spine.002", Slab(MaterialSlot.Energy, 0.048f, 0.004f,
                [V(0f, 0.046f), V(0.036f, 0.008f), V(0f, -0.046f), V(-0.036f, 0.008f)]), chest);
            u.With(
                new HighCollar { Plate = MaterialSlot.Armor, Trim = MaterialSlot.Trim,
                    Height = king ? 1.56f : 1.52f, Flare = king ? 1.14f : 1.08f, Sweep = 148f },
                new BoxTassets { Plate = MaterialSlot.Armor, Edge = MaterialSlot.Trim,
                    Lames = king ? 2 : 1, Width = king ? 1.04f : 0.98f, Offset = 0.014f },
                new Rerebraces { Plate = MaterialSlot.Armor, Trim = MaterialSlot.Trim });
        }
    }

    private static void AttachNullReaverHelm(UnitBuild u, bool elite, bool king)
    {
        u.With(
            new Greathelm { Metal = MaterialSlot.Armor, Trim = king ? MaterialSlot.Plate : MaterialSlot.Trim,
                Hem = MaterialSlot.Gunmetal, Dome = king ? 0.96f : 0.88f, Drop = 0.98f, Flare = 0.16f,
                Ridge = true, Brow = 0.014f, Tee = false, Nasal = MaterialSlot.Plate,
                Slit = MaterialSlot.Abyss, Visor = 0.032f, VisorSweep = 112f, Recess = MaterialSlot.Abyss },
            Faces.ExpVisorEyes(new Vector3(0f, 1.714f, 0.135f), "#ff3a94", "#ffe4f2"));
        Matrix4x4 helm = ViewerFrame.On(u, "head", new Vector3(0f, 1.81f, 0.01f));
        Vector2[] fin = [V(-0.026f, 0.01f), V(0.026f, 0.01f), V(0.016f, 0.11f), V(0f, 0.17f), V(-0.016f, 0.11f)];
        u.Rigid("head", Slab(MaterialSlot.Plate, 0.030f, 0.005f, fin), helm);
        if (elite) AttachNullReaverHorns(u, helm, king);
    }

    private static void AttachNullReaverHorns(UnitBuild u, Matrix4x4 helm, bool king)
    {
        float hScale = king ? 1.24f : 0.96f;
        foreach (float side in new[] { -1f, 1f })
        {
            Vector3[] horn = [new(side * 0.095f, -0.02f, 0.01f), new(side * 0.185f * hScale, 0.03f * hScale, 0f),
                new(side * 0.245f * hScale, 0.14f * hScale, -0.02f), new(side * 0.175f * hScale, 0.25f * hScale, -0.03f)];
            u.Rigid("head", Tube(king ? MaterialSlot.Plate : MaterialSlot.Armor, horn,
                [0.032f, 0.028f, 0.020f, 0.007f], 8), helm);
            u.Rigid("head", Ball(MaterialSlot.Trim, 0.028f, 8), At(horn[0]) * helm);
            if (!king) continue;
            Vector3[] sub = [new(side * 0.10f, -0.04f, 0.01f), new(side * 0.21f, -0.02f, 0f),
                new(side * 0.29f, 0.06f, -0.01f)];
            u.Rigid("head", Tube(MaterialSlot.Trim, sub, [0.020f, 0.016f, 0.006f], 6), helm);
        }
        if (king) u.Rigid("head", Stars.FourPoint(MaterialSlot.Energy, 0.056f, 0.028f, 0.36f),
            At(0f, 0.15f, 0.012f) * helm);
    }

    private static void AttachNullReaverBlades(UnitBuild u, Tier tier)
    {
        foreach (float side in new[] { 1f, -1f }) AttachOneReaverBlade(u, side, tier);
    }

    private static void AttachOneReaverBlade(UnitBuild u, float side, Tier tier)
    {
        bool elite = tier >= Tier.Elite, king = tier == Tier.Champion;
        float len = king ? 0.66f : elite ? 0.54f : 0.42f, wid = king ? 0.125f : elite ? 0.105f : 0.086f;
        string hand = side > 0f ? "hand.L" : "hand.R";
        Vector3 aim = Vector3.Normalize(ScreenPlane.Mirrored(u, side, 0.48f, 0.88f));
        Matrix4x4 fist = StanceSpace.TurnedToward(u, hand, Hands.Grip(u, hand, aim), ScreenPlane.Toward(u));
        u.Rigid(hand, Tube(MaterialSlot.Gunmetal, [new(0f, -0.11f, 0f), new(0f, 0.11f, 0f)], 0.017f, 7), fist);
        u.Rigid(hand, Spike(MaterialSlot.Trim, 0.024f, 0.09f, 5), Rot(180f) * At(0f, -0.11f, 0f) * fist);
        u.Rigid(hand, Box(MaterialSlot.Plate, wid * 1.40f, 0.030f, 0.040f, 0.006f), At(0f, 0.105f, 0f) * fist);
        Vector2[] blade = [V(-side * wid * 0.36f, 0.11f), V(side * wid * 0.48f, 0.11f),
            V(side * wid * 0.92f, 0.11f + (len * 0.36f)), V(side * wid * 0.64f, 0.11f + (len * 0.52f)),
            V(side * wid * 1.04f, 0.11f + (len * 0.78f)), V(side * wid * 0.48f, 0.11f + len),
            V(-side * wid * 0.32f, 0.11f + (len * 0.84f)), V(-side * wid * 0.44f, 0.11f + (len * 0.38f))];
        if (side < 0f) Array.Reverse(blade);
        u.Rigid(hand, Slab(MaterialSlot.Plate, 0.024f, 0.006f, blade), fist);
        Vector3[] edge = [new(side * wid * 0.48f, 0.13f, 0f), new(side * wid * 0.94f, 0.11f + (len * 0.36f), 0f),
            new(side * wid * 0.66f, 0.11f + (len * 0.52f), 0f), new(side * wid * 1.06f, 0.11f + (len * 0.78f), 0f),
            new(side * wid * 0.50f, 0.11f + len, 0f)];
        u.Rigid(hand, Tube(MaterialSlot.Energy, edge, king ? 0.026f : elite ? 0.021f : 0.017f, 6, 0.5f,
            Vector3.UnitZ), fist);
        if (king) u.Rigid(hand, Ball(MaterialSlot.Energy, 0.032f, 8), At(0f, 0.11f, 0.022f) * fist);
    }
}
