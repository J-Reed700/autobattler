using System.Numerics;
using AstralBreach.Art.Units.Profile;
using PixelForge.Palette;
using PixelForge.Sdf;
using PixelForge.Shading;

/// <summary>
/// Commander Vaelis: the Aegis knight-commander, slim in cobalt plate under a steel great-helm with a gold rim, a
/// flared cheek line, a single white visor line, looking straight out, and a brass blade crest, a navy cape split in
/// two panels at her back, a conduit staff planted out at her right side with a glowing core caged in white prongs, her
/// left fist held out, and three hardlight hex shield plates rimmed in glowing cyan hovering over her at ten, twelve
/// and two o'clock. The elite adds bigger pauldrons with a third lame, gilt-edged rerebraces, a fuller cape, a plackart
/// and heavier sabatons, and her staff gets gilt prongs round a bigger core over an armoured sleeve. The champion keeps
/// all three plates and the crest and adds a crown of brass hex blades round the helm, a gilt hex ring round a bigger
/// core still, and a floor-length mantle of three panels.
/// </summary>
public static partial class Designs
{
    private static UnitBuild CommanderVaelis(Tier tier)
    {
        bool elite = tier >= Tier.Elite, champion = tier == Tier.Champion;
        float girth = elite ? 1.15f : 1f;
        var u = new UnitBuild(Ual, UnitFaction.Aegis)
            .Standing("Sword_Idle", 0.3f)
            .Body(["head"], ("M_Main", MaterialSlot.Gunmetal), ("M_Joints", MaterialSlot.Gunmetal))
            .Paint(MaterialSlot.Armor, [.. Hands.Of("hand.L"), .. Hands.Of("hand.R")])
            .Bones(0.98f * girth, 1f, "spine.001", "spine.002", "spine.003")
            .Bones(girth, 1f, "upper_arm.L", "upper_arm.R", "forearm.L", "forearm.R")
            .Bones(girth, 1.04f, "thigh.L", "thigh.R", "shin.L", "shin.R")
            .Bones(1.05f, 1.05f, [.. Hands.Of("hand.L"), .. Hands.Of("hand.R")])
            .Tilt("hand.L", 0f, 0f, 50f)
            .Style(MaterialSlot.Stone, Hardlight.Style)
            .Style(MaterialSlot.Bone, SurfaceStyle.Metal(Rgb.FromHex("#9aa6ba")))
            .Scaled(tier.Size());
        TokenStance.Square(u, headOn: true);
        VaelisCommand(u);
        Hands.Curl(u, "hand.L", 60f);
        u.With(new Greathelm { Metal = MaterialSlot.Bone, Hem = MaterialSlot.Trim, Flare = 0.12f, Tee = false, Ridge = false, Recess = MaterialSlot.Gunmetal, Slit = MaterialSlot.Energy, VisorSweep = 84f }, new Breastplate { Keel = null, Plackart = elite ? MaterialSlot.Armor : null },
            new PlatePauldrons { Lames = elite ? 3 : 2, Size = tier == Tier.Champion ? 1.12f : elite ? 1.1f : 0.9f }, new Gauntlets { Trim = MaterialSlot.Armor }, new Tassets { Size = 0.9f },
            new Greaves { Sabatons = elite ? 1.25f : 1f }, new Cape { Hem = champion ? 0.2f : 0.3f, Flare = champion ? 1.9f : elite ? 1.6f : 1.3f, Panels = champion ? 3 : 2 },
            VaelisStaff(tier), HoverPlates,
            new BladeCrest { Height = 0.1f });
        if (elite) u.With(new Rerebraces { Trim = MaterialSlot.Trim });
        if (champion) u.With(VaelisCrown);
        return u;
    }

    /// <summary>
    /// The command pose: the collarbones squared, the staff fist out at her right side at hip height, the left fist
    /// held out ahead of her to the left.
    /// </summary>
    private static void VaelisCommand(UnitBuild u)
    {
        Posing.Mirror(u, ".R", "spine.003", "shoulder");
        Reach.Aim(u, "upper_arm.R", "shoulder.R", new Vector3(-0.55f, -0.83f, 0f));
        Reach.Aim(u, "forearm.R", "upper_arm.R", new Vector3(-0.9f, -0.1f, 0.42f));
        Reach.Aim(u, "upper_arm.L", "shoulder.L", new Vector3(0.55f, -0.83f, 0.1f));
        Reach.Aim(u, "forearm.L", "upper_arm.L", new Vector3(0.8f, 0.1f, 0.6f));
    }

    /// <summary>
    /// The conduit staff, grander each tier: a pylon of white prongs; gilt prongs round a bigger core over an armoured
    /// sleeve; then a gilt hex ring floating round a bigger core still.
    /// </summary>
    private static ConduitStaff VaelisStaff(Tier tier) => new()
    {
        Length = 1.85f, Core = 0.13f + (0.025f * (int)tier), Prongs = tier >= Tier.Elite ? MaterialSlot.Trim : MaterialSlot.Plate, Sleeve = tier >= Tier.Elite ? MaterialSlot.Armor : null, Ring = tier == Tier.Champion ? MaterialSlot.Trim : null,
    };

    /// <summary>
    /// The hover plates, the same on every tier: hexes of hardlight rimmed in glowing cyan, standing upright at ten,
    /// twelve and two o'clock high over her shoulders, leaning back a little, clear of the crown and the staff head.
    /// </summary>
    private static HexHalo HoverPlates => new()
    {
        Bone = "spine.003", Centre = new Vector3(-0.1f, 1.6f, -0.15f), Face = new Vector3(0.45f, 0f, 0.9f), Count = 3,
        Span = 92f, Radius = 0.58f, Shard = 0.14f, Lean = 32f, Upright = true, Plate = MaterialSlot.Stone, Edge = MaterialSlot.Energy, EdgeWidth = 0.03f, Inlay = null,
    };

    /// <summary>
    /// The champion's crown over the crest: five tall brass hex blades on a brass band, rooted round the helm at brow
    /// height so they frame its dome, the middle one tallest.
    /// </summary>
    private static HexHalo VaelisCrown => new()
    {
        Centre = new Vector3(0f, 1.58f, -0.02f), Face = new Vector3(0.45f, 0f, 0.9f), Count = 5, Radius = 0.17f, Span = 76f, Shard = 0.036f, Stretch = 5f, Falloff = 0.35f,
        Plate = MaterialSlot.Trim, Edge = null, Inlay = null, Band = MaterialSlot.Trim,
    };
}
