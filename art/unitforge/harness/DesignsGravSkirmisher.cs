using System.Numerics;
using AstralBreach.Art.Units.Profile;
using PixelForge.Palette;
using PixelForge.Sdf;
using PixelForge.Shading;

/// <summary>
/// Grav-Skirmisher (`kinetic_grav_lancer`): a lean Kinetic skirmisher standing straight and symmetrical in a steel
/// visor helm with a burning orange-white visor bar, crimson chest rig and shin guards over a slate suit, a
/// cylindrical tether reel drum centred symmetrically behind his shoulders, and a long gunmetal grav-harpoon launcher
/// braced at the hip in both fists with a three-pronged magnetic harpoon at the muzzle and coiled orange-red tether
/// loops hanging beneath. The elite adds shoulder-mounted pauldrons, armoured gauntlets, knee cops, steel cowls on
/// the reel pack, a steel barrel shroud and a third tether loop; the champion crowns the helm with a sculpted swept
/// vector crest and upgrades the launcher with thick barrel accelerator bands and a larger harpoon claw.
/// </summary>
public static partial class Designs
{
    private static UnitBuild GravSkirmisher(Tier tier)
    {
        float girth = tier >= Tier.Elite ? 1.12f : 1f;
        var u = new UnitBuild(Ual, UnitFaction.Kinetic)
            .Standing("Sword_Idle", 0.3f)
            .Body(["head"], ("M_Main", MaterialSlot.Cloth), ("M_Joints", MaterialSlot.Gunmetal))
            .Bones(0.94f * girth, 1f, "spine.001", "spine.002", "spine.003")
            .Bones(0.95f * girth, 1f, "upper_arm.L", "upper_arm.R", "forearm.L", "forearm.R")
            .Bones(0.96f * girth, 1f, "thigh.L", "thigh.R", "shin.L", "shin.R")
            .Bones(1.06f, 1.06f, [.. Hands.Of("hand.L"), .. Hands.Of("hand.R")])
            .Style(MaterialSlot.Armor, SurfaceStyle.Satin(Rgb.FromHex("#a8423e")))
            .Style(MaterialSlot.Plate, SurfaceStyle.Satin(Rgb.FromHex("#c8ccd4")))
            .Style(MaterialSlot.Trim, SurfaceStyle.Metal(Rgb.FromHex("#ee9a3a")))
            .Style(MaterialSlot.Cloth, SurfaceStyle.Matte(Rgb.FromHex("#3a3c48")))
            .Style(MaterialSlot.Gunmetal, SurfaceStyle.Satin(Rgb.FromHex("#484c58")))
            .Style(MaterialSlot.Lava, MutedStyles.Capped("#d95424"))
            .Style(MaterialSlot.Energy, Kit.Ember("#ff6a3a"))
            .Glow(Rgb.FromHex("#ff6a3a"))
            .Scaled(tier.Size() * 0.95f);
        ChestSquare.Level(u);
        TokenStance.Square(u, headOn: true);
        AttachSkirmisherKit(u, tier, AimLauncher(u));
        return u;
    }

    private static void AttachSkirmisherKit(UnitBuild u, Tier tier, Vector3 aim)
    {
        bool elite = tier >= Tier.Elite, champion = tier == Tier.Champion;
        u.Paint(MaterialSlot.Gunmetal, [.. Hands.Of("hand.L"), .. Hands.Of("hand.R"), "neck", "head"]);
        u.Paint(MaterialSlot.Armor, ["foot.L", "foot.R", "toe.L", "toe.R"]);
        if (elite) u.Paint(MaterialSlot.Armor, "upper_arm.L", "upper_arm.R");
        u.With(
            SkirmisherHelm,
            new Cuirass { Plate = MaterialSlot.Armor, Trim = MaterialSlot.Trim, Belt = MaterialSlot.Trim,
                Width = elite ? 0.96f : 0.88f },
            new Tabard { Cloth = MaterialSlot.Cloth, Trim = MaterialSlot.Trim, Belt = MaterialSlot.Trim,
                Top = 1.08f, Hem = 0.6f, Sweep = 54f },
            new ShinGuards { Plate = MaterialSlot.Armor, Works = MaterialSlot.Gunmetal,
                Knees = elite ? MaterialSlot.Plate : null, Sweep = 200f },
            new ReelPack { Mount = new(0f, 1.44f, -0.22f), Armour = elite ? MaterialSlot.Plate : null,
                Width = elite ? 0.5f : 0.44f },
            new HarpoonLauncher
            {
                Aim = aim, Hand = "hand.L", Fore = "hand.R",
                Length = champion ? 1.12f : elite ? 0.9f : 0.84f,
                Loops = elite ? 3 : 2, Harpoon = champion ? 0.29f : 0.16f,
                Shroud = elite ? MaterialSlot.Plate : null, Bands = champion ? 3 : 0,
            });
        if (elite) u.With(
            new DomePauldrons { Seat = Seat.On("shoulder.L").Then(Matrix4x4.CreateTranslation(0f, -0.02f, 0f)),
                Plate = MaterialSlot.Armor, Size = 1.12f },
            new Gauntlets { Plate = MaterialSlot.Armor, Trim = MaterialSlot.Trim });
        if (champion) u.With(new VectorCrest { Metal = MaterialSlot.Armor, Edge = MaterialSlot.Trim, Height = 0.23f });
    }

    private static Vector3 AimLauncher(UnitBuild u)
    {
        Vector3 chest = (Limbs.Head(u, "upper_arm.L") + Limbs.Head(u, "upper_arm.R")) * 0.5f;
        Vector3 toward = ScreenPlane.Toward(u) * 0.28f;
        Vector3 rear = chest + ScreenPlane.Mirrored(u, 1f, 0.14f, -0.22f) + toward;
        Vector3 front = chest + ScreenPlane.Mirrored(u, -1f, 0.36f, -0.32f) + toward;
        Limbs.Reach(u, ".L", rear, ScreenPlane.Mirrored(u, 1f, 0.24f, -0.6f));
        Limbs.Reach(u, ".R", front, ScreenPlane.Mirrored(u, -1f, 0.24f, -0.6f));
        return Vector3.Normalize(front - rear);
    }

    private static Greathelm SkirmisherHelm => new()
    {
        Metal = MaterialSlot.Plate, Trim = MaterialSlot.Plate, Flat = true, Dome = 0.8f, Drop = 0.96f, Ridge = false,
        Brow = 0.006f, Tee = false, Flare = 0.08f, Visor = 0.032f, VisorSweep = 92f,
        Slit = MaterialSlot.Energy, Recess = MaterialSlot.Abyss, Hem = MaterialSlot.Gunmetal,
    };
}
