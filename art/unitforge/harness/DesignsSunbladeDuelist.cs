using System.Numerics;
using AstralBreach.Art.Units.Profile;
using PixelForge.Palette;
using PixelForge.Sdf;
using PixelForge.Shading;

/// <summary>
/// Sunblade Duelist (Forge): a lean duellist in a cream riveted brigandine over charcoal sleeves and trousers, dark
/// greaves, under a closed bronze-and-gold solar visor helm with glowing amber eyes, bronze pauldrons and a short
/// crimson sash skirt over the thighs. He holds a crescent sabre raised out to the side. Each tier changes the blade
/// and adds armour: a plain steel sabre; then a longer, wider gilt-edged one, a plated sword arm and lamed
/// pauldrons; then his signature sun-sabre burning along its whole flat, a crimson cape and a crest of three
/// flame-shaped gold blades atop the closed helm.
/// </summary>
public static partial class Designs
{
    private static UnitBuild SunbladeDuelist(Tier tier)
    {
        var u = new UnitBuild(Ual, UnitFaction.Forge)
            .Standing("Sword_Idle", 0.3f)
            .Body(["head"], ("M_Main", MaterialSlot.Abyss), ("M_Joints", MaterialSlot.Gunmetal))
            .Paint(MaterialSlot.Skin, [.. Hands.Of("hand.L"), .. Hands.Of("hand.R")])
            .Paint(MaterialSlot.Abyss, "foot.L", "foot.R", "toe.L", "toe.R")
            .Style(MaterialSlot.Skin, HumanHead.Flesh("#c98c66"))
            .Style(MaterialSlot.Hide, SurfaceStyle.Satin(Rgb.FromHex("#80402a")))
            .Style(MaterialSlot.Cloth, SurfaceStyle.Matte(Rgb.FromHex("#b01e30")))
            .Style(MaterialSlot.Abyss, SurfaceStyle.Satin(Rgb.FromHex("#34343c")))
            .Style(MaterialSlot.Bone, SurfaceStyle.Satin(Rgb.FromHex("#d8cfb8")))
            .Style(MaterialSlot.Gunmetal, SurfaceStyle.Satin(Rgb.FromHex("#3e3a3a")))
            .Style(MaterialSlot.Armor, SurfaceStyle.Satin(Rgb.FromHex("#8a5a3c")))
            .Style(MaterialSlot.Plate, SurfaceStyle.Satin(Rgb.FromHex("#a09a94")))
            .Style(MaterialSlot.Trim, new SurfaceStyle(
                PaletteRamp.Create(Rgb.FromHex("#f0b440"), RampStyle.Metal with { HighlightLift = 0.12f }),
                0f, 8f, false))
            .Style(MaterialSlot.Gold, new SurfaceStyle(
                PaletteRamp.Create(Rgb.FromHex("#e0b040"), RampStyle.Metal with { HighlightLift = 0.14f }),
                0f, 8f, false))
            .Style(MaterialSlot.Lava, Kit.Ember("#ff7a1a"))
            .Glow(Rgb.FromHex("#ff8a2a"))
            .Backdropped(Rgb.FromHex("#2a140c"))
            .Scaled(tier.Size());
        TokenStance.Square(u, headOn: true);
        Posing.Mirror(u, ".R", "spine.003", "shoulder");
        Hands.Curl(u, "hand.L", 85f);
        OutfitDuelist(u, tier);
        return u;
    }

    /// <summary>Equips the duelist's closed solar helm, brigandine, pauldrons, sabre and tier upgrades.</summary>
    private static void OutfitDuelist(UnitBuild u, Tier tier)
    {
        bool veteran = tier >= Tier.Elite, champion = tier == Tier.Champion;
        u.With(
            new Greathelm
            {
                Metal = MaterialSlot.Armor, Trim = MaterialSlot.Gold, Hem = MaterialSlot.Gunmetal,
                Dome = 0.92f, Tee = false, Slit = MaterialSlot.Abyss, Visor = 0.024f, VisorSweep = 116f,
                Glare = ("#ff8a2a", "#ffe6a8"), Squared = true,
            },
            new Cuirass { Plate = MaterialSlot.Bone, Trim = MaterialSlot.Gold, Belt = MaterialSlot.Cloth },
            new Greaves { Plate = MaterialSlot.Gunmetal, Knee = MaterialSlot.Gunmetal },
            new Tabard { Top = 1.08f, Hem = 0.7f, Sweep = 58f, Depth = 0.92f, Belt = null },
            new PlatePauldrons
            {
                Seat = Seat.On("shoulder.L").Then(Matrix4x4.CreateTranslation(0, -0.035f, 0)),
                Tip = 40f, Size = champion ? 1.14f : veteran ? 1.0f : 0.88f, Plate = MaterialSlot.Armor,
                Lames = champion ? 2 : veteran ? 1 : 0,
            },
            DuelistSabre(tier));
        if (champion) u.With(new FlameBladeCrest { Crown = new(0, 1.845f, 0.003f), Height = 0.31f, Lean = 36f },
            new Cape { Cloth = MaterialSlot.Cloth, Trim = MaterialSlot.Gold, Hem = 0.48f, Flare = 1.25f });
        if (veteran) u.With(new Rerebraces { Plate = MaterialSlot.Armor, Trim = MaterialSlot.Gold },
            new SmithGauntlets { Iron = MaterialSlot.Armor, Rim = MaterialSlot.Gold });
    }

    /// <summary>
    /// The duelist's sabre: plain bright steel; a longer gilt-guarded and gilt-edged one; then the sun-sabre burning
    /// along its whole flat.
    /// </summary>
    private static CrescentSabre DuelistSabre(Tier tier) => tier switch
    {
        Tier.Champion => new CrescentSabre { Blade = MaterialSlot.Lava, Length = 1.06f, Bend = 0.27f, Width = 0.064f,
            EdgeOut = true, Aim = new(-1.1f, 1f, 0.35f) },
        Tier.Elite => new CrescentSabre { Blade = MaterialSlot.Bone, Length = 0.88f, Bend = 0.22f, Width = 0.052f,
            Edge = MaterialSlot.Gold, EdgeOut = true, Aim = new(-1.1f, 1f, 0.35f) },
        _ => new CrescentSabre { Blade = MaterialSlot.Bone, EdgeOut = true, Aim = new(-1.1f, 1f, 0.35f),
            Fittings = MaterialSlot.Gunmetal },
    };
}
