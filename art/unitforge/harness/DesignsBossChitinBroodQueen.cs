using System.Numerics;
using AstralBreach.Art.Units.Profile;
using PixelForge.Palette;
using PixelForge.Sdf;
using PixelForge.Shading;
using static Kit;
using static MutedStyles;

/// <summary>
/// Blight Brood Mother (<c>boss_chitin_brood_queen</c>): a clean, iconic Blight/Swarm matriarch queen on
/// <see cref="SpiderRig"/> with bold 3-value separation (dark chitin carapace, crisp bone-ivory royal crown/plates,
/// and a luminous toxic-green brood-sac abdomen). Stands on 4 sturdy, cleanly spaced dark-chitin legs with 2 sleek
/// side-held raptorial forelimbs tipped in glowing toxic-green blades, an upright dark-chitin thorax, a clearly
/// readable mantis/wasp queen head with glowing toxic-green eyes and dark-cavity mandibles under a 3-prong bone
/// queen crown, and a smooth chitin-ribbed toxic-green brood-sac abdomen rising cleanly behind her. Elite adds a
/// taller bone crown, armored royal bone-ivory carapace wing-plates, and twin lateral brood-sac pods; Champion
/// crowns her with a towering 3-prong bone tiara with a glowing brood-gem, dual-tier carapace wing-plates, larger
/// double-edged toxic-green raptorial blades, and an expanded triple-pod luminous brood-sac abdomen.
/// </summary>
public static partial class Designs
{
    private static LegPlan BroodQueenLegs(float span) => new(
        [8f, 142f, -38f, 198f],
        Hip: V(0.28f * span, 0.56f),
        Knee: V(0.74f * span, 0.80f),
        Ankle: V(0.90f * span, 0.28f),
        Toe: V(0.84f * span, 0f));

    private static UnitBuild BossChitinBroodQueen(Tier tier)
    {
        bool elite = tier >= Tier.Elite, champion = tier == Tier.Champion;
        float span = champion ? 1.12f : elite ? 1.06f : 1f;
        var rig = new SpiderRig(BroodQueenLegs(span), hub: 0.54f, top: 1.62f);
        var u = StyleBroodQueen(new UnitBuild(rig, UnitFaction.Ossuary))
            .Standing(ProceduralRig.Idle, 0f)
            .Faced(-18f)
            .Scaled(1.48f * tier.Size());

        BroodQueenLegs4(u, elite, champion);
        BroodQueenThoraxAndAbdomen(u, elite, champion);
        BroodQueenHeadAndCrown(u, elite, champion);
        BroodQueenRaptorialArms(u, elite, champion);
        if (elite) BroodQueenWingPlates(u, champion);
        return u;
    }

    private static UnitBuild StyleBroodQueen(UnitBuild u) => u
        .Style(MaterialSlot.Abyss, SurfaceStyle.Matte(Rgb.FromHex("#09070e")))
        .Style(MaterialSlot.Hide, TwoTone.Of("#2c2030", 0.08f, 0.04f))
        .Style(MaterialSlot.Armor, TwoTone.Of("#46384a", 0.09f, 0.04f))
        .Style(MaterialSlot.Trim, TwoTone.Of("#68506e", 0.09f, 0.04f))
        .Style(MaterialSlot.Bone, TwoTone.Of("#e8dfc4", 0.10f, 0.04f))
        .Style(MaterialSlot.Plate, TwoTone.Of("#d6cbb0", 0.09f, 0.04f))
        .Style(MaterialSlot.Crystal, new SurfaceStyle(
            PaletteRamp.Create(Rgb.FromHex("#42c416"), new RampStyle(3, 0.24f, 0.14f, 0f, 1.2f)), 0f, 1f, true))
        .Style(MaterialSlot.Energy, Ember("#7cff3a"))
        .Glow(Rgb.FromHex("#7cff3a"))
        .Backdropped(Rgb.FromHex("#0a1e14"));

    private static void BroodQueenLegs4(UnitBuild u, bool elite, bool champion)
    {
        float fR = champion ? 0.086f : elite ? 0.078f : 0.070f;
        float tR = champion ? 0.062f : elite ? 0.056f : 0.050f;
        u.With(new JointedLegs
        {
            Femur = fR,
            Tibia = tR,
            Slot = MaterialSlot.Hide,
            Armour = elite ? MaterialSlot.Armor : null,
            Trim = MaterialSlot.Armor,
        });
        if (!champion) return;
        for (int k = 1; k <= 4; k++)
        {
            string shin = LegBones.Shin(k);
            Vector3 knee = u.Rig.Head[u.Rig[shin]], ankle = u.Rig.Head[u.Rig[LegBones.Foot(k)]];
            Vector3 a = Vector3.Lerp(knee, ankle, 0.12f), b = Vector3.Lerp(knee, ankle, 0.65f);
            u.Rigid(shin, Tube(MaterialSlot.Armor, [a, b], [tR * 1.38f, tR * 1.18f], 7), Id);
        }
    }

    private static void BroodQueenThoraxAndAbdomen(UnitBuild u, bool elite, bool champion)
    {
        float g = champion ? 1.14f : elite ? 1.07f : 1f;
        Vector3[] thorax =
        [
            new(0f, 0.54f, 0.02f), new(0f, 0.80f, 0.06f),
            new(0f, 1.08f, 0.10f), new(0f, 1.34f, 0.14f),
        ];
        u.Rigid("body", Shape.Sweep(MaterialSlot.Hide, thorax,
            [0.22f * g, 0.21f * g, 0.19f * g, 0.14f * g],
            [0.20f * g, 0.19f * g, 0.17f * g, 0.12f * g], 14, Vector3.UnitZ), Id);

        foreach (float y in new[] { 0.78f, 1.04f })
        {
            float r = (y > 0.9f ? 0.21f : 0.23f) * g;
            u.Rigid("body", Shell(MaterialSlot.Armor, [V(r, y - 0.07f), V(r * 0.96f, y + 0.07f)],
                0.028f, 220f, new(1f, 0.88f), 90f, 14), At(0f, 0f, 0.08f));
        }

        BroodQueenAbdomen(u, elite, champion);
    }

    private static void BroodQueenAbdomen(UnitBuild u, bool elite, bool champion)
    {
        float m = champion ? 1.24f : elite ? 1.12f : 1f;
        Vector3[] sacPath =
        [
            new(0f, 0.74f, -0.18f), new(0f, 0.96f, -0.44f),
            new(0f, 1.26f, -0.70f), new(0f, 1.48f, -0.84f),
        ];
        u.Rigid("body", Shape.Sweep(MaterialSlot.Crystal, sacPath,
            [0.16f * m, 0.34f * m, 0.31f * m, 0.12f * m],
            [0.15f * m, 0.32f * m, 0.29f * m, 0.11f * m], 16, Vector3.UnitY), Id);

        for (int k = 0; k < 3; k++)
        {
            float t = 0.26f + (k * 0.22f);
            Vector3 p = Vector3.Lerp(sacPath[0], sacPath[3], t);
            float r = (k == 0 ? 0.27f : k == 1 ? 0.33f : 0.24f) * m;
            u.Rigid("body", Torus.Of(MaterialSlot.Hide, r, 0.036f * m, 18, 7).Moved(Rot(44f)), At(p));
        }

        u.Rigid("body", Spike(MaterialSlot.Armor, 0.09f * m, 0.24f * m, 8).Moved(Rot(-48f)),
            At(sacPath[^1]));

        if (!elite) return;
        float podR = champion ? 0.15f : 0.12f;
        Symmetry.Pair(u, "body", Ball(MaterialSlot.Crystal, podR, 10),
            At(0.32f * m, 1.16f, -0.58f), ViewerFrame.On(u, "body", Vector3.Zero));
        if (!champion) return;
        u.Rigid("body", Ball(MaterialSlot.Crystal, 0.16f, 10), At(0f, 1.56f, -0.76f));
    }

    private static void BroodQueenHeadAndCrown(UnitBuild u, bool elite, bool champion)
    {
        Matrix4x4 head = ViewerFrame.On(u, "body", new Vector3(0f, 1.46f, 0.20f));
        Vector2[] cranium =
        [
            V(-0.19f, 0.06f), V(-0.13f, 0.15f), V(0f, 0.18f),
            V(0.13f, 0.15f), V(0.19f, 0.06f), V(0.11f, -0.05f),
            V(0.06f, -0.11f), V(-0.06f, -0.11f), V(-0.11f, -0.05f),
        ];
        u.Rigid("body", Slab(MaterialSlot.Armor, 0.18f, 0.024f, cranium), head);
        u.Rigid("body", Box(MaterialSlot.Abyss, 0.24f, 0.062f, 0.09f, 0.008f), At(0f, 0.055f, 0.08f) * head);

        Vector3 eyeAt = Vector3.Transform(new Vector3(0f, 0.056f, 0.128f), head);
        Vector3 eyeNorm = Vector3.Normalize(Vector3.TransformNormal(Vector3.UnitZ, head));
        u.With(Faces.BroodQueenEyes(eyeAt, eyeNorm) with { Seat = Seat.On("body") });

        u.Rigid("body", Box(MaterialSlot.Abyss, 0.14f, 0.10f, 0.11f, 0.01f), At(0f, -0.065f, 0.075f) * head);
        foreach (float side in new[] { -1f, 1f })
        {
            Vector3[] mandible =
            [
                new(side * 0.10f, -0.03f, 0.06f),
                new(side * 0.18f, -0.08f, 0.14f),
                new(side * 0.08f, -0.14f, 0.17f),
            ];
            u.Rigid("body", Tube(MaterialSlot.Bone, mandible, [0.032f, 0.024f, 0.008f], 7), head);
        }

        BroodQueenCrown(u, head, elite, champion);
    }

    private static void BroodQueenCrown(UnitBuild u, Matrix4x4 head, bool elite, bool champion)
    {
        float h = champion ? 0.38f : elite ? 0.27f : 0.18f;
        float w = champion ? 1.24f : elite ? 1.12f : 1f;
        Vector2[] crown =
        [
            V(-0.19f * w, 0f), V(-0.24f * w, h * 0.72f), V(-0.09f * w, h * 0.34f),
            V(0f, h), V(0.09f * w, h * 0.34f), V(0.24f * w, h * 0.72f), V(0.19f * w, 0f),
        ];
        u.Rigid("body", Slab(MaterialSlot.Bone, 0.048f, 0.01f, crown), At(0f, 0.14f, 0.02f) * head);
        if (!champion) return;
        u.Rigid("body", Ball(MaterialSlot.Hide, 0.068f, 0.088f, 0.042f, 10, 6), At(0f, 0.22f, 0.036f) * head);
        u.Rigid("body", Ball(MaterialSlot.Energy, 0.046f, 0.066f, 0.046f, 10, 6), At(0f, 0.22f, 0.050f) * head);
    }

    private static void BroodQueenRaptorialArms(UnitBuild u, bool elite, bool champion)
    {
        Matrix4x4 pivot = ViewerFrame.On(u, "body", new Vector3(0f, 1.22f, 0.14f));
        float s = champion ? 1.18f : elite ? 1.09f : 1f;
        foreach (float side in new[] { -1f, 1f })
        {
            Vector3 sh = new(side * 0.18f, 0.02f, 0.02f);
            Vector3 elbow = new(side * 0.44f * s, -0.02f, 0.08f);
            Vector3 wrist = new(side * 0.64f * s, 0.06f * s, 0.18f);
            u.Rigid("body", Ball(MaterialSlot.Armor, 0.082f * s, 9), At(sh) * pivot);
            u.Rigid("body", Tube(MaterialSlot.Hide, [sh, elbow, wrist],
                [0.058f * s, 0.052f * s, 0.046f * s], 8), pivot);
            u.Rigid("body", Ball(MaterialSlot.Armor, 0.062f * s, 8), At(elbow) * pivot);

            Matrix4x4 bladeAt = Matrix4x4.CreateScale(side * s, s, s) * At(wrist) * pivot;
            Vector2[] spine =
            [
                V(-0.02f, 0.05f), V(0.18f, 0.02f), V(0.32f, -0.18f),
                V(0.24f, -0.40f), V(0.14f, -0.22f), V(0.02f, -0.06f),
            ];
            u.Rigid("body", Slab(MaterialSlot.Armor, 0.036f, 0.008f, spine), bladeAt);
            Vector2[] edge =
            [
                V(0.06f, -0.02f), V(0.22f, -0.14f), V(0.27f, -0.42f),
                V(0.14f, -0.24f), V(0.01f, -0.08f),
            ];
            u.Rigid("body", Slab(MaterialSlot.Energy, 0.028f, 0.006f, edge), bladeAt);
        }
    }

    private static void BroodQueenWingPlates(UnitBuild u, bool champion)
    {
        Matrix4x4 back = ViewerFrame.On(u, "body", new Vector3(0f, 1.28f, 0.06f), behind: 0.10f);
        float s = champion ? 1.28f : 1f;
        Vector2[] wing =
        [
            V(0.12f, -0.10f), V(0.46f * s, 0.04f), V(0.58f * s, 0.34f * s),
            V(0.32f * s, 0.28f * s), V(0.14f, 0.12f),
        ];
        Symmetry.Pair(u, "body", Slab(MaterialSlot.Plate, 0.042f, 0.01f, wing), Id, back);
        if (!champion) return;

        Vector2[] upperWing =
        [
            V(0.16f, 0.12f), V(0.54f, 0.32f), V(0.72f, 0.62f), V(0.38f, 0.44f), V(0.18f, 0.24f),
        ];
        Symmetry.Pair(u, "body", Slab(MaterialSlot.Bone, 0.040f, 0.01f, upperWing),
            At(0f, 0f, -0.03f), back);
    }
}
