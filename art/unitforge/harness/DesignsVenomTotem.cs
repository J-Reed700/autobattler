using System.Numerics;
using AstralBreach.Art.Units.Profile;
using PixelForge.Palette;
using PixelForge.Sdf;
using PixelForge.Shading;
using static Kit;

/// <summary>
/// Venom Totem (<c>ossuary_mire_totem</c>): an Abyssal Verdance (Ossuary) shrine on <see cref="StructureRig"/>.
/// An irregular stone-rimmed glowing lime mire pool supports a totem stack of three carved bleached-shell masks with
/// stern carved mauve brows/cheeks and glowing lime venom eyes dripping venom streams down the outer flanks into
/// the pool, topped by sweeping bone horn crests. Elite widens the totem sides with weathered-shell barnacle crust
/// flanges and ridged bone horn plates; Champion crowns the stack with a fourth carved mask sprouting tall branching
/// bleached coral antlers with glowing lime spore tips.
/// </summary>
public static partial class Designs
{
    private static UnitBuild VenomTotem(Tier tier)
    {
        bool elite = tier >= Tier.Elite, champion = tier == Tier.Champion;
        float top = champion ? 2.20f : 1.84f;
        var glowRamp = new RampStyle(Steps: 2, ShadowDrop: 0.04f, HighlightLift: 0.02f,
            HueShiftDegrees: 0f, ChromaScale: 1.05f);
        var u = new UnitBuild(new StructureRig(0.14f, 1.44f, top), UnitFaction.Ossuary)
            .Standing(ProceduralRig.Idle, 0f)
            .Style(MaterialSlot.Armor, TwoTone.Of("#8a7f72", 0.09f, 0.04f))
            .Style(MaterialSlot.Plate, TwoTone.Of("#d8ccb0", 0.10f, 0.04f))
            .Style(MaterialSlot.Trim, TwoTone.Of("#9b6b8e", 0.09f, 0.04f))
            .Style(MaterialSlot.Cloth, TwoTone.Of("#4a3552", 0.09f, 0.04f))
            .Style(MaterialSlot.Bone, TwoTone.Of("#e6dcc0", 0.10f, 0.04f))
            .Style(MaterialSlot.Stone, TwoTone.Of("#7a706b", 0.10f, 0.04f))
            .Style(MaterialSlot.Abyss, SurfaceStyle.Matte(Rgb.FromHex("#140f1a")))
            .Glow(Rgb.FromHex("#9cff4a"))
            .Style(MaterialSlot.Energy, new SurfaceStyle(
                PaletteRamp.Create(Rgb.FromHex("#9cff4a"), glowRamp), 0f, 1f, true))
            .Backdropped(Rgb.FromHex("#0e2226"))
            .Scaled(1.08f * tier.Size());

        AttachMirePool(u, elite);
        AttachTotemStack(u, elite, champion);
        AttachTotemHorns(u, elite);
        if (champion) AttachCrowningMaskAndAntlers(u);
        return u;
    }

    private static void AttachMirePool(UnitBuild u, bool elite)
    {
        float rimR = elite ? 0.62f : 0.57f, poolR = elite ? 0.49f : 0.44f;
        Vector2[] rim = MireOutline(16, rimR, 0.09f);
        Vector2[] pool = MireOutline(16, poolR, 0.07f);
        Matrix4x4 flat = Rot(-90f);
        u.Rigid("base", Slab(MaterialSlot.Stone, 0.10f, 0.018f, rim), flat * At(0f, 0.05f, 0f));
        u.Rigid("base", Slab(MaterialSlot.Energy, 0.04f, 0.008f, pool), flat * At(0f, 0.098f, 0f));
        u.Rigid("base", Cyl(MaterialSlot.Stone, 0.25f, 0.16f, 10, 0.02f), At(0f, 0.11f, 0f));

        Matrix4x4 frame = ViewerFrame.On(u, "base", new Vector3(0f, 0.08f, 0f));
        foreach (float angle in new[] { -155f, -110f, -55f, -10f, 35f, 145f })
        {
            float rad = angle * MathF.PI / 180f, dist = rimR * 0.94f;
            float rx = 0.095f + (0.02f * MathF.Abs(MathF.Cos(rad * 2f)));
            u.Rigid("base", Ball(MaterialSlot.Stone, rx, 0.07f, rx * 0.85f, 8, 5),
                At(dist * MathF.Cos(rad), 0f, dist * MathF.Sin(rad) * 0.78f) * frame);
        }
    }

    private static Vector2[] MireOutline(int points, float radius, float wobble)
    {
        var pts = new Vector2[points];
        for (int k = 0; k < points; k++)
        {
            float a = MathF.Tau * k / points;
            float r = radius * (1f + (wobble * MathF.Sin(3f * a + 0.4f)) + (wobble * 0.5f * MathF.Cos(5f * a)));
            pts[k] = V(r * MathF.Cos(a), r * MathF.Sin(a) * 0.80f);
        }
        return pts;
    }

    private static void AttachTotemStack(UnitBuild u, bool elite, bool champion)
    {
        float coreH = champion ? 1.48f : 1.15f;
        Matrix4x4 coreFrame = ViewerFrame.On(u, "shaft", new Vector3(0f, 0.16f + (coreH * 0.5f), 0f), behind: 0.06f);
        u.Rigid("shaft", Cyl(MaterialSlot.Cloth, 0.14f, coreH, 10, 0.015f), coreFrame);

        float[] centers = [0.37f, 0.78f, 1.19f];
        float[] scales = [1.06f, 1.01f, 0.96f];
        for (int i = 0; i < centers.Length; i++)
        {
            AttachCarvedMask(u, "shaft", centers[i], scales[i], showCrust: elite);
        }
        AttachVenomStreams(u, champion, elite);
    }

    private static void AttachCarvedMask(UnitBuild u, string bone, float y, float scale, bool showCrust)
    {
        Matrix4x4 frame = ViewerFrame.On(u, bone, new Vector3(0f, y, 0f));
        float w = 0.27f * scale, h = 0.185f * scale;
        Vector2[] shell =
        [
            V(-w, h * 0.62f), V(-w * 0.76f, h), V(w * 0.76f, h), V(w, h * 0.62f),
            V(w * 0.86f, -h * 0.54f), V(w * 0.48f, -h), V(-w * 0.48f, -h), V(-w * 0.86f, -h * 0.54f),
        ];
        u.Rigid(bone, Slab(MaterialSlot.Plate, 0.18f * scale, 0.022f, shell), At(0f, 0f, 0.09f * scale) * frame);
        u.Rigid(bone, Box(MaterialSlot.Abyss, w * 1.44f, h * 0.48f, 0.07f * scale, 0.008f),
            At(0f, h * 0.16f, 0.165f * scale) * frame);
        u.Rigid(bone, Box(MaterialSlot.Trim, w * 0.24f, h * 0.48f, 0.06f * scale, 0.008f),
            At(0f, -h * 0.06f, 0.175f * scale) * frame);
        u.Rigid(bone, Box(MaterialSlot.Trim, w * 0.66f, h * 0.20f, 0.055f * scale, 0.008f),
            At(0f, -h * 0.68f, 0.162f * scale) * frame);

        Symmetry.Pair(u, bone, MaskPairShapes(w, h, scale, showCrust), Id, frame);
    }

    private static IEnumerable<Shape> MaskPairShapes(float w, float h, float scale, bool showCrust)
    {
        yield return Slab(MaterialSlot.Trim, 0.06f * scale, 0.01f,
            V(0f, h * 0.36f), V(w * 0.98f, h * 0.68f), V(w * 0.84f, h * 0.90f), V(0f, h * 0.58f))
            .Moved(At(0f, 0f, 0.17f * scale));
        yield return Slab(MaterialSlot.Trim, 0.055f * scale, 0.008f,
            V(w * 0.50f, -h * 0.12f), V(w * 0.88f, -h * 0.02f),
            V(w * 0.78f, -h * 0.62f), V(w * 0.44f, -h * 0.48f))
            .Moved(At(0f, 0f, 0.162f * scale));
        yield return Box(MaterialSlot.Energy, w * 0.46f, h * 0.30f, 0.055f * scale, 0.008f)
            .Moved(Rot(0f, 0f, 8f) * At(w * 0.44f, h * 0.15f, 0.18f * scale));

        if (!showCrust) yield break;
        yield return Slab(MaterialSlot.Armor, 0.16f * scale, 0.02f,
            V(w * 0.82f, -h * 0.78f), V(w * 1.44f, -h * 0.42f),
            V(w * 1.50f, h * 0.34f), V(w * 1.16f, h * 0.82f), V(w * 0.78f, h * 0.76f))
            .Moved(At(0f, 0f, 0.01f));
        yield return Cyl(MaterialSlot.Armor, 0.056f * scale, 0.13f * scale, 7, 0.012f)
            .Moved(Rot(0f, 0f, -24f) * At(w * 1.34f, h * 0.52f, 0.01f));
    }

    private static void AttachVenomStreams(UnitBuild u, bool champion, bool elite)
    {
        Matrix4x4 frame = ViewerFrame.On(u, "shaft", Vector3.Zero);
        float xOut = elite ? 0.295f : 0.275f;
        float topEyeY = champion ? 1.60f : 1.21f;
        Shape[] shapes =
        [
            Tube(MaterialSlot.Energy,
                [new(0.21f, 1.21f, 0.18f), new(xOut, 1.06f, 0.14f), new(xOut + 0.01f, 0.68f, 0.14f),
                    new(xOut + 0.02f, 0.30f, 0.15f), new(xOut + 0.06f, 0.10f, 0.18f)],
                [0.032f, 0.036f, 0.036f, 0.038f, 0.048f], 8),
            Tube(MaterialSlot.Energy, [new(0.21f, 0.80f, 0.18f), new(xOut + 0.01f, 0.68f, 0.14f)],
                [0.030f, 0.034f], 7),
            Tube(MaterialSlot.Energy, [new(0.22f, 0.39f, 0.18f), new(xOut + 0.02f, 0.28f, 0.15f)],
                [0.030f, 0.034f], 7),
            Ball(MaterialSlot.Energy, 0.048f, 0.062f, 0.038f, 8, 5).Moved(At(xOut + 0.015f, 0.50f, 0.145f)),
            Ball(MaterialSlot.Energy, 0.050f, 0.062f, 0.040f, 8, 5).Moved(At(xOut + 0.035f, 0.20f, 0.155f)),
        ];
        Symmetry.Pair(u, "shaft", shapes, Id, frame);
        if (!champion) return;
        Shape topDrop = Tube(MaterialSlot.Energy,
            [new(0.20f, topEyeY, 0.18f), new(xOut, 1.40f, 0.16f), new(xOut, 1.18f, 0.14f)],
            [0.032f, 0.036f, 0.036f], 7);
        Symmetry.Pair(u, "shaft", [topDrop], Id, frame);
    }

    private static void AttachTotemHorns(UnitBuild u, bool elite)
    {
        Matrix4x4 frame = ViewerFrame.On(u, "crown", new Vector3(0f, 1.38f, 0f));
        var shapes = new List<Shape>
        {
            Tube(MaterialSlot.Bone,
            [
                new(0.14f, -0.02f, 0.02f),
                new(0.33f, 0.11f, 0.03f),
                new(0.42f, 0.30f, 0.02f),
                new(0.32f, 0.46f, 0.02f),
            ], [0.066f, 0.054f, 0.040f, 0.020f], 8),
        };
        if (elite)
        {
            shapes.Add(Slab(MaterialSlot.Bone, 0.07f, 0.012f,
                V(0.22f, 0.02f), V(0.45f, 0.14f), V(0.49f, 0.33f), V(0.38f, 0.24f)).Moved(At(0f, 0f, -0.02f)));
            shapes.Add(Cyl(MaterialSlot.Armor, 0.068f, 0.10f, 8, 0.012f)
                .Moved(Rot(0f, 0f, -45f) * At(0.20f, 0.02f, -0.01f)));
        }
        Symmetry.Pair(u, "crown", shapes, Id, frame);
    }

    private static void AttachCrowningMaskAndAntlers(UnitBuild u)
    {
        AttachCarvedMask(u, "crown", 1.58f, 0.88f, showCrust: true);
        Matrix4x4 frame = ViewerFrame.On(u, "crown", new Vector3(0f, 1.72f, 0f));
        Shape[] antlers =
        [
            Tube(MaterialSlot.Bone,
            [
                new(0.08f, -0.02f, 0.02f),
                new(0.19f, 0.15f, 0.01f),
                new(0.27f, 0.31f, 0.01f),
                new(0.24f, 0.44f, 0.02f),
            ], [0.046f, 0.038f, 0.030f, 0.020f], 7),
            Tube(MaterialSlot.Bone,
            [
                new(0.17f, 0.12f, 0.01f),
                new(0.33f, 0.21f, 0.01f),
                new(0.42f, 0.34f, 0.02f),
            ], [0.036f, 0.028f, 0.020f], 7),
            Tube(MaterialSlot.Bone,
            [
                new(0.19f, 0.20f, 0.01f),
                new(0.11f, 0.33f, 0.02f),
                new(0.08f, 0.44f, 0.02f),
            ], [0.032f, 0.026f, 0.018f], 7),
            Ball(MaterialSlot.Energy, 0.046f, 8).Moved(At(0.24f, 0.45f, 0.02f)),
            Ball(MaterialSlot.Energy, 0.044f, 8).Moved(At(0.42f, 0.35f, 0.02f)),
            Ball(MaterialSlot.Energy, 0.042f, 8).Moved(At(0.08f, 0.45f, 0.02f)),
        ];
        Symmetry.Pair(u, "crown", antlers, Id, frame);
    }
}
