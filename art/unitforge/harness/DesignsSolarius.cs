using System.Numerics;
using AstralBreach.Art.Units.Profile;
using PixelForge.Palette;
using PixelForge.Sdf;
using PixelForge.Shading;

/// <summary>
/// Solarius, The Astral Forgemaster (Forge commander): a broad, black-bearded forgemaster in a bronze riveted cuirass
/// under a dark leather apron over charcoal sleeves, a crimson cape hanging behind and a gold star-point circlet.
/// Riveted forge gauntlets close both forearms. He holds a long forge hammer raised over his shoulder, its blackened
/// head inlaid with an ember four-point star. Each tier changes the hammer and adds armour: a plain iron-headed hammer
/// and a short cape; then a heavier gold-capped hammer, iron plates on the apron, bronze rerebraces and a longer cape;
/// then his signature star hammer, hourglass-headed with a star standing out past it, a taller crown of stars and a
/// long, pleated cloak.
/// </summary>
public static partial class Designs
{
    private static UnitBuild Solarius(Tier tier)
    {
        var head = new HumanHead { Beard = BeardCut.Full, Cut = HairCut.Mane };
        var u = new UnitBuild(Ual, UnitFaction.Forge)
            .Standing("Sword_Idle", 0.3f)
            .Body(["head"], ("M_Main", MaterialSlot.Abyss), ("M_Joints", MaterialSlot.Gunmetal))
            .Paint(MaterialSlot.Skin, [.. Hands.Of("hand.L"), .. Hands.Of("hand.R")])
            .Paint(MaterialSlot.Gunmetal, "foot.L", "foot.R", "toe.L", "toe.R")
            .Bones(1.1f, 1f, "upper_arm.L", "upper_arm.R", "forearm.L", "forearm.R")
            .Bones(1.15f, 1f, "thigh.L", "thigh.R", "shin.L", "shin.R")
            .Bones(1.2f, 1.2f, [.. Hands.Of("hand.L"), .. Hands.Of("hand.R")])
            .Bone("spine.002", 1.1f, 1f).Bone("spine.003", 1.15f, 1f)
            .Style(MaterialSlot.Skin, HumanHead.Flesh("#c98c66"))
            .Style(MaterialSlot.Hair, SurfaceStyle.Matte(Rgb.FromHex("#2b2422")))
            .Style(MaterialSlot.Hide, SurfaceStyle.Satin(Rgb.FromHex("#2c2420")))
            .Style(MaterialSlot.Abyss, SurfaceStyle.Satin(Rgb.FromHex("#3a3c48")))
            .Style(MaterialSlot.Cloth, SurfaceStyle.Matte(Rgb.FromHex("#a81a2c")))
            .Style(MaterialSlot.Wood, SurfaceStyle.Matte(Rgb.FromHex("#7a5434")))
            .Style(MaterialSlot.Gunmetal, SurfaceStyle.Satin(Rgb.FromHex("#3e3a3a")))
            .Style(MaterialSlot.Armor, SurfaceStyle.Satin(Rgb.FromHex("#8a5a3c")))
            .Style(MaterialSlot.Plate, SurfaceStyle.Satin(Rgb.FromHex("#6a6460")))
            .Style(MaterialSlot.Trim, new SurfaceStyle(
                PaletteRamp.Create(Rgb.FromHex("#f0b440"), RampStyle.Metal with { HighlightLift = 0.12f }),
                0f, 8f, false))
            .Style(MaterialSlot.Gold, new SurfaceStyle(
                PaletteRamp.Create(Rgb.FromHex("#e0b040"), RampStyle.Metal with { HighlightLift = 0.14f }),
                0f, 8f, false))
            .Style(MaterialSlot.Lava, Kit.Ember("#ff7a1a"))
            .Glow(Rgb.FromHex("#ff8a2a"))
            .Backdropped(Rgb.FromHex("#2a140c"))
            .Scaled(tier.Size() * 1.1f);
        TokenStance.Square(u, headOn: true);
        Posing.Mirror(u, ".R", "spine.003", "shoulder");
        Hands.Curl(u, "hand.L", 85f);
        bool veteran = tier >= Tier.Elite, champion = tier == Tier.Champion;
        u.With(head, Faces.Human(head, "#2b2422", compact: true), new StarCrown { Tall = champion ? 0.13f : 0.085f },
            new Cape { Cloth = MaterialSlot.Cloth, Hem = champion ? 0.1f : veteran ? 0.3f : 0.55f,
                Panels = champion ? 3 : 1, Flare = champion ? 1.15f : 1f },
            new Cuirass { Plate = MaterialSlot.Armor, Trim = MaterialSlot.Gold, Width = 1.05f,
                Belt = MaterialSlot.Hide },
            new SmithApron { Leather = MaterialSlot.Hide, Plates = veteran ? MaterialSlot.Plate : null },
            new PlatePauldrons { Seat = Seat.On("shoulder.L").Then(Matrix4x4.CreateTranslation(0, -0.035f, 0)),
                Tip = 40f, Size = veteran ? 0.92f : 0.85f, Lames = 1 },
            new SmithGauntlets { Iron = MaterialSlot.Armor, Rim = MaterialSlot.Gold }, ForgemasterHammer(tier));
        if (veteran) u.With(new Rerebraces { Plate = MaterialSlot.Armor, Trim = MaterialSlot.Gold });
        return u;
    }

    /// <summary>The raised hammer: iron-headed; a heavier gold-capped one; then the star hammer.</summary>
    private static SmithHammer ForgemasterHammer(Tier tier)
    {
        Vector3 aim = new(-0.3f, 1f, 0.35f);
        return tier switch
        {
            Tier.Champion => new SmithHammer { Aim = aim, Haft = 0.62f, Head = 0.34f, Block = 0.14f, Peen = false,
                Waist = 0.6f, Metal = MaterialSlot.Gunmetal, Bands = MaterialSlot.Gold, Star = MaterialSlot.Lava },
            Tier.Elite => new SmithHammer { Aim = aim, Haft = 0.58f, Head = 0.3f, Block = 0.12f, Peen = false,
                Bands = MaterialSlot.Gold },
            _ => new SmithHammer { Aim = aim, Haft = 0.52f, Head = 0.26f, Block = 0.1f, Peen = false },
        };
    }
}
