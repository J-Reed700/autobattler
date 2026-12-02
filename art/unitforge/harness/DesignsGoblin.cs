using System.Numerics;
using AstralBreach.Art.Units.Profile;
using PixelForge.Palette;
using PixelForge.Sdf;
using PixelForge.Shading;

/// <summary>
/// Scrapyard goblin: a squat, hunched, big-eared scavenger in leather and scrap with a bearded war axe. Elite, the Scrap
/// Boss, adds mismatched scrap: a dented copper pot helm, a tin breastplate over the belly, rusted spiked pauldrons and
/// knee plates, and a second blade on his axe; champion, the Scrapyard Warboss, trades the pot for a gold crown on his bare head, gilds the breastplate's
/// edges and takes a second axe.
/// </summary>
public static partial class Designs
{
    private static UnitBuild ScrapGoblin(Tier tier)
    {
        var u = GoblinPalette(new UnitBuild(Ual, UnitFaction.Neutral))
            .Standing("Sword_Idle", 0.3f)
            .Body(["head"], ("M_Main", MaterialSlot.Skin), ("M_Joints", MaterialSlot.Skin))
            .Bone("head", 1.46f, 1.46f).Bone("neck", 0.9f, 0.8f)
            .Bones(1.0f, 0.84f, "upper_arm.L", "upper_arm.R", "forearm.L", "forearm.R")
            .Bones(1.25f, 1.25f, "hand.L", "hand.R").Bones(1.55f, 1.25f, [.. Hands.Digits("hand.L"), .. Hands.Digits("hand.R")])
            .Bones(1.0f, 0.6f, "thigh.L", "thigh.R", "shin.L", "shin.R")
            .Bones(1.15f, 1.15f, "foot.L", "foot.R", "toe.L", "toe.R")
            .Bones(1.0f, 0.88f, "spine.001", "spine.002", "spine.003")
            .Tilt("spine.001", 8f).Tilt("spine.002", 16f).Tilt("spine.003", 12f).Tilt("neck", -20f).Tilt("upper_arm.L", 18f).Tilt("upper_arm.R", 18f)
            .Scaled(0.78f * tier.Size());
        TokenStance.Square(u);
        u.With(new GoblinHead(), Faces.Goblin(), new ScavengerLeathers(),
            new WarAxe { Head = MaterialSlot.Armor, Haft = MaterialSlot.Wood, Double = tier >= Tier.Elite });
        if (tier >= Tier.Elite)
        {
            if (tier == Tier.Elite) u.With(new PotHelm { Metal = MaterialSlot.Trim });
            u.With(new Cuirass { Trim = tier == Tier.Champion ? MaterialSlot.Gold : MaterialSlot.Gunmetal },
                new SpikedPauldrons { Plate = MaterialSlot.Plate }, new KneePlates { Material = MaterialSlot.Plate });
        }
        if (tier == Tier.Champion)
        {
            Posing.Mirror(u, ".L", "spine.003", "shoulder", "upper_arm", "forearm");
            u.With(new Crown { Centre = new Vector3(0, 1.716f, -0.004f), Radius = 0.082f, Plan = Vector2.One, Tall = 0.075f },
                new WarAxe { Hand = "hand.L", Aim = new Vector3(0.3f, 1f, 0.1f), Roll = 30f, Head = MaterialSlot.Armor, Haft = MaterialSlot.Wood });
        }
        return u;
    }

    /// <summary>The goblin's colours: green skin, scavenged leathers and red rags, mismatched iron, brass and gold, and a
    /// dark earthen backdrop.</summary>
    private static UnitBuild GoblinPalette(UnitBuild u) => u
            .Style(MaterialSlot.Skin, new SurfaceStyle(PaletteRamp.Create(Rgb.FromHex("#6f8c50"), RampStyle.Material), 0.2f, 10f, false))
            .Style(MaterialSlot.Hide, SurfaceStyle.Satin(Rgb.FromHex("#5c3b28")))
            .Style(MaterialSlot.Wood, SurfaceStyle.Satin(Rgb.FromHex("#8a6a45")))
            .Style(MaterialSlot.Plinth, SurfaceStyle.Matte(Rgb.FromHex("#4b3d33")))
            .Style(MaterialSlot.Cloth, SurfaceStyle.Matte(Rgb.FromHex("#8a2c24")))
            .Style(MaterialSlot.Armor, SurfaceStyle.Metal(Rgb.FromHex("#7b818b")))
            .Style(MaterialSlot.Gunmetal, SurfaceStyle.Metal(Rgb.FromHex("#4c4c56")))
            .Style(MaterialSlot.Trim, SurfaceStyle.Metal(Rgb.FromHex("#c08a3a")))
            .Style(MaterialSlot.Gold, SurfaceStyle.Metal(Rgb.FromHex("#e0ae42")))
            .Style(MaterialSlot.Bone, SurfaceStyle.Metal(Rgb.FromHex("#dfe4ea")))
            .Style(MaterialSlot.Plate, SurfaceStyle.Matte(Rgb.FromHex("#80492c")))
            .Glow(Rgb.FromHex("#46e4ff"))
            .Backdropped(Rgb.FromHex("#2a1a10"));
}
