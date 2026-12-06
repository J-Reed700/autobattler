using System.Numerics;
using AstralBreach.Art.Units.Profile;
using PixelForge.Palette;
using PixelForge.Sdf;
using PixelForge.Shading;
using static Kit;
using static MutedStyles;

/// <summary>
/// Obsidian Warden (<c>obsidian_warden</c>): a towering Act 1 Void boss in angular faceted black-glass obsidian
/// plate with glowing violet-rose crystal facet edges. A faceted wedge helm hides the head behind a dark visor
/// cavity pierced by a single blazing magenta beam eye, flanked by symmetrical jagged crystal shard pauldrons, a
/// stiff crimson-trimmed Void-sigil edict sash hanging over heavy faceted greaves, a heavy faceted open gauntlet
/// raised on the right hand, and a massive carved glowing-rune monolithic edict slab gripped cleanly in the left
/// hand in front of the armor. Elite adds twin obsidian crown spikes, layered chest and tasset armor, heavier
/// greaves, and a taller rune-carved slab; Champion adds twin obelisk shoulder fins and an orbiting Void rune halo.
/// </summary>
public static partial class Designs
{
    private static UnitBuild ObsidianWarden(Tier tier)
    {
        bool elite = tier >= Tier.Elite, champion = tier == Tier.Champion;
        float girth = elite ? 1.08f : 1f;
        var u = new UnitBuild(Ual, UnitFaction.Void)
            .Standing("Sword_Idle", 0.3f)
            .Body(["head"], ("M_Main", MaterialSlot.Gunmetal), ("M_Joints", MaterialSlot.Armor))
            .Paint(MaterialSlot.Armor, "forearm.L", "forearm.R")
            .Paint(MaterialSlot.Gunmetal, [.. Hands.Of("hand.L"), .. Hands.Of("hand.R")])
            .Bones(1.36f * girth, 1.02f, "spine.001", "spine.002", "spine.003")
            .Bones(1.18f * girth, 1f, "upper_arm.L", "upper_arm.R", "forearm.L", "forearm.R")
            .Bones(1.26f * girth, 1.02f, "thigh.L", "thigh.R", "shin.L", "shin.R")
            .Bones(1.22f, 1.22f, "hand.L", "hand.R")
            .Bones(1.42f, 1.22f, [.. Hands.Digits("hand.L"), .. Hands.Digits("hand.R")])
            .Bone("neck", 1.1f, 0.44f)
            .Style(MaterialSlot.Gunmetal, SurfaceStyle.Satin(Rgb.FromHex("#2c2438")))
            .Style(MaterialSlot.Armor, SurfaceStyle.Satin(Rgb.FromHex("#5c4870")))
            .Style(MaterialSlot.Plate, SurfaceStyle.Satin(Rgb.FromHex("#8c7ba0")))
            .Style(MaterialSlot.Trim, SurfaceStyle.Matte(Rgb.FromHex("#d0405e")))
            .Style(MaterialSlot.Cloth, SurfaceStyle.Matte(Rgb.FromHex("#241930")))
            .Style(MaterialSlot.Crystal, TwoTone.Of("#d84c90", 0.16f, 0.10f, 1.15f))
            .Style(MaterialSlot.Abyss, SurfaceStyle.Matte(Rgb.FromHex("#07050c")))
            .Style(MaterialSlot.Energy, Capped("#ff3a8a"))
            .Glow(Rgb.FromHex("#ff3a8a"))
            .Backdropped(Rgb.FromHex("#180c22"))
            .Scaled(tier.Size() * 1.48f);
        AlignChest(u);
        TokenStance.Square(u, knees: 18f, headOn: true);
        WardenPose(u);
        AttachWardenKit(u, elite, champion);
        return u;
    }

    private static void WardenPose(UnitBuild u)
    {
        Vector3 chest = (Limbs.Head(u, "upper_arm.L") + Limbs.Head(u, "upper_arm.R")) * 0.5f;
        Vector3 toward = ScreenPlane.Toward(u);

        Vector3 shoulderR = Limbs.Head(u, "upper_arm.R");
        float liftR = ScreenPlane.Lift(u, shoulderR - chest);
        Vector3 wristR = shoulderR + ScreenPlane.Mirrored(u, -1f, 0.37f, -0.33f + liftR) + (toward * 0.14f);
        Limbs.Reach(u, ".R", wristR, ScreenPlane.Mirrored(u, -1f, 0.62f, -0.10f) - (toward * 0.18f));
        Vector3 forearmR = Vector3.Normalize(Limbs.Tail(u, "forearm.R") - Limbs.Head(u, "forearm.R"));
        Limbs.Aim(u, "hand.R", Vector3.Normalize(forearmR + (toward * 0.18f) - (ScreenPlane.Across(u) * 0.10f)));
        Hands.Curl(u, "hand.R", 78f);

        Vector3 shoulderL = Limbs.Head(u, "upper_arm.L");
        float liftL = ScreenPlane.Lift(u, shoulderL - chest);
        Vector3 wristL = shoulderL + ScreenPlane.Mirrored(u, 1f, 0.24f, -0.32f + liftL) + (toward * 0.22f);
        Limbs.Reach(u, ".L", wristL, ScreenPlane.Mirrored(u, 1f, 0.52f, -0.18f) - (toward * 0.14f));
        Hands.Curl(u, "hand.L", 74f);
    }

    private static void AttachWardenKit(UnitBuild u, bool elite, bool champion)
    {
        Seat helmSeat = Seat.On("head").Then(At(0f, -0.02f, 0.01f));
        AttachWardenHelm(u, helmSeat, elite);
        AttachWardenTorsoAndSash(u, elite);
        AttachWardenShoulders(u, elite, champion);
        AttachWardenLegs(u, elite);
        AttachWardenGauntlet(u, elite, champion);
        AttachWardenEdictSlab(u, elite, champion);
        if (champion) AttachWardenHalo(u);
    }

    private static void AttachWardenHelm(UnitBuild u, Seat helmSeat, bool elite)
    {
        Vector2[] wedge =
        [
            V(0f, 1.54f), V(0.115f, 1.61f), V(0.132f, 1.73f), V(0.095f, 1.85f), V(0f, 1.92f),
        ];
        helmSeat.Rigid(u, Faceted.Solid(MaterialSlot.Gunmetal, 6, Faceted.Viewer, wedge), At(0f, 0f, 0.005f));
        helmSeat.Rigid(u, Slab(MaterialSlot.Crystal, 0.032f, 0.005f,
            V(-0.024f, 1.81f), V(0f, 1.94f), V(0.024f, 1.81f), V(0f, 1.79f)), At(0f, 0f, 0.082f));
        helmSeat.Rigid(u, Box(MaterialSlot.Abyss, 0.165f, 0.105f, 0.058f, 0.006f), At(0f, 1.732f, 0.110f));

        Vector3 eyeAt = new(0f, 1.732f, 0.142f);
        helmSeat.Face(u, new FaceMark(eyeAt, Vector3.UnitZ, Stamp.Mirrored(Stamp.Palette(), 0, ",")));
        u.With(Faces.ObsidianBeamEye(eyeAt) with { Seat = helmSeat });

        if (!elite) return;
        Shape horn = Slab(MaterialSlot.Gunmetal, 0.052f, 0.008f,
            V(-0.03f, 0f), V(0.045f, 0f), V(0.095f, 0.24f), V(0.01f, 0.14f));
        Shape hornEdge = Slab(MaterialSlot.Crystal, 0.058f, 0.004f,
            V(0.03f, 0.04f), V(0.05f, 0.04f), V(0.098f, 0.245f), V(0.065f, 0.16f));
        Matrix4x4 headFrame = ViewerFrame.On(u, "head", new Vector3(0f, 1.80f, 0.01f), 0f);
        Symmetry.Pair(u, "head", horn, Rot(0f, 0f, -12f) * At(0.082f, 0f, 0f), headFrame);
        Symmetry.Pair(u, "head", hornEdge, Rot(0f, 0f, -12f) * At(0.082f, 0f, 0f), headFrame);
    }

    private static void AttachWardenTorsoAndSash(UnitBuild u, bool elite)
    {
        Matrix4x4 chest = Symmetry.ChestFrame(u, 1.28f, 0.02f, "spine.002");
        Vector2[] chestHex =
        [
            V(-0.18f, -0.22f), V(0.18f, -0.22f), V(0.25f, 0.04f),
            V(0.21f, 0.22f), V(0f, 0.26f), V(-0.21f, 0.22f), V(-0.25f, 0.04f),
        ];
        u.Rigid("spine.002", Slab(MaterialSlot.Gunmetal, 0.34f, 0.024f, chestHex), chest);
        u.Rigid("spine.002", Box(MaterialSlot.Abyss, 0.14f, 0.28f, 0.04f, 0.008f), At(0f, 0.02f, 0.165f) * chest);
        u.Rigid("spine.002", Box(MaterialSlot.Energy, 0.026f, 0.18f, 0.03f, 0.004f), At(0f, 0.03f, 0.182f) * chest);
        Symmetry.Pair(u, "spine.002",
            Slab(MaterialSlot.Crystal, 0.036f, 0.005f,
                V(0.05f, 0.14f), V(0.19f, 0.20f), V(0.21f, 0.14f), V(0.07f, 0.08f)),
            At(0f, 0f, 0.165f), chest);

        if (elite)
        {
            Symmetry.Pair(u, "spine.002", Box(MaterialSlot.Armor, 0.08f, 0.26f, 0.30f, 0.018f),
                Rot(0f, 0f, -6f) * At(0.22f, 0.02f, 0f), chest);
        }

        // Continuous armoured obsidian waist belt + clean dark-cloth Void-sigil edict sash.
        Matrix4x4 waist = ViewerFrame.On(u, "hips", new Vector3(0f, 0.96f, 0.04f), 0f);
        u.Rigid("hips", Box(MaterialSlot.Armor, 0.44f, 0.095f, 0.30f, 0.016f), At(0f, 0.03f, -0.01f) * waist);
        u.Rigid("hips", Box(MaterialSlot.Plate, 0.45f, 0.026f, 0.31f, 0.006f), At(0f, 0.068f, -0.01f) * waist);
        u.Rigid("hips", Box(MaterialSlot.Plate, 0.45f, 0.026f, 0.31f, 0.006f), At(0f, -0.008f, -0.01f) * waist);
        u.Rigid("hips", Box(MaterialSlot.Crystal, 0.09f, 0.075f, 0.045f, 0.008f), At(0f, 0.03f, 0.145f) * waist);
        u.Rigid("hips", Slab(MaterialSlot.Cloth, 0.044f, 0.008f,
            V(-0.11f, 0f), V(0.11f, 0f), V(0.10f, -0.44f), V(0f, -0.50f), V(-0.10f, -0.44f)),
            Rot(-6f, 0f, 0f) * At(0f, -0.01f, 0.132f) * waist);
        u.Rigid("hips", Slab(MaterialSlot.Plate, 0.048f, 0.005f,
            V(-0.11f, -0.42f), V(0.11f, -0.42f), V(0.098f, -0.455f), V(0f, -0.515f), V(-0.098f, -0.455f)),
            Rot(-6f, 0f, 0f) * At(0f, -0.01f, 0.135f) * waist);
        u.Rigid("hips", Slab(MaterialSlot.Energy, 0.02f, 0.004f,
            V(0f, -0.14f), V(0.030f, -0.22f), V(0f, -0.30f), V(-0.030f, -0.22f)),
            Rot(-6f, 0f, 0f) * At(0f, -0.01f, 0.155f) * waist);
    }

    private static void AttachWardenShoulders(UnitBuild u, bool elite, bool champion)
    {
        Matrix4x4 shoulder = Symmetry.ChestFrame(u, 1.50f, -0.02f);
        float px = elite ? 0.345f : 0.32f;
        Matrix4x4 seat = Rot(0f, 0f, -16f) * At(px, 0f, 0f);
        Symmetry.Pair(u, "spine.003", Box(MaterialSlot.Gunmetal, elite ? 0.21f : 0.18f,
            elite ? 0.16f : 0.13f, 0.24f, 0.02f), seat, shoulder);
        Symmetry.Pair(u, "spine.003", Slab(MaterialSlot.Crystal, 0.065f, 0.008f,
            V(-0.05f, 0.02f), V(0.06f, 0.02f), V(0.01f, 0.22f)),
            Rot(0f, 0f, -6f) * At(0f, 0.06f, 0.02f) * seat, shoulder);
        Symmetry.Pair(u, "spine.003", Slab(MaterialSlot.Crystal, 0.055f, 0.006f,
            V(-0.04f, 0f), V(0.05f, 0f), V(0.08f, 0.19f)),
            Rot(0f, 0f, -38f) * At(0.06f, 0.05f, 0f) * seat, shoulder);
        Symmetry.Pair(u, "spine.003", Slab(MaterialSlot.Crystal, 0.055f, 0.006f,
            V(-0.04f, 0f), V(0.05f, 0f), V(-0.02f, 0.17f)),
            Rot(0f, 0f, 20f) * At(-0.05f, 0.06f, -0.02f) * seat, shoulder);

        if (!champion) return;
        Shape fin = Slab(MaterialSlot.Gunmetal, 0.072f, 0.012f,
            V(-0.04f, 0f), V(0.075f, 0f), V(0.145f, 0.42f), V(0.035f, 0.48f), V(-0.03f, 0.32f));
        Shape finTrim = Slab(MaterialSlot.Crystal, 0.086f, 0.006f,
            V(0.055f, 0.04f), V(0.085f, 0.04f), V(0.155f, 0.43f), V(0.115f, 0.44f));
        Shape finRune = Box(MaterialSlot.Energy, 0.034f, 0.14f, 0.092f, 0.005f);
        Matrix4x4 finAt = Rot(0f, 0f, -22f) * At(0.41f, 0.02f, -0.11f);
        Symmetry.Pair(u, "spine.003", fin, finAt, shoulder);
        Symmetry.Pair(u, "spine.003", finTrim, finAt, shoulder);
        Symmetry.Pair(u, "spine.003", finRune, At(0.055f, 0.25f, 0f) * finAt, shoulder);
    }

    private static void AttachWardenLegs(UnitBuild u, bool elite)
    {
        u.With(
            new BoxTassets
            {
                Plate = elite ? MaterialSlot.Gunmetal : MaterialSlot.Armor,
                Edge = MaterialSlot.Plate,
                Belt = MaterialSlot.Gunmetal,
                Lames = elite ? 2 : 1,
            },
            new Greaves
            {
                Plate = MaterialSlot.Gunmetal,
                Trim = MaterialSlot.Plate,
                Knee = MaterialSlot.Plate,
                Pointed = true,
                Sabatons = elite ? 1.44f : 1.18f,
            });
        if (!elite) return;
        u.Pair("shin.L", Slab(MaterialSlot.Gunmetal, 0.08f, 0.01f,
            V(-0.04f, 0f), V(0.04f, 0f), V(0.06f, 0.24f), V(0f, 0.32f)),
            Rot(0f, 0f, -10f) * At(0.135f, 0.26f, 0.02f));
    }

    private static void AttachWardenGauntlet(UnitBuild u, bool elite, bool champion)
    {
        u.With(new LimbPlate
        {
            Bone = "forearm.L",
            Span = new(0.12f, 0.84f),
            Radii = new(elite ? 0.082f : 0.070f, elite ? 0.066f : 0.056f),
            Plate = MaterialSlot.Gunmetal,
            Rim = MaterialSlot.Crystal,
        });
        AttachWardenVambraceGuard(u, elite, champion);
        AttachWardenRightFist(u, elite, champion);
    }

    /// <summary>Attaches a faceted obsidian vambrace guard fin along the outer right forearm.</summary>
    private static void AttachWardenVambraceGuard(UnitBuild u, bool elite, bool champion)
    {
        Vector3 forearmDir = Vector3.Normalize(Limbs.Tail(u, "forearm.R") - Limbs.Head(u, "forearm.R"));
        Vector3 mid = Vector3.Lerp(u.Rig.Head[u.Rig["forearm.R"]], u.Rig.Tail[u.Rig["forearm.R"]], 0.50f);
        Matrix4x4 frame = LimbFrame.Along(u, "forearm.R", mid, forearmDir, ScreenPlane.Toward(u));

        float s = champion ? 1.28f : elite ? 1.14f : 1f;
        Vector2[] blade =
        [
            V(0.032f, 0.082f), V(0.082f * s, 0.060f),
            V(0.124f * s, -0.115f * s), V(0.032f, -0.075f),
        ];
        u.Rigid("forearm.R", Slab(MaterialSlot.Gunmetal, 0.042f, 0.008f, blade), frame);
        u.Rigid("forearm.R", Slab(MaterialSlot.Crystal, 0.028f, 0.005f,
            [V(0.082f * s, 0.056f), V(0.108f * s, 0.044f), V(0.136f * s, -0.122f * s), V(0.114f * s, -0.104f * s)]),
            frame);
    }

    /// <summary>Sculpts a clenched obsidian gauntlet with wrist cuff and glowing crystal knuckle bar.</summary>
    private static void AttachWardenRightFist(UnitBuild u, bool elite, bool champion)
    {
        Vector3 handDir = Vector3.Normalize(Limbs.Tail(u, "hand.R") - Limbs.Head(u, "hand.R"));
        Vector3 outFace = Vector3.Normalize((ScreenPlane.Toward(u) * 0.90f) - (ScreenPlane.Across(u) * 0.42f));
        Vector3 palm = Vector3.Lerp(u.Rig.Head[u.Rig["hand.R"]], u.Rig.Tail[u.Rig["hand.R"]], 0.48f);
        Matrix4x4 fist = LimbFrame.Along(u, "hand.R", palm, handDir, outFace);
        float gs = champion ? 1.24f : elite ? 1.12f : 1f;

        u.Rigid("hand.R", Cyl(MaterialSlot.Armor, 0.062f * gs, 0.052f * gs, 8), At(0f, -0.052f * gs, 0f) * fist);
        u.Rigid("hand.R", Cyl(MaterialSlot.Plate, 0.066f * gs, 0.020f * gs, 8), At(0f, -0.036f * gs, 0f) * fist);
        u.Rigid("hand.R", Box(MaterialSlot.Armor, 0.112f * gs, 0.128f * gs, 0.104f * gs, 0.020f),
            At(0f, 0.022f * gs, 0f) * fist);
        u.Rigid("hand.R", Box(MaterialSlot.Plate, 0.104f * gs, 0.042f * gs, 0.054f * gs, 0.010f),
            At(0f, 0.018f * gs, 0.038f * gs) * fist);
        u.Rigid("hand.R", Box(MaterialSlot.Crystal, 0.086f * gs, 0.028f * gs, 0.028f, 0.005f),
            At(0f, 0.026f * gs, 0.058f * gs) * fist);
        u.Rigid("hand.R", Box(MaterialSlot.Plate, 0.098f * gs, 0.056f * gs, 0.068f * gs, 0.014f),
            At(0f, 0.072f * gs, 0.014f * gs) * fist);
        if (champion)
        {
            u.Rigid("hand.R", Slab(MaterialSlot.Gunmetal, 0.036f, 0.006f,
                V(0.030f, -0.025f), V(0.088f * gs, -0.015f), V(0.115f * gs, 0.068f), V(0.035f, 0.052f)),
                At(0f, 0.010f * gs, 0f) * fist);
        }
    }

    private static void AttachWardenEdictSlab(UnitBuild u, bool elite, bool champion)
    {
        Vector3 grip = Vector3.Lerp(
            u.Rig.Head[u.Rig["hand.L"]], u.Rig.Head[u.Rig["f_middle.01.L"]], 0.5f);
        Vector3 face = Vector3.Normalize(
            (ScreenPlane.Toward(u) * 0.94f) + (ScreenPlane.Across(u) * 0.34f));
        Matrix4x4 shield = At(0.03f, 0.04f, 0.068f)
            * LimbFrame.Square(u, "hand.L", grip, face, Vector3.UnitY);

        // Forearm-braced mounting cuff anchoring the bulwark directly to the fist and forearm.
        u.Rigid("hand.L", Box(MaterialSlot.Armor, 0.11f, 0.16f, 0.095f, 0.014f),
            At(-0.02f, -0.02f, -0.042f) * shield);

        float w = champion ? 0.44f : elite ? 0.40f : 0.35f;
        float h = champion ? 0.96f : elite ? 0.88f : 0.78f;
        float d = 0.080f;

        Vector2[] tablet =
        [
            V(-w * 0.42f, -h * 0.50f), V(w * 0.42f, -h * 0.50f),
            V(w * 0.50f, -h * 0.40f), V(w * 0.50f, h * 0.36f),
            V(0f, h * 0.52f), V(-w * 0.50f, h * 0.36f), V(-w * 0.50f, -h * 0.40f),
        ];
        u.Rigid("hand.L", Slab(MaterialSlot.Gunmetal, d, 0.018f, tablet), shield);
        AttachWardenSlabRunes(u, shield, w, h, d, elite, champion);
    }

    private static void AttachWardenSlabRunes(
        UnitBuild u, Matrix4x4 slabAt, float w, float h, float d, bool elite, bool champion)
    {
        // Faceted Crystal gable & side edge bevels + carved glowing Void rune glyphs cleanly above the fist.
        u.Rigid("hand.L", Slab(MaterialSlot.Crystal, 0.024f, 0.005f,
            V(-w * 0.46f, h * 0.36f), V(0f, h * 0.53f), V(w * 0.46f, h * 0.36f),
            V(w * 0.36f, h * 0.32f), V(0f, h * 0.45f), V(-w * 0.36f, h * 0.32f)),
            At(0f, 0f, d * 0.48f) * slabAt);
        foreach (float side in new[] { -1f, 1f })
        {
            u.Rigid("hand.L", Box(MaterialSlot.Crystal, 0.024f, h * 0.62f, 0.024f, 0.004f),
                At(side * w * 0.44f, -0.02f * h, d * 0.45f) * slabAt);
        }

        u.Rigid("hand.L", Box(MaterialSlot.Energy, 0.026f, h * 0.48f, 0.020f, 0.004f),
            At(0f, 0.06f * h, (d * 0.52f) + 0.004f) * slabAt);
        int rows = elite ? 3 : 2;
        for (int k = 0; k < rows; k++)
        {
            float ry = (-0.06f + (k * 0.15f)) * h;
            float rw = (k % 2 == 0 ? 0.50f : 0.34f) * w;
            u.Rigid("hand.L", Box(MaterialSlot.Energy, rw, 0.028f, 0.020f, 0.004f),
                At(0f, ry, (d * 0.52f) + 0.004f) * slabAt);
        }

        if (champion)
        {
            u.Rigid("hand.L", Slab(MaterialSlot.Energy, 0.034f, 0.005f,
                V(-0.045f, 0f), V(0.045f, 0f), V(0f, 0.16f)),
                At(0f, (h * 0.52f) + 0.01f, 0f) * slabAt);
        }
    }

    private static void AttachWardenHalo(UnitBuild u)
    {
        Matrix4x4 halo = ViewerFrame.On(u, "head", new Vector3(0f, 1.93f, 0f), 0.22f);
        u.Rigid("head", Torus.Of(MaterialSlot.Energy, 0.28f, 0.024f, 28, 8).Moved(Rot(90f)), halo);
        u.Rigid("head", Torus.Of(MaterialSlot.Crystal, 0.23f, 0.015f, 28, 6).Moved(Rot(90f)),
            At(0f, 0f, -0.01f) * halo);
        foreach (float angle in new[] { -56f, 0f, 56f })
        {
            float rad = angle * MathF.PI / 180f;
            Vector3 p = new(MathF.Sin(rad) * 0.28f, MathF.Cos(rad) * 0.28f, 0f);
            u.Rigid("head", Slab(MaterialSlot.Crystal, 0.028f, 0.005f,
                V(0f, -0.048f), V(0.030f, 0f), V(0f, 0.066f), V(-0.030f, 0f)),
                Rot(0f, 0f, -angle) * At(p) * halo);
        }
    }
}
