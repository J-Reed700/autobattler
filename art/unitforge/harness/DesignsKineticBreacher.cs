using System.Numerics;
using AstralBreach.Art.Units.Profile;
using PixelForge.Palette;
using PixelForge.Sdf;
using PixelForge.Shading;

/// <summary>
/// Kinetic Breacher (`enemy_kinetic_breacher`): an armoured enemy breacher standing straight and square under a crimson
/// bucket helm with a burning orange-white T-visor, holding a heavy hydraulic battering ram clearly forward of the
/// torso by twin top carry U-handles in both steel-gauntleted fists with twin steel pistons and a broad flat steel ram
/// head pointed left, backed by twin thruster pods centred symmetrically behind the shoulders. The elite adds a steel
/// plackart, three-lame pauldrons, three-lame box tassets, gauntlets, shoulder-height steel thruster cowls and a thick
/// steel collar round the ram; the champion adds a sculpted swept vector crest and a glowing perimeter rim on the ram
/// head.
/// </summary>
public static partial class Designs
{
    private static UnitBuild KineticBreacher(Tier tier)
    {
        float girth = tier >= Tier.Elite ? 1.14f : 1f;
        var u = new UnitBuild(Ual, UnitFaction.Kinetic)
            .Standing("Sword_Idle", 0.3f)
            .Body(["head"], ("M_Main", MaterialSlot.Cloth), ("M_Joints", MaterialSlot.Gunmetal))
            .Bones(1.18f * girth, 1f, "spine.001", "spine.002", "spine.003")
            .Bones(1.16f * girth, 1f, "upper_arm.L", "upper_arm.R", "forearm.L", "forearm.R")
            .Bones(1.15f * girth, 1f, "thigh.L", "thigh.R", "shin.L", "shin.R")
            .Bones(1.14f, 1.06f, "hand.L", "hand.R")
            .Bones(1.44f, 1.12f, [.. Hands.Digits("hand.L"), .. Hands.Digits("hand.R")])
            .Style(MaterialSlot.Armor, SurfaceStyle.Satin(Rgb.FromHex("#a8423e")))
            .Style(MaterialSlot.Plate, SurfaceStyle.Satin(Rgb.FromHex("#c8ccd4")))
            .Style(MaterialSlot.Trim, SurfaceStyle.Metal(Rgb.FromHex("#ee9a3a")))
            .Style(MaterialSlot.Cloth, SurfaceStyle.Matte(Rgb.FromHex("#3a3c48")))
            .Style(MaterialSlot.Gunmetal, SurfaceStyle.Satin(Rgb.FromHex("#484c58")))
            .Style(MaterialSlot.Energy, Kit.Ember("#ff6a3a"))
            .Glow(Rgb.FromHex("#ff6a3a"))
            .Scaled(tier.Size() * 1.1f);
        ChestSquare.Level(u);
        TokenStance.Square(u, headOn: true);
        AttachEnemyBreacherKit(u, tier, AimRam(u));
        return u;
    }

    private static void AttachEnemyBreacherKit(UnitBuild u, Tier tier, Vector3 aim)
    {
        bool elite = tier >= Tier.Elite, champion = tier == Tier.Champion;
        u.Paint(MaterialSlot.Plate, [.. Hands.Of("hand.L"), .. Hands.Of("hand.R")]);
        u.Paint(MaterialSlot.Gunmetal, "neck", "head");
        u.Paint(MaterialSlot.Armor, "upper_arm.L", "upper_arm.R", "forearm.L", "forearm.R");
        u.With(
            EnemyBreacherHelm,
            new Breastplate { Keel = null, Trim = MaterialSlot.Trim, Plackart = elite ? MaterialSlot.Plate : null },
            new PlatePauldrons { Seat = Seat.On("shoulder.L"), Plate = MaterialSlot.Armor, Trim = MaterialSlot.Trim,
                Lames = elite ? 3 : 2, Size = elite ? 0.96f : 0.88f, Tip = 38f, Droop = 46f },
            new BoxTassets { Plate = MaterialSlot.Armor, Edge = MaterialSlot.Trim, Lames = elite ? 3 : 2 },
            new Greaves { Plate = MaterialSlot.Armor, Trim = MaterialSlot.Gunmetal, Knee = MaterialSlot.Plate,
                Pointed = true, Sabatons = elite ? 1.2f : 1f },
            EnemyBreacherJets(tier),
            new BatteringRam
            {
                Aim = aim, Hand = "hand.L", Fore = "hand.R",
                Length = champion ? 1.04f : elite ? 0.84f : 0.78f,
                Collar = elite ? MaterialSlot.Plate : null,
                HeadGlow = champion ? MaterialSlot.Energy : null,
                FistShell = MaterialSlot.Plate,
            });
        if (elite) u.With(new Gauntlets { Plate = MaterialSlot.Armor, Trim = MaterialSlot.Trim, ClosedCuff = true, HandPlate = false });
        if (champion) u.With(new VectorCrest { Metal = MaterialSlot.Armor, Edge = MaterialSlot.Trim, Height = 0.22f });
    }

    private static Vector3 AimRam(UnitBuild u)
    {
        Vector3 chest = (Limbs.Head(u, "upper_arm.L") + Limbs.Head(u, "upper_arm.R")) * 0.5f;
        Vector3 toward = ScreenPlane.Toward(u) * 0.42f;
        Vector3 rear = chest + ScreenPlane.Mirrored(u, 1f, 0.16f, -0.20f) + toward;
        Vector3 front = chest + ScreenPlane.Mirrored(u, -1f, 0.24f, -0.21f) + toward;
        Limbs.Reach(u, ".L", rear, ScreenPlane.Mirrored(u, 1f, 0.44f, -0.26f));
        Limbs.Reach(u, ".R", front, ScreenPlane.Mirrored(u, -1f, 0.44f, -0.28f));
        return Vector3.Normalize(front - rear);
    }

    private static Greathelm EnemyBreacherHelm => new()
    {
        Metal = MaterialSlot.Armor, Trim = MaterialSlot.Armor, Flat = true, Dome = 0.82f, Drop = 0.96f, Ridge = false,
        Brow = 0.006f, Tee = true, Flare = 0.08f, Visor = 0.032f, VisorSweep = 92f,
        Slit = MaterialSlot.Energy, Recess = MaterialSlot.Abyss, Hem = MaterialSlot.Gunmetal,
    };

    private static JumpJetPack EnemyBreacherJets(Tier tier) => new()
    {
        Casing = MaterialSlot.Gunmetal, Nozzle = MaterialSlot.Gunmetal, Cap = MaterialSlot.Gunmetal,
        SquareToViewer = true,
        Housing = tier >= Tier.Elite ? MaterialSlot.Plate : null,
        Mount = new Vector3(0f, 1.4f, -0.24f), Splay = -6f,
        Rise = tier >= Tier.Elite ? 0.29f : 0.21f, Length = 0.16f,
        Size = tier >= Tier.Elite ? new Vector3(0.6f, 0.22f, 0.12f) : new Vector3(0.5f, 0.18f, 0.1f),
    };
}
