using System.Numerics;
using AstralBreach.Art.Units.Profile;
using PixelForge.Palette;
using PixelForge.Sdf;
using PixelForge.Shading;
using static MutedStyles;

/// <summary>
/// Hollow Acolyte: a dead priest built only from existing parts, as proof that parts carry between creatures. The
/// skeleton's skull and face set, shrunk a little to sit inside the wizard's hood, over the skeleton's bones in a
/// closed robe, with a staff whose captive sun burns ghost-blue. Elite adds a tattered stone shroud, gilded dome
/// pauldrons and a closed sun-wheel staff; champion adds a full sweeping torn cloak, tall bone antlers, a brighter
/// palm orb and a three-pronged claw staff.
/// </summary>
public static partial class Designs
{
    private static UnitBuild HollowAcolyte(Tier tier)
    {
        bool elite = tier >= Tier.Elite, champion = tier == Tier.Champion;
        var u = new UnitBuild(Ual, UnitFaction.Ossuary)
            .Standing("Spell_Simple_Idle_Loop", 0.3f)
            .Bone("head", 1.1f, 1.1f)
            .Bones(0.94f, 1f, "spine.001", "spine.002")
            .Bones(1.3f, 1f, "upper_arm.L", "upper_arm.R")
            .Style(MaterialSlot.Bone, new SurfaceStyle(
                PaletteRamp.Create(Rgb.FromHex("#cfc2a2"), RampStyle.Material with { HighlightLift = 0.14f }),
                0.06f, 6f, false))
            .Style(MaterialSlot.Hide, SurfaceStyle.Matte(Rgb.FromHex("#3b3346")))
            .Style(MaterialSlot.Cloth, SurfaceStyle.Satin(Rgb.FromHex("#2c2a36")))
            .Style(MaterialSlot.Stone, SurfaceStyle.Satin(Rgb.FromHex("#4a6a78")))
            .Style(MaterialSlot.Trim, Dulled("#b89242", 0.12f))
            .Style(MaterialSlot.Gunmetal, SurfaceStyle.Satin(Rgb.FromHex("#5a5860")))
            .Glow(Rgb.FromHex("#6ee0ff"))
            .Style(MaterialSlot.Energy, Capped("#6ee0ff"))
            .Backdropped(Rgb.FromHex("#0d1a24"))
            .Scaled(tier.Size());
        TokenStance.Square(u, headOn: true);
        Hands.Curl(u, "hand.R", 52f);
        AttachAcolyteParts(u, elite, champion);
        return u;
    }

    /// <summary>Attaches hood, skull, robe, staff, palm orb and elite/champion upgrades.</summary>
    private static void AttachAcolyteParts(UnitBuild u, bool elite, bool champion)
    {
        Seat skull = Seat.On("head").Resized(new Vector3(0, 1.66f, 0.02f), 0.92f);
        u.With(new Hood(), new SkullHead { Seat = skull },
            Faces.Skull("#6ee0ff", "#e0faff") with { Seat = skull },
            new SkeletonBody { Covered = true }, new Robe { Top = 1.45f },
            new LimbPlate { Bone = "upper_arm.L", Span = new(0.05f, 0.96f), Radii = new(0.062f, 0.056f),
                Plate = MaterialSlot.Cloth, Rim = MaterialSlot.Cloth },
            new LimbPlate { Bone = "upper_arm.R", Span = new(0.05f, 0.96f), Radii = new(0.062f, 0.056f),
                Plate = MaterialSlot.Cloth, Rim = MaterialSlot.Cloth },
            new SunStaff
            {
                Head = champion ? StaffHead.Claw : elite ? StaffHead.Ring : StaffHead.Crescent,
                Shaft = champion ? MaterialSlot.Trim : MaterialSlot.Gunmetal,
                RingSunRadius = 0.082f, ArcRadius = 0.148f, RingRays = 6,
            },
            new PalmOrb
            {
                Radius = champion ? 0.068f : elite ? 0.058f : 0.050f,
                Offset = new Vector3(0f, 0.115f, 0.095f),
                Ring = elite ? MaterialSlot.Trim : null,
            });
        if (elite)
        {
            u.With(new Capelet { Cloth = MaterialSlot.Stone },
                new DomePauldrons { Screen = true, Plate = MaterialSlot.Trim, Size = 1.05f },
                new Cape
                {
                    Cloth = MaterialSlot.Stone, Trim = MaterialSlot.Trim, Collar = false, Torn = true,
                    Hem = champion ? 0.18f : 0.44f, Flare = champion ? 1.82f : 1.42f,
                    BackOffset = champion ? 0.045f : 0f,
                });
        }
        if (champion) u.With(new Antlers { Size = 1.32f });
    }
}
