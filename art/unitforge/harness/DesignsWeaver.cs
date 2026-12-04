using System.Numerics;
using AstralBreach.Art.Units.Profile;
using PixelForge.Palette;
using PixelForge.Sdf;
using PixelForge.Shading;

/// <summary>
/// Slipstream Weaver: a slim hooded dancer at the top of a twirl, the chest squared and both arms swept up and out in a
/// V, the wrists reached to points mirrored in the picture plane so the hands land as twins on screen, and a broad teal
/// ribbon streaming down from each hand to flick out at its notched tail, turned only a little along its length so its
/// flat shows all the way down. A smooth white porcelain mask fills the hood's hollow, left blank like a helm; a dark
/// robe whose layered skirt bells out round the legs under a teal sash, and a broad gilt
/// cuff on each wrist. The ribbons step up each tier: plain on the standard; longer and hemmed in light on the elite,
/// with a second pair streaming from the shoulder blades and falling outside the arms' ribbons, four in all; the
/// champion adds a shorter pennant flicking straight up and out over each wrist ribbon. The elite laces a teal bodice
/// over the robe, girdled in gilt with a pointed stomacher, and plates the forearms; the champion wears a gilt crescent
/// tiara over the hood, its horns up and a bead in the bowl.
/// </summary>
public static partial class Designs
{
    /// <summary>
    /// The left streamer's curve from the hand, as offsets in the picture plane: out, down, and away from the viewer.
    /// </summary>
    private static Vector3[] Streamer =>
        [new(0.2f, 0.05f, -0.08f), new(0.38f, -0.18f, -0.15f), new(0.46f, -0.52f, -0.12f), new(0.62f, -0.8f, -0.05f)];

    /// <summary>The champion's second streamer, higher and shorter, flicking up and out over the first.</summary>
    private static Vector3[] Pennant =>
        [new(0.2f, 0.2f, -0.1f), new(0.42f, 0.34f, -0.16f), new(0.62f, 0.42f, -0.15f)];

    /// <summary>
    /// The elite's back streamers, leaving the shoulder blades: out wide behind the arms' ribbons, then falling past
    /// them.
    /// </summary>
    private static Vector3[] Trailer =>
        [new(0.25f, 0.15f, -0.12f), new(0.5f, 0f, -0.2f), new(0.62f, -0.5f, -0.2f), new(0.66f, -0.95f, -0.15f)];

    private static UnitBuild SlipstreamWeaver(Tier tier)
    {
        bool elite = tier >= Tier.Elite, king = tier == Tier.Champion;
        var u = new UnitBuild(Ual, UnitFaction.Chrono).Standing("Idle_Loop", 0.3f)
            .Body(["head"], ("M_Main", MaterialSlot.Cloth), ("M_Joints", MaterialSlot.Gunmetal))
            .Paint(MaterialSlot.Cloth, "neck")
            .Style(MaterialSlot.Cloth, SurfaceStyle.Matte(Rgb.FromHex("#285860")))
            .Style(MaterialSlot.Hide, SurfaceStyle.Matte(Rgb.FromHex("#3a7f80")))
            .Style(MaterialSlot.Bone, SurfaceStyle.Matte(Rgb.FromHex("#8fc8bc")))
            .Style(MaterialSlot.Plate, SurfaceStyle.Matte(Rgb.FromHex("#dfe7e3")))
            .Style(MaterialSlot.Trim, MutedStyles.Dulled("#e0b452"))
            .Style(MaterialSlot.Energy, MutedStyles.Capped("#64e0b8"))
            .Scaled(tier.Size());
        Flourish(u);
        u.With(
            new DeepCowl
            {
                Cloth = MaterialSlot.Hide, Shadow = MaterialSlot.Plate, Rim = MaterialSlot.Abyss, Tail = 0f,
            },
            new TwirlSkirt
            {
                Layers = [MaterialSlot.Cloth, MaterialSlot.Hide], Drop = 0.42f, Step = 0.14f,
                Sash = MaterialSlot.Armor,
            },
            new GiltCuffs { Bracer = elite ? MaterialSlot.Armor : null });
        if (elite) u.With(new Bodice());
        if (king) u.With(new CrescentTiara());
        u.With([.. Ribbons(u, tier)]);
        return u;
    }

    /// <summary>
    /// Each hand's ribbons, mirrored in the picture plane: one streamer, longer and hemmed in light from the elite up,
    /// and the champion's pennant over it.
    /// </summary>
    private static IEnumerable<Ribbon> Ribbons(UnitBuild u, Tier tier)
    {
        MaterialSlot? hem = tier >= Tier.Elite ? MaterialSlot.Energy : null;
        foreach (float side in new[] { 1f, -1f })
        {
            var ribbon = new Ribbon
            {
                Bone = side > 0f ? "hand.L" : "hand.R", Width = 0.17f, Twist = 20f * side,
                Cloth = MaterialSlot.Bone, Hem = hem,
            };
            yield return ribbon with { Path = Plane(u, side, Streamer, tier == Tier.Standard ? 1f : 1.12f) };
            if (tier >= Tier.Elite)
            {
                yield return ribbon with
                {
                    Bone = "spine.003", Root = new Vector3(0.09f * side, 1.36f, -0.1f),
                    Path = Plane(u, side, Trailer, 1f), Width = 0.17f, Twist = 0f,
                    Across = ScreenPlane.Across(u), Notch = 0.25f,
                };
            }
            if (tier == Tier.Champion) yield return ribbon with { Path = Plane(u, side, Pennant, 1f), Width = 0.13f };
        }
    }

    /// <summary>
    /// Offsets (out, up, toward the viewer) laid into the picture plane on <paramref name="side"/>, scaled by
    /// <paramref name="scale"/>.
    /// </summary>
    private static Vector3[] Plane(UnitBuild u, float side, Vector3[] offsets, float scale) =>
        [.. offsets.Select(p => (ScreenPlane.Mirrored(u, side, p.X, p.Y) + (ScreenPlane.Toward(u) * p.Z)) * scale)];

    /// <summary>
    /// The weaver's flourish: the chest squared, then both wrists reached up and out to points mirrored in the picture
    /// plane, the hands loose and turned up.
    /// </summary>
    private static void Flourish(UnitBuild u)
    {
        ChestSquare.Level(u);
        TokenStance.Square(u);
        Vector3 chest = (Limbs.Head(u, "upper_arm.L") + Limbs.Head(u, "upper_arm.R")) / 2f;
        foreach (float side in new[] { 1f, -1f })
        {
            string arm = side > 0f ? ".L" : ".R";
            Limbs.Reach(u, arm, chest + ScreenPlane.Mirrored(u, side, 0.55f, 0.3f),
                ScreenPlane.Mirrored(u, side, 0.3f, -1f));
            Limbs.Aim(u, "hand" + arm, ScreenPlane.Mirrored(u, side, 0.4f, 0.9f));
            Hands.Curl(u, "hand" + arm, 20f);
        }
    }
}
