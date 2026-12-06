using System.Numerics;
using AstralBreach.Art.Units.Profile;
using PixelForge.Palette;
using PixelForge.Sdf;
using PixelForge.Shading;
using static MutedStyles;

/// <summary>
/// Scrapyard goblin: a squat, hunched, big-eared scavenger in leather and scrap with a bearded war axe. Elite, the
/// Scrap Boss, adds mismatched scrap: a dented copper pot helm, a tin breastplate over the belly, symmetric spiked
/// pauldrons and knee plates, and a second blade on his axe; champion, the Scrapyard Warboss, crowns the helm in
/// gold, gilds the breastplate and thigh tassets, sweeps a ragged red cloak and wields twin double-bitted war axes.
/// </summary>
public static partial class Designs
{
    private static UnitBuild ScrapGoblin(Tier tier)
    {
        bool elite = tier >= Tier.Elite, king = tier == Tier.Champion;
        var u = GoblinPalette(new UnitBuild(Ual, UnitFaction.Neutral))
            .Standing("Sword_Idle", 0.3f)
            .Body(["head"], ("M_Main", MaterialSlot.Skin), ("M_Joints", MaterialSlot.Skin))
            .Bone("head", 1.46f, 1.46f).Bone("neck", 0.72f, 0.85f)
            .Paint(MaterialSlot.Hide, "neck")
            .Bones(1.0f, 0.84f, "upper_arm.L", "upper_arm.R", "forearm.L", "forearm.R")
            .Bones(1.25f, 1.25f, "hand.L", "hand.R")
            .Bones(1.55f, 1.25f, [.. Hands.Digits("hand.L"), .. Hands.Digits("hand.R")])
            .Bones(1.0f, 0.6f, "thigh.L", "thigh.R", "shin.L", "shin.R")
            .Bones(1.15f, 1.15f, "foot.L", "foot.R", "toe.L", "toe.R")
            .Bones(1.0f, 0.88f, "spine.001", "spine.002", "spine.003")
            .Tilt("spine.001", 6f).Tilt("spine.002", 12f).Tilt("spine.003", 10f)
            .Tilt("neck", -14f).Tilt("upper_arm.L", 18f).Tilt("upper_arm.R", 18f)
            .Scaled(0.78f * tier.Size());
        TokenStance.Square(u);
        GoblinPose(u, king);
        AttachGoblinKit(u, elite, king);
        return u;
    }

    /// <summary>Levels collarbones and frames the weapon arm(s) cleanly outside the torso and ears.</summary>
    private static void GoblinPose(UnitBuild u, bool king)
    {
        Posing.Mirror(u, ".R", "spine.003", "shoulder");
        Reach.Aim(u, "upper_arm.R", "shoulder.R", new Vector3(-0.56f, -0.76f, 0.22f));
        Reach.Aim(u, "forearm.R", "upper_arm.R", new Vector3(-0.38f, 0.26f, 0.88f));
        if (!king) return;
        Reach.Aim(u, "upper_arm.L", "shoulder.L", new Vector3(0.58f, -0.74f, 0.20f));
        Reach.Aim(u, "forearm.L", "upper_arm.L", new Vector3(0.46f, 0.24f, 0.85f));
    }

    /// <summary>Attaches head, leathers, axes and elite/champion scrap armour, helm, cloak and crown.</summary>
    private static void AttachGoblinKit(UnitBuild u, bool elite, bool king)
    {
        u.With(new GoblinHead(), Faces.Goblin(), new ScavengerLeathers(),
            new WarAxe
            {
                Aim = new(-0.28f, 0.94f, 0.14f),
                Size = king ? 1.08f : 1f,
                Head = MaterialSlot.Armor, Haft = MaterialSlot.Wood, Double = elite,
            });
        if (elite)
        {
            u.With(new PotHelm
                {
                    Metal = king ? MaterialSlot.Gunmetal : MaterialSlot.Trim,
                    Band = king ? MaterialSlot.Gold : MaterialSlot.Gunmetal,
                },
                new Cuirass
                {
                    Trim = king ? MaterialSlot.Gold : MaterialSlot.Gunmetal,
                    Belt = king ? MaterialSlot.Hide : null,
                },
                new SpikedPauldrons { Plate = MaterialSlot.Plate },
                new KneePlates { Material = MaterialSlot.Plate });
        }
        if (king) AttachGoblinChampion(u);
    }

    /// <summary>Attaches warboss tassets, cloak, crown and off-hand double-bitted war axe.</summary>
    private static void AttachGoblinChampion(UnitBuild u) => u.With(
        new BoxTassets { Plate = MaterialSlot.Plate, Edge = MaterialSlot.Gold, Belt = MaterialSlot.Hide, Lames = 1 },
        new Cape
        {
            Cloth = MaterialSlot.Cloth, Trim = MaterialSlot.Gold, Collar = false,
            Hem = 0.44f, Torn = true, Flare = 1.50f,
        },
        new Crown { Centre = PotHelm.Brim, Radius = 0.095f, Plan = PotHelm.Plan, Tall = 0.088f },
        new WarAxe
        {
            Hand = "hand.L", Aim = new Vector3(0.38f, 0.90f, 0.16f), Roll = 55f,
            Size = 1.05f, Double = true, Head = MaterialSlot.Armor, Haft = MaterialSlot.Wood,
        });

    /// <summary>
    /// The goblin's colours: green skin, scavenged leathers and red rags, mismatched iron, brass and gold, and a
    /// dark earthen backdrop.
    /// </summary>
    private static UnitBuild GoblinPalette(UnitBuild u) => u
            .Style(MaterialSlot.Skin, new SurfaceStyle(
                PaletteRamp.Create(Rgb.FromHex("#6f8c50"), RampStyle.Material), 0.2f, 10f, false))
            .Style(MaterialSlot.Hide, SurfaceStyle.Satin(Rgb.FromHex("#5c3b28")))
            .Style(MaterialSlot.Wood, SurfaceStyle.Satin(Rgb.FromHex("#8a6a45")))
            .Style(MaterialSlot.Plinth, SurfaceStyle.Matte(Rgb.FromHex("#4b3d33")))
            .Style(MaterialSlot.Cloth, SurfaceStyle.Matte(Rgb.FromHex("#8a2c24")))
            .Style(MaterialSlot.Armor, SurfaceStyle.Satin(Rgb.FromHex("#7b818b")))
            .Style(MaterialSlot.Gunmetal, SurfaceStyle.Satin(Rgb.FromHex("#4c4c56")))
            .Style(MaterialSlot.Trim, Dulled("#c08a3a", 0.14f))
            .Style(MaterialSlot.Gold, Dulled("#e0ae42", 0.14f))
            .Style(MaterialSlot.Bone, SurfaceStyle.Satin(Rgb.FromHex("#dfe4ea")))
            .Style(MaterialSlot.Plate, SurfaceStyle.Matte(Rgb.FromHex("#80492c")))
            .Glow(Rgb.FromHex("#46e4ff"))
            .Backdropped(Rgb.FromHex("#2a1a10"));
}
