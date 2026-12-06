using System.Numerics;
using AstralBreach.Art.Units.Profile;
using PixelForge.Palette;
using PixelForge.Sdf;
using PixelForge.Shading;
using static MutedStyles;

/// <summary>
/// Phase Stalker: a lean hooded killer in a knife-fighter's guard, standing upright (the clip's hunch is tilted out of
/// the spine and neck). A deep hood, a fifth wider than the standard cowl, sits over narrowed shoulders (no wider than
/// about one and a half hoods), with a pale mask in its hollow and two eyes set wide apart on the mask's centre. A
/// short dark mantle drapes the shoulders as an open shawl over a teal breastplate, edged in gold at the collar and
/// waist, with two broad dark straps crossed over it. The upper arms hang close to the body, the elbows bent and the
/// forearms brought forward so each fist sits just outside the torso at the belly, a blade rising from it out and up,
/// flat to the viewer, well clear of the forearm. Arms and blades are mirrored in the picture plane, so the two sides
/// read as twins on screen. Teal greaves on the shins and a dark torn cloak hung from the shoulders frame the legs.
/// Each tier carries its own blade: a short knife, then a broad falchion swelling to a clipped point with the elite's
/// plated hood under a gilt brow band, pauldrons and knee plates; the champion's are glowing blades cut like clock
/// hands, and a swept crest of three gold clock hands fans from a gear at the back of the hood.
/// </summary>
public static partial class Designs
{
    private static UnitBuild PhaseStalker(Tier tier)
    {
        bool elite = tier >= Tier.Elite, king = tier == Tier.Champion;
        var u = new UnitBuild(Ual, UnitFaction.Chrono).Standing("Jump_Land", 0.3f)
            .Body(["head"], ("M_Main", MaterialSlot.Hide), ("M_Joints", MaterialSlot.Gunmetal))
            .Style(MaterialSlot.Hide, SurfaceStyle.Matte(Rgb.FromHex("#33424a")))
            .Style(MaterialSlot.Cloth, SurfaceStyle.Matte(Rgb.FromHex("#173840")))
            .Style(MaterialSlot.Plate, SurfaceStyle.Matte(Rgb.FromHex("#cdd5cf")))
            .Style(MaterialSlot.Armor, Dulled("#3f8a86"))
            .Style(MaterialSlot.Bone, Dulled("#b2c1c3"))
            .Style(MaterialSlot.Trim, Dulled("#e0b452"))
            .Style(MaterialSlot.Energy, Capped("#4fe8b8"))
            .Style(MaterialSlot.Gunmetal, SurfaceStyle.Matte(Rgb.FromHex("#4a5a60")))
            .Bones(1f, 0.62f, "shoulder.L", "shoulder.R")
            .Tilt("spine.001", -10f).Tilt("spine.002", -14f).Tilt("spine.003", -14f).Tilt("neck", -12f)
            .Scaled(tier.Size());
        ChestSquare.Level(u);
        TokenStance.Square(u, headOn: true);
        Guard(u);
        u.Paint(MaterialSlot.Gunmetal, [.. Hands.Of("hand.L"), .. Hands.Of("hand.R")]);
        MaterialSlot? plates = elite ? MaterialSlot.Armor : null;
        Seat hood = Seat.On("head").Resized(new Vector3(0, 1.5f, 0), 1.22f);
        u.With(new DeepCowl { Seat = hood, Shadow = MaterialSlot.Plate, Rim = MaterialSlot.Abyss,
            Band = elite ? MaterialSlot.Trim : null, Tail = 0.6f, Plating = plates, MantleDepth = 0.98f,
            MantleWidth = 0.7f, MantleSweep = 225f },
            Faces.Stalker() with { Seat = hood }, new ShinGuards { Knees = plates, Sweep = 220f, Girth = 1.25f },
            new Cuirass { Trim = MaterialSlot.Trim, Belt = MaterialSlot.Trim, Width = 0.78f },
                new CrossedStraps { Standoff = 0.045f, Width = 0.78f, Girth = 1.5f, Centered = true },
                new Gauntlets { Plate = MaterialSlot.Gunmetal, Trim = MaterialSlot.Armor });
        if (elite) u.With(new DomePauldrons { Size = 1.12f, Screen = true });
        u.With([.. StalkerBlades(u, tier), new Cape
        {
            Trim = MaterialSlot.Cloth, Torn = true,
            Hem = king ? 0.30f : (elite ? 0.36f : 0.46f),
            Flare = king ? 2.65f : (elite ? 2.15f : 1.55f),
        }]);
        if (king) u.With(new HandCrest
        {
            Seat = hood, Hub = new Vector3(0, 1.77f, -0.08f), Length = 0.27f, Spread = 36f, Sweep = 28f,
        });
        return u;
    }

    /// <summary>
    /// The stalker's guard: each upper arm hangs close to the body, the elbow bent back and out a little, and the
    /// forearm comes forward so the fist sits just outside the torso at the belly. Each fist is placed from its own
    /// shoulder, mirrored in the picture plane (<see cref="ScreenPlane"/>), so the two arms are mirror images; fists
    /// mirrored about the chest's midline instead sit at one depth while the three-quarter shoulders don't, so one
    /// forearm points at the camera and the other away. Each fist is lowered by its shoulder's depth (<see
    /// cref="ScreenPlane.Lift"/>), so the nearer fist doesn't land lower on screen.
    /// </summary>
    private static void Guard(UnitBuild u)
    {
        Vector3 chest = (Limbs.Head(u, "upper_arm.L") + Limbs.Head(u, "upper_arm.R")) / 2f;
        foreach (float side in new[] { 1f, -1f })
        {
            string arm = side > 0f ? ".L" : ".R";
            Vector3 shoulder = Limbs.Head(u, "upper_arm" + arm);
            float rise = ScreenPlane.Lift(u, shoulder - chest) - 0.34f;
            Vector3 fist = shoulder + ScreenPlane.Mirrored(u, side, 0.21f, rise) + (ScreenPlane.Toward(u) * 0.3f);
            Limbs.Reach(u, arm, fist, ScreenPlane.Mirrored(u, side, 0.32f, -0.6f));
        }
    }

    /// <summary>
    /// A blade rising from each fist, leaning out from the body in the picture plane with its flat to the viewer: a
    /// short knife; a broad falchion swelling to a clipped point; and the champion's glowing blades, cut like a clock's
    /// spade hand on a slender shaft. Each is gripped forward with a gold guard and pommel marking where the arm ends.
    /// </summary>
    private static LongKnife[] StalkerBlades(UnitBuild u, Tier tier)
    {
        Vector2[] falchion = [new(0.5f, 0f), new(1.1f, 0.7f), new(0.9f, 0.9f), new(-0.2f, 1f), new(-0.7f, 0.78f),
            new(-0.5f, 0f)];
        Vector2[] spade = [new(0.4f, 0f), new(0.3f, 0.56f), new(1f, 0.74f), new(0f, 1f), new(-1f, 0.74f), new(-0.3f,
            0.56f), new(-0.4f, 0f)];
        return [.. new[] { 1f, -1f }.Select(side => new LongKnife
        {
            Hand = side > 0f ? "hand.L" : "hand.R", Point = ScreenPlane.Mirrored(u, side, 0.6f, 1f),
            Face = ScreenPlane.Toward(u), Fittings = MaterialSlot.Trim,
            Blade = tier switch
            {
                Tier.Standard => new Vector2(0.28f, 0.07f),
                Tier.Elite => new Vector2(0.46f, 0.145f),
                _ => new Vector2(0.58f, 0.16f),
            },
            Outline = tier switch { Tier.Standard => LongKnife.Knife, Tier.Elite => falchion, _ => spade },
            Steel = tier == Tier.Champion ? MaterialSlot.Energy : MaterialSlot.Bone,
            Thickness = tier == Tier.Standard ? 0.016f : 0.022f,
        })];
    }
}
