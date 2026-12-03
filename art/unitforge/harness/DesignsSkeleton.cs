using System.Numerics;
using AstralBreach.Art.Units.Profile;
using PixelForge.Palette;
using PixelForge.Sdf;
using PixelForge.Shading;
using static MutedStyles;

/// <summary>
/// Marrow Ravager: a dead raider's skeleton with blight spores glowing in the ribcage and green embers in the sockets.
/// Elite adds a horned iron helm, a heavier blade and a raised wooden shield; champion adds a gold crown, a torn
/// moss-black cape, a gilded shield rim and a great gilded raider sword.
/// </summary>
public static partial class Designs
{
    private static UnitBuild MarrowRavager(Tier tier)
    {
        bool elite = tier >= Tier.Elite, king = tier == Tier.Champion;
        var u = new UnitBuild(Ual, UnitFaction.Ossuary)
            .Standing("Sword_Idle", 0.3f)
            .Bone("head", 1.14f, 1.14f)
            .Bone("neck", 1f, 1.3f)
            .Tilt("neck", -16f)
            .Style(MaterialSlot.Bone, new SurfaceStyle(
                PaletteRamp.Create(Rgb.FromHex("#c6b896"), new RampStyle(5, 0.22f, 0.08f, 4f, 1f)),
                0.04f, 6f, false))
            .Style(MaterialSlot.Abyss, SurfaceStyle.Matte(Rgb.FromHex("#1a1c22")))
            .Style(MaterialSlot.Hide, SurfaceStyle.Satin(Rgb.FromHex("#5a3a2a")))
            .Style(MaterialSlot.Cloth, SurfaceStyle.Satin(Rgb.FromHex("#2f4a2c")))
            .Style(MaterialSlot.Gunmetal, SurfaceStyle.Satin(Rgb.FromHex("#7c7a78")))
            .Style(MaterialSlot.Armor, SurfaceStyle.Satin(Rgb.FromHex("#6e6a66")))
            .Style(MaterialSlot.Plate, SurfaceStyle.Satin(Rgb.FromHex("#9ea4ac")))
            .Style(MaterialSlot.Wood, SurfaceStyle.Matte(Rgb.FromHex("#7a5232")))
            .Style(MaterialSlot.Gold, Dulled("#d9a441", 0.14f))
            .Glow(Rgb.FromHex("#8cff6a"))
            .Style(MaterialSlot.Crystal, new SurfaceStyle(
                PaletteRamp.Create(Rgb.FromHex("#3fbf3a"), new RampStyle(6, 0.4f, 0.02f, 10f, 1f)), 0f, 1f, true))
            .Backdropped(Rgb.FromHex("#0e2226"))
            .Scaled(tier.Size());
        TokenStance.Square(u, knees: 12f);
        if (elite)
        {
            Posing.Mirror(u, ".R", "spine.003", "shoulder");
            Reach.Aim(u, "upper_arm.L", "shoulder.L", new Vector3(0.45f, -0.84f, 0.24f));
            Reach.Aim(u, "forearm.L", "upper_arm.L", new Vector3(0.24f, 0.12f, 0.96f));
        }
        Hands.Curl(u, "hand.L", 75f);
        AttachSkeletonKit(u, elite, king);
        return u;
    }

    /// <summary>Attaches skull, bones, sword and elite/champion helm, shield, cape and crown.</summary>
    private static void AttachSkeletonKit(UnitBuild u, bool elite, bool king)
    {
        u.With(new SkullHead(), Faces.Skull(), new SkeletonBody { Spores = MaterialSlot.Crystal },
            new Sword
            {
                Size = king ? 1.22f : elite ? 1.10f : 1f,
                Blade = MaterialSlot.Plate,
                Fittings = king ? MaterialSlot.Gold : MaterialSlot.Gunmetal,
            });
        if (elite)
        {
            u.With(new HornedHelm
                {
                    Metal = MaterialSlot.Plate,
                    Band = king ? MaterialSlot.Gold : MaterialSlot.Gunmetal,
                },
                new RoundShield
                {
                    Radius = king ? 0.26f : 0.23f,
                    Aim = new Vector3(0.84f, 0.08f, 0.54f),
                    Metal = king ? MaterialSlot.Gold : MaterialSlot.Plate,
                });
        }
        if (king)
        {
            u.With(new Cape { Collar = false, Hem = 0.50f, Torn = true, Flare = 1.45f },
                new Crown { Centre = HornedHelm.Brim, Radius = 0.112f, Plan = HornedHelm.Plan, Tall = 0.10f });
        }
    }
}
