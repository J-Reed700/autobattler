using System.Numerics;
using AstralBreach.Art.Units.Profile;
using PixelForge.Palette;
using PixelForge.Sdf;
using PixelForge.Shading;

/// <summary>
/// Sunblade Duelist (Forge): a lean young duellist in a cream riveted brigandine over charcoal sleeves and trousers,
/// dark greaves, under an open bronze helm, a bronze pauldron on the shoulder of his free arm and a short crimson sash
/// skirt over the thighs. He holds a crescent sabre raised out to the side, its cutting edge burning. Each tier changes
/// the blade and adds armour: a plain iron sabre; then a longer, wider one with a gilt guard and a lit groove, a plated
/// sword arm and a heavier pauldron; then his signature sun-sabre, longer again and burning along its whole flat, under
/// a crest of three flame-shaped gold blades.
/// </summary>
public static partial class Designs
{
    private static UnitBuild SunbladeDuelist(Tier tier)
    {
        var head = new HumanHead { Cut = HairCut.Crop, Age = Age.Young };
        var u = new UnitBuild(Ual, UnitFaction.Forge)
            .Standing("Sword_Idle", 0.3f)
            .Body(["head"], ("M_Main", MaterialSlot.Abyss), ("M_Joints", MaterialSlot.Gunmetal))
            .Paint(MaterialSlot.Skin, [.. Hands.Of("hand.L"), .. Hands.Of("hand.R")])
                        .Paint(MaterialSlot.Abyss, "foot.L", "foot.R", "toe.L", "toe.R")
            .Style(MaterialSlot.Skin, HumanHead.Flesh("#c98c66"))
            .Style(MaterialSlot.Hair, SurfaceStyle.Matte(Rgb.FromHex("#2b2422")))
            .Style(MaterialSlot.Hide, SurfaceStyle.Satin(Rgb.FromHex("#80402a")))
            .Style(MaterialSlot.Cloth, SurfaceStyle.Matte(Rgb.FromHex("#b01e30")))
            .Style(MaterialSlot.Abyss, SurfaceStyle.Satin(Rgb.FromHex("#34343c")))
            .Style(MaterialSlot.Bone, SurfaceStyle.Satin(Rgb.FromHex("#d8cfb8")))
            .Style(MaterialSlot.Gunmetal, SurfaceStyle.Metal(Rgb.FromHex("#3e3a3a")))
            .Style(MaterialSlot.Armor, SurfaceStyle.Metal(Rgb.FromHex("#8a5a3c")))
            .Style(MaterialSlot.Plate, SurfaceStyle.Metal(Rgb.FromHex("#a09a94")))
            .Style(MaterialSlot.Trim, SurfaceStyle.Metal(Rgb.FromHex("#f0b440")))
            .Style(MaterialSlot.Gold, SurfaceStyle.Metal(Rgb.FromHex("#e0b040")))
            .Style(MaterialSlot.Lava, Kit.Ember("#ff7a1a"))
            .Glow(Rgb.FromHex("#ff8a2a"))
            .Backdropped(Rgb.FromHex("#2a140c"))
            .Scaled(tier.Size());
        TokenStance.Square(u, headOn: true);
        bool veteran = tier >= Tier.Elite;
        u.With(head, Faces.Human(head, "#2b2422"), new GaleaHelm { Metal = MaterialSlot.Armor,
            Gilt = MaterialSlot.Gold },
            new Cuirass { Plate = MaterialSlot.Bone, Trim = MaterialSlot.Gold, Belt = MaterialSlot.Cloth },
            new Greaves { Plate = MaterialSlot.Gunmetal, Knee = MaterialSlot.Gunmetal },
            new Tabard { Top = 1.08f, Hem = 0.7f, Sweep = 58f, Depth = 0.92f, Belt = null },
            new PlatePauldrons { Seat = Seat.On("shoulder.L").Then(Matrix4x4.CreateTranslation(0, -0.035f, 0)),
                Tip = 40f, Size = veteran ? 1.12f : 1f, Plate = MaterialSlot.Armor, Lames = veteran ? 2 : 1 },
            DuelistSabre(tier));
        if (tier == Tier.Champion) u.With(new FlameBladeCrest());
        if (veteran) u.With(new Rerebraces { Plate = MaterialSlot.Armor, Trim = MaterialSlot.Gold },
            new SmithGauntlets { Iron = MaterialSlot.Armor, Rim = MaterialSlot.Gold });
        return u;
    }

    /// <summary>
    /// The duelist's sabre: plain iron; a longer gilt-guarded one with a lit groove; then the sun-sabre.
    /// </summary>
    private static CrescentSabre DuelistSabre(Tier tier) => tier switch
    {
        Tier.Champion => new CrescentSabre { Length = 1.0f, Bend = 0.26f, Width = 0.058f, Edge = MaterialSlot.Lava,
            EdgeOut = true, Aim = new(-1.1f, 1f, 0.35f),
            Fuller = MaterialSlot.Lava },
        Tier.Elite => new CrescentSabre { Length = 0.84f, Bend = 0.2f, Width = 0.044f, Edge = MaterialSlot.Lava,
            EdgeOut = true, Aim = new(-1.1f, 1f, 0.35f),
            Fuller = MaterialSlot.Lava },
        _ => new CrescentSabre { EdgeOut = true, Aim = new(-1.1f, 1f, 0.35f), Edge = MaterialSlot.Lava,
            Fittings = MaterialSlot.Gunmetal },
    };
}
