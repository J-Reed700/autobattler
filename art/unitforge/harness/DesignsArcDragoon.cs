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
        bool elite = tier >= Tier.Elite;
        float girth = elite ? 1.12f : 1f;
        var u = new UnitBuild(Ual, UnitFaction.Aegis)
            .Standing("Sword_Idle", 0.3f)
            .Body(["head"], ("M_Main", MaterialSlot.Gunmetal), ("M_Joints", MaterialSlot.Gunmetal))
            .Paint(MaterialSlot.Armor, [.. Hands.Of("hand.L"), .. Hands.Of("hand.R")])
            .Bones(1.1f * girth, 1f, "spine.001", "spine.002", "spine.003")
            .Bones(1.12f * girth, 1f, "upper_arm.L", "upper_arm.R", "forearm.L", "forearm.R")
            .Bones(1.04f * girth, 1f, "thigh.L", "thigh.R", "shin.L", "shin.R")
            .Bones(1.08f, 1.08f, [.. Hands.Of("hand.L"), .. Hands.Of("hand.R")])
            .Style(MaterialSlot.Trim, MutedStyles.Dulled("#deb04c"))
            .Style(MaterialSlot.Gunmetal, SurfaceStyle.Satin(Rgb.FromHex("#3d4658")))
            .Style(MaterialSlot.Crystal, SurfaceStyle.Glow(Rgb.FromHex("#066f80")))
            .Style(MaterialSlot.Stone, Hardlight.Style)
            .Scaled(tier.Size());
        TokenStance.Square(u, headOn: true);
        DragoonStance(u);
        u.With(DragoonHelm, new BladeCrest { Metal = MaterialSlot.Plate, Height = 0.12f },
            new Breastplate { Keel = null, Trim = MaterialSlot.Armor, Plackart = elite ? MaterialSlot.Plate : null },
            new PlatePauldrons { Plate = MaterialSlot.Plate, Lames = elite ? 3 : 2,
                Size = tier == Tier.Champion ? 1.2f : elite ? 1.1f : 1f },
            new Rerebraces { Trim = MaterialSlot.Gunmetal }, new Gauntlets { Trim = MaterialSlot.Gunmetal },
            new Tassets { Trim = MaterialSlot.Armor }, new Greaves { Trim = MaterialSlot.Gunmetal,
                Knee = MaterialSlot.Armor, Sabatons = elite ? 1.2f : 1f },
            DragoonJets(tier), DragoonGlaive(tier), DragoonGuard(elite));
        return u;
    }

    /// <summary>
    /// The stance: the collarbones squared, the glaive arm out and forward to plant the glaive, the guard arm hanging
    /// forward to match.
    /// </summary>
    private static void DragoonStance(UnitBuild u)
    {
        Posing.Mirror(u, ".R", "spine.003", "shoulder");
        Reach.Aim(u, "upper_arm.R", "shoulder.R", new Vector3(-0.5f, -0.85f, 0.15f));
        Reach.Aim(u, "forearm.R", "upper_arm.R", new Vector3(-0.35f, 0.1f, 0.93f));
        Reach.Aim(u, "upper_arm.L", "shoulder.L", new Vector3(0.45f, -0.88f, 0.1f));
        Reach.Aim(u, "forearm.L", "upper_arm.L", new Vector3(0.3f, 0.1f, 0.95f));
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
        Flare = tier == Tier.Champion ? 0.16f : 0f, Mount = new Vector3(0f, 1.3f, -0.2f), Splay = -9f,
            Rise = 0.3f + (0.06f * (int)tier), Length = 0.2f,
        Size = tier >= Tier.Elite ? new Vector3(0.62f, 0.22f, 0.11f) : new Vector3(0.56f, 0.2f, 0.1f),
    };

    /// <summary>
    /// The glaive, a step up a tier: a steel blade with a cyan edge under a pennant; a wider one with a bigger hex
    /// guard; then a full hardlight blade under a hex war banner.
    /// </summary>
    private static AegisGlaive DragoonGlaive(Tier tier) => tier switch
    {
        Tier.Champion => new AegisGlaive
        {
            Hand = "hand.R", Aim = new Vector3(-0.04f, 1f, 0f), Reach = 0.95f, Breadth = 0.165f, Guard = 0.11f,
                Blade = MaterialSlot.Stone,
            Banner = new PoleBanner { Width = 0.22f, Height = 0.36f, Cloth = MaterialSlot.Plate,
                Charge = MaterialSlot.Armor },
        },
        Tier.Elite => new AegisGlaive
        {
            Hand = "hand.R", Aim = new Vector3(-0.04f, 1f, 0f), Reach = 0.82f, Breadth = 0.14f, Guard = 0.1f,
            Banner = new PoleBanner { Width = 0.14f, Height = 0.2f, Cloth = MaterialSlot.Cloth, Charge = null },
        },
        _ => new AegisGlaive
        {
            Hand = "hand.R", Aim = new Vector3(-0.04f, 1f, 0f), Reach = 0.7f, Breadth = 0.115f,
            Banner = new PoleBanner { Width = 0.12f, Height = 0.16f, Cloth = MaterialSlot.Cloth, Charge = null },
        },
    };

    /// <summary>
    /// The vambrace guard: a small white hex strapped over the left forearm, gold-rimmed on the elite and up.
    /// </summary>
    private static HexTarge DragoonGuard(bool elite) => new()
    {
        Arm = "forearm.L", Mount = new Vector3(0.7f, 1.441f, -0.068f), Face = new Vector3(0.25f, 0f, 1f),
            Radius = elite ? 0.17f : 0.15f,
        Standoff = 0.1f, Board = MaterialSlot.Plate, Rim = elite ? MaterialSlot.Trim : MaterialSlot.Gunmetal,
            RimWidth = 0.03f, Depth = 0.03f,
    };
}
