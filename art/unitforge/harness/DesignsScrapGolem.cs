using System.Numerics;
using AstralBreach.Art.Units.Profile;
using PixelForge.Palette;
using PixelForge.Sdf;
using PixelForge.Shading;
using static Kit;

/// <summary>
/// Scrap Juggernaut (<c>neutral_scrap_golem</c>): a hulking hunched junk golem built from rust-bronze salvage
/// plates and dented iron on symmetrical strider legs, with a dark iron radiator grille head burning orange behind
/// vertical grille bars, a rusted upright boiler pack with twin bent exhaust stacks on its back, a heavy
/// 3-finger mechanical crane claw on its right piston arm, and a curved bulldozer blade striped in gold-and-ink
/// hazard markings cleanly mounted outboard of a mechanical left forearm cuff. Elite reinforces the salvage hull,
/// bolts plow teeth onto a wider bulldozer blade, upgrades the crane claw housing, and scales up the boiler;
/// Champion flies a tattered oxblood forge war banner from a rebar pole rising off the boiler and gilds the blade
/// and carapace ridge.
/// </summary>
public static partial class Designs
{
    private static UnitBuild ScrapJuggernaut(Tier tier)
    {
        bool elite = tier >= Tier.Elite, champion = tier == Tier.Champion;
        float girth = elite ? 1.08f : 1f;
        var u = new UnitBuild(Ual, UnitFaction.Forge)
            .Standing("Sword_Idle", 0.3f)
            .Body(["head"], ("M_Main", MaterialSlot.Gunmetal), ("M_Joints", MaterialSlot.Gunmetal))
            .Paint(MaterialSlot.Gunmetal, [.. Hands.Of("hand.L"), .. Hands.Of("hand.R"), "thigh.L", "thigh.R"])
            .Bones(1.26f * girth, 0.96f, "spine.001", "spine.002", "spine.003")
            .Bones(1.16f * girth, 1.04f, "upper_arm.L", "upper_arm.R", "forearm.L", "forearm.R")
            .Bones(1.22f * girth, 0.96f, "thigh.L", "thigh.R", "shin.L", "shin.R")
            .Bones(1.18f, 1.18f, [.. Hands.Of("hand.L"), .. Hands.Of("hand.R")])
            .Bone("neck", 1.1f, 0.32f)
            .Style(MaterialSlot.Armor, SurfaceStyle.Metal(Rgb.FromHex("#8a5a3c")))
            .Style(MaterialSlot.Plate, SurfaceStyle.Satin(Rgb.FromHex("#6a6460")))
            .Style(MaterialSlot.Trim, SurfaceStyle.Metal(Rgb.FromHex("#f0b440")))
            .Style(MaterialSlot.Gold, SurfaceStyle.Metal(Rgb.FromHex("#e0b040")))
            .Style(MaterialSlot.Cloth, SurfaceStyle.Matte(Rgb.FromHex("#7a2e1e")))
            .Style(MaterialSlot.Gunmetal, SurfaceStyle.Metal(Rgb.FromHex("#3e3a3a")))
            .Style(MaterialSlot.Abyss, SurfaceStyle.Matte(Rgb.FromHex("#0c0a14")))
            .Style(MaterialSlot.Energy, Kit.Ember("#ff8a2a"))
            .Style(MaterialSlot.Lava, Kit.Ember("#ff7a1a"))
            .Glow(Rgb.FromHex("#ff8a2a"))
            .Backdropped(Rgb.FromHex("#2a140c"))
            .Scaled(tier.Size() * 1.32f);
        ChestSquare.Level(u);
        TokenStance.Square(u, knees: 22f, headOn: true);
        ScrapGolemArms(u);
        AttachScrapGolemKit(u, elite, champion);
        return u;
    }

    /// <summary>
    /// Symmetrical shoulder spread with both mechanical arms held clearly outboard of the salvage hull: the right
    /// arm aims the crane claw forward-left, the left arm holds the forearm clear of the torso for the dozer blade.
    /// </summary>
    private static void ScrapGolemArms(UnitBuild u)
    {
        Vector3 chest = (Limbs.Head(u, "upper_arm.L") + Limbs.Head(u, "upper_arm.R")) * 0.5f;
        Vector3 shR = Limbs.Head(u, "upper_arm.R");
        float liftR = ScreenPlane.Lift(u, shR - chest);
        Vector3 clawAt = shR + ScreenPlane.Mirrored(u, -1f, 0.36f, -0.52f + liftR)
            + (ScreenPlane.Toward(u) * 0.24f);
        Limbs.Reach(u, ".R", clawAt, ScreenPlane.Mirrored(u, -1f, 0.54f, -0.18f));
        Hands.Curl(u, "hand.R", 80f);

        Vector3 shL = Limbs.Head(u, "upper_arm.L");
        float liftL = ScreenPlane.Lift(u, shL - chest);
        Vector3 dozerAt = shL + ScreenPlane.Mirrored(u, 1f, 0.38f, -0.62f + liftL)
            + (ScreenPlane.Toward(u) * 0.16f);
        Limbs.Reach(u, ".L", dozerAt, ScreenPlane.Mirrored(u, 1f, 0.56f, -0.18f));
        Hands.Curl(u, "hand.L", 80f);
    }

    private static void AttachScrapGolemKit(UnitBuild u, bool elite, bool champion)
    {
        AttachScrapHullAndHead(u, elite, champion);
        AttachScrapArms(u, elite, champion);
        AttachScrapLegs(u, elite);
        u.With(new BoilerPack { Mount = new Vector3(0f, 1.25f, 0f), Behind = 0.28f, Size = elite ? 1.12f : 1f });
        if (champion)
        {
            u.With(new BackPole
            {
                Mount = new Vector3(-0.04f, 1.48f, -0.28f),
                Lean = new Vector3(-0.08f, 1f, 0f),
                Length = 0.68f,
                Fittings = MaterialSlot.Gold,
                Banner = new PoleBanner
                {
                    Width = 0.25f,
                    Height = 0.34f,
                    Cloth = MaterialSlot.Cloth,
                    Bar = MaterialSlot.Gold,
                    Charge = MaterialSlot.Trim,
                    Emblem =
                    [
                        V(0f, 0.085f), V(0.022f, 0.022f), V(0.085f, 0f), V(0.022f, -0.022f),
                        V(0f, -0.085f), V(-0.022f, -0.022f), V(-0.085f, 0f), V(-0.022f, 0.022f),
                    ],
                },
            });
        }
    }

    private static void AttachScrapHullAndHead(UnitBuild u, bool elite, bool champion)
    {
        Matrix4x4 hull = ViewerFrame.On(u, "spine.002", new Vector3(0f, 1.29f, 0f), 0f);
        u.Rigid("spine.002", Box(MaterialSlot.Armor, 0.42f, 0.36f, 0.34f, 0.034f), hull);
        u.Rigid("spine.002", Box(MaterialSlot.Plate, 0.3f, 0.24f, 0.36f, 0.024f), At(0f, -0.02f, 0.02f) * hull);
        u.Rigid("spine.002", Box(MaterialSlot.Gunmetal, 0.26f, 0.14f, 0.26f, 0.018f), At(0f, -0.2f, 0f) * hull);
        // Hunched upper salvage carapace pitching forward behind the raised radiator head.
        u.Rigid("spine.002", Box(MaterialSlot.Armor, 0.4f, 0.16f, 0.34f, 0.026f),
            Rot(16f, 0f, 0f) * At(0f, 0.16f, -0.04f) * hull);
        u.Rigid("spine.002", Box(MaterialSlot.Trim, 0.42f, 0.036f, 0.35f, 0.008f),
            Rot(16f, 0f, 0f) * At(0f, 0.11f, -0.04f) * hull);

        if (elite)
        {
            foreach (float side in new[] { -1f, 1f })
            {
                u.Rigid("spine.002", Box(MaterialSlot.Plate, 0.11f, 0.24f, 0.36f, 0.02f),
                    Rot(0f, 0f, -side * 8f) * At(side * 0.19f, 0.02f, 0.01f) * hull);
            }
        }
        if (champion)
        {
            u.Rigid("spine.002", Box(MaterialSlot.Gold, 0.3f, 0.048f, 0.26f, 0.01f),
                Rot(16f, 0f, 0f) * At(0f, 0.23f, -0.04f) * hull);
        }

        // Raised radiator grille head projecting forward & upward as the golem's crowning head.
        Seat head = Seat.On("head").Then(At(0f, -0.05f, 0.11f));
        head.Rigid(u, Box(MaterialSlot.Gunmetal, 0.245f, 0.21f, 0.22f, 0.022f), At(0f, 1.68f, 0f));
        head.Rigid(u, Box(MaterialSlot.Armor, 0.255f, 0.05f, 0.235f, 0.012f), At(0f, 1.775f, 0f));
        head.Rigid(u, Cyl(MaterialSlot.Trim, 0.036f, 0.028f, 8), At(0f, 1.81f, 0.04f));
        head.Rigid(u, Box(MaterialSlot.Abyss, 0.215f, 0.094f, 0.05f, 0.006f), At(0f, 1.675f, 0.105f));
        u.With(Faces.RadiatorSlit(new Vector3(0f, 1.675f, 0.132f)) with { Seat = head });
    }

    private static void AttachScrapArms(UnitBuild u, bool elite, bool champion)
    {
        Matrix4x4 shFrame = ViewerFrame.On(u, "spine.003", new Vector3(0f, 1.49f, 0f), 0.04f);
        foreach (float side in new[] { -1f, 1f })
        {
            Matrix4x4 cap = Rot(0f, 0f, -side * 16f) * At(side * 0.29f, 0f, 0f) * shFrame;
            u.Rigid("spine.003", Box(elite ? MaterialSlot.Plate : MaterialSlot.Armor, elite ? 0.19f : 0.16f,
                elite ? 0.16f : 0.13f, elite ? 0.22f : 0.19f, 0.022f), cap);
            u.Rigid("spine.003", Box(MaterialSlot.Trim, elite ? 0.2f : 0.17f, 0.032f, elite ? 0.23f : 0.2f, 0.008f),
                At(0f, -0.055f, 0f) * cap);
        }

        u.With(
            new BulldozerBlade
            {
                Size = champion ? 1.16f : elite ? 1.1f : 1f,
                Teeth = elite ? MaterialSlot.Plate : null,
                Gilt = champion ? MaterialSlot.Gold : null,
            },
            new CraneClaw
            {
                Size = champion ? 1.18f : elite ? 1.1f : 1f,
                Armour = elite ? MaterialSlot.Armor : null,
                Trim = champion ? MaterialSlot.Gold : MaterialSlot.Trim,
            });
    }

    private static void AttachScrapLegs(UnitBuild u, bool elite) => u.With(
        new BoxTassets
        {
            Plate = MaterialSlot.Armor,
            Edge = MaterialSlot.Trim,
            Belt = MaterialSlot.Gunmetal,
            Lames = elite ? 2 : 1,
        },
        new Greaves
        {
            Plate = MaterialSlot.Plate,
            Trim = MaterialSlot.Trim,
            Knee = elite ? MaterialSlot.Armor : MaterialSlot.Gunmetal,
            Pointed = false,
            Sabatons = elite ? 1.25f : 1.1f,
        });
}
