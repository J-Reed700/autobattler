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
            new CarriedHourglass { Size = elite ? 0.42f : 0.38f, Face = new Vector3(0.42f, 0.05f, 0.90f), Braced = elite, Finials = king },
            Polearm(tier));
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
    /// The tier's polearm, each its own head in pale steel over the gilt gear: a glaive, one long blade with its edge
    /// swelling out and its point swept back; a halberd, a spear point over a crescent axe with a back fluke and a gilt
    /// edge; and the champion's spear, a glowing head cut like a clock's spade hand.
    /// </summary>
    private static GearPolearm Polearm(Tier tier) => tier switch
    {
        Tier.Standard => new GearPolearm
        {
            Above = 0.72f, Below = 0.83f, Head = new Vector2(0.38f, 0.13f),
            Outline = [new(-0.5f, 0f), new(0.5f, 0f), new(0.95f, 0.35f), new(0.85f, 0.7f),
                new(0.3f, 0.92f), new(-0.55f, 1f), new(-0.6f, 0.6f)],
        },
        Tier.Elite => new GearPolearm
        {
            Above = 0.8f, Below = 0.8f, Head = new Vector2(0.24f, 0.11f), Axe = new Vector2(0.48f, 0.23f),
            Fluke = 0.14f, Edge = MaterialSlot.Plate, HaftSink = 0.025f,
        },
        _ => new GearPolearm
        {
            Above = 0.8f, Below = 0.78f, Head = new Vector2(0.52f, 0.24f), Point = MaterialSlot.Energy,
            Outline = [new(0.3f, 0f), new(0.25f, 0.5f), new(1f, 0.7f), new(0f, 1f), new(-1f, 0.7f),
                new(-0.25f, 0.5f), new(-0.3f, 0f)],
        },
    };
}
