using System.Numerics;
using AstralBreach.Art.Units.Profile;
using PixelForge.Palette;
using PixelForge.Sdf;
using PixelForge.Shading;
using static Kit;

/// <summary>
/// Arc Conductor (enemy): a gaunt, tall Aegis storm renegade in a tattered navy long coat with bleached grey hems
/// and cobalt shoulder mantle, a white scorched faceplate glowing cyan in its dark visor, a storm crown of five
/// lightning-rod spikes fanning from the hood band, and a spine capacitor cabled to strongly armoured arms gripping
/// twin brass-coiled conductor rods that channel a structured multi-segment lightning arch overhead. Elite adds a
/// heavy cobalt chest plate, layered lamellar skirt armour outside the coat under a buckled waist belt, white
/// layered pauldrons, rerebraces, heavier gunmetal gauntlets, longer brass-coiled rods and an armoured spine
/// capacitor; champion adds a broken ring of six capacitor spheres above the lightning arch.
/// </summary>
public static partial class Designs
{
    private static UnitBuild ArcConductor(Tier tier)
    {
        bool elite = tier >= Tier.Elite;
        float girth = elite ? 1.08f : 1f;
        UnitBuild u = ConductorBuild(tier, girth);
        u.With(ConductorKit(elite, girth));
        u.With(elite ? ConductorEliteKit() : ConductorStandardKit());
        AttachConductorRods(u, elite);
        if (tier == Tier.Champion) u.With(new CapacitorHalo { Radius = 0.63f, Span = 88f, Sphere = 0.054f });
        return u;
    }

    private static UnitBuild ConductorBuild(Tier tier, float girth)
    {
        var u = new UnitBuild(Ual, UnitFaction.Aegis)
            .Standing("Sword_Idle", 0.3f)
            .Body(["head"], ("M_Main", MaterialSlot.Cloth), ("M_Joints", MaterialSlot.Gunmetal))
            .Paint(MaterialSlot.Plate, [.. Hands.Of("hand.L"), .. Hands.Of("hand.R")])
            .Paint(MaterialSlot.Gunmetal, "foot.L", "foot.R", "toe.L", "toe.R")
            .Bones(0.96f * girth, 1f, "spine.001", "spine.002", "spine.003")
            .Bones(1.14f * girth, 1f, "upper_arm.L", "upper_arm.R", "forearm.L", "forearm.R")
            .Bones(0.98f * girth, 1.04f, "thigh.L", "thigh.R", "shin.L", "shin.R")
            .Bones(1.12f, 1.12f, [.. Hands.Of("hand.L"), .. Hands.Of("hand.R")])
            .Style(MaterialSlot.Bone, SurfaceStyle.Matte(Rgb.FromHex("#8c96a6")))
            .Scaled(tier.Size());
        ConductorPose(u);
        return u;
    }

    private static IPart[] ConductorKit(bool elite, float girth) =>
    [
        new DeepCowl
        {
            Tail = 0.65f,
            MantleSweep = 140f,
            ShoulderMantle = MaterialSlot.Armor,
            Rim = MaterialSlot.Armor,
            Hem = MaterialSlot.Armor,
            Band = MaterialSlot.Gunmetal,
        },
        new ConductorMask(),
        Faces.Conductor(),
        new StormCrown { Scale = 0.85f },
        new LongCoat
        {
            Char = MaterialSlot.Bone,
            Opening = elite ? 62f : 16f,
            Kick = 8f,
            Girth = girth,
            Belt = elite ? null : MaterialSlot.Gunmetal,
        },
        new LimbPlate
        {
            Span = new(0.05f, 0.85f),
            Radii = new(0.07f, 0.06f),
            Plate = MaterialSlot.Gunmetal,
            Rim = MaterialSlot.Armor,
        },
        new SpineCapacitor { Armour = elite ? MaterialSlot.Plate : null },
        new Gauntlets
        {
            Sides = Sides.Both,
            Plate = elite ? MaterialSlot.Gunmetal : MaterialSlot.Armor,
            Trim = MaterialSlot.Trim,
            Size = 0.96f,
            Couter = elite ? MaterialSlot.Armor : null,
        },
    ];

    private static IPart[] ConductorStandardKit() =>
    [
        new Rerebraces { Sides = Sides.Both, Plate = MaterialSlot.Armor, Trim = MaterialSlot.Trim },
        new Tabard
        {
            Top = 1.01f,
            Hem = 0.56f,
            Sweep = 56f,
            Depth = 0.86f,
            Cloth = MaterialSlot.Cloth,
            Trim = MaterialSlot.Bone,
            Belt = null,
        },
    ];

    private static IPart[] ConductorEliteKit() =>
    [
        new LimbPlate
        {
            Bone = "upper_arm.L",
            Span = new(0.05f, 0.48f),
            Radii = new(0.088f, 0.082f),
            Plate = MaterialSlot.Plate,
            Rim = MaterialSlot.Trim,
        },
        new Rerebraces { Sides = Sides.Both, Plate = MaterialSlot.Armor, Trim = MaterialSlot.Trim },
        new Cuirass { Plate = MaterialSlot.Armor, Trim = MaterialSlot.Trim, Belt = null },
        new ApronPlates
        {
            Chest = false,
            Lamellar = true,
            Radius = 0.032f,
            Plate = MaterialSlot.Armor,
            Belt = MaterialSlot.Gunmetal,
            Buckle = MaterialSlot.Trim,
        },
    ];

    private static void AttachConductorRods(UnitBuild u, bool elite)
    {
        var rodL = MakeRod(u, 1f, elite);
        var rodR = MakeRod(u, -1f, elite);
        Vector3 tipL = rodL.TipInStance(u, rodL.AttachGrip(u));
        Vector3 tipR = rodR.TipInStance(u, rodR.AttachGrip(u));
        u.With(new ArcBridge { From = tipR, To = tipL, Rise = 0.22f, Beam = elite ? 0.021f : 0.018f });
    }

    private static ConductorRod MakeRod(UnitBuild u, float side, bool elite) => new()
    {
        Hand = side > 0f ? "hand.L" : "hand.R",
        Aim = ScreenPlane.Mirrored(u, side, 0.22f, 0.96f) + (ScreenPlane.Toward(u) * 0.08f),
        Facing = ScreenPlane.Toward(u),
        Below = 0.16f,
        Above = elite ? 0.3f : 0.24f,
        Coils = elite ? 2 : 1,
        Node = elite ? 0.042f : 0.035f,
        Prongs = true,
    };

    private static void ConductorPose(UnitBuild u)
    {
        ChestSquare.Level(u);
        TokenStance.Square(u, knees: 14f, headOn: true);
        Posing.Mirror(u, ".R", "spine.003", "shoulder");
        Vector3 chest = (Limbs.Head(u, "upper_arm.L") + Limbs.Head(u, "upper_arm.R")) / 2f;
        foreach (float side in new[] { 1f, -1f })
        {
            string arm = side > 0f ? ".L" : ".R";
            Vector3 wrist = chest + ScreenPlane.Mirrored(u, side, 0.48f, 0.28f) + (ScreenPlane.Toward(u) * 0.16f);
            Vector3 elbow = ScreenPlane.Mirrored(u, side, 0.44f, -0.22f);
            Limbs.Reach(u, arm, wrist, elbow);
        }
    }
}
