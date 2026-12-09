using System.Numerics;
using AstralBreach.Art.Units.Profile;
using PixelForge.Palette;
using PixelForge.Sdf;
using PixelForge.Shading;
using static Kit;

/// <summary>
/// Yogg-Vael, The Crawling Chasm (<c>boss_yogg_vael</c>): Act 5 Colossal Void Dimension Lovecraftian Flesh-Mountain
/// rendered natively at 512×512 on <see cref="StructureRig"/>. A surging, craggy abyssal mountain of pitch-violet
/// flesh and jagged pale cosmic-bone ridges rising from a fractured void pit, dominated by a massive vertical
/// reality-rending chasm maw lined with savage unbroken bone fangs and blazing eldritch magenta-green inner void fire,
/// clusters of asymmetric hooded predator eyes along its scarred brow-mass, and sweeping barbed tentacles.
/// </summary>
public static partial class Designs
{
    /// <summary>Builds <c>boss_yogg_vael</c> across Standard, Elite, and Champion tiers.</summary>
    private static UnitBuild BossYoggVael(Tier tier)
    {
        bool elite = tier >= Tier.Elite, king = tier == Tier.Champion;
        float top = king ? 2.88f : elite ? 2.66f : 2.44f;
        var u = StyleYoggVael(new UnitBuild(new StructureRig(0.42f, 1.76f, top, 0.50f), UnitFaction.Ossuary))
            .Colossal().Standing(ProceduralRig.Idle, 0f).Scaled(2.04f * tier.Size());

        Matrix4x4 view = ViewerFrame.On(u, "base", Vector3.Zero);
        Matrix4x4 sw = Rot(0f, -24f, 0f) * view;
        AttachYoggVoidPit(u, sw, elite, king);
        AttachYoggFleshMountain(u, sw, elite, king);
        AttachYoggChasmMaw(u, sw, elite, king);
        AttachYoggBrowEyes(u, sw, elite, king);
        AttachYoggTentacles(u, sw, elite, king);
        if (king) AttachYoggRiftCrown(u, view);
        return u;
    }

    private static UnitBuild StyleYoggVael(UnitBuild u)
    {
        var magentaRamp = new RampStyle(4, 0.28f, 0.06f, 6f, 1.25f);
        var eldritchGreenRamp = new RampStyle(4, 0.26f, 0.07f, 6f, 1.25f);
        var violetRamp = new RampStyle(4, 0.28f, 0.05f, 6f, 1.20f);
        return u
            .Glow(Rgb.FromHex("#ff2e93"))
            .Backdropped(Rgb.FromHex("#11061c"))
            .Style(MaterialSlot.Abyss, TwoTone.Of("#05030a", 0.03f, 0.02f))
            .Style(MaterialSlot.Stone, TwoTone.Of("#1c152b", 0.09f, 0.04f))
            .Style(MaterialSlot.Hide, TwoTone.Of("#24123c", 0.09f, 0.04f))
            .Style(MaterialSlot.Armor, TwoTone.Of("#3c1f64", 0.10f, 0.04f))
            .Style(MaterialSlot.Cloth, TwoTone.Of("#661a58", 0.10f, 0.04f))
            .Style(MaterialSlot.Plate, TwoTone.Of("#a090b8", 0.09f, 0.04f))
            .Style(MaterialSlot.Bone, TwoTone.Of("#e8dff0", 0.09f, 0.04f))
            .Style(MaterialSlot.Lava, new SurfaceStyle(
                PaletteRamp.Create(Rgb.FromHex("#ff2e93"), magentaRamp), 0f, 1f, true))
            .Style(MaterialSlot.Energy, new SurfaceStyle(
                PaletteRamp.Create(Rgb.FromHex("#36ff9c"), eldritchGreenRamp), 0f, 1f, true))
            .Style(MaterialSlot.Crystal, new SurfaceStyle(
                PaletteRamp.Create(Rgb.FromHex("#a442ff"), violetRamp), 0f, 1f, true));
    }

    private static void AttachYoggVoidPit(UnitBuild u, Matrix4x4 sw, bool elite, bool king)
    {
        float g = king ? 1.14f : elite ? 1.07f : 1f;
        Vector2[] crater = [V(0f, 0.02f), V(1.16f * g, 0.04f), V(1.22f * g, 0.18f), V(0.90f * g, 0.28f), V(0f, 0.22f)];
        u.Rigid("base", Shape.Lathe(MaterialSlot.Abyss, crater, 20, smoothProfile: true), sw);
        u.Rigid("base", Torus.Of(MaterialSlot.Lava, 0.90f * g, 0.068f, 24, 7), Rot(3f, 0f, -4f) * At(0f, 0.20f, 0.04f) * sw);
        u.Rigid("base", Torus.Of(MaterialSlot.Energy, 0.70f * g, 0.056f, 22, 7), Rot(-4f, 0f, 5f) * At(0f, 0.26f, 0.08f) * sw);

        Vector2[] frontRock = [V(-0.78f * g, 0.02f), V(-1.00f * g, 0.28f), V(-0.56f * g, 0.38f), V(0f, 0.20f), V(0.58f * g, 0.40f), V(1.02f * g, 0.26f), V(0.80f * g, 0.02f)];
        u.Rigid("base", Slab(MaterialSlot.Stone, 0.58f * g, 0.030f, frontRock), At(0f, 0f, 0.64f * g) * sw);
        Symmetry.Pair(u, "base", [
            Spike(MaterialSlot.Stone, 0.24f * g, 0.56f * g, 5).Moved(Rot(14f, 0f, -30f) * At(0.96f * g, 0.12f, 0.32f * g)),
            Spike(MaterialSlot.Stone, 0.20f * g, 0.48f * g, 5).Moved(Rot(-18f, 0f, -36f) * At(1.00f * g, 0.14f, -0.34f * g)),
            Tube(MaterialSlot.Energy, [new(0.28f * g, 0.20f, 0.92f * g), new(0.64f * g, 0.30f, 0.86f * g), new(0.88f * g, 0.20f, 0.64f * g)],
                [0.036f, 0.044f, 0.028f], 6),
        ], Id, sw);
    }

    private static void AttachYoggFleshMountain(UnitBuild u, Matrix4x4 sw, bool elite, bool king)
    {
        float w = king ? 1.15f : elite ? 1.07f : 1f;
        Vector3[] spine = [new(0f, 0.22f, -0.14f), new(-0.06f, 0.78f, -0.22f), new(0.04f, 1.46f, -0.08f), new(-0.02f, 2.02f, 0.10f)];
        u.Soft(Shape.Sweep(MaterialSlot.Hide, spine,
            [1.02f * w, 0.96f * w, 0.78f * w, 0.50f * w],
            [0.74f * w, 0.70f * w, 0.58f * w, 0.42f * w], 14, Vector3.UnitZ), sw, "shaft");

        u.Rigid("shaft", Ball(MaterialSlot.Armor, 0.58f * w, 0.48f * w, 0.50f * w, 12, 7), At(-0.62f * w, 1.38f, -0.06f) * sw);
        u.Rigid("shaft", Ball(MaterialSlot.Hide, 0.64f * w, 0.54f * w, 0.54f * w, 12, 7), At(0.64f * w, 1.24f, -0.04f) * sw);
        u.Rigid("crown", Ball(MaterialSlot.Armor, 0.62f * w, 0.44f * w, 0.52f * w, 14, 7), At(0.04f, 1.94f, 0.06f) * sw);
        u.Rigid("crown", Ball(MaterialSlot.Hide, 0.48f * w, 0.40f * w, 0.46f * w, 12, 6), At(-0.34f * w, 2.06f, -0.08f) * sw);
        u.Rigid("crown", Ball(MaterialSlot.Hide, 0.42f * w, 0.34f * w, 0.40f * w, 12, 6), At(0.38f * w, 1.96f, -0.04f) * sw);

        int ridgeCount = king ? 5 : elite ? 4 : 3;
        for (int k = 0; k < ridgeCount; k++)
        {
            float t = k / (float)(ridgeCount - 1);
            float y = float.Lerp(0.76f, 2.04f, t);
            float xOff = (0.76f + (0.12f * MathF.Sin(t * MathF.PI))) * w;
            float len = (0.52f + (0.22f * t)) * (king ? 1.24f : elite ? 1.12f : 1f);
            Symmetry.Pair(u, "shaft", [
                Spike(MaterialSlot.Bone, 0.105f * w, len, 5).Moved(Rot(-12f, 0f, -34f - (k * 7f)) * At(xOff, y, -0.10f)),
                Tube(MaterialSlot.Plate, [new(xOff * 0.66f, y - 0.12f, 0.22f), new(xOff * 1.04f, y, -0.02f), new(xOff * 0.78f, y + 0.16f, -0.34f)],
                    [0.052f, 0.068f, 0.044f], 6),
            ], Id, sw);
        }

        float ch = king ? 0.84f : elite ? 0.66f : 0.50f;
        u.Rigid("crown", Spike(MaterialSlot.Bone, 0.13f * w, ch, 5), Rot(-16f, 0f, 8f) * At(-0.14f * w, 2.18f, -0.06f) * sw);
        u.Rigid("crown", Spike(MaterialSlot.Bone, 0.11f * w, ch * 0.88f, 5), Rot(-12f, 0f, -20f) * At(0.28f * w, 2.08f, -0.04f) * sw);
        u.Rigid("crown", Spike(MaterialSlot.Bone, 0.10f * w, ch * 0.76f, 5), Rot(-14f, 0f, 30f) * At(-0.46f * w, 2.04f, -0.06f) * sw);
        u.Rigid("crown", Spike(MaterialSlot.Plate, 0.09f * w, ch * 0.66f, 5), Rot(-10f, 0f, -36f) * At(0.52f * w, 1.94f, -0.04f) * sw);
    }

    private static void AttachYoggChasmMaw(UnitBuild u, Matrix4x4 sw, bool elite, bool king)
    {
        float g = king ? 1.14f : elite ? 1.07f : 1f;
        Matrix4x4 maw = Rot(-6f, 0f, 0f) * At(0f, 1.12f, 0.56f * g) * sw;

        Vector2[] chasmVoid =
        [
            V(0f, 0.58f * g), V(0.34f * g, 0.34f * g), V(0.45f * g, 0.02f),
            V(0.34f * g, -0.36f * g), V(0f, -0.58f * g),
            V(-0.34f * g, -0.36f * g), V(-0.45f * g, 0.02f), V(-0.34f * g, 0.34f * g),
        ];
        u.Rigid("shaft", Slab(MaterialSlot.Abyss, 0.36f * g, 0.018f, chasmVoid), maw);

        Vector3[] lipPath = new Curve(
            new(0f, 0.60f * g, 0.12f), new(0.46f * g, 0.38f * g, 0.16f),
            new(0.50f * g, -0.36f * g, 0.16f), new(0f, -0.60f * g, 0.12f)).Path(9);
        Symmetry.Pair(u, "shaft", [
            Tube(MaterialSlot.Cloth, lipPath, [0.064f, 0.094f, 0.114f, 0.122f, 0.124f, 0.118f, 0.104f, 0.086f, 0.064f], 8),
            Slab(MaterialSlot.Plate, 0.14f * g, 0.014f,
                V(0.42f * g, 0.34f * g), V(0.62f * g, 0.18f * g),
                V(0.58f * g, -0.24f * g), V(0.40f * g, -0.38f * g)).Moved(At(0f, 0f, 0.02f)),
        ], Id, maw);

        // Crisp, roaring layered eldritch magenta-green void-fire tongues sculpted as jagged Slabs (zero 1px hair artifacts!).
        Vector2[] fireOuter =
        [
            V(0f, -0.44f * g), V(0.24f * g, -0.22f * g), V(0.28f * g, 0.04f * g), V(0.18f * g, 0.24f * g),
            V(0.22f * g, 0.34f * g), V(0.06f * g, 0.26f * g), V(0f, 0.48f * g), V(-0.08f * g, 0.24f * g),
            V(-0.22f * g, 0.30f * g), V(-0.27f * g, 0.02f * g), V(-0.22f * g, -0.24f * g),
        ];
        Vector2[] fireInner =
        [
            V(0f, -0.32f * g), V(0.16f * g, -0.14f * g), V(0.18f * g, 0.06f * g), V(0.09f * g, 0.18f * g),
            V(0.02f * g, 0.36f * g), V(-0.06f * g, 0.16f * g), V(-0.16f * g, 0.20f * g),
            V(-0.18f * g, -0.02f * g), V(-0.14f * g, -0.18f * g),
        ];
        u.Rigid("shaft", Slab(MaterialSlot.Lava, 0.10f * g, 0.010f, fireOuter), At(0f, 0f, 0.15f * g) * maw);
        u.Rigid("shaft", Slab(MaterialSlot.Energy, 0.10f * g, 0.008f, fireInner), At(0f, 0f, 0.21f * g) * maw);

        AttachYoggChasmFangs(u, maw, g, elite, king);
    }

    private static void AttachYoggChasmFangs(UnitBuild u, Matrix4x4 maw, float g, bool elite, bool king)
    {
        float fScale = king ? 1.18f : elite ? 1.09f : 1f;
        // Proud, completely unbroken staggered pale-bone fangs seated forward of the fleshy lip rim!
        var sideFangs = new (float X, float Y, float Len, float Rz)[]
        {
            (0.28f, 0.40f, 0.24f, 128f), (0.39f, 0.22f, 0.33f, 104f), (0.43f, 0.04f, 0.25f, 88f),
            (0.41f, -0.14f, 0.32f, 74f), (0.31f, -0.34f, 0.24f, 52f),
        };
        foreach (var (x, y, len, rz) in sideFangs)
        {
            Symmetry.Pair(u, "shaft", Spike(MaterialSlot.Bone, 0.050f * g, len * g * fScale, 5)
                .Moved(Rot(14f, 0f, rz) * At(x * g, y * g, 0.29f * g)), Id, maw);
        }

        u.Rigid("shaft", Spike(MaterialSlot.Bone, 0.056f * g, 0.28f * g * fScale, 5),
            Rot(168f, 0f, 0f) * At(0f, 0.54f * g, 0.28f * g) * maw);
        u.Rigid("shaft", Spike(MaterialSlot.Bone, 0.054f * g, 0.26f * g * fScale, 5),
            Rot(12f, 0f, 0f) * At(0f, -0.54f * g, 0.28f * g) * maw);
    }

    private static void AttachYoggBrowEyes(UnitBuild u, Matrix4x4 sw, bool elite, bool king)
    {
        float g = king ? 1.12f : elite ? 1.06f : 1f;
        Matrix4x4 brow = At(0f, 1.92f, 0.50f * g) * sw;

        u.Rigid("crown", Spike(MaterialSlot.Bone, 0.072f * g, 0.36f * g, 5), Rot(-22f, 0f, 44f) * At(-0.34f * g, 0.22f * g, 0.06f) * brow);
        u.Rigid("crown", Spike(MaterialSlot.Bone, 0.078f * g, 0.40f * g, 5), Rot(-20f, 0f, -42f) * At(0.32f * g, 0.20f * g, 0.08f) * brow);

        AttachYoggPredatorEye(u, At(-0.27f * g, 0.08f * g, 0.14f) * brow, 0.145f * g, MaterialSlot.Lava, -18f);
        AttachYoggPredatorEye(u, At(0.24f * g, 0.12f * g, 0.15f) * brow, 0.155f * g, MaterialSlot.Energy, 16f);
        AttachYoggPredatorEye(u, At(-0.04f * g, 0.22f * g, 0.12f) * brow, 0.105f * g, MaterialSlot.Lava, -8f);
        AttachYoggPredatorEye(u, At(-0.46f * g, -0.05f * g, 0.04f) * brow, 0.095f * g, MaterialSlot.Energy, -26f);
        AttachYoggPredatorEye(u, At(0.45f * g, -0.02f * g, 0.06f) * brow, 0.105f * g, MaterialSlot.Lava, 24f);

        if (!elite) return;
        AttachYoggPredatorEye(u, At(0.06f * g, -0.04f * g, 0.17f) * brow, 0.082f * g, MaterialSlot.Energy, 10f);
        AttachYoggPredatorEye(u, At(0.36f * g, 0.26f * g, 0.04f) * brow, 0.092f * g, MaterialSlot.Lava, 28f);

        if (!king) return;
        AttachYoggPredatorEye(u, At(-0.36f * g, 0.27f * g, 0.03f) * brow, 0.095f * g, MaterialSlot.Energy, -26f);
        AttachYoggPredatorEye(u, At(0.02f * g, 0.36f * g, 0.02f) * brow, 0.115f * g, MaterialSlot.Lava, 6f);
    }

    private static void AttachYoggPredatorEye(UnitBuild u, Matrix4x4 at, float r, MaterialSlot iris, float roll)
    {
        Matrix4x4 m = Rot(0f, 0f, roll) * at;
        Vector2[] socket = [V(-r * 1.42f, 0f), V(-r * 0.72f, r * 0.72f), V(0f, r * 0.86f), V(r * 0.72f, r * 0.72f),
            V(r * 1.42f, 0f), V(r * 0.72f, -r * 0.68f), V(0f, -r * 0.82f), V(-r * 0.72f, -r * 0.68f)];
        Vector2[] glowEye = [V(-r * 1.12f, -r * 0.04f), V(-r * 0.54f, r * 0.44f), V(0f, r * 0.56f), V(r * 0.54f, r * 0.44f),
            V(r * 1.12f, -r * 0.04f), V(r * 0.54f, -r * 0.52f), V(0f, -r * 0.62f), V(-r * 0.54f, -r * 0.52f)];
        Vector2[] slit = [V(0f, r * 0.50f), V(r * 0.19f, 0f), V(0f, -r * 0.52f), V(-r * 0.19f, 0f)];

        u.Rigid("crown", Slab(MaterialSlot.Abyss, r * 0.70f, 0.008f, socket), m);
        u.Rigid("crown", Slab(iris, r * 0.30f, 0.006f, glowEye), At(0f, -r * 0.04f, r * 0.34f) * m);
        u.Rigid("crown", Slab(MaterialSlot.Abyss, r * 0.24f, 0.004f, slit), At(0f, -r * 0.04f, r * 0.52f) * m);
        u.Rigid("crown", Tube(MaterialSlot.Armor,
            [new(-r * 1.40f, r * 0.12f, r * 0.42f), new(0f, r * 0.66f, r * 0.54f), new(r * 1.40f, r * 0.12f, r * 0.42f)],
            [r * 0.20f, r * 0.34f, r * 0.20f], 6), m);
    }

    private static void AttachYoggTentacles(UnitBuild u, Matrix4x4 sw, bool elite, bool king)
    {
        float r = king ? 1.12f : elite ? 1.06f : 1f;
        Vector3[] lowLeft = new Curve(
            new(-0.66f * r, 0.42f, 0.28f), new(-1.28f * r, 0.38f, 0.46f),
            new(-1.48f * r, 0.90f, 0.56f), new(-1.14f * r, 1.40f * r, 0.64f)).Path(9);
        AttachOneYoggTentacle(u, sw, lowLeft, 0.180f, MaterialSlot.Lava, (elite, king), -1f);

        Vector3[] lowRight = new Curve(
            new(0.68f * r, 0.44f, 0.18f), new(1.34f * r, 0.44f, 0.26f),
            new(1.54f * r, 1.00f, 0.32f), new(1.22f * r, 1.54f * r, 0.46f)).Path(9);
        AttachOneYoggTentacle(u, sw, lowRight, 0.182f, MaterialSlot.Energy, (elite, king), 1f);

        Vector3[] midLeft = new Curve(
            new(-0.64f * r, 1.16f, -0.06f), new(-1.30f * r, 1.36f, -0.10f),
            new(-1.52f * r, 1.90f, 0.04f), new(-1.08f * r, 2.26f * r, 0.22f)).Path(9);
        AttachOneYoggTentacle(u, sw, midLeft, 0.160f, MaterialSlot.Energy, (elite, king), -1f);

        Vector3[] midRight = new Curve(
            new(0.68f * r, 1.14f, -0.10f), new(1.36f * r, 1.40f, -0.16f),
            new(1.56f * r, 1.96f, -0.04f), new(1.16f * r, 2.36f * r, 0.18f)).Path(9);
        AttachOneYoggTentacle(u, sw, midRight, 0.164f, MaterialSlot.Lava, (elite, king), 1f);

        if (elite) AttachYoggEscalatedTentacles(u, sw, r, king);
    }

    private static void AttachYoggEscalatedTentacles(UnitBuild u, Matrix4x4 sw, float r, bool king)
    {
        Vector3[] hiLeft = new Curve(
            new(-0.48f * r, 1.66f, -0.26f), new(-1.12f * r, 2.06f, -0.34f),
            new(-1.26f * r, 2.56f, -0.18f), new(-0.78f * r, 2.76f * r, 0.06f)).Path(9);
        AttachOneYoggTentacle(u, sw, hiLeft, 0.146f, MaterialSlot.Lava, (true, king), -1f);

        Vector3[] hiRight = new Curve(
            new(0.50f * r, 1.64f, -0.28f), new(1.16f * r, 2.10f, -0.36f),
            new(1.30f * r, 2.60f, -0.20f), new(0.82f * r, 2.80f * r, 0.06f)).Path(9);
        AttachOneYoggTentacle(u, sw, hiRight, 0.148f, MaterialSlot.Energy, (true, king), 1f);

        if (!king) return;
        Vector3[] frontLeft = new Curve(
            new(-0.58f * r, 0.26f, 0.62f), new(-1.10f * r, 0.22f, 0.90f),
            new(-1.34f * r, 0.56f, 0.94f), new(-1.02f * r, 0.94f, 0.96f)).Path(8);
        Vector3[] frontRight = new Curve(
            new(0.60f * r, 0.26f, 0.56f), new(1.16f * r, 0.24f, 0.80f),
            new(1.40f * r, 0.62f, 0.82f), new(1.08f * r, 1.02f, 0.86f)).Path(8);
        AttachOneYoggTentacle(u, sw, frontLeft, 0.140f, MaterialSlot.Energy, (true, true), -1f);
        AttachOneYoggTentacle(u, sw, frontRight, 0.140f, MaterialSlot.Lava, (true, true), 1f);
    }

    private static void AttachOneYoggTentacle(
        UnitBuild u, Matrix4x4 sw, Vector3[] path, float baseR,
        MaterialSlot nodeSlot, (bool Elite, bool King) flags, float side)
    {
        float[] rad = Enumerable.Range(0, path.Length)
            .Select(k => float.Lerp(baseR, 0.034f, k / (float)(path.Length - 1))).ToArray();
        Vector3[] inner = path.Select(p => p + new Vector3(-side * 0.025f, -0.015f, 0.052f)).ToArray();
        float[] innerRad = rad.Select(x => x * 0.66f).ToArray();
        u.Rigid("base", Tube(MaterialSlot.Hide, path, rad, 8), sw);
        u.Rigid("base", Tube(MaterialSlot.Cloth, inner, innerRad, 6), sw);

        for (int k = 2; k < path.Length - 1; k += 2)
        {
            u.Rigid("base", Spike(MaterialSlot.Bone, rad[k] * 0.44f, rad[k] * 2.4f, 5),
                Rot(0f, 0f, -side * 58f) * At(path[k] + new Vector3(side * rad[k] * 0.55f, 0.02f, -0.02f)) * sw);
            u.Rigid("base", Ball(nodeSlot, rad[k] * 0.48f, 7),
                At(inner[k] + new Vector3(0f, 0f, rad[k] * 0.44f)) * sw);
        }
        if (flags.Elite)
        {
            u.Rigid("base", Spike(MaterialSlot.Bone, 0.044f, flags.King ? 0.30f : 0.22f, 5),
                Rot(14f, 0f, side * 22f) * At(path[^1]) * sw);
        }
    }

    private static void AttachYoggRiftCrown(UnitBuild u, Matrix4x4 view)
    {
        // Champion: blazing organic reality-rending spacetime tear framed by smooth sweeping eldritch bone-horn pincers!
        Matrix4x4 rift = At(0f, 2.38f, -0.28f) * view;
        Vector2[] jaggedTear =
        [
            V(0.06f, 0.92f), V(0.24f, 0.46f), V(0.56f, 0.60f), V(0.38f, 0.16f), V(0.72f, -0.06f),
            V(0.32f, -0.34f), V(0f, -0.46f), V(-0.32f, -0.34f), V(-0.72f, -0.02f),
            V(-0.36f, 0.18f), V(-0.54f, 0.62f), V(-0.22f, 0.44f),
        ];
        Vector2[] innerCrack = jaggedTear.Select(p => p * 0.60f).ToArray();
        u.Rigid("crown", Slab(MaterialSlot.Lava, 0.056f, 0.010f, jaggedTear), rift);
        u.Rigid("crown", Slab(MaterialSlot.Energy, 0.068f, 0.008f, innerCrack), At(0f, 0f, 0.02f) * rift);

        Vector3[] hornArc = new Curve(
            new(0.42f, -0.22f, -0.02f), new(0.82f, 0.04f, -0.02f),
            new(0.88f, 0.48f, 0.02f), new(0.54f, 0.84f, 0.04f)).Path(8);
        Symmetry.Pair(u, "crown", [
            Tube(MaterialSlot.Bone, hornArc, [0.088f, 0.078f, 0.068f, 0.058f, 0.048f, 0.038f, 0.028f, 0.014f], 7),
            Tube(MaterialSlot.Crystal, hornArc, [0.040f, 0.036f, 0.032f, 0.028f, 0.024f, 0.020f, 0.016f, 0.010f], 6)
                .Moved(At(-0.04f, 0.02f, 0.03f)),
        ], Id, rift);
    }
}
