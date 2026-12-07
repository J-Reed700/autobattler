using System.Numerics;
using AstralBreach.Art.Units.Profile;
using PixelForge.Palette;
using PixelForge.Sdf;
using PixelForge.Shading;
using static Kit;
using static MutedStyles;

/// <summary>
/// Void Assassin (<c>void_assassin</c>): a sleek Void Shadow-Blade clad in a tailored midnight-violet hooded
/// shadow-coat (<see cref="LongCoat"/>) with split flared tails, silver-violet plate vambraces and shoulder guards,
/// knee-high armored shadow boots, and a sleek angular obsidian visor mask with twin glowing magenta eyes beneath a
/// pointed hood, wielding twin curved crescent void-daggers in a poised dual-blade stance. Elite layers on a
/// billowing violet-trimmed shadow cloak, twin-lame silver shoulder guards, silver brow crest, and longer glowing-edged
/// void-scimitars; Champion ascends with swept silver-violet crescent helm-horns, a dramatic torn dual-layer shadow
/// cloak and trailing shadow-scarf, and massive blazing twin crescent void-scimitars.
/// </summary>
public static partial class Designs
{
    private static UnitBuild VoidAssassin(Tier tier)
    {
        bool elite = tier >= Tier.Elite, king = tier == Tier.Champion;
        float girth = king ? 1.08f : elite ? 1.04f : 1f;
        var u = StyleVoidAssassin(new UnitBuild(Ual, UnitFaction.Void))
            .Standing("Sword_Idle", 0.3f)
            .Body(["head"], ("M_Main", MaterialSlot.Hide), ("M_Joints", MaterialSlot.Gunmetal))
            .Paint(MaterialSlot.Cloth, "neck")
            .Paint(MaterialSlot.Plate, [.. Hands.Of("hand.L"), .. Hands.Of("hand.R")])
            .Bones(0.96f * girth, 1f, "spine.001", "spine.002", "spine.003")
            .Bones(0.96f * girth, 0.90f, "shoulder.L", "shoulder.R")
            .Bones(0.98f * girth, 1f, "upper_arm.L", "upper_arm.R", "forearm.L", "forearm.R")
            .Bones(1.02f * girth, 1f, "thigh.L", "thigh.R", "shin.L", "shin.R")
            .Bones(1.26f, 1.22f, [.. Hands.Of("hand.L"), .. Hands.Of("hand.R")])
            .Scaled(0.98f * tier.Size());
        ChestSquare.Level(u);
        TokenStance.Square(u, knees: 18f, headOn: true);
        VoidAssassinPose(u);
        AttachVoidAssassinCoat(u, elite, king);
        AttachVoidAssassinMask(u, elite, king);
        AttachVoidAssassinScimitars(u, tier);
        return u;
    }

    private static UnitBuild StyleVoidAssassin(UnitBuild u) => u
        .Style(MaterialSlot.Cloth, SurfaceStyle.Matte(Rgb.FromHex("#221532")))
        .Style(MaterialSlot.Hide, SurfaceStyle.Matte(Rgb.FromHex("#35244a")))
        .Style(MaterialSlot.Armor, SurfaceStyle.Satin(Rgb.FromHex("#6e5a8c")))
        .Style(MaterialSlot.Plate, SurfaceStyle.Metal(Rgb.FromHex("#c6b8e0")))
        .Style(MaterialSlot.Trim, Dulled("#d4487a", 0.10f))
        .Style(MaterialSlot.Gold, SurfaceStyle.Metal(Rgb.FromHex("#ded2f2")))
        .Style(MaterialSlot.Gunmetal, Dulled("#261f32", 0.10f))
        .Style(MaterialSlot.Abyss, SurfaceStyle.Matte(Rgb.FromHex("#0a0712")))
        .Style(MaterialSlot.Energy, Capped("#ff3a94"))
        .Glow(Rgb.FromHex("#ff3a94"))
        .Backdropped(Rgb.FromHex("#180c24"));

    private static void VoidAssassinPose(UnitBuild u)
    {
        Posing.Mirror(u, ".R", "spine.003", "shoulder");
        // Clean outward dual-scimitar guard so forearms, silver-gauntleted fists, and upward-outward blades read clearly.
        Reach.Aim(u, "upper_arm.R", "shoulder.R", new Vector3(-0.64f, -0.76f, 0.10f));
        Reach.Aim(u, "forearm.R", "upper_arm.R", new Vector3(-0.84f, -0.34f, 0.40f));
        Reach.Aim(u, "upper_arm.L", "shoulder.L", new Vector3(0.64f, -0.76f, 0.10f));
        Reach.Aim(u, "forearm.L", "upper_arm.L", new Vector3(0.84f, -0.24f, 0.44f));
        Hands.Curl(u, "hand.L", 75f);
        Hands.Curl(u, "hand.R", 75f);
    }

    private static void AttachVoidAssassinCoat(UnitBuild u, bool elite, bool king)
    {
        u.With(
            new Breastplate { Plate = MaterialSlot.Hide, Trim = MaterialSlot.Plate, Keel = elite ? MaterialSlot.Plate : null,
                Width = king ? 1.00f : 0.94f, BoldCollar = elite,
                Plackart = elite ? MaterialSlot.Armor : null, PlackartTrim = true },
            new LongCoat { Cloth = MaterialSlot.Cloth, Char = null, Opening = 52f, Kick = king ? 28f : 22f,
                Belt = MaterialSlot.Armor, Buckle = MaterialSlot.Plate,
                Girth = king ? 1.08f : elite ? 1.04f : 1.00f },
            new Tabard { Cloth = MaterialSlot.Cloth, Trim = MaterialSlot.Plate, Belt = null,
                Top = 0.98f, Hem = king ? 0.50f : 0.56f, Sweep = 38f },
            new PlatePauldrons { Seat = Seat.On("shoulder.L"), Plate = MaterialSlot.Armor, Trim = MaterialSlot.Plate,
                Lames = king ? 2 : 1, Size = king ? 1.02f : elite ? 0.92f : 0.82f, Tip = 30f, Droop = 24f,
                Offset = new Vector3(king ? 0.032f : 0.022f, 0.008f, -0.006f) },
            // Shortened forearm vambraces stopping cleanly before the wrist so both bright silver fists stand out.
            new LimbPlate { Bone = "forearm.L", Span = new(0.10f, 0.76f),
                Radii = new(elite ? 0.062f : 0.056f, elite ? 0.050f : 0.044f),
                Plate = MaterialSlot.Armor, Rim = MaterialSlot.Plate },
            new Greaves { Plate = MaterialSlot.Gunmetal, Trim = MaterialSlot.Plate,
                Knee = elite ? MaterialSlot.Plate : MaterialSlot.Armor, Pointed = elite,
                Girth = king ? 1.08f : 1.02f, Sabatons = king ? 1.12f : 1.04f });
        AttachVoidAssassinCloak(u, elite, king);
    }

    private static void AttachVoidAssassinCloak(UnitBuild u, bool elite, bool king)
    {
        Matrix4x4 chest = Symmetry.ChestFrame(u, 1.38f, 0.212f, "spine.002");
        u.Rigid("spine.002", Stars.FourPoint(MaterialSlot.Plate, elite ? 0.068f : 0.050f, 0.026f, 0.36f), chest);
        if (elite)
        {
            u.Rigid("spine.002", Ball(MaterialSlot.Energy, 0.022f, 8), At(0f, 0f, 0.014f) * chest);
            u.With(
                new HighCollar { Plate = MaterialSlot.Cloth, Trim = MaterialSlot.Plate,
                    Height = king ? 1.62f : 1.52f, Flare = king ? 1.24f : 1.08f, Sweep = 165f },
                new Cape { Cloth = MaterialSlot.Cloth, Trim = king ? MaterialSlot.Energy : MaterialSlot.Plate,
                    Collar = false, Torn = true, Panels = king ? 2 : 1,
                    Hem = king ? 0.14f : 0.30f, Flare = king ? 2.40f : 1.78f });
        }
    }

    private static void AttachVoidAssassinMask(UnitBuild u, bool elite, bool king)
    {
        u.With(
            new Greathelm { Metal = MaterialSlot.Gunmetal, Trim = king ? MaterialSlot.Gold : MaterialSlot.Plate,
                Hem = MaterialSlot.Cloth, Dome = 0.80f, Drop = 0.90f, Flare = -0.06f,
                Ridge = elite, Brow = 0.010f, Tee = false, Nasal = MaterialSlot.Plate,
                Slit = MaterialSlot.Abyss, Visor = 0.030f, VisorSweep = 104f, Recess = MaterialSlot.Abyss },
            Faces.ExpVisorEyes(new Vector3(0f, 1.712f, 0.134f), "#ff3a94", "#ffe4f2"),
            new Hood { Seat = Seat.On("head").Resized(new Vector3(0f, 1.55f, -0.015f), king ? 1.22f : 1.14f),
                Cloth = MaterialSlot.Cloth, Trim = elite ? MaterialSlot.Plate : MaterialSlot.Armor });
        if (!elite) return;
        Matrix4x4 brow = ViewerFrame.On(u, "head", new Vector3(0f, 1.80f, 0.02f));
        Vector2[] fin = [V(-0.022f, 0.01f), V(0.022f, 0.01f), V(0.014f, king ? 0.18f : 0.11f),
            V(0f, king ? 0.23f : 0.14f), V(-0.014f, king ? 0.18f : 0.11f)];
        u.Rigid("head", Slab(MaterialSlot.Plate, 0.028f, 0.005f, fin), brow);
        if (!king) return;
        // Wingless T3 assassin cowl upgrade: smoothly curved silver crescent assassin horns rising from the brow.
        Vector3[] horn = [new(0.088f, -0.02f, 0f), new(0.165f, 0.02f, -0.01f), new(0.220f, 0.11f, -0.02f),
            new(0.215f, 0.22f, -0.02f), new(0.155f, 0.31f, -0.02f)];
        Symmetry.Pair(u, "head", [
            Tube(MaterialSlot.Plate, horn, [0.028f, 0.026f, 0.022f, 0.015f, 0.007f], 8),
            Ball(MaterialSlot.Energy, 0.020f, 8).Moved(At(horn[^1])),
        ], Id, brow);
        u.Rigid("head", Ball(MaterialSlot.Energy, 0.024f, 8), At(0f, 0.11f, 0.014f) * brow);
    }

    private static void AttachVoidAssassinScimitars(UnitBuild u, Tier tier)
    {
        // Forward-upward dual-scimitar guard (\  /) with convex glowing magenta cutting edges on the upper leading arc
        // and sleek crescent tips sweeping outward (right hand bends left-outward, left hand bends right-outward).
        AttachVoidCrescentBlade(u, "hand.R", Vector3.Normalize(ScreenPlane.Mirrored(u, -1f, 0.56f, 0.83f)), 1f, tier);
        AttachVoidCrescentBlade(u, "hand.L", Vector3.Normalize(ScreenPlane.Mirrored(u, 1f, 0.56f, 0.83f)), -1f, tier);
    }

    private static void AttachVoidCrescentBlade(UnitBuild u, string hand, Vector3 aim, float curveDir, Tier tier)
    {
        bool elite = tier >= Tier.Elite, king = tier == Tier.Champion;
        float len = king ? 0.68f : elite ? 0.54f : 0.42f, bend = king ? 0.22f : elite ? 0.17f : 0.13f;
        float wid = king ? 0.072f : elite ? 0.062f : 0.052f;
        Matrix4x4 fist = StanceSpace.TurnedToward(u, hand, Hands.Grip(u, hand, aim), ScreenPlane.Toward(u));
        u.Rigid(hand, Tube(MaterialSlot.Gunmetal, [new(0f, -0.11f, 0f), new(0f, 0.10f, 0f)], 0.017f, 7), fist);
        u.Rigid(hand, Ball(MaterialSlot.Trim, king ? 0.030f : 0.025f, 8), At(0f, -0.115f, 0f) * fist);
        u.Rigid(hand, Box(MaterialSlot.Trim, wid * 2.25f, 0.032f, 0.042f, 0.006f), At(0f, 0.100f, 0f) * fist);
        float s = curveDir;
        Vector2[] blade = [
            V(-s * wid * 0.42f, 0.115f),
            V(s * wid * 0.48f, 0.115f),
            V(s * ((-bend * 0.08f) + (wid * 0.68f)), 0.115f + (len * 0.36f)),
            V(s * ((-bend * 0.44f) + (wid * 0.54f)), 0.115f + (len * 0.72f)),
            V(-s * bend * 1.12f, 0.115f + len),
            V(-s * ((bend * 0.64f) + (wid * 0.22f)), 0.115f + (len * 0.72f)),
            V(-s * ((bend * 0.18f) + (wid * 0.36f)), 0.115f + (len * 0.36f)),
        ];
        if (s < 0f) Array.Reverse(blade);
        u.Rigid(hand, Slab(MaterialSlot.Plate, 0.020f, 0.005f, blade), fist);
        if (elite)
        {
            float r = king ? 0.024f : 0.021f;
            Vector3[] edge = [
                new(s * wid * 0.48f, 0.135f, 0f),
                new(s * ((-bend * 0.08f) + (wid * 0.70f)), 0.115f + (len * 0.36f), 0f),
                new(s * ((-bend * 0.44f) + (wid * 0.56f)), 0.115f + (len * 0.72f), 0f),
                new(-s * bend * 1.10f, 0.115f + (len * 0.99f), 0f),
            ];
            u.Rigid(hand, Tube(MaterialSlot.Energy, edge, [r * 0.74f, r, r * 0.88f, r * 0.34f], 6, 0.5f, Vector3.UnitZ), fist);
        }
        if (king) u.Rigid(hand, Ball(MaterialSlot.Energy, 0.028f, 8), At(0f, 0.100f, 0.024f) * fist);
    }
}
