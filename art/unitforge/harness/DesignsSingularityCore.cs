using System.Numerics;
using AstralBreach.Art.Units.Profile;
using PixelForge.Palette;
using PixelForge.Sdf;
using PixelForge.Shading;
using static Kit;
using static MutedStyles;

/// <summary>
/// Singularity Core (<c>singularity_core</c>): an Act 3 Void structure boss on <see cref="StructureRig"/>. A stepped
/// cracked obsidian plinth veined with glowing magenta rift seams raises four symmetrical leaning corner tether
/// pylons tipped with floating violet crystal spires, suspending a pitch-black matte event-horizon sphere rimmed
/// in glowing magenta energy. The sphere is encircled by a crisp tilted flat crimson-and-magenta accretion disk
/// and two wide-open orthogonal gyroscope rings studded with lavender-steel nodes. Elite adds armored plinth
/// buttresses, taller armored tether pylons, and a doubled outer accretion ring; Champion adds a spiked Void
/// eclipse corona behind the black sphere, a crowning apex Void finial, and twin orbiting obsidian monolith shards.
/// </summary>
public static partial class Designs
{
    private static UnitBuild SingularityCore(Tier tier)
    {
        bool elite = tier >= Tier.Elite, champion = tier == Tier.Champion;
        float top = champion ? 2.52f : 2.18f;
        var u = new UnitBuild(new StructureRig(0.38f, 1.38f, top, 0.55f), UnitFaction.Void)
            .Standing(ProceduralRig.Idle, 0f)
            .Style(MaterialSlot.Stone, TwoTone.Of("#463854", 0.12f, 0.06f))
            .Style(MaterialSlot.Gunmetal, TwoTone.Of("#362e42", 0.08f, 0.06f))
            .Style(MaterialSlot.Plate, TwoTone.Of("#8c7ba0", 0.08f, 0.05f))
            .Style(MaterialSlot.Trim, TwoTone.Of("#d0405e", 0.10f, 0.06f))
            .Style(MaterialSlot.Crystal, Capped("#f254a4"))
            .Style(MaterialSlot.Abyss, TwoTone.Of("#08050e", 0.01f, 0.01f))
            .Style(MaterialSlot.Energy, Capped("#ff3a8a"))
            .Glow(Rgb.FromHex("#ff3a8a"))
            .Backdropped(Rgb.FromHex("#180c22"))
            .Scaled(1.36f * tier.Size());

        Matrix4x4 view = ViewerFrame.On(u, "base", Vector3.Zero);
        AttachSingularityPlinth(u, view, elite);
        AttachSingularityPylons(u, view, elite);
        AttachSingularityCoreAndRings(u, view, elite, champion);
        if (champion) AttachSingularityChampionExtras(u, view);
        return u;
    }

    private static void AttachSingularityPlinth(UnitBuild u, Matrix4x4 view, bool elite)
    {
        float r0 = elite ? 0.68f : 0.62f, r1 = elite ? 0.52f : 0.46f;
        u.Rigid("base", Faceted.Slab(MaterialSlot.Stone, 8, Faceted.Viewer, r0, 0f, 0.16f, 0.02f), view);
        u.Rigid("base", Faceted.Band(MaterialSlot.Energy, 8, Faceted.Viewer, r1 - 0.01f, r1 + 0.028f, 0.15f, 0.195f),
            view);
        u.Rigid("base", Faceted.Slab(MaterialSlot.Stone, 8, Faceted.Viewer, r1, 0.19f, 0.36f, 0.02f), view);
        u.Rigid("base", Faceted.Band(MaterialSlot.Gunmetal, 8, Faceted.Viewer, r1 - 0.015f, r1 + 0.02f, 0.31f, 0.37f),
            view);

        Symmetry.Pair(u, "base",
            Tube(MaterialSlot.Energy,
                [new(0.10f, 0.19f, r1 * 0.88f), new(0.18f, 0.26f, r1 * 0.88f), new(0.14f, 0.34f, r1 * 0.86f)],
                0.024f, 6),
            Id, view);
        Symmetry.Pair(u, "base",
            Tube(MaterialSlot.Energy,
                [new(0.22f, 0.02f, r0 * 0.88f), new(0.28f, 0.10f, r0 * 0.88f), new(0.24f, 0.15f, r0 * 0.86f)],
                0.024f, 6),
            Id, view);

        u.Rigid("shaft", Tube(MaterialSlot.Energy,
            [new(0f, 0.34f, 0f), new(0f, 0.72f, 0f), new(0f, 1.12f, 0f)],
            [0.058f, 0.048f, 0.042f], 8), view);

        if (!elite) return;
        Shape buttress = Slab(MaterialSlot.Gunmetal, 0.14f, 0.014f,
            V(0f, 0f), V(0.18f, 0f), V(0.14f, 0.26f), V(0.02f, 0.38f), V(0f, 0.38f));
        Symmetry.Pair(u, "base", buttress, Rot(0f, -24f, 0f) * At(r1 * 0.88f, 0.02f, 0.12f), view);
        Symmetry.Pair(u, "base", buttress, Rot(0f, 24f, 0f) * At(r1 * 0.88f, 0.02f, -0.12f), view);
    }

    private static void AttachSingularityPylons(UnitBuild u, Matrix4x4 view, bool elite)
    {
        float h = elite ? 0.74f : 0.64f;
        float topY = 0.14f + h;
        float w = elite ? 0.108f : 0.088f;
        Shape footing = Box(MaterialSlot.Stone, 0.16f, 0.16f, 0.16f, 0.014f);
        Shape pylon = Slab(MaterialSlot.Gunmetal, w, 0.012f,
            V(-w * 0.65f, 0.12f), V(w * 0.65f, 0.12f), V(0.032f, topY), V(-0.046f, topY));
        Shape spire = Faceted.Solid(MaterialSlot.Crystal, 4, Faceted.Viewer,
            V(0f, 0f), V(elite ? 0.075f : 0.062f, 0.09f), V(0f, elite ? 0.25f : 0.20f));

        (float X, float Z, float Lean)[] corners = [(0.45f, 0.24f, 10f), (0.55f, -0.18f, 8f)];
        foreach (var (cx, cz, lean) in corners)
        {
            Symmetry.Pair(u, "base", footing, At(cx, 0.08f, cz), view);
            Matrix4x4 baseAt = Rot(0f, 0f, lean) * At(cx, 0f, cz);
            Symmetry.Pair(u, "base", pylon, baseAt, view);
            if (elite)
            {
                Symmetry.Pair(u, "base", Box(MaterialSlot.Plate, w * 1.18f, 0.072f, w * 1.32f, 0.008f),
                    At(0f, topY - 0.14f, 0f) * baseAt, view);
            }
            Matrix4x4 tipAt = Rot(0f, 0f, lean * 0.5f) * At(cx - (MathF.Sin(lean * MathF.PI / 180f) * h),
                topY + 0.06f, cz);
            Symmetry.Pair(u, "base", spire, tipAt, view);
        }
    }

    private static void AttachSingularityCoreAndRings(UnitBuild u, Matrix4x4 view, bool elite, bool champion)
    {
        Vector3 corePos = new(0f, 1.48f, 0f);
        Matrix4x4 center = At(corePos) * view;

        float sphereR = 0.28f;
        u.Rigid("crown", Ball(MaterialSlot.Abyss, sphereR, 18), center);
        u.Rigid("crown", Torus.Of(MaterialSlot.Energy, sphereR + 0.014f, 0.024f, 28, 8).Moved(Rot(90f)),
            At(0f, 0f, -0.02f) * center);

        if (champion)
        {
            const int spikes = 8;
            for (int k = 0; k < spikes; k++)
            {
                Matrix4x4 ray = Rot(0f, 0f, (k + 0.5f) * (360f / spikes)) * At(0f, 0f, -0.065f) * center;
                u.Rigid("crown", Slab(MaterialSlot.Energy, 0.036f, 0.005f,
                    V(-0.072f, sphereR - 0.03f), V(0.072f, sphereR - 0.03f), V(0f, sphereR + 0.24f)), ray);
            }
        }

        // Crisp flat tilted accretion disk using flat-faced Lathe bands (zero tube-edge speckle).
        Matrix4x4 disk = Rot(14f, 0f, 0f) * center;
        float diskR = elite ? 0.80f : 0.72f;
        u.Rigid("ring", Faceted.Band(MaterialSlot.Energy, 28, Faceted.Viewer, diskR - 0.14f, diskR - 0.07f,
            -0.020f, 0.020f), disk);
        u.Rigid("ring", Faceted.Band(MaterialSlot.Trim, 28, Faceted.Viewer, diskR - 0.07f, diskR + 0.03f,
            -0.026f, 0.026f), disk);
        if (elite)
        {
            u.Rigid("ring", Faceted.Band(MaterialSlot.Trim, 32, Faceted.Viewer, diskR + 0.085f, diskR + 0.165f,
                -0.022f, 0.022f), disk);
        }

        AttachSingularityGyroRings(u, center, elite);
    }

    private static void AttachSingularityGyroRings(UnitBuild u, Matrix4x4 center, bool elite)
    {
        // Two wide-open orthogonal gyroscope rings (30 deg pitch, +/-45 deg roll) forming a crisp X-cage.
        float gyroR = elite ? 0.62f : 0.58f;
        float gyroW = elite ? 0.044f : 0.036f;
        Shape gyro = Faceted.Band(MaterialSlot.Gunmetal, 28, Faceted.Viewer, gyroR - gyroW, gyroR + gyroW,
            -0.028f, 0.028f);
        Symmetry.MatchedRings(u, "ring", gyro, 30f, 45f, center);

        Shape stud = Box(MaterialSlot.Plate, 0.076f, 0.076f, 0.076f, 0.01f);
        foreach (float side in new[] { -1f, 1f })
        {
            Matrix4x4 ringRot = Rot(30f, 0f, side * 45f) * center;
            foreach (float ang in new[] { 0f, 180f })
            {
                float r = ang * MathF.PI / 180f;
                u.Rigid("ring", stud, At(MathF.Cos(r) * gyroR, 0f, MathF.Sin(r) * gyroR) * ringRot);
            }
        }
    }

    private static void AttachSingularityChampionExtras(UnitBuild u, Matrix4x4 view)
    {
        Shape shard = Slab(MaterialSlot.Gunmetal, 0.11f, 0.014f,
            V(-0.06f, -0.26f), V(0.06f, -0.26f), V(0.095f, 0.08f), V(0f, 0.36f), V(-0.095f, 0.08f));
        Shape runeStripe = Box(MaterialSlot.Energy, 0.034f, 0.24f, 0.128f, 0.006f);
        Shape arc = Tube(MaterialSlot.Energy,
            [new(0.76f, 1.48f, 0f), new(0.94f, 1.54f, 0f), new(1.10f, 1.60f, 0f)],
            [0.034f, 0.036f, 0.032f], 6);

        Symmetry.Pair(u, "crown", arc, Id, view);
        Symmetry.Pair(u, "crown", shard, At(1.12f, 1.60f, 0f), view);
        Symmetry.Pair(u, "crown", runeStripe, At(1.12f, 1.64f, 0f), view);

        u.Rigid("crown", Tube(MaterialSlot.Energy,
            [new(0f, 1.88f, 0f), new(0f, 2.20f, 0f)], [0.048f, 0.038f], 6), view);
        Matrix4x4 apex = At(0f, 2.32f, 0f) * view;
        u.Rigid("crown", shard, apex);
        u.Rigid("crown", runeStripe, At(0f, 0.04f, 0f) * apex);
    }
}
