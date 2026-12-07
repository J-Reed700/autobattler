using System.Numerics;
using AstralBreach.Art.Units.Profile;
using PixelForge.Palette;
using PixelForge.Sdf;
using PixelForge.Shading;
using static Kit;
using static MutedStyles;

/// <summary>
/// Shred Sapper (<c>neutral_shred_sapper</c>, Neutral Common Vanguard): a gritty mercenary demolition brawler in
/// dark slate fatigues and weathered bronze armour, wearing a steel welding mask with glowing amber visor lenses,
/// a spiked hydraulic breaker gauntlet on the left fist, a heavy breach axe gripped in the right fist, and a
/// chunky amber demolition charge pack strapped to the back. Elite adds bronze chest armour, spiked pauldrons,
/// box tassets, a reinforced amber-coiled breaker gauntlet, a double-bitted breach axe, and twin charge canisters;
/// Champion crowns the mask with a spiked rebar crest, mounts a blazing quad-charge demolition pack with exhaust
/// stacks, wears heavy demolition cape-plating, and swings a massive bronze-trimmed double war-axe.
/// </summary>
public static partial class Designs
{
    private static UnitBuild NeutralShredSapper(Tier tier)
    {
        bool elite = tier >= Tier.Elite, champion = tier == Tier.Champion;
        float girth = champion ? 1.15f : elite ? 1.08f : 1f;
        var u = new UnitBuild(Ual, UnitFaction.Neutral)
            .Standing("Sword_Idle", 0.3f)
            .Body(["head"], ("M_Main", MaterialSlot.Cloth), ("M_Joints", MaterialSlot.Gunmetal))
            .Paint(MaterialSlot.Abyss, "neck", "head")
            .Paint(MaterialSlot.Hide, [.. Hands.Of("hand.L"), .. Hands.Of("hand.R")])
            .Paint(MaterialSlot.Gunmetal, "foot.L", "foot.R", "toe.L", "toe.R")
            .Bones(1.16f * girth, 1f, "spine.001", "spine.002", "spine.003")
            .Bones(1.10f, 1.30f, "shoulder.L", "shoulder.R")
            .Bones(1.16f * girth, 1f, "upper_arm.L", "upper_arm.R", "forearm.L", "forearm.R")
            .Bones(1.18f * girth, 0.98f, "thigh.L", "thigh.R", "shin.L", "shin.R")
            .Bones(1.14f, 1.14f, "hand.L", "hand.R")
            .Bones(1.42f, 1.14f, [.. Hands.Digits("hand.L"), .. Hands.Digits("hand.R")])
            .Style(MaterialSlot.Armor, TwoTone.Of("#8c6442", 0.09f, 0.05f))
            .Style(MaterialSlot.Plate, SurfaceStyle.Satin(Rgb.FromHex("#7c848e")))
            .Style(MaterialSlot.Trim, SurfaceStyle.Satin(Rgb.FromHex("#e0a442")))
            .Style(MaterialSlot.Cloth, SurfaceStyle.Matte(Rgb.FromHex("#383e4a")))
            .Style(MaterialSlot.Gunmetal, SurfaceStyle.Satin(Rgb.FromHex("#363a42")))
            .Style(MaterialSlot.Hide, SurfaceStyle.Satin(Rgb.FromHex("#563e2e")))
            .Style(MaterialSlot.Wood, SurfaceStyle.Matte(Rgb.FromHex("#7a5234")))
            .Style(MaterialSlot.Bone, SurfaceStyle.Satin(Rgb.FromHex("#c4c8ce")))
            .Style(MaterialSlot.Abyss, SurfaceStyle.Matte(Rgb.FromHex("#141216")))
            .Style(MaterialSlot.Lava, Kit.Ember("#ff8c20"))
            .Style(MaterialSlot.Energy, Capped("#ffaa32"))
            .Glow(Rgb.FromHex("#ff9c28"))
            .Backdropped(Rgb.FromHex("#221810"))
            .Scaled(1.03f * tier.Size());

        ChestSquare.Level(u);
        TokenStance.Square(u, knees: 16f, headOn: true);
        ShredSapperPose(u);
        AttachShredSapperKit(u, elite, champion);
        return u;
    }

    private static void ShredSapperPose(UnitBuild u)
    {
        Posing.Mirror(u, ".R", "spine.003", "shoulder");
        Reach.Aim(u, "upper_arm.L", "shoulder.L", new Vector3(0.56f, -0.78f, 0.18f));
        Reach.Aim(u, "forearm.L", "upper_arm.L", new Vector3(0.46f, 0.24f, 0.85f));
        Reach.Aim(u, "upper_arm.R", "shoulder.R", new Vector3(-0.56f, -0.78f, 0.16f));
        Reach.Aim(u, "forearm.R", "upper_arm.R", new Vector3(-0.46f, 0.34f, 0.82f));
        Hands.Curl(u, "hand.L", 75f);
    }

    private static void AttachShredSapperKit(UnitBuild u, bool elite, bool champion)
    {
        AttachSapperBaseGear(u, elite, champion);
        AttachSapperChargePack(u, elite, champion);
        if (elite)
        {
            u.With(
                new SpikedPauldrons { Seat = Seat.On("shoulder.L"), Plate = MaterialSlot.Armor, Fittings = MaterialSlot.Trim },
                new BoxTassets { Plate = MaterialSlot.Plate, Edge = MaterialSlot.Trim, Belt = MaterialSlot.Hide, Lames = champion ? 2 : 1 },
                new KneePlates { Material = MaterialSlot.Plate });
        }
        if (champion)
        {
            u.With(
                new SpikeCrest { Crown = new(0f, 1.79f, -0.004f), Height = 0.24f, Metal = MaterialSlot.Plate, Trim = MaterialSlot.Trim },
                new Cape { Cloth = MaterialSlot.Hide, Trim = MaterialSlot.Trim, Torn = true, Hem = 0.34f, Flare = 1.85f });
        }
    }

    private static void AttachSapperBaseGear(UnitBuild u, bool elite, bool champion)
    {
        var head = new HumanHead { Skin = MaterialSlot.Abyss, Hair = MaterialSlot.Abyss, Cut = HairCut.Bald };
        u.With(
            head,
            new WelderMask { Iron = MaterialSlot.Plate, Strap = MaterialSlot.Gunmetal },
            Faces.SapperVisor(),
            new Breastplate
            {
                Plate = MaterialSlot.Armor, Trim = MaterialSlot.Trim, Width = 1.14f, Keel = null,
                Plackart = elite ? MaterialSlot.Plate : null, PlackartTrim = false,
            },
            new Tabard
            {
                Top = 1.05f, Hem = 0.72f, Sweep = 62f, Depth = 0.88f,
                Cloth = MaterialSlot.Hide, Trim = MaterialSlot.Trim, Belt = null,
            },
            new PistonFist
            {
                Side = ".L", Size = champion ? 1.18f : elite ? 1.08f : 0.96f,
                Fist = MaterialSlot.Plate, Piston = MaterialSlot.Gunmetal, Casing = MaterialSlot.Armor,
                Trim = MaterialSlot.Trim, Coils = elite ? MaterialSlot.Energy : null, HeavyGauntlet = champion,
            },
            new WarAxe
            {
                Hand = "hand.R", Aim = new(-0.34f, 0.90f, 0.22f), Roll = 18f,
                Size = champion ? 1.24f : elite ? 1.10f : 0.98f, Double = elite,
                Haft = MaterialSlot.Wood, Bands = MaterialSlot.Trim, Head = MaterialSlot.Plate,
                Edge = champion ? MaterialSlot.Energy : MaterialSlot.Bone,
            },
            new LimbPlate { Span = new(0.42f, 1.02f), Radii = new(0.072f, 0.062f), Plate = MaterialSlot.Gunmetal, Rim = MaterialSlot.Armor });
        u.Rigid("head", Dome(MaterialSlot.Gunmetal, 0.100f, 0.084f, seg: 16), At(0f, 1.764f, -0.004f));
    }

    private static void AttachSapperChargePack(UnitBuild u, bool elite, bool champion)
    {
        Matrix4x4 back = Symmetry.ChestFrame(u, 1.40f, -0.14f);
        u.Rigid("spine.003", Box(MaterialSlot.Gunmetal, 0.28f, 0.32f, 0.16f, 0.018f), At(0f, 0f, -0.05f) * back);
        Symmetry.Pair(u, "spine.003", Cyl(MaterialSlot.Armor, 0.054f, 0.28f, 10), At(0.11f, 0.04f, -0.05f), back);
        Symmetry.Pair(u, "spine.003", Cyl(MaterialSlot.Energy, 0.046f, 0.10f, 10), At(0.11f, 0.14f, -0.05f), back);
        if (elite)
        {
            u.Rigid("spine.003", Box(MaterialSlot.Armor, 0.34f, 0.10f, 0.18f, 0.014f), At(0f, 0.18f, -0.05f) * back);
            Symmetry.Pair(u, "spine.003", Cyl(MaterialSlot.Lava, 0.042f, 0.18f, 10), At(0.20f, 0.12f, -0.04f), back);
        }
        if (champion)
        {
            Symmetry.Pair(u, "spine.003", Cyl(MaterialSlot.Gunmetal, 0.038f, 0.34f, 10),
                Rot(0f, 0f, -14f) * At(0.18f, 0.32f, -0.06f), back);
            Symmetry.Pair(u, "spine.003", Ball(MaterialSlot.Lava, 0.048f, 8),
                At(0.22f, 0.48f, -0.06f), back);
        }
    }
}
