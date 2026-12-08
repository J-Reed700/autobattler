using System.Numerics;
using AstralBreach.Art.Units.Profile;
using PixelForge.Sdf;
using static Kit;

/// <summary>
/// Chrono-Vector Blinker (<c>enemy_vector_blinker</c>): a razor-sleek high-speed Vector Phase-Assassin clad in dark
/// stealth-plate and gold trim with a pointed cyan-visored helm, billowing split shadow-cloak, and matched twin phase
/// blades. Standard is a lean agile phase-runner with a sharp visor helm and compact twin energy daggers; Elite adds
/// angled 2-lame stealth pauldrons, upturned armored collar, dead-centered glowing diamond chest phase-core, streaming
/// dark-and-gold split shadow-cape, and longer notched cyan phase short-swords; Champion ascends to an Apex
/// Phase-Assassin with a fierce swept dual-blade visor crown, sculpted 3-lame stealth pauldrons with subtle cyan
/// energy strips, dramatic billowing split assassin cloak, glowing cyan knee phase-nodes, and blazing twin full-length
/// cyan phase-blades.
/// </summary>
public static partial class Designs
{
    private static UnitBuild EnemyVectorBlinker(Tier tier)
    {
        bool elite = tier >= Tier.Elite, champion = tier == Tier.Champion;
        float torsoW = champion ? 1.12f : elite ? 1.05f : 0.98f;
        float limbW = champion ? 1.08f : elite ? 1.02f : 0.96f;
        var u = StyleChronoVector(new UnitBuild(Ual, UnitFaction.Chrono))
            .Standing("Sword_Idle", 0.3f)
            .Body(["head"], ("M_Main", MaterialSlot.Hide), ("M_Joints", MaterialSlot.Gunmetal))
            .Paint(MaterialSlot.Hide, "neck")
            .Paint(MaterialSlot.Plate, [.. Hands.Of("hand.L"), .. Hands.Of("hand.R")])
            .Bones(torsoW, 1.02f, "spine.001", "spine.002", "spine.003")
            .Bones(champion ? 1.10f : elite ? 1.06f : 1.00f, champion ? 1.20f : elite ? 1.12f : 1.04f,
                "shoulder.L", "shoulder.R")
            .Bones(limbW, 1.02f, "upper_arm.L", "upper_arm.R", "forearm.L", "forearm.R")
            .Bones(limbW, 1.02f, "thigh.L", "thigh.R", "shin.L", "shin.R")
            .Bones(1.10f, 1.10f, [.. Hands.Of("hand.L"), .. Hands.Of("hand.R")])
            .Scaled((champion ? 1.02f : elite ? 1.00f : 0.99f) * tier.Size());

        ChestSquare.Level(u);
        TokenStance.Square(u, knees: 26f, headOn: true);
        VectorBlinkerPose(u, elite, champion);
        AttachVectorBlinkerKit(u, elite, champion);
        return u;
    }

    private static FaceSet BlinkerVisorEyes()
    {
        var ink = Stamp.Palette(('G', "#e4ffff"), ('g', "#38f2ff"));
        Vector3 slit = GearCrestHelm.Slit + new Vector3(0f, 0f, -0.008f);
        Stamp eyes = Stamp.Mirrored(ink, 0, "gG.");
        return new FaceSet([new FaceMark(slit, Vector3.UnitZ, eyes, Small: eyes, Skin: MaterialSlot.Abyss, Reach: 0.14f)]);
    }

    private static void VectorBlinkerPose(UnitBuild u, bool elite, bool champion)
    {
        Posing.Mirror(u, ".R", "spine.003", "shoulder");
        float spread = champion ? 0.58f : elite ? 0.54f : 0.50f;
        Reach.Aim(u, "upper_arm.R", "shoulder.R", new Vector3(-spread, -0.80f, 0.14f));
        Reach.Aim(u, "forearm.R", "upper_arm.R", new Vector3(-0.72f, -0.26f, 0.62f));
        Reach.Aim(u, "upper_arm.L", "shoulder.L", new Vector3(spread, -0.80f, 0.14f));
        Reach.Aim(u, "forearm.L", "upper_arm.L", new Vector3(0.72f, -0.26f, 0.62f));
        Hands.Curl(u, "hand.L", 74f);
        Hands.Curl(u, "hand.R", 74f);
    }

    private static void AttachVectorBlinkerKit(UnitBuild u, bool elite, bool champion)
    {
        u.With(
            new GearCrestHelm { CrestSize = 0f, Metal = MaterialSlot.Gunmetal, Crest = MaterialSlot.Trim, Visor = MaterialSlot.Abyss, VisorReach = 0.60f },
            BlinkerVisorEyes(),
            new Breastplate
            {
                Plate = MaterialSlot.Gunmetal, Trim = MaterialSlot.Trim, Width = champion ? 1.12f : elite ? 1.06f : 0.98f,
                Keel = null, BoldCollar = elite, Plackart = MaterialSlot.Armor, PlackartTrim = true,
            },
            new PlatePauldrons
            {
                Plate = MaterialSlot.Armor, Trim = MaterialSlot.Trim, Lames = champion ? 3 : elite ? 2 : 1,
                Size = champion ? 1.16f : elite ? 1.04f : 0.88f, Tip = 38f,
                Offset = champion ? new(0.042f, 0.014f, -0.006f) : elite ? new(0.026f, 0.008f, -0.004f) : new(0.010f, 0.004f, 0f),
            },
            new Gauntlets { Plate = MaterialSlot.Armor, Trim = MaterialSlot.Trim, Size = champion ? 1.12f : elite ? 1.05f : 0.98f, Banded = false, ClosedCuff = true },
            new Tassets { Plate = MaterialSlot.Gunmetal, Trim = MaterialSlot.Trim, Belt = MaterialSlot.Trim, Size = champion ? 0.96f : elite ? 0.90f : 0.85f, Tabard = MaterialSlot.Cloth },
            new Greaves { Plate = MaterialSlot.Gunmetal, Trim = MaterialSlot.Trim, Knee = champion ? MaterialSlot.Energy : MaterialSlot.Trim, Pointed = true, Sabatons = champion ? 1.20f : elite ? 1.12f : 1.00f });

        AttachBlinkerHelm(u, elite, champion);
        AttachBlinkerCoreAndCloak(u, elite, champion);
        AttachBlinkerTwinBlades(u, elite, champion);
    }

    private static void AttachBlinkerHelm(UnitBuild u, bool elite, bool champion)
    {
        u.With(
            new VectorCrest
            {
                Metal = champion ? MaterialSlot.Gunmetal : MaterialSlot.Armor,
                Edge = champion ? MaterialSlot.Energy : MaterialSlot.Trim,
                Height = champion ? 0.16f : elite ? 0.16f : 0.10f,
                Thickness = 0.034f,
            },
            new HighCollar
            {
                Plate = MaterialSlot.Armor, Trim = MaterialSlot.Trim,
                Height = champion ? 1.60f : elite ? 1.56f : 1.49f,
                Flare = champion ? 1.16f : elite ? 1.10f : 1.02f,
                Width = champion ? 1.12f : elite ? 1.06f : 1.00f,
            });
        if (!champion) return;

        // T3: razor-tapered swept dual-blade assassin visor crown framing the central crest cleanly.
        Matrix4x4 head = ViewerFrame.On(u, "head", new Vector3(0f, 1.72f, 0f));
        Vector2[] bladeFin = [V(0.060f, 0.05f), V(0.155f, 0.145f), V(0.245f, 0.295f), V(0.125f, 0.190f), V(0.068f, 0.125f)];
        Vector2[] goldEdge = [V(0.062f, 0.065f), V(0.145f, 0.165f), V(0.245f, 0.295f), V(0.132f, 0.195f), V(0.068f, 0.115f)];
        Symmetry.Pair(u, "head", [
            Slab(MaterialSlot.Armor, 0.022f, 0.004f, bladeFin),
            Slab(MaterialSlot.Trim, 0.026f, 0.004f, goldEdge),
        ], At(0f, 0.02f, -0.01f), head);
    }

    private static void AttachBlinkerCoreAndCloak(UnitBuild u, bool elite, bool champion)
    {
        if (!elite) return;
        Matrix4x4 chest = VectorChestFrame(u, 1.34f, champion ? 0.198f : 0.184f);
        float cw = champion ? 0.106f : 0.084f;
        u.Rigid("spine.002", Slab(MaterialSlot.Trim, 0.032f, 0.005f,
            [V(0f, cw * 1.16f), V(cw, 0f), V(0f, -cw * 1.16f), V(-cw, 0f)]), chest);
        u.Rigid("spine.002", Slab(MaterialSlot.Abyss, 0.038f, 0.004f,
            [V(0f, cw * 0.84f), V(cw * 0.72f, 0f), V(0f, -cw * 0.84f), V(-cw * 0.72f, 0f)]), chest);
        u.Rigid("spine.002", Slab(MaterialSlot.Energy, 0.044f, 0.004f,
            [V(0f, cw * 0.58f), V(cw * 0.48f, 0f), V(0f, -cw * 0.58f), V(-cw * 0.48f, 0f)]), chest);
        u.With(
            new Rerebraces { Plate = MaterialSlot.Gunmetal, Trim = MaterialSlot.Trim },
            new BoxTassets { Plate = MaterialSlot.Armor, Edge = MaterialSlot.Trim, Lames = champion ? 2 : 1, Width = champion ? 1.00f : 0.92f },
            new Cape
            {
                Cloth = MaterialSlot.Cloth, Trim = MaterialSlot.Trim, Collar = false,
                Hem = champion ? 0.22f : 0.52f, Torn = false,
                Flare = champion ? 2.04f : 1.74f, Panels = 2, BackOffset = 0.04f,
                HemHeight = champion ? 0.040f : 0.036f,
            });
        if (!champion) return;

        // Subtle glowing cyan phase-energy strip seated flush across the top dome of both T3 stealth pauldrons.
        Vector3 joint = new(0.242f, 1.484f, -0.071f);
        Matrix4x4 cap = Rot(0f, 0f, -38f) * At(joint) * Matrix4x4.CreateScale(1.16f, joint);
        Seat.On("upper_arm.L").Pair(u,
            Shell(MaterialSlot.Energy, [V(0.116f, 0.044f), V(0.098f, 0.068f)], 0.012f, 130f, new(1f, 0.92f), 90f, 14),
            cap);
    }

    private static void AttachBlinkerTwinBlades(UnitBuild u, bool elite, bool champion)
    {
        Vector2[] sleek = [V(0.55f, 0f), V(0.88f, 0.54f), V(0.55f, 0.84f), V(0f, 1f), V(-0.62f, 0.78f), V(-0.55f, 0f)];
        Vector2[] notched =
        [
            V(0.65f, 0f), V(1.02f, 0.56f), V(0.68f, 0.68f), V(0.82f, 0.84f),
            V(0f, 1f), V(-0.78f, 0.78f), V(-0.65f, 0f),
        ];
        foreach (float side in new[] { 1f, -1f })
        {
            string hand = side > 0f ? "hand.L" : "hand.R";
            Vector3 point = ScreenPlane.Mirrored(u, side, 0.64f, -0.76f) + (ScreenPlane.Toward(u) * 0.14f);
            u.With(new LongKnife
            {
                Hand = hand, Point = point, Face = ScreenPlane.Toward(u),
                Blade = champion ? new(0.72f, 0.148f) : elite ? new(0.56f, 0.120f) : new(0.42f, 0.094f),
                Outline = elite ? notched : sleek, Thickness = champion ? 0.024f : elite ? 0.020f : 0.018f,
                Steel = champion ? MaterialSlot.Energy : MaterialSlot.Plate,
                Fuller = champion ? MaterialSlot.Plate : MaterialSlot.Energy,
                Fittings = MaterialSlot.Trim, Guard = champion ? 0.118f : elite ? 0.096f : 0.078f,
                Grip = MaterialSlot.Gunmetal, Cup = 0f,
            });
        }
    }
}
