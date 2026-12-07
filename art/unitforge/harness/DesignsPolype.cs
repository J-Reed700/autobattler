using System.Numerics;
using AstralBreach.Art.Units.Profile;
using PixelForge.Palette;
using PixelForge.Sdf;
using PixelForge.Shading;
using static Kit;

/// <summary>
/// Nanite Wisp (<c>nanite_wisp</c>): an intricate, luminous floating bio-nanite construct hovering clear of the ground
/// on <see cref="FloatRig"/>. A sculpted dark-teal and pearl-metallic armored calyx cages a blazing faceted
/// emerald-cyan bioluminescent energy core, framed by articulated symmetrical nanite wing-petals, an angled brass
/// containment gyro-ring, and S-curved luminous trailing tendrils. Escalates across Standard, Elite, and Champion with
/// multi-tiered lotus wing-fronds, orbiting nanite satellite shards, a towering crystal spire finial, and a radiant
/// dual-ring halo studded with floating energy nodes.
/// </summary>
public static partial class Designs
{
    private static UnitBuild LuminescentPolype(Tier tier)
    {
        bool elite = tier >= Tier.Elite, champion = tier == Tier.Champion;
        const float hover = 0.86f;
        float top = champion ? 1.88f : elite ? 1.66f : 1.50f;
        float crown = champion ? 2.26f : elite ? 1.94f : 1.72f;
        var emerald = new RampStyle(2, 0.20f, 0.06f, 6f, 1.20f);
        var cyan = new RampStyle(2, 0.14f, 0.06f, 4f, 1.15f);
        var u = new UnitBuild(new FloatRig(hover, top, crown), UnitFaction.Ossuary)
            .Standing(ProceduralRig.Idle, 0f)
            .Style(MaterialSlot.Abyss, SurfaceStyle.Matte(Rgb.FromHex("#071014")))
            .Style(MaterialSlot.Hide, TwoTone.Of("#1d323b", 0.10f, 0.05f))
            .Style(MaterialSlot.Armor, TwoTone.Of("#346570", 0.11f, 0.06f))
            .Style(MaterialSlot.Plate, TwoTone.Of("#9fdad8", 0.10f, 0.05f))
            .Style(MaterialSlot.Trim, TwoTone.Of("#d6bc5c", 0.10f, 0.05f))
            .Style(MaterialSlot.Crystal, new SurfaceStyle(
                PaletteRamp.Create(Rgb.FromHex("#24e478"), emerald), 0f, 1f, true))
            .Style(MaterialSlot.Energy, new SurfaceStyle(
                PaletteRamp.Create(Rgb.FromHex("#7affdc"), cyan), 0f, 1f, true))
            .Glow(Rgb.FromHex("#42f5a8"))
            .Backdropped(Rgb.FromHex("#071b18"))
            .Scaled(1.04f * tier.Size());

        Matrix4x4 core = ViewerFrame.On(u, "body", new Vector3(0f, 1.20f, 0f));
        AttachWispCore(u, core, elite, champion);
        AttachNanitePetals(u, core, elite, champion);
        AttachWispTendrils(u, core, elite, champion);
        AttachWispHaloAndCrown(u, core, elite, champion);
        return u;
    }

    private static void AttachWispCore(UnitBuild u, Matrix4x4 core, bool elite, bool champion)
    {
        float s = champion ? 1.16f : elite ? 1.08f : 1f;
        u.Rigid("body", Ball(MaterialSlot.Abyss, 0.21f * s, 0.25f * s, 0.16f * s, 14, 8),
            At(0f, 0f, -0.02f) * core);
        u.Rigid("body", Faceted.Solid(MaterialSlot.Crystal, 6, 90f,
            V(0f, -0.22f * s), V(0.17f * s, -0.02f), V(0.15f * s, 0.12f * s), V(0f, 0.26f * s)),
            At(0f, 0f, 0.03f) * core);
        u.Rigid("body", Ball(MaterialSlot.Energy, 0.11f * s, 0.14f * s, 0.11f * s, 12, 7),
            At(0f, 0.02f, 0.09f * s) * core);

        Vector2[] upperHood =
        [
            V(-0.26f * s, 0.08f * s), V(-0.20f * s, 0.26f * s), V(0f, 0.39f * s),
            V(0.20f * s, 0.26f * s), V(0.26f * s, 0.08f * s), V(0.14f * s, 0.16f * s),
            V(0f, 0.22f * s), V(-0.14f * s, 0.16f * s),
        ];
        u.Rigid("body", Slab(MaterialSlot.Armor, 0.16f * s, 0.020f, upperHood), At(0f, 0.02f, 0.01f) * core);
        Vector2[] hoodTrim =
        [
            V(-0.16f * s, 0.22f * s), V(0f, 0.42f * s), V(0.16f * s, 0.22f * s),
            V(0.08f * s, 0.24f * s), V(0f, 0.34f * s), V(-0.08f * s, 0.24f * s),
        ];
        u.Rigid("body", Slab(MaterialSlot.Plate, 0.18f * s, 0.012f, hoodTrim), At(0f, 0.02f, 0.02f) * core);

        u.Rigid("body", Faceted.Solid(MaterialSlot.Hide, 8, 90f,
            V(0f, -0.34f * s), V(0.14f * s, -0.30f * s), V(0.23f * s, -0.14f * s), V(0f, -0.14f * s)), core);
        u.Rigid("body", Torus.Of(MaterialSlot.Trim, 0.23f * s, 0.028f, 20, 7).Moved(Rot(14f)),
            At(0f, -0.14f * s, 0.02f) * core);

        Vector3[] rib = [new(0.15f * s, -0.18f * s, 0.06f), new(0.24f * s, 0.02f, 0.08f), new(0.14f * s, 0.22f * s, 0.05f)];
        Symmetry.Pair(u, "body", Tube(MaterialSlot.Trim, rib, [0.026f, 0.030f, 0.024f], 7), Id, core);
    }

    private static void AttachNanitePetals(UnitBuild u, Matrix4x4 core, bool elite, bool champion)
    {
        float s = champion ? 1.24f : elite ? 1.12f : 1f;
        Vector2[] primary = [V(0.20f, -0.06f), V(0.46f * s, -0.10f), V(0.60f * s, 0.14f * s), V(0.48f * s, 0.34f * s), V(0.32f * s, 0.18f * s), V(0.20f, 0.10f)];
        Vector2[] primaryEdge = [V(0.36f * s, -0.06f), V(0.62f * s, 0.14f * s), V(0.50f * s, 0.38f * s), V(0.42f * s, 0.24f * s), V(0.48f * s, 0.12f * s)];
        Symmetry.Pair(u, "body", [
            Slab(MaterialSlot.Armor, 0.056f, 0.012f, primary),
            Slab(MaterialSlot.Plate, 0.064f, 0.008f, primaryEdge).Moved(At(0f, 0f, 0.012f)),
            Ball(MaterialSlot.Energy, 0.046f * s, 8).Moved(At(0.49f * s, 0.35f * s, 0.02f)),
        ], Id, core);

        Vector2[] lowerFin =
        [
            V(0.18f, -0.22f), V(0.44f * s, -0.34f * s), V(0.48f * s, -0.18f * s), V(0.22f, -0.12f),
        ];
        Symmetry.Pair(u, "body", [
            Slab(MaterialSlot.Hide, 0.048f, 0.010f, lowerFin),
            Ball(MaterialSlot.Crystal, 0.038f * s, 7).Moved(At(0.45f * s, -0.28f * s, 0.02f)),
        ], Id, core);

        if (!elite) return;
        Vector2[] upperPetal =
        [
            V(0.16f, 0.20f), V(0.44f * s, 0.32f * s), V(0.54f * s, 0.62f * s),
            V(0.30f * s, 0.50f * s), V(0.16f, 0.34f),
        ];
        Symmetry.Pair(u, "body", [
            Slab(MaterialSlot.Plate, 0.052f, 0.010f, upperPetal).Moved(At(0f, 0f, -0.02f)),
            Slab(MaterialSlot.Crystal, 0.046f, 0.008f,
                V(0.24f, 0.28f), V(0.48f * s, 0.54f * s), V(0.32f * s, 0.44f * s)).Moved(At(0f, 0f, 0.014f)),
            Ball(MaterialSlot.Energy, 0.044f, 8).Moved(At(0.52f * s, 0.61f * s, 0.01f)),
        ], Id, core);
    }

    private static void AttachWispTendrils(UnitBuild u, Matrix4x4 core, bool elite, bool champion)
    {
        float reach = champion ? 1.14f : elite ? 1.06f : 1f;
        Vector3[] inner = new Curve(
            new(0.09f, -0.28f, 0.02f),
            new(0.16f * reach, -0.50f * reach, 0.04f),
            new(0.08f * reach, -0.68f * reach, 0.02f),
            new(0.16f * reach, -0.82f * reach, 0.01f)).Path(8);
        Symmetry.Pair(u, "body", [
            Tube(MaterialSlot.Crystal, inner, [0.042f, 0.038f, 0.036f, 0.032f, 0.028f, 0.026f, 0.024f, 0.020f], 7),
            Ball(MaterialSlot.Energy, 0.038f, 7).Moved(At(inner[4])),
            Ball(MaterialSlot.Energy, 0.034f, 7).Moved(At(inner[^1])),
        ], Id, core);

        Vector3[] outer = new Curve(
            new(0.17f, -0.24f, 0f),
            new(0.34f * reach, -0.44f * reach, 0.02f),
            new(0.44f * reach, -0.62f * reach, 0f),
            new(0.38f * reach, -0.78f * reach, -0.02f)).Path(8);
        Symmetry.Pair(u, "body", [
            Tube(MaterialSlot.Armor, outer, [0.048f, 0.044f, 0.040f, 0.036f, 0.032f, 0.028f, 0.024f, 0.020f], 7),
            Ball(MaterialSlot.Plate, 0.040f, 7).Moved(At(outer[3])),
            Ball(MaterialSlot.Energy, 0.036f, 7).Moved(At(outer[^1])),
        ], Id, core);

        if (!elite) return;
        Vector3[] center = [new(0f, -0.32f, 0.03f), new(0f, -0.58f * reach, 0.04f), new(0f, -0.86f * reach, 0.02f)];
        u.Rigid("body", Tube(MaterialSlot.Energy, center, [0.036f, 0.030f, 0.022f], 7), core);
        u.Rigid("body", Ball(MaterialSlot.Energy, champion ? 0.050f : 0.042f, 8), At(center[^1]) * core);
    }

    private static void AttachWispHaloAndCrown(UnitBuild u, Matrix4x4 core, bool elite, bool champion)
    {
        float spireH = champion ? 0.52f : elite ? 0.36f : 0.24f;
        u.Rigid("crown", Faceted.Solid(MaterialSlot.Trim, 6, 90f,
            V(0f, 0.34f), V(0.085f, 0.38f), V(0.055f, 0.44f), V(0f, 0.44f)), core);
        u.Rigid("crown", Faceted.Solid(MaterialSlot.Energy, 4, 90f,
            V(0f, 0.40f), V(0.072f, 0.44f + (spireH * 0.36f)), V(0f, 0.42f + spireH)), core);

        if (!elite)
        {
            u.Rigid("body", Torus.Of(MaterialSlot.Trim, 0.38f, 0.028f, 24, 7).Moved(Rot(68f, 0f, 18f)),
                At(0f, 0.04f, -0.02f) * core);
            return;
        }

        Matrix4x4 halo = At(0f, 0.08f, -0.10f) * core;
        float r = champion ? 0.62f : 0.48f;
        u.Rigid("crown", Torus.Of(MaterialSlot.Trim, r, 0.032f, 28, 7).Moved(Rot(90f)), halo);
        u.Rigid("crown", Torus.Of(MaterialSlot.Crystal, r * 0.86f, 0.028f, 24, 6).Moved(Rot(90f)), halo);
        if (!champion) return;

        u.Rigid("crown", Torus.Of(MaterialSlot.Energy, r + 0.11f, 0.032f, 32, 7).Moved(Rot(90f)), halo);
        for (int k = 0; k < 6; k++)
        {
            float deg = -75f + (k * 30f), rad = deg * MathF.PI / 180f;
            Vector3 p = new(MathF.Sin(rad) * (r + 0.13f), MathF.Cos(rad) * (r + 0.13f), 0.02f);
            Vector2[] shard = [V(0f, 0.12f), V(0.054f, 0f), V(0f, -0.09f), V(-0.054f, 0f)];
            u.Rigid("crown", Slab(k % 2 == 0 ? MaterialSlot.Energy : MaterialSlot.Plate, 0.034f, 0.008f, shard),
                Rot(0f, 0f, -deg) * At(p) * halo);
        }
    }
}
