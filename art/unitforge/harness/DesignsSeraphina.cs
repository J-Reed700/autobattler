using System.Numerics;
using AstralBreach.Art.Units.Profile;
using PixelForge.Palette;
using PixelForge.Sdf;
using PixelForge.Shading;
using static Kit;

/// <summary>
/// Seraphina, Solar Vanguard (legendary): a tall, heroic winged Aegis shield-paladin in cobalt plate, navy sun
/// tabard and gold solar gorget under a white closed helm with swept brass brow-wings and a burning cyan visor line,
/// two fans of four hardlight blade-feathers sweeping up behind her, a white sunburst kite shield carried forward on
/// her left forearm and a flame-edged arming sword raised high on her leading right side. Elite adds gilded multi-lame
/// pauldrons, armoured tassets, a plackart, a thicker gold-rimmed kite shield and a longer sword; champion crowns
/// her between the wing roots with an arc of seven hardlight hex shards and a solar greatsword with a gilded fuller
/// and swept crossguard.
/// </summary>
public static partial class Designs
{
    private static UnitBuild SeraphinaSolarVanguard(Tier tier)
    {
        bool elite = tier >= Tier.Elite;
        UnitBuild u = SeraphinaBuild(tier, elite ? 1.12f : 1f);
        u.With(SeraphinaKit(tier, elite));
        if (elite) u.With(SeraphinaEliteArmour);
        if (tier == Tier.Champion) u.With(SeraphinaHalo);
        return u;
    }

    private static UnitBuild SeraphinaBuild(Tier tier, float girth)
    {
        var u = new UnitBuild(Ual, UnitFaction.Aegis)
            .Standing("Sword_Idle", 0.3f)
            .Body(["head"], ("M_Main", MaterialSlot.Gunmetal), ("M_Joints", MaterialSlot.Gunmetal))
            .Paint(MaterialSlot.Armor, [.. Hands.Of("hand.L"), .. Hands.Of("hand.R")])
            .Bones(1.06f * girth, 1.02f, "spine.002", "spine.003")
            .Bones(0.95f * girth, 1f, "spine.001")
            .Bones(1.04f * girth, 1.02f, "upper_arm.L", "upper_arm.R", "forearm.L", "forearm.R")
            .Bones(1.05f * girth, 1.06f, "thigh.L", "thigh.R", "shin.L", "shin.R")
            .Bones(1.08f, 1.08f, [.. Hands.Of("hand.L"), .. Hands.Of("hand.R")])
            .Style(MaterialSlot.Stone, Hardlight.Style)
            .Scaled(1.18f * tier.Size());
        TokenStance.Square(u, knees: 16f, headOn: true);
        SeraphinaPose(u);
        return u;
    }

    private static IPart[] SeraphinaKit(Tier tier, bool elite) =>
    [
        SeraphinaHelm,
        Faces.VisorLine(1.72f),
        new HelmWings(),
        new Breastplate { Keel = null, Trim = MaterialSlot.Gold, Plackart = elite ? MaterialSlot.Armor : null },
        new SolarGorget(),
        new PlatePauldrons
        {
            Plate = MaterialSlot.Plate,
            Trim = MaterialSlot.Gold,
            Lames = elite ? 3 : 2,
            Size = tier == Tier.Champion ? 1.18f : elite ? 1.12f : 0.95f,
        },
        new Gauntlets { Trim = MaterialSlot.Armor, Couter = elite ? MaterialSlot.Armor : null },
        new Tabard
        {
            Top = 1.02f,
            Hem = 0.56f,
            Sweep = 64f,
            Depth = 0.88f,
            Trim = MaterialSlot.Trim,
            Belt = MaterialSlot.Gold,
            Star = false,
        },
        new Greaves { Trim = MaterialSlot.Gold, Knee = MaterialSlot.Armor, Pointed = true,
            Sabatons = elite ? 1.2f : 1f },
        new HardlightWings { Scale = elite ? 1.06f : 1f },
        SeraphinaShield(elite),
        SeraphinaSword(tier),
    ];

    private static IPart[] SeraphinaEliteArmour =>
    [
        new Rerebraces { Trim = MaterialSlot.Gold },
        new Tassets { Size = 0.9f, Trim = MaterialSlot.Gold, Tabard = null },
    ];

    private static HexHalo SeraphinaHalo => new()
    {
        Centre = new Vector3(0f, 1.84f, -0.14f),
        Face = new Vector3(0.45f, 0f, 0.9f),
        Count = 7,
        Radius = 0.31f,
        Span = 114f,
        Shard = 0.056f,
        Lean = 24f,
        Upright = true,
        Plate = MaterialSlot.Stone,
        Inlay = null,
        Edge = MaterialSlot.Energy,
        EdgeWidth = 0.018f,
        Band = null,
    };

    private static void SeraphinaPose(UnitBuild u)
    {
        Posing.Mirror(u, ".R", "spine.003", "shoulder");
        Reach.Aim(u, "upper_arm.L", "shoulder.L", new Vector3(0.42f, -0.85f, 0.28f));
        Reach.Aim(u, "forearm.L", "upper_arm.L", new Vector3(-0.22f, 0.1f, 0.96f));
        Reach.Aim(u, "upper_arm.R", "shoulder.R", new Vector3(-0.55f, -0.78f, 0.25f));
        Reach.Aim(u, "forearm.R", "upper_arm.R", new Vector3(-0.65f, 0.45f, 0.6f));
    }

    private static Greathelm SeraphinaHelm => new()
    {
        Metal = MaterialSlot.Plate,
        Trim = MaterialSlot.Trim,
        Hem = MaterialSlot.Gunmetal,
        Flat = false,
        Dome = 0.92f,
        Drop = 0.9f,
        Ridge = false,
        Tee = false,
        Flare = 0.1f,
        Visor = 0.044f,
        VisorSweep = 88f,
        Recess = MaterialSlot.Gunmetal,
        Slit = MaterialSlot.Abyss,
    };

    private static KiteShield SeraphinaShield(bool elite) => new()
    {
        Width = elite ? 0.52f : 0.46f,
        Height = elite ? 0.94f : 0.86f,
        Depth = elite ? 0.046f : 0.032f,
        Rim = elite ? MaterialSlot.Trim : MaterialSlot.Armor,
        Mount = new Vector3(0.72f, 1.441f, -0.068f),
        Standoff = elite ? 0.15f : 0.13f,
    };

    private static FlameSword SeraphinaSword(Tier tier) => tier switch
    {
        Tier.Champion => new FlameSword
        {
            Length = 0.98f,
            Width = 0.05f,
            Quillons = 0.19f,
            Fittings = MaterialSlot.Gold,
            Fuller = MaterialSlot.Gold,
            SweptGuard = true,
        },
        Tier.Elite => new FlameSword { Length = 0.88f, Width = 0.042f, Quillons = 0.155f,
            Fittings = MaterialSlot.Gold },
        _ => new FlameSword { Length = 0.78f, Width = 0.036f, Quillons = 0.135f, Fittings = MaterialSlot.Trim },
    };
}
