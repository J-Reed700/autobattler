using System.Numerics;
using AstralBreach.Art.Units.Profile;
using PixelForge.Palette;
using PixelForge.Sdf;
using PixelForge.Shading;
using static Kit;

/// <summary>
/// Flux Siphon: a slim, slightly hunched Aegis drain technician in a navy cowl and gunmetal rebreather, cobalt apron
/// plates hanging over the legs, carrying a tall glowing glass siphon tank on the back that feeds a three-pronged
/// brass siphon staff visibly gripped in the right fist via a ribbed gunmetal hose, while the off hand grips a glowing
/// conduit focus clear of the torso. Elite adds a four-bar brass cage around the tank, thicker lamellar apron plates
/// with a gunmetal hem, white plated gauntlets and armoured shoulders; champion crowns the tank with five hardlight
/// hex shards.
/// </summary>
public static partial class Designs
{
    private static UnitBuild FluxSiphon(Tier tier)
    {
        bool elite = tier >= Tier.Elite;
        UnitBuild u = SiphonBuild(tier, elite ? 1.08f : 1f);
        var tank = new SiphonTank { Cage = elite ? MaterialSlot.Trim : null };
        u.With(SiphonKit(tank, u, elite));
        u.With(elite ? SiphonEliteArmour() : SiphonStandardArmour());
        if (tier == Tier.Champion) u.With(SiphonCrown(tank, u));
        return u;
    }

    private static UnitBuild SiphonBuild(Tier tier, float girth)
    {
        var u = new UnitBuild(Ual, UnitFaction.Aegis)
            .Standing("Sword_Idle", 0.3f)
            .Body(["head"], ("M_Main", MaterialSlot.Cloth), ("M_Joints", MaterialSlot.Gunmetal))
            .Paint(MaterialSlot.Plate, [.. Hands.Of("hand.L"), .. Hands.Of("hand.R")])
            .Paint(MaterialSlot.Gunmetal, "foot.L", "foot.R", "toe.L", "toe.R")
            .Bones(0.96f * girth, 1f, "spine.001", "spine.002", "spine.003")
            .Bones(1.04f * girth, 1f, "upper_arm.L", "upper_arm.R", "forearm.L", "forearm.R")
            .Bones(0.98f * girth, 1f, "thigh.L", "thigh.R", "shin.L", "shin.R")
            .Bones(1.1f, 1.1f, [.. Hands.Of("hand.L"), .. Hands.Of("hand.R")])
            .Tilt("spine.002", 5f).Tilt("spine.003", 5f)
            .Style(MaterialSlot.Crystal, new SurfaceStyle(
                PaletteRamp.Create(Rgb.FromHex("#1bcce0"), new RampStyle(5, 0.32f, 0.06f, 6f, 1.15f)), 0f, 1f, true))
            .Style(MaterialSlot.Stone, Hardlight.Style)
            .Scaled(0.95f * tier.Size());
        TokenStance.Square(u, knees: 18f, headOn: true);
        SiphonPose(u);
        return u;
    }

    private static IPart[] SiphonKit(SiphonTank tank, UnitBuild u, bool elite) =>
    [
        new DeepCowl { Tail = 0.6f, MantleSweep = 165f, Rim = MaterialSlot.Armor, Hem = MaterialSlot.Armor },
        new RebreatherMask(),
        Faces.Siphon(),
        new ApronPlates { Lamellar = elite },
        new LimbPlate { Span = new(0.05f, 0.85f), Radii = new(0.072f, 0.062f), Plate = MaterialSlot.Gunmetal,
            Rim = MaterialSlot.Armor },
        tank,
        new SiphonClaw { Feed = tank.Outlet(u), ProngLength = elite ? 0.25f : 0.21f, Size = elite ? 1.15f : 1f },
        new ConductorRod
        {
            Hand = "hand.L",
            Aim = new Vector3(0.34f, 0.92f, 0.16f),
            Below = 0.15f,
            Above = 0.17f,
            Coils = 0,
            Node = 0.042f,
            Core = MaterialSlot.Crystal,
        },
    ];

    private static IPart[] SiphonStandardArmour() =>
    [
        new Gauntlets { Sides = Sides.Both, Plate = MaterialSlot.Armor, Trim = MaterialSlot.Armor },
        new PlatePauldrons
        {
            Seat = Seat.On("shoulder.L").Then(At(0f, -0.02f, 0f)),
            Plate = MaterialSlot.Armor,
            Trim = MaterialSlot.Trim,
            Lames = 1,
            Size = 0.78f,
        },
    ];

    private static IPart[] SiphonEliteArmour() =>
    [
        new Gauntlets { Sides = Sides.Both, Plate = MaterialSlot.Plate, Size = 1f, Trim = MaterialSlot.Armor },
        new Rerebraces { Sides = Sides.Both, Plate = MaterialSlot.Armor, Trim = MaterialSlot.Armor },
        new PlatePauldrons
        {
            Seat = Seat.On("shoulder.L").Then(At(0f, -0.02f, 0f)),
            Plate = MaterialSlot.Plate,
            Trim = MaterialSlot.Trim,
            Lames = 1,
            Size = 0.88f,
        },
    ];

    private static HexHalo SiphonCrown(SiphonTank tank, UnitBuild u)
    {
        Vector3 crown = StanceSpace.Unposed(u, "spine.003", tank.Top(u) + new Vector3(0f, 0.03f, 0f));
        return new HexHalo
        {
            Bone = "spine.003",
            Centre = crown,
            Face = new Vector3(0.45f, 0f, 0.9f),
            Count = 5,
            Radius = 0.23f,
            Span = 148f,
            Shard = 0.056f,
            Lean = 22f,
            Upright = true,
            Plate = MaterialSlot.Stone,
            Inlay = null,
            Edge = MaterialSlot.Energy,
            EdgeWidth = 0.018f,
            Band = null,
        };
    }

    private static void SiphonPose(UnitBuild u)
    {
        Posing.Mirror(u, ".R", "spine.003", "shoulder");
        Reach.Aim(u, "upper_arm.R", "shoulder.R", new Vector3(-0.62f, -0.75f, 0.2f));
        Reach.Aim(u, "forearm.R", "upper_arm.R", new Vector3(-0.48f, 0.16f, 0.86f));
        Reach.Aim(u, "upper_arm.L", "shoulder.L", new Vector3(0.75f, -0.64f, 0.15f));
        Reach.Aim(u, "forearm.L", "upper_arm.L", new Vector3(0.72f, 0.15f, 0.68f));
    }
}
