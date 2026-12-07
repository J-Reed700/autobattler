using System.Numerics;
using AstralBreach.Art.Units.Profile;
using PixelForge.Sdf;
using static Kit;

/// <summary>
/// Chrono-Vector Lancer (<c>enemy_vector_lancer</c>): an armored shock-charge chrono-lancer in gunmetal and slate
/// aero-plate with a swept cyan visor helm, high armored collar, dorsal shock-charge boost cylinders, and a diagonal
/// chrono mag-lance. Standard keeps a sleek light lancer profile with a compact armored dorsal brace; Elite widens
/// the shoulders with 2-lame pauldrons, rerebraces, box tassets, a glowing cyan chest core, upward brow crests, twin
/// vertical shoulder-mounted boost cylinders, and a finned energized mag-lance; Champion ascends to a towering
/// broad-shouldered Arch-Lancer with 3-lame pauldrons, a heavy triple-cell dorsal charge reactor with twin boost
/// stacks, a glowing cyan dorsal crest-arc framing the helm, a torn commander cloak, and a supercharged chrono
/// plasma lance.
/// </summary>
public static partial class Designs
{
    private static UnitBuild EnemyVectorLancer(Tier tier)
    {
        bool elite = tier >= Tier.Elite, champion = tier == Tier.Champion;
        float torsoW = champion ? 1.24f : elite ? 1.14f : 1.02f;
        float limbW = champion ? 1.16f : elite ? 1.10f : 1.00f;
        var u = StyleChronoVector(new UnitBuild(Ual, UnitFaction.Chrono))
            .Standing("Sword_Idle", 0.3f)
            .Body(["head"], ("M_Main", MaterialSlot.Hide), ("M_Joints", MaterialSlot.Gunmetal))
            .Paint(MaterialSlot.Hide, "neck")
            .Paint(MaterialSlot.Plate, [.. Hands.Of("hand.L"), .. Hands.Of("hand.R")])
            .Bones(torsoW, 1.04f, "spine.001", "spine.002", "spine.003")
            .Bones(champion ? 1.18f : elite ? 1.12f : 1.02f, champion ? 1.32f : elite ? 1.22f : 1.04f,
                "shoulder.R", "shoulder.L")
            .Bones(limbW, 1.05f, "upper_arm.L", "upper_arm.R", "forearm.L", "forearm.R")
            .Bones(limbW, 1.04f, "thigh.L", "thigh.R", "shin.L", "shin.R")
            .Bones(1.14f, 1.14f, [.. Hands.Of("hand.L"), .. Hands.Of("hand.R")])
            .Scaled((champion ? 1.04f : elite ? 1.03f : 1.02f) * tier.Size());

        ChestSquare.Level(u);
        TokenStance.Square(u, knees: 16f, headOn: true);
        VectorLancerPose(u, elite, champion);
        AttachVectorLancerKit(u, tier, elite, champion);
        return u;
    }

    private static FaceSet LancerVisorEyes()
    {
        var ink = Stamp.Palette(('G', "#e4ffff"), ('g', "#38f2ff"));
        Vector3 slit = GearCrestHelm.Slit + new Vector3(0f, 0f, -0.008f);
        Stamp eyes = Stamp.Mirrored(ink, 0, "gG.");
        return new FaceSet([new FaceMark(slit, Vector3.UnitZ, eyes, Small: eyes, Skin: MaterialSlot.Abyss, Reach: 0.14f)]);
    }

    private static void VectorLancerPose(UnitBuild u, bool elite, bool champion)
    {
        Posing.Mirror(u, ".R", "spine.003", "shoulder");
        float outR = champion ? 0.62f : elite ? 0.59f : 0.56f;
        float outL = champion ? 0.72f : elite ? 0.66f : 0.58f;
        Reach.Aim(u, "upper_arm.R", "shoulder.R", new Vector3(-outR, -0.76f, 0.20f));
        Reach.Aim(u, "forearm.R", "upper_arm.R", new Vector3(-0.54f, -0.02f, 0.84f));
        Reach.Aim(u, "upper_arm.L", "shoulder.L", new Vector3(outL, -0.74f, 0.14f));
        Reach.Aim(u, "forearm.L", "upper_arm.L", new Vector3(champion ? 0.62f : elite ? 0.58f : 0.52f, -0.18f, 0.76f));
        Hands.Curl(u, "hand.L", 74f);
    }

    private static void AttachVectorLancerKit(UnitBuild u, Tier tier, bool elite, bool champion)
    {
        u.With(
            new GearCrestHelm { CrestSize = 0f, Metal = MaterialSlot.Armor, Crest = MaterialSlot.Trim, Visor = MaterialSlot.Abyss, VisorReach = 0.58f },
            LancerVisorEyes(),
            new Breastplate
            {
                Plate = MaterialSlot.Armor, Trim = MaterialSlot.Trim, Width = champion ? 1.24f : elite ? 1.15f : 1.02f,
                Keel = null, BoldCollar = elite, Plackart = elite ? MaterialSlot.Gunmetal : null, PlackartTrim = elite,
            },
            new PlatePauldrons
            {
                Plate = MaterialSlot.Armor, Trim = MaterialSlot.Trim, Lames = champion ? 3 : elite ? 2 : 1,
                Size = champion ? 1.24f : elite ? 1.10f : 0.90f, Tip = 32f,
                Offset = champion ? new(0.055f, 0.014f, -0.006f) : elite ? new(0.038f, 0.010f, -0.004f) : new(0.012f, 0.004f, 0f),
            },
            new Gauntlets
            {
                Plate = MaterialSlot.Armor, Trim = MaterialSlot.Trim, Size = champion ? 1.18f : elite ? 1.08f : 1.00f,
                Banded = elite, Couter = champion ? MaterialSlot.Trim : null, ClosedCuff = true,
            },
            new Tassets { Plate = MaterialSlot.Gunmetal, Trim = MaterialSlot.Trim, Belt = MaterialSlot.Trim, Size = champion ? 1.02f : elite ? 0.95f : 0.88f, Tabard = MaterialSlot.Cloth },
            new Greaves { Plate = MaterialSlot.Armor, Trim = MaterialSlot.Trim, Knee = champion ? MaterialSlot.Trim : MaterialSlot.Plate, Pointed = true, Sabatons = champion ? 1.26f : elite ? 1.14f : 1f });

        AttachVectorLancerHelm(u, elite, champion);
        AttachVectorLancerCore(u, elite, champion);
        AttachVectorLancerChargeRig(u, elite, champion);
        AttachVectorLancerWeapon(u, tier);
    }

    private static void AttachVectorLancerHelm(UnitBuild u, bool elite, bool champion)
    {
        u.With(
            new VectorCrest
            {
                Metal = champion ? MaterialSlot.Trim : MaterialSlot.Armor,
                Edge = champion ? MaterialSlot.Energy : MaterialSlot.Trim,
                Height = champion ? 0.24f : elite ? 0.16f : 0.11f,
            },
            new HighCollar
            {
                Plate = MaterialSlot.Armor, Trim = MaterialSlot.Trim,
                Height = champion ? 1.63f : elite ? 1.56f : 1.50f,
                Flare = champion ? 1.20f : elite ? 1.12f : 1.04f,
                Width = champion ? 1.16f : elite ? 1.08f : 1.02f,
            });
        if (!elite) return;

        // Compact upright knightly brow-prongs framing the central lancer crest (not horizontal wings).
        Matrix4x4 head = ViewerFrame.On(u, "head", new Vector3(0f, 1.75f, 0f));
        float h = champion ? 0.24f : 0.16f;
        Vector2[] prong = [V(0.072f, 0.01f), V(0.125f, h * 0.45f), V(0.095f, h), V(0.062f, h * 0.55f)];
        Symmetry.Pair(u, "head", Slab(MaterialSlot.Trim, 0.026f, 0.004f, prong), Id, head);
    }

    private static void AttachVectorLancerCore(UnitBuild u, bool elite, bool champion)
    {
        if (!elite) return;
        Matrix4x4 chest = Symmetry.ChestFrame(u, 1.34f, champion ? 0.21f : 0.19f, "spine.002");
        float cw = champion ? 0.115f : 0.088f;
        u.Rigid("spine.002", Slab(MaterialSlot.Trim, 0.034f, 0.005f,
            [V(0f, cw * 1.18f), V(cw, 0f), V(0f, -cw * 1.18f), V(-cw, 0f)]), chest);
        u.Rigid("spine.002", Slab(MaterialSlot.Energy, 0.042f, 0.004f,
            [V(0f, cw * 0.78f), V(cw * 0.66f, 0f), V(0f, -cw * 0.78f), V(-cw * 0.66f, 0f)]), chest);
        u.With(
            new Rerebraces { Plate = MaterialSlot.Armor, Trim = MaterialSlot.Trim },
            new BoxTassets { Plate = MaterialSlot.Gunmetal, Edge = MaterialSlot.Trim, Lames = champion ? 2 : 1, Width = champion ? 1.04f : 0.96f });
        if (!champion) return;
        u.With(new Cape { Cloth = MaterialSlot.Cloth, Trim = MaterialSlot.Trim, Collar = false, Torn = true, Hem = 0.22f, Flare = 1.98f, Panels = 2, BackOffset = 0.04f });
    }

    private static void AttachVectorLancerChargeRig(UnitBuild u, bool elite, bool champion)
    {
        Matrix4x4 frame = ViewerFrame.On(u, "spine.003", new Vector3(0f, 1.42f, 0f), behind: 0.22f);
        float w = champion ? 0.38f : elite ? 0.32f : 0.24f;
        float h = champion ? 0.30f : elite ? 0.24f : 0.18f;
        u.Rigid("spine.003", Box(MaterialSlot.Gunmetal, w, h, 0.12f, 0.014f), frame);
        u.Rigid("spine.003", Box(MaterialSlot.Armor, w * 0.86f, h * 0.56f, 0.132f, 0.010f), At(0f, h * 0.16f, 0f) * frame);
        u.Rigid("spine.003", Box(MaterialSlot.Trim, w * 0.90f, 0.040f, 0.140f, 0.006f), At(0f, h * 0.42f, 0f) * frame);

        if (!elite)
        {
            // T1: compact armored dorsal brace with twin tucked vertical vents.
            Symmetry.Pair(u, "spine.003", [
                Cyl(MaterialSlot.Armor, 0.036f, 0.16f, 10),
                Cyl(MaterialSlot.Trim, 0.042f, 0.026f, 10).Moved(At(0f, 0.06f, 0f)),
            ], At(0.14f, 0.02f, -0.01f), frame);
            return;
        }

        // T2 & T3: twin heavy vertical shoulder-mounted boost cylinders (shock-absorber exhaust stacks, NOT wings).
        float stackX = champion ? 0.29f : 0.25f;
        float stackR = champion ? 0.064f : 0.054f;
        float stackH = champion ? 0.40f : 0.32f;
        Symmetry.Pair(u, "spine.003", [
            Cyl(MaterialSlot.Gunmetal, stackR, stackH, 10),
            Cyl(MaterialSlot.Energy, stackR * 0.92f, stackH * 0.26f, 10).Moved(At(0f, stackH * 0.20f, 0f)),
            Cyl(MaterialSlot.Armor, stackR * 1.12f, stackH * 0.30f, 10).Moved(At(0f, -stackH * 0.08f, 0f)),
            Cyl(MaterialSlot.Trim, stackR * 1.18f, 0.034f, 10).Moved(At(0f, stackH * 0.44f, 0f)),
            Cyl(MaterialSlot.Trim, stackR * 1.18f, 0.034f, 10).Moved(At(0f, -stackH * 0.36f, 0f)),
            Cyl(MaterialSlot.Energy, stackR * 0.82f, 0.030f, 10).Moved(At(0f, -stackH * 0.52f, 0f)),
            Spike(MaterialSlot.Energy, stackR * 0.72f, champion ? 0.20f : 0.12f, 8)
                .Moved(Rot(0f, 0f, 180f) * At(0f, -stackH * 0.54f, 0f)),
        ], At(stackX, champion ? 0.16f : 0.14f, -0.01f), frame);

        if (champion) AttachVectorLancerCrestArc(u, frame);
    }

    private static void AttachVectorLancerCrestArc(UnitBuild u, Matrix4x4 frame)
    {
        // Central third charge cell + glowing cyan dorsal crest-arc framing the champion's helm.
        u.Rigid("spine.003", Cyl(MaterialSlot.Gunmetal, 0.064f, 0.34f, 10), At(0f, 0.14f, -0.02f) * frame);
        u.Rigid("spine.003", Cyl(MaterialSlot.Energy, 0.050f, 0.16f, 10), At(0f, 0.14f, -0.02f) * frame);
        u.Rigid("spine.003", Cyl(MaterialSlot.Trim, 0.072f, 0.034f, 10), At(0f, 0.28f, -0.02f) * frame);

        Matrix4x4 arcFrame = At(0f, 0.28f, -0.03f) * frame;
        float radius = 0.36f;
        var pts = new Vector3[17];
        for (int i = 0; i < pts.Length; i++)
        {
            float a = (-15f + (210f * i / (pts.Length - 1))) * MathF.PI / 180f;
            pts[i] = new Vector3(radius * MathF.Cos(a), radius * MathF.Sin(a), 0f);
        }
        u.Rigid("spine.003", Tube(MaterialSlot.Trim, pts, 0.024f, 8), arcFrame);
        u.Rigid("spine.003", Tube(MaterialSlot.Energy, pts, 0.018f, 8), At(0f, 0f, 0.014f) * arcFrame);
        Symmetry.Pair(u, "spine.003", [
            Ball(MaterialSlot.Trim, 0.044f, 8).Moved(At(radius * 0.86f, radius * 0.50f, 0.008f)),
            Ball(MaterialSlot.Energy, 0.030f, 8).Moved(At(radius * 0.86f, radius * 0.50f, 0.022f)),
        ], Id, arcFrame);
    }

    private static void AttachVectorLancerWeapon(UnitBuild u, Tier tier)
    {
        Vector3 aim = new(-0.56f, 0.74f, 0.24f);
        u.With(VectorLancerMagLance(tier, aim));
        if (tier != Tier.Champion) return;

        Matrix4x4 grip = StanceSpace.TurnedToward(u, "hand.R", Hands.Grip(u, "hand.R", Vector3.Normalize(aim)), ScreenPlane.Toward(u));
        Matrix4x4 neck = At(0f, 0.68f, 0f) * grip;
        Vector2[] guardWing = [V(0.036f, -0.04f), V(0.19f, -0.10f), V(0.15f, 0.14f), V(0.036f, 0.12f)];
        Vector2[] guardGlow = [V(0.11f, -0.06f), V(0.20f, -0.09f), V(0.16f, 0.16f), V(0.09f, 0.10f)];
        foreach (float s in new[] { 1f, -1f })
        {
            Vector2[] w = s < 0f ? [.. guardWing.Select(p => V(-p.X, p.Y)).Reverse()] : guardWing;
            Vector2[] g = s < 0f ? [.. guardGlow.Select(p => V(-p.X, p.Y)).Reverse()] : guardGlow;
            u.Rigid("hand.R", Slab(MaterialSlot.Armor, 0.024f, 0.005f, w), neck);
            u.Rigid("hand.R", Slab(MaterialSlot.Energy, 0.030f, 0.004f, g), neck);
        }
        u.Rigid("hand.R", Spike(MaterialSlot.Energy, 0.056f, 0.24f, 8), At(0f, 0.34f, 0f) * neck);
    }

    private static MagLance VectorLancerMagLance(Tier tier, Vector3 aim) => tier switch
    {
        Tier.Standard => new MagLance { Hand = "hand.R", Aim = aim, Above = 0.78f, Below = 0.34f, HeadRadius = 0.068f, HeadLength = 0.25f, Coils = 2, Shaft = MaterialSlot.Gunmetal, Head = MaterialSlot.Plate, Trim = MaterialSlot.Trim },
        Tier.Elite => new MagLance { Hand = "hand.R", Aim = aim, Above = 0.92f, Below = 0.40f, HeadRadius = 0.082f, HeadLength = 0.30f, Coils = 3, Fins = MaterialSlot.Armor, TipGlow = MaterialSlot.Energy, Shaft = MaterialSlot.Gunmetal, Head = MaterialSlot.Plate, Trim = MaterialSlot.Trim },
        _ => new MagLance { Hand = "hand.R", Aim = aim, Above = 1.08f, Below = 0.44f, HeadRadius = 0.090f, HeadLength = 0.38f, Coils = 4, Fins = MaterialSlot.Trim, TipGlow = MaterialSlot.Energy, Shaft = MaterialSlot.Gunmetal, Head = MaterialSlot.Plate, Trim = MaterialSlot.Trim },
    };
}
