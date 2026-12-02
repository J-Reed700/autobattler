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
        var head = new HumanHead { Cut = HairCut.Crop };
        var u = new UnitBuild(Ual, UnitFaction.Neutral)
            .Standing("Idle_Loop", 0.3f)
            .Body(["head"], ("M_Main", MaterialSlot.Cloth), ("M_Joints", MaterialSlot.Gunmetal))
            .Paint(MaterialSlot.Skin, [.. Hands.Of("hand.L"), .. Hands.Of("hand.R")])
            .Paint(MaterialSlot.Gunmetal, ["foot.L", "foot.R", "toe.L", "toe.R"])
            .Bones(1.04f * girth, 1f, "spine.001", "spine.002", "spine.003")
            .Bones(1.06f * girth, 1f, "upper_arm.L", "upper_arm.R", "forearm.L", "forearm.R")
            .Bones(1.08f * girth, 1f, "thigh.L", "thigh.R", "shin.L", "shin.R")
            .Bones(1.1f, 1.1f, [.. Hands.Of("hand.L"), .. Hands.Of("hand.R")])
            .Style(MaterialSlot.Skin, HumanHead.Flesh("#c98d68"))
            .Style(MaterialSlot.Hair, SurfaceStyle.Matte(Rgb.FromHex("#3a2820")))
            .Style(MaterialSlot.Armor, SurfaceStyle.Satin(Rgb.FromHex("#6e7480")))
            .Style(MaterialSlot.Plate, SurfaceStyle.Satin(Rgb.FromHex("#b0aca0")))
            .Style(MaterialSlot.Cloth, SurfaceStyle.Matte(Rgb.FromHex("#4a5060")))
            .Style(MaterialSlot.Gunmetal, SurfaceStyle.Satin(Rgb.FromHex("#484e58")))
            .Style(MaterialSlot.Hide, SurfaceStyle.Matte(Rgb.FromHex("#585e6d")))
            .Style(MaterialSlot.Trim, SurfaceStyle.Metal(Rgb.FromHex("#d0a048")))
            .Style(MaterialSlot.Energy, Capped("#7ac8ff"))
            .Glow(Rgb.FromHex("#7ac8ff"))
            .Backdropped(Rgb.FromHex("#161a22"))
            .Scaled(0.95f * tier.Size());
        ChestSquare.Level(u);
        TokenStance.Square(u, knees: 14f, headOn: true);
        MechanicPose(u);
        AttachMechanicGear(u, head, tier, elite);
        return u;
    }

    private static void AttachMechanicGear(UnitBuild u, HumanHead head, Tier tier, bool elite)
    {
        bool king = tier == Tier.Champion;
        u.With(
            head,
            new FieldCap(),
            Faces.Human(head, "#3a2820"),
            new ToolBelt { Belt = MaterialSlot.Hide, Buckle = MaterialSlot.Trim, Iron = MaterialSlot.Plate },
            new LimbPlate { Span = new(0.5f, 1.02f), Radii = new(0.066f, 0.06f),
                Plate = MaterialSlot.Gunmetal, Rim = MaterialSlot.Gunmetal },
            MechanicPack(tier),
            new Wrench
            {
                Hand = "hand.L",
                Aim = new Vector3(0.05f, 1f, 0f),
                Facing = ScreenPlane.Toward(u),
                Jaw = 0.12f + (0.012f * (int)tier),
                Mouth = 25f,
                Metal = MaterialSlot.Plate,
                Band = MaterialSlot.Energy,
                Poll = king ? MaterialSlot.Trim : elite ? MaterialSlot.Armor : null,
            });
        if (elite)
        {
            u.With(
                new FlakVest { Girth = 0.96f, Pouches = false, Belt = false, Armor = MaterialSlot.Armor },
                new DomePauldrons { Seat = Seat.On("shoulder.L"), Plate = MaterialSlot.Armor, Size = 0.92f },
                new ShinGuards { Plate = MaterialSlot.Armor, Works = MaterialSlot.Gunmetal,
                    Knees = MaterialSlot.Armor, Sweep = 210f, Girth = 1.1f });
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
        Reach.Aim(u, "upper_arm.L", "shoulder.L", new Vector3(0.52f, -0.82f, 0.14f));
        Reach.Aim(u, "forearm.L", "upper_arm.L", new Vector3(0.32f, -0.78f, 0.44f));
        Reach.Aim(u, "upper_arm.R", "shoulder.R", new Vector3(-0.55f, -0.75f, -0.25f));
        Reach.Aim(u, "forearm.R", "upper_arm.R", new Vector3(0.58f, -0.7f, 0.4f));
        Hands.Curl(u, "hand.R", 85f);
    }
}
