using System.Numerics;
using AstralBreach.Art.Units.Profile;
using PixelForge.Palette;
using PixelForge.Sdf;
using PixelForge.Shading;
using static Kit;

/// <summary>
/// Crucible Engineer (Forge): a burly, ginger-bearded engineer in a lamp-fronted hard hat and a plain bronze rig with
/// an iron collar, sleeves rolled over bare forearms, feet set wide, one fist on his hip and a giant open-ended wrench
/// planted at his other side. A jib crane rises off his back behind his near shoulder: a mast standing clear
/// above his head and a jib out over the shoulder, braced by a strut, a pulley at its tip, hanging an anvil with a
/// glowing weld seam on a chain beside his head, never over it; the crane's housing sits low on his back, so its iron
/// cap stays clear of the hat. The wrench is steel, as dark iron vanished against the board. It changes at every tier:
/// plain; then a hammer-wrench with an iron poll standing out of its head and a gold band, with an iron belly plate,
/// bronze shoulder pauldrons, a brass-rimmed bracer and a heavier crane; then the same hammer-wrench larger in gold,
/// heavier pauldrons, a gold hard hat and a crown of gold stars welded atop the gilded anvil face.
/// </summary>
public static partial class Designs
{
    private static UnitBuild CrucibleEngineer(Tier tier)
    {
        var head = new HumanHead { Beard = BeardCut.Full, Cut = HairCut.Crop };
        var u = new UnitBuild(Ual, UnitFaction.Forge)
            .Standing("Idle_Loop", 0.3f)
            .Body(["head"], ("M_Main", MaterialSlot.Cloth), ("M_Joints", MaterialSlot.Gunmetal))
            .Paint(MaterialSlot.Skin, ["forearm.L", "forearm.R", .. Hands.Of("hand.L"), .. Hands.Of("hand.R")])
            .Paint(MaterialSlot.Bone, "foot.L", "foot.R", "toe.L", "toe.R")
            .Bone("head", 1.08f, 1.08f)
            .Bones(1.3f, 0.95f, "thigh.L", "thigh.R", "shin.L", "shin.R")
            .Bones(1.3f, 1f, "upper_arm.L", "upper_arm.R", "forearm.L", "forearm.R")
            .Bone("spine.001", 1.08f, 1f).Bone("spine.002", 1.18f, 1f).Bone("spine.003", 1.28f, 1f)
            .Bones(1.2f, 1.2f, [.. Hands.Of("hand.L"), .. Hands.Of("hand.R")])
            .Style(MaterialSlot.Skin, HumanHead.Flesh("#c98a64"))
            .Style(MaterialSlot.Hair, SurfaceStyle.Matte(Rgb.FromHex("#9a4a22")))
            .Style(MaterialSlot.Cloth, SurfaceStyle.Matte(Rgb.FromHex("#7a2e1e")))
            .Style(MaterialSlot.Hide, SurfaceStyle.Satin(Rgb.FromHex("#80402a")))
            .Style(MaterialSlot.Bone, SurfaceStyle.Matte(Rgb.FromHex("#2e2420")))
            .Style(MaterialSlot.Gunmetal, SurfaceStyle.Satin(Rgb.FromHex("#3e3a3a")))
            .Style(MaterialSlot.Armor, SurfaceStyle.Satin(Rgb.FromHex("#8a5a3c")))
            .Style(MaterialSlot.Plate, SurfaceStyle.Satin(Rgb.FromHex("#6a6460")))
            .Style(MaterialSlot.Trim, new SurfaceStyle(
                PaletteRamp.Create(Rgb.FromHex("#f0b440"), RampStyle.Metal with { HighlightLift = 0.12f }),
                0f, 8f, false))
            .Style(MaterialSlot.Gold, new SurfaceStyle(
                PaletteRamp.Create(Rgb.FromHex("#e0b040"), RampStyle.Metal with { HighlightLift = 0.14f }),
                0f, 8f, false))
            .Style(MaterialSlot.Lava, Kit.Ember("#ff7a1a"))
            .Glow(Rgb.FromHex("#ff8a2a"))
            .Style(MaterialSlot.Energy, Kit.Ember("#ffb050"))
            .Backdropped(Rgb.FromHex("#2a140c"))
            .Scaled(tier.Size());
        TokenStance.Square(u);
        Outfit(u, head, tier);
        return u;
    }

    /// <summary>The engineer's kit: hard hat, rig armour, planted wrench, crane, anvil and tier upgrades.</summary>
    private static void Outfit(UnitBuild u, HumanHead head, Tier tier)
    {
        bool veteran = tier >= Tier.Elite, champion = tier == Tier.Champion;
        Vector3 crown = StanceSpace.Posed(u, "head", new(0, 1.86f, 0));
        float lift = champion ? 0.12f : 0f, drop = champion ? 0.22f : 0.14f;
        float anvilLen = champion ? 0.52f : veteran ? 0.44f : 0.42f;
        var crane = new CraneArm
        {
            Back = new(0, 1.22f, -0.17f), Drop = drop,
            Knee = crown + new Vector3(champion ? 0.24f : 0.22f, 0.1f + lift, -0.24f),
            Tip = crown + new Vector3(champion ? 0.64f : 0.58f, 0.1f + lift, -0.16f),
            Girth = veteran ? 1.35f : 1f, Booms = MaterialSlot.Plate, Bright = MaterialSlot.Armor,
        };
        SquareUp(u);
        u.With(head, Faces.Human(head, "#9a4a22", compact: true),
            new HardHat
            {
                Base = new(0, 1.768f, -0.006f), Brim = 0.026f,
                Metal = champion ? MaterialSlot.Gold : MaterialSlot.Plate,
            },
            new RigHarness { Belly = veteran ? MaterialSlot.Plate : null, Collar = MaterialSlot.Gunmetal },
            new LimbPlate
            {
                Bone = "upper_arm.L", Span = new(0.12f, 0.7f), Radii = new(0.08f, 0.073f),
                Rim = veteran ? MaterialSlot.Trim : null,
            },
            new LimbPlate
            {
                Bone = "forearm.L", Span = new(-0.02f, 0.16f), Radii = new(0.072f, 0.068f),
                Plate = MaterialSlot.Cloth,
            },
            new ToolBelt(),
            new LimbPlate
            {
                Span = new(0.5f, 1.02f), Radii = new(0.066f, 0.06f),
                Plate = MaterialSlot.Bone, Rim = MaterialSlot.Bone,
            },
            EngineerWrench(tier), crane,
            new Anvil
            {
                Hook = crane.Hook, Sling = champion ? 0.2f : 0.12f, Length = anvilLen,
                Horn = new(0.894f, 0, -0.447f), Gilt = champion ? MaterialSlot.Gold : null,
            });
        if (veteran) EngineerVeteranGear(u, champion);
        if (champion) AnvilStarCrown(u, crane.Hook, 0.2f, anvilLen);
    }

    /// <summary>Adds elite/champion bracer and shoulder pauldrons.</summary>
    private static void EngineerVeteranGear(UnitBuild u, bool champion)
    {
        u.With(
            new LimbPlate
            {
                Bone = "forearm.L", Span = new(0.42f, 0.92f), Radii = new(0.064f, 0.056f),
                Rim = MaterialSlot.Trim,
            },
            new PlatePauldrons
            {
                Seat = Seat.On("shoulder.L").Then(Matrix4x4.CreateTranslation(0, -0.035f, 0)),
                Plate = MaterialSlot.Armor, Trim = MaterialSlot.Trim, Lames = champion ? 2 : 1,
                Size = champion ? 1.08f : 0.9f, Tip = 36f,
            });
    }

    /// <summary>
    /// Welds a crown of three gold four-point stars onto the gilded face of the champion's hung anvil.
    /// </summary>
    private static void AnvilStarCrown(UnitBuild u, Vector3 hook, float sling, float length)
    {
        Vector3 horn = new(0.894f, 0, -0.447f);
        Vector3 along = -Vector3.Normalize(horn with { Y = 0 }), side = Vector3.Cross(along, Vector3.UnitY);
        Vector3 foot = hook - (along * 0.09f * length) - new Vector3(0, sling + (0.52f * length), 0);
        var basis = new Matrix4x4(
            along.X, along.Y, along.Z, 0, 0, 1, 0, 0,
            side.X, side.Y, side.Z, 0, foot.X, foot.Y, foot.Z, 1);
        Matrix4x4 at = StanceSpace.Unposed(u, "spine.003", Matrix4x4.CreateScale(length) * basis);
        foreach (var (x, r) in new[] { (-0.19f, 0.16f), (0.09f, 0.22f), (0.35f, 0.16f) })
        {
            u.Rigid("spine.003", Stars.FourPoint(MaterialSlot.Gold, r, 0.05f, 0.34f),
                At(x, 0.51f + (r * 0.5f), 0) * at);
        }
    }

    /// <summary>
    /// The planted wrench: plain steel; a bigger steel hammer-wrench with an iron poll and a gold band on the elite;
    /// larger and all gold on the champion.
    /// </summary>
    private static Wrench EngineerWrench(Tier tier)
    {
        Vector3 aim = new(-0.04f, 1f, 0f);
        return tier switch
        {
            Tier.Champion => new Wrench
            {
                Aim = aim, Jaw = 0.175f, Mouth = -25f,
                Metal = MaterialSlot.Gold, Band = MaterialSlot.Gunmetal, Poll = MaterialSlot.Gold,
            },
            Tier.Elite => new Wrench
            {
                Aim = aim, Jaw = 0.14f, Mouth = -25f,
                Metal = MaterialSlot.Plate, Band = MaterialSlot.Gold, Poll = MaterialSlot.Plate,
            },
            _ => new Wrench { Aim = aim, Jaw = 0.12f, Metal = MaterialSlot.Plate },
        };
    }

    /// <summary>
    /// Plants the engineer: the wrench arm swung out to its planted haft, the near fist on the hip, feet wide.
    /// </summary>
    private static void SquareUp(UnitBuild u)
    {
        Reach.Aim(u, "upper_arm.R", "shoulder.R", new Vector3(-0.5f, -0.85f, 0.12f));
        Reach.Aim(u, "forearm.R", "upper_arm.R", new Vector3(-0.35f, -0.75f, 0.4f));
        Reach.Aim(u, "upper_arm.L", "shoulder.L", new Vector3(0.55f, -0.75f, -0.3f));
        Reach.Aim(u, "forearm.L", "upper_arm.L", new Vector3(-0.62f, -0.67f, 0.39f));
        Hands.Curl(u, "hand.L", 85f);
        foreach (float s in new[] { 1f, -1f })
        {
            string side = s > 0 ? ".L" : ".R";
            Reach.Aim(u, "thigh" + side, "hips", new Vector3(s * 0.24f, -1f, 0.02f));
            Reach.Aim(u, "shin" + side, "thigh" + side, new Vector3(s * 0.1f, -1f, -0.03f));
        }
    }
}
