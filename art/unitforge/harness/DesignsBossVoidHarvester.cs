using System.Numerics;
using AstralBreach.Art.Units.Profile;
using PixelForge.Palette;
using PixelForge.Sdf;
using PixelForge.Shading;
using static Kit;
using static MutedStyles;

/// <summary>
/// Void Harvester (<c>boss_void_harvester</c>): a towering spectral-armored Eclipse/Void reaper-lord on <c>Ual</c>,
/// garbed in dark obsidian and violet-gold crescent mantle armor over a sweeping tattered reaper robe, wielding twin
/// blazing void-energy harvesting scythes cleanly gripped in both hands, with clean open negative space behind the
/// crowned hood. Elite adds double-tiered violet-gold crescent mantle blades, swept dark-obsidian and gold shoulder
/// crescent spires, plated cuirass and hip tasset wings, gilded forearm vambraces, and double-hooked void
/// great-scythes; Champion sweeps a floor-length gold-trimmed obsidian reaper cloak, raises taller twin-tiered
/// eclipse crescent spires flanking a bolder 5-spire reaper crown, and wields colossal twin-arc void harvesting
/// scythes.
/// </summary>
public static partial class Designs
{
    private static UnitBuild BossVoidHarvester(Tier tier)
    {
        bool elite = tier >= Tier.Elite, champion = tier == Tier.Champion;
        float girth = champion ? 1.12f : elite ? 1.06f : 1f;
        var u = VoidHarvesterPalette(new UnitBuild(Ual, UnitFaction.Eclipse))
            .Standing("Sword_Idle", 0.3f)
            .Body(["head"], ("M_Main", MaterialSlot.Cloth), ("M_Joints", MaterialSlot.Gunmetal))
            .Paint(MaterialSlot.Cloth, "neck")
            .Paint(MaterialSlot.Plate, [.. Hands.Of("hand.L"), .. Hands.Of("hand.R")])
            .Bones(1.06f * girth, 1.08f, "spine.001", "spine.002", "spine.003")
            .Bones(1.04f * girth, 1.04f, "upper_arm.L", "upper_arm.R", "forearm.L", "forearm.R")
            .Bones(1.04f * girth, 1.08f, "thigh.L", "thigh.R", "shin.L", "shin.R")
            .Bones(1.16f, 1.16f, "hand.L", "hand.R")
            .Bones(1.48f, 1.16f, [.. Hands.Digits("hand.L"), .. Hands.Digits("hand.R")])
            .Scaled(1.62f * tier.Size());

        ChestSquare.Level(u);
        TokenStance.Square(u, knees: 16f, headOn: true);
        u.Lifted(u.Lift + 0.08f);
        HarvesterReaperPose(u);
        AttachHarvesterArmorAndRobe(u, elite, champion);
        AttachHarvesterHelmAndSpires(u, elite, champion);
        AttachHarvesterScythes(u, elite, champion);
        return u;
    }

    private static UnitBuild VoidHarvesterPalette(UnitBuild u) => u
        .Glow(Rgb.FromHex("#d47aff"))
        .Style(MaterialSlot.Armor, SurfaceStyle.Satin(Rgb.FromHex("#4e3a72")))
        .Style(MaterialSlot.Plate, Dulled("#dcd0ea", 0.10f))
        .Style(MaterialSlot.Trim, Dulled("#e6b84c", 0.12f))
        .Style(MaterialSlot.Gold, Dulled("#d49e34", 0.12f))
        .Style(MaterialSlot.Cloth, SurfaceStyle.Matte(Rgb.FromHex("#1a1126")))
        .Style(MaterialSlot.Gunmetal, SurfaceStyle.Satin(Rgb.FromHex("#2a2238")))
        .Style(MaterialSlot.Abyss, SurfaceStyle.Matte(Rgb.FromHex("#07050c")))
        .Style(MaterialSlot.Energy, Ember("#d47aff"))
        .Style(MaterialSlot.Lava, Ember("#ff4ea8"))
        .Backdropped(Rgb.FromHex("#180c26"));

    private static void HarvesterReaperPose(UnitBuild u)
    {
        Vector3 chest = (Limbs.Head(u, "upper_arm.L") + Limbs.Head(u, "upper_arm.R")) * 0.5f;
        foreach (float side in new[] { 1f, -1f })
        {
            string arm = side > 0f ? ".L" : ".R";
            Vector3 shoulder = Limbs.Head(u, "upper_arm" + arm);
            float lift = ScreenPlane.Lift(u, shoulder - chest);
            Vector3 fist = shoulder + ScreenPlane.Mirrored(u, side, 0.34f, -0.34f + lift)
                + (ScreenPlane.Toward(u) * 0.24f);
            Limbs.Reach(u, arm, fist, ScreenPlane.Mirrored(u, side, 0.42f, -0.58f));
        }
    }

    private static void AttachHarvesterArmorAndRobe(UnitBuild u, bool elite, bool champion)
    {
        u.With(
            new Robe { Cloth = MaterialSlot.Cloth, Trim = MaterialSlot.Trim, Sash = MaterialSlot.Armor,
                Buckle = MaterialSlot.Trim, Sleeves = Sides.None, Top = 1.05f },
            new Breastplate { Plate = MaterialSlot.Gunmetal, Trim = MaterialSlot.Trim, Keel = null,
                Plackart = elite ? MaterialSlot.Armor : null, PlackartTrim = elite },
            new Greaves { Plate = MaterialSlot.Gunmetal, Trim = MaterialSlot.Trim, Knee = MaterialSlot.Trim,
                Pointed = true, Sabatons = elite ? 1.24f : 1.08f });

        Matrix4x4 chest = Symmetry.ChestFrame(u, 1.32f, 0.21f, "spine.002");
        Vector2[] crescent =
        [
            V(-0.12f, 0.04f), V(-0.08f, -0.08f), V(0f, -0.12f), V(0.08f, -0.08f), V(0.12f, 0.04f),
            V(0.06f, -0.02f), V(0f, -0.05f), V(-0.06f, -0.02f),
        ];
        u.Rigid("spine.002", Slab(MaterialSlot.Energy, 0.036f, 0.008f, crescent), chest);

        AttachHarvesterCrescentMantle(u, elite, champion);
        if (elite) AttachHarvesterElitePlates(u);
        if (champion)
        {
            u.With(new Cape { Cloth = MaterialSlot.Cloth, Trim = MaterialSlot.Trim, Collar = false,
                BackOffset = 0.055f, Sweep = 128f, Hem = 0.16f, Flare = 1.85f, Torn = true, Panels = 2 });
        }
    }

    private static void AttachHarvesterCrescentMantle(UnitBuild u, bool elite, bool champion)
    {
        Matrix4x4 sh = Symmetry.ChestFrame(u, 1.50f, -0.02f);
        float w = champion ? 1.30f : elite ? 1.15f : 1f;
        Vector2[] crescent =
        [
            V(0.12f, -0.08f), V(0.32f * w, -0.02f), V(0.52f * w, 0.16f * w),
            V(0.58f * w, 0.36f * w), V(0.40f * w, 0.24f * w), V(0.24f * w, 0.14f), V(0.12f, 0.08f),
        ];
        Symmetry.Pair(u, "spine.003", Slab(MaterialSlot.Armor, 0.075f, 0.016f, crescent), Id, sh);
        Vector2[] goldRim =
        [
            V(0.22f * w, -0.04f), V(0.48f * w, 0.12f * w), V(0.60f * w, 0.38f * w),
            V(0.46f * w, 0.28f * w), V(0.24f * w, 0.02f),
        ];
        Symmetry.Pair(u, "spine.003", Slab(MaterialSlot.Trim, 0.082f, 0.01f, goldRim),
            At(0f, -0.015f, 0.008f), sh);
        Symmetry.Pair(u, "spine.003", Dome(MaterialSlot.Gunmetal, 0.14f * w, 0.11f, seg: 14, lip: 0.02f),
            Rot(0f, 0f, -18f) * At(0.25f, 0.01f, 0.02f), sh);

        if (!elite) return;
        Vector2[] upperCrescent =
        [
            V(0.18f, 0.08f), V(0.42f * w, 0.18f * w), V(0.68f * w, 0.46f * w),
            V(0.52f * w, 0.42f * w), V(0.24f, 0.20f),
        ];
        Symmetry.Pair(u, "spine.003", Slab(MaterialSlot.Armor, 0.052f, 0.012f, upperCrescent),
            At(0f, 0.02f, -0.055f), sh);
    }

    private static void AttachHarvesterElitePlates(UnitBuild u)
    {
        u.With(new Gauntlets
        {
            Plate = MaterialSlot.Gunmetal,
            Trim = MaterialSlot.Trim,
            ClosedCuff = true,
            Size = 1.08f,
        });
        Matrix4x4 hip = Symmetry.ChestFrame(u, 0.90f, 0.02f, "hips");
        Vector2[] wing = [V(0.14f, 0.16f), V(0.32f, 0.12f), V(0.38f, -0.26f), V(0.16f, -0.22f)];
        Symmetry.Pair(u, "hips", Slab(MaterialSlot.Armor, 0.044f, 0.01f, wing), Id, hip);
        Symmetry.Pair(u, "hips", Slab(MaterialSlot.Trim, 0.048f, 0.006f,
            [V(0.26f, 0.10f), V(0.36f, -0.24f), V(0.28f, -0.24f), V(0.20f, 0.10f)]),
            At(0f, 0f, 0.008f), hip);
    }

    private static void AttachHarvesterHelmAndSpires(UnitBuild u, bool elite, bool champion)
    {
        Matrix4x4 head = ViewerFrame.On(u, "head", new Vector3(0f, 1.68f, 0.02f));
        Vector2[] cowl = [V(0.142f, -0.14f), V(0.140f, -0.02f), V(0.134f, 0.10f), V(0.098f, 0.17f), V(0.005f, 0.19f)];
        u.Rigid("head", Shell(MaterialSlot.Cloth, cowl, 0.026f, 260f, new(1f, 1.1f), 270f, 18), head);
        u.Rigid("head", Dome(MaterialSlot.Cloth, 0.134f, 0.078f, 360f, new(1f, 1.1f), 90f, 18),
            At(0f, 0.10f, 0f) * head);
        u.Rigid("head", Box(MaterialSlot.Abyss, 0.20f, 0.14f, 0.14f, 0.014f), At(0f, 0f, 0.052f) * head);

        float crownH = champion ? 0.34f : 0.25f;
        Vector2[] helmMask =
        [
            V(-0.14f, 0.04f), V(-0.18f, 0.20f), V(-0.08f, 0.14f), V(0f, crownH),
            V(0.08f, 0.14f), V(0.18f, 0.20f), V(0.14f, 0.04f), V(0.06f, 0.06f), V(0f, 0.062f), V(-0.06f, 0.06f),
        ];
        u.Rigid("head", Slab(MaterialSlot.Trim, 0.056f, 0.012f, helmMask), At(0f, 0.04f, 0.088f) * head);
        Symmetry.Pair(u, "head", Slab(MaterialSlot.Armor, 0.05f, 0.01f,
            [V(0.105f, -0.11f), V(0.155f, -0.04f), V(0.145f, 0.05f), V(0.105f, 0.03f)]),
            At(0f, 0f, 0.04f), head);

        Vector3 eyeAt = Vector3.Transform(new Vector3(0f, 0.015f, 0.125f), head);
        Vector3 eyeNorm = Vector3.Normalize(Vector3.TransformNormal(Vector3.UnitZ, head));
        u.With(Faces.VoidHarvesterEyes(eyeAt, eyeNorm) with { Seat = Seat.On("head") });

        if (!elite) return;
        AttachCrescentSpires(u, champion);
    }

    private static void AttachCrescentSpires(UnitBuild u, bool champion)
    {
        Matrix4x4 back = Symmetry.ChestFrame(u, 1.56f, -0.14f);
        float s = champion ? 1.32f : 1f;
        Vector2[] outerSpire =
        [
            V(0.16f, -0.08f), V(0.30f * s, 0.06f), V(0.36f * s, 0.34f * s),
            V(0.24f * s, 0.56f * s), V(0.22f * s, 0.32f * s), V(0.18f, 0.08f),
        ];
        Symmetry.Pair(u, "spine.003", Slab(MaterialSlot.Gunmetal, 0.052f, 0.010f, outerSpire), Id, back);
        Vector2[] goldSpine =
        [
            V(0.26f * s, 0.08f), V(0.34f * s, 0.34f * s), V(0.24f * s, 0.58f * s),
            V(0.26f * s, 0.34f * s), V(0.22f * s, 0.12f),
        ];
        Symmetry.Pair(u, "spine.003", Slab(MaterialSlot.Trim, 0.056f, 0.008f, goldSpine),
            At(0f, 0f, 0.006f), back);
        if (!champion) return;

        Vector2[] innerSpire =
        [
            V(0.26f, 0.12f), V(0.48f, 0.34f), V(0.56f, 0.68f),
            V(0.40f, 0.48f), V(0.28f, 0.26f),
        ];
        Symmetry.Pair(u, "spine.003", Slab(MaterialSlot.Trim, 0.044f, 0.008f, innerSpire),
            At(0f, 0f, -0.024f), back);
    }

    private static void AttachHarvesterScythes(UnitBuild u, bool elite, bool champion)
    {
        foreach (float side in new[] { 1f, -1f })
        {
            string hand = side > 0f ? "hand.L" : "hand.R";
            Vector3 aim = Vector3.Normalize(ScreenPlane.Mirrored(u, side, 0.24f, 0.96f)
                + (ScreenPlane.Toward(u) * 0.14f));
            Vector3 swing = ScreenPlane.Mirrored(u, side, 1f, 0f) + (ScreenPlane.Toward(u) * 0.15f);
            AttachOneVoidScythe(u, hand, aim, swing, elite, champion);
        }
    }

    private static void AttachOneVoidScythe(
        UnitBuild u,
        string hand,
        Vector3 aim,
        Vector3 swing,
        bool elite,
        bool champion)
    {
        Matrix4x4 fist = Hands.Grip(u, hand, aim);
        float below = champion ? 0.72f : elite ? 0.64f : 0.56f;
        float above = champion ? 0.88f : elite ? 0.80f : 0.72f;
        Vector3[] haftPts =
        [
            new(0f, -below, 0f), new(0f, -0.075f, 0f), new(0f, -0.055f, 0f),
            new(0f, 0.055f, 0f), new(0f, 0.075f, 0f), new(0f, above, 0f),
        ];
        u.Rigid(hand, Tube(MaterialSlot.Gunmetal, haftPts,
            [0.026f, 0.026f, 0.015f, 0.015f, 0.026f, 0.030f], 8), fist);
        u.Rigid(hand, Cyl(MaterialSlot.Trim, 0.038f, 0.05f, 8), At(0f, -below + 0.02f, 0f) * fist);
        u.Rigid(hand, Spike(MaterialSlot.Trim, 0.028f, 0.12f, 5).Moved(Rot(180f)), At(0f, -below, 0f) * fist);

        Vector3 reach = Vector3.Normalize(LimbFrame.InFrame(u, hand, fist, swing) with { Y = 0f });
        Vector3 sideAxis = Vector3.Cross(reach, Vector3.UnitY);
        Matrix4x4 head = At(0f, above, 0f) * new Matrix4x4(
            reach.X, reach.Y, reach.Z, 0f,
            0f, 1f, 0f, 0f,
            sideAxis.X, sideAxis.Y, sideAxis.Z, 0f,
            0f, 0f, 0f, 1f) * fist;

        u.Rigid(hand, Box(MaterialSlot.Trim, 0.11f, 0.09f, 0.07f, 0.014f), head);
        u.Rigid(hand, Ball(MaterialSlot.Energy, 0.044f, 10), At(0f, 0f, 0.04f) * head);
        AttachVoidScytheBlade(u, hand, head, elite, champion);
    }

    private static void AttachVoidScytheBlade(UnitBuild u, string hand, Matrix4x4 head, bool elite, bool champion)
    {
        float len = champion ? 0.80f : elite ? 0.70f : 0.62f;
        float sweep = champion ? 0.60f : elite ? 0.52f : 0.44f;
        Vector2[] spine =
        [
            V(-0.02f, 0.04f), V(sweep * 0.34f, 0.12f), V(sweep * 0.78f, 0.06f), V(sweep * 1.06f, -len * 0.22f),
            V(sweep * 0.92f, -len * 0.62f), V(sweep * 0.52f, -len * 0.94f), V(sweep * 0.68f, -len * 0.58f),
            V(sweep * 0.74f, -len * 0.28f), V(sweep * 0.52f, -0.06f), V(0.02f, -0.04f),
        ];
        u.Rigid(hand, Slab(MaterialSlot.Armor, 0.032f, 0.008f, spine), head);

        Vector2[] voidEdge =
        [
            V(sweep * 0.18f, -0.03f), V(sweep * 0.54f, -0.05f), V(sweep * 0.76f, -len * 0.26f),
            V(sweep * 0.72f, -len * 0.58f), V(sweep * 0.44f, -len * 0.98f), V(sweep * 0.56f, -len * 0.64f),
            V(sweep * 0.56f, -len * 0.32f), V(sweep * 0.34f, -0.10f), V(sweep * 0.12f, -0.06f),
        ];
        u.Rigid(hand, Slab(MaterialSlot.Energy, 0.028f, 0.006f, voidEdge), head);

        if (elite)
        {
            Vector2[] barb = [V(-0.02f, 0.04f), V(-0.24f, 0.16f), V(-0.10f, -0.03f), V(0.02f, -0.04f)];
            u.Rigid(hand, Slab(MaterialSlot.Trim, 0.026f, 0.006f, barb), head);
        }
        if (!champion) return;

        Vector2[] innerArc =
        [
            V(sweep * 0.18f, -0.06f), V(sweep * 0.44f, -0.14f), V(sweep * 0.52f, -len * 0.44f),
            V(sweep * 0.34f, -len * 0.76f), V(sweep * 0.40f, -len * 0.44f), V(sweep * 0.26f, -0.18f),
        ];
        u.Rigid(hand, Slab(MaterialSlot.Lava, 0.024f, 0.004f, innerArc), head);
    }
}
