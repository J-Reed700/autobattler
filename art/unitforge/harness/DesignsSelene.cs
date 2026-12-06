using System.Numerics;
using AstralBreach.Art.Units.Profile;
using PixelForge.Palette;
using PixelForge.Sdf;
using PixelForge.Shading;

/// <summary>
/// Selene, The Eclipse Weaver (Eclipse commander): a tall, slender channeler in a deep-purple robe under a stiff ivory
/// fan collar, wearing a hooded lunar ivory mask with solar-gold eyes in a dark slit and a wide gilt crescent tiara,
/// raising a grounded crescent staff cradling a burning solar disc in her right hand while her left palm cradles an
/// umbral violet orb, and a split two-panel cape hemmed in gold and violet flares behind her. Elite adds a violet
/// armoured bodice, symmetrical domed plate pauldrons, a gold-rimmed plated collar, a wider flared split cape, and gilt
/// bands on the staff; champion adds the Eclipse black-disc corona ringed in gold and violet rays behind her head and
/// upgrades the staff to gold with a ringed solar head.
/// </summary>
public static partial class Designs
{
    private static UnitBuild Selene(Tier tier)
    {
        bool elite = tier >= Tier.Elite;
        var u = new UnitBuild(Ual, UnitFaction.Eclipse)
            .Standing("Sword_Idle", 0.3f)
            .Body(["head"], ("M_Main", MaterialSlot.Cloth), ("M_Joints", MaterialSlot.Gunmetal))
            .Paint(MaterialSlot.Cloth, "neck")
            .Paint(MaterialSlot.Skin, [.. Hands.Of("hand.L"), .. Hands.Of("hand.R")])
            .Bones(0.88f, 1f, "spine.001", "spine.002")
            .Bones(elite ? 1.06f : 0.92f, 1f, "upper_arm.L", "upper_arm.R", "forearm.L", "forearm.R")
            .Bones(1.05f, 1.05f, [.. Hands.Of("hand.L"), .. Hands.Of("hand.R")])
            .Scaled(tier.Size());
        StyleSelene(u);
        AlignChest(u);
        Reach.Aim(u, "neck", "spine.003", Vector3.UnitY);
        TokenStance.Square(u, headOn: true);
        SelenePose(u);
        AttachSeleneParts(u, tier);
        return u;
    }

    private static void StyleSelene(UnitBuild u) => u
        .Glow(Rgb.FromHex("#d47aff"))
        .Style(MaterialSlot.Armor, SurfaceStyle.Satin(Rgb.FromHex("#5e4a8e")))
        .Style(MaterialSlot.Crystal, SurfaceStyle.Satin(Rgb.FromHex("#a87ce8")))
        .Style(MaterialSlot.Plate, SurfaceStyle.Satin(Rgb.FromHex("#e8d8b0")))
        .Style(MaterialSlot.Trim, SurfaceStyle.Metal(Rgb.FromHex("#f0c050")))
        .Style(MaterialSlot.Cloth, SurfaceStyle.Matte(Rgb.FromHex("#3a1e5a")))
        .Style(MaterialSlot.Gunmetal, SurfaceStyle.Metal(Rgb.FromHex("#3c3450")))
        .Style(MaterialSlot.Energy, Kit.Ember("#d47aff"))
        .Style(MaterialSlot.Lava, Kit.Ember("#ff7a1a"))
        .Style(MaterialSlot.Abyss, SurfaceStyle.Matte(Rgb.FromHex("#0c0a14")))
        .Style(MaterialSlot.Skin, HumanHead.Flesh("#e3ab86"))
        .Backdropped(Rgb.FromHex("#231236"));

    private static void AttachSeleneParts(UnitBuild u, Tier tier)
    {
        bool elite = tier >= Tier.Elite, champion = tier == Tier.Champion;
        Vector3 maskShift = tier == Tier.Standard ? new(-0.008f, 0f, 0f) : Vector3.Zero;
        u.With(new LunarMask { Mask = MaterialSlot.Plate, Veil = MaterialSlot.Cloth, Brow = MaterialSlot.Trim,
                MaskOffset = maskShift },
            Faces.MaskVisor(LunarMask.EyeLine + maskShift, "#ffaa3a", "#fff6d6", MaterialSlot.Plate),
            new CrescentTiara { Centre = new(0, 1.915f, 0.045f), Radius = 0.105f, Span = 140f,
                Band = null, Bead = false, TubeScale = 0.65f },
            new HighCollar { Plate = MaterialSlot.Plate, Trim = elite ? MaterialSlot.Trim : null,
                Height = elite ? 1.59f : 1.56f, Flare = elite ? 1.15f : 1.02f, Sweep = elite ? 145f : 135f },
            new Robe { Cloth = MaterialSlot.Cloth, Trim = MaterialSlot.Trim, Sash = elite ? null : MaterialSlot.Armor,
                Buckle = elite ? null : MaterialSlot.Trim, Top = 1.45f, Sleeves = Sides.None },
            new GiltCuffs(),
            new Cape { Cloth = MaterialSlot.Cloth, Trim = MaterialSlot.Trim, Hem = champion ? 0.14f : 0.18f,
                Flare = champion ? 3.25f : elite ? 2.85f : 2.45f, BackOffset = 0.05f, HemHeight = 0.085f,
                Panels = 2, Sweep = 240f, PanelCloths = [MaterialSlot.Armor, MaterialSlot.Cloth],
                PanelHems = [MaterialSlot.Trim, MaterialSlot.Crystal], Collar = false },
            SeleneStaff(u, tier),
            new PalmOrb { Hand = "hand.L", Material = MaterialSlot.Energy, Radius = 0.042f });
        if (elite) u.With(new Bodice { Plate = MaterialSlot.Armor, Trim = MaterialSlot.Trim },
            new DomePauldrons { Screen = true, Plate = MaterialSlot.Armor, Size = 1.12f });
        if (champion) u.With(new LunarCorona { Centre = new(0, 1.93f, -0.25f), Radius = 0.24f, Long = 0.13f, Short = 0.095f,
            Disc = MaterialSlot.Abyss, Ring = MaterialSlot.Trim, RayA = MaterialSlot.Trim,
            RayB = MaterialSlot.Crystal, Rays = 8 });
    }

    /// <summary>
    /// Raises the right arm to present the grounded crescent staff while the left palm turns up to cradle an umbral
    /// orb.
    /// </summary>
    private static void SelenePose(UnitBuild u)
    {
        Posing.Mirror(u, ".R", "spine.003", "shoulder");
        Vector3 right = Limbs.Head(u, "upper_arm.R"), left = Limbs.Head(u, "upper_arm.L");
        Limbs.Reach(u, ".R", right + ScreenPlane.Mirrored(u, -1f, 0.26f, 0.06f) + (ScreenPlane.Toward(u) * 0.22f),
            ScreenPlane.Mirrored(u, -1f, 0.3f, -0.6f));
        Limbs.Reach(u, ".L", left + ScreenPlane.Mirrored(u, 1f, 0.28f, -0.22f) + (ScreenPlane.Toward(u) * 0.2f),
            ScreenPlane.Mirrored(u, 1f, 0.3f, -0.6f));
        Limbs.Aim(u, "hand.L", ScreenPlane.Mirrored(u, 1f, 0.5f, 0.1f) + (ScreenPlane.Toward(u) * 0.85f));
        u.Tilt("hand.L", -55f, 0f, 0f);
        Hands.Curl(u, "hand.L", 40f);
    }

    /// <summary>
    /// The grounded crescent staff: plain gunmetal shaft cradling a solar disc; banded on elite; gold and ringed on
    /// champion.
    /// </summary>
    private static SunStaff SeleneStaff(UnitBuild u, Tier tier) => new()
    {
        Hand = "hand.R",
        Aim = Vector3.Normalize(ScreenPlane.Mirrored(u, -1f, 0.1f, 1f) + (ScreenPlane.Toward(u) * 0.06f)),
        Face = ScreenPlane.Toward(u),
        Grounded = true,
        Banded = tier >= Tier.Elite,
        Shaft = tier == Tier.Champion ? MaterialSlot.Trim : MaterialSlot.Gunmetal,
        Gilt = MaterialSlot.Trim,
        Sun = MaterialSlot.Lava,
        Head = tier == Tier.Champion ? StaffHead.Ring : StaffHead.Crescent,
        ArcRadius = tier >= Tier.Elite ? 0.145f : 0.125f,
        SunRadius = tier >= Tier.Elite ? 0.072f : 0.062f,
        Rays = 0,
        RingRays = 4,
        RingSunRadius = 0.078f,
    };
}
