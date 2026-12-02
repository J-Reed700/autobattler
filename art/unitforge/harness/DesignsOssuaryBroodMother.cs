using System.Numerics;
using AstralBreach.Art.Units.Profile;
using PixelForge.Palette;
using PixelForge.Sdf;
using PixelForge.Shading;
using static Kit;

/// <summary>
/// Reef Matriarch (<c>ossuary_brood_mother</c>): a broad spiny crab-matriarch on <see cref="SpiderRig"/> with 8
/// stocky articulated crab legs arching cleanly outside her wide weathered-shell carapace, a fierce low dark
/// armoured brow visor with glowing lime slit eyes, two articulated mauve-and-bone feeder frond-arms reaching
/// forward and outward, and a sculpted bleached-bone coral cradle basket tilted toward the viewer heaped with
/// glowing lime egg sacs. Elite adds a heavy second row of bleached-bone carapace rim spikes, shell-sheathed
/// cradle ribs, a larger pulsing egg mound, and armored leg femurs; Champion raises a sweeping spiky coral
/// brood-throne around the egg mound, a bone-spiked mantis-crab brow crest, and twin sweeping serrated feeder
/// claws flanking a glowing queen carapace.
/// </summary>
public static partial class Designs
{
    private static LegPlan MatriarchLegs(float span) => new(
        [32f, 148f, 6f, 174f, -22f, 202f, -50f, 230f],
        Hip: V(0.32f * span, 0.44f),
        Knee: V(0.72f * span, 0.62f),
        Ankle: V(0.88f * span, 0.24f),
        Toe: V(0.84f * span, 0f));

    private static UnitBuild ReefMatriarch(Tier tier)
    {
        bool elite = tier >= Tier.Elite, champion = tier == Tier.Champion;
        float span = elite ? 1.08f : 1f;
        var rig = new SpiderRig(MatriarchLegs(span), hub: 0.42f, top: 1.08f);
        var u = OssuaryPalette(new UnitBuild(rig, UnitFaction.Ossuary))
            .Style(MaterialSlot.Abyss, SurfaceStyle.Matte(Rgb.FromHex("#0a0810")))
            .Style(MaterialSlot.Bone, TwoTone.Of("#e6dcc0", 0.10f, 0.04f))
            .Style(MaterialSlot.Plate, TwoTone.Of("#d8ccb0", 0.09f, 0.04f))
            .Tilt("body", 10f, 0f, 0f)
            .Scaled(1.18f * tier.Size());

        MatriarchCarapace(u, elite);
        MatriarchBrow(u, champion);
        MatriarchLegsAndClaws(u, elite, champion);
        MatriarchEggCradle(u, elite, champion);
        if (champion) MatriarchBroodThrone(u);
        MatriarchFeederArms(u, elite, champion);
        return u;
    }

    private static void MatriarchCarapace(UnitBuild u, bool elite)
    {
        float w = elite ? 1.08f : 1f;
        u.Rigid("body", Ball(MaterialSlot.Hide, 0.36f * w, 0.15f, 0.30f * w, 14, 7), At(0f, 0.42f, 0f));
        u.Rigid("body", Ball(MaterialSlot.Armor, 0.47f * w, 0.17f, 0.36f * w, 16, 8), At(0f, 0.51f, -0.02f));
        u.Rigid("body", Shell(MaterialSlot.Armor,
            [V(0.46f * w, 0.45f), V(0.49f * w, 0.51f), V(0.44f * w, 0.57f)],
            0.036f, 300f, new(1f, 0.78f), 270f, 20), Id);

        foreach (float angleDeg in new[] { 46f, 18f, -12f, -42f })
        {
            float a = angleDeg * MathF.PI / 180f;
            float rx = 0.44f * w * MathF.Cos(a), rz = 0.34f * w * MathF.Sin(a);
            u.Pair("body", Spike(MaterialSlot.Plate, 0.034f, 0.135f, 5)
                .Moved(Rot(0f, 0f, -68f) * Rot(0f, -angleDeg, 0f)), At(rx, 0.53f, rz));
        }

        if (!elite) return;

        foreach (float angleDeg in new[] { 32f, 2f, -28f })
        {
            float a = angleDeg * MathF.PI / 180f;
            float rx = 0.42f * w * MathF.Cos(a), rz = 0.33f * w * MathF.Sin(a);
            u.Pair("body", Spike(MaterialSlot.Bone, 0.036f, 0.165f, 5)
                .Moved(Rot(0f, 0f, -48f) * Rot(0f, -angleDeg, 0f)), At(rx, 0.58f, rz));
        }
    }

    private static void MatriarchBrow(UnitBuild u, bool champion)
    {
        u.Rigid("body", Box(MaterialSlot.Armor, 0.36f, 0.11f, 0.14f, 0.024f), At(0f, 0.50f, 0.31f));
        u.Rigid("body", Box(MaterialSlot.Abyss, 0.30f, 0.068f, 0.11f, 0.008f), At(0f, 0.465f, 0.355f));
        u.Rigid("body", Box(MaterialSlot.Plate, 0.38f, 0.042f, 0.14f, 0.012f), Rot(12f) * At(0f, 0.525f, 0.34f));
        u.Pair("body", Spike(MaterialSlot.Bone, 0.024f, 0.11f, 5).Moved(Rot(65f, 0f, -18f)),
            At(0.15f, 0.525f, 0.365f));
        u.With(Faces.ReefMatriarch(new Vector3(0f, 0.466f, 0.412f)) with { Seat = Seat.On("body") });

        if (!champion) return;

        u.Rigid("body", Box(MaterialSlot.Plate, 0.32f, 0.07f, 0.14f, 0.016f), Rot(14f) * At(0f, 0.58f, 0.25f));
        u.Rigid("body", Ball(MaterialSlot.Energy, 0.095f, 0.045f, 0.06f, 10, 6), At(0f, 0.61f, 0.25f));
        Vector2[] crest =
        [
            V(-0.23f, 0f), V(-0.19f, 0.14f), V(-0.08f, 0.09f), V(0f, 0.21f),
            V(0.08f, 0.09f), V(0.19f, 0.14f), V(0.23f, 0f),
        ];
        u.Rigid("body", Slab(MaterialSlot.Plate, 0.044f, 0.01f, crest), Rot(-18f) * At(0f, 0.56f, 0.34f));
        u.Pair("body", Tube(MaterialSlot.Bone,
            [new(0.16f, 0.56f, 0.34f), new(0.27f, 0.72f, 0.38f), new(0.32f, 0.85f, 0.32f)],
            [0.036f, 0.026f, 0.012f], 7), Id);
    }

    private static void MatriarchLegsAndClaws(UnitBuild u, bool elite, bool champion)
    {
        float fR = champion ? 0.064f : elite ? 0.058f : 0.052f;
        float tR = champion ? 0.050f : elite ? 0.044f : 0.038f;
        u.With(new JointedLegs
        {
            Femur = fR,
            Tibia = tR,
            Slot = MaterialSlot.Armor,
            Armour = elite ? MaterialSlot.Plate : null,
            Trim = elite ? MaterialSlot.Bone : MaterialSlot.Armor,
        });

        for (int k = 1; k <= 8; k++)
        {
            string shin = LegBones.Shin(k), thigh = LegBones.Thigh(k);
            Vector3 hip = u.Rig.Head[u.Rig[thigh]];
            Vector3 knee = u.Rig.Head[u.Rig[shin]];
            Vector3 ankle = u.Rig.Head[u.Rig[LegBones.Foot(k)]];
            Vector3 spoke = Vector3.Normalize((knee - hip) with { Y = 0f });
            u.Rigid(shin, Spike(MaterialSlot.Bone, fR * 0.72f, elite ? 0.145f : 0.11f, 5)
                .Moved(Matrix4x4.CreateFromQuaternion(Between(Vector3.UnitY,
                    Vector3.Normalize(Vector3.UnitY + (spoke * 0.35f)))) * At(knee)), Id);

            if (!champion) continue;
            Vector3 a = Vector3.Lerp(knee, ankle, 0.14f);
            Vector3 b = Vector3.Lerp(knee, ankle, 0.66f);
            u.Rigid(shin, Tube(MaterialSlot.Plate, [a, b], [tR * 1.44f, tR * 1.24f], 7), Id);
        }
    }

    private static void MatriarchEggCradle(UnitBuild u, bool elite, bool champion)
    {
        float m = champion ? 1.24f : elite ? 1.12f : 1f;
        u.Rigid("body", Ball(MaterialSlot.Hide, 0.32f * m, 0.14f, 0.26f * m, 14, 7), At(0f, 0.64f, -0.04f));

        Vector3[] eggs =
        [
            new(0f, 0.77f, -0.02f), new(-0.11f, 0.75f, 0.02f), new(0.11f, 0.75f, 0.02f),
            new(-0.07f, 0.76f, -0.11f), new(0.07f, 0.76f, -0.11f), new(0f, 0.84f, -0.06f),
            new(-0.17f, 0.71f, -0.06f), new(0.17f, 0.71f, -0.06f), new(0f, 0.73f, 0.10f),
        ];
        foreach (Vector3 e in eggs)
        {
            Vector3 pos = new(e.X * m, 0.64f + ((e.Y - 0.64f) * m), e.Z * m);
            u.Rigid("body", Ball(MaterialSlot.Energy, 0.068f * m, 0.076f * m, 0.066f * m, 9, 6), At(pos));
        }

        foreach (float angleDeg in new[] { 30f, -15f, -62f })
        {
            float a = angleDeg * MathF.PI / 180f;
            float cx = MathF.Cos(a), cz = MathF.Sin(a);
            Vector3[] rib =
            [
                new(0.32f * cx, 0.56f, 0.26f * cz - 0.04f),
                new(0.38f * cx * m, 0.72f, 0.31f * cz * m - 0.04f),
                new(0.28f * cx * m, 0.89f * m, 0.22f * cz * m - 0.04f),
            ];
            u.Pair("body", Tube(MaterialSlot.Bone, rib, [0.036f, 0.030f, 0.022f], 7), Id);
            if (elite)
            {
                Vector3[] sheath =
                [
                    new(0.35f * cx, 0.55f, 0.29f * cz - 0.04f),
                    new(0.415f * cx * m, 0.71f, 0.34f * cz * m - 0.04f),
                ];
                u.Pair("body", Tube(MaterialSlot.Plate, sheath, [0.038f, 0.030f], 7), Id);
            }
        }
    }

    private static void MatriarchBroodThrone(UnitBuild u)
    {
        Vector3[] centerSpire =
        [
            new(0f, 0.62f, -0.26f), new(0f, 0.96f, -0.34f), new(0f, 1.28f, -0.20f),
        ];
        u.Rigid("body", Tube(MaterialSlot.Bone, centerSpire, [0.064f, 0.050f, 0.026f], 8), Id);
        u.Rigid("body", Ball(MaterialSlot.Energy, 0.044f, 8), At(centerSpire[^1]));

        Vector3[] wingSpire =
        [
            new(0.28f, 0.60f, -0.22f),
            new(0.42f, 0.94f, -0.26f),
            new(0.36f, 1.20f, -0.10f),
        ];
        u.Pair("body", Tube(MaterialSlot.Bone, wingSpire, [0.054f, 0.042f, 0.024f], 7), Id);
        u.Pair("body", Ball(MaterialSlot.Energy, 0.038f, 7), At(wingSpire[^1]));
        u.Pair("body", Slab(MaterialSlot.Trim, 0.048f, 0.010f,
            V(-0.09f, 0f), V(-0.16f, 0.18f), V(0f, 0.34f), V(0.16f, 0.18f), V(0.09f, 0f))
            .Moved(Rot(-18f, 12f, -18f)), At(0.16f, 0.72f, -0.32f));
    }

    private static void MatriarchFeederArms(UnitBuild u, bool elite, bool champion)
    {
        float reach = champion ? 1.15f : elite ? 1.07f : 1f;
        float thick = champion ? 1.28f : elite ? 1.14f : 1f;

        Vector3[] arm =
        [
            new(0.28f, 0.43f, 0.24f),
            new(0.48f * reach, 0.42f, 0.38f * reach),
            new(0.58f * reach, 0.45f, 0.56f * reach),
            new(0.46f * reach, 0.43f, 0.72f * reach),
        ];
        u.Pair("body", Tube(MaterialSlot.Trim, arm,
            [0.048f * thick, 0.042f * thick, 0.036f * thick, 0.024f * thick], 8), Id);
        u.Pair("body", Ball(MaterialSlot.Bone, 0.050f * thick, 8), At(arm[1]));

        if (elite)
        {
            Vector3 c0 = Vector3.Lerp(arm[1], arm[2], 0.25f), c1 = Vector3.Lerp(arm[1], arm[2], 0.78f);
            u.Pair("body", Tube(MaterialSlot.Plate, [c0, c1], [0.058f * thick, 0.052f * thick], 7), Id);
        }

        MatriarchFeederTip(u, arm, reach, champion);
    }

    private static void MatriarchFeederTip(UnitBuild u, Vector3[] arm, float reach, bool champion)
    {
        if (!champion)
        {
            Vector2[] frond =
            [
                V(0f, 0f), V(0.07f, 0.10f), V(0.05f, 0.25f), V(0f, 0.34f), V(-0.06f, 0.17f),
            ];
            u.Pair("body", Slab(MaterialSlot.Trim, 0.032f, 0.008f, frond)
                .Moved(Matrix4x4.CreateScale(reach) * Rot(52f, -14f, -24f)), At(arm[2]));
            return;
        }

        Vector2[] upperClaw =
        [
            V(-0.04f, 0f), V(0.08f, 0.12f), V(0.14f, 0.30f), V(0.03f, 0.44f),
            V(-0.05f, 0.32f), V(-0.01f, 0.24f), V(-0.06f, 0.17f), V(-0.02f, 0.08f),
        ];
        u.Pair("body", Slab(MaterialSlot.Plate, 0.044f, 0.010f, upperClaw)
            .Moved(Rot(58f, -10f, -18f)), At(arm[2]));
        u.Pair("body", Tube(MaterialSlot.Bone,
            [arm[2] + new Vector3(0f, -0.02f, 0.02f), arm[3] + new Vector3(-0.04f, -0.03f, 0.10f)],
            [0.034f, 0.018f], 6), Id);
    }
}
