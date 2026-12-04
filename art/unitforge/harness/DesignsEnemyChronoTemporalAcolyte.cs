using System.Numerics;
using AstralBreach.Art.Units.Profile;
using PixelForge.Palette;
using PixelForge.Sdf;
using PixelForge.Shading;
using static Kit;
using static MutedStyles;

/// <summary>
/// Temporal Acolyte (<c>enemy_chrono_temporal_acolyte</c>): a robed Chrono healer acolyte on <c>Ual</c> wearing a
/// smooth champagne porcelain helm in a high flared gilt collar, backed by a golden temporal halo, carrying a glowing
/// hourglass lantern-staff in the right fist while cradling a glowing mint rewind orb in the left palm. Elite adds
/// domed shoulder pauldrons, gauntlets, quarter tick-bars on the temporal halo, and a double-ringed hourglass
/// lantern-staff; Champion drapes a sweeping deep-teal cloak, expands the temporal halo with four radiating clock
/// hands, and upgrades to a sunburst hourglass lantern-staff.
/// </summary>
public static partial class Designs
{
    private static UnitBuild EnemyChronoTemporalAcolyte(Tier tier)
    {
        bool elite = tier >= Tier.Elite, champion = tier == Tier.Champion;
        float girth = elite ? 1.08f : 1f;
        var u = StyleTemporalAcolyte(new UnitBuild(Ual, UnitFaction.Chrono))
            .Standing("Spell_Simple_Idle_Loop", 0.3f)
            .Body(["head"], ("M_Main", MaterialSlot.Cloth), ("M_Joints", MaterialSlot.Gunmetal))
            .Paint(MaterialSlot.Cloth, "neck")
            .Paint(MaterialSlot.Gunmetal, [.. Hands.Of("hand.L"), .. Hands.Of("hand.R")])
            .Bones(1f, 0.86f, "shoulder.L", "shoulder.R")
            .Bones(0.90f * girth, 1.04f, "spine.001", "spine.002", "spine.003")
            .Bones(0.94f * girth, 1f, "upper_arm.L", "upper_arm.R", "forearm.L", "forearm.R")
            .Bones(0.94f * girth, 1.04f, "thigh.L", "thigh.R", "shin.L", "shin.R")
            .Bones(1.06f, 1.06f, "hand.R")
            .Bones(1.36f, 1.06f, Hands.Digits("hand.R"))
            .Scaled(1.00f * tier.Size());

        ChestSquare.Level(u);
        TokenStance.Square(u, knees: 14f, headOn: true);
        TemporalAcolytePose(u);
        AttachTemporalAcolyteKit(u, elite, champion);
        return u;
    }

    private static UnitBuild StyleTemporalAcolyte(UnitBuild u) => u
        .Style(MaterialSlot.Armor, Dulled("#3f8a86"))
        .Style(MaterialSlot.Plate, Dulled("#d2c49a", 0.08f))
        .Style(MaterialSlot.Trim, Dulled("#e0b452"))
        .Style(MaterialSlot.Cloth, SurfaceStyle.Matte(Rgb.FromHex("#1f4a52")))
        .Style(MaterialSlot.Gunmetal, SurfaceStyle.Satin(Rgb.FromHex("#506068")))
        .Style(MaterialSlot.Abyss, SurfaceStyle.Matte(Rgb.FromHex("#081214")))
        .Style(MaterialSlot.Energy, Capped("#5fffd0"))
        .Glow(Rgb.FromHex("#5fffd0"))
        .Backdropped(Rgb.FromHex("#0f2428"));

    private static void TemporalAcolytePose(UnitBuild u)
    {
        Vector3 toward = ScreenPlane.Toward(u);
        Vector3 shR = Limbs.Head(u, "upper_arm.R"), shL = Limbs.Head(u, "upper_arm.L");
        Limbs.Reach(u, ".R", shR + ScreenPlane.Mirrored(u, -1f, 0.24f, -0.32f) + (toward * 0.22f),
            ScreenPlane.Mirrored(u, -1f, 0.35f, -0.65f));
        Limbs.Reach(u, ".L", shL + ScreenPlane.Mirrored(u, 1f, 0.28f, -0.20f) + (toward * 0.26f),
            ScreenPlane.Mirrored(u, 1f, 0.35f, -0.65f));
        Limbs.Aim(u, "hand.L", ScreenPlane.Mirrored(u, 1f, 0.35f, 0.65f));
        Hands.Curl(u, "hand.L", 26f);
    }

    private static void AttachTemporalAcolyteKit(UnitBuild u, bool elite, bool champion)
    {
        u.With(
            new DeepCowl
            {
                Cloth = MaterialSlot.Plate, Rim = MaterialSlot.Trim, Hem = MaterialSlot.Trim,
                Shadow = MaterialSlot.Abyss, Tail = champion ? 0f : 0.62f,
                Band = elite ? MaterialSlot.Armor : null, Plating = elite ? MaterialSlot.Trim : null,
                MantleSweep = 210f,
            },
            Faces.Executioner("#5fffd0", "#e6fff6"),
            new Robe { Cloth = MaterialSlot.Cloth, Trim = MaterialSlot.Trim, Sash = MaterialSlot.Armor,
                Buckle = MaterialSlot.Trim, Sleeves = Sides.Both },
            new Bodice { Plate = MaterialSlot.Armor, Trim = MaterialSlot.Trim, Point = 0.05f },
            new Tabard { Cloth = MaterialSlot.Plate, Trim = MaterialSlot.Trim, Belt = null,
                Top = 1.0f, Hem = 0.46f, Sweep = 54f, Depth = 0.94f },
            new PalmOrb { Hand = "hand.L", Material = MaterialSlot.Energy, Radius = elite ? 0.058f : 0.052f },
            new HourglassStaff
            {
                Hand = "hand.R", Aim = new Vector3(-0.22f, 1f, 0.10f),
                Scale = champion ? 1.22f : elite ? 1.10f : 1f,
                DoubleRing = elite, Sunburst = champion,
            },
            new ClockHalo
            {
                Centre = new Vector3(0f, 1.72f, -0.20f),
                Radius = champion ? 0.27f : elite ? 0.23f : 0.19f,
                Quarters = elite,
                Hands = null,
            });
        AttachAcolyteUpgrades(u, elite, champion);
    }

    private static void AttachAcolyteUpgrades(UnitBuild u, bool elite, bool champion)
    {
        u.With(elite
            ? new IPart[]
            {
                new DomePauldrons { Seat = Seat.On("shoulder.L"), Screen = true,
                    Plate = MaterialSlot.Armor, Size = 1.08f },
                new Gauntlets { Plate = MaterialSlot.Armor, Trim = MaterialSlot.Trim },
            }
            : [new GiltCuffs()]);
        if (!champion) return;
        u.With(new Cape { Cloth = MaterialSlot.Cloth, Trim = MaterialSlot.Trim, Collar = false,
            Hem = 0.16f, Flare = 1.85f });
    }
}
