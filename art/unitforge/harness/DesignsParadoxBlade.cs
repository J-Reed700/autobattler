using System.Numerics;
using AstralBreach.Art.Units.Profile;
using PixelForge.Palette;
using PixelForge.Sdf;
using PixelForge.Shading;
using static MutedStyles;

/// <summary>
/// Paradox Duelist: a lean fencer in a fitted teal coat, standing square in a high-low guard. A champagne close helm
/// with a burning visor slit and a gilt half-gear crest hides the face. The right fist raises a long glowing rapier up
/// and out; the left holds a broken steel stump low and out on the standard, and from the elite a whole glowing green
/// rapier; on the champion both blades glow green. The fists are mirrored in the picture plane, so the arms read as
/// twins. A deep-teal cape hangs from the shoulders, a gilt belt cinches the coat. The elite adds a plated cuirass and
/// domed pauldrons; the champion a swept crest of three clock hands on the helm.
/// </summary>
public static partial class Designs
{
    private static UnitBuild ParadoxDuelist(Tier tier)
    {
        bool elite = tier >= Tier.Elite, king = tier == Tier.Champion;
        var u = new UnitBuild(Ual, UnitFaction.Chrono).Standing("Sword_Idle", 0.3f)
            .Body(["head"], ("M_Main", MaterialSlot.Armor), ("M_Joints", MaterialSlot.Gunmetal))
            .Style(MaterialSlot.Armor, Dulled("#3f8a86"))
            .Style(MaterialSlot.Cloth, SurfaceStyle.Matte(Rgb.FromHex("#1f4a52")))
            .Style(MaterialSlot.Plate, SurfaceStyle.Satin(Rgb.FromHex("#d2c49a")))
            .Style(MaterialSlot.Bone, SurfaceStyle.Satin(Rgb.FromHex("#d8e4e6")))
            .Style(MaterialSlot.Gunmetal, SurfaceStyle.Satin(Rgb.FromHex("#5a6c74")))
            .Style(MaterialSlot.Trim, Dulled("#e0b452"))
            .Style(MaterialSlot.Energy, Capped("#4fe8b8"))
            .Scaled(tier.Size());
        ChestSquare.Level(u);
        TokenStance.Square(u, headOn: true);
        DuelistGuard(u);
        u.Paint(MaterialSlot.Gunmetal, [.. Hands.Of("hand.L"), .. Hands.Of("hand.R")]);
        u.Paint(MaterialSlot.Gunmetal, ["shin.L", "shin.R", "foot.L", "foot.R", "toe.L", "toe.R"]);
        u.With(new GearCrestHelm { Metal = MaterialSlot.Plate }, Faces.Visor(),
            new Tabard { Cloth = MaterialSlot.Cloth, Trim = MaterialSlot.Trim, Belt = MaterialSlot.Trim, Top = 1.1f,
                Hem = 0.55f, Sweep = 60f, Plated = elite ? MaterialSlot.Armor : null },
            new Cape { Cloth = MaterialSlot.Cloth, Trim = MaterialSlot.Trim, Hem = 0.7f,
                Flare = tier switch { Tier.Standard => 1f, Tier.Elite => 1.6f, _ => 2.1f } },
            Rapier(u, tier), BrokenRapier(u, tier));
        if (elite) u.With(new Cuirass { Plate = MaterialSlot.Armor, Trim = MaterialSlot.Trim },
            new DomePauldrons { Size = 1.2f });
        if (king) u.With(new HandCrest { Hub = new Vector3(0, 1.8f, -0.05f), Length = 0.22f });
        return u;
    }

    /// <summary>
    /// The high-low guard: each fist reached to a point mirrored in the picture plane, out from the chest, the elbow
    /// bent out and back, so the arms read as twins.
    /// </summary>
    private static void DuelistGuard(UnitBuild u)
    {
        Vector3 chest = (Limbs.Head(u, "upper_arm.L") + Limbs.Head(u, "upper_arm.R")) / 2f;
        foreach (float side in new[] { 1f, -1f })
        {
            string arm = side > 0f ? ".L" : ".R";
            Vector3 shoulder = Limbs.Head(u, "upper_arm" + arm);
            float rise = ScreenPlane.Lift(u, shoulder - chest) + (side < 0f ? -0.05f : -0.3f);
            Vector3 fist = shoulder + ScreenPlane.Mirrored(u, side, 0.26f, rise) + (ScreenPlane.Toward(u) * 0.28f);
            Limbs.Reach(u, arm, fist, ScreenPlane.Mirrored(u, side, 0.3f, -0.6f));
        }
    }

    /// <summary>
    /// The raised rapier: a thin blade rising up and out from the right fist, its flat to the viewer.
    /// </summary>
    private static LongKnife Rapier(UnitBuild u, Tier tier) => new()
    {
        Hand = "hand.R", Point = ScreenPlane.Mirrored(u, -1f, 0.3f, 1f), Face = ScreenPlane.Toward(u),
        Blade = new Vector2(tier switch { Tier.Standard => 0.75f, Tier.Elite => 0.9f, _ => 1.0f }, 0.05f),
            Outline = RapierBlade, Fittings = MaterialSlot.Trim,
        Steel = tier == Tier.Champion ? MaterialSlot.Energy : MaterialSlot.Bone, Thickness = 0.016f, Guard = 0.07f,
            Cup = tier == Tier.Standard ? 0.05f : 0.075f,
    };

    /// <summary>
    /// The low sword held out from the left fist: a short snapped stump of steel on the standard, and from the elite a
    /// whole glowing green rapier as long as the raised one.
    /// </summary>
    private static LongKnife BrokenRapier(UnitBuild u, Tier tier)
    {
        bool whole = tier >= Tier.Elite;
        return new()
        {
            Hand = "hand.L", Point = ScreenPlane.Mirrored(u, 1f, 1f, -0.5f), Face = ScreenPlane.Toward(u),
            Blade = whole ? new Vector2(tier == Tier.Elite ? 0.9f : 1.0f, 0.05f) : new Vector2(0.45f, 0.055f),
            Outline = whole ? RapierBlade : SnappedBlade, Fittings = MaterialSlot.Trim,
            Steel = whole ? MaterialSlot.Energy : MaterialSlot.Bone, Thickness = 0.016f, Guard = 0.07f,
        };
    }

    /// <summary>A rapier's blade: parallel edges tapering to a needle point.</summary>
    private static Vector2[] RapierBlade => [new(1f, 0f), new(0.7f, 0.85f), new(0f, 1f), new(-0.7f, 0.85f), new(-1f,
        0f)];

    /// <summary>A snapped blade: the edges run straight, then break off across a jagged slant.</summary>
    private static Vector2[] SnappedBlade => [new(1f, 0f), new(0.9f, 0.7f), new(0.2f, 1f), new(-0.2f, 0.82f), new(-0.9f,
        0.9f), new(-1f, 0f)];
}
