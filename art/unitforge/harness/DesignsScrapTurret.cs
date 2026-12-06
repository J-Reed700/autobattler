using System.Numerics;
using AstralBreach.Art.Units.Profile;
using PixelForge.Palette;
using PixelForge.Sdf;
using PixelForge.Shading;
using static Kit;

/// <summary>
/// Automated Scrap Turret (`enemy_scrap_turret`): a stationary Forge/Scrapyard ground turret on StructureRig. Three
/// squat rusted tripod legs stand firmly planted on the ground supporting a scavenged four-barrel rotary gun aimed
/// left behind an angled yellow-and-black hazard-striped sheet-metal blast shield, topped by a spotlight optic eye
/// and salvaged siren horn. Elite welds extra scrap armour plates onto the shield wings and tripod legs, thickens
/// the blast shield and rings the tripod with ground sandbags; Champion raises a tall siren-and-beacon finial mast.
/// </summary>
public static partial class Designs
{
    private static UnitBuild ScrapTurret(Tier tier)
    {
        bool elite = tier >= Tier.Elite, champion = tier == Tier.Champion;
        var u = new UnitBuild(new StructureRig(0.40f, 0.86f, 1.44f, 0.5f), UnitFaction.Forge)
            .Style(MaterialSlot.Armor, TwoTone.Of("#8a5a3c", 0.24f, 0.05f))
            .Style(MaterialSlot.Plate, TwoTone.Of("#6e6864", 0.16f, 0.04f))
            .Style(MaterialSlot.Trim, SurfaceStyle.Metal(Rgb.FromHex("#f0b440")))
            .Style(MaterialSlot.Gunmetal, TwoTone.Of("#464246", 0.12f, 0.04f))
            .Style(MaterialSlot.Stone, TwoTone.Of("#7a6852", 0.08f, 0.05f))
            .Style(MaterialSlot.Abyss, SurfaceStyle.Matte(Rgb.FromHex("#0c0a14")))
            .Style(MaterialSlot.Energy, Ember("#ff8a2a"))
            .Style(MaterialSlot.Lava, Ember("#ff7a1a"))
            .Glow(Rgb.FromHex("#ff8a2a"))
            .Backdropped(Rgb.FromHex("#2a140c"))
            .Scaled(0.75f * tier.Size());

        var turret = new RotaryTurret
        {
            Aim = Vector3.Normalize(new(-0.58f, 0f, 0.81f)),
            Armoured = elite,
            SirenMast = champion,
        };
        (Vector3 opticAt, Vector3 opticNormal) = turret.OpticFace();
        u.With(
            new TripodBase { LegArmour = elite, Sandbags = elite },
            turret,
            Faces.TurretOptic(opticAt, opticNormal) with { Seat = Seat.On("crown") });
        return u;
    }
}
