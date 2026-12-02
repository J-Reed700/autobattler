using System.Numerics;
using AstralBreach.Art.Units.Profile;
using PixelForge.Palette;
using PixelForge.Sdf;
using PixelForge.Shading;
using static Kit;

/// <summary>
/// Blight Hive Totem (<c>enemy_blight_hive_totem</c>): a symmetrical Blight/Swarm ribbed bone-and-chitin spawning
/// spire on <see cref="StructureRig"/>. A dark chitin-and-stone sump mound anchored by splayed bone claw-roots
/// raises a central dark-plum chitinous spawning core studded with wide glowing toxic-green venom vents, cradled
/// inside three symmetrical tiers of curved bleached-bone rib arches and flanked by angled venom exhaust pods.
/// Elite clads the mound in overlapping weathered shell skirts, adds heavy armored chitin outer shoulder ribs, and
/// swells the venom pods; Champion unfurls a towering symmetrical four-horned blight-queen spire crown cradling a
/// blazing toxic-green brood-nexus orb.
/// </summary>
public static partial class Designs
{
    private static UnitBuild BlightHiveTotem(Tier tier)
    {
        bool elite = tier >= Tier.Elite, champion = tier == Tier.Champion;
        float top = champion ? 2.42f : 1.88f;
        var toxic = new RampStyle(Steps: 3, ShadowDrop: 0.06f, HighlightLift: 0.06f,
            HueShiftDegrees: 4f, ChromaScale: 1.25f);
        var u = new UnitBuild(new StructureRig(0.32f, 1.48f, top, 0.52f), UnitFaction.Ossuary)
            .Standing(ProceduralRig.Idle, 0f)
            .Style(MaterialSlot.Stone, TwoTone.Of("#4d4648", 0.10f, 0.04f))
            .Style(MaterialSlot.Armor, TwoTone.Of("#7f7268", 0.09f, 0.04f))
            .Style(MaterialSlot.Plate, TwoTone.Of("#cfc2a2", 0.10f, 0.04f))
            .Style(MaterialSlot.Bone, TwoTone.Of("#e4dac0", 0.10f, 0.04f))
            .Style(MaterialSlot.Cloth, TwoTone.Of("#422a4a", 0.09f, 0.04f))
            .Style(MaterialSlot.Trim, TwoTone.Of("#8c587e", 0.09f, 0.04f))
            .Style(MaterialSlot.Abyss, SurfaceStyle.Matte(Rgb.FromHex("#120c18")))
            .Glow(Rgb.FromHex("#8eff42"))
            .Style(MaterialSlot.Energy, new SurfaceStyle(
                PaletteRamp.Create(Rgb.FromHex("#8eff42"), toxic), 0f, 1f, true))
            .Backdropped(Rgb.FromHex("#0e2226"))
            .Scaled(1.12f * tier.Size());

        Matrix4x4 view = ViewerFrame.On(u, "base", Vector3.Zero);
        AttachBlightMound(u, view, elite);
        AttachBlightCore(u, view, elite, champion);
        AttachRibCage(u, view, elite);
        AttachHiveCrown(u, view, elite, champion);
        return u;
    }

    private static void AttachBlightMound(UnitBuild u, Matrix4x4 view, bool elite)
    {
        float r0 = elite ? 0.56f : 0.48f;
        u.Rigid("base", Shape.Lathe(MaterialSlot.Stone,
            [V(0f, 0f), V(r0, 0f), V(r0 * 0.86f, 0.14f), V(0.28f, 0.28f), V(0f, 0.32f)],
            16, smoothProfile: true), view);
        u.Rigid("base", Torus.Of(MaterialSlot.Energy, r0 * 0.72f, 0.032f, 18, 7), At(0f, 0.11f, 0f) * view);

        float claw = elite ? 1.16f : 1f;
        Shape root = Tube(MaterialSlot.Bone,
            [new(0.12f, 0.34f, 0.08f), new(0.32f * claw, 0.18f, 0.18f * claw),
                new(0.44f * claw, 0.04f, 0.24f * claw)],
            [0.068f, 0.056f, 0.038f], 8);
        Shape sideRoot = Tube(MaterialSlot.Bone,
            [new(0.14f, 0.32f, -0.04f), new(0.38f * claw, 0.15f, -0.06f),
                new(0.50f * claw, 0.04f, -0.08f)],
            [0.064f, 0.052f, 0.036f], 8);
        Symmetry.Pair(u, "base", [root, sideRoot], Id, view);

        if (!elite) return;
        Shape skirt = Slab(MaterialSlot.Armor, 0.18f, 0.018f,
            V(0.22f, 0.14f), V(0.50f, 0.14f), V(0.46f, 0.30f), V(0.24f, 0.38f));
        Symmetry.Pair(u, "base", skirt, Rot(0f, -14f, 0f) * At(0f, 0f, -0.06f), view);
    }

    private static void AttachBlightCore(UnitBuild u, Matrix4x4 view, bool elite, bool champion)
    {
        float scale = elite ? 1.14f : 1f;
        float topY = champion ? 1.62f : 1.52f;
        Vector2[] core =
        [
            V(0f, 0.26f), V(0.24f * scale, 0.28f), V(0.20f * scale, 0.62f),
            V(0.23f * scale, 0.88f), V(0.17f * scale, 1.18f), V(0.18f * scale, 1.38f),
            V(0.12f * scale, topY), V(0f, topY + 0.04f),
        ];
        u.Rigid("shaft", Shape.Lathe(MaterialSlot.Cloth, core, 14, smoothProfile: true), view);

        // Organic glowing green venom bio-vents recessed inside dark chitin collars along the spire.
        foreach (var (y, rx, ry) in new[] { (0.62f, 0.088f, 0.072f), (1.02f, 0.078f, 0.066f) })
        {
            Matrix4x4 ventAt = At(0f, y, 0.20f * scale) * view;
            u.Rigid("shaft", Torus.Of(MaterialSlot.Trim, rx * 1.15f, 0.028f, 14, 6).Moved(Rot(90f)),
                At(0f, 0f, -0.015f) * ventAt);
            u.Rigid("shaft", Ball(MaterialSlot.Energy, rx, ry, 0.065f, 10, 6), ventAt);
        }

        // Flanking upward-angled venom exhaust pods.
        float podX = elite ? 0.34f : 0.29f;
        Shape nozzle = Tube(MaterialSlot.Trim,
            [new(0.14f, 0.72f, 0f), new(podX, 0.84f, 0.04f), new(podX + 0.04f, 1.00f, 0.06f)],
            [0.068f, 0.076f, 0.088f], 9);
        Shape ventGlow = Ball(MaterialSlot.Energy, 0.078f, 0.062f, 0.078f, 10, 6)
            .Moved(At(podX + 0.045f, 1.03f, 0.065f));
        Symmetry.Pair(u, "shaft", [nozzle, ventGlow], Id, view);
    }

    private static void AttachRibCage(UnitBuild u, Matrix4x4 view, bool elite)
    {
        float g = elite ? 1.18f : 1f;
        (float Y0, float SpanX, float Y1, float R)[] ribs =
        [
            (0.46f, 0.44f * g, 0.76f, 0.050f * g),
            (0.80f, 0.48f * g, 1.12f, 0.048f * g),
            (1.14f, 0.38f * g, 1.42f, 0.044f * g),
        ];
        foreach (var (y0, spanX, y1, r) in ribs)
        {
            Vector3[] path =
            [
                new(0.10f, y0, -0.06f),
                new(spanX * 0.78f, float.Lerp(y0, y1, 0.35f), 0.02f),
                new(spanX, float.Lerp(y0, y1, 0.72f), 0.10f),
                new(spanX * 0.46f, y1 + 0.04f, 0.14f),
            ];
            Symmetry.Pair(u, "shaft", Tube(MaterialSlot.Bone, path, [r * 1.1f, r, r * 0.9f, r * 0.65f], 8),
                Id, view);
        }

        if (!elite) return;
        Shape armorFlank = Slab(MaterialSlot.Armor, 0.14f, 0.016f,
            V(0.22f, 0.60f), V(0.42f, 0.68f), V(0.45f, 1.16f), V(0.28f, 1.28f), V(0.20f, 1.08f));
        Symmetry.Pair(u, "shaft", armorFlank, At(0f, 0f, -0.07f), view);
    }

    private static void AttachHiveCrown(UnitBuild u, Matrix4x4 view, bool elite, bool champion)
    {
        float span = champion ? 0.42f : (elite ? 0.33f : 0.28f);
        float tipY = champion ? 2.18f : 1.84f;
        Shape horn = Tube(MaterialSlot.Bone,
            [new(0.10f, 1.44f, 0f), new(span, 1.62f, 0.02f), new(span * 0.72f, tipY, 0.04f)],
            [0.064f, 0.052f, 0.028f], 8);
        Symmetry.Pair(u, "crown", horn, Id, view);

        float orbR = champion ? 0.165f : (elite ? 0.125f : 0.105f);
        u.Rigid("crown", Ball(MaterialSlot.Energy, orbR, orbR * 1.15f, orbR, 12, 8),
            At(0f, champion ? 1.86f : 1.66f, 0.04f) * view);
        u.Rigid("crown", Torus.Of(MaterialSlot.Trim, orbR * 1.18f, 0.032f, 16, 7),
            At(0f, champion ? 1.68f : 1.54f, 0.02f) * view);

        if (!champion) return;
        Shape outerWing = Tube(MaterialSlot.Plate,
            [new(0.20f, 1.48f, -0.02f), new(0.56f, 1.76f, 0f), new(0.48f, 2.24f, 0.02f)],
            [0.058f, 0.048f, 0.026f], 8);
        Shape tipSac = Ball(MaterialSlot.Energy, 0.068f, 10).Moved(At(0.48f, 2.28f, 0.02f));
        Symmetry.Pair(u, "crown", [outerWing, tipSac], Id, view);
        u.Rigid("crown", Spike(MaterialSlot.Bone, 0.082f, 0.36f, 8), At(0f, 2.04f, -0.02f) * view);
    }
}
