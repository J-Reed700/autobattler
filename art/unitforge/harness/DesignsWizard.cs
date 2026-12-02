using AstralBreach.Art.Units.Profile;
using PixelForge.Palette;
using PixelForge.Sdf;
using PixelForge.Shading;

/// <summary>
/// Solar Arcanist (Eclipse Order): a white-bearded sun-priest in a deep violet hood and a closed purple robe with bell
/// sleeves, a gold sun clasping his sash, carrying a crescent staff that cradles a captive sun, with a small sun burning in
/// his other palm. Elite adds a crimson capelet and gilded pauldrons, and closes the staff's crescent into a sun-wheel; champion
/// is crowned with the sun, a gold halo ringed by a sunburst of rays, and carries the staff in gold.
/// </summary>
public static partial class Designs
{
    private static UnitBuild SolarArcanist(Tier tier)
    {
        var u = new UnitBuild(Ual, UnitFaction.Eclipse)
            .Standing("Spell_Simple_Idle_Loop", 0.3f)
            .Body(["head"], ("M_Main", MaterialSlot.Cloth), ("M_Joints", MaterialSlot.Gunmetal))
            .Paint(MaterialSlot.Skin, [.. Hands.Of("hand.L"), .. Hands.Of("hand.R")])
            .Bone("head", 1.1f, 1.1f)
            .Bones(0.94f, 1f, "spine.001", "spine.002")
            .Bones(1.3f, 1f, "upper_arm.L", "upper_arm.R")
            .Glow(Rgb.FromHex("#ffab3d"))
            .Style(MaterialSlot.Armor, SurfaceStyle.Satin(Rgb.FromHex("#4a2f86")))
            .Style(MaterialSlot.Cloth, SurfaceStyle.Satin(Rgb.FromHex("#4a2f86")))
            .Style(MaterialSlot.Hide, SurfaceStyle.Matte(Rgb.FromHex("#6b3f9e")))
            .Style(MaterialSlot.Stone, SurfaceStyle.Satin(Rgb.FromHex("#8a2238")))
            .Style(MaterialSlot.Skin, new SurfaceStyle(PaletteRamp.Create(Rgb.FromHex("#d29a70"), RampStyle.Material), 0.15f, 10f, false))
            .Style(MaterialSlot.Hair, SurfaceStyle.Matte(Rgb.FromHex("#ece6da")))
            .Backdropped(Rgb.FromHex("#231236"))
            .Scaled(tier.Size());
        TokenStance.Square(u, headOn: true);
        u.With(new Hood(), new SageHead(), Faces.Sage(), new Robe { Cloth = MaterialSlot.Armor, Buckle = MaterialSlot.Trim }, new SunStaff { Head = tier >= Tier.Elite ? StaffHead.Ring : StaffHead.Crescent, Shaft = tier == Tier.Champion ? MaterialSlot.Gold : MaterialSlot.Gunmetal }, new PalmOrb());
        if (tier >= Tier.Elite) u.With(new Capelet { Cloth = MaterialSlot.Stone }, new LamedPauldrons());
        if (tier == Tier.Champion)
        {
            var halo = new Halo { Frontal = true, Centre = new(0, 1.73f, -0.2f), Radius = 0.19f };
            u.With(halo, new Sunburst { Around = halo });
        }
        return u;
    }
}
