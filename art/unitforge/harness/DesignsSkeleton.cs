using AstralBreach.Art.Units.Profile;
using PixelForge.Palette;
using PixelForge.Sdf;
using PixelForge.Shading;

/// <summary>
/// Marrow Ravager: a dead raider's skeleton with blight spores glowing in the ribcage and green embers in the sockets.
/// Elite adds a horned iron helm and a round wooden shield; champion adds a gold crown, a torn moss-black cape with no trim and a gilded sword.
/// </summary>
public static partial class Designs
{
    private static UnitBuild MarrowRavager(Tier tier)
    {
        bool king = tier == Tier.Champion;
        var u = new UnitBuild(Ual, UnitFaction.Ossuary)
            .Standing("Sword_Idle", 0.3f)
            .Bone("head", 1.14f, 1.14f)
            .Bone("neck", 1f, 1.3f)
            .Tilt("neck", -16f)
            .Style(MaterialSlot.Bone, new SurfaceStyle(PaletteRamp.Create(Rgb.FromHex("#d8ccae"), RampStyle.Material), 0.3f, 14f, false))
            .Style(MaterialSlot.Hide, SurfaceStyle.Satin(Rgb.FromHex("#5a3a2a")))
            .Style(MaterialSlot.Cloth, SurfaceStyle.Satin(Rgb.FromHex("#2f4a2c")))
            .Style(MaterialSlot.Gunmetal, SurfaceStyle.Metal(Rgb.FromHex("#8c8a88")))
            .Style(MaterialSlot.Armor, SurfaceStyle.Metal(Rgb.FromHex("#6e6a66")))
            .Style(MaterialSlot.Plate, SurfaceStyle.Satin(Rgb.FromHex("#8e949c")))
            .Style(MaterialSlot.Wood, SurfaceStyle.Matte(Rgb.FromHex("#7a5232")))
            .Style(MaterialSlot.Gold, SurfaceStyle.Metal(Rgb.FromHex("#d9a441")))
            .Glow(Rgb.FromHex("#8cff6a"))
            .Style(MaterialSlot.Crystal, new SurfaceStyle(PaletteRamp.Create(Rgb.FromHex("#3fbf3a"), new RampStyle(6, 0.4f, 0.02f, 10f, 1f)), 0f, 1f, true))
            .Backdropped(Rgb.FromHex("#0e2226"))
            .Scaled(tier.Size());
        TokenStance.Square(u, knees: 12f);
        Hands.Curl(u, "hand.L", 75f);
        u.With(new SkullHead(), Faces.Skull(), new SkeletonBody { Spores = MaterialSlot.Crystal },
            new Sword { Size = king ? 1.12f : 1f, Fittings = king ? MaterialSlot.Gold : MaterialSlot.Gunmetal, Fuller = king ? MaterialSlot.Energy : null });
        if (tier >= Tier.Elite) u.With(new HornedHelm { Metal = MaterialSlot.Plate }, new RoundShield());
        if (king)
        {
            u.With(new Cape { Collar = false, Hem = 0.56f, Torn = true, Flare = 1.35f },
                new Crown { Centre = HornedHelm.Brim, Radius = 0.108f, Plan = HornedHelm.Plan, Tall = 0.095f });
        }
        return u;
    }
}
