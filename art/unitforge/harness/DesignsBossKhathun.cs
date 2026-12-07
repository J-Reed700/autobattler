using System.Numerics;
using AstralBreach.Art.Units.Profile;
using PixelForge.Palette;
using PixelForge.Sdf;
using PixelForge.Shading;
using static Kit;

/// <summary>
/// Kha'thun, The Unraveler (<c>boss_khathun_architect</c>): Act 5 Colossal Void Dimension Non-Euclidean Architect Deity
/// rendered natively at 512×512 on <see cref="StructureRig"/>. A towering levitating fractured obsidian octahedron
/// prism cage split apart into sheared bone-inlaid monolith plates revealing a roaring magenta-and-cyan singularity
/// event-horizon core with geometric rune bands, crowned by tilted concentric impossible-angle crystalline halos,
/// floating shattered monolith shards, and six articulated angular shadow-crystal blade-arms framing the core.
/// </summary>
public static partial class Designs
{
    /// <summary>Builds <c>boss_khathun_architect</c> across Standard, Elite, and Champion tiers.</summary>
    private static UnitBuild BossKhathun(Tier tier)
    {
        bool elite = tier >= Tier.Elite, king = tier == Tier.Champion;
        float top = king ? 2.96f : elite ? 2.72f : 2.50f;
        var u = StyleKhathun(new UnitBuild(new StructureRig(0.44f, 1.84f, top, 0.50f), UnitFaction.Eclipse))
            .Colossal().Standing(ProceduralRig.Idle, 0f).Scaled(2.04f * tier.Size());

        Matrix4x4 view = ViewerFrame.On(u, "base", Vector3.Zero);
        Matrix4x4 angled = Rot(0f, -18f, 0f) * view;
        AttachKhathunRiftPlinth(u, angled, elite, king);
        AttachKhathunPrismCage(u, angled, elite, king);
        AttachKhathunSingularityCore(u, angled, elite, king);
        AttachKhathunCrystalHalos(u, view, elite, king);
        AttachKhathunCrystalArms(u, angled, elite, king);
        AttachKhathunMonolithShards(u, angled, elite, king);
        return u;
    }

    private static UnitBuild StyleKhathun(UnitBuild u)
    {
        var magentaRamp = new RampStyle(4, 0.28f, 0.06f, 6f, 1.25f);
        var cyanRamp = new RampStyle(4, 0.26f, 0.07f, 5f, 1.25f);
        var amethystRamp = new RampStyle(4, 0.28f, 0.05f, 6f, 1.20f);
        return u
            .Glow(Rgb.FromHex("#2cf4ff"))
            .Backdropped(Rgb.FromHex("#09061a"))
            .Style(MaterialSlot.Abyss, TwoTone.Of("#05040c", 0.03f, 0.02f))
            .Style(MaterialSlot.Stone, TwoTone.Of("#16112a", 0.08f, 0.04f))
            .Style(MaterialSlot.Armor, TwoTone.Of("#2b1f54", 0.10f, 0.04f))
            .Style(MaterialSlot.Plate, TwoTone.Of("#543c92", 0.10f, 0.04f))
            .Style(MaterialSlot.Trim, TwoTone.Of("#8f78c4", 0.09f, 0.04f))
            .Style(MaterialSlot.Bone, TwoTone.Of("#e4dcf2", 0.09f, 0.04f))
            .Style(MaterialSlot.Lava, new SurfaceStyle(
                PaletteRamp.Create(Rgb.FromHex("#ff2e93"), magentaRamp), 0f, 1f, true))
            .Style(MaterialSlot.Energy, new SurfaceStyle(
                PaletteRamp.Create(Rgb.FromHex("#2cf4ff"), cyanRamp), 0f, 1f, true))
            .Style(MaterialSlot.Crystal, new SurfaceStyle(
                PaletteRamp.Create(Rgb.FromHex("#a644ff"), amethystRamp), 0f, 1f, true));
    }

    private static void AttachKhathunRiftPlinth(UnitBuild u, Matrix4x4 angled, bool elite, bool king)
    {
        float g = king ? 1.14f : elite ? 1.07f : 1f;
        Vector2[] dais = [V(0f, 0.02f), V(0.96f * g, 0.02f), V(1.04f * g, 0.14f), V(0.84f * g, 0.24f), V(0f, 0.24f)];
        u.Rigid("base", Shape.Lathe(MaterialSlot.Stone, dais, 8, faceted: true), angled);
        u.Rigid("base", Torus.Of(MaterialSlot.Energy, 0.92f * g, 0.050f, 8, 6), At(0f, 0.18f, 0f) * angled);
        u.Rigid("base", Torus.Of(MaterialSlot.Lava, 0.66f * g, 0.046f, 6, 6), Rot(0f, 30f, 0f) * At(0f, 0.24f, 0f) * angled);
        if (king)
        {
            u.Rigid("base", Torus.Of(MaterialSlot.Crystal, 1.08f * g, 0.046f, 8, 6), Rot(0f, 22.5f, 0f) * At(0f, 0.11f, 0f) * angled);
        }

        Symmetry.Pair(u, "base", [
            Tube(MaterialSlot.Armor, [new(0.64f * g, 0.22f, 0.20f * g), new(0.46f * g, 0.62f, 0.12f * g), new(0.32f * g, 0.94f, 0.06f * g)],
                [0.084f, 0.064f, 0.048f], 4, faceted: true),
            Tube(MaterialSlot.Energy, [new(0.64f * g, 0.22f, 0.20f * g), new(0.46f * g, 0.62f, 0.12f * g), new(0.32f * g, 0.94f, 0.06f * g)],
                [0.034f, 0.028f, 0.024f], 4, faceted: true).Moved(At(0.04f, 0f, 0.04f)),
            Spike(MaterialSlot.Bone, 0.072f * g, (king ? 0.44f : 0.30f) * g, 4)
                .Moved(Rot(0f, 0f, -18f) * At(0.84f * g, 0.18f, 0.20f * g)),
        ], Id, angled);
    }

    private static void AttachKhathunPrismCage(UnitBuild u, Matrix4x4 angled, bool elite, bool king)
    {
        float g = king ? 1.12f : elite ? 1.06f : 1f;
        Vector2[] lowerPyr = [V(0.02f, 0.44f), V(0.54f * g, 1.16f), V(0.44f * g, 1.24f), V(0.02f, 1.16f)];
        u.Rigid("shaft", Shape.Lathe(MaterialSlot.Stone, lowerPyr, 4, faceted: true), Rot(0f, 45f, 0f) * angled);
        u.Rigid("shaft", Torus.Of(MaterialSlot.Energy, 0.50f * g, 0.036f, 4, 5), Rot(0f, 45f, 0f) * At(0f, 1.16f, 0f) * angled);
        Symmetry.Pair(u, "shaft", Tube(MaterialSlot.Bone,
            [new(0.02f, 0.42f, 0.02f), new(0.38f * g, 1.16f, 0.38f * g)], [0.032f, 0.042f], 4, faceted: true), Id, angled);

        // UPPER FRACTURED NON-EUCLIDEAN MONOLITH CROWN-PRISM: cleanly separated fracture cracks (ZERO z-fighting!).
        Matrix4x4 top = At(0f, 1.82f, 0f) * angled;
        u.Rigid("crown", Slab(MaterialSlot.Stone, 0.26f * g, 0.016f,
            V(0f, 0.84f * g), V(0.18f * g, 0.10f), V(0f, -0.02f), V(-0.18f * g, 0.10f)), top);
        u.Rigid("crown", Slab(MaterialSlot.Bone, 0.30f * g, 0.008f,
            V(0f, 0.88f * g), V(0.065f * g, 0.14f), V(0f, 0.04f), V(-0.065f * g, 0.14f)), At(0f, 0f, 0.03f) * top);
        Symmetry.Pair(u, "crown", [
            Slab(MaterialSlot.Armor, 0.24f * g, 0.014f,
                V(0.24f * g, 0.04f), V(0.58f * g, 0.06f), V(0.36f * g, 0.66f * g), V(0.20f * g, 0.52f * g))
                .Moved(Rot(0f, 14f, -8f) * At(0.04f * g, 0.04f, -0.02f)),
            Slab(MaterialSlot.Lava, 0.14f * g, 0.008f,
                V(0.15f * g, 0.06f), V(0.23f * g, 0.06f), V(0.19f * g, 0.54f * g), V(0.12f * g, 0.50f * g))
                .Moved(At(0f, 0.02f, 0.09f)),
            Tube(MaterialSlot.Bone, [new(0.58f * g, 0.08f, 0.10f), new(0.36f * g, 0.68f * g, 0.08f)],
                [0.036f, 0.028f], 4, faceted: true),
        ], Id, top);

        // Four angular obsidian containment pylons with proud architectural bone collar clamps (zero stray white crumbs!).
        for (int k = 0; k < 4; k++)
        {
            float ang = (45f + (k * 90f)) * MathF.PI / 180f;
            float r = 0.50f * g;
            Vector3 p0 = new(MathF.Cos(ang) * r, 1.10f, MathF.Sin(ang) * r);
            Vector3 pm = new(MathF.Cos(ang) * (r + 0.16f * g), 1.48f, MathF.Sin(ang) * (r + 0.16f * g));
            Vector3 p1 = new(MathF.Cos(ang) * r, 1.88f, MathF.Sin(ang) * r);
            u.Rigid("shaft", Tube(MaterialSlot.Armor, [p0, pm, p1], [0.068f, 0.084f, 0.068f], 4, faceted: true), angled);
            u.Rigid("shaft", Box(MaterialSlot.Bone, 0.138f, 0.14f * g, 0.138f, 0.012f), Rot(0f, 45f, 0f) * At(pm) * angled);
        }
    }

    private static void AttachKhathunSingularityCore(UnitBuild u, Matrix4x4 angled, bool elite, bool king)
    {
        float g = king ? 1.16f : elite ? 1.08f : 1f;
        Matrix4x4 core = At(0f, 1.48f, 0.04f) * angled;

        Vector2[] starCyan = Star(0.40f * g, 0.18f * g, 4);
        Vector2[] starMag = Star(0.36f * g, 0.16f * g, 4);
        u.Rigid("shaft", Slab(MaterialSlot.Energy, 0.08f, 0.010f, starCyan), Rot(0f, 0f, 45f) * core);
        u.Rigid("shaft", Slab(MaterialSlot.Lava, 0.10f, 0.010f, starMag), At(0f, 0f, 0.06f * g) * core);

        Vector2[] voidDia = [V(0f, 0.22f * g), V(0.18f * g, 0f), V(0f, -0.22f * g), V(-0.18f * g, 0f)];
        u.Rigid("shaft", Slab(MaterialSlot.Abyss, 0.18f * g, 0.014f, voidDia), At(0f, 0f, 0.12f * g) * core);
        u.Rigid("shaft", Torus.Of(MaterialSlot.Energy, 0.19f * g, 0.028f, 4, 4).Moved(Rot(90f)), At(0f, 0f, 0.21f * g) * core);
        u.Rigid("shaft", Box(MaterialSlot.Bone, 0.064f * g, 0.064f * g, 0.064f * g, 0.006f), Rot(45f, 45f, 0f) * At(0f, 0f, 0.24f * g) * core);

        u.Rigid("shaft", Torus.Of(MaterialSlot.Energy, 0.44f * g, 0.038f, 6, 5), Rot(64f, 22f, -32f) * core);
        u.Rigid("shaft", Torus.Of(MaterialSlot.Lava, 0.46f * g, 0.036f, 8, 5), Rot(68f, -28f, 36f) * core);
        if (elite)
        {
            u.Rigid("shaft", Torus.Of(MaterialSlot.Bone, 0.54f * g, 0.028f, 4, 4), Rot(86f, 12f, 20f) * core);
        }
    }

    private static void AttachKhathunCrystalHalos(UnitBuild u, Matrix4x4 view, bool elite, bool king)
    {
        float g = king ? 1.14f : elite ? 1.07f : 1f;
        Matrix4x4 halo = At(0f, 2.12f, -0.28f) * view;

        u.Rigid("crown", Torus.Of(MaterialSlot.Crystal, 0.86f * g, 0.056f, 6, 5).Moved(Rot(90f)), Rot(8f, -14f, 14f) * halo);
        u.Rigid("crown", Torus.Of(MaterialSlot.Energy, 0.64f * g, 0.042f, 4, 5).Moved(Rot(90f)), Rot(-10f, 12f, -18f) * halo);

        if (!elite) return;
        Matrix4x4 h2 = Rot(-14f, 20f, -24f) * halo;
        u.Rigid("crown", Torus.Of(MaterialSlot.Bone, 1.04f * g, 0.046f, 8, 5).Moved(Rot(90f)), h2);
        for (int k = 0; k < 4; k++)
        {
            float a = (MathF.Tau * k / 4f) + (MathF.PI / 4f);
            Vector3 p = new(MathF.Cos(a) * 1.04f * g, MathF.Sin(a) * 1.04f * g, 0f);
            u.Rigid("crown", Spike(k % 2 == 0 ? MaterialSlot.Energy : MaterialSlot.Lava, 0.056f, 0.26f * g, 4),
                Rot(0f, 0f, (a * 180f / MathF.PI) - 90f) * At(p) * h2);
        }

        if (!king) return;
        Matrix4x4 h3 = Rot(6f, -8f, 6f) * At(0f, 0.06f, -0.08f) * halo;
        u.Rigid("crown", Torus.Of(MaterialSlot.Lava, 1.24f * g, 0.054f, 6, 5).Moved(Rot(90f)), h3);
        for (int k = 0; k < 6; k++)
        {
            float a = MathF.Tau * k / 6f;
            Vector3 p = new(MathF.Cos(a) * 1.24f * g, MathF.Sin(a) * 1.24f * g, 0f);
            u.Rigid("crown", Spike(k % 2 == 0 ? MaterialSlot.Bone : MaterialSlot.Crystal, 0.060f, 0.34f * g, 4),
                Rot(0f, 0f, (a * 180f / MathF.PI) - 90f) * At(p) * h3);
        }
    }

    private static void AttachKhathunCrystalArms(UnitBuild u, Matrix4x4 angled, bool elite, bool king)
    {
        float g = king ? 1.16f : elite ? 1.08f : 1f;
        AttachCrystalArmPair(u, angled,
            new(0.46f * g, 1.90f, -0.02f), new(1.12f * g, 2.22f, 0.06f), new(0.88f * g, 2.58f * g, 0.30f),
            MaterialSlot.Energy, (elite, king));
        AttachCrystalArmPair(u, angled,
            new(0.56f * g, 1.50f, 0.04f), new(1.34f * g, 1.54f, 0.16f), new(1.06f * g, 1.18f, 0.46f),
            MaterialSlot.Lava, (elite, king));
        AttachCrystalArmPair(u, angled,
            new(0.44f * g, 1.08f, 0.06f), new(1.08f * g, 0.84f, 0.22f), new(0.80f * g, 0.56f, 0.48f),
            MaterialSlot.Crystal, (elite, king));
    }

    private static void AttachCrystalArmPair(
        UnitBuild u, Matrix4x4 angled, Vector3 sh, Vector3 el, Vector3 wr,
        MaterialSlot jointGlow, (bool Elite, bool King) flags)
    {
        Vector3 dir = Vector3.Normalize(wr - el);
        Vector3 tip = wr + (dir * (flags.King ? 0.44f : flags.Elite ? 0.34f : 0.26f));
        Vector3 clawA = wr + (dir * 0.28f) + new Vector3(0f, 0.11f, 0.06f);
        Vector3 clawB = wr + (dir * 0.28f) + new Vector3(0f, -0.11f, 0.06f);
        Vector3 elFin = el + new Vector3(0.24f, 0.14f, -0.02f);

        Symmetry.Pair(u, "shaft", [
            Box(MaterialSlot.Stone, 0.22f, 0.22f, 0.22f, 0.016f).Moved(Rot(0f, 0f, 45f) * At(sh)),
            Tube(MaterialSlot.Armor, [sh, el], [0.115f, 0.092f], 4, faceted: true),
            Box(jointGlow, 0.16f, 0.16f, 0.16f, 0.012f).Moved(Rot(0f, 45f, 45f) * At(el)),
            Tube(MaterialSlot.Plate, [el, wr], [0.105f, 0.074f], 4, faceted: true),
            Tube(MaterialSlot.Bone, [wr, tip], [0.060f, 0.018f], 4, faceted: true),
            Tube(jointGlow, [wr, clawA], [0.040f, 0.016f], 4, faceted: true),
            Tube(jointGlow, [wr, clawB], [0.040f, 0.016f], 4, faceted: true),
            Tube(MaterialSlot.Stone, [el, elFin], [0.066f, 0.020f], 4, faceted: true),
        ], Id, angled);

        if (!flags.Elite) return;
        Vector3 eliteFin = el + new Vector3(0.32f, 0.20f, -0.02f);
        Symmetry.Pair(u, "shaft", [
            Tube(MaterialSlot.Bone, [el, eliteFin], [0.052f, 0.018f], 4, faceted: true),
            Box(flags.King ? MaterialSlot.Lava : jointGlow, 0.105f, 0.105f, 0.105f, 0.008f).Moved(Rot(45f, 45f, 0f) * At(wr)),
        ], Id, angled);
    }

    private static void AttachKhathunMonolithShards(UnitBuild u, Matrix4x4 angled, bool elite, bool king)
    {
        float g = king ? 1.14f : elite ? 1.07f : 1f;
        AttachShardPair(u, angled, new(0.90f * g, 2.40f, -0.08f), new(0.46f * g, 2.10f, -0.04f), 0.30f * g, MaterialSlot.Energy);
        AttachShardPair(u, angled, new(0.94f * g, 0.50f, -0.10f), new(0.50f * g, 0.88f, -0.02f), 0.26f * g, MaterialSlot.Lava);
        if (!elite) return;
        AttachShardPair(u, angled, new(1.28f * g, 1.94f, -0.14f), new(0.94f * g, 2.00f, -0.02f), 0.28f * g, MaterialSlot.Crystal);
        if (!king) return;
        AttachShardPair(u, angled, new(1.30f * g, 1.00f, -0.14f), new(0.96f * g, 0.92f, 0.08f), 0.30f * g, MaterialSlot.Energy);
    }

    private static void AttachShardPair(
        UnitBuild u, Matrix4x4 angled, Vector3 pos, Vector3 anchor, float len, MaterialSlot rune)
    {
        Vector2[] wedge = [V(0f, len), V(len * 0.38f, len * 0.12f), V(len * 0.18f, -len * 0.68f), V(-len * 0.28f, -len * 0.28f)];
        Symmetry.Pair(u, "crown", [
            Tube(rune, [anchor, pos], [0.030f, 0.026f], 4, faceted: true),
            Slab(MaterialSlot.Stone, 0.13f, 0.012f, wedge).Moved(Rot(12f, 18f, -18f) * At(pos)),
            Slab(rune, 0.145f, 0.006f, V(0f, len * 0.56f), V(len * 0.14f, 0f), V(0f, -len * 0.38f), V(-len * 0.14f, 0f))
                .Moved(Rot(12f, 18f, -18f) * At(pos)),
        ], Id, angled);
    }

    private static Vector2[] Star(float rOuter, float rInner, int points)
    {
        var pts = new Vector2[points * 2];
        for (int k = 0; k < points * 2; k++)
        {
            float a = MathF.Tau * k / (points * 2);
            float r = (k % 2 == 0) ? rOuter : rInner;
            pts[k] = new Vector2(MathF.Cos(a) * r, MathF.Sin(a) * r);
        }
        return pts;
    }
}
