using System.Numerics;
using AstralBreach.Art.Units.Profile;
using PixelForge.Palette;
using PixelForge.Sdf;
using PixelForge.Shading;
using static Kit;

/// <summary>
/// Cinder Artificer (<c>forge_cinder_artificer</c>, Forge): an industrial pyro-artificer in a sculpted riveted
/// iron-and-brass welder helmet with glowing amber optics and twin cheek respirators, a heavy burnt-crimson forge
/// coat over a bronze furnace cuirass, armored tassets and iron-shod greaves, a pressurized ember furnace backpack,
/// a multi-barrel Slag-Flamer / Cinder Cannon levelled in the right hand, and a hefty glowing cinder-bomb hefted
/// clear in the left hand. Elite widens the lamed bronze pauldrons, adds temple vent pipes, plates the furnace
/// pack, and expands the cannon to six shrouded barrels; Champion upgrades into a Master Artificer helm with a
/// heavy riveted bronze-and-gold welder blast-hood brow and twin swept brass furnace-horns built flush into the
/// helmet, drapes a scorched gilt-trimmed mantle, and hoists a massive caged cinder-core bomb.
/// </summary>
public static partial class Designs
{
    private static UnitBuild CinderArtificer(Tier tier)
    {
        bool elite = tier >= Tier.Elite, king = tier == Tier.Champion;
        float girth = king ? 1.14f : elite ? 1.07f : 1f;
        var u = CinderArtificerPalette(new UnitBuild(Ual, UnitFaction.Forge))
            .Standing("Pistol_Aim_Neutral", 0.3f)
            .Body(["head"], ("M_Main", MaterialSlot.Hide), ("M_Joints", MaterialSlot.Gunmetal))
            .Paint(MaterialSlot.Gunmetal, Hands.Of("hand.R"))
            .Paint(MaterialSlot.Plate, [.. Hands.Of("hand.L"), "forearm.L"])
            .Paint(MaterialSlot.Cloth, "upper_arm.L", "upper_arm.R")
            .Paint(MaterialSlot.Wood, "hips", "thigh.L", "thigh.R", "shin.L", "shin.R")
            .Paint(MaterialSlot.Gunmetal, "foot.L", "foot.R", "toe.L", "toe.R")
            .Bone("head", 1.06f, 1.06f)
            .Bones(1.18f * girth, 1f, "spine.001", "spine.002", "spine.003")
            .Bones(1.16f * girth, 1f, "upper_arm.L", "upper_arm.R", "forearm.L", "forearm.R")
            .Bones(1.22f * girth, 0.96f, "thigh.L", "thigh.R", "shin.L", "shin.R")
            .Bones(1.26f, 1.22f, [.. Hands.Of("hand.L"), .. Hands.Of("hand.R")])
            .Scaled(1.02f * tier.Size());
        ChestSquare.Level(u);
        TokenStance.Square(u, knees: 10f, headOn: true);
        CinderArtificerPose(u, elite, king);
        AttachCinderHelm(u, elite, king);
        AttachCinderArmour(u, girth, elite, king);
        AttachCinderPackAndCloak(u, girth, elite, king);
        AttachCinderWeapons(u, elite, king);
        return u;
    }

    private static UnitBuild CinderArtificerPalette(UnitBuild u) => u
        .Style(MaterialSlot.Cloth, SurfaceStyle.Matte(Rgb.FromHex("#7c281a")))
        .Style(MaterialSlot.Hide, SurfaceStyle.Satin(Rgb.FromHex("#4e2c1c")))
        .Style(MaterialSlot.Wood, SurfaceStyle.Matte(Rgb.FromHex("#3c261e")))
        .Style(MaterialSlot.Gunmetal, SurfaceStyle.Satin(Rgb.FromHex("#363336")))
        .Style(MaterialSlot.Plate, SurfaceStyle.Metal(Rgb.FromHex("#646060")))
        .Style(MaterialSlot.Armor, SurfaceStyle.Metal(Rgb.FromHex("#98603c")))
        .Style(MaterialSlot.Trim, new SurfaceStyle(
            PaletteRamp.Create(Rgb.FromHex("#eca838"), RampStyle.Metal with { HighlightLift = 0.12f }),
            0f, 8f, false))
        .Style(MaterialSlot.Gold, new SurfaceStyle(
            PaletteRamp.Create(Rgb.FromHex("#f2bc46"), RampStyle.Metal with { HighlightLift = 0.14f }),
            0f, 8f, false))
        .Style(MaterialSlot.Lava, Kit.Ember("#ff7a18"))
        .Style(MaterialSlot.Energy, Kit.Ember("#ffa034"))
        .Style(MaterialSlot.Abyss, SurfaceStyle.Matte(Rgb.FromHex("#14100e")))
        .Glow(Rgb.FromHex("#ff8a2a"))
        .Backdropped(Rgb.FromHex("#2a140c"));

    private static void CinderArtificerPose(UnitBuild u, bool elite, bool king)
    {
        Posing.Mirror(u, ".R", "spine.003", "shoulder");
        float outL = king ? 0.90f : elite ? 0.86f : 0.82f;
        Reach.Aim(u, "upper_arm.R", "shoulder.R", new Vector3(-0.62f, -0.74f, 0.24f));
        Reach.Aim(u, "forearm.R", "upper_arm.R", new Vector3(-0.48f, -0.14f, 0.86f));
        Reach.Aim(u, "upper_arm.L", "shoulder.L", new Vector3(outL, -0.44f, 0.12f));
        Reach.Aim(u, "forearm.L", "upper_arm.L", new Vector3(0.92f, 0.14f, 0.22f));
    }

    private static void AttachCinderHelm(UnitBuild u, bool elite, bool king)
    {
        u.With(new Greathelm
        {
            Metal = MaterialSlot.Plate,
            Trim = king ? MaterialSlot.Gold : elite ? MaterialSlot.Trim : MaterialSlot.Armor,
            Hem = MaterialSlot.Gunmetal,
            Flat = false,
            Dome = 0.88f,
            Drop = 0.94f,
            Flare = 0.12f,
            Ridge = true,
            Brow = elite ? 0.015f : 0.010f,
            Tee = false,
            Visor = 0.036f,
            VisorSweep = 112f,
            Slit = MaterialSlot.Abyss,
            Recess = MaterialSlot.Abyss,
            Glare = ("#ff8818", "#fff0b8"),
            Squared = true,
        });
        AttachCinderHelmDetails(u, elite, king);
    }

    private static void AttachCinderHelmDetails(UnitBuild u, bool elite, bool king)
    {
        Matrix4x4 jaw = ViewerFrame.On(u, "head", new Vector3(0f, 1.622f, 0f), -0.02f);
        Symmetry.Pair(u, "head", [
            Cyl(MaterialSlot.Gunmetal, 0.032f, 0.056f, 10).Moved(Rot(72f, 0f, -32f) * At(0.088f, 0f, 0.072f)),
            Cyl(MaterialSlot.Trim, 0.035f, 0.014f, 10).Moved(Rot(72f, 0f, -32f) * At(0.095f, -0.004f, 0.088f)),
        ], Id, jaw);

        if (!elite) return;
        Matrix4x4 crown = ViewerFrame.On(u, "head", new Vector3(0f, 1.815f, 0f), 0.01f);
        if (!king)
        {
            Symmetry.Pair(u, "head", Cyl(MaterialSlot.Trim, 0.026f, 0.068f, 10).Moved(Rot(0f, 0f, -18f)),
                At(0.118f, -0.032f, 0f), crown);
            return;
        }
        // Heavy riveted Master Artificer blast-hood brow + twin swept brass furnace-horns built flush into the helm.
        u.Rigid("head", Dome(MaterialSlot.Armor, 0.122f, 0.072f, 360f, new(1.04f, 1.08f), 90f, 16),
            At(0f, -0.036f, 0.006f) * crown);
        Vector2[] blastBrow = [
            V(-0.132f, -0.056f), V(0.132f, -0.056f), V(0.114f, -0.016f), V(0f, 0.008f), V(-0.114f, -0.016f),
        ];
        u.Rigid("head", Slab(MaterialSlot.Gold, 0.058f, 0.008f, blastBrow), At(0f, 0f, 0.094f) * crown);
        Vector3[] horn = [
            new(0.098f, -0.028f, 0.005f),
            new(0.158f, -0.008f, 0.014f),
            new(0.196f, 0.042f, 0.016f),
            new(0.184f, 0.096f, 0.012f),
        ];
        Symmetry.Pair(u, "head", [
            Cyl(MaterialSlot.Gunmetal, 0.036f, 0.044f, 10).Moved(Rot(0f, 0f, -72f) * At(0.116f, -0.024f, 0.006f)),
            Tube(MaterialSlot.Gold, horn, [0.030f, 0.028f, 0.022f, 0.010f], 8),
            Cyl(MaterialSlot.Armor, 0.032f, 0.022f, 10).Moved(Rot(0f, 0f, -38f) * At(0.172f, 0.016f, 0.014f)),
        ], Id, crown);
    }

    private static void AttachCinderArmour(UnitBuild u, float girth, bool elite, bool king)
    {
        u.With(
            new LongCoat
            {
                Girth = girth * 1.06f, Cloth = MaterialSlot.Cloth, Belt = MaterialSlot.Hide,
                Buckle = MaterialSlot.Trim, Opening = 54f, Kick = king ? 9f : elite ? 7f : 5f,
            },
            new Cuirass
            {
                Plate = MaterialSlot.Armor, Trim = king ? MaterialSlot.Gold : MaterialSlot.Trim,
                Width = 1.04f * girth, Depth = 0.98f * girth, Belt = null,
            },
            new BoxTassets
            {
                Plate = MaterialSlot.Plate, Edge = MaterialSlot.Trim, Belt = MaterialSlot.Hide,
                Lames = elite ? 2 : 1, Width = 1.06f,
            },
            new PlatePauldrons
            {
                Plate = elite ? MaterialSlot.Armor : MaterialSlot.Plate,
                Trim = king ? MaterialSlot.Gold : MaterialSlot.Trim,
                Lames = king ? 3 : elite ? 2 : 1,
                Size = king ? 1.22f : elite ? 1.10f : 0.96f,
                Offset = new Vector3(0.02f, 0.01f, 0.01f),
            });
        AttachCinderLimbs(u, elite, king);
    }

    private static void AttachCinderLimbs(UnitBuild u, bool elite, bool king)
    {
        MaterialSlot brass = king ? MaterialSlot.Gold : MaterialSlot.Trim;
        u.With(
            new LimbPlate
            {
                Bone = "forearm.L", Span = new(0.10f, 0.66f), Radii = new(0.070f, 0.060f),
                Plate = MaterialSlot.Plate, Rim = brass,
            },
            new LimbPlate { Bone = "forearm.L", Span = new(0.62f, 0.88f), Radii = new(0.066f, 0.072f), Plate = brass },
            new Greaves
            {
                Plate = MaterialSlot.Plate, Trim = MaterialSlot.Trim, Knee = MaterialSlot.Armor,
                Pointed = elite, Sabatons = elite ? 1.24f : 1.14f, Girth = 1.18f,
            });
    }

    private static void AttachCinderPackAndCloak(UnitBuild u, float girth, bool elite, bool king)
    {
        u.With(new FurnacePack
        {
            Size = king ? 0.94f : elite ? 0.86f : 0.74f,
            Stack = king ? 0.19f : elite ? 0.17f : 0.14f,
            Body = MaterialSlot.Plate,
            Hoops = king ? MaterialSlot.Gold : MaterialSlot.Trim,
            Pipe = MaterialSlot.Gunmetal,
            Embers = MaterialSlot.Lava,
            Jacket = elite ? MaterialSlot.Armor : null,
        });

        Matrix4x4 chest = Symmetry.ChestFrame(u, 1.29f, 0.245f + ((girth - 1f) * 0.20f), "spine.002");
        u.Rigid("spine.002", Box(MaterialSlot.Gunmetal, 0.20f, 0.16f, 0.042f, 0.012f), chest);
        u.Rigid("spine.002", Box(king ? MaterialSlot.Gold : MaterialSlot.Trim, 0.17f, 0.125f, 0.046f, 0.008f), chest);
        u.Rigid("spine.002", Box(MaterialSlot.Lava, 0.125f, 0.088f, 0.052f, 0.006f), chest);
        Symmetry.Pair(u, "spine.002", Box(MaterialSlot.Gunmetal, 0.020f, 0.10f, 0.060f, 0.004f), At(0.032f, 0f, 0f), chest);

        if (king)
        {
            u.With(new Cape
            {
                Cloth = MaterialSlot.Cloth, Trim = MaterialSlot.Gold,
                Torn = true, Hem = 0.28f, Flare = 1.82f,
            });
        }
    }

    private static void AttachCinderWeapons(UnitBuild u, bool elite, bool king)
    {
        u.With(new SalvoCannon
        {
            Hand = "hand.R", Aim = new(-0.56f, -0.18f, 0.80f), Housing = MaterialSlot.Armor,
            Barrels = MaterialSlot.Gunmetal, Bands = king ? MaterialSlot.Gold : MaterialSlot.Trim,
            Muzzles = MaterialSlot.Lava, Shroud = elite ? MaterialSlot.Plate : null,
            Count = elite ? 6 : 3, Badge = king ? MaterialSlot.Gold : null,
        });
        AttachCinderBrazier(u, elite, king);
    }

    private static void AttachCinderBrazier(UnitBuild u, bool elite, bool king)
    {
        // High-contrast steel armored gauntlet fist wrapping across the front of a dark-iron brazier handle.
        MaterialSlot brass = king ? MaterialSlot.Gold : MaterialSlot.Trim;
        Matrix4x4 fist = StanceSpace.TurnedToward(u, "hand.L",
            Hands.Grip(u, "hand.L", new Vector3(0.08f, 0.99f, 0.06f)), ScreenPlane.Toward(u));
        float r = king ? 0.126f : elite ? 0.112f : 0.098f;
        // Dark-iron vertical brazier handle clearly visible above & below the fist, with brass pommel & flared cradle.
        u.Rigid("hand.L", Cyl(MaterialSlot.Gunmetal, 0.028f, 0.27f, 10), At(0f, 0.02f, 0f) * fist);
        u.Rigid("hand.L", Ball(brass, 0.036f, 8), At(0f, -0.128f, 0f) * fist);
        u.Rigid("hand.L", Shell(brass, [V(0.034f, 0.114f), V(0.070f, 0.148f), V(r * 0.88f, 0.195f)],
            0.016f, 360f, null, 90f, 14), fist);
        // Sculpted bright steel gauntlet fist: palm wrap, curled front fingers crossing the dark shaft, & upper thumb.
        u.Rigid("hand.L", Box(MaterialSlot.Plate, 0.096f, 0.088f, 0.088f, 0.024f), At(-0.004f, 0f, 0.010f) * fist);
        u.Rigid("hand.L", Tube(MaterialSlot.Plate, [new(-0.020f, 0.024f, 0.044f), new(0.044f, 0.024f, 0.040f)], 0.014f, 6), fist);
        u.Rigid("hand.L", Tube(MaterialSlot.Plate, [new(-0.020f, -0.002f, 0.046f), new(0.046f, -0.002f, 0.042f)], 0.014f, 6), fist);
        u.Rigid("hand.L", Tube(MaterialSlot.Plate, [new(-0.020f, -0.028f, 0.044f), new(0.042f, -0.028f, 0.040f)], 0.014f, 6), fist);
        u.Rigid("hand.L", Tube(MaterialSlot.Plate, [new(-0.036f, 0.036f, 0.030f), new(0.026f, 0.046f, 0.038f)], 0.019f, 7), fist);
        // Caged glowing cinder-orb perched cleanly inside the brass brazier cradle above the fist.
        Matrix4x4 bomb = At(0f, 0.165f + (r * 0.72f), 0f) * fist;
        u.Rigid("hand.L", Ball(MaterialSlot.Gunmetal, r, 12), bomb);
        u.Rigid("hand.L", Torus.Of(brass, r * 1.02f, 0.022f, 16, 6), bomb);
        u.Rigid("hand.L", Torus.Of(MaterialSlot.Lava, r * 0.92f, 0.022f, 14, 6).Moved(Rot(90f)), bomb);
        if (elite)
        {
            u.Rigid("hand.L", Torus.Of(MaterialSlot.Armor, r * 1.05f, 0.020f, 16, 6).Moved(Rot(0f, 0f, 90f)), bomb);
        }
        u.Rigid("hand.L", Cyl(brass, r * 0.34f, 0.060f, 10), At(0f, r + 0.012f, 0f) * bomb);
        u.Rigid("hand.L", Flame(MaterialSlot.Lava, new Vector3(0f, r + 0.035f, 0f),
            new Vector3(0.14f, 1f, 0.08f), new Vector3(0.08f, 0f, 0.04f),
            king ? 0.20f : elite ? 0.16f : 0.12f, king ? 0.058f : 0.044f), bomb);
    }
}
