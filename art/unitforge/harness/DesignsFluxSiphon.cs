using System.Numerics;
using AstralBreach.Art.Units.Profile;
using PixelForge.Palette;
using PixelForge.Sdf;
using PixelForge.Shading;
using static Kit;
using static MutedStyles;

/// <summary>
/// Flux Siphon (<c>flux_siphon</c>, Aegis/Kinetic): a steel-blue and gunmetal industrial siphon automaton with a
/// sleek dark glowing-cyan optical visor robot head, articulated robotic chassis and hip-plate leg-tassets over
/// industrial piston greaves, a symmetrical dorsal twin-coil flux capacitor backpack seated cleanly on its back,
/// a ribbed conduit hose feeding its three-pronged brass Siphon Claw staff in the right hand, and a glowing cyan
/// flux emitter baton in the left hand. Standard carries compact twin cyan capacitor canisters and steel-blue
/// mechanical armor; Elite upgrades to armored twin flux-turbines with cyan conduit hoses, reinforced robot
/// shoulder-plates, and twin emitter prongs; Champion mounts a heavy dorsal tri-core flux reactor framed by a
/// crisp glowing cyan orbital energy-ring behind the chassis and an upgraded master Siphon Claw staff.
/// </summary>
public static partial class Designs
{
    private static UnitBuild FluxSiphon(Tier tier)
    {
        bool elite = tier >= Tier.Elite, king = tier == Tier.Champion;
        float girth = king ? 1.10f : elite ? 1.05f : 1f;
        var u = FluxAutomatonPalette(new UnitBuild(Ual, UnitFaction.Aegis))
            .Standing("Sword_Idle", 0.3f)
            .Body(["head"], ("M_Main", MaterialSlot.Cloth), ("M_Joints", MaterialSlot.Gunmetal))
            .Paint(MaterialSlot.Gunmetal, [.. Hands.Of("hand.L"), .. Hands.Of("hand.R")])
            .Paint(MaterialSlot.Gunmetal, "thigh.L", "thigh.R", "shin.L", "shin.R", "foot.L", "foot.R", "toe.L", "toe.R")
            .Bone("head", 1.08f, 1.08f)
            .Bones(1.04f * girth, 1f, "spine.001", "spine.002", "spine.003")
            .Bones(1.08f * girth, 1f, "upper_arm.L", "upper_arm.R", "forearm.L", "forearm.R")
            .Bones(1.06f * girth, 1f, "thigh.L", "thigh.R", "shin.L", "shin.R")
            .Bones(1.16f, 1.16f, [.. Hands.Of("hand.L"), .. Hands.Of("hand.R")])
            .Scaled(1.02f * tier.Size());
        ChestSquare.Level(u);
        TokenStance.Square(u, knees: 16f, headOn: true);
        SiphonPose(u);
        AttachAutomatonHead(u, elite, king);
        AttachAutomatonChassis(u, girth, elite, king);
        Vector3 hoseOutlet = AttachFluxBackpack(u, elite, king);
        AttachSiphonWeapons(u, hoseOutlet, elite, king);
        return u;
    }

    private static UnitBuild FluxAutomatonPalette(UnitBuild u) => u
        .Style(MaterialSlot.Cloth, SurfaceStyle.Satin(Rgb.FromHex("#1b2638")))
        .Style(MaterialSlot.Armor, TwoTone.Of("#3b6ea6", 0.11f, 0.04f))
        .Style(MaterialSlot.Plate, TwoTone.Of("#6898cc", 0.10f, 0.04f))
        .Style(MaterialSlot.Gunmetal, SurfaceStyle.Satin(Rgb.FromHex("#283242")))
        .Style(MaterialSlot.Trim, SurfaceStyle.Metal(Rgb.FromHex("#d8a244")))
        .Style(MaterialSlot.Gold, SurfaceStyle.Metal(Rgb.FromHex("#ecb854")))
        .Style(MaterialSlot.Abyss, SurfaceStyle.Matte(Rgb.FromHex("#070d16")))
        .Style(MaterialSlot.Crystal, Capped("#22e8ff"))
        .Style(MaterialSlot.Energy, Capped("#38f4ff"))
        .Glow(Rgb.FromHex("#22eeff"))
        .Backdropped(Rgb.FromHex("#0c1c2e"));

    private static void SiphonPose(UnitBuild u)
    {
        Posing.Mirror(u, ".R", "spine.003", "shoulder");
        Reach.Aim(u, "upper_arm.R", "shoulder.R", new Vector3(-0.66f, -0.72f, 0.18f));
        Reach.Aim(u, "forearm.R", "upper_arm.R", new Vector3(-0.50f, 0.16f, 0.84f));
        Reach.Aim(u, "upper_arm.L", "shoulder.L", new Vector3(0.74f, -0.64f, 0.16f));
        Reach.Aim(u, "forearm.L", "upper_arm.L", new Vector3(0.72f, 0.14f, 0.68f));
    }

    private static void AttachAutomatonHead(UnitBuild u, bool elite, bool king)
    {
        u.With(
            new RespiratorHelm
            {
                Metal = MaterialSlot.Armor,
                Trim = elite ? MaterialSlot.Plate : MaterialSlot.Gunmetal,
                Works = MaterialSlot.Gunmetal,
                Opening = MaterialSlot.Abyss,
                Filters = true,
                Ridge = elite,
                Monoeye = false,
            },
            Faces.MechVisor(RespiratorHelm.VisorPoint, "#22eeff", "#ecffff", divided: true));

        Matrix4x4 head = ViewerFrame.On(u, "head", new Vector3(0f, 1.72f, 0f), 0.004f);
        // Mechanical sensor ear-pods & swept telemetry antennae.
        Symmetry.Pair(u, "head", [
            Cyl(MaterialSlot.Gunmetal, 0.030f, 0.070f, 10, 0.006f).Moved(At(0.118f, 0.00f, -0.01f)),
            Ball(MaterialSlot.Energy, 0.018f, 8).Moved(At(0.124f, 0.00f, 0.018f)),
        ], Id, head);
        if (elite)
        {
            float antH = king ? 0.22f : 0.14f;
            Vector3[] ant = [new(0.118f, 0.03f, -0.01f), new(0.138f, 0.03f + (antH * 0.55f), -0.02f),
                new(0.128f, 0.03f + antH, -0.02f)];
            Symmetry.Pair(u, "head", Tube(king ? MaterialSlot.Gold : MaterialSlot.Trim, ant,
                [0.016f, 0.012f, 0.007f], 6), Id, head);
        }
        if (king)
        {
            u.Rigid("head", Box(MaterialSlot.Trim, 0.048f, 0.095f, 0.15f, 0.010f), At(0f, 0.165f, -0.01f) * head);
            u.Rigid("head", Ball(MaterialSlot.Energy, 0.024f, 8), At(0f, 0.172f, 0.068f) * head);
        }
    }

    private static void AttachAutomatonChassis(UnitBuild u, float girth, bool elite, bool king)
    {
        u.With(
            new Cuirass { Plate = MaterialSlot.Armor, Trim = MaterialSlot.Gunmetal,
                Width = 1.04f, Depth = 1.00f, Belt = MaterialSlot.Gunmetal },
            new BoxTassets { Plate = MaterialSlot.Armor, Edge = elite ? MaterialSlot.Plate : MaterialSlot.Gunmetal,
                Belt = MaterialSlot.Gunmetal, Lames = king ? 3 : 2, Width = 1.04f, Offset = 0.014f },
            new PlatePauldrons { Plate = MaterialSlot.Armor, Trim = elite ? MaterialSlot.Trim : MaterialSlot.Gunmetal,
                Lames = king ? 2 : 1, Size = king ? 1.04f : elite ? 0.96f : 0.84f,
                Offset = new Vector3(0.016f, 0.010f, 0.006f) },
            new Gauntlets { Sides = Sides.Both, Plate = MaterialSlot.Armor, Trim = MaterialSlot.Gunmetal,
                Size = elite ? 1.10f : 1.02f, Banded = true, ClosedCuff = true },
            new LimbPlate { Bone = "thigh.L", Span = new(0.14f, 0.86f), Radii = new(0.088f, 0.074f),
                Plate = MaterialSlot.Gunmetal, Rim = MaterialSlot.Armor },
            new LimbPlate { Bone = "shin.L", Span = new(0.08f, 0.88f), Radii = new(0.078f, 0.064f),
                Plate = MaterialSlot.Armor, Rim = MaterialSlot.Gunmetal },
            new Greaves { Plate = MaterialSlot.Armor, Trim = MaterialSlot.Gunmetal, Knee = MaterialSlot.Plate,
                Pointed = false, Sabatons = elite ? 1.14f : 1.06f, Girth = 1.08f });

        // Industrial chest flux-gauge core & riveted brass conduit trim.
        Matrix4x4 chest = Symmetry.ChestFrame(u, 1.30f, 0.210f + ((girth - 1f) * 0.14f), "spine.002");
        u.Rigid("spine.002", Box(MaterialSlot.Gunmetal, 0.20f, 0.18f, 0.044f, 0.012f), chest);
        u.Rigid("spine.002", Torus.Of(king ? MaterialSlot.Gold : MaterialSlot.Trim, 0.064f, 0.016f, 16, 6).Moved(Rot(90f)),
            At(0f, 0f, 0.012f) * chest);
        u.Rigid("spine.002", Ball(MaterialSlot.Energy, 0.048f, 10), At(0f, 0f, 0.020f) * chest);
        if (elite)
        {
            u.With(new Rerebraces { Sides = Sides.Both, Plate = MaterialSlot.Plate, Trim = MaterialSlot.Gunmetal });
        }
    }

    private static Vector3 AttachFluxBackpack(UnitBuild u, bool elite, bool king)
    {
        Matrix4x4 back = Symmetry.ChestFrame(u, 1.38f, -0.17f);
        u.Rigid("spine.003", Box(MaterialSlot.Gunmetal, 0.34f, 0.30f, 0.12f, 0.016f), back);
        u.Rigid("spine.003", Box(MaterialSlot.Armor, 0.26f, 0.22f, 0.135f, 0.014f), back);

        // Symmetrical dorsal twin-coil flux capacitor canisters visibly flanking the upper shoulders.
        float h = king ? 0.42f : elite ? 0.36f : 0.28f;
        float x = king ? 0.30f : elite ? 0.27f : 0.22f;
        float y = king ? 0.22f : elite ? 0.19f : 0.15f;
        float r = king ? 0.062f : elite ? 0.056f : 0.046f;
        Matrix4x4 pod = Rot(0f, 0f, -18f) * At(x, y, -0.02f);
        Symmetry.Pair(u, "spine.003", [
            Cyl(MaterialSlot.Gunmetal, r, h, 12, 0.008f),
            Cyl(MaterialSlot.Energy, r * 1.08f, h * 0.56f, 12, 0.004f),
            Cyl(king ? MaterialSlot.Gold : MaterialSlot.Trim, r * 1.16f, 0.036f, 12, 0.006f).Moved(At(0f, h * 0.44f, 0f)),
            Cyl(king ? MaterialSlot.Gold : MaterialSlot.Trim, r * 1.16f, 0.036f, 12, 0.006f).Moved(At(0f, -h * 0.44f, 0f)),
        ], pod, back);

        if (elite)
        {
            // Armored turbine shrouds & glowing cyan conduit hoses arcing cleanly into the dorsal manifold.
            Symmetry.Pair(u, "spine.003",
                Box(MaterialSlot.Armor, 0.052f, h * 0.62f, 0.088f, 0.010f),
                Rot(0f, 0f, -18f) * At(x + r + 0.02f, y, -0.02f), back);
            Vector3[] hose = [new(x + 0.04f, y + 0.12f, -0.01f), new(x + 0.14f, y - 0.04f, 0.03f), new(0.18f, -0.10f, 0.04f)];
            Symmetry.Pair(u, "spine.003", Tube(MaterialSlot.Energy, hose, 0.018f, 6), Id, back);
        }

        if (king) AttachFluxReactorHalo(u, back);
        Vector3 outletBind = Vector3.Transform(new Vector3(-x, -0.08f, 0.02f), back);
        return StanceSpace.Posed(u, "spine.003", outletBind);
    }

    private static void AttachFluxReactorHalo(UnitBuild u, Matrix4x4 back)
    {
        // Champion heavy dorsal tri-core reactor fin + crisp glowing cyan orbital energy-ring behind chassis.
        u.Rigid("spine.003", Cyl(MaterialSlot.Gunmetal, 0.068f, 0.42f, 12, 0.008f), At(0f, 0.18f, -0.04f) * back);
        u.Rigid("spine.003", Cyl(MaterialSlot.Energy, 0.072f, 0.20f, 12, 0.004f), At(0f, 0.20f, -0.04f) * back);
        Matrix4x4 halo = ViewerFrame.On(u, "spine.003", new Vector3(0f, 1.66f, 0f), 0.22f);
        u.Rigid("spine.003", Torus.Of(MaterialSlot.Energy, 0.42f, 0.028f, 28, 8).Moved(Rot(90f)), halo);
        u.Rigid("spine.003", Torus.Of(MaterialSlot.Plate, 0.36f, 0.016f, 24, 6).Moved(Rot(90f)),
            At(0f, 0f, -0.01f) * halo);
    }

    private static void AttachSiphonWeapons(UnitBuild u, Vector3 hoseOutlet, bool elite, bool king)
    {
        u.With(
            new SiphonClaw
            {
                Hand = "hand.R",
                Aim = new Vector3(-0.22f, 0.96f, 0.16f),
                Feed = hoseOutlet,
                Hose = MaterialSlot.Gunmetal,
                ShaftBelow = 0.44f,
                ShaftAbove = king ? 0.44f : elite ? 0.36f : 0.28f,
                ProngLength = king ? 0.28f : elite ? 0.24f : 0.20f,
                Size = king ? 1.24f : elite ? 1.12f : 1.0f,
                Haft = MaterialSlot.Gunmetal,
                Collar = MaterialSlot.Armor,
                Prongs = king ? MaterialSlot.Gold : MaterialSlot.Trim,
                Core = MaterialSlot.Energy,
            },
            new ConductorRod
            {
                Hand = "hand.L",
                Aim = new Vector3(0.32f, 0.92f, 0.16f),
                Below = 0.16f,
                Above = elite ? 0.22f : 0.18f,
                Coils = elite ? 2 : 1,
                Node = king ? 0.064f : elite ? 0.054f : 0.044f,
                Haft = MaterialSlot.Gunmetal,
                Fittings = king ? MaterialSlot.Gold : MaterialSlot.Trim,
                Collar = MaterialSlot.Armor,
                Core = MaterialSlot.Energy,
                Prongs = elite,
            });
    }
}
