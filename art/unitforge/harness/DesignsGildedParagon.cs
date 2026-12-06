using System.Numerics;
using AstralBreach.Art.Units.Profile;
using PixelForge.Palette;
using PixelForge.Sdf;
using PixelForge.Shading;

/// <summary>
/// Gilded Paragon (Forge): a knight in bronze plate with gilded edges and an oxblood tabard cut above the knees, over
/// dark mail that shows at the neck between the helm and the pauldrons. Bare iron domed pauldrons cap both shoulders, a
/// value apart from the bronze helm between them so neither merges into it, and with no gilt rim to run up beside it;
/// they ride the collarbones, set a little low, so the far one stays put when the sword arm rises rather than climbing
/// into the helm. He holds a spiked eight-point star shield studded with ember nails low enough that the near pauldron
/// shows over it, and raises his blade out to the side, bright steel clear of his arm. Both thighs are plated bronze
/// down into closed bronze greaves rimmed in gold. His closed great-helm has a dark slit and two burning eyes stamped
/// on one level row, split by a gilded face strip, under a gold fan crest standing across it from ear to ear; the helm
/// and its eyes are the same on every tier. Each tier changes both blade and shield and adds armour: a plain arming
/// sword and a small iron shield with a bronze boss; then a gilded longsword, bronze rerebraces rimmed in gold down
/// both upper arms, and a broader, thicker shield with a gold star under a gilded boss; then his signature star blade,
/// a crest grown into a flame plume, and gold rays fanning out between the shield's points, the shield held lower and
/// further out so the tabard's star shows beside it.
/// </summary>
public static partial class Designs
{
    private static UnitBuild GildedParagon(Tier tier)
    {
        bool veteran = tier >= Tier.Elite;
        var u = new UnitBuild(Ual, UnitFaction.Forge)
            .Standing("Sword_Idle", 0.3f)
            .Body(["head"], ("M_Main", MaterialSlot.Gunmetal), ("M_Joints", MaterialSlot.Gunmetal))
            .Paint(MaterialSlot.Armor, "thigh.L", "thigh.R")
            .Tilt("forearm.L", 70f)
            .Style(MaterialSlot.Armor, SurfaceStyle.Metal(Rgb.FromHex("#8a5a3c")))
            .Style(MaterialSlot.Gold, SurfaceStyle.Metal(Rgb.FromHex("#e0b040")))
            .Style(MaterialSlot.Trim, SurfaceStyle.Metal(Rgb.FromHex("#f0b440")))
            .Style(MaterialSlot.Plate, SurfaceStyle.Metal(Rgb.FromHex("#6a6460")))
            .Style(MaterialSlot.Bone, SurfaceStyle.Satin(Rgb.FromHex("#c4c0b8")))
            .Style(MaterialSlot.Cloth, SurfaceStyle.Matte(Rgb.FromHex("#7a2e1e")))
            .Style(MaterialSlot.Gunmetal, SurfaceStyle.Metal(Rgb.FromHex("#3e3a3a")))
            .Style(MaterialSlot.Hide, SurfaceStyle.Satin(Rgb.FromHex("#5e3420")))
            .Style(MaterialSlot.Crystal, SurfaceStyle.Satin(Rgb.FromHex("#ff8a2a")))
            .Glow(Rgb.FromHex("#ff8a2a"))
            .Backdropped(Rgb.FromHex("#2a140c"))
            .Scaled(tier.Size());
        TokenStance.Square(u, headOn: true);
        bool champion = tier == Tier.Champion;
        u.With(new FanCrestHelm { Crest = champion ? 0.3f : 0.2f, Inlay = champion ? MaterialSlot.Crystal : null },
            new Cuirass { Plate = MaterialSlot.Armor, Trim = MaterialSlot.Gold },
            new Tabard { Top = 1.08f, Hem = 0.65f, Sweep = 132f, Depth = 0.96f, Belt = null, Star = true },
            new PlatePauldrons { Seat = Seat.On("shoulder.L").Then(Matrix4x4.CreateTranslation(0, -0.035f, 0)), Plate = MaterialSlot.Plate, Trim = MaterialSlot.Plate, Lames = 0, Tip = 40f },
            new LimbPlate { Span = new(-0.06f, 0.9f), Radii = new(0.08f, 0.068f), Rim = MaterialSlot.Gold },
            new SmithGauntlets { Iron = MaterialSlot.Armor, Rim = MaterialSlot.Gold },
            ParagonShield(tier), ParagonBlade(tier));
        if (veteran) u.With(new Rerebraces { Plate = MaterialSlot.Armor, Trim = MaterialSlot.Gold });
        return u;
    }

    /// <summary>
    /// The paragon's star shield, growing a step a tier: a small iron shield with a bronze boss; then broader and thicker,
    /// its boss gilded over a gold star; then with gold rays fanning out between its points, held lower and further out.
    /// </summary>
    private static StarShield ParagonShield(Tier tier) => tier switch
    {
        Tier.Champion => new StarShield { Radius = 0.47f, Offset = new(0.12f, -0.15f, 0.07f), Nails = MaterialSlot.Crystal, Depth = 0.045f, Boss = MaterialSlot.Gold, Inlay = MaterialSlot.Gold, Rays = MaterialSlot.Gold },
        Tier.Elite => new StarShield { Radius = 0.46f, Offset = new(0.06f, -0.09f, 0.07f), Nails = MaterialSlot.Crystal, Depth = 0.045f, Boss = MaterialSlot.Gold, Inlay = MaterialSlot.Gold },
        _ => new StarShield { Radius = 0.38f, Offset = new(0.04f, -0.04f, 0.07f), Nails = MaterialSlot.Crystal, Boss = MaterialSlot.Armor },
    };

    /// <summary>
    /// The paragon's blade, a new one a tier: a plain arming sword with iron fittings; a longer longsword with a gilded
    /// guard; and his signature star blade, broad and long, its guard a gold four-point star round an ember gem.
    /// </summary>
    private static GildedLongsword ParagonBlade(Tier tier) => tier switch
    {
        Tier.Champion => new GildedLongsword { Blade = MaterialSlot.Bone, Length = 0.96f, Width = 0.044f, Quillons = 0.15f, Star = MaterialSlot.Crystal, Fuller = MaterialSlot.Gold },
        Tier.Elite => new GildedLongsword { Blade = MaterialSlot.Bone },
        _ => new GildedLongsword { Blade = MaterialSlot.Bone, Length = 0.64f, Quillons = 0.1f, Fittings = MaterialSlot.Armor },
    };
}
