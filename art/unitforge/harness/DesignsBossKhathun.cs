using System.Numerics;
using AstralBreach.Art.Units.Profile;
using PixelForge.Palette;
using PixelForge.Sdf;
using PixelForge.Shading;
using static Kit;

/// <summary>
/// Kha'thun, The Unraveler (<c>boss_khathun_architect</c>): Act 5 Colossal Void Dimension Reality-Unraveler rendered
/// natively at 512×512 on <see cref="StructureRig"/>. A monumental sculpted dark-obsidian sovereign cathedral-monolith
/// split cleanly down the center by a burning vertical dimensional rift-chasm housing a suspended cyclopean void-eye,
/// flanked by sweeping curved bone-and-obsidian cathedral rib-wings, heavy floating rune-carved monolith obelisk
/// tablets, and thick sculpted void-tendrils coiling around an ancient hovering obsidian pedestal ring. Escalates
/// from an awakened cathedral monolith (Standard) to tiered curved rib-wings and flanking rune tablets (Elite) to a
/// full reality-shattering cathedral spire-crown, surging void tendrils, and blazing dimensional core (Champion).
/// </summary>
public static partial class Designs
{
    /// <summary>Builds <c>boss_khathun_architect</c> across Standard, Elite, and Champion tiers.</summary>
    private static UnitBuild BossKhathun(Tier tier)
    {
        bool elite = tier >= Tier.Elite, king = tier == Tier.Champion;
        float top = king ? 3.06f : elite ? 2.86f : 2.68f;
        var u = StyleKhathun(new UnitBuild(new StructureRig(0.44f, 1.88f, top, 0.50f), UnitFaction.Eclipse))
            .Colossal().Standing(ProceduralRig.Idle, 0f).Scaled(2.04f * tier.Size());

        Matrix4x4 view = ViewerFrame.On(u, "base", Vector3.Zero);
        Matrix4x4 face = Rot(0f, -12f, 0f) * view;
        AttachKhathunPedestalAndTendrils(u, face, elite, king);
        AttachKhathunCathedralWings(u, face, elite, king);
        AttachKhathunSplitMonolith(u, face, elite, king);
        AttachKhathunRiftEyeAndFissure(u, face, elite, king);
        AttachKhathunRuneTablets(u, face, elite, king);
        if (king) AttachKhathunSovereignCrown(u, face);
        return u;
    }

    private static UnitBuild StyleKhathun(UnitBuild u)
    {
        var magentaRamp = new RampStyle(3, 0.16f, 0.06f, 5f, 1.22f);
        var cyanRamp = new RampStyle(3, 0.16f, 0.06f, 4f, 1.20f);
        var amethystRamp = new RampStyle(3, 0.16f, 0.05f, 5f, 1.18f);
        return u
            .Glow(Rgb.FromHex("#ff2e93"))
            .Backdropped(Rgb.FromHex("#0c051a"))
            .Style(MaterialSlot.Abyss, TwoTone.Of("#05030a", 0.03f, 0.02f))
            .Style(MaterialSlot.Stone, TwoTone.Of("#150f28", 0.08f, 0.04f))
            .Style(MaterialSlot.Hide, TwoTone.Of("#231442", 0.09f, 0.04f))
            .Style(MaterialSlot.Armor, TwoTone.Of("#3b236c", 0.10f, 0.04f))
            .Style(MaterialSlot.Plate, TwoTone.Of("#6e56a0", 0.10f, 0.04f))
            .Style(MaterialSlot.Bone, TwoTone.Of("#e8dff4", 0.09f, 0.04f))
            .Style(MaterialSlot.Lava, new SurfaceStyle(
                PaletteRamp.Create(Rgb.FromHex("#ff2e93"), magentaRamp), 0f, 1f, true))
            .Style(MaterialSlot.Crystal, new SurfaceStyle(
                PaletteRamp.Create(Rgb.FromHex("#9e42ff"), amethystRamp), 0f, 1f, true))
            .Style(MaterialSlot.Energy, new SurfaceStyle(
                PaletteRamp.Create(Rgb.FromHex("#4cf4ff"), cyanRamp), 0f, 1f, true));
    }

    private static void AttachKhathunPedestalAndTendrils(UnitBuild u, Matrix4x4 face, bool elite, bool king)
    {
        float g = king ? 1.14f : elite ? 1.07f : 1f;
        // Ancient sculpted dark-obsidian hovering basin & ring framing a deep Abyss void-well underneath the monolith.
        Vector2[] basin = [V(0f, 0.02f), V(1.06f * g, 0.04f), V(1.14f * g, 0.16f), V(0.86f * g, 0.25f), V(0f, 0.22f)];
        u.Rigid("base", Shape.Lathe(MaterialSlot.Abyss, basin, 24, smoothProfile: true), face);
        u.Rigid("base", Torus.Of(MaterialSlot.Stone, 1.04f * g, 0.102f, 26, 8), At(0f, 0.15f, 0f) * face);
        u.Rigid("base", Torus.Of(MaterialSlot.Plate, 1.11f * g, 0.036f, 26, 7), At(0f, 0.18f, 0f) * face);
        u.Rigid("base", Torus.Of(MaterialSlot.Crystal, 0.80f * g, 0.056f, 24, 7), At(0f, 0.22f, 0.02f) * face);
        u.Rigid("base", Torus.Of(MaterialSlot.Lava, 0.52f * g, 0.050f, 20, 7), At(0f, 0.25f, 0.04f) * face);
        if (king)
        {
            u.Rigid("base", Torus.Of(MaterialSlot.Energy, 1.16f * g, 0.042f, 28, 7), At(0f, 0.09f, 0f) * face);
        }

        // Thick sculpted void-tendrils coiling up from the pedestal ring to clasp the hovering monolith base.
        Vector3[] frontCoil = new Curve(
            new(0.88f * g, 0.18f, 0.36f * g), new(1.12f * g, 0.44f, 0.28f * g),
            new(0.84f * g, 0.82f, 0.24f * g), new(0.46f * g, 1.08f, 0.16f * g)).Path(9);
        Vector3[] backCoil = new Curve(
            new(0.76f * g, 0.20f, -0.26f * g), new(1.16f * g, 0.58f, -0.24f * g),
            new(1.00f * g, 1.06f, -0.10f * g), new(0.58f * g, 1.28f, -0.02f * g)).Path(9);
        Symmetry.Pair(u, "base", [
            Tube(MaterialSlot.Hide, frontCoil, [0.114f, 0.104f, 0.094f, 0.082f, 0.070f, 0.060f, 0.050f, 0.040f, 0.028f], 8),
            Tube(MaterialSlot.Crystal, frontCoil, [0.044f, 0.040f, 0.036f, 0.032f, 0.028f, 0.026f, 0.022f, 0.018f, 0.014f], 6)
                .Moved(At(-0.03f, 0.02f, 0.050f)),
            Spike(MaterialSlot.Stone, 0.14f * g, (king ? 0.58f : 0.44f) * g, 5)
                .Moved(Rot(12f, 0f, -22f) * At(0.96f * g, 0.16f, 0.20f * g)),
            Spike(MaterialSlot.Bone, 0.064f * g, (king ? 0.44f : 0.30f) * g, 5)
                .Moved(Rot(14f, 0f, -30f) * At(0.86f * g, 0.22f, 0.28f * g)),
        ], Id, face);

        if (!elite) return;
        Symmetry.Pair(u, "base", [
            Tube(MaterialSlot.Stone, backCoil, [0.102f, 0.094f, 0.086f, 0.076f, 0.066f, 0.056f, 0.046f, 0.036f, 0.026f], 8),
            Tube(MaterialSlot.Lava, backCoil, [0.038f, 0.034f, 0.030f, 0.028f, 0.024f, 0.022f, 0.018f, 0.016f, 0.012f], 6)
                .Moved(At(0.02f, 0.01f, 0.044f)),
        ], Id, face);
    }

    private static void AttachKhathunSplitMonolith(UnitBuild u, Matrix4x4 face, bool elite, bool king)
    {
        float w = king ? 1.14f : elite ? 1.07f : 1f;
        float h = king ? 1.12f : elite ? 1.07f : 1.03f;
        float gap = king ? 0.22f : elite ? 0.20f : 0.18f;

        // Twin massive sculpted dark-obsidian Gothic cathedral monolith halves split apart down the center!
        Vector2[] halfBody =
        [
            V(gap * 0.72f, 0.48f), V(0.42f * w, 0.64f), V(0.68f * w, 1.18f),
            V(0.76f * w, 1.80f), V(0.58f * w, 2.34f * h), V(0.30f * w, 2.66f * h),
            V(gap * 0.90f, 2.24f * h), V(gap * 1.48f, 1.76f), V(gap * 1.56f, 1.24f), V(gap * 0.88f, 0.80f),
        ];
        Vector2[] buttress =
        [
            V(0.32f * w, 0.76f), V(0.58f * w, 1.20f), V(0.64f * w, 1.78f),
            V(0.46f * w, 2.26f * h), V(0.32f * w, 2.10f * h), V(0.44f * w, 1.64f), V(0.40f * w, 1.14f),
        ];
        Vector3[] innerRib = new Curve(
            new(gap * 0.82f, 0.66f, 0.20f), new(gap * 1.64f, 1.22f, 0.22f),
            new(gap * 1.56f, 1.78f, 0.22f), new(0.28f * w, 2.58f * h, 0.16f)).Path(9);
        Vector3[] outerRib = new Curve(
            new(0.42f * w, 0.68f, 0.16f), new(0.70f * w, 1.22f, 0.16f),
            new(0.76f * w, 1.80f, 0.14f), new(0.56f * w, 2.40f * h, 0.10f)).Path(8);

        Symmetry.Pair(u, "shaft", [
            Slab(MaterialSlot.Stone, 0.42f * w, 0.026f, halfBody),
            Slab(MaterialSlot.Armor, 0.46f * w, 0.016f, buttress),
            Slab(MaterialSlot.Plate, 0.48f * w, 0.010f,
                V(0.42f * w, 1.22f), V(0.56f * w, 1.30f), V(0.58f * w, 1.76f), V(0.46f * w, 2.04f * h), V(0.40f * w, 1.68f)),
            Tube(MaterialSlot.Bone, innerRib, [0.044f, 0.056f, 0.064f, 0.068f, 0.068f, 0.064f, 0.058f, 0.048f, 0.032f], 7),
            Tube(MaterialSlot.Bone, outerRib, [0.036f, 0.046f, 0.052f, 0.056f, 0.052f, 0.044f, 0.034f, 0.022f], 7),
            // Tall soaring Gothic cathedral spire pinnacles crowning each monolith half!
            Spike(MaterialSlot.Stone, 0.13f * w, (king ? 0.68f : elite ? 0.58f : 0.48f), 6)
                .Moved(Rot(0f, 0f, -5f) * At(0.32f * w, 2.46f * h, 0.02f)),
            Spike(MaterialSlot.Bone, 0.056f * w, (king ? 0.62f : elite ? 0.52f : 0.42f), 5)
                .Moved(Rot(0f, 0f, -5f) * At(0.32f * w, 2.50f * h, 0.12f)),
        ], Id, face);

        // Carved lower keystone spire hovering just above the void basin, binding the split monolith halves.
        Vector2[] keel = [V(0f, 0.30f), V(0.26f * w, 0.62f), V(0.18f * w, 0.84f), V(0f, 0.72f), V(-0.18f * w, 0.84f), V(-0.26f * w, 0.62f)];
        u.Rigid("shaft", Slab(MaterialSlot.Stone, 0.32f * w, 0.020f, keel), face);
        u.Rigid("shaft", Slab(MaterialSlot.Bone, 0.36f * w, 0.010f,
            V(0f, 0.34f), V(0.08f * w, 0.62f), V(0f, 0.72f), V(-0.08f * w, 0.62f)), At(0f, 0f, 0.02f) * face);
    }

    private static void AttachKhathunRiftEyeAndFissure(UnitBuild u, Matrix4x4 face, bool elite, bool king)
    {
        float g = king ? 1.14f : elite ? 1.07f : 1f;
        Matrix4x4 rift = At(0f, 1.50f, 0.06f) * face;

        // Deep burning vertical dimensional rift-chasm splitting the cathedral monolith from keel to spire!
        Vector2[] voidChasm =
        [
            V(0f, 1.08f * g), V(0.16f * g, 0.62f * g), V(0.30f * g, 0.02f),
            V(0.19f * g, -0.56f * g), V(0f, -0.94f * g),
            V(-0.19f * g, -0.56f * g), V(-0.30f * g, 0.02f), V(-0.16f * g, 0.62f * g),
        ];
        Vector2[] magRift =
        [
            V(0f, 0.98f * g), V(0.11f * g, 0.52f * g), V(0.24f * g, 0.02f),
            V(0.13f * g, -0.50f * g), V(0f, -0.84f * g),
            V(-0.13f * g, -0.50f * g), V(-0.24f * g, 0.02f), V(-0.11f * g, 0.52f * g),
        ];
        Vector2[] cyanCore =
        [
            V(0f, 0.80f * g), V(0.065f * g, 0.38f * g), V(0.14f * g, 0.02f),
            V(0.075f * g, -0.36f * g), V(0f, -0.68f * g),
            V(-0.075f * g, -0.36f * g), V(-0.14f * g, 0.02f), V(-0.065f * g, 0.38f * g),
        ];
        u.Rigid("shaft", Slab(MaterialSlot.Abyss, 0.34f * g, 0.016f, voidChasm), rift);
        u.Rigid("shaft", Slab(MaterialSlot.Crystal, 0.18f * g, 0.012f, voidChasm.Select(p => p * 0.88f).ToArray()),
            At(0f, 0f, 0.09f * g) * rift);
        u.Rigid("shaft", Slab(MaterialSlot.Lava, 0.14f * g, 0.010f, magRift), At(0f, 0f, 0.15f * g) * rift);
        u.Rigid("shaft", Slab(MaterialSlot.Energy, 0.10f * g, 0.008f, cyanCore), At(0f, 0f, 0.20f * g) * rift);

        // Ominous cyclopean eldritch void-eye framed in a heavy sculpted dark-obsidian & bone brow socket!
        Matrix4x4 eye = At(0f, 0.04f, 0.24f * g) * rift;
        u.Rigid("shaft", Slab(MaterialSlot.Stone, 0.16f * g, 0.012f, KhathunAlmond(0.35f * g, 0.24f * g)),
            At(0f, 0f, -0.02f) * eye);
        u.Rigid("shaft", Slab(MaterialSlot.Abyss, 0.14f * g, 0.010f, KhathunAlmond(0.30f * g, 0.20f * g)), eye);
        u.Rigid("shaft", Slab(MaterialSlot.Bone, 0.08f * g, 0.008f, KhathunAlmond(0.24f * g, 0.15f * g)),
            At(0f, 0f, 0.062f * g) * eye);
        u.Rigid("shaft", Slab(MaterialSlot.Lava, 0.06f * g, 0.006f, KhathunDisc(0.142f * g, 14)),
            At(0f, 0f, 0.102f * g) * eye);
        u.Rigid("shaft", Slab(MaterialSlot.Energy, 0.05f * g, 0.005f, KhathunDisc(0.088f * g, 12)),
            At(0f, 0f, 0.130f * g) * eye);
        Vector2[] slit = [V(0f, 0.165f * g), V(0.044f * g, 0f), V(0f, -0.165f * g), V(-0.044f * g, 0f)];
        u.Rigid("shaft", Slab(MaterialSlot.Abyss, 0.06f * g, 0.004f, slit), At(0f, 0f, 0.156f * g) * eye);

        Vector3[] upperLid = new Curve(
            new(-0.33f * g, 0f, 0.06f), new(-0.14f * g, 0.22f * g, 0.12f),
            new(0.14f * g, 0.22f * g, 0.12f), new(0.33f * g, 0f, 0.06f)).Path(7);
        Vector3[] lowerLid = new Curve(
            new(-0.32f * g, 0f, 0.06f), new(-0.14f * g, -0.20f * g, 0.11f),
            new(0.14f * g, -0.20f * g, 0.11f), new(0.32f * g, 0f, 0.06f)).Path(7);
        u.Rigid("shaft", Tube(MaterialSlot.Bone, upperLid, [0.022f, 0.036f, 0.042f, 0.046f, 0.042f, 0.036f, 0.022f], 6), eye);
        u.Rigid("shaft", Tube(MaterialSlot.Plate, lowerLid, [0.018f, 0.030f, 0.034f, 0.036f, 0.034f, 0.030f, 0.018f], 6), eye);
        u.Rigid("shaft", Spike(MaterialSlot.Bone, 0.036f * g, 0.18f * g, 5), At(0f, 0.20f * g, 0.11f) * eye);
        u.Rigid("shaft", Spike(MaterialSlot.Bone, 0.032f * g, 0.16f * g, 5).Moved(Rot(180f)),
            At(0f, -0.19f * g, 0.11f) * eye);
    }

    private static void AttachKhathunCathedralWings(UnitBuild u, Matrix4x4 face, bool elite, bool king)
    {
        float s = king ? 1.18f : elite ? 1.10f : 1.02f;
        // True curved Gothic cathedral flying-buttress rib-wings sweeping organically upward & outward!
        AttachKhathunCurvedRibWing(u, face, y0: 1.72f, reach: 1.54f * s, lift: 0.96f * s, zBack: -0.24f, MaterialSlot.Lava, elite);
        if (elite)
        {
            AttachKhathunCurvedRibWing(u, face, y0: 1.24f, reach: 1.40f * s, lift: -0.32f * s, zBack: -0.20f, MaterialSlot.Crystal, true);
        }
        if (king)
        {
            AttachKhathunCurvedRibWing(u, face, y0: 2.04f, reach: 1.36f * s, lift: 1.16f * s, zBack: -0.30f, MaterialSlot.Energy, true);
        }
    }

    private static void AttachKhathunCurvedRibWing(
        UnitBuild u, Matrix4x4 face, float y0, float reach, float lift, float zBack, MaterialSlot vein, bool boneTrim)
    {
        // Sculpted curving Gothic wing silhouette with arched upper profile and scalloped trailing spires!
        Vector2[] wingMass =
        [
            V(0.42f, 0.16f),
            V(0.60f * reach, (0.58f * lift) + 0.34f),
            V(0.84f * reach, (0.94f * lift) + 0.26f),
            V(reach, lift + 0.08f),
            V(0.86f * reach, (0.62f * lift) - 0.10f),
            V(0.94f * reach, (0.34f * lift) - 0.24f),
            V(0.72f * reach, (0.16f * lift) - 0.22f),
            V(0.78f * reach, (0.00f * lift) - 0.38f),
            V(0.54f * reach, -0.28f),
            V(0.40f, -0.24f),
        ];
        Vector2[] innerPanel =
        [
            V(0.48f, 0.06f),
            V(0.64f * reach, (0.50f * lift) + 0.22f),
            V(0.86f * reach, (0.76f * lift) + 0.08f),
            V(0.68f * reach, (0.18f * lift) - 0.16f),
        ];
        Vector3[] upperArch = new Curve(
            new(0.44f, 0.14f, 0.06f), new(0.60f * reach, (0.58f * lift) + 0.34f, 0.05f),
            new(0.84f * reach, (0.94f * lift) + 0.26f, 0.03f), new(reach * 1.03f, lift + 0.08f, 0f)).Path(9);
        Vector3[] midArch = new Curve(
            new(0.44f, -0.02f, 0.06f), new(0.62f * reach, (0.28f * lift) + 0.06f, 0.04f),
            new(0.80f * reach, (0.38f * lift) - 0.08f, 0.02f), new(0.94f * reach, (0.34f * lift) - 0.24f, 0f)).Path(7);

        Matrix4x4 mount = At(0f, y0, zBack);
        Symmetry.Pair(u, "shaft", [
            Slab(MaterialSlot.Stone, 0.11f, 0.014f, wingMass).Moved(mount),
            Slab(MaterialSlot.Armor, 0.125f, 0.010f, innerPanel).Moved(mount),
            Tube(boneTrim ? MaterialSlot.Bone : MaterialSlot.Plate, upperArch,
                [0.074f, 0.070f, 0.064f, 0.058f, 0.052f, 0.046f, 0.040f, 0.032f, 0.020f], 7).Moved(mount),
            Tube(MaterialSlot.Plate, midArch, [0.046f, 0.044f, 0.040f, 0.036f, 0.032f, 0.026f, 0.018f], 6).Moved(mount),
            Tube(vein, upperArch, [0.028f, 0.026f, 0.024f, 0.022f, 0.020f, 0.018f, 0.016f, 0.014f, 0.010f], 5)
                .Moved(At(0f, -0.048f, 0.04f) * mount),
        ], Id, face);
    }

    private static void AttachKhathunRuneTablets(UnitBuild u, Matrix4x4 face, bool elite, bool king)
    {
        float g = king ? 1.12f : elite ? 1.06f : 1f;
        // Tall sculpted floating obsidian rune-obelisk tablets tethered by curving void-tendrils (zero stubby pegs!).
        AttachRuneTabletPair(u, face, new(1.16f * g, 0.92f, 0.24f), new(0.62f * g, 0.72f, 0.10f),
            0.38f * g, -8f, MaterialSlot.Energy);
        if (elite)
        {
            AttachRuneTabletPair(u, face, new(1.26f * g, 1.72f, 0.16f), new(0.70f * g, 1.46f, 0.04f),
                0.42f * g, 8f, MaterialSlot.Lava);
        }
        if (king)
        {
            AttachRuneTabletPair(u, face, new(0.96f * g, 2.56f, 0.10f), new(0.54f * g, 2.22f, 0f),
                0.34f * g, -14f, MaterialSlot.Crystal);
        }
    }

    private static void AttachRuneTabletPair(
        UnitBuild u, Matrix4x4 face, Vector3 pos, Vector3 anchor, float h, float roll, MaterialSlot rune)
    {
        float w = h * 0.38f;
        Vector2[] slab = [V(0f, h), V(w, h * 0.60f), V(w * 0.84f, -h * 0.54f), V(0f, -h * 0.96f), V(-w * 0.84f, -h * 0.54f), V(-w, h * 0.60f)];
        Vector2[] glyph = [V(0f, h * 0.58f), V(w * 0.34f, 0.04f), V(0f, -h * 0.52f), V(-w * 0.34f, 0.04f)];
        Matrix4x4 m = Rot(6f, 18f, roll) * At(pos);
        Vector3[] tether = new Curve(
            anchor, anchor + new Vector3(0.22f, -0.14f, 0.08f),
            pos + new Vector3(-0.18f, -0.22f, 0.04f), pos + new Vector3(0f, -h * 0.42f, -0.02f)).Path(7);
        Symmetry.Pair(u, "shaft", [
            Tube(MaterialSlot.Hide, tether, [0.056f, 0.050f, 0.046f, 0.042f, 0.038f, 0.034f, 0.028f], 7),
            Slab(MaterialSlot.Stone, 0.16f, 0.016f, slab).Moved(m),
            Slab(MaterialSlot.Bone, 0.18f, 0.008f, slab.Select(p => p * 0.82f).ToArray()).Moved(At(0f, 0f, 0.01f) * m),
            Slab(MaterialSlot.Abyss, 0.19f, 0.006f, slab.Select(p => p * 0.66f).ToArray()).Moved(At(0f, 0f, 0.02f) * m),
            Slab(rune, 0.21f, 0.005f, glyph).Moved(At(0f, 0f, 0.036f) * m),
        ], Id, face);
    }

    private static void AttachKhathunSovereignCrown(UnitBuild u, Matrix4x4 face)
    {
        // Champion: monumental Gothic obsidian-and-bone cathedral arch crown framing a blazing vertical reality-tear!
        Matrix4x4 crown = At(0f, 2.54f, -0.08f) * face;
        Vector3[] arch = new Curve(
            new(0.76f, -0.22f, 0f), new(0.86f, 0.24f, 0f),
            new(0.46f, 0.66f, 0.02f), new(0.08f, 0.80f, 0.04f)).Path(8);
        Symmetry.Pair(u, "crown", [
            Tube(MaterialSlot.Stone, arch, [0.108f, 0.100f, 0.094f, 0.086f, 0.076f, 0.066f, 0.054f, 0.038f], 8),
            Tube(MaterialSlot.Bone, arch, [0.054f, 0.050f, 0.046f, 0.042f, 0.038f, 0.032f, 0.026f, 0.018f], 7)
                .Moved(At(0f, 0.02f, 0.06f)),
            Spike(MaterialSlot.Bone, 0.056f, 0.36f, 5).Moved(Rot(0f, 0f, -34f) * At(0.68f, 0.36f, 0.02f)),
        ], Id, crown);

        // Blazing dimensional spire tearing straight upward from the split monolith's apex!
        Vector2[] flareOut = [V(0f, 0.96f), V(0.24f, 0.34f), V(0.38f, -0.06f), V(0.18f, -0.34f), V(0f, -0.44f), V(-0.18f, -0.34f), V(-0.38f, -0.06f), V(-0.24f, 0.34f)];
        Vector2[] flareIn = flareOut.Select(p => p * 0.58f).ToArray();
        u.Rigid("crown", Slab(MaterialSlot.Lava, 0.08f, 0.010f, flareOut), At(0f, 0.14f, 0.02f) * crown);
        u.Rigid("crown", Slab(MaterialSlot.Energy, 0.10f, 0.008f, flareIn), At(0f, 0.14f, 0.05f) * crown);
    }

    private static Vector2[] KhathunAlmond(float rx, float ry) =>
    [
        V(-rx, 0f), V(-rx * 0.58f, ry * 0.78f), V(0f, ry), V(rx * 0.58f, ry * 0.78f),
        V(rx, 0f), V(rx * 0.58f, -ry * 0.78f), V(0f, -ry), V(-rx * 0.58f, -ry * 0.78f),
    ];

    private static Vector2[] KhathunDisc(float radius, int sides)
    {
        var pts = new Vector2[sides];
        for (int k = 0; k < sides; k++)
        {
            float a = MathF.Tau * k / sides;
            pts[k] = new Vector2(MathF.Cos(a) * radius, MathF.Sin(a) * radius);
        }
        return pts;
    }
}
