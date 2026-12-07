using System.Numerics;
using AstralBreach.Art.Units.Profile;
using PixelForge.Palette;
using PixelForge.Sdf;
using PixelForge.Shading;
using static Kit;
using static MutedStyles;

/// <summary>
/// Ironclad Welder (<c>enemy_ironclad_welder</c>, Ironclad Crucible Skirmisher): an industrial furnace-automaton
/// engineer in blackened iron and molten orange-gold trim wearing a heavy iron welding arc-mask with glowing
/// orange lenses, carrying a boxy molten repair furnace-pack on its back with an ember grate and smoking stack,
/// wielding a blazing welding torch-lance in its right fist and a heavy steel wrench in its left fist. Elite adds
/// an iron breastplate, domed iron pauldrons with orange-gold trim, shin guards, a gilded furnace lid jacket, and
/// a fuel-drum heavy welding lance; Champion crowns the arc-mask with a spiked industrial crest, mounts twin
/// blazing exhaust pipes flanking the furnace pack, adds box tassets, and wields a blazing plasma-arc torch-lance.
/// </summary>
public static partial class Designs
{
    private static UnitBuild EnemyIroncladWelder(Tier tier)
    {
        bool elite = tier >= Tier.Elite, champion = tier == Tier.Champion;
        float girth = champion ? 1.14f : elite ? 1.07f : 1f;
        var u = new UnitBuild(Ual, UnitFaction.Forge)
            .Standing("Idle_Loop", 0.3f)
            .Body(["head"], ("M_Main", MaterialSlot.Cloth), ("M_Joints", MaterialSlot.Gunmetal))
            .Paint(MaterialSlot.Abyss, "neck", "head")
            .Paint(MaterialSlot.Gunmetal, [.. Hands.Of("hand.L"), .. Hands.Of("hand.R")])
            .Paint(MaterialSlot.Gunmetal, "foot.L", "foot.R", "toe.L", "toe.R")
            .Bones(1.08f * girth, 0.98f, "spine.001", "spine.002", "spine.003")
            .Bones(1.08f, 1.26f, "shoulder.L", "shoulder.R")
            .Bones(1.08f * girth, 1f, "upper_arm.L", "upper_arm.R", "forearm.L", "forearm.R")
            .Bones(1.10f * girth, 0.96f, "thigh.L", "thigh.R", "shin.L", "shin.R")
            .Bones(1.12f, 1.12f, [.. Hands.Of("hand.L"), .. Hands.Of("hand.R")])
            .Style(MaterialSlot.Armor, TwoTone.Of("#4c505a", 0.08f, 0.04f))
            .Style(MaterialSlot.Plate, TwoTone.Of("#686c76", 0.08f, 0.04f))
            .Style(MaterialSlot.Gunmetal, TwoTone.Of("#2c2e36", 0.08f, 0.04f))
            .Style(MaterialSlot.Cloth, SurfaceStyle.Matte(Rgb.FromHex("#242228")))
            .Style(MaterialSlot.Hide, SurfaceStyle.Matte(Rgb.FromHex("#523626")))
            .Style(MaterialSlot.Trim, TwoTone.Of("#e49836", 0.08f, 0.04f))
            .Style(MaterialSlot.Gold, TwoTone.Of("#f2b444", 0.08f, 0.04f))
            .Style(MaterialSlot.Abyss, SurfaceStyle.Matte(Rgb.FromHex("#0e0c10")))
            .Style(MaterialSlot.Lava, Kit.Ember("#ff7a1a"))
            .Style(MaterialSlot.Energy, Capped("#ffaa34"))
            .Glow(Rgb.FromHex("#ff8a22"))
            .Backdropped(Rgb.FromHex("#28140c"))
            .Scaled(0.98f * tier.Size());

        ChestSquare.Level(u);
        TokenStance.Square(u, knees: 16f, headOn: true);
        IroncladWelderPose(u);
        AttachIroncladWelderKit(u, tier, elite, champion);
        return u;
    }

    private static void IroncladWelderPose(UnitBuild u)
    {
        Posing.Mirror(u, ".R", "spine.003", "shoulder");
        Reach.Aim(u, "upper_arm.R", "shoulder.R", new Vector3(-0.56f, -0.78f, 0.16f));
        Reach.Aim(u, "forearm.R", "upper_arm.R", new Vector3(-0.46f, 0.24f, 0.85f));
        Reach.Aim(u, "upper_arm.L", "shoulder.L", new Vector3(0.58f, -0.76f, 0.16f));
        Reach.Aim(u, "forearm.L", "upper_arm.L", new Vector3(0.52f, -0.52f, 0.66f));
    }

    private static void AttachIroncladWelderKit(UnitBuild u, Tier tier, bool elite, bool champion)
    {
        AttachWelderBaseGear(u, tier, elite, champion);
        AttachWeldingTorchLance(u, elite, champion);
        if (elite)
        {
            u.With(
                new DomePauldrons { Screen = true, Plate = MaterialSlot.Armor, Size = champion ? 1.14f : 1.02f },
                new ShinGuards { Plate = MaterialSlot.Armor, Works = MaterialSlot.Gunmetal, Knees = MaterialSlot.Trim, Girth = 1.14f });
        }
        else
        {
            u.With(new LimbPlate { Span = new(0.45f, 1.02f), Radii = new(0.068f, 0.060f), Plate = MaterialSlot.Armor, Rim = MaterialSlot.Trim });
        }
        if (champion)
        {
            u.With(
                new SpikeCrest { Crown = new(0f, 1.79f, -0.004f), Height = 0.22f, Metal = MaterialSlot.Plate, Trim = MaterialSlot.Gold },
                new BoxTassets { Plate = MaterialSlot.Armor, Edge = MaterialSlot.Gold, Belt = MaterialSlot.Gunmetal, Lames = 2 });
            Matrix4x4 back = Symmetry.ChestFrame(u, 1.46f, -0.14f);
            Symmetry.Pair(u, "spine.003", Cyl(MaterialSlot.Gunmetal, 0.042f, 0.38f, 10).Moved(Rot(0f, 0f, -18f)),
                At(0.24f, 0.26f, -0.04f), back);
            Symmetry.Pair(u, "spine.003", Ball(MaterialSlot.Lava, 0.050f, 8), At(0.29f, 0.44f, -0.04f), back);
        }
    }

    private static void AttachWelderBaseGear(UnitBuild u, Tier tier, bool elite, bool champion)
    {
        var head = new HumanHead { Skin = MaterialSlot.Abyss, Hair = MaterialSlot.Abyss, Cut = HairCut.Bald };
        u.With(
            head,
            new WelderMask { Iron = MaterialSlot.Plate, Strap = MaterialSlot.Gunmetal },
            Faces.SapperVisor("#ff821e", "#ffeaa8", MaterialSlot.Plate),
            new Breastplate
            {
                Plate = MaterialSlot.Armor, Trim = MaterialSlot.Trim, Width = 1.08f, Keel = null,
                Plackart = elite ? MaterialSlot.Plate : null, PlackartTrim = false,
            },
            new ToolBelt { Belt = MaterialSlot.Hide, Buckle = MaterialSlot.Trim, Iron = MaterialSlot.Plate },
            new FurnacePack
            {
                Body = MaterialSlot.Armor, Hoops = MaterialSlot.Trim, Embers = MaterialSlot.Lava,
                Pipe = MaterialSlot.Gunmetal, Straps = MaterialSlot.Hide, Lid = MaterialSlot.Plate,
                Jacket = elite ? MaterialSlot.Trim : null,
                Size = champion ? 1.12f : elite ? 1.02f : 0.90f,
                Stack = champion ? 0.34f : 0.26f,
            },
            new Wrench
            {
                Hand = "hand.L", Aim = new(0.28f, 0.94f, 0.12f), Facing = ScreenPlane.Toward(u),
                Jaw = 0.12f + (0.015f * (int)tier), Mouth = 26f,
                Metal = MaterialSlot.Plate, Band = MaterialSlot.Trim,
                Poll = elite ? MaterialSlot.Trim : null,
            });
        u.Rigid("head", Dome(MaterialSlot.Armor, 0.100f, 0.084f, seg: 16), At(0f, 1.764f, -0.004f));
    }

    private static void AttachWeldingTorchLance(UnitBuild u, bool elite, bool champion)
    {
        Matrix4x4 grip = Hands.Grip(u, "hand.R", new Vector3(-0.42f, 0.88f, 0.22f));
        float len = champion ? 0.80f : elite ? 0.68f : 0.56f;
        u.Rigid("hand.R", Tube(MaterialSlot.Gunmetal, [new(0f, -0.24f, 0f), new(0f, len, 0f)],
            [0.022f, 0.020f], 8), grip);
        u.Rigid("hand.R", Cyl(MaterialSlot.Trim, 0.044f, 0.10f, 10), At(0f, 0.20f, 0f) * grip);
        if (elite)
        {
            u.Rigid("hand.R", Cyl(MaterialSlot.Plate, 0.064f, 0.20f, 10), At(0f, 0.32f, 0f) * grip);
            u.Rigid("hand.R", Cyl(MaterialSlot.Lava, 0.068f, 0.06f, 10), At(0f, 0.32f, 0f) * grip);
        }
        u.Rigid("hand.R", Cyl(MaterialSlot.Armor, 0.056f, 0.12f, 10), At(0f, len - 0.04f, 0f) * grip);
        u.Rigid("hand.R", Spike(MaterialSlot.Lava, champion ? 0.068f : 0.052f, champion ? 0.26f : 0.18f, 8),
            At(0f, len + 0.02f, 0f) * grip);
        if (champion)
        {
            u.Rigid("hand.R", Torus.Of(MaterialSlot.Gold, 0.082f, 0.022f, 14, 6), At(0f, len, 0f) * grip);
        }
    }
}
