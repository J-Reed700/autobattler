using System.Numerics;
using AstralBreach.Art.Units.Profile;
using PixelForge.Palette;
using PixelForge.Sdf;
using PixelForge.Shading;

/// <summary>
/// Hollow Acolyte: a dead priest built only from existing parts, as proof that parts carry between creatures. The skeleton's
/// skull and face set, shrunk a little to sit inside the wizard's hood, over the skeleton's bones in the wizard's robe, with
/// a staff whose captive sun burns ghost-blue. Elite reuses the wizard's escalations in tarnished gold. The champion keeps the rig but is crowned with its own bone antlers in place of the sun halo and carries a three-pronged claw staff.
/// </summary>
public static partial class Designs
{
    private static UnitBuild HollowAcolyte(Tier tier)
    {
        var u = new UnitBuild(Ual, UnitFaction.Ossuary)
            .Standing("Spell_Simple_Idle_Loop", 0.3f)
            .Bone("head", 1.1f, 1.1f)
            .Bones(0.94f, 1f, "spine.001", "spine.002")
            .Bones(1.3f, 1f, "upper_arm.L", "upper_arm.R")
            .Style(MaterialSlot.Bone, new SurfaceStyle(PaletteRamp.Create(Rgb.FromHex("#d8ccae"), RampStyle.Material), 0.3f, 14f, false))
            .Style(MaterialSlot.Hide, SurfaceStyle.Matte(Rgb.FromHex("#3b3346")))
            .Style(MaterialSlot.Cloth, SurfaceStyle.Satin(Rgb.FromHex("#2c2a36")))
            .Style(MaterialSlot.Stone, SurfaceStyle.Satin(Rgb.FromHex("#4a6a78")))
            .Style(MaterialSlot.Trim, SurfaceStyle.Metal(Rgb.FromHex("#a8843a")))
            .Style(MaterialSlot.Gunmetal, SurfaceStyle.Metal(Rgb.FromHex("#5a5860")))
            .Glow(Rgb.FromHex("#6ee0ff"))
            .Backdropped(Rgb.FromHex("#0d1a24"))
            .Scaled(tier.Size());
        TokenStance.Square(u, headOn: true);
        Seat skull = Seat.On("head").Resized(new Vector3(0, 1.66f, 0.02f), 0.92f);
        u.With(new Hood(), new SkullHead { Seat = skull }, Faces.Skull("#6ee0ff", "#e0faff") with { Seat = skull },
            new SkeletonBody(), new Robe(), new SunStaff { Head = tier == Tier.Champion ? StaffHead.Claw : tier >= Tier.Elite ? StaffHead.Ring : StaffHead.Crescent, Shaft = tier == Tier.Champion ? MaterialSlot.Trim : MaterialSlot.Gunmetal }, new PalmOrb());
        if (tier >= Tier.Elite) u.With(new Capelet { Cloth = MaterialSlot.Stone }, new LamedPauldrons { Seat = Seat.On("shoulder.L") });
        if (tier == Tier.Champion) u.With(new Antlers());
        return u;
    }
}
