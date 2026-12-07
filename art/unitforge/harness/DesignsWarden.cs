using System.Numerics;
using AstralBreach.Art.Units.Profile;
using PixelForge.Palette;
using PixelForge.Sdf;
using PixelForge.Shading;
using static Kit;
using static MutedStyles;

/// <summary>
/// Chrono Warden: a teal time-knight standing square and broad, a polearm planted upright in its outflung right fist
/// and a small gilt hourglass carried at its left hip, the dark gauntlet clasped round the glass's waist over glowing
/// sand. A close helm flared over the throat and crested with a gold half-gear, a gilt brow over the visor slit and no
/// keel down the face, level dome pauldrons, a deep-teal tabard cut above the knees so both gilt knee plates show
/// whole. Each tier carries its own polearm, in steel over a gilt gear: a glaive; a halberd, spear point and back
/// fluke, and a crescent axe whose steel blade has a bright honed edge and the haft running behind it; and the
/// champion's spear with a glowing head cut like a clock's spade hand. The elite adds a breastplate and greaves, swells
/// the pauldrons and braces the hourglass; the champion keeps the crest and elite armour, adds a deep-teal cape, caps
/// the hourglass with gilt ball finials and hangs a gilt clock-face ring behind the helm, centred on the face and
/// marked at the quarters, with no hands: hands reaching out beside the crest read as horns.
/// </summary>
public static partial class Designs
{
    private static UnitBuild ChronoWarden(Tier tier)
    {
        bool elite = tier >= Tier.Elite, king = tier == Tier.Champion;
        var u = new UnitBuild(Ual, UnitFaction.Chrono)
            .Standing("Sword_Idle", 0.3f)
            .Body(["head"], ("M_Main", MaterialSlot.Armor), ("M_Joints", MaterialSlot.Gunmetal))
            .Bones(1.12f, 1f, "upper_arm.L", "upper_arm.R", "forearm.L", "forearm.R")
            .Bones(1.08f, 1f, "spine.002", "spine.003")
            .Bone("head", 1.08f, 1.08f)
            .Tilt("upper_arm.R", 0f, -45f, -35f)
            .Style(MaterialSlot.Armor, Dulled("#3f8a86"))
            .Style(MaterialSlot.Trim, Dulled("#e0b452"))
            .Style(MaterialSlot.Crystal, new SurfaceStyle(
                PaletteRamp.Create(Rgb.FromHex("#2f7d74"), RampStyle.Material), 0.9f, 30f, false))
            .Style(MaterialSlot.Bone, SurfaceStyle.Satin(Rgb.FromHex("#9db0b8")))
            .Style(MaterialSlot.Plate, SurfaceStyle.Satin(Rgb.FromHex("#e4f0f2")))
            .Scaled(tier.Size());
        ChestSquare.Level(u);
        TokenStance.Square(u);
        Reach.Aim(u, "upper_arm.L", "shoulder.L", new Vector3(0.66f, -0.74f, 0.06f));
        Reach.Aim(u, "forearm.L", "upper_arm.L", new Vector3(0.84f, -0.08f, 0.38f));
        u.Paint(MaterialSlot.Gunmetal, ["shin.L", "shin.R", "foot.L", "foot.R", "toe.L", "toe.R"]);
        u.Paint(MaterialSlot.Gunmetal, [.. Hands.Of("hand.L"), .. Hands.Of("hand.R")]);
        u.With(new GearCrestHelm { Across = true }, WardenVisor(),
            new Tabard { Sweep = 54f, Hem = 0.6f, Top = 1.02f,
                Cloth = MaterialSlot.Cloth, Trim = MaterialSlot.Trim, Belt = null, Plated = elite ? MaterialSlot.Armor : null },
            new DomePauldrons { Size = elite ? 1.24f : 1.08f, Screen = true,
                Offset = new(elite ? 0.010f : 0f, 0.008f, 0.095f) },
            new CarriedHourglass { Size = elite ? 0.42f : 0.38f, Face = new Vector3(0.42f, 0.05f, 0.90f), Braced = elite, Finials = king });
        if (tier == Tier.Elite) AttachWardenHalberd(u);
        else u.With(Polearm(tier));
        u.Rigid("hips", Shell(MaterialSlot.Trim,
            [V(0.194f, 0.992f), V(0.202f, 1.004f), V(0.202f, 1.052f), V(0.194f, 1.064f)],
            0.024f, 360f, new(1.02f, 0.94f), 90f, 22), Id);
        if (!elite) u.With(new Cuirass { Trim = MaterialSlot.Armor, Belt = null }, new KneePlates { Material = MaterialSlot.Trim });
        if (elite)
        {
            u.With(new Breastplate { Width = 1.08f, Keel = null, Plackart = MaterialSlot.Armor, BoldCollar = true },
                new Greaves { Trim = MaterialSlot.Trim, Knee = MaterialSlot.Trim, Pointed = true });
        }
        if (king)
        {
            u.With(
                new ClockHalo { Centre = new Vector3(-0.08f, 1.73f, -0.2f), Radius = 0.31f, Hands = null },
                new Cape { Cloth = MaterialSlot.Cloth, Trim = MaterialSlot.Trim, Hem = 0.48f, Flare = 1.65f });
        }
        return u;
    }

    /// <summary>
    /// Two glowing eye slits centred in the dark visor band of <see cref="GearCrestHelm"/>, narrow enough that all
    /// four ink pixels land cleanly on every tier in the three-quarter view.
    /// </summary>
    private static FaceSet WardenVisor()
    {
        var ink = Stamp.Palette(('G', "#e6fff6"), ('g', "#5fffd0"));
        Vector3 slit = GearCrestHelm.Slit + new Vector3(0, 0, -0.008f);
        return new FaceSet([new(slit, Vector3.UnitZ, Stamp.Mirrored(ink, 0, "Gg."),
            Small: Stamp.Mirrored(ink, 0, "G.."))]);
    }

    /// <summary>
    /// Standard's steel glaive and Champion's glowing clock-spade spear over the gilt gear hub.
    /// </summary>
    private static GearPolearm Polearm(Tier tier) => tier switch
    {
        Tier.Standard => new GearPolearm
        {
            Above = 0.72f, Below = 0.83f, Head = new Vector2(0.38f, 0.13f),
            Outline = [new(-0.5f, 0f), new(0.5f, 0f), new(0.95f, 0.35f), new(0.85f, 0.7f),
                new(0.3f, 0.92f), new(-0.55f, 1f), new(-0.6f, 0.6f)],
        },
        _ => new GearPolearm
        {
            Above = 0.8f, Below = 0.78f, Head = new Vector2(0.52f, 0.24f), Point = MaterialSlot.Energy,
            Outline = [new(0.3f, 0f), new(0.25f, 0.5f), new(1f, 0.7f), new(0f, 1f), new(-1f, 0.7f),
                new(-0.25f, 0.5f), new(-0.3f, 0f)],
        },
    };

    /// <summary>
    /// Elite's Chrono-Halberd: a slender gunmetal haft crowned by a gilt clockwork gear socket, a proud crescent axe
    /// blade carried clear of the pole on a narrow neck with a bright honed edge, a hooked back fluke, and a tall
    /// steel spear tip.
    /// </summary>
    private static void AttachWardenHalberd(UnitBuild u)
    {
        const float Above = 0.74f, Below = 0.80f;
        Matrix4x4 fist = Hands.Grip(u, "hand.R", Vector3.UnitY);
        Matrix4x4 plane = StanceSpace.TurnedToward(u, "hand.R", fist, ScreenPlane.Toward(u));
        u.Rigid("hand.R", Tube(MaterialSlot.Gunmetal, [new(0f, -Below, 0f), new(0f, Above + 0.02f, 0f)], 0.017f, 8), fist);
        u.Rigid("hand.R", Cyl(MaterialSlot.Trim, 0.026f, 0.038f, 8), At(0f, -Below + 0.03f, 0f) * fist);
        u.Rigid("hand.R", Cyl(MaterialSlot.Trim, 0.028f, 0.036f, 8), At(0f, Above - 0.14f, 0f) * fist);
        Matrix4x4 hub = At(0f, Above, 0f) * plane;
        u.Rigid("hand.R", Cyl(MaterialSlot.Trim, 0.032f, 0.095f, 10), hub);
        u.Rigid("hand.R", Clockwork.Gear(MaterialSlot.Trim, 0.056f, 8, 0.022f, 0.028f), hub);
        Vector2[] spear = [V(-0.028f, 0.04f), V(0.028f, 0.04f), V(0.052f, 0.13f), V(0f, 0.34f), V(-0.052f, 0.13f)];
        u.Rigid("hand.R", Slab(MaterialSlot.Bone, 0.022f, 0.006f, spear), hub);
        u.Rigid("hand.R", Slab(MaterialSlot.Plate, 0.026f, 0.004f,
            [V(-0.014f, 0.08f), V(0.014f, 0.08f), V(0f, 0.31f)]), hub);
        u.Rigid("hand.R", Box(MaterialSlot.Trim, 0.085f, 0.056f, 0.026f, 0.005f), At(-0.062f, 0f, 0f) * hub);
        Vector2[] blade =
        [
            V(-0.085f, 0.040f), V(-0.145f, 0.115f), V(-0.195f, 0.195f), V(-0.245f, 0.100f),
            V(-0.265f, -0.010f), V(-0.245f, -0.125f), V(-0.180f, -0.215f), V(-0.130f, -0.115f), V(-0.085f, -0.040f),
        ];
        u.Rigid("hand.R", Slab(MaterialSlot.Bone, 0.022f, 0.006f, blade), hub);
        Vector3[] edge =
        [
            new(-0.195f, 0.195f, 0f), new(-0.250f, 0.100f, 0f), new(-0.270f, -0.010f, 0f),
            new(-0.250f, -0.125f, 0f), new(-0.180f, -0.215f, 0f),
        ];
        u.Rigid("hand.R", Tube(MaterialSlot.Plate, edge, 0.013f, 6, 0.6f, Vector3.UnitZ), hub);
        Vector2[] fluke = [V(0.032f, 0.030f), V(0.125f, 0.010f), V(0.135f, -0.048f), V(0.095f, -0.016f), V(0.032f, -0.032f)];
        u.Rigid("hand.R", Slab(MaterialSlot.Bone, 0.020f, 0.005f, fluke), hub);
    }
}
