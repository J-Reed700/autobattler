using System.Numerics;
using AstralBreach.Art.Units.Profile;
using PixelForge.Palette;
using PixelForge.Sdf;
using PixelForge.Shading;
using static Kit;
using static MutedStyles;

/// <summary>
/// Helios Star-Lance: a four-legged bronze artillery walker on <see cref="SpiderRig"/> with an iron boiler
/// chassis venting three glowing lava heat slots, carrying a long stepped bronze telescope cannon aimed
/// left toward the enemy with a flared glowing sun-lens muzzle inside a nested gyroscopic brass sight cage.
/// Elite adds armored iron knee shields, curved boiler hull plates, a wider three-ring gyro cage, and
/// heavier barrel collars; champion adds blazing lava cooling coils around the barrel and a crowning Forge
/// solar crest atop the sight cage.
/// </summary>
public static partial class Designs
{
    private static UnitBuild StarCannon(Tier tier)
    {
        bool elite = tier >= Tier.Elite, king = tier == Tier.Champion;
        float front = Faceted.Viewer;
        var legs = new LegPlan([front + 58f, front - 48f, front + 132f, front - 128f],
            Hip: V(0.24f, 0.72f), Knee: V(0.50f, 0.78f), Ankle: V(0.60f, 0.1f), Toe: V(0.64f, 0f));
        var u = StarCannonStyles(new UnitBuild(new SpiderRig(legs, 0.50f, 1.06f), UnitFaction.Forge)
            .Standing("Idle", 0f))
            .Scaled(1.12f * tier.Size());
        Vector3 aim = Vector3.Normalize(-ScreenPlane.Across(u) + (ScreenPlane.Toward(u) * 0.34f)
            + (Vector3.UnitY * 0.25f));
        u.With(
            new BoilerChassis
            {
                From = 0.48f, To = 1.04f, Radius = elite ? 0.295f : 0.265f,
                ArmorPlates = elite ? MaterialSlot.Armor : null,
            },
            new StiltLegs
            {
                Thigh = elite ? 0.064f : 0.052f, Greave = elite ? 0.106f : 0.086f, Joint = 0.07f,
                Rod = MaterialSlot.Gunmetal, Plate = MaterialSlot.Armor,
                KneePlate = elite ? MaterialSlot.Plate : null,
            },
            new TelescopeCannon
            {
                Pivot = new Vector3(0f, 1.30f, 0f),
                Aim = aim,
                Length = elite ? 1.12f : 1.04f,
                CageRadius = elite ? 0.33f : 0.28f,
                Heavy = elite,
                CoolingCoils = king ? MaterialSlot.Lava : null,
                SolarCrest = king ? MaterialSlot.Trim : null,
            });
        return u;
    }

    private static UnitBuild StarCannonStyles(UnitBuild u) => u
        .Style(MaterialSlot.Armor, Dulled("#8a5a3c", 0.06f))
        .Style(MaterialSlot.Plate, Dulled("#6a6460", 0.05f))
        .Style(MaterialSlot.Trim, Dulled("#f0b440", 0.03f))
        .Style(MaterialSlot.Gunmetal, Dulled("#3e3a3a", 0.05f))
        .Style(MaterialSlot.Lava, Ember("#ff7a1a"))
        .Style(MaterialSlot.Energy, Ember("#ff8a2a"))
        .Style(MaterialSlot.Crystal, new SurfaceStyle(PaletteRamp.Create(Rgb.FromHex("#ff9630"),
            new RampStyle(Steps: 5, ShadowDrop: 0.18f, HighlightLift: 0.12f, HueShiftDegrees: 14f,
                ChromaScale: 1.25f)), 0f, 1f, true))
        .Glow(Rgb.FromHex("#ff8a2a"))
        .Backdropped(Rgb.FromHex("#2a140c"));
}
