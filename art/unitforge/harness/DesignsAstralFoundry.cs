using System.Numerics;
using AstralBreach.Art.Units.Profile;
using PixelForge.Palette;
using PixelForge.Sdf;
using PixelForge.Shading;
using static Kit;

/// <summary>
/// Astral Foundry (<c>forge_world_anvil</c>): a monumental Celestial Star-Forge Altar-Anvil on
/// <see cref="StructureRig"/>. A massive tiered obsidian-and-bronze dais inlaid with glowing lava rune channels
/// supports a bilaterally symmetrical sculpted bronze-and-iron World Anvil Altar with gold waist bands and broad
/// winged shoulder-tables scored by glowing molten magma fissures, cradling a blazing molten Star-Core orb inside
/// a gilded claw-cradle. Elite adds twin symmetrical gilded brazier-pillar pylons flanking the dais with armored
/// corner buttresses and brighter magma veins; Champion crowns the altar with a soaring gilded solar forge-arch
/// halo channeling solar starlight down into the core.
/// </summary>
public static partial class Designs
{
    private static UnitBuild AstralFoundry(Tier tier)
    {
        bool elite = tier >= Tier.Elite, champion = tier == Tier.Champion;
        float top = champion ? 2.28f : 1.78f;
        var starRamp = new RampStyle(Steps: 2, ShadowDrop: 0.04f, HighlightLift: 0.10f,
            HueShiftDegrees: 4f, ChromaScale: 1.2f);
        var lavaRamp = new RampStyle(Steps: 2, ShadowDrop: 0.03f, HighlightLift: 0f,
            HueShiftDegrees: 0f, ChromaScale: 1.0f);
        var u = new UnitBuild(new StructureRig(0.42f, 1.18f, top), UnitFaction.Forge)
            .Standing(ProceduralRig.Idle, 0f)
            .Style(MaterialSlot.Stone, TwoTone.Of("#362c2e", 0.09f, 0.05f))
            .Style(MaterialSlot.Plate, SurfaceStyle.Satin(Rgb.FromHex("#5e5856")))
            .Style(MaterialSlot.Armor, TwoTone.Of("#8a5a3c", 0.08f, 0.05f))
            .Style(MaterialSlot.Gunmetal, TwoTone.Of("#3e3a3a", 0.06f, 0.05f))
            .Style(MaterialSlot.Trim, SurfaceStyle.Metal(Rgb.FromHex("#f0b440")))
            .Style(MaterialSlot.Gold, SurfaceStyle.Metal(Rgb.FromHex("#e0b040")))
            .Style(MaterialSlot.Lava, new SurfaceStyle(
                PaletteRamp.Create(Rgb.FromHex("#ff6a18"), lavaRamp), 0f, 1f, true))
            .Glow(Rgb.FromHex("#ffaa38"))
            .Style(MaterialSlot.Energy, new SurfaceStyle(
                PaletteRamp.Create(Rgb.FromHex("#ffaa38"), starRamp), 0f, 1f, true))
            .Backdropped(Rgb.FromHex("#2a140c"))
            .Scaled(1.18f * tier.Size());

        Matrix4x4 frame = ViewerFrame.On(u, "base", Vector3.Zero);
        AttachStarForgeDais(u, frame, elite);
        AttachWorldAnvilAltar(u, frame, elite);
        AttachStarCoreCradle(u, frame);
        if (elite) AttachBrazierPylons(u, frame);
        if (champion) AttachSolarForgeHalo(u, frame);
        return u;
    }

    private static void AttachStarForgeDais(UnitBuild u, Matrix4x4 frame, bool elite)
    {
        u.Rigid("base", Box(MaterialSlot.Stone, 1.12f, 0.20f, 0.74f, 0.03f), At(0f, 0.10f, 0f) * frame);
        u.Rigid("base", Box(MaterialSlot.Trim, 1.14f, 0.045f, 0.76f, 0.01f), At(0f, 0.195f, 0f) * frame);
        u.Rigid("base", Box(MaterialSlot.Stone, 0.86f, 0.18f, 0.56f, 0.025f), At(0f, 0.30f, 0f) * frame);
        u.Rigid("base", Box(MaterialSlot.Trim, 0.89f, 0.05f, 0.59f, 0.01f), At(0f, 0.39f, 0f) * frame);

        u.Rigid("base", Box(MaterialSlot.Lava, 0.16f, 0.055f, 0.04f, 0.008f), At(0f, 0.295f, 0.285f) * frame);
        Symmetry.Pair(u, "base",
        [
            Box(MaterialSlot.Lava, 0.16f, 0.055f, 0.04f, 0.008f).Moved(At(0.24f, 0.10f, 0.375f)),
            Box(MaterialSlot.Lava, 0.055f, 0.11f, 0.04f, 0.008f).Moved(At(0.24f, 0.295f, 0.285f)),
        ], Id, frame);

        if (!elite) return;
        Symmetry.Pair(u, "base",
        [
            Box(MaterialSlot.Armor, 0.26f, 0.26f, 0.80f, 0.02f).Moved(At(0.54f, 0.13f, 0f)),
            Box(MaterialSlot.Trim, 0.22f, 0.08f, 0.82f, 0.012f).Moved(At(0.54f, 0.24f, 0f)),
            Box(MaterialSlot.Trim, 0.16f, 0.22f, 0.62f, 0.014f).Moved(At(0.42f, 0.31f, 0f)),
        ], Id, frame);
    }

    private static void AttachWorldAnvilAltar(UnitBuild u, Matrix4x4 frame, bool elite)
    {
        float fW = elite ? 0.16f : 0.10f;
        Symmetry.Pair(u, "shaft",
        [
            Slab(MaterialSlot.Plate, 0.36f, 0.025f,
                V(0f, 0.41f), V(0.36f, 0.41f), V(0.32f, 0.52f), V(0.20f, 0.62f),
                V(0.20f, 0.78f), V(0.58f, 0.96f), V(0.54f, 1.14f), V(0.16f, 1.14f), V(0f, 1.06f)),
            Slab(MaterialSlot.Armor, 0.40f, 0.02f,
                V(0.20f, 0.74f), V(0.60f, 0.94f), V(0.56f, 1.16f), V(0.42f, 1.16f),
                V(0.46f, 1.00f), V(0.16f, 0.84f)),
            Slab(MaterialSlot.Lava, 0.08f, 0.002f,
                V(0.15f, 0.90f), V(0.42f + (fW * 0.3f), 1.00f),
                V(0.40f + (fW * 0.3f), 1.08f), V(0.13f, 0.98f)).Moved(At(0f, 0f, 0.165f)),
            Box(MaterialSlot.Trim, 0.24f, 0.055f, 0.42f, 0.01f).Moved(At(0.14f, 0.45f, 0f)),
        ], Id, frame);

        u.Rigid("shaft", Box(MaterialSlot.Trim, 0.46f, 0.11f, 0.42f, 0.014f), At(0f, 0.70f, 0f) * frame);
        u.Rigid("shaft", Box(MaterialSlot.Armor, 0.14f, 0.58f, 0.40f, 0.016f), At(0f, 0.72f, 0.02f) * frame);
        u.Rigid("shaft", Box(MaterialSlot.Lava, 0.075f, 0.20f, 0.06f, 0.01f), At(0f, 0.88f, 0.21f) * frame);
    }

    private static void AttachStarCoreCradle(UnitBuild u, Matrix4x4 frame)
    {
        Symmetry.Pair(u, "crown",
        [
            Tube(MaterialSlot.Trim,
            [
                new(0.09f, 1.08f, -0.02f),
                new(0.27f, 1.24f, -0.02f),
                new(0.30f, 1.46f, -0.02f),
                new(0.21f, 1.62f, -0.02f),
            ], [0.054f, 0.046f, 0.038f, 0.026f], 8),
        ], Id, frame);

        Matrix4x4 core = At(0f, 1.43f, 0.05f) * frame;
        u.Rigid("crown", Ball(MaterialSlot.Energy, 0.16f, 14), core);
        u.Rigid("crown", Stars.FourPoint(MaterialSlot.Energy, 0.27f, 0.064f, 0.28f), core);
    }

    private static void AttachBrazierPylons(UnitBuild u, Matrix4x4 frame)
    {
        Symmetry.Pair(u, "shaft",
        [
            Box(MaterialSlot.Armor, 0.18f, 0.74f, 0.22f, 0.018f).Moved(At(0.65f, 0.62f, 0f)),
            Box(MaterialSlot.Trim, 0.21f, 0.06f, 0.25f, 0.01f).Moved(At(0.65f, 0.50f, 0f)),
            Box(MaterialSlot.Trim, 0.23f, 0.08f, 0.26f, 0.012f).Moved(At(0.65f, 1.00f, 0f)),
            Shape.Lathe(MaterialSlot.Armor,
                [V(0f, 1.02f), V(0.11f, 1.02f), V(0.17f, 1.14f), V(0.15f, 1.16f), V(0f, 1.10f)],
                10).Moved(At(0.65f, 0f, 0f)),
            Ball(MaterialSlot.Lava, 0.11f, 0.09f, 0.11f, 10, 6).Moved(At(0.65f, 1.16f, 0f)),
            Spike(MaterialSlot.Lava, 0.095f, 0.22f, 6).Moved(At(0.65f, 1.14f, 0f)),
        ], Id, frame);
    }

    private static void AttachSolarForgeHalo(UnitBuild u, Matrix4x4 frame)
    {
        Matrix4x4 center = At(0f, 1.48f, -0.08f) * frame;
        float arcR = 0.56f;
        var pts = new List<Vector3>();
        for (int k = 0; k <= 18; k++)
        {
            float a = (-25f + (k * 230f / 18f)) * MathF.PI / 180f;
            pts.Add(new Vector3(arcR * MathF.Cos(a), arcR * MathF.Sin(a), 0f));
        }
        u.Rigid("crown", Tube(MaterialSlot.Trim, [.. pts], 0.044f, 8), center);
        Symmetry.Pair(u, "crown",
        [
            Tube(MaterialSlot.Trim,
            [
                new(arcR * MathF.Cos(-25f * MathF.PI / 180f), arcR * MathF.Sin(-25f * MathF.PI / 180f), 0f),
                new(0.40f, -0.44f, 0.02f),
            ], 0.040f, 8),
        ], Id, center);

        foreach (float deg in new[] { -64f, -32f, 0f, 32f, 64f })
        {
            float a = (90f + deg) * MathF.PI / 180f;
            float len = deg == 0f ? 0.26f : MathF.Abs(deg) < 40f ? 0.20f : 0.16f;
            Shape ray = Slab(MaterialSlot.Trim, 0.038f, 0.006f, V(-0.055f, 0f), V(0.055f, 0f), V(0f, len));
            u.Rigid("crown", ray.Moved(Matrix4x4.CreateRotationZ(a - (MathF.PI / 2f))
                * At((arcR + 0.015f) * MathF.Cos(a), (arcR + 0.015f) * MathF.Sin(a), 0f)), center);
        }
        u.Rigid("crown", Box(MaterialSlot.Trim, 0.16f, 0.09f, 0.12f, 0.012f)
            .Moved(At(0f, arcR - 0.02f, 0.01f)), center);
        u.Rigid("crown", Spike(MaterialSlot.Trim, 0.075f, 0.26f, 6)
            .Moved(Rot(180f) * At(0f, arcR - 0.02f, 0.02f)), center);
        u.Rigid("crown", Spike(MaterialSlot.Energy, 0.045f, 0.20f, 6)
            .Moved(Rot(180f) * At(0f, arcR - 0.03f, 0.055f)), center);
    }
}
