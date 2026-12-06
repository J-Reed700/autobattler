using System.Numerics;
using AstralBreach.Art.Units.Profile;
using PixelForge.Palette;
using PixelForge.Sdf;
using PixelForge.Shading;
using static Kit;
using static MutedStyles;

/// <summary>
/// Korr-9, The Meteoric (Kinetic legendary): a tall, heroic valkyrie in crimson aero-plate striped with orange trim
/// and a dark slate scorched tabard over pointed greaves, under a swept crimson aero-helm with twin glowing visor
/// lines. Four curved steel-and-crimson ablative re-entry petals with blazing lava leading edges fan symmetrically
/// behind her shoulders like an opened drop pod, and her right fist raises an elongated valkyrie broadsword beside
/// her while her left fist braces out. The elite double-layers the petals with crimson inner shells and orange ribs,
/// adds heavier pauldrons, a gunmetal plackart, rerebraces, and a winged fullered broadsword; the champion crowns
/// the aero-helm with a tall triple swept vector fin crest, widens the drop-pod petals, adds a torn scorched
/// mantle, and upgrades to a signature energy-core valkyrie greatsword.
/// </summary>
public static partial class Designs
{
    private static UnitBuild ApexValkyrie(Tier tier)
    {
        bool elite = tier >= Tier.Elite;
        float girth = elite ? 1.12f : 1f;
        var u = new UnitBuild(Ual, UnitFaction.Kinetic)
            .Standing("Sword_Idle", 0.3f)
            .Body(["head"], ("M_Main", MaterialSlot.Gunmetal), ("M_Joints", MaterialSlot.Gunmetal))
            .Paint(MaterialSlot.Armor, "neck", "spine.001", "spine.002", "spine.003", "hand.L", "hand.R")
            .Paint(MaterialSlot.Armor, [.. Hands.Of("hand.L"), .. Hands.Of("hand.R")])
            .Bones(0.88f * girth, 1f, "spine.001", "spine.002", "spine.003")
            .Bones(0.98f * girth, 1f, "upper_arm.L", "upper_arm.R", "forearm.L", "forearm.R")
            .Bones(0.98f * girth, 1.05f, "thigh.L", "thigh.R", "shin.L", "shin.R")
            .Bones(1.14f, 1.14f, [.. Hands.Of("hand.L"), .. Hands.Of("hand.R")])
            .Style(MaterialSlot.Armor, Dulled("#a8423e", 0.16f))
            .Style(MaterialSlot.Plate, Dulled("#c8ccd4", 0.22f))
            .Style(MaterialSlot.Trim, Dulled("#ee9a3a"))
            .Scaled(tier.Size() * 1.06f);
        ChestSquare.Level(u);
        TokenStance.Square(u, headOn: true);
        ValkyrieStance(u);
        Hands.Curl(u, "hand.L", 72f);
        AttachValkyrieGear(u, tier, elite);
        return u;
    }

    private static void AttachValkyrieGear(UnitBuild u, Tier tier, bool elite)
    {
        bool king = tier == Tier.Champion;
        u.With(new GearCrestHelm { CrestSize = 0f, Metal = MaterialSlot.Armor, Crest = MaterialSlot.Armor,
                Visor = MaterialSlot.Abyss, VisorReach = 0.54f },
            Faces.PilotVisor(),
            ValkyrieCrest(tier),
            new Breastplate { Plate = MaterialSlot.Armor, Trim = MaterialSlot.Trim, Width = 1.04f, Keel = null,
                Plackart = elite ? MaterialSlot.Gunmetal : null },
            new PlatePauldrons { Plate = MaterialSlot.Armor, Trim = MaterialSlot.Trim, Lames = elite ? 2 : 1,
                Size = king ? 1.04f : elite ? 0.98f : 0.9f, Tip = 34f },
            new Gauntlets { Plate = MaterialSlot.Armor, Trim = MaterialSlot.Armor, ClosedCuff = true },
            new Tassets { Plate = MaterialSlot.Armor, Trim = MaterialSlot.Trim, Belt = MaterialSlot.Trim, Size = 0.88f,
                Tabard = MaterialSlot.Cloth },
            new Greaves { Plate = MaterialSlot.Armor, Trim = MaterialSlot.Trim, Knee = MaterialSlot.Plate,
                Pointed = true, Sabatons = elite ? 1.2f : 1f },
            new ReEntryPetals { Length = king ? 0.76f : elite ? 0.68f : 0.62f,
                Width = king ? 0.17f : elite ? 0.155f : 0.14f, Layered = elite },
            ValkyrieWeapon(tier));
        if (elite) u.With(new Rerebraces { Plate = MaterialSlot.Armor, Trim = MaterialSlot.Gunmetal });
        if (king) u.With(new Cape { Cloth = MaterialSlot.Cloth, Trim = MaterialSlot.Armor, Collar = false,
            Torn = true, Hem = 0.26f, Flare = 1.6f, Panels = 2 });
    }

    private static void ValkyrieStance(UnitBuild u)
    {
        Posing.Mirror(u, ".R", "spine.003", "shoulder");
        Reach.Aim(u, "upper_arm.R", "shoulder.R", new Vector3(-0.55f, -0.82f, 0.14f));
        Reach.Aim(u, "forearm.R", "upper_arm.R", new Vector3(-0.48f, -0.1f, 0.87f));
        Reach.Aim(u, "upper_arm.L", "shoulder.L", new Vector3(0.55f, -0.82f, 0.14f));
        Reach.Aim(u, "forearm.L", "upper_arm.L", new Vector3(0.65f, -0.18f, 0.74f));
    }

    private static IPart ValkyrieCrest(Tier tier) => tier == Tier.Champion
        ? new FlameBladeCrest { Crown = new Vector3(0f, 1.84f, 0f), Metal = MaterialSlot.Trim, Height = 0.34f,
            Lean = 32f }
        : new BladeCrest { Crown = new Vector3(0f, 1.84f, -0.02f), Metal = MaterialSlot.Armor, Height = 0.12f };

    private static ValkyrieSword ValkyrieWeapon(Tier tier) => tier switch
    {
        Tier.Standard => new ValkyrieSword { Aim = new(-0.48f, 0.85f, 0.22f), Length = 0.82f, Width = 0.044f,
            Below = 0.2f, Quillons = 0.13f },
        Tier.Elite => new ValkyrieSword { Aim = new(-0.48f, 0.85f, 0.22f), Length = 0.94f, Width = 0.052f,
            Below = 0.22f, Quillons = 0.15f, Winged = true, Fuller = MaterialSlot.Armor },
        _ => new ValkyrieSword { Aim = new(-0.48f, 0.85f, 0.22f), Length = 1.06f, Width = 0.062f,
            Below = 0.24f, Quillons = 0.17f, Winged = true, Blade = MaterialSlot.Plate,
            Fuller = MaterialSlot.Trim },
    };
}
