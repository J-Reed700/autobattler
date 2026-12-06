using System.Numerics;
using AstralBreach.Art.Units.Profile;
using PixelForge.Palette;
using PixelForge.Sdf;
using PixelForge.Shading;

/// <summary>
/// Breach Trooper (Breach Legion enemy): a frontier legionary in slate fatigues and heavy dark boots, wearing a khaki
/// flak vest with front utility pouches, a bedroll strapped across his back, and a steel-grey respirator helmet with
/// twin cheek filter cans and glowing pale-blue goggles looking straight out. A piston-headed breaching maul is held
/// diagonally across his torso at port arms in both fists. Elite adds steel-grey shoulder pauldrons, shin guards, a
/// ballistic chest plackart and a heavier maul head; champion keeps all elite armor, adds a brass-faced maul head and
/// collar, and flies a Breach Legion war banner from a back antenna.
/// </summary>
public static partial class Designs
{
    private static UnitBuild BreachTrooper(Tier tier)
    {
        bool elite = tier >= Tier.Elite;
        float girth = elite ? 1.12f : 1f;
        var u = new UnitBuild(Ual, UnitFaction.Neutral)
            .Standing("Sword_Idle", 0.3f)
            .Body(["head"], ("M_Main", MaterialSlot.Cloth), ("M_Joints", MaterialSlot.Gunmetal))
            .Paint(MaterialSlot.Gunmetal, ["foot.L", "foot.R", "toe.L", "toe.R"])
            .Paint(MaterialSlot.Armor, [.. Hands.Of("hand.L"), .. Hands.Of("hand.R")])
            .Bones(0.96f * (elite ? 1.04f : 1f), 1f, "spine.001", "spine.002", "spine.003")
            .Bones(1.04f, 1.24f, "shoulder.L", "shoulder.R")
            .Bones(1.04f * girth, 1f, "upper_arm.L", "upper_arm.R", "forearm.L", "forearm.R")
            .Bones(1.08f * girth, 1f, "thigh.L", "thigh.R", "shin.L", "shin.R")
            .Bones(1.14f, 1.10f, "hand.L", "hand.R")
            .Bones(1.44f, 1.12f, [.. Hands.Digits("hand.L"), .. Hands.Digits("hand.R")])
            .Style(MaterialSlot.Armor, SurfaceStyle.Satin(Rgb.FromHex("#6e7480")))
            .Style(MaterialSlot.Plate, SurfaceStyle.Matte(Rgb.FromHex("#a8a294")))
            .Style(MaterialSlot.Cloth, SurfaceStyle.Matte(Rgb.FromHex("#4a5060")))
            .Style(MaterialSlot.Gunmetal, SurfaceStyle.Satin(Rgb.FromHex("#40444c")))
            .Style(MaterialSlot.Hide, SurfaceStyle.Matte(Rgb.FromHex("#585e6d")))
            .Style(MaterialSlot.Bone, SurfaceStyle.Satin(Rgb.FromHex("#7c8694")))
            .Style(MaterialSlot.Trim, SurfaceStyle.Metal(Rgb.FromHex("#d0a048")))
            .Style(MaterialSlot.Abyss, SurfaceStyle.Matte(Rgb.FromHex("#12151c")))
            .Style(MaterialSlot.Energy, Kit.Ember("#7ac8ff"))
            .Glow(Rgb.FromHex("#7ac8ff"))
            .Backdropped(Rgb.FromHex("#161a22"))
            .Scaled(tier.Size());
        ChestSquare.Level(u);
        AlignChest(u);
        TokenStance.Square(u, knees: 16f, headOn: true);
        Vector3 across = ScreenPlane.Across(u);
        Reach.Aim(u, "shoulder.L", "spine.003", across + new Vector3(0f, 0.10f, 0f));
        Reach.Aim(u, "shoulder.R", "spine.003", -across + new Vector3(0f, 0.22f, 0f));
        AttachTrooperGear(u, tier, elite, girth, PortArms(u));
        return u;
    }

    private static void AttachTrooperGear(UnitBuild u, Tier tier, bool elite, float girth, Vector3 aim)
    {
        u.With(
            new RespiratorHelm { Ridge = elite, Filters = true },
            Faces.LegionGoggles(),
            new FlakVest { Girth = elite ? 1.02f : 1.00f, Width = elite ? 0.86f : 0.90f,
                Vest = MaterialSlot.Plate, Gear = MaterialSlot.Gunmetal,
                Armor = elite ? MaterialSlot.Armor : null },
            new BedrollPack { Mount = new(0f, 1.32f, -0.22f), Caps = elite ? MaterialSlot.Armor : null },
            new LimbPlate { Span = new(0.5f, 1.02f), Radii = new(0.068f, 0.062f),
                Plate = MaterialSlot.Gunmetal, Rim = MaterialSlot.Gunmetal },
            TrooperMaul(tier, aim));
        if (elite)
        {
            u.With(
                new DomePauldrons { Screen = true, Offset = new(0f, 0.026f, 0f),
                    Plate = MaterialSlot.Armor, Size = 1.06f },
                new ShinGuards { Plate = MaterialSlot.Armor, Works = MaterialSlot.Gunmetal,
                    Knees = MaterialSlot.Armor, Sweep = 210f, Girth = 1.12f });
        }
        if (tier == Tier.Champion) u.With(TrooperBanner());
    }

    private static BackPole TrooperBanner() => new()
    {
        Mount = new Vector3(0.18f, 1.32f, -0.22f),
        Lean = new Vector3(0.08f, 1f, 0f),
        Length = 0.86f,
        Banner = new PoleBanner
        {
            Width = 0.22f, Height = 0.36f, Cloth = MaterialSlot.Cloth,
            Bar = MaterialSlot.Trim, Charge = MaterialSlot.Trim,
        },
    };

    private static BreachingMaul TrooperMaul(Tier tier, Vector3 aim) => tier switch
    {
        Tier.Champion => new BreachingMaul
        {
            Aim = aim, Length = 1.04f, HeadWidth = 0.32f, BlockSize = 0.17f,
            Collar = MaterialSlot.Trim, Band = MaterialSlot.Trim,
        },
        Tier.Elite => new BreachingMaul
        {
            Aim = aim, Length = 1.0f, HeadWidth = 0.29f, BlockSize = 0.155f,
            Collar = MaterialSlot.Armor,
        },
        _ => new BreachingMaul { Aim = aim, Length = 0.94f, HeadWidth = 0.25f, BlockSize = 0.14f },
    };

    private static Vector3 PortArms(UnitBuild u)
    {
        Vector3 chest = (Limbs.Head(u, "upper_arm.L") + Limbs.Head(u, "upper_arm.R")) / 2f;
        Vector3 toward = ScreenPlane.Toward(u);
        Vector3 rear = chest + ScreenPlane.Mirrored(u, 1f, 0.30f, -0.35f) + (toward * 0.22f);
        Vector3 front = chest + ScreenPlane.Mirrored(u, -1f, 0.26f, -0.19f) + (toward * 0.26f);
        Vector3 aim = Vector3.Normalize(front - rear);
        Limbs.Reach(u, ".L", rear, ScreenPlane.Mirrored(u, 1f, 0.45f, -0.55f));
        Limbs.Reach(u, ".R", front, ScreenPlane.Mirrored(u, -1f, 0.45f, -0.55f));
        for (int pass = 0; pass < 3; pass++)
        {
            Vector3 pRear = FistCentre(u, "hand.L", aim);
            Vector3 pFront = FistCentre(u, "hand.R", aim);
            aim = Vector3.Normalize(pFront - pRear);
        }
        return aim;
    }
}
