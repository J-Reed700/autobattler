using System.Numerics;
using AstralBreach.Art.Units.Profile;
using PixelForge.Palette;
using PixelForge.Sdf;
using PixelForge.Shading;
using static Kit;
using static MutedStyles;

/// <summary>
/// Chrono-Vector Skirmisher (<c>enemy_vector_skirmisher</c>): an agile light-armored chrono-raider in sleek gunmetal
/// and slate aero-plate with a swept angular cyan visor, dorsal micro-thrusters, and a glowing cyan speed-blade held
/// ready in the right hand. Elite adds angled aero shoulder plates, box tassets, armored thruster housings with cyan
/// exhaust flares, gauntlets, and a longer winged speed-blade; Champion crowns the cyber-helm with a swept amber
/// vector fin, upgrades the dorsal pack to swept delta jet-wings with afterburner plumes, drapes a torn speed-scarf
/// cloak, and wields a full-energy cyan speed-blade.
/// </summary>
public static partial class Designs
{
    private static UnitBuild EnemyVectorSkirmisher(Tier tier)
    {
        bool elite = tier >= Tier.Elite, champion = tier == Tier.Champion;
        float girth = elite ? 1.08f : 1f;
        var u = StyleChronoVector(new UnitBuild(Ual, UnitFaction.Chrono))
            .Standing("Sword_Idle", 0.3f)
            .Body(["head"], ("M_Main", MaterialSlot.Hide), ("M_Joints", MaterialSlot.Gunmetal))
            .Paint(MaterialSlot.Hide, "neck")
            .Paint(MaterialSlot.Plate, [.. Hands.Of("hand.L"), .. Hands.Of("hand.R")])
            .Bones(0.94f * girth, 1f, "spine.001", "spine.002", "spine.003")
            .Bones(0.96f * girth, 1.02f, "upper_arm.L", "upper_arm.R", "forearm.L", "forearm.R")
            .Bones(0.96f * girth, 1.02f, "thigh.L", "thigh.R", "shin.L", "shin.R")
            .Bones(1.12f, 1.12f, [.. Hands.Of("hand.L"), .. Hands.Of("hand.R")])
            .Scaled(0.98f * tier.Size());

        ChestSquare.Level(u);
        TokenStance.Square(u, knees: 18f, headOn: true);
        VectorSkirmisherPose(u);
        AttachVectorSkirmisherKit(u, tier, elite, champion);
        return u;
    }

    private static UnitBuild StyleChronoVector(UnitBuild u) => u
        .Style(MaterialSlot.Hide, SurfaceStyle.Matte(Rgb.FromHex("#202830")))
        .Style(MaterialSlot.Cloth, SurfaceStyle.Matte(Rgb.FromHex("#1a2632")))
        .Style(MaterialSlot.Gunmetal, SurfaceStyle.Satin(Rgb.FromHex("#3c4854")))
        .Style(MaterialSlot.Armor, SurfaceStyle.Satin(Rgb.FromHex("#566c7e")))
        .Style(MaterialSlot.Plate, SurfaceStyle.Satin(Rgb.FromHex("#a8bcc8")))
        .Style(MaterialSlot.Trim, Dulled("#f0a428", 0.08f))
        .Style(MaterialSlot.Abyss, SurfaceStyle.Matte(Rgb.FromHex("#080e14")))
        .Style(MaterialSlot.Energy, Capped("#38f2ff"))
        .Style(MaterialSlot.Lava, Capped("#ffae28"))
        .Style(MaterialSlot.Crystal, Capped("#70ffff"))
        .Glow(Rgb.FromHex("#38f2ff"))
        .Backdropped(Rgb.FromHex("#0d1822"));

    private static void VectorSkirmisherPose(UnitBuild u)
    {
        Posing.Mirror(u, ".R", "spine.003", "shoulder");
        Reach.Aim(u, "upper_arm.R", "shoulder.R", new Vector3(-0.56f, -0.80f, 0.16f));
        Reach.Aim(u, "forearm.R", "upper_arm.R", new Vector3(-0.46f, -0.06f, 0.88f));
        Reach.Aim(u, "upper_arm.L", "shoulder.L", new Vector3(0.56f, -0.80f, 0.16f));
        Reach.Aim(u, "forearm.L", "upper_arm.L", new Vector3(0.58f, -0.14f, 0.78f));
        Hands.Curl(u, "hand.L", 74f);
    }

    private static void AttachVectorSkirmisherKit(UnitBuild u, Tier tier, bool elite, bool champion)
    {
        u.With(
            new CyberHelm
            {
                Armor = MaterialSlot.Armor, Plate = MaterialSlot.Gunmetal,
                Crest = true, Accent = elite ? MaterialSlot.Trim : null,
            },
            Faces.VectorCyberVisor(),
            new Cuirass
            {
                Plate = MaterialSlot.Armor, Trim = MaterialSlot.Trim, Belt = MaterialSlot.Trim, Width = 0.90f,
            },
            new ShinGuards
            {
                Plate = MaterialSlot.Armor, Works = MaterialSlot.Gunmetal,
                Knees = elite ? MaterialSlot.Trim : null, Sweep = 210f, Girth = 1.15f,
            },
            VectorSkirmisherBlade(tier));

        if (champion)
        {
            u.With(
                new DeltaWingPack
                {
                    MountY = 1.36f, Behind = 0.22f, Span = 0.56f, NozzleLength = 0.20f,
                    Wing = MaterialSlot.Armor, Casing = MaterialSlot.Gunmetal, Stripe = MaterialSlot.Trim,
                    Nozzle = MaterialSlot.Gunmetal, Core = MaterialSlot.Energy,
                    RootPlate = MaterialSlot.Plate, Cowl = MaterialSlot.Armor, TipLight = MaterialSlot.Lava,
                    TailFin = 0.22f, Flare = 0.22f,
                },
                new VectorCrest { Metal = MaterialSlot.Trim, Edge = MaterialSlot.Energy, Height = 0.18f },
                new Cape
                {
                    Cloth = MaterialSlot.Cloth, Trim = MaterialSlot.Trim, Collar = false,
                    Hem = 0.36f, Torn = true, Flare = 1.58f,
                });
        }
        else
        {
            u.With(new JumpJetPack
            {
                Mount = new Vector3(0f, 1.34f, -0.18f), Size = new Vector3(0.34f, 0.18f, 0.10f),
                Splay = 22f, Rise = elite ? 0.22f : 0.16f, Length = elite ? 0.24f : 0.19f,
                Casing = MaterialSlot.Armor, Nozzle = MaterialSlot.Gunmetal,
                Housing = elite ? MaterialSlot.Plate : null,
                Core = MaterialSlot.Energy, Cap = MaterialSlot.Trim,
                Flare = elite ? 0.18f : 0.10f, SquareToViewer = true,
            });
        }

        if (!elite) return;
        u.With(
            new PlatePauldrons
            {
                Plate = MaterialSlot.Armor, Trim = MaterialSlot.Trim, Lames = 2,
                Size = champion ? 1.02f : 0.94f, Tip = 34f,
            },
            new Gauntlets { Plate = MaterialSlot.Armor, Trim = MaterialSlot.Trim, ClosedCuff = true },
            new BoxTassets { Plate = MaterialSlot.Gunmetal, Edge = MaterialSlot.Trim, Lames = 1 });
    }

    private static ValkyrieSword VectorSkirmisherBlade(Tier tier) => tier switch
    {
        Tier.Standard => new ValkyrieSword
        {
            Aim = new(-0.46f, 0.86f, 0.20f), Length = 0.78f, Width = 0.044f, Below = 0.18f, Quillons = 0.12f,
            Blade = MaterialSlot.Energy, Fuller = MaterialSlot.Plate, Guard = MaterialSlot.Trim,
            Haft = MaterialSlot.Gunmetal,
        },
        Tier.Elite => new ValkyrieSword
        {
            Aim = new(-0.46f, 0.86f, 0.20f), Length = 0.90f, Width = 0.052f, Below = 0.20f, Quillons = 0.14f,
            Winged = true, Blade = MaterialSlot.Energy, Fuller = MaterialSlot.Lava, Guard = MaterialSlot.Trim,
            Haft = MaterialSlot.Gunmetal,
        },
        _ => new ValkyrieSword
        {
            Aim = new(-0.46f, 0.86f, 0.20f), Length = 1.04f, Width = 0.062f, Below = 0.22f, Quillons = 0.16f,
            Winged = true, Blade = MaterialSlot.Energy, Fuller = MaterialSlot.Lava, Guard = MaterialSlot.Trim,
            Haft = MaterialSlot.Gunmetal,
        },
    };
}
