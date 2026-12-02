using System.Numerics;
using AstralBreach.Art.Units.Profile;
using PixelForge.Palette;
using PixelForge.Sdf;
using PixelForge.Shading;
using static MutedStyles;

/// <summary>
/// Nyx-Sol, The Twin Eclipse (Eclipse legendary): a tall oracle split vertically between solar gold-ivory and umbral
/// deep-violet, wearing a split Janus mask with glowing eyes, a split robe from collarbones to ankles, and gilt sigil
/// bracers on forearms raised in a V channeling solar and umbral palm orbs toward overlapping sun and black-moon discs
/// supported behind the head. Elite adds proud split armoured robe and hip panels, symmetrical solar-and-umbral dome
/// pauldrons, a high collar, and larger solar-rayed twin discs; champion adds a wide flowing starfield night-cloak
/// draped behind the shoulders and a gilt diadem emblem under the twin discs.
/// </summary>
public static partial class Designs
{
    private static UnitBuild AstralOracle(Tier tier)
    {
        bool elite = tier >= Tier.Elite;
        var u = new UnitBuild(Ual, UnitFaction.Eclipse)
            .Standing("Idle_Loop", 0.3f)
            .Body(["head"], ("M_Main", MaterialSlot.Cloth), ("M_Joints", MaterialSlot.Gunmetal))
            .Paint(MaterialSlot.Abyss, "neck")
            .Paint(MaterialSlot.Plate, [.. Hands.Of("hand.R")])
            .Paint(MaterialSlot.Armor, [.. Hands.Of("hand.L")])
            .Bones(0.88f, 1f, "spine.001", "spine.002")
            .Bones(elite ? 1.06f : 0.94f, 1f, "upper_arm.L", "upper_arm.R", "forearm.L", "forearm.R")
            .Bones(1.1f, 1.1f, [.. Hands.Of("hand.L"), .. Hands.Of("hand.R")])
            .Scaled(tier.Size());
        StyleOracle(u);
        ChestSquare.Level(u);
        TokenStance.Square(u, headOn: true);
        OraclePose(u);
        AttachOracleParts(u, tier);
        return u;
    }

    private static void StyleOracle(UnitBuild u) => u
        .Glow(Rgb.FromHex("#d47aff"))
        .Style(MaterialSlot.Armor, SurfaceStyle.Satin(Rgb.FromHex("#5e4a8e")))
        .Style(MaterialSlot.Plate, SurfaceStyle.Satin(Rgb.FromHex("#e8d8b0")))
        .Style(MaterialSlot.Gold, SurfaceStyle.Metal(Rgb.FromHex("#e0b040")))
        .Style(MaterialSlot.Trim, SurfaceStyle.Metal(Rgb.FromHex("#f0c050")))
        .Style(MaterialSlot.Cloth, SurfaceStyle.Matte(Rgb.FromHex("#3a1e5a")))
        .Style(MaterialSlot.Gunmetal, SurfaceStyle.Metal(Rgb.FromHex("#3c3450")))
        .Style(MaterialSlot.Energy, Kit.Ember("#d47aff"))
        .Style(MaterialSlot.Lava, Kit.Ember("#ff7a1a"))
        .Style(MaterialSlot.Abyss, SurfaceStyle.Matte(Rgb.FromHex("#0c0a14")))
        .Style(MaterialSlot.Plinth, Capped("#0c0a14"))
        .Backdropped(Rgb.FromHex("#231236"));

    private static void AttachOracleParts(UnitBuild u, Tier tier)
    {
        bool elite = tier >= Tier.Elite, champion = tier == Tier.Champion;
        u.With(new JanusMask { Diadem = champion },
            Faces.MaskVisor(JanusMask.EyeLine, "#d47aff", "#f5e6ff"),
            new TwinDiscs { Radius = elite ? 0.145f : 0.125f, Offset = elite ? 0.11f : 0.095f,
                SolarRays = elite, Cradle = MaterialSlot.Trim },
            new SplitRobe { Armoured = elite },
            new GiltCuffs(),
            new PalmOrb { Hand = "hand.R", Material = MaterialSlot.Lava, Radius = 0.038f },
            new PalmOrb { Hand = "hand.L", Material = MaterialSlot.Energy, Radius = 0.038f });
        if (elite) u.With(new HighCollar { Plate = MaterialSlot.Trim, Trim = MaterialSlot.Plate,
                Height = 1.56f, Flare = 1.12f, Sweep = 135f },
            new DomePauldrons { Screen = true, Plate = MaterialSlot.Armor,
                RightPlate = MaterialSlot.Plate, Size = 1.12f });
        if (champion)
        {
            u.With(new Cape { Cloth = MaterialSlot.Cloth, Trim = MaterialSlot.Trim, Hem = 0.16f, Flare = 2.6f,
                Sweep = 220f, BackOffset = 0.04f, HemHeight = 0.06f, Collar = false });
            foreach (float side in new[] { 1f, -1f })
            {
                Vector3 at = new(side * 0.34f, 0.72f, -0.08f);
                Matrix4x4 star = ViewerFrame.On(u, "hips", at, 0f);
                u.Rigid("hips", Stars.FourPoint(MaterialSlot.Energy, 0.052f, 0.016f, 0.42f), star);
            }
        }
    }

    /// <summary>
    /// Raises both arms symmetrically in a high V reaching toward the twin solar and lunar discs above the head.
    /// </summary>
    private static void OraclePose(UnitBuild u)
    {
        Vector3 chest = (Limbs.Head(u, "upper_arm.L") + Limbs.Head(u, "upper_arm.R")) / 2f;
        foreach (float side in new[] { 1f, -1f })
        {
            string arm = side > 0f ? ".L" : ".R";
            Vector3 shoulder = Limbs.Head(u, "upper_arm" + arm);
            float rise = ScreenPlane.Lift(u, shoulder - chest) + 0.34f;
            Limbs.Reach(u, arm, shoulder + ScreenPlane.Mirrored(u, side, 0.34f, rise) + (ScreenPlane.Toward(u) * 0.14f),
                ScreenPlane.Mirrored(u, side, 0.28f, -1f));
            Hands.Curl(u, "hand" + arm, 65f);
        }
    }
}
