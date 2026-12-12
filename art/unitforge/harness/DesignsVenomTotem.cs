using System.Numerics;
using AstralBreach.Art.Units.Profile;
using PixelForge.Palette;
using PixelForge.Sdf;
using PixelForge.Shading;
using static Kit;

/// <summary>
/// Venom Totem (<c>ossuary_mire_totem</c>): an Abyssal Verdance (Ossuary) shrine on <see cref="StructureRig"/>.
/// An irregular stone-rimmed glowing lime mire pool supports a spine of bleached vertebrae ringed with mauve, swept bone
/// spurs jutting from their sides, with glowing lime venom in the seams between them oozing down the bone; a bone spire
/// tops the spine between sweeping bone horn crests. Elite crusts the spurs with weathered-shell barnacles and ridged
/// bone horn plates; Champion raises a fourth vertebra sprouting tall branching bleached coral antlers with glowing
/// lime spore tips.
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
        if (champion) AttachCrowningAntlers(u);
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

        (float Y, float Scale)[] vertebrae = champion
            ? [(0.37f, 1.06f), (0.78f, 1.01f), (1.19f, 0.96f), (1.58f, 0.88f)]
            : [(0.37f, 1.06f), (0.78f, 1.01f), (1.19f, 0.96f)];
        for (int i = 0; i < vertebrae.Length; i++)
        {
            string bone = i == 3 ? "crown" : "shaft";
            AttachVertebra(u, bone, vertebrae[i].Y, vertebrae[i].Scale, showCrust: elite);
            if (i > 0) AttachVertebraDisc(u, bone, (vertebrae[i - 1].Y + vertebrae[i].Y) * 0.5f);
        }
        (float topY, float topScale) = vertebrae[^1];
        AttachTotemSpire(u, vertebrae.Length == 4 ? "crown" : "shaft", topY, topScale);
        AttachVenomDrips(u, vertebrae);
    }

    private static float VertebraRadius(float scale) => 0.23f * scale;

    private static float VertebraHeight(float scale) => 0.28f * scale;

    // The venom glows only in the seams between vertebrae: any light set on the face of a pale block reads as an eye.
    private static void AttachVertebra(UnitBuild u, string bone, float y, float scale, bool showCrust)
    {
        Matrix4x4 frame = ViewerFrame.On(u, bone, new Vector3(0f, y, 0f));
        float r = VertebraRadius(scale), h = VertebraHeight(scale);
        u.Rigid(bone, Shape.Lathe(MaterialSlot.Plate,
            [V(0f, -h * 0.5f), V(r, -h * 0.5f), V(r, -h * 0.30f), V(r * 0.84f, 0f), V(r, h * 0.30f), V(r, h * 0.5f),
                V(0f, h * 0.5f)], 12), frame);
        foreach (float rim in new[] { -0.40f, 0.40f })
        {
            u.Rigid(bone, Cyl(MaterialSlot.Trim, r * 1.03f, 0.035f * scale, 12, 0.006f), At(0f, h * rim, 0f) * frame);
        }

        Symmetry.Pair(u, bone, VertebraWingShapes(r, h, scale, showCrust), Id, frame);
    }

    private static IEnumerable<Shape> VertebraWingShapes(float r, float h, float scale, bool showCrust)
    {
        yield return Slab(MaterialSlot.Bone, 0.07f * scale, 0.012f,
            V(r * 0.70f, h * 0.26f), V(r * 1.85f, -h * 0.34f), V(r * 0.80f, -h * 0.14f));

        if (!showCrust) yield break;
        yield return Slab(MaterialSlot.Armor, 0.10f * scale, 0.014f,
            V(r * 0.92f, -h * 0.16f), V(r * 1.38f, -h * 0.26f), V(r * 1.52f, -h * 0.52f), V(r * 0.98f, -h * 0.46f))
            .Moved(At(0f, 0f, -0.01f));
        yield return Cyl(MaterialSlot.Armor, 0.05f * scale, 0.11f * scale, 7, 0.012f)
            .Moved(Rot(0f, 0f, -30f) * At(r * 1.22f, h * 0.20f, -0.01f));
    }

    private static void AttachVertebraDisc(UnitBuild u, string bone, float y)
    {
        Matrix4x4 frame = ViewerFrame.On(u, bone, new Vector3(0f, y, 0f));
        u.Rigid(bone, Cyl(MaterialSlot.Energy, 0.19f, 0.085f, 12, 0.012f), frame);
    }

    // A spire on the top vertebra, so the stack ends in a point rather than a round crown that reads as a head.
    private static void AttachTotemSpire(UnitBuild u, string bone, float y, float scale)
    {
        Matrix4x4 frame = ViewerFrame.On(u, bone, new Vector3(0f, y + (VertebraHeight(scale) * 0.5f) - 0.01f, 0f));
        u.Rigid(bone, Spike(MaterialSlot.Bone, 0.10f * scale, 0.26f * scale, 8), frame);
    }

    // Venom oozes from each seam down the vertebra below it. The drips are deliberately uneven: a mirrored pair on a pale
    // block reads as eyes.
    private static void AttachVenomDrips(UnitBuild u, (float Y, float Scale)[] vertebrae)
    {
        (float X, float Length)[][] drips =
        [
            [(-0.09f, 0.15f), (0.07f, 0.09f)],
            [(0.10f, 0.14f), (-0.05f, 0.08f)],
            [(-0.11f, 0.12f), (0.04f, 0.16f)],
        ];
        Matrix4x4 frame = ViewerFrame.On(u, "shaft", Vector3.Zero);
        for (int i = 1; i < vertebrae.Length; i++)
        {
            (float y, float scale) = vertebrae[i - 1];
            float r = VertebraRadius(scale), top = y + (VertebraHeight(scale) * 0.5f);
            foreach ((float x, float length) in drips[i - 1])
            {
                float z = MathF.Sqrt((r * r) - (x * x)) + 0.01f;
                u.Rigid("shaft", Tube(MaterialSlot.Energy, [new(x, top + 0.01f, z), new(x, top - length, z)],
                    [0.024f, 0.018f], 7), frame);
                u.Rigid("shaft", Ball(MaterialSlot.Energy, 0.026f, 0.032f, 0.024f, 8, 5),
                    At(x, top - length - 0.02f, z) * frame);
            }
        }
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

    private static void AttachCrowningAntlers(UnitBuild u)
    {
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
