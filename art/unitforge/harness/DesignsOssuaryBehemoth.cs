using System.Numerics;
using AstralBreach.Art.Units.Profile;
using PixelForge.Palette;
using PixelForge.Sdf;
using PixelForge.Shading;
using static Kit;

/// <summary>
/// Coral Leviathan (<c>ossuary_behemoth</c>): a massive low heavy reef-juggernaut beast on <see cref="BeastRig"/>
/// with a gaping fanged moray jaw glowing lime inside its throat, a curved angler lure arcing from its brow to
/// dangle a glowing lime lantern orb before its fangs, barnacle-crusted armored legs, and a dramatic branching
/// coral reef castle with mauve fan corals and lime polyps rising from its armored back. Elite adds double-layered
/// bleached-bone shell scutes across shoulders, chest, and haunches and a heavy horned bone visor plate shielding
/// the skull; Champion erupts into a towering reef citadel of giant sweeping coral-antler spires with glowing
/// polyps, twin angler lures, armored shoulder rams, an armored skull crest, and spiked shell-barding down legs
/// and tail.
/// </summary>
public static partial class Designs
{
    private static (float Z, float Y, float W, float H)[] LeviathanTorso =>
    [
        (-0.58f, 0.74f, 0.11f, 0.10f),
        (-0.44f, 0.75f, 0.21f, 0.18f),
        (-0.24f, 0.75f, 0.24f, 0.21f),
        (-0.02f, 0.74f, 0.26f, 0.24f),
        (0.20f, 0.74f, 0.28f, 0.27f),
        (0.38f, 0.78f, 0.26f, 0.26f),
        (0.51f, 0.85f, 0.20f, 0.20f),
        (0.58f, 0.90f, 0.15f, 0.15f),
    ];

    private static string[] LeviathanTrunk => ["pelvis", "spine1", "spine2", "chest"];

    private static Vector3[] LeviathanTail =>
    [
        new(0f, 0.76f, -0.52f),
        new(0f, 0.72f, -0.70f),
        new(0f, 0.65f, -0.86f),
        new(0f, 0.56f, -0.99f),
        new(0f, 0.49f, -1.08f),
    ];

    private static UnitBuild CoralLeviathan(Tier tier)
    {
        bool elite = tier >= Tier.Elite, champion = tier == Tier.Champion;
        float girth = elite ? 1.12f : 1f;
        var u = OssuaryPalette(new UnitBuild(new BeastRig(), UnitFaction.Ossuary))
            .Style(MaterialSlot.Abyss, SurfaceStyle.Matte(Rgb.FromHex("#0a0810")))
            .Style(MaterialSlot.Bone, TwoTone.Of("#e6dcc0", 0.10f, 0.04f))
            .Style(MaterialSlot.Plate, TwoTone.Of("#d8ccb0", 0.09f, 0.04f))
            .Bones(1.30f * girth, 0.78f, "humerus.L", "humerus.R", "radius.L", "radius.R",
                "femur.L", "femur.R", "tibia.L", "tibia.R", "meta.L", "meta.R")
            .Bones(1.25f, 1.10f, "neck1", "neck2")
            .Bones(1.22f, 1.14f, "head", "jaw")
            .Bones(1.18f, 0.88f, "tail1", "tail2", "tail3", "tail4")
            .Tilt("neck1", -14f)
            .Tilt("head", 8f)
            .Tilt("jaw", 24f)
            .Scaled(1.40f * tier.Size());

        LeviathanBody(u, elite, champion);
        LeviathanHeadAndJaw(u, elite, champion);
        LeviathanLegs(u, elite, champion);
        LeviathanTailPlates(u, champion);
        LeviathanReefCastle(u, elite, champion);
        LeviathanFanCorals(u, elite, champion);
        return u;
    }

    private static void LeviathanBody(UnitBuild u, bool elite, bool champion)
    {
        float g = elite ? 1.07f : 1f;
        Vector3[] path = [.. LeviathanTorso.Select(s => new Vector3(0f, s.Y, s.Z))];
        u.Soft(Shape.Sweep(MaterialSlot.Hide, path,
            [.. LeviathanTorso.Select(s => s.W * g)],
            [.. LeviathanTorso.Select(s => s.H * g)], 14, Vector3.UnitY), Id, LeviathanTrunk);

        Vector3[] neck =
        [
            new(0f, 0.85f, 0.43f), new(0f, 0.90f, 0.53f), new(0f, 0.95f, 0.61f), new(0f, 0.98f, 0.67f),
        ];
        u.Soft(Shape.Sweep(MaterialSlot.Hide, neck, [0.195f, 0.175f, 0.155f, 0.145f],
            [0.21f, 0.18f, 0.16f, 0.145f], 12, Vector3.UnitY), Id, "chest", "neck1", "neck2", "head");

        u.Rigid("chest", Box(MaterialSlot.Armor, 0.48f, 0.15f, 0.38f, 0.042f), Rot(-8f) * At(0f, 0.97f, 0.24f));
        u.Rigid("spine2", Box(MaterialSlot.Armor, 0.46f, 0.14f, 0.36f, 0.04f), At(0f, 0.94f, -0.02f));
        u.Rigid("pelvis", Box(MaterialSlot.Armor, 0.40f, 0.13f, 0.32f, 0.036f), Rot(10f) * At(0f, 0.90f, -0.34f));

        u.Pair("chest", Box(MaterialSlot.Armor, 0.11f, 0.24f, 0.32f, 0.028f),
            Rot(0f, 6f, -12f) * At(0.265f * g, 0.82f, 0.25f));
        u.Pair("pelvis", Box(MaterialSlot.Armor, 0.10f, 0.21f, 0.28f, 0.026f),
            Rot(0f, -6f, 10f) * At(0.235f * g, 0.78f, -0.34f));

        if (elite) LeviathanEliteScutes(u, champion);
    }

    private static void LeviathanEliteScutes(UnitBuild u, bool champion)
    {
        u.Rigid("chest", Box(MaterialSlot.Plate, 0.36f, 0.12f, 0.30f, 0.026f), Rot(-22f) * At(0f, 0.65f, 0.46f));
        u.Pair("chest", Slab(MaterialSlot.Plate, 0.068f, 0.018f,
            V(-0.16f, -0.08f), V(0.02f, -0.16f), V(0.19f, -0.04f), V(0.16f, 0.15f), V(-0.08f, 0.17f))
            .Moved(Rot(0f, 82f, -10f)), At(0.32f, 0.86f, 0.26f));
        u.Pair("pelvis", Slab(MaterialSlot.Plate, 0.062f, 0.016f,
            V(-0.13f, -0.07f), V(0.02f, -0.13f), V(0.16f, -0.04f), V(0.13f, 0.13f), V(-0.06f, 0.14f))
            .Moved(Rot(0f, 82f, 10f)), At(0.28f, 0.82f, -0.35f));

        if (!champion) return;

        u.Pair("chest", Box(MaterialSlot.Plate, 0.15f, 0.24f, 0.36f, 0.03f), Rot(10f) * At(0.31f, 0.87f, 0.38f));
        u.Pair("chest", Tube(MaterialSlot.Bone,
            [new(0.32f, 0.87f, 0.48f), new(0.35f, 0.92f, 0.65f), new(0.30f, 1.01f, 0.76f)],
            [0.056f, 0.042f, 0.016f], 8), Id);
    }

    private static void LeviathanHeadAndJaw(UnitBuild u, bool elite, bool champion)
    {
        u.Rigid("head", Ball(MaterialSlot.Hide, 0.155f, 0.112f, 0.148f, 14, 8), At(0f, 1.02f, 0.67f));
        Vector3[] snout = [new(0f, 1.018f, 0.73f), new(0f, 1.005f, 0.84f), new(0f, 0.994f, 0.96f)];
        u.Rigid("head", Shape.Sweep(MaterialSlot.Hide, snout, [0.128f, 0.106f, 0.078f],
            [0.072f, 0.062f, 0.048f], 12, Vector3.UnitY), Id);
        u.Rigid("head", Box(MaterialSlot.Abyss, 0.138f, 0.034f, 0.25f, 0.006f), At(0f, 0.946f, 0.83f));
        u.Rigid("head", Box(MaterialSlot.Abyss, 0.150f, 0.105f, 0.16f, 0.012f), At(0f, 0.935f, 0.715f));
        u.Rigid("head", Ball(MaterialSlot.Energy, 0.032f, 0.028f, 0.030f, 10, 6), At(0f, 0.945f, 0.695f));

        foreach (float z in new[] { 0.79f, 0.855f, 0.915f, 0.962f })
        {
            float dx = float.Lerp(0.092f, 0.056f, (z - 0.79f) / 0.172f);
            float h = z > 0.92f ? 0.078f : 0.058f;
            u.Pair("head", Spike(MaterialSlot.Bone, 0.016f, h, 5).Moved(Rot(172f)), At(dx, 0.962f, z));
        }

        u.Pair("head", Ball(MaterialSlot.Abyss, 0.044f, 0.040f, 0.054f, 10, 6), At(0.124f, 1.035f, 0.755f));
        u.With(Faces.CoralLeviathan(new Vector3(0.138f, 1.036f, 0.762f)));

        LeviathanLowerJaw(u);
        AttachAnglerLure(u, offsetX: champion ? 0.105f : 0f, lift: champion ? 1.06f : 1f,
            scale: champion ? 1.02f : 1f, mirrored: champion);
        if (elite) LeviathanSkullArmor(u, champion);
    }

    private static void LeviathanLowerJaw(UnitBuild u)
    {
        Vector3[] lower = [new(0f, 0.94f, 0.67f), new(0f, 0.922f, 0.79f), new(0f, 0.908f, 0.925f)];
        u.Rigid("jaw", Shape.Sweep(MaterialSlot.Hide, lower, [0.112f, 0.092f, 0.064f],
            [0.044f, 0.038f, 0.028f], 10, Vector3.UnitY), Id);
        Vector3[] abyss =
        [
            new(0f, 0.986f, 0.64f), new(0f, 0.970f, 0.73f),
            new(0f, 0.954f, 0.82f), new(0f, 0.938f, 0.91f),
        ];
        u.Rigid("jaw", Shape.Sweep(MaterialSlot.Abyss, abyss, [0.094f, 0.082f, 0.066f, 0.046f],
            [0.022f, 0.020f, 0.018f, 0.016f], 10, Vector3.UnitY), Id);
        foreach (float z in new[] { 0.78f, 0.845f, 0.905f })
        {
            float dx = float.Lerp(0.082f, 0.050f, (z - 0.78f) / 0.125f);
            u.Pair("jaw", Spike(MaterialSlot.Bone, 0.015f, z > 0.89f ? 0.072f : 0.052f, 5).Moved(Rot(8f)),
                At(dx, 0.942f, z));
        }
    }

    private static void LeviathanSkullArmor(UnitBuild u, bool champion)
    {
        u.Rigid("head", Box(MaterialSlot.Plate, 0.185f, 0.052f, 0.24f, 0.018f), Rot(10f) * At(0f, 1.08f, 0.81f));
        u.Pair("head", Tube(MaterialSlot.Bone,
            [new(0.075f, 1.085f, 0.74f), new(0.145f, 1.14f, 0.66f), new(0.18f, 1.19f, 0.54f)],
            [0.038f, 0.030f, 0.014f], 7), Id);
        if (!champion) return;

        Vector2[] crest =
        [
            V(-0.15f, 0f), V(-0.08f, 0.14f), V(0.04f, 0.23f), V(0.15f, 0.19f), V(0.13f, 0.02f),
        ];
        u.Rigid("head", Slab(MaterialSlot.Plate, 0.052f, 0.012f, crest).Moved(Rot(0f, 90f, 0f)),
            At(0f, 1.105f, 0.68f));
        u.Rigid("head", Tube(MaterialSlot.Bone,
            [new(0f, 1.13f, 0.76f), new(0f, 1.26f, 0.64f), new(0f, 1.36f, 0.51f)],
            [0.034f, 0.028f, 0.016f], 7), Id);
    }

    private static void AttachAnglerLure(UnitBuild u, float offsetX, float lift, float scale, bool mirrored)
    {
        foreach (float side in mirrored ? new[] { 1f, -1f } : new[] { 1f })
        {
            float sx = offsetX * side;
            Vector3[] stalk =
            [
                new(sx, 1.08f, 0.68f),
                new(sx * 1.18f, 1.27f * lift, 0.78f),
                new(sx * 1.25f, 1.29f * lift, 0.99f),
                new(sx * 1.20f, 1.15f * lift, 1.12f),
            ];
            u.Rigid("head", Tube(MaterialSlot.Hide, stalk, [0.028f, 0.024f, 0.020f, 0.017f], 7), Id);
            Vector3 tip = stalk[^1];
            u.Rigid("head", Ball(MaterialSlot.Bone, 0.028f, 0.022f, 0.028f, 8, 5), At(tip + new Vector3(0f, 0.014f,
                0f)));
            u.Rigid("head", Ball(MaterialSlot.Energy, 0.056f * scale, 0.064f * scale, 0.056f * scale, 10, 6),
                At(tip + new Vector3(0f, -0.040f, 0f)));
        }
    }

    private static void LeviathanLegs(UnitBuild u, bool elite, bool champion)
    {
        float g = champion ? 1.14f : elite ? 1.08f : 1f;
        Vector3[] fore =
        [
            new(0.15f, 0.85f, 0.31f), new(0.185f, 0.65f, 0.39f),
            new(0.185f, 0.42f, 0.31f), new(0.185f, 0.11f, 0.33f),
        ];
        u.SoftPair(Tube(MaterialSlot.Hide, fore, [0.132f * g, 0.115f * g, 0.092f * g, 0.076f * g], 10),
            Id, "scap.L", "humerus.L", "radius.L", "fpaw.L");

        Vector3[] hind =
        [
            new(0.14f, 0.81f, -0.40f), new(0.175f, 0.63f, -0.32f),
            new(0.185f, 0.46f, -0.25f), new(0.185f, 0.24f, -0.44f), new(0.185f, 0.09f, -0.40f),
        ];
        u.SoftPair(Tube(MaterialSlot.Hide, hind, [0.142f * g, 0.124f * g, 0.095f * g, 0.076f * g, 0.070f * g], 10),
            Id, "femur.L", "tibia.L", "meta.L", "hpaw.L");

        u.Pair("humerus.L", Box(MaterialSlot.Armor, 0.085f, 0.18f, 0.13f, 0.02f), At(0.24f * g, 0.62f, 0.38f));
        u.Pair("radius.L", Box(MaterialSlot.Armor, 0.08f, 0.18f, 0.11f, 0.018f), At(0.23f * g, 0.31f, 0.33f));
        u.Pair("femur.L", Box(MaterialSlot.Armor, 0.09f, 0.19f, 0.14f, 0.02f), At(0.24f * g, 0.63f, -0.34f));
        u.Pair("radius.L", Cyl(MaterialSlot.Plate, 0.036f, 0.04f, 8), Rot(0f, 0f, -72f) * At(0.275f * g, 0.35f, 0.33f));
        u.Pair("tibia.L", Cyl(MaterialSlot.Plate, 0.034f, 0.038f, 8), Rot(0f, 0f, -70f) * At(0.26f * g, 0.40f, -0.27f));

        u.Pair("fpaw.L", Ball(MaterialSlot.Armor, 0.102f * g, 0.058f, 0.118f, 10, 6), At(0.185f, 0.056f, 0.37f));
        u.Pair("hpaw.L", Ball(MaterialSlot.Armor, 0.094f * g, 0.054f, 0.110f, 10, 6), At(0.185f, 0.052f, -0.35f));
        foreach (float dx in new[] { -0.038f, 0f, 0.038f })
        {
            u.Pair("fpaw.L", Spike(MaterialSlot.Bone, 0.016f, 0.062f, 5).Moved(Rot(112f)),
                At(0.185f + dx, 0.044f, 0.45f));
            u.Pair("hpaw.L", Spike(MaterialSlot.Bone, 0.015f, 0.054f, 5).Moved(Rot(112f)),
                At(0.185f + dx, 0.04f, -0.27f));
        }
    }

    private static void LeviathanTailPlates(UnitBuild u, bool champion)
    {
        u.Soft(Tube(MaterialSlot.Hide, LeviathanTail, [0.112f, 0.090f, 0.070f, 0.054f, 0.038f], 9),
            Id, "pelvis", "tail1", "tail2", "tail3", "tail4");
        if (!champion) return;

        u.Pair("radius.L", Box(MaterialSlot.Plate, 0.10f, 0.24f, 0.14f, 0.02f), At(0.245f, 0.30f, 0.35f));
        u.Pair("radius.L", Spike(MaterialSlot.Bone, 0.028f, 0.105f, 5).Moved(Rot(-20f, 0f, -45f)),
            At(0.27f, 0.42f, 0.34f));
        u.Pair("meta.L", Box(MaterialSlot.Plate, 0.095f, 0.20f, 0.13f, 0.018f), At(0.24f, 0.22f, -0.44f));
        for (int k = 1; k <= 4; k++)
        {
            Vector3 p = LeviathanTail[k];
            u.Rigid($"tail{k}", Box(MaterialSlot.Plate, 0.12f - (k * 0.014f), 0.062f, 0.14f, 0.014f),
                Rot(20f) * At(p + new Vector3(0f, 0.046f, 0f)));
            u.Rigid($"tail{k}", Spike(MaterialSlot.Bone, 0.026f, 0.12f - (k * 0.014f), 5).Moved(Rot(-35f)),
                At(p + new Vector3(0f, 0.068f, 0f)));
        }
    }

    private static void LeviathanReefCastle(UnitBuild u, bool elite, bool champion)
    {
        float hScale = champion ? 1.56f : elite ? 1.24f : 1f;
        float rScale = champion ? 1.26f : elite ? 1.12f : 1f;

        u.Rigid("spine2", Ball(MaterialSlot.Hide, 0.24f, 0.11f, 0.30f, 12, 6), At(0f, 1.00f, 0.02f));
        CoralAntler(u, "chest", (new(0f, 1.01f, 0.20f), new(0f, 0.20f * hScale, 0.06f),
            new(0f, 0.40f * hScale, 0.02f)), 0.048f * rScale, glowTip: true, forkDir: new(0f, 0.18f, 0.12f));
        CoralAntler(u, "spine2", (new(0f, 1.01f, -0.02f), new(0f, 0.26f * hScale, -0.04f),
            new(0f, 0.50f * hScale, -0.08f)), 0.052f * rScale, glowTip: true,
            forkDir: champion ? new(0f, 0.22f, -0.14f) : null);

        foreach (float side in new[] { 1f, -1f })
        {
            CoralAntler(u, "chest", (new(side * 0.13f, 0.99f, 0.15f),
                new(side * 0.19f, 0.22f * hScale, 0.03f),
                new(side * 0.26f * hScale, 0.40f * hScale, 0.01f)),
                0.042f * rScale, glowTip: elite,
                forkDir: champion ? new(side * 0.14f, 0.16f, 0.06f) : null);
            CoralAntler(u, "spine2", (new(side * 0.13f, 0.98f, -0.08f),
                new(side * 0.21f, 0.18f * hScale, -0.07f),
                new(side * 0.29f * hScale, 0.35f * hScale, -0.13f)),
                0.040f * rScale, glowTip: champion,
                forkDir: elite ? new(side * 0.13f, 0.14f, -0.06f) : null);
        }
    }

    private static void LeviathanFanCorals(UnitBuild u, bool elite, bool champion)
    {
        Vector2[] fan =
        [
            V(-0.05f, 0f), V(-0.16f, 0.11f), V(-0.13f, 0.24f), V(-0.04f, 0.28f),
            V(0f, 0.33f), V(0.05f, 0.28f), V(0.14f, 0.23f), V(0.16f, 0.10f), V(0.05f, 0f),
        ];
        float fanScale = champion ? 1.44f : elite ? 1.22f : 0.95f;
        Shape fanSlab = Slab(MaterialSlot.Trim, 0.042f, 0.009f, fan);
        u.Pair("spine2", fanSlab.Moved(Matrix4x4.CreateScale(fanScale) * Rot(8f, 20f, -26f)),
            At(0.17f, 0.98f, -0.02f));
        if (elite)
        {
            u.Pair("chest", fanSlab.Moved(Matrix4x4.CreateScale(fanScale * 0.92f) * Rot(-10f, 24f, -32f)),
                At(0.18f, 1.00f, 0.18f));
        }
        if (champion)
        {
            u.Rigid("spine2", fanSlab.Moved(Matrix4x4.CreateScale(1.48f)), At(0f, 1.08f, -0.12f));
        }
    }

    private static void CoralAntler(UnitBuild u, string bone,
        (Vector3 Root, Vector3 Bend, Vector3 TipDelta) spine, float baseR, bool glowTip, Vector3? forkDir)
    {
        Vector3 mid = spine.Root + spine.Bend;
        Vector3 tip = spine.Root + spine.TipDelta;
        Vector3[] path = new Curve(spine.Root, Vector3.Lerp(spine.Root, mid, 0.6f), mid, tip).Path(6);
        float tipR = baseR * 0.56f;
        float[] radii = [.. Enumerable.Range(0, path.Length).Select(k => float.Lerp(baseR, tipR,
            k / (path.Length - 1f)))];
        u.Rigid(bone, Tube(MaterialSlot.Bone, path, radii, 7), Id);
        if (glowTip)
        {
            u.Rigid(bone, Ball(MaterialSlot.Energy, MathF.Max(0.034f, tipR * 1.15f), 8), At(tip));
        }
        if (forkDir is not { } dir) return;

        Vector3 branchTip = mid + dir;
        u.Rigid(bone, Tube(MaterialSlot.Bone, [mid, Vector3.Lerp(mid, branchTip, 0.55f), branchTip],
            [baseR * 0.68f, baseR * 0.54f, tipR * 0.85f], 6), Id);
        if (glowTip)
        {
            u.Rigid(bone, Ball(MaterialSlot.Energy, MathF.Max(0.030f, tipR * 1.05f), 7), At(branchTip));
        }
    }
}
