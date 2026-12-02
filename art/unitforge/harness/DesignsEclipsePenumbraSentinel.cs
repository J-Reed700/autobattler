using System.Numerics;
using AstralBreach.Art.Units.Profile;
using PixelForge.Palette;
using PixelForge.Sdf;
using PixelForge.Shading;

/// <summary>
/// Eclipse Penumbra Sentinel (<c>enemy_eclipse_penumbra_sentinel</c>): a proud twilight-silver and eclipse-gold
/// lunar knight armed with a sunburst eclipse kite shield strapped to the right forearm and a tall grounded lunar
/// glaive-halberd planted upright in the left fist.
/// </summary>
public static partial class Designs
{
    private static UnitBuild EclipsePenumbraSentinel(Tier tier)
    {
        bool elite = tier >= Tier.Elite;
        float girth = tier switch { Tier.Standard => 1.04f, Tier.Elite => 1.12f, _ => 1.20f };
        var u = new UnitBuild(Ual, UnitFaction.Eclipse)
            .Standing("Sword_Idle", 0.3f)
            .Body(["head"], ("M_Main", MaterialSlot.Gunmetal), ("M_Joints", MaterialSlot.Cloth))
            .Paint(MaterialSlot.Plate, [.. Hands.Of("hand.L")])
            .Paint(MaterialSlot.Armor, [.. Hands.Of("hand.R")])
            .Bones(1.08f * girth, 1.02f, "spine.001", "spine.002", "spine.003")
            .Bones(1.08f * girth, 1.02f, "upper_arm.L", "upper_arm.R", "forearm.L", "forearm.R")
            .Bones(1.06f * girth, 1.04f, "thigh.L", "thigh.R", "shin.L", "shin.R")
            .Style(MaterialSlot.Armor, SurfaceStyle.Satin(Rgb.FromHex("#564684")))
            .Style(MaterialSlot.Plate, SurfaceStyle.Satin(Rgb.FromHex("#d2d8e6")))
            .Style(MaterialSlot.Trim, MutedStyles.Dulled("#edc052"))
            .Style(MaterialSlot.Cloth, SurfaceStyle.Matte(Rgb.FromHex("#2f1c4b")))
            .Style(MaterialSlot.Gunmetal, SurfaceStyle.Satin(Rgb.FromHex("#353046")))
            .Style(MaterialSlot.Abyss, SurfaceStyle.Matte(Rgb.FromHex("#0c0a14")))
            .Style(MaterialSlot.Energy, Kit.Ember("#cc78ff"))
            .Glow(Rgb.FromHex("#cc78ff"))
            .Scaled(tier.Size());
        PenumbraPose(u);
        AttachPenumbraKit(u, tier, elite);
        return u;
    }

    /// <summary>Aligns chest upright with kite shield on right forearm and glaive in left fist.</summary>
    private static void PenumbraPose(UnitBuild u)
    {
        u.Tilt("spine.001", -6f).Tilt("spine.002", -6f).Tilt("spine.003", -4f);
        AlignChest(u);
        ChestSquare.Level(u);
        TokenStance.Square(u, knees: 14f, headOn: true);
        Posing.Mirror(u, ".R", "spine.003", "shoulder");
        Reach.Aim(u, "upper_arm.R", "shoulder.R", new Vector3(-0.46f, -0.82f, 0.16f));
        Reach.Aim(u, "forearm.R", "upper_arm.R", new Vector3(-0.20f, -0.08f, 0.96f));
        Reach.Aim(u, "upper_arm.L", "shoulder.L", new Vector3(0.72f, -0.64f, 0.12f));
        Reach.Aim(u, "forearm.L", "upper_arm.L", new Vector3(0.54f, 0.06f, 0.80f));
    }

    /// <summary>Equips twilight armor, kite shield, lunar glaive, and tier crowns/cloak.</summary>
    private static void AttachPenumbraKit(UnitBuild u, Tier tier, bool elite)
    {
        AttachPenumbraArmor(u, tier, elite);
        u.With(PenumbraShield(tier, elite), PenumbraGlaive(tier, elite));
        if (elite)
        {
            u.With(new CrescentTiara
            {
                Metal = MaterialSlot.Trim, Band = MaterialSlot.Trim,
                Radius = tier == Tier.Champion ? 0.20f : 0.16f,
            });
        }
        if (tier == Tier.Champion)
        {
            u.With(new Cape
            {
                Cloth = MaterialSlot.Cloth, Trim = MaterialSlot.Trim, Panels = 2, Sweep = 148f,
                Hem = 0.36f,
            });
        }
    }

    /// <summary>Equips silver greathelm, chestplate, shoulder pauldrons, vambrace, tabard, and greaves.</summary>
    private static void AttachPenumbraArmor(UnitBuild u, Tier tier, bool elite) => u.With(
        new Greathelm
        {
            Metal = MaterialSlot.Plate, Trim = MaterialSlot.Trim, Hem = MaterialSlot.Armor,
            Brow = 0.01f, Tee = false, Visor = 0.032f, VisorSweep = 118f,
            Slit = MaterialSlot.Abyss, Glare = ("#cc78ff", "#f6e8ff"), Squared = true,
        },
        new Breastplate
        {
            Plate = MaterialSlot.Plate, Trim = MaterialSlot.Trim, Keel = MaterialSlot.Armor,
            Plackart = elite ? MaterialSlot.Armor : null,
        },
        new PlatePauldrons
        {
            Seat = Seat.On("shoulder.L"), Plate = MaterialSlot.Armor, Trim = MaterialSlot.Trim,
            Lames = elite ? 3 : 2, Size = tier switch { Tier.Standard => 1.02f, Tier.Elite => 1.14f, _ => 1.24f },
            Tip = 34f, Droop = 40f,
        },
        new LimbPlate
        {
            Bone = "forearm.L", Span = new(0.14f, 0.82f), Radii = new(0.064f, 0.052f),
            Plate = MaterialSlot.Plate, Rim = MaterialSlot.Trim,
        },
        new Tabard
        {
            Cloth = MaterialSlot.Cloth, Trim = MaterialSlot.Trim, Belt = MaterialSlot.Armor,
            Top = 1.03f, Hem = 0.44f, Star = true, Plated = elite ? MaterialSlot.Plate : null,
        },
        new Greaves
        {
            Plate = MaterialSlot.Plate, Trim = MaterialSlot.Trim, Knee = MaterialSlot.Armor,
            Pointed = true, Sabatons = elite ? 1.15f : 1f,
        });

    /// <summary>Twilight kite shield mounted cleanly on the right forearm facing out toward the camera.</summary>
    private static KiteShield PenumbraShield(Tier tier, bool elite) => new()
    {
        Arm = "forearm.R",
        Mount = new Vector3(-0.68f, 1.441f, -0.068f),
        Face = new Vector3(-0.36f, 0.02f, 1f),
        Width = tier switch { Tier.Standard => 0.48f, Tier.Elite => 0.56f, _ => 0.64f },
        Height = tier switch { Tier.Standard => 0.80f, Tier.Elite => 0.90f, _ => 1.00f },
        Board = MaterialSlot.Armor,
        Rim = MaterialSlot.Trim,
        Rays = MaterialSlot.Plate,
        Boss = elite ? MaterialSlot.Energy : MaterialSlot.Trim,
        RayCount = tier == Tier.Champion ? 10 : 8,
    };

    /// <summary>Tall grounded lunar halberd/glaive scaling in blade reach, breadth, and high Champion banner.</summary>
    private static AegisGlaive PenumbraGlaive(Tier tier, bool elite) => new()
    {
        Hand = "hand.L",
        Aim = new Vector3(0.08f, 1f, 0.06f),
        Length = tier == Tier.Champion ? 0.64f : 0.52f,
        Butt = 1.06f,
        Reach = tier switch { Tier.Standard => 0.54f, Tier.Elite => 0.68f, _ => 0.82f },
        Breadth = tier switch { Tier.Standard => 0.065f, Tier.Elite => 0.082f, _ => 0.098f },
        Guard = elite ? 0.09f : 0.075f,
        Blade = MaterialSlot.Plate,
        Shaft = MaterialSlot.Gunmetal,
        Trim = MaterialSlot.Trim,
        Edge = MaterialSlot.Energy,
        Banner = tier == Tier.Champion
            ? new PoleBanner { Cloth = MaterialSlot.Cloth, Charge = MaterialSlot.Trim, Width = 0.20f, Height = 0.25f }
            : null,
    };
}
