using System.Numerics;
using AstralBreach.Art.Units.Profile;
using PixelForge.Palette;
using PixelForge.Sdf;
using PixelForge.Shading;
using static Kit;
using static MutedStyles;

/// <summary>
/// Solar Arcanist (Eclipse Order): a white-bearded sun-priest in a deep violet hood and a closed purple robe with bell
/// sleeves, a gold sun clasping his sash, carrying a crescent staff that cradles a captive sun, with a small sun
/// burning in his other palm. Elite adds a high crimson collar, gilded dome pauldrons, a crimson half-cloak and closes
/// staff's crescent into a sun-wheel; champion is crowned with a golden sunburst halo, sweeps a full gold-hemmed cloak
/// and carries the sun-wheel staff in gold.
/// </summary>
public static partial class Designs
{
    private static UnitBuild SolarArcanist(Tier tier)
    {
        bool elite = tier >= Tier.Elite, champion = tier == Tier.Champion;
        var u = new UnitBuild(Ual, UnitFaction.Eclipse)
            .Standing("Spell_Simple_Idle_Loop", 0.3f)
            .Body(["head"], ("M_Main", MaterialSlot.Cloth), ("M_Joints", MaterialSlot.Armor))
            .Paint(MaterialSlot.Skin, [.. Hands.Of("hand.L"), .. Hands.Of("hand.R")])
            .Bone("head", 1.1f, 1.1f)
            .Bones(0.94f, 1f, "spine.001", "spine.002")
            .Bones(1.3f, 1f, "upper_arm.L", "upper_arm.R")
            .Glow(Rgb.FromHex("#ffab3d"))
            .Style(MaterialSlot.Armor, SurfaceStyle.Satin(Rgb.FromHex("#4a2f86")))
            .Style(MaterialSlot.Cloth, SurfaceStyle.Satin(Rgb.FromHex("#4a2f86")))
            .Style(MaterialSlot.Hide, SurfaceStyle.Matte(Rgb.FromHex("#6b3f9e")))
            .Style(MaterialSlot.Stone, new SurfaceStyle(
                PaletteRamp.Create(Rgb.FromHex("#8a2238"), RampStyle.Material with { HighlightLift = 0.12f }),
                0.08f, 8f, false))
            .Style(MaterialSlot.Gunmetal, SurfaceStyle.Satin(Rgb.FromHex("#464258")))
            .Style(MaterialSlot.Trim, Dulled("#f0c050", 0.14f))
            .Style(MaterialSlot.Gold, Dulled("#e0b040", 0.14f))
            .Style(MaterialSlot.Energy, Capped("#ffab3d"))
            .Style(MaterialSlot.Skin, HumanHead.Flesh("#d29a70"))
            .Style(MaterialSlot.Hair, SurfaceStyle.Matte(Rgb.FromHex("#ece6da")))
            .Backdropped(Rgb.FromHex("#231236"))
            .Scaled(tier.Size());
        TokenStance.Square(u, headOn: true);
        AttachWizardParts(u, elite, champion);
        return u;
    }

    /// <summary>Attaches hood, sage head, robe, staff, palm orb and elite/champion upgrades.</summary>
    private static void AttachWizardParts(UnitBuild u, bool elite, bool champion)
    {
        u.With(new Hood(), new SageHead(), Faces.Sage(),
            new Robe { Cloth = MaterialSlot.Armor, Buckle = MaterialSlot.Trim, Top = 1.45f },
            new SunStaff
            {
                Head = elite ? StaffHead.Ring : StaffHead.Crescent,
                Shaft = champion ? MaterialSlot.Gold : MaterialSlot.Gunmetal,
                RingSunRadius = champion ? 0.084f : 0.078f,
                ArcRadius = champion ? 0.158f : 0.148f,
                RingRays = 8,
            },
            new PalmOrb { Radius = champion ? 0.048f : 0.036f });
        if (elite) AttachWizardElite(u, champion);
        if (champion)
        {
            var halo = new Halo
            {
                Frontal = true, Centre = new(0, 1.73f, -0.2f), Radius = 0.20f, Material = MaterialSlot.Gold,
            };
            u.With(halo, new Sunburst
            {
                Around = halo, Material = MaterialSlot.Gold, Rays = 12, Long = 0.16f, Short = 0.095f,
            });
        }
    }

    /// <summary>Attaches elite/champion capelet, high collar, symmetric pauldrons and cloak.</summary>
    private static void AttachWizardElite(UnitBuild u, bool champion)
    {
        u.With(new Capelet { Cloth = MaterialSlot.Stone },
            new HighCollar
            {
                Plate = MaterialSlot.Stone, Trim = MaterialSlot.Trim,
                Height = 1.63f, Flare = 1.28f, Sweep = 135f,
            },
            new Cape
            {
                Cloth = MaterialSlot.Stone, Trim = MaterialSlot.Trim, Collar = false,
                Hem = champion ? 0.18f : 0.46f, Flare = champion ? 1.78f : 1.46f,
                Sweep = champion ? 185f : 160f, BackOffset = champion ? 0.045f : 0f,
                HemHeight = champion ? 0.05f : 0.035f,
            });
        Matrix4x4 chest = Symmetry.ChestFrame(u, 1.46f, 0.02f);
        Symmetry.Pair(u, "spine.003", Dome(MaterialSlot.Trim, 0.112f, 0.076f, seg: 16, lip: 0.022f)
            .Moved(Rot(0, 0, -28f)), At(0.245f, 0f, 0f), chest);
    }
}
