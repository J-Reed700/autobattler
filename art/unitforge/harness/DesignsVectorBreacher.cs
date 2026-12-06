using System.Numerics;
using AstralBreach.Art.Units.Profile;
using PixelForge.Palette;
using PixelForge.Sdf;
using PixelForge.Shading;

/// <summary>
/// Vector Breacher (`kinetic_ram_trooper`): a heroic Kinetic shock trooper standing straight and symmetrical under a
/// crimson visor helm with a burning orange-white visor bar, carrying a sloped steel wedge ram-prow shield bolted to
/// his leading right arm overlapping the torso edge, a compact gunmetal carbine held low in his trailing bright
/// steel left fist from a contrasting dark slate upper arm and gunmetal forearm, and twin jump-thruster pods centred
/// symmetrically behind his shoulders. The elite adds a steel plackart, gunmetal gauntlets, heavy gunmetal ram
/// reinforcement on the prow, a crimson carbine shroud and armoured thruster housings; the champion adds a sculpted
/// swept vector crest on the helm, a glowing ram edge on the prow and a glowing accelerator muzzle brake on the
/// carbine.
/// </summary>
public static partial class Designs
{
    private static UnitBuild VectorBreacher(Tier tier)
    {
        float girth = tier >= Tier.Elite ? 1.15f : 1f;
        var u = new UnitBuild(Ual, UnitFaction.Kinetic)
            .Standing("Sword_Idle", 0.3f)
            .Body(["head"], ("M_Main", MaterialSlot.Cloth), ("M_Joints", MaterialSlot.Gunmetal))
            .Paint(MaterialSlot.Gunmetal, [.. Hands.Of("hand.L"), .. Hands.Of("hand.R")])
            .Bones(1.08f * girth, 1f, "spine.001", "spine.002", "spine.003")
            .Bones(1.08f, 1.50f, "shoulder.L", "shoulder.R")
            .Bones(1.16f * girth, 1.20f, "upper_arm.L", "upper_arm.R", "forearm.L", "forearm.R")
            .Bones(1.12f * girth, 1f, "thigh.L", "thigh.R", "shin.L", "shin.R")
            .Bones(1.12f, 1.12f, "hand.L", "hand.R")
            .Bones(1.44f, 1.12f, [.. Hands.Digits("hand.L"), .. Hands.Digits("hand.R")])
            .Style(MaterialSlot.Armor, SurfaceStyle.Satin(Rgb.FromHex("#a8423e")))
            .Style(MaterialSlot.Plate, SurfaceStyle.Satin(Rgb.FromHex("#c8ccd4")))
            .Style(MaterialSlot.Trim, SurfaceStyle.Metal(Rgb.FromHex("#ee9a3a")))
            .Style(MaterialSlot.Cloth, SurfaceStyle.Matte(Rgb.FromHex("#3a3c48")))
            .Style(MaterialSlot.Gunmetal, SurfaceStyle.Satin(Rgb.FromHex("#484c58")))
            .Style(MaterialSlot.Lava, Kit.Ember("#ff501a"))
            .Style(MaterialSlot.Energy, Kit.Ember("#ff6a3a"))
            .Glow(Rgb.FromHex("#ff6a3a"))
            .Scaled(tier.Size());
        ChestSquare.Level(u);
        TokenStance.Square(u, headOn: true);
        BreacherStance(u);
        u.Paint(MaterialSlot.Cloth, "upper_arm.L", "upper_arm.R");
        u.Paint(MaterialSlot.Gunmetal, "forearm.L", "forearm.R");
        u.Paint(MaterialSlot.Plate, [.. Hands.Of("hand.L")]);
        u.Paint(MaterialSlot.Gunmetal, "neck", "head");
        AttachBreacherKit(u, tier);
        return u;
    }

    private static void AttachBreacherKit(UnitBuild u, Tier tier)
    {
        bool elite = tier >= Tier.Elite, champion = tier == Tier.Champion;
        u.With(
            BreacherHelm,
            new Breastplate { Width = 1.22f, Keel = null, Trim = MaterialSlot.Trim, Plackart = elite ? MaterialSlot.Plate : null },
            new DomePauldrons { Offset = new(0.032f, -0.015f, 0f),
                Plate = MaterialSlot.Armor, Size = elite ? 1.14f : 1.04f },
            new Tassets { Plate = MaterialSlot.Armor, Trim = MaterialSlot.Trim, Tabard = MaterialSlot.Cloth },
            new Greaves { Plate = MaterialSlot.Armor, Trim = MaterialSlot.Gunmetal, Knee = MaterialSlot.Plate,
                Pointed = true, Sabatons = elite ? 1.2f : 1f },
            BreacherJets(tier), BreacherProw(tier), BreacherCarbine(tier));
        if (elite) u.With(new Gauntlets { Plate = MaterialSlot.Gunmetal, Trim = MaterialSlot.Trim, ClosedCuff = true, HandPlate = false });
        if (champion) u.With(new VectorCrest { Metal = MaterialSlot.Armor, Edge = MaterialSlot.Trim, Height = 0.23f });
    }

    private static void BreacherStance(UnitBuild u)
    {
        Posing.Mirror(u, ".R", "spine.003", "shoulder");
        Reach.Aim(u, "upper_arm.R", "shoulder.R", new Vector3(-0.42f, -0.88f, 0.14f));
        Reach.Aim(u, "forearm.R", "upper_arm.R", new Vector3(-0.28f, -0.10f, 0.92f));
        Reach.Aim(u, "upper_arm.L", "shoulder.L", new Vector3(0.68f, -0.70f, 0.16f));
        Reach.Aim(u, "forearm.L", "upper_arm.L", new Vector3(0.74f, -0.06f, 0.64f));
    }

    private static Greathelm BreacherHelm => new()
    {
        Metal = MaterialSlot.Armor, Trim = MaterialSlot.Armor, Flat = true, Dome = 0.78f, Drop = 0.96f, Ridge = false,
        Brow = 0.006f, Tee = false, Flare = 0.08f, Visor = 0.032f, VisorSweep = 92f,
        Slit = MaterialSlot.Energy, Recess = MaterialSlot.Abyss, Hem = MaterialSlot.Gunmetal,
    };

    private static JumpJetPack BreacherJets(Tier tier) => new()
    {
        Casing = MaterialSlot.Gunmetal, Nozzle = MaterialSlot.Gunmetal, Cap = MaterialSlot.Gunmetal,
        SquareToViewer = true,
        Housing = tier >= Tier.Elite ? MaterialSlot.Plate : null,
        Mount = new Vector3(0f, 1.4f, -0.24f), Splay = -6f,
        Rise = 0.22f + (0.04f * (int)tier), Length = 0.16f,
        Size = tier >= Tier.Elite ? new Vector3(0.58f, 0.2f, 0.12f) : new Vector3(0.5f, 0.18f, 0.1f),
    };

    private static RamProwShield BreacherProw(Tier tier) => new()
    {
        Hand = "hand.R", Face = new Vector3(-0.54f, 0f, 0.84f),
        Height = tier == Tier.Champion ? 0.75f : tier >= Tier.Elite ? 0.66f : 0.6f,
        Length = tier == Tier.Champion ? 0.63f : tier >= Tier.Elite ? 0.48f : 0.42f,
        Reinforced = tier >= Tier.Elite ? MaterialSlot.Gunmetal : null,
        EdgeGlow = tier == Tier.Champion ? MaterialSlot.Energy : null,
    };

    private static AssaultCarbine BreacherCarbine(Tier tier) => new()
    {
        Hand = "hand.L", Aim = new Vector3(0.72f, 0.14f, 0.68f), Accent = MaterialSlot.Cloth,
        Length = tier == Tier.Champion ? 0.38f : tier == Tier.Elite ? 0.34f : 0.3f,
        Shroud = tier >= Tier.Elite ? MaterialSlot.Armor : null,
        MuzzleGlow = tier == Tier.Champion ? MaterialSlot.Lava : null,
    };
}
