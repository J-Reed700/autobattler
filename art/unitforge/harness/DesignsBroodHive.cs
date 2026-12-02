using System.Numerics;
using AstralBreach.Art.Units.Profile;
using PixelForge.Palette;
using PixelForge.Sdf;
using PixelForge.Shading;
using static Kit;

/// <summary>
/// Abyssal Brood Hive (<c>ossuary_brood_hive</c>): an Abyssal Verdance (Ossuary) reef structure on
/// <see cref="StructureRig"/>. A ribbed weathered-shell and bleached-bone mound anchors symmetrically and sprouts a
/// sculptural cluster of six tall organic barnacle tube chimneys of staggered heights with flared mauve mouths
/// glowing with lime honeycomb brood cells. Elite wraps the mound in overlapping shell armour skirts and builds
/// calcified barnacle ridges and shell cuffs up the chimneys; Champion surges the central chimney high above the
/// cluster, crowned by a wide scalloped mauve-and-bone fan coral crest studded with glowing lime polyps.
/// </summary>
public static partial class Designs
{
    private static UnitBuild BroodHive(Tier tier)
    {
        bool elite = tier >= Tier.Elite, champion = tier == Tier.Champion;
        float top = champion ? 2.48f : 1.72f;
        var lime = new RampStyle(Steps: 2, ShadowDrop: 0.04f, HighlightLift: 0.02f, HueShiftDegrees: 0f,
            ChromaScale: 1.1f);
        var u = new UnitBuild(new StructureRig(0.38f, 1.48f, top, 0.50f), UnitFaction.Ossuary)
            .Standing(ProceduralRig.Idle, 0f)
            .Style(MaterialSlot.Armor, TwoTone.Of("#8a7f72", 0.09f, 0.04f))
            .Style(MaterialSlot.Plate, TwoTone.Of("#d4c6a6", 0.10f, 0.04f))
            .Style(MaterialSlot.Trim, TwoTone.Of("#9b6b8e", 0.10f, 0.04f))
            .Style(MaterialSlot.Bone, TwoTone.Of("#e8dfc6", 0.09f, 0.04f))
            .Style(MaterialSlot.Cloth, TwoTone.Of("#4a3552", 0.09f, 0.04f))
            .Style(MaterialSlot.Stone, TwoTone.Of("#645a56", 0.10f, 0.04f))
            .Style(MaterialSlot.Energy, new SurfaceStyle(PaletteRamp.Create(Rgb.FromHex("#8ae840"), lime), 0f, 1f,
                true))
            .Glow(Rgb.FromHex("#9cff4a"))
            .Backdropped(Rgb.FromHex("#0e2226"))
            .Scaled(1.18f * tier.Size());

        Matrix4x4 view = ViewerFrame.On(u, "base", Vector3.Zero);
        AttachHiveMound(u, view, elite);
        AttachHiveChimneys(u, view, elite, champion);
        if (champion) AttachHiveFanCoral(u, view);
        return u;
    }

    private static void AttachHiveMound(UnitBuild u, Matrix4x4 view, bool elite)
    {
        float moundR = elite ? 0.60f : 0.55f;
        Vector2[] mound =
        [
            V(0f, 0f), V(moundR, 0f), V(moundR * 0.94f, 0.14f),
            V(moundR * 0.72f, 0.30f), V(0.28f, 0.42f), V(0f, 0.45f),
        ];
        u.Rigid("base", Shape.Lathe(MaterialSlot.Armor, mound, 18, smoothProfile: true), view);
        u.Rigid("base", Cyl(MaterialSlot.Stone, moundR * 1.04f, 0.08f, 16, 0.015f), At(0f, 0.04f, 0f) * view);

        Shape frontFlankRib = Tube(MaterialSlot.Plate,
            [new(0.16f, 0.41f, 0.16f), new(0.31f, 0.27f, 0.31f), new(0.41f, 0.09f, 0.39f)],
            [0.046f, 0.052f, 0.044f], 8);
        Shape outerRib = Tube(MaterialSlot.Plate,
            [new(0.22f, 0.39f, 0.02f), new(0.45f, 0.25f, 0.06f), new(0.55f, 0.09f, 0.08f)],
            [0.046f, 0.052f, 0.044f], 8);
        Symmetry.Pair(u, "base", [frontFlankRib, outerRib], Id, view);
        u.Rigid("base", Tube(MaterialSlot.Plate,
            [new(0f, 0.40f, 0.22f), new(0f, 0.25f, 0.45f), new(0f, 0.09f, 0.54f)],
            [0.048f, 0.054f, 0.046f], 8), view);

        if (!elite) return;
        // Overlapping shell armour skirts wrapping the mound cleanly with pale bone edge plates.
        Shape lowSkirt = Slab(MaterialSlot.Armor, 0.24f, 0.022f,
            V(0.28f, 0.04f), V(0.74f, 0.04f), V(0.68f, 0.19f), V(0.30f, 0.25f));
        Shape lowFoot = Slab(MaterialSlot.Plate, 0.25f, 0.012f,
            V(0.54f, 0.04f), V(0.75f, 0.04f), V(0.72f, 0.11f), V(0.52f, 0.11f));
        Shape upperSkirt = Slab(MaterialSlot.Armor, 0.20f, 0.020f,
            V(0.18f, 0.22f), V(0.58f, 0.20f), V(0.52f, 0.36f), V(0.22f, 0.44f));
        Symmetry.Pair(u, "base", [lowSkirt, lowFoot], Rot(0f, -14f, 0f) * At(0f, 0f, 0.12f), view);
        Symmetry.Pair(u, "base", [lowSkirt, upperSkirt], Rot(0f, 22f, 0f) * At(0f, 0f, -0.14f), view);
        u.Rigid("base", Shell(MaterialSlot.Armor, [V(0.59f, 0.06f), V(0.54f, 0.21f)], 0.055f, 80f,
            null, 90f, 12), view);
    }

    private static void AttachHiveChimneys(UnitBuild u, Matrix4x4 view, bool elite, bool champion)
    {
        float g = elite ? 1.16f : 1.0f;

        // 1. Center-back tall chimney (surges well above the cluster in Champion).
        float tallTop = champion ? 1.98f : 1.48f;
        float tallR = (champion ? 0.155f : 0.118f) * g;
        AttachBarnacleChimney(u, "shaft",
            [new(0f, 0.32f, -0.06f), new(0f, 0.90f, -0.08f), new(0f, tallTop, -0.04f)],
            tallR, elite, view, tiltTowardViewer: 0.45f);

        // 2. Center-front shorter chimney showing its glowing honeycomb mouth clearly.
        AttachBarnacleChimney(u, "shaft",
            [new(0f, 0.28f, 0.18f), new(0f, 0.56f, 0.26f), new(0f, 0.80f, 0.28f)],
            0.102f * g, elite, view, tiltTowardViewer: 0.65f);

        // 3 & 4. Symmetric mid-height flanking pair.
        AttachPairedChimney(u, view,
            [new(0.18f, 0.28f, 0.02f), new(0.28f, 0.78f, 0.02f), new(0.30f, 1.24f, 0.04f)],
            0.106f * g, elite, tiltTowardViewer: 0.45f);

        // 5 & 6. Symmetric outer low-mid flanking pair.
        AttachPairedChimney(u, view,
            [new(0.28f, 0.22f, 0.10f), new(0.42f, 0.56f, 0.14f), new(0.46f, 0.90f, 0.16f)],
            0.095f * g, elite, tiltTowardViewer: 0.52f);
    }

    private static void AttachPairedChimney(
        UnitBuild u, Matrix4x4 view, Vector3[] path, float r, bool elite, float tiltTowardViewer)
    {
        float[] radii = [r * 1.28f, r * 0.92f, r * 1.06f];
        var shapes = new List<Shape> { Tube(MaterialSlot.Bone, path, radii, 10) };
        AddChimneyRidgeShapes(shapes, path, r, elite);
        Vector3 dir = Vector3.Normalize(path[^1] - path[^2]);
        Vector3 aim = Vector3.Normalize(dir + new Vector3(0f, 0.18f, tiltTowardViewer));
        Matrix4x4 mouthAt = Matrix4x4.CreateFromQuaternion(Between(Vector3.UnitY, aim)) * At(path[^1]);
        AddChimneyMouthShapes(shapes, r, mouthAt);
        Symmetry.Pair(u, "shaft", shapes, Id, view);
    }

    private static void AttachBarnacleChimney(
        UnitBuild u, string bone, Vector3[] path, float r, bool elite, Matrix4x4 view, float tiltTowardViewer)
    {
        float[] radii = [r * 1.28f, r * 0.92f, r * 1.06f];
        var shapes = new List<Shape> { Tube(MaterialSlot.Bone, path, radii, 10) };
        AddChimneyRidgeShapes(shapes, path, r, elite);
        Vector3 dir = Vector3.Normalize(path[^1] - path[^2]);
        Vector3 aim = Vector3.Normalize(dir + new Vector3(0f, 0.18f, tiltTowardViewer));
        Matrix4x4 mouthAt = Matrix4x4.CreateFromQuaternion(Between(Vector3.UnitY, aim)) * At(path[^1]);
        AddChimneyMouthShapes(shapes, r, mouthAt);
        foreach (Shape s in shapes) u.Rigid(bone, s, view);
    }

    private static void AddChimneyRidgeShapes(List<Shape> shapes, Vector3[] path, float r, bool elite)
    {
        if (!elite) return;
        foreach (float t in new[] { 0.35f, 0.65f })
        {
            Vector3 c = Vector3.Lerp(path[0], path[1], t);
            shapes.Add(Cyl(MaterialSlot.Armor, r * 1.32f, 0.12f, 10, 0.014f).Moved(At(c)));
        }
        foreach (float sx in new[] { -1f, 1f })
        {
            Vector3[] ridge =
            [
                path[0] + new Vector3(sx * r * 0.96f, 0.04f, 0f),
                path[1] + new Vector3(sx * r * 0.84f, 0f, 0f),
                Vector3.Lerp(path[1], path[2], 0.60f) + new Vector3(sx * r * 0.82f, 0f, 0f),
            ];
            shapes.Add(Tube(MaterialSlot.Plate, ridge, [r * 0.44f, r * 0.36f, r * 0.26f], 6));
        }
    }

    private static void AddChimneyMouthShapes(List<Shape> shapes, float r, Matrix4x4 mouthAt)
    {
        float lipR = r * 1.48f;
        shapes.Add(Shell(MaterialSlot.Trim, [V(r * 0.95f, -0.07f), V(lipR, 0.01f)], 0.030f, 360f, null, 90f, 12)
            .Moved(mouthAt));
        shapes.Add(Torus.Of(MaterialSlot.Trim, lipR * 0.96f, 0.034f, 16, 7).Moved(At(0f, 0.01f, 0f) * mouthAt));

        // Continuous glowing lime brood bed with 3 chunky merged brood-cell domes (zero speckle).
        shapes.Add(Dome(MaterialSlot.Energy, lipR * 0.84f, r * 0.42f, seg: 12).Moved(At(0f, 0.002f, 0f) * mouthAt));
        float cellR = r * 0.52f;
        for (int k = 0; k < 3; k++)
        {
            float a = (k * MathF.Tau / 3f) + 0.52f;
            float ringR = lipR * 0.34f;
            shapes.Add(Ball(MaterialSlot.Energy, cellR, cellR * 0.72f, cellR, 8, 5)
                .Moved(At(MathF.Cos(a) * ringR, 0.018f, MathF.Sin(a) * ringR) * mouthAt));
        }
    }

    private static void AttachHiveFanCoral(UnitBuild u, Matrix4x4 view)
    {
        Matrix4x4 crest = At(0f, 1.94f, -0.08f) * view;
        // Wide scalloped mauve sea-fan coral crest with branching bone venation and glowing lime polyps.
        Shape fanBody = Slab(MaterialSlot.Trim, 0.056f, 0.012f,
            V(0f, -0.04f), V(0.24f, -0.02f), V(0.62f, 0.14f), V(0.68f, 0.34f),
            V(0.48f, 0.50f), V(0.24f, 0.56f), V(0f, 0.58f));
        Shape fanUpper = Slab(MaterialSlot.Trim, 0.060f, 0.010f,
            V(0f, 0.24f), V(0.36f, 0.38f), V(0.40f, 0.56f), V(0.20f, 0.62f), V(0f, 0.58f));
        Shape ribA = Tube(MaterialSlot.Bone,
            [new(0.04f, -0.02f, 0.02f), new(0.22f, 0.22f, 0.02f), new(0.39f, 0.53f, 0.02f)],
            [0.040f, 0.032f, 0.024f], 6);
        Shape ribB = Tube(MaterialSlot.Bone,
            [new(0.14f, 0.06f, 0.02f), new(0.42f, 0.18f, 0.02f), new(0.64f, 0.33f, 0.02f)],
            [0.036f, 0.028f, 0.022f], 6);
        Shape polypTop = Ball(MaterialSlot.Energy, 0.058f, 8).Moved(At(0.39f, 0.55f, 0.02f));
        Shape polypMid = Ball(MaterialSlot.Energy, 0.056f, 8).Moved(At(0.19f, 0.61f, 0.02f));
        Shape polypOut = Ball(MaterialSlot.Energy, 0.054f, 8).Moved(At(0.65f, 0.34f, 0.02f));

        Symmetry.Pair(u, "crown", [fanBody, fanUpper, ribA, ribB, polypTop, polypMid, polypOut], Id, crest);
        u.Rigid("crown", Tube(MaterialSlot.Bone,
            [new(0f, -0.04f, 0.022f), new(0f, 0.28f, 0.022f), new(0f, 0.57f, 0.022f)],
            [0.044f, 0.034f, 0.026f], 7), crest);
        u.Rigid("crown", Ball(MaterialSlot.Energy, 0.060f, 8), At(0f, 0.59f, 0.022f) * crest);
    }
}
