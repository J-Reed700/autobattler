using System.Numerics;
using AstralBreach.Art.Units.Profile;
using PixelForge.Palette;
using PixelForge.Sdf;
using PixelForge.Shading;

/// <summary>
/// Vesper, Aphelion Archon (Eclipse legendary): a tall masked archon under a twin-crescent horned headdress with
/// glowing violet eyes in a dark slit, a high gold fan collar, a violet robe with a solar point at the throat, and a
/// wide night-purple wing-cloak spread between both bent arms with glowing four-point star emblems. Elite adds a
/// deep armoured bodice with gold girdle, symmetrical ivory plate pauldrons, gilt cuffs, a fuller wing-cloak, and
/// thicker crescent horns with a brow crest; champion adds the Eclipse black-disc corona behind the headdress and
/// trims the night cloak's curved hem in gold.
/// </summary>
public static partial class Designs
{
    private static UnitBuild AphelionArchon(Tier tier)
    {
        bool elite = tier >= Tier.Elite;
        var u = new UnitBuild(Ual, UnitFaction.Eclipse)
            .Standing("Idle_Loop", 0.3f)
            .Body(["head"], ("M_Main", MaterialSlot.Armor), ("M_Joints", MaterialSlot.Gunmetal))
            .Paint(MaterialSlot.Abyss, "neck")
            .Paint(MaterialSlot.Armor, [.. Hands.Of("hand.L"), .. Hands.Of("hand.R")])
            .Bones(0.9f, 1f, "spine.001", "spine.002")
            .Bones(elite ? 1.06f : 0.94f, 1f, "upper_arm.L", "upper_arm.R", "forearm.L", "forearm.R")
            .Bones(1.05f, 1.05f, [.. Hands.Of("hand.L"), .. Hands.Of("hand.R")])
            .Scaled(tier.Size());
        StyleArchon(u);
        ChestSquare.Level(u);
        TokenStance.Square(u, headOn: true);
        ArchonPose(u);
        AttachArchonParts(u, tier);
        return u;
    }

    private static void StyleArchon(UnitBuild u) => u
        .Glow(Rgb.FromHex("#d47aff"))
        .Style(MaterialSlot.Armor, SurfaceStyle.Satin(Rgb.FromHex("#5e4a8e")))
        .Style(MaterialSlot.Plate, SurfaceStyle.Satin(Rgb.FromHex("#e8d8b0")))
        .Style(MaterialSlot.Bone, SurfaceStyle.Satin(Rgb.FromHex("#dcd8e6")))
        .Style(MaterialSlot.Crystal, SurfaceStyle.Satin(Rgb.FromHex("#a87ce8")))
        .Style(MaterialSlot.Trim, SurfaceStyle.Metal(Rgb.FromHex("#f0c050")))
        .Style(MaterialSlot.Cloth, SurfaceStyle.Matte(Rgb.FromHex("#3a1e5a")))
        .Style(MaterialSlot.Gunmetal, SurfaceStyle.Metal(Rgb.FromHex("#3c3450")))
        .Style(MaterialSlot.Energy, Kit.Ember("#d47aff"))
        .Style(MaterialSlot.Lava, Kit.Ember("#ff7a1a"))
        .Style(MaterialSlot.Abyss, SurfaceStyle.Matte(Rgb.FromHex("#0c0a14")))
        .Backdropped(Rgb.FromHex("#231236"));

    private static void AttachArchonParts(UnitBuild u, Tier tier)
    {
        bool elite = tier >= Tier.Elite, champion = tier == Tier.Champion;
        u.With(new CrescentHeaddress { Thickness = elite ? 1.3f : 1f, HornReach = elite ? 0.92f : 0.86f,
            BrowCrest = elite },
            Faces.MaskVisor(CrescentHeaddress.EyeLine, "#d47aff", "#f5e6ff", MaterialSlot.Bone),
            new HighCollar { Plate = MaterialSlot.Trim, Trim = elite ? MaterialSlot.Plate : null,
                Height = elite ? 1.58f : 1.55f, Flare = elite ? 1.14f : 1.02f, Sweep = elite ? 140f : 130f },
            new Robe { Cloth = MaterialSlot.Armor, Trim = MaterialSlot.Trim, Sash = elite ? null : MaterialSlot.Cloth,
                Buckle = elite ? null : MaterialSlot.Trim, Sleeves = Sides.None, Top = 1.45f },
            new NightCloak { Hem = champion ? 0.16f : elite ? 0.2f : 0.34f, Spread = elite ? 0.04f : -0.02f,
                WingLift = elite ? 0.8f : 0.65f, Star = MaterialSlot.Energy,
                Trim = champion ? MaterialSlot.Trim : MaterialSlot.Armor });
        Matrix4x4 throat = ViewerFrame.On(u, "spine.003", new(0, 1.41f, 0.155f), 0f);
        u.Rigid("spine.003", Stars.FourPoint(MaterialSlot.Lava, 0.048f, 0.015f, 0.48f), throat);
        if (elite) u.With(new Bodice { Plate = MaterialSlot.Cloth, Trim = MaterialSlot.Trim },
            new DomePauldrons { Screen = true, Plate = MaterialSlot.Plate, Size = 1.08f }, new GiltCuffs());
        if (champion) u.With(new LunarCorona { Centre = new(0, 1.98f, -0.26f), Radius = 0.28f, Long = 0.12f,
            Short = 0.085f, Disc = MaterialSlot.Abyss, Ring = MaterialSlot.Trim, RayA = MaterialSlot.Trim,
            RayB = MaterialSlot.Crystal, Rays = 8 });
    }

    /// <summary>
    /// Spreads both arms symmetrically with a natural bend at the elbows to hold out the night cloak.
    /// </summary>
    private static void ArchonPose(UnitBuild u)
    {
        Vector3 chest = (Limbs.Head(u, "upper_arm.L") + Limbs.Head(u, "upper_arm.R")) / 2f;
        foreach (float side in new[] { 1f, -1f })
        {
            string arm = side > 0f ? ".L" : ".R";
            Vector3 shoulder = Limbs.Head(u, "upper_arm" + arm);
            float rise = ScreenPlane.Lift(u, shoulder - chest) - 0.12f;
            Limbs.Reach(u, arm, shoulder + ScreenPlane.Mirrored(u, side, 0.42f, rise) + (ScreenPlane.Toward(u) * 0.15f),
                ScreenPlane.Mirrored(u, side, 0.25f, -1f));
            Hands.Curl(u, "hand" + arm, 75f);
        }
    }
}
