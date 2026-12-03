using System.Numerics;
using AstralBreach.Art.Units.Profile;
using PixelForge.Palette;
using PixelForge.Sdf;
using PixelForge.Shading;
using static Kit;

/// <summary>
/// Spore Bloom Spire (<c>soul_furnace</c>): an Abyssal Verdance (Ossuary) coral-spore banner structure. Symmetrically
/// splayed bleached coral-bone root buttresses anchor onto a dark stone mound, sending up a straight vertical
/// coral-bone column threaded with balanced helical mauve veins and symmetrically tiered plum-and-lime spore pods,
/// crowned by an upright half-open bleached-shell bloom cradling a glowing lime spore core. Elite wraps the straight
/// column in level weathered-shell armour collars, flanks the spore pods with symmetric bone claw ribs, and widens
/// the bloom calyx; Champion unfurls the crown into a wide multi-petal shell flower with mauve veins radiating
/// around a blazing lime spore heart and symmetric spore-tipped stamen tendrils.
/// </summary>
public static partial class Designs
{
    private static UnitBuild SoulFurnace(Tier tier)
    {
        bool elite = tier >= Tier.Elite;
        var lime = new RampStyle(Steps: 4, ShadowDrop: 0.20f, HighlightLift: 0.12f, HueShiftDegrees: 6f,
            ChromaScale: 1.25f);
        var u = new UnitBuild(new StructureRig(0.30f, 1.24f, 1.98f, 0.55f), UnitFaction.Ossuary)
            .Standing("Idle", 0f)
            .Style(MaterialSlot.Armor, TwoTone.Of("#8a7f72", 0.10f, 0.04f))
            .Style(MaterialSlot.Plate, TwoTone.Of("#d8ccb0", 0.12f, 0.05f))
            .Style(MaterialSlot.Trim, TwoTone.Of("#9b6b8e", 0.11f, 0.05f))
            .Style(MaterialSlot.Bone, TwoTone.Of("#e6dcc0", 0.12f, 0.05f))
            .Style(MaterialSlot.Hide, TwoTone.Of("#64535f", 0.10f, 0.04f))
            .Style(MaterialSlot.Stone, TwoTone.Of("#6b615d", 0.10f, 0.04f))
            .Style(MaterialSlot.Energy, new SurfaceStyle(PaletteRamp.Create(Rgb.FromHex("#9cff4a"), lime), 0f, 1f,
                true))
            .Glow(Rgb.FromHex("#9cff4a"))
            .Backdropped(Rgb.FromHex("#0e2226"))
            .Scaled(1.1f * tier.Size());

        Matrix4x4 view = ViewerFrame.On(u, "base", Vector3.Zero);
        SporeRoots(u, view, elite);
        SporeSpire(u, view, elite);
        SporePods(u, view, elite);
        SporeBloom(u, view, tier);
        return u;
    }

    private static Vector3 SpirePoint(float t) => new(0f, 0.18f + (t * 1.08f), 0f);

    private static float SpireRadius(float t, bool elite)
    {
        float baseR = (0.185f * (1f - t)) + (0.095f * t) + (0.040f * MathF.Pow(t, 4f));
        return elite ? baseR * 1.08f : baseR;
    }

    private static void SporeRoots(UnitBuild u, Matrix4x4 view, bool elite)
    {
        float moundR = elite ? 0.45f : 0.40f;
        Vector2[] mound = [V(0f, 0f), V(moundR, 0f), V(moundR * 0.85f, 0.10f), V(0.24f, 0.22f), V(0f, 0.25f)];
        u.Rigid("base", Shape.Lathe(MaterialSlot.Stone, mound, 16, smoothProfile: true), view);

        float rootScale = elite ? 1.15f : 1f;
        Shape front = Tube(MaterialSlot.Bone,
            [new(0.08f, 0.34f, 0.05f), new(0.25f * rootScale, 0.18f, 0.16f * rootScale),
                new(0.39f * rootScale, 0.04f, 0.25f * rootScale)],
            [0.068f, 0.054f, 0.040f], 8);
        Shape flank = Tube(MaterialSlot.Bone,
            [new(0.09f, 0.30f, -0.04f), new(0.28f * rootScale, 0.14f, -0.07f),
                new(0.42f * rootScale, 0.04f, -0.10f)],
            [0.062f, 0.048f, 0.036f], 8);
        Symmetry.Pair(u, "base", front, Id, view);
        Symmetry.Pair(u, "base", flank, Id, view);

        Vector3[] rear = [new(0f, 0.32f, -0.08f), new(0f, 0.16f, -0.24f), new(0f, 0.04f, -0.34f * rootScale)];
        u.Rigid("base", Tube(MaterialSlot.Bone, rear, [0.064f, 0.050f, 0.038f], 8), view);
    }

    private static void SporeSpire(UnitBuild u, Matrix4x4 view, bool elite)
    {
        const int steps = 11;
        Vector3[] spine = [.. Enumerable.Range(0, steps).Select(i => SpirePoint(i / (steps - 1f)))];
        float[] radii = [.. Enumerable.Range(0, steps).Select(i => SpireRadius(i / (steps - 1f), elite))];
        u.Rigid("shaft", Tube(MaterialSlot.Bone, spine, radii, 12), view);

        for (int v = 0; v < 2; v++)
        {
            float phase = v * MathF.PI;
            Vector3[] vein =
            [
                .. Enumerable.Range(1, steps - 3).Select(i =>
                {
                    float t = i / (steps - 1f), a = (t * 2.0f * MathF.PI) + phase;
                    float r = radii[i] * 0.90f;
                    return spine[i] + new Vector3(MathF.Cos(a) * r, 0f, MathF.Sin(a) * r);
                }),
            ];
            u.Rigid("shaft", Tube(MaterialSlot.Trim, vein, 0.044f, 7), view);
        }

        if (!elite) return;
        foreach (float tBand in new[] { 0.24f, 0.48f, 0.72f })
        {
            Vector3 at = SpirePoint(tBand);
            float r = SpireRadius(tBand, true) + 0.042f;
            u.Rigid("shaft", Faceted.Solid(MaterialSlot.Armor, 8, Faceted.Viewer,
                V(0f, -0.048f), V(r + 0.022f, -0.040f), V(r, 0.046f), V(0f, 0.048f)),
                At(at) * view);
        }
    }

    private static void SporePods(UnitBuild u, Matrix4x4 view, bool elite)
    {
        // Three symmetric left-right pod pairs + one central front pod = 7 pods.
        (float T, float Size, float ZTilt)[] pairs =
        [
            (0.24f, 0.112f, 0.18f),
            (0.50f, 0.100f, 0.12f),
            (0.76f, 0.088f, 0.18f),
        ];
        foreach (var (t, size, zTilt) in pairs)
        {
            Vector3 dir = Vector3.Normalize(new Vector3(1f, 0.18f, zTilt));
            float r = elite ? size * 1.12f : size;
            Vector3 center = SpirePoint(t) + (dir * (SpireRadius(t, elite) + (r * 0.40f)));
            Matrix4x4 podAt = Matrix4x4.CreateFromQuaternion(Between(Vector3.UnitY, dir)) * At(center);
            Symmetry.Pair(u, "shaft", BuildPodShapes(r, elite), podAt, view);
        }
        Vector3 frontDir = Vector3.Normalize(new Vector3(0f, 0.22f, 1f));
        float fr = elite ? 0.102f : 0.092f;
        Vector3 frontAt = SpirePoint(0.37f) + (frontDir * (SpireRadius(0.37f, elite) + (fr * 0.35f)));
        Matrix4x4 centerPod = Matrix4x4.CreateFromQuaternion(Between(Vector3.UnitY, frontDir)) * At(frontAt) * view;
        u.Rigid("shaft", BuildPodShapes(fr, elite), centerPod);
    }

    private static IEnumerable<Shape> BuildPodShapes(float r, bool elite)
    {
        yield return Ball(MaterialSlot.Hide, r * 1.05f, r * 0.90f, r * 1.05f, 10, 6)
            .Moved(At(0f, -r * 0.18f, 0f));
        yield return Ball(MaterialSlot.Energy, r * 0.80f, r * 0.78f, r * 0.80f, 10, 6)
            .Moved(At(0f, r * 0.34f, 0f));
        if (!elite) yield break;
        foreach (float side in new[] { -1f, 1f })
        {
            Vector3[] rib =
            [
                new(side * r * 0.55f, -r * 0.70f, 0f),
                new(side * r * 1.18f, r * 0.05f, 0f),
                new(side * r * 0.85f, r * 0.92f, 0f),
            ];
            yield return Tube(MaterialSlot.Bone, rib, [0.034f, 0.030f, 0.020f], 6);
        }
    }

    private static void SporeBloom(UnitBuild u, Matrix4x4 view, Tier tier)
    {
        var (calyxR, coreR, coreY, count, open, len, width) = tier switch
        {
            Tier.Champion => (0.25f, 0.165f, 0.13f, 8, 58f, 0.40f, 0.125f),
            Tier.Elite => (0.20f, 0.130f, 0.12f, 6, 32f, 0.31f, 0.105f),
            _ => (0.16f, 0.115f, 0.12f, 6, 22f, 0.27f, 0.092f),
        };
        Matrix4x4 crown = At(SpirePoint(1f)) * view;
        u.Rigid("crown", Shape.Lathe(MaterialSlot.Trim,
            [V(0f, -0.05f), V(0.11f, -0.04f), V(calyxR, 0.065f), V(0f, 0.075f)], 14, smoothProfile: true), crown);
        u.Rigid("crown", Ball(MaterialSlot.Energy, coreR, coreR * 1.05f, coreR, 12, 8), At(0f, coreY, 0f) * crown);
        BloomPetals(u, crown, calyxR, tier == Tier.Champion, (count, open, len, width));
        if (tier != Tier.Champion)
        {
            u.Rigid("crown", Ball(MaterialSlot.Energy, 0.050f, 8), At(0f, 0.35f, 0.01f) * crown);
            return;
        }
        BloomStamens(u, crown);
    }

    private static void BloomPetals(
        UnitBuild u, Matrix4x4 crown, float calyxR, bool veined, (int Count, float Open, float Len, float Width) spec)
    {
        Shape petal = Slab(MaterialSlot.Plate, 0.038f, 0.01f,
            V(-spec.Width * 0.45f, 0f), V(spec.Width * 0.45f, 0f), V(spec.Width * 0.88f, spec.Len * 0.54f),
            V(0f, spec.Len), V(-spec.Width * 0.88f, spec.Len * 0.54f));
        Shape vein = Slab(MaterialSlot.Trim, 0.046f, 0.006f,
            V(-0.024f, 0.03f), V(0.024f, 0.03f), V(0.016f, spec.Len * 0.80f), V(0f, spec.Len * 0.90f),
            V(-0.016f, spec.Len * 0.80f));
        for (int k = 0; k < spec.Count; k++)
        {
            float yaw = (k * 360f / spec.Count) + 22f;
            Matrix4x4 pAt = Rot(spec.Open, 0f, 0f) * At(0f, 0.058f, calyxR * 0.74f) * Rot(0f, yaw, 0f) * crown;
            u.Rigid("crown", petal, pAt);
            if (veined) u.Rigid("crown", vein, pAt);
        }
    }

    private static void BloomStamens(UnitBuild u, Matrix4x4 crown)
    {
        Shape inner = Slab(MaterialSlot.Bone, 0.034f, 0.008f,
            V(-0.050f, 0f), V(0.050f, 0f), V(0.078f, 0.17f), V(0f, 0.29f), V(-0.078f, 0.17f));
        for (int k = 0; k < 5; k++)
        {
            float yaw = (k * 72f) + 36f;
            u.Rigid("crown", inner, Rot(34f, 0f, 0f) * At(0f, 0.07f, 0.12f) * Rot(0f, yaw, 0f) * crown);
        }
        (float X, float Z, float H)[] stamens =
        [
            (0f, 0f, 0.44f), (-0.14f, 0.05f, 0.36f), (0.14f, 0.05f, 0.36f), (0f, -0.10f, 0.38f),
        ];
        foreach (var (x, z, h) in stamens)
        {
            Vector3[] stalk = [new(x * 0.25f, 0.12f, z * 0.25f), new(x * 0.72f, h * 0.65f, z * 0.72f), new(x, h, z)];
            u.Rigid("crown", Tube(MaterialSlot.Trim, stalk, [0.028f, 0.024f, 0.020f], 7), crown);
            u.Rigid("crown", Ball(MaterialSlot.Energy, 0.048f, 8), At(x, h + 0.02f, z) * crown);
        }
    }
}
