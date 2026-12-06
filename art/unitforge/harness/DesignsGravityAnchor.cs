using System.Numerics;
using AstralBreach.Art.Units.Profile;
using PixelForge.Palette;
using PixelForge.Sdf;
using PixelForge.Shading;
using static MutedStyles;

/// <summary>
/// Gravity Mag-Lancer (Kinetic bulwark): a heavy, broad-shouldered knight in crimson plate edged in brushed steel,
/// under a rounded steel close helm with a crimson brow band and twin orange-white visor lines, looking straight out.
/// A giant crimson horseshoe electromagnet mounted on a gunmetal back pylon centres behind his head with solid orange
/// coil drums and steel pole tips aimed forward. His right fist raises a gunmetal-and-steel mag-lance forward toward
/// the enemy while his left fist braces at his side. The elite adds armoured coil collars, thicker plate with a steel
/// plackart, heavier pauldrons, rerebraces, heavier sabatons, and a winged ringed mag-lance; the champion crowns the
/// magnet arch with a centred crimson-and-orange vector fin and upgrades to a triple-coiled glowing-tipped
/// rail-lance.
/// </summary>
public static partial class Designs
{
    private static UnitBuild GravityAnchor(Tier tier)
    {
        bool elite = tier >= Tier.Elite;
        float girth = elite ? 1.15f : 1f;
        var u = new UnitBuild(Ual, UnitFaction.Kinetic)
            .Standing("Sword_Idle", 0.3f)
            .Body(["head"], ("M_Main", MaterialSlot.Gunmetal), ("M_Joints", MaterialSlot.Gunmetal))
            .Paint(MaterialSlot.Armor, [.. Hands.Of("hand.L"), .. Hands.Of("hand.R")])
            .Bones(1.08f * girth, 1f, "spine.001", "spine.002", "spine.003")
            .Bones(1.08f, 1.50f, "shoulder.L", "shoulder.R")
            .Bones(1.20f * girth, 1f, "upper_arm.L", "upper_arm.R", "forearm.L", "forearm.R")
            .Bones(1.2f * girth, 1f, "thigh.L", "thigh.R", "shin.L", "shin.R")
            .Bones(1.15f, 1.12f, "hand.L", "hand.R")
            .Bones(1.44f, 1.15f, [.. Hands.Digits("hand.L"), .. Hands.Digits("hand.R")])
            .Style(MaterialSlot.Plate, Dulled("#c8ccd4", 0.22f))
            .Style(MaterialSlot.Trim, Dulled("#ee9a3a"))
            .Scaled(tier.Size() * 1.08f);
        ChestSquare.Level(u);
        TokenStance.Square(u, headOn: true);
        AnchorStance(u);
        Hands.Curl(u, "hand.L", 75f);
        AttachAnchorGear(u, tier, elite);
        return u;
    }

    private static void AttachAnchorGear(UnitBuild u, Tier tier, bool elite)
    {
        u.With(new GearCrestHelm { CrestSize = 0f, Metal = MaterialSlot.Plate, Brow = false,
                Visor = MaterialSlot.Abyss, VisorReach = 0.52f },
            Faces.PilotVisor(),
            new Breastplate { Plate = MaterialSlot.Armor, Trim = MaterialSlot.Trim, Width = 1.24f, Keel = null,
                Plackart = elite ? MaterialSlot.Plate : null },
            new PlatePauldrons { Offset = new(0.032f, -0.015f, 0f), Plate = MaterialSlot.Armor, Trim = MaterialSlot.Plate, Lames = elite ? 2 : 1,
                Size = elite ? 0.96f : 0.90f },
            new Gauntlets { Plate = MaterialSlot.Armor, Trim = MaterialSlot.Plate, ClosedCuff = true },
            new Tassets { Plate = MaterialSlot.Armor, Trim = MaterialSlot.Plate, Tabard = MaterialSlot.Cloth },
            new Greaves { Plate = MaterialSlot.Armor, Trim = MaterialSlot.Plate, Knee = MaterialSlot.Plate,
                Pointed = true, Sabatons = elite ? 1.25f : 1f },
            AnchorMagnet(tier),
            AnchorLance(tier));
        if (elite) u.With(new Rerebraces { Plate = MaterialSlot.Armor, Trim = MaterialSlot.Plate });
    }

    private static void AnchorStance(UnitBuild u)
    {
        Posing.Mirror(u, ".R", "spine.003", "shoulder");
        Reach.Aim(u, "upper_arm.R", "shoulder.R", new Vector3(-0.50f, -0.86f, 0.08f));
        Reach.Aim(u, "forearm.R", "upper_arm.R", new Vector3(-0.50f, 0.08f, 0.86f));
        Reach.Aim(u, "upper_arm.L", "shoulder.L", new Vector3(0.50f, -0.86f, 0.08f));
        Reach.Aim(u, "forearm.L", "upper_arm.L", new Vector3(0.25f, -0.15f, 0.95f));
    }

    private static HorseshoeMagnet AnchorMagnet(Tier tier) => new()
    {
        Shroud = tier >= Tier.Elite ? MaterialSlot.Plate : null,
        Crest = tier == Tier.Champion ? 0.38f : 0f,
    };

    private static MagLance AnchorLance(Tier tier) => tier switch
    {
        Tier.Standard => new MagLance(),
        Tier.Elite => new MagLance { Above = 0.84f, HeadRadius = 0.088f, HeadLength = 0.29f, Coils = 2,
            Fins = MaterialSlot.Armor },
        _ => new MagLance { Above = 1.12f, HeadRadius = 0.104f, HeadLength = 0.38f, Coils = 3,
            Fins = MaterialSlot.Plate, TipGlow = MaterialSlot.Energy },
    };
}
