using System.Numerics;
using AstralBreach.Art.Units.Profile;
using PixelForge.Palette;
using PixelForge.Sdf;
using PixelForge.Shading;
using static MutedStyles;

/// <summary>
/// Field Telemetry Tech (Neutral Breach Legion player unit): a field technician in slate coveralls, dark boots and a
/// tool belt, wearing a peaked slate field cap over a full human face, with one fist planted on his hip and the other
/// gripping a giant open-ended steel wrench planted on the ground. A telemetry pack with glowing readouts and a tall
/// whip antenna rides his back. Elite adds a khaki flak vest over the coveralls, steel-grey shoulder pauldrons,
/// armored pack plating, shin guards and a hammer-poll wrench; champion keeps all elite gear, upgrades the wrench
/// poll to brass, and flies a Breach Legion war pennant from the top of the whip antenna.
/// </summary>
public static partial class Designs
{
    private static UnitBuild FluxMechanic(Tier tier)
    {
        bool elite = tier >= Tier.Elite;
        float girth = elite ? 1.12f : 1f;
        var u = new UnitBuild(Ual, UnitFaction.Neutral)
            .Standing("Idle_Loop", 0.3f)
            .Body(["head"], ("M_Main", MaterialSlot.Cloth), ("M_Joints", MaterialSlot.Gunmetal))
            .Paint(MaterialSlot.Gunmetal, [.. Hands.Of("hand.L"), .. Hands.Of("hand.R")])
            .Paint(MaterialSlot.Gunmetal, ["foot.L", "foot.R", "toe.L", "toe.R"])
            .Bones(1.02f * girth, 1f, "spine.001", "spine.002", "spine.003")
            .Bones(1.06f, 1.24f, "shoulder.L", "shoulder.R")
            .Bones(1.06f * girth, 1f, "upper_arm.L", "upper_arm.R", "forearm.L", "forearm.R")
            .Bones(1.08f * girth, 1f, "thigh.L", "thigh.R", "shin.L", "shin.R")
            .Bones(1.1f, 1.1f, [.. Hands.Of("hand.L"), .. Hands.Of("hand.R")])
            .Style(MaterialSlot.Armor, SurfaceStyle.Satin(Rgb.FromHex("#6e7480")))
            .Style(MaterialSlot.Plate, SurfaceStyle.Matte(Rgb.FromHex("#a8a294")))
            .Style(MaterialSlot.Cloth, SurfaceStyle.Matte(Rgb.FromHex("#4a5060")))
            .Style(MaterialSlot.Gunmetal, SurfaceStyle.Satin(Rgb.FromHex("#484e58")))
            .Style(MaterialSlot.Hide, SurfaceStyle.Matte(Rgb.FromHex("#585e6d")))
            .Style(MaterialSlot.Trim, SurfaceStyle.Metal(Rgb.FromHex("#d0a048")))
            .Style(MaterialSlot.Abyss, SurfaceStyle.Matte(Rgb.FromHex("#12151c")))
            .Style(MaterialSlot.Energy, Capped("#7ac8ff"))
            .Glow(Rgb.FromHex("#7ac8ff"))
            .Backdropped(Rgb.FromHex("#161a22"))
            .Scaled(0.95f * tier.Size());
        ChestSquare.Level(u);
        TokenStance.Square(u, knees: 14f, headOn: true);
        MechanicPose(u);
        AttachMechanicGear(u, tier, elite);
        return u;
    }

    private static void AttachMechanicGear(UnitBuild u, Tier tier, bool elite)
    {
        bool king = tier == Tier.Champion;
        AttachMechanicHelm(u, elite, king);
        u.With(
            new ToolBelt { Belt = MaterialSlot.Hide, Buckle = MaterialSlot.Trim, Iron = MaterialSlot.Plate },
            new LimbPlate { Span = new(0.5f, 1.02f), Radii = new(0.066f, 0.06f),
                Plate = MaterialSlot.Gunmetal, Rim = MaterialSlot.Gunmetal },
            MechanicPack(tier),
            new Wrench
            {
                Hand = "hand.L",
                Aim = new Vector3(0.24f, 0.96f, 0.06f),
                Facing = ScreenPlane.Toward(u),
                Jaw = 0.12f + (0.012f * (int)tier),
                Mouth = 25f,
                Metal = MaterialSlot.Plate,
                Band = MaterialSlot.Energy,
                Poll = null,
            });
        if (elite)
        {
            u.With(
                new FlakVest { Girth = 1.02f, Pouches = false, Belt = false, Vest = MaterialSlot.Plate,
                    Gear = MaterialSlot.Gunmetal, Armor = MaterialSlot.Armor },
                new DomePauldrons { Screen = true, Plate = MaterialSlot.Armor, Size = 0.94f },
                new ShinGuards { Plate = MaterialSlot.Armor, Works = MaterialSlot.Gunmetal,
                    Knees = MaterialSlot.Armor, Sweep = 210f, Girth = 1.1f });
        }
    }

    private static void AttachMechanicHelm(UnitBuild u, bool elite, bool king)
    {
        u.With(new Greathelm
        {
            Metal = MaterialSlot.Armor,
            Trim = king ? MaterialSlot.Trim : MaterialSlot.Gunmetal,
            Hem = MaterialSlot.Gunmetal,
            Flat = false,
            Dome = 0.92f,
            Drop = 0.88f,
            Flare = 0.04f,
            Ridge = elite,
            Brow = elite ? 0.012f : 0.006f,
            Tee = false,
            Visor = 0.036f,
            VisorSweep = 104f,
            Slit = MaterialSlot.Abyss,
            Recess = MaterialSlot.Abyss,
            Glare = ("#7ac8ff", "#e8f8ff"),
            Squared = true,
        });
        if (!elite) return;

        Matrix4x4 head = ViewerFrame.On(u, "head", new Vector3(0f, 1.71f, 0f));
        Symmetry.Pair(u, "head", Kit.Cyl(king ? MaterialSlot.Trim : MaterialSlot.Plate, 0.036f, 0.055f, 10)
            .Moved(Kit.Rot(0f, 0f, 90f)), Kit.At(0.128f, -0.005f, -0.005f), head);
        if (king)
        {
            u.With(new BladeCrest { Metal = MaterialSlot.Trim, Height = 0.14f });
        }
    }

    private static TelemetryPack MechanicPack(Tier tier) => new()
    {
        AntennaLength = tier == Tier.Champion ? 0.82f : tier >= Tier.Elite ? 0.76f : 0.7f,
        Armored = tier >= Tier.Elite ? MaterialSlot.Plate : null,
        Banner = tier == Tier.Champion ? new PoleBanner
        {
            Width = 0.22f, Height = 0.34f, Cloth = MaterialSlot.Cloth,
            Bar = MaterialSlot.Trim, Charge = MaterialSlot.Trim,
        } : null,
    };

    private static void MechanicPose(UnitBuild u)
    {
        Posing.Mirror(u, ".R", "spine.003", "shoulder");
        Reach.Aim(u, "upper_arm.L", "shoulder.L", new Vector3(0.62f, -0.74f, 0.18f));
        Reach.Aim(u, "forearm.L", "upper_arm.L", new Vector3(0.46f, -0.76f, 0.42f));
        Reach.Aim(u, "upper_arm.R", "shoulder.R", new Vector3(-0.62f, -0.74f, 0.18f));
        Reach.Aim(u, "forearm.R", "upper_arm.R", new Vector3(-0.24f, -0.82f, 0.50f));
        Hands.Curl(u, "hand.R", 80f);
    }
}
