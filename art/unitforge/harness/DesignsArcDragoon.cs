using System.Numerics;
using AstralBreach.Art.Units.Profile;
using PixelForge.Palette;
using PixelForge.Sdf;
using PixelForge.Shading;

/// <summary>
/// Arc Dragoon: a lean, athletic knight in cobalt plate and white pauldrons under a flat white helm with a burning cyan
/// visor, looking straight out, a blade crest standing on its crown. A giant glaive stands planted beside him in his
/// right fist, a great single-edged steel blade bowing out to a cyan hardlight edge, a navy pennant streaming under its
/// guard; a hex vambrace guard is strapped over his left forearm, and a jump-jet pack with two bell nozzles flares from
/// his back. The elite adds a plackart, larger pauldrons and plated thighs, armours the jet housings and widens the
/// blade over a bigger hex guard; the champion's blade is hardlight throughout, lights its nozzles and flies a white
/// war banner charged with the cobalt hex in place of the pennant.
/// </summary>
public static partial class Designs
{
    private static UnitBuild ArcDragoon(Tier tier)
    {
        bool elite = tier >= Tier.Elite, champion = tier == Tier.Champion;
        float girth = champion ? 1.22f : elite ? 1.15f : 1f;
        var u = new UnitBuild(Ual, UnitFaction.Aegis)
            .Standing("Sword_Idle", 0.3f)
            .Body(["head"], ("M_Main", MaterialSlot.Gunmetal), ("M_Joints", MaterialSlot.Gunmetal))
            .Paint(MaterialSlot.Armor, [.. Hands.Of("hand.L"), .. Hands.Of("hand.R")])
            .Bones(1.04f * girth, 1f, "spine.001", "spine.002", "spine.003")
            .Bones(1.06f, champion ? 1.54f : elite ? 1.50f : 1.46f, "shoulder.L", "shoulder.R")
            .Bones(1.12f * girth, 1f, "upper_arm.L", "upper_arm.R", "forearm.L", "forearm.R")
            .Bones(1.06f * girth, 1f, "thigh.L", "thigh.R", "shin.L", "shin.R")
            .Bones(1.10f, 1.10f, [.. Hands.Of("hand.L"), .. Hands.Of("hand.R")])
            .Style(MaterialSlot.Trim, MutedStyles.Dulled("#deb04c"))
            .Style(MaterialSlot.Gunmetal, SurfaceStyle.Satin(Rgb.FromHex("#3d4658")))
            .Style(MaterialSlot.Crystal, SurfaceStyle.Glow(Rgb.FromHex("#066f80")))
            .Style(MaterialSlot.Stone, Hardlight.Style)
            .Scaled(tier.Size());
        AlignChest(u);
        TokenStance.Square(u, headOn: true);
        DragoonStance(u);
        u.With(DragoonHelm,
            new BladeCrest { Metal = elite ? MaterialSlot.Trim : MaterialSlot.Plate,
                Height = champion ? 0.27f : elite ? 0.21f : 0.12f },
            new Breastplate { Width = champion ? 1.26f : elite ? 1.24f : 1.20f,
                Keel = elite ? MaterialSlot.Trim : null, Trim = MaterialSlot.Trim,
                Plackart = elite ? MaterialSlot.Plate : null },
            new PlatePauldrons { Offset = new(champion ? 0.036f : elite ? 0.032f : 0.028f, -0.016f, 0f),
                Plate = MaterialSlot.Plate, Trim = elite ? MaterialSlot.Trim : MaterialSlot.Gunmetal,
                Lames = champion ? 4 : elite ? 3 : 2,
                Size = champion ? 1.18f : elite ? 1.08f : 0.90f },
            new Rerebraces { Trim = elite ? MaterialSlot.Trim : MaterialSlot.Gunmetal },
            new Gauntlets { Trim = elite ? MaterialSlot.Trim : MaterialSlot.Gunmetal,
                Couter = elite ? MaterialSlot.Plate : null, ClosedCuff = true, HandPlate = false },
            new Tassets { Plate = MaterialSlot.Armor, Trim = elite ? MaterialSlot.Trim : MaterialSlot.Armor,
                Tabard = elite ? MaterialSlot.Cloth : null },
            new Greaves { Trim = elite ? MaterialSlot.Trim : MaterialSlot.Gunmetal,
                Knee = elite ? MaterialSlot.Plate : MaterialSlot.Armor, Pointed = elite,
                Sabatons = champion ? 1.32f : elite ? 1.22f : 1f,
                Girth = champion ? 1.18f : elite ? 1.06f : 1f },
            DragoonJets(tier), DragoonGlaive(tier), DragoonGuard(u, tier));
        if (elite)
        {
            u.With(
                new HelmWings { Plate = MaterialSlot.Plate, Trim = MaterialSlot.Trim,
                    Length = champion ? 0.22f : 0.16f },
                new Cape { Cloth = MaterialSlot.Armor, Trim = MaterialSlot.Trim,
                    Hem = champion ? 0.20f : 0.28f, Flare = champion ? 2.35f : 1.95f });
        }
        if (champion)
        {
            u.With(new HardlightWings { Spine = MaterialSlot.Trim, Feather = MaterialSlot.Stone, Scale = 0.88f });
        }
        return u;
    }

    /// <summary>
    /// The stance: the collarbones squared, the glaive arm out and forward to plant the glaive, the guard arm hanging
    /// forward to match.
    /// </summary>
    private static void DragoonStance(UnitBuild u)
    {
        Posing.Mirror(u, ".R", "spine.003", "shoulder");
        Reach.Aim(u, "upper_arm.R", "shoulder.R", new Vector3(-0.66f, -0.72f, 0.20f));
        Reach.Aim(u, "forearm.R", "upper_arm.R", new Vector3(-0.68f, 0.10f, 0.72f));
        Reach.Aim(u, "upper_arm.L", "shoulder.L", new Vector3(0.66f, -0.72f, 0.18f));
        Reach.Aim(u, "forearm.L", "upper_arm.L", new Vector3(0.64f, 0.08f, 0.76f));
    }

    /// <summary>
    /// The dragoon's helm: a shallow flat-topped white helm, its visor burning cyan in a dark recess, a gunmetal hem.
    /// </summary>
    private static Greathelm DragoonHelm => new()
    {
        Metal = MaterialSlot.Plate, Trim = MaterialSlot.Trim, Flat = true, Dome = 0.8f, Drop = 0.8f, Ridge = false,
            Brow = 0.012f, Tee = false,
        Flare = 0.08f, Visor = 0.05f, VisorSweep = 110f, Slit = MaterialSlot.Abyss, Recess = MaterialSlot.Gunmetal,
            Hem = MaterialSlot.Gunmetal,
        Glare = ("#3ee8ff", "#a8f8ff"),
    };

    /// <summary>
    /// The jump-jet pack, heavier each tier: bare nozzles, armoured housings, then housings with a burst of flame.
    /// </summary>
    private static JumpJetPack DragoonJets(Tier tier) => new()
    {
        Casing = MaterialSlot.Armor, Housing = tier >= Tier.Elite ? MaterialSlot.Plate : null,
        SquareToViewer = true,
        Flare = tier == Tier.Champion ? 0.18f : 0f, Mount = new Vector3(0f, 1.32f, -0.22f), Splay = -9f,
            Rise = 0.30f + (0.07f * (int)tier), Length = 0.22f,
        Size = tier == Tier.Champion ? new Vector3(0.68f, 0.24f, 0.12f)
            : tier >= Tier.Elite ? new Vector3(0.64f, 0.22f, 0.11f)
            : new Vector3(0.56f, 0.2f, 0.1f),
    };

    /// <summary>
    /// The glaive, a step up a tier: a steel blade with a cyan edge under a pennant; a wider one with a bigger hex
    /// guard; then a full hardlight blade under a hex war banner.
    /// </summary>
    private static AegisGlaive DragoonGlaive(Tier tier) => tier switch
    {
        Tier.Champion => new AegisGlaive
        {
            Hand = "hand.R", Aim = Vector3.UnitY, Reach = 1.02f, Breadth = 0.18f, Guard = 0.12f,
                Blade = MaterialSlot.Stone,
            Banner = new PoleBanner { Clear = 0.055f, Width = 0.25f, Height = 0.40f, Cloth = MaterialSlot.Plate,
                Charge = MaterialSlot.Armor },
        },
        Tier.Elite => new AegisGlaive
        {
            Hand = "hand.R", Aim = Vector3.UnitY, Reach = 0.86f, Breadth = 0.15f, Guard = 0.105f,
            Banner = new PoleBanner { Clear = 0.055f, Width = 0.16f, Height = 0.24f, Cloth = MaterialSlot.Cloth, Charge = null },
        },
        _ => new AegisGlaive
        {
            Hand = "hand.R", Aim = Vector3.UnitY, Reach = 0.7f, Breadth = 0.115f,
            Banner = new PoleBanner { Clear = 0.055f, Width = 0.12f, Height = 0.16f, Cloth = MaterialSlot.Cloth, Charge = null },
        },
    };

    /// <summary>
    /// The vambrace guard: a crisp upright white hex strapped over the left forearm facing square to the viewer,
    /// gold-rimmed and larger on elite and champion tiers.
    /// </summary>
    private static HexTarge DragoonGuard(UnitBuild u, Tier tier)
    {
        bool elite = tier >= Tier.Elite;
        return new()
        {
            Arm = "forearm.L", Mount = new Vector3(0.70f, 1.441f, -0.068f), Face = ScreenPlane.Toward(u),
            Pointy = true,
            Radius = tier == Tier.Champion ? 0.255f : elite ? 0.22f : 0.175f,
            Standoff = tier == Tier.Champion ? 0.24f : elite ? 0.22f : 0.20f,
            Board = MaterialSlot.Plate, Rim = elite ? MaterialSlot.Trim : MaterialSlot.Gunmetal,
            RimWidth = elite ? 0.036f : 0.03f, Depth = 0.032f,
        };
    }
}
