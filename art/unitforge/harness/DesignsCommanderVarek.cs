using System.Numerics;
using AstralBreach.Art.Units.Profile;
using PixelForge.Palette;
using PixelForge.Sdf;
using PixelForge.Shading;
using static Kit;
using static MutedStyles;

/// <summary>
/// Varek, The Kinetic Vanguard (Kinetic commander): a broad, heroic commander in crimson aero-plate edged in steel
/// with an even orange chest V-chevron, wearing a flat-topped crimson close helm capped cleanly inside an orange
/// chevron crown with twin glowing visor lines. A split two-tail slate cape hangs behind him under twin shoulder
/// thrusters with glowing intake mouths, and his right fist raises a chisel-tipped wedge greatsword forward toward
/// the enemy while his left fist braces in a vanguard guard. The elite adds heavier 2-lame pauldrons, a gunmetal
/// plackart, rerebraces, heavier sabatons, and a banded wedge greatsword; the champion expands the chevron crown into
/// three tall swept blades, drops the split cape to the ground, and lights the greatsword's wedge edge.
/// </summary>
public static partial class Designs
{
    private static UnitBuild CommanderVarek(Tier tier)
    {
        bool elite = tier >= Tier.Elite;
        float girth = elite ? 1.14f : 1f;
        var u = new UnitBuild(Ual, UnitFaction.Kinetic)
            .Standing("Sword_Idle", 0.3f)
            .Body(["head"], ("M_Main", MaterialSlot.Cloth), ("M_Joints", MaterialSlot.Gunmetal))
            .Paint(MaterialSlot.Armor, [.. Hands.Of("hand.L"), .. Hands.Of("hand.R")])
            .Bones(1.16f * girth, 1f, "spine.001", "spine.002", "spine.003")
            .Bones(1.18f * girth, 1f, "upper_arm.L", "upper_arm.R", "forearm.L", "forearm.R")
            .Bones(1.12f * girth, 1f, "thigh.L", "thigh.R", "shin.L", "shin.R")
            .Bones(1.12f, 1.12f, [.. Hands.Of("hand.L"), .. Hands.Of("hand.R")])
            .Style(MaterialSlot.Plate, Dulled("#c8ccd4", 0.12f))
            .Style(MaterialSlot.Gunmetal, SurfaceStyle.Satin(Rgb.FromHex("#484c56")))
            .Style(MaterialSlot.Trim, Dulled("#ee9a3a"))
            .Style(MaterialSlot.Lava, Capped("#ff7a3a"))
            .Scaled(tier.Size() * 1.06f);
        TokenStance.Square(u, headOn: true);
        VarekCommand(u);
        Hands.Curl(u, "hand.L", 70f);
        AttachVarekGear(u, tier, elite);
        VarekChestChevron(u);
        return u;
    }

    private static void AttachVarekGear(UnitBuild u, Tier tier, bool elite)
    {
        bool king = tier == Tier.Champion;
        u.With(new GearCrestHelm { CrestSize = 0f, Metal = MaterialSlot.Armor, Brow = false,
                Visor = MaterialSlot.Abyss, VisorReach = 0.54f, Dome = 0.1f },
            Faces.PilotVisor(),
            new ChevronCrown { Centre = new Vector3(0f, 1.756f, 0f), Radius = 0.106f, Plan = new(1f, 1.12f),
                Height = king ? 0.3f : 0.14f, Blades = king ? 3 : 1, Accent = king ? MaterialSlot.Plate : null },
            new Breastplate { Plate = MaterialSlot.Armor, Trim = MaterialSlot.Plate, Keel = null,
                Plackart = elite ? MaterialSlot.Gunmetal : null },
            new PlatePauldrons { Plate = MaterialSlot.Armor, Trim = MaterialSlot.Plate, Lames = elite ? 2 : 1,
                Size = elite ? 1.02f : 0.96f },
            new Gauntlets { Plate = MaterialSlot.Armor, Trim = MaterialSlot.Armor, ClosedCuff = true },
            new Tassets { Plate = MaterialSlot.Armor, Trim = MaterialSlot.Plate, Tabard = MaterialSlot.Cloth },
            new Greaves { Plate = MaterialSlot.Armor, Trim = MaterialSlot.Plate, Knee = MaterialSlot.Plate,
                Pointed = true, Sabatons = elite ? 1.25f : 1f },
            new Cape { Cloth = MaterialSlot.Cloth, Trim = elite ? MaterialSlot.Plate : MaterialSlot.Armor,
                Collar = false, Hem = king ? 0.16f : 0.5f, Flare = king ? 1.75f : elite ? 1.5f : 1.25f,
                Panels = 2 },
            new JumpJetPack { Mount = new Vector3(-0.09f, 1.44f, -0.22f), Casing = MaterialSlot.Armor,
                Nozzle = MaterialSlot.Gunmetal, Splay = -16f, Rise = 0.2f, Length = 0.12f,
                Size = new(0.46f, 0.14f, 0.08f) },
            VarekSword(tier));
        if (elite) u.With(new Rerebraces { Plate = MaterialSlot.Armor, Trim = MaterialSlot.Gunmetal });
    }

    private static void VarekChestChevron(UnitBuild u)
    {
        u.Soft(Tube(MaterialSlot.Lava, [new(-0.072f, 1.4f, 0.18f), new(0f, 1.335f, 0.208f),
            new(0.072f, 1.4f, 0.18f)], 0.015f, 8), Id, "spine.002", "spine.003");
    }

    private static void VarekCommand(UnitBuild u)
    {
        Posing.Mirror(u, ".R", "spine.003", "shoulder");
        Reach.Aim(u, "upper_arm.R", "shoulder.R", new Vector3(-0.48f, -0.84f, 0.2f));
        Reach.Aim(u, "forearm.R", "upper_arm.R", new Vector3(-0.35f, 0.1f, 0.92f));
        Reach.Aim(u, "upper_arm.L", "shoulder.L", new Vector3(0.55f, -0.8f, 0.14f));
        Reach.Aim(u, "forearm.L", "upper_arm.L", new Vector3(0.68f, -0.15f, 0.72f));
    }

    private static WedgeGreatsword VarekSword(Tier tier)
    {
        Vector3 aim = new(-0.78f, 0.62f, 0.28f);
        return tier switch
        {
            Tier.Standard => new WedgeGreatsword { Aim = aim, Length = 0.8f },
            Tier.Elite => new WedgeGreatsword { Aim = aim, Length = 0.92f, TipWidth = 0.135f, Banded = true },
            _ => new WedgeGreatsword { Aim = aim, Length = 1.02f, TipWidth = 0.15f, Banded = true,
                Energised = true },
        };
    }
}
