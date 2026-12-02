using System.Numerics;
using AstralBreach.Art.Units.Profile;
using PixelForge.Palette;
using PixelForge.Sdf;
using PixelForge.Shading;
using static Kit;
using static MutedStyles;

/// <summary>
/// Kuro, Astral Ronin: a lean void-touched samurai standing square beneath a wide lacquered kasa hat, dark shadow
/// and gunmetal menpo hiding all but two narrow magenta eyes. His left fist holds a long gunmetal scabbard at the
/// hip while his right draws a curved lavender-steel nodachi sweeping forward-left, over a black hakama coat, crimson
/// rope sash with hanging tassels, and a torn back cape, with a single dusk-violet lamellar pauldron on the left
/// shoulder. Elite widens and armours the kasa rim, adds lamellar plates on both shoulders and outer thighs plus a
/// chest cuirass and wider cape, and lengthens the blade with a glowing magenta edge; champion raises a tall sashimono
/// war banner charged with a rift sigil behind his shoulder and wields a full astral crystal-magenta blade.
/// </summary>
public static partial class Designs
{
    private static UnitBuild VoidRonin(Tier tier)
    {
        bool elite = tier >= Tier.Elite, king = tier == Tier.Champion;
        var u = new UnitBuild(Ual, UnitFaction.Void)
            .Standing("Sword_Idle", 0.3f)
            .Body(["head"], ("M_Main", MaterialSlot.Hide), ("M_Joints", MaterialSlot.Gunmetal))
            .Paint(MaterialSlot.Cloth, "neck")
            .Paint(MaterialSlot.Gunmetal, [.. Hands.Of("hand.L"), .. Hands.Of("hand.R")])
            .Paint(MaterialSlot.Gunmetal, ["shin.L", "shin.R", "foot.L", "foot.R", "toe.L", "toe.R"])
            .Style(MaterialSlot.Armor, SurfaceStyle.Satin(Rgb.FromHex("#5c4870")))
            .Style(MaterialSlot.Plate, Dulled("#b8aacb", 0.14f))
            .Style(MaterialSlot.Trim, Dulled("#d0405e", 0.12f))
            .Style(MaterialSlot.Cloth, SurfaceStyle.Matte(Rgb.FromHex("#241930")))
            .Style(MaterialSlot.Hide, SurfaceStyle.Matte(Rgb.FromHex("#3c2b4d")))
            .Style(MaterialSlot.Gunmetal, SurfaceStyle.Satin(Rgb.FromHex("#483e54")))
            .Style(MaterialSlot.Wood, SurfaceStyle.Satin(Rgb.FromHex("#6e3326")))
            .Style(MaterialSlot.Crystal, new SurfaceStyle(PaletteRamp.Create(Rgb.FromHex("#e2589c"),
                new RampStyle(Steps: 4, ShadowDrop: 0.36f, HighlightLift: 0.18f, HueShiftDegrees: 10f,
                    ChromaScale: 1.15f)),
                0.5f, 20f, false))
            .Style(MaterialSlot.Energy, Ember("#ff3a8a"))
            .Style(MaterialSlot.Abyss, SurfaceStyle.Matte(Rgb.FromHex("#09060f")))
            .Backdropped(Rgb.FromHex("#1a0f26"))
            .Tilt("spine.001", -8f).Tilt("spine.002", -8f).Tilt("spine.003", -6f)
            .Scaled(tier.Size());
        ChestSquare.Level(u);
        TokenStance.Square(u, headOn: true);
        RoninPose(u);
        RoninGarments(u, elite);
        u.With(new KasaHat { Radius = elite ? 0.39f : 0.34f, ArmourRim = elite ? MaterialSlot.Plate : null },
            Faces.Ronin(),
            new SegmentataShoulders { Sides = elite ? Sides.Both : Sides.Left, Lames = elite ? 4 : 3,
                Plate = MaterialSlot.Armor, Trim = MaterialSlot.Trim },
            RoninSword(u, tier));
        if (king) u.With(RoninBanner());
        return u;
    }

    /// <summary>
    /// Iaido draw pose: left fist at the left hip holding the scabbard, right fist drawn forward-left at waist height
    /// with the elbow bent out so the arm stays clear of the torso and distinct from the blade.
    /// </summary>
    private static void RoninPose(UnitBuild u)
    {
        Vector3 chest = (Limbs.Head(u, "upper_arm.L") + Limbs.Head(u, "upper_arm.R")) / 2f;
        Vector3 leftS = Limbs.Head(u, "upper_arm.L");
        float liftL = ScreenPlane.Lift(u, leftS - chest) - 0.36f;
        Vector3 fistL = leftS + ScreenPlane.Mirrored(u, 1f, 0.12f, liftL) + (ScreenPlane.Toward(u) * 0.24f);
        Limbs.Reach(u, ".L", fistL, ScreenPlane.Mirrored(u, 1f, 0.45f, -0.5f));
        Vector3 rightS = Limbs.Head(u, "upper_arm.R");
        float liftR = ScreenPlane.Lift(u, rightS - chest) - 0.28f;
        Vector3 fistR = rightS + ScreenPlane.Mirrored(u, -1f, 0.32f, liftR) + (ScreenPlane.Toward(u) * 0.26f);
        Limbs.Reach(u, ".R", fistR, ScreenPlane.Mirrored(u, -1f, 0.45f, -0.45f));
    }

    private static void RoninGarments(UnitBuild u, bool elite)
    {
        u.With(
            new Tabard { Cloth = MaterialSlot.Cloth, Trim = MaterialSlot.Trim, Belt = null, Top = 1.44f,
                Hem = 0.38f, Sweep = 105f, Depth = 0.84f, Plated = elite ? MaterialSlot.Armor : null },
            new Cape { Cloth = MaterialSlot.Cloth, Trim = MaterialSlot.Trim, Collar = false, Torn = true,
                Hem = elite ? 0.38f : 0.48f, Flare = elite ? 1.45f : 1.0f },
            new ShinGuards { Plate = MaterialSlot.Gunmetal, Works = MaterialSlot.Trim,
                Knees = elite ? MaterialSlot.Armor : null, Sweep = 210f, Girth = 1.1f });
        // Crimson waist belt standing proud of both the tabard skirt and elite cuirass.
        u.Soft(Shell(MaterialSlot.Trim, [V(0.186f, 0.99f), V(0.184f, 1.055f)], 0.02f, 360f, new(1f, 0.88f), 90f, 18),
            Id, "hips", "spine.001");
        // Crimson rope sash tassels hanging at the front-left hip over the coat.
        u.Soft(Tube(MaterialSlot.Trim, [new(0.11f, 0.99f, 0.15f), new(0.13f, 0.82f, 0.165f),
            new(0.145f, 0.65f, 0.17f)], [0.022f, 0.02f, 0.014f], 7), Id, "hips", "thigh.L");
        u.Soft(Tube(MaterialSlot.Trim, [new(0.06f, 0.99f, 0.155f), new(0.075f, 0.84f, 0.17f),
            new(0.085f, 0.7f, 0.175f)], [0.02f, 0.018f, 0.012f], 7), Id, "hips", "thigh.L");
        if (elite)
        {
            u.With(new Cuirass { Plate = MaterialSlot.Armor, Trim = MaterialSlot.Trim, Belt = null, Width = 0.88f });
            // Flaring lamellar kusazuri plates over the outer thighs, clear of the central skirt.
            foreach (var (bottom, top, r) in new[] { (0.83f, 0.97f, 0.145f), (0.69f, 0.84f, 0.155f) })
            {
                u.Pair("thigh.L", Shell(MaterialSlot.Armor, [V(r + 0.012f, bottom), V(r, top)], 0.014f, 110f,
                    null, 15f, 10), At(0.092f, 0f, 0.004f));
            }
            u.Pair("thigh.L", Shell(MaterialSlot.Trim, [V(0.168f, 0.684f), V(0.166f, 0.706f)], 0.015f, 110f,
                null, 15f, 10), At(0.092f, 0f, 0.004f));
        }
    }

    private static Nodachi RoninSword(UnitBuild u, Tier tier) => new()
    {
        Hand = "hand.R",
        Aim = ScreenPlane.Mirrored(u, -1f, 0.62f, 0.88f) + (ScreenPlane.Toward(u) * 0.12f),
        ScabbardHand = "hand.L",
        ScabbardAim = ScreenPlane.Mirrored(u, -1f, 0.78f, 0.25f) + (ScreenPlane.Toward(u) * 0.3f),
        Length = tier switch { Tier.Standard => 0.68f, Tier.Elite => 0.9f, _ => 1.05f },
        Width = tier switch { Tier.Standard => 0.034f, Tier.Elite => 0.048f, _ => 0.056f },
        Curve = tier == Tier.Champion ? 0.14f : 0.1f,
        ScabbardLength = tier >= Tier.Elite ? 0.92f : 0.78f,
        Guard = tier switch { Tier.Standard => 0.042f, Tier.Elite => 0.058f, _ => 0.068f },
        Blade = tier == Tier.Champion ? MaterialSlot.Crystal : MaterialSlot.Plate,
        Collar = tier >= Tier.Elite ? MaterialSlot.Energy : null,
    };

    private static BackPole RoninBanner()
    {
        Vector2[] rift = [V(0f, 0.09f), V(0.055f, 0f), V(0f, -0.09f), V(-0.055f, 0f)];
        return new BackPole
        {
            Mount = new Vector3(0.21f, 1.34f, -0.24f),
            Lean = new Vector3(0.06f, 1f, -0.05f),
            Length = 1.12f,
            Banner = new PoleBanner
            {
                Clear = 0.08f, Width = 0.22f, Height = 0.42f, Cloth = MaterialSlot.Cloth, Bar = MaterialSlot.Trim,
                Charge = MaterialSlot.Energy, Emblem = rift,
            },
        };
    }
}
