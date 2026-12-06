using System.Numerics;
using AstralBreach.Art.Units.Profile;
using PixelForge.Palette;
using PixelForge.Sdf;
using PixelForge.Shading;
using static Kit;

/// <summary>
/// Hyperion, Star-Titan (Forge legendary): a towering dreadnought titan bulked in bronze plate with gold edges,
/// crowned by a flat-topped star-visor great-helm with a crisp full-width glowing visor line, massive iron anvil
/// pauldrons tipped with gold horns on both shoulders, a blazing gold-framed four-point star reactor in his chest, and
/// a meteor flail swung up in his right hand whose head is a cracked stone meteor burning with molten lava veins. His
/// left gauntlet is braced forward. The elite doubles the anvil pauldrons with lower lames, adds a plated chain guard
/// on the flail, a steel plackart over the belly, two-tier box tassets and wider sabatons; the champion lowers the helm
/// dome strictly beneath a gold star crown, bands the meteor in gold, and drapes a heavy floor-length oxblood mantle
/// trimmed in gold.
/// </summary>
public static partial class Designs
{
    private static UnitBuild HyperionDreadnought(Tier tier)
    {
        bool veteran = tier >= Tier.Elite, champion = tier == Tier.Champion;
        float girth = veteran ? 1.12f : 1f;
        var u = new UnitBuild(Ual, UnitFaction.Forge)
            .Standing("Sword_Idle", 0.3f)
            .Body(["head"], ("M_Main", MaterialSlot.Gunmetal), ("M_Joints", MaterialSlot.Gunmetal))
            .Paint(MaterialSlot.Hide, [.. Hands.Of("hand.L"), .. Hands.Of("hand.R")])
            .Paint(MaterialSlot.Armor, "hips", "thigh.L", "thigh.R")
            .Bones(1.3f * girth, 1f, "spine.001", "spine.002", "spine.003")
            .Bones(1.16f * girth, 1f, "upper_arm.L", "upper_arm.R", "forearm.L", "forearm.R")
            .Bones(1.25f * girth, 1f, "thigh.L", "thigh.R", "shin.L", "shin.R")
            .Bones(1.2f, 1.2f, "hand.L", "hand.R")
            .Bones(1.55f, 1.2f, [.. Hands.Digits("hand.L"), .. Hands.Digits("hand.R")])
            .Style(MaterialSlot.Armor, SurfaceStyle.Satin(Rgb.FromHex("#8a5a3c")))
            .Style(MaterialSlot.Hide, SurfaceStyle.Satin(Rgb.FromHex("#6e4630")))
            .Style(MaterialSlot.Plate, SurfaceStyle.Satin(Rgb.FromHex("#6a6460")))
            .Style(MaterialSlot.Trim, SurfaceStyle.Metal(Rgb.FromHex("#f0b440")))
            .Style(MaterialSlot.Gold, SurfaceStyle.Metal(Rgb.FromHex("#e0b040")))
            .Style(MaterialSlot.Cloth, SurfaceStyle.Matte(Rgb.FromHex("#7a2e1e")))
            .Style(MaterialSlot.Gunmetal, SurfaceStyle.Metal(Rgb.FromHex("#3e3a3a")))
            .Style(MaterialSlot.Stone, SurfaceStyle.Matte(Rgb.FromHex("#4a3c36")))
            .Style(MaterialSlot.Abyss, SurfaceStyle.Matte(Rgb.FromHex("#120e12")))
            .Style(MaterialSlot.Lava, Kit.Ember("#ff7a1a"))
            .Style(MaterialSlot.Energy, Kit.Ember("#ff8a2a"))
            .Glow(Rgb.FromHex("#ff8a2a"))
            .Backdropped(Rgb.FromHex("#2a140c"))
            .Scaled(tier.Size() * 1.36f);
        TokenStance.Square(u, headOn: true);
        HyperionStance(u);
        AttachHyperionKit(u, veteran, champion);
        return u;
    }

    /// <summary>
    /// Braced titan stance: level collarbones, flail arm raised out on screen-left, left fist braced forward.
    /// </summary>
    private static void HyperionStance(UnitBuild u)
    {
        Posing.Mirror(u, ".R", "spine.003", "shoulder");
        Reach.Aim(u, "upper_arm.R", "shoulder.R", new Vector3(-0.56f, -0.82f, 0.14f));
        Reach.Aim(u, "forearm.R", "upper_arm.R", new Vector3(-0.44f, 0.36f, 0.82f));
        Reach.Aim(u, "upper_arm.L", "shoulder.L", new Vector3(0.46f, -0.84f, 0.22f));
        Reach.Aim(u, "forearm.L", "upper_arm.L", new Vector3(-0.22f, -0.05f, 0.97f));
        Hands.Curl(u, "hand.L", 80f);
    }

    /// <summary>
    /// Attaches dreadnought helm, star visor, reactor, anvil pauldrons, plate, tassets, flail and champion adds.
    /// </summary>
    private static void AttachHyperionKit(UnitBuild u, bool veteran, bool champion)
    {
        u.With(
            new Greathelm { Metal = MaterialSlot.Armor, Trim = MaterialSlot.Gold, Hem = MaterialSlot.Armor,
                Flat = false, Dome = champion ? 0.52f : 0.85f, Brow = 0.004f, Ridge = false, Tee = false,
                Slit = MaterialSlot.Abyss, Visor = 0.028f, VisorSweep = 86f, Recess = MaterialSlot.Abyss },
            Faces.StarVisor(),
            new Breastplate { Plate = MaterialSlot.Armor, Trim = MaterialSlot.Gold, Keel = null,
                Plackart = veteran ? MaterialSlot.Plate : null, PlackartTrim = false },
            new AnvilPauldrons { Plate = MaterialSlot.Plate, Horns = MaterialSlot.Gold,
                Size = veteran ? 1.18f : 0.96f, Double = veteran },
            new LimbPlate { Bone = "forearm.L", Span = new(0.14f, 0.86f),
                Radii = new(veteran ? 0.078f : 0.07f, veteran ? 0.064f : 0.058f),
                Plate = MaterialSlot.Armor, Rim = MaterialSlot.Gold },
            new BoxTassets { Plate = MaterialSlot.Armor, Edge = MaterialSlot.Gold, Belt = MaterialSlot.Gunmetal,
                Lames = 1, Width = 0.84f, Offset = 0.014f },
            new Greaves { Plate = MaterialSlot.Armor, Trim = MaterialSlot.Gold, Knee = MaterialSlot.Gold,
                Pointed = true, Sabatons = veteran ? 1.32f : 1.08f },
            HyperionFlail(veteran, champion));
        u.Pair("hand.L", Box(MaterialSlot.Armor, 0.085f, 0.024f, 0.07f, 0.008f), At(0.8f, 1.466f, -0.066f));
        u.Soft(Stars.FourPoint(MaterialSlot.Gold, 0.105f, 0.024f, 0.34f), At(0, 1.38f, 0.205f),
            "spine.002", "spine.003");
        u.Soft(Stars.FourPoint(MaterialSlot.Energy, 0.068f, 0.032f, 0.32f), At(0, 1.38f, 0.207f),
            "spine.002", "spine.003");
        if (champion)
        {
            u.With(
                new StarCrown { Seat = Seat.On("head").Resized(new(0, 1.76f, 0), 1.42f, new(0, 0.024f, 0)),
                    Tall = 0.112f, Gold = MaterialSlot.Trim },
                new Cape { Cloth = MaterialSlot.Cloth, Trim = MaterialSlot.Gold, Collar = false,
                    BackOffset = 0.055f, Sweep = 112f, Hem = 0.25f, Flare = 1.65f, Panels = 1 });
        }
    }

    /// <summary>The meteor flail: blazing cracked stone meteor hung from a stout chain.</summary>
    private static Flail HyperionFlail(bool veteran, bool champion) => new()
    {
        Hand = "hand.R",
        Aim = new(-0.36f, 0.92f, 0.16f),
        Hang = new(-0.25f, -0.96f, 0.08f),
        Haft = 0.45f,
        Links = 3,
        Link = 0.09f,
        LinkWidth = 0.017f,
        Ball = champion ? 0.145f : veteran ? 0.132f : 0.12f,
        Shaft = MaterialSlot.Gunmetal,
        Grip = MaterialSlot.Gunmetal,
        Iron = MaterialSlot.Stone,
        Cracks = MaterialSlot.Lava,
        Guard = veteran ? MaterialSlot.Plate : null,
        Crown = champion ? MaterialSlot.Gold : null,
    };
}
