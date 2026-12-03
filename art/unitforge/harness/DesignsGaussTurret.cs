using System.Numerics;
using AstralBreach.Art.Units.Profile;
using PixelForge.Palette;
using PixelForge.Sdf;
using PixelForge.Shading;
using static Kit;

/// <summary>
/// Gauss Turret (<c>neutral_command_turret</c>): a sleek Neutral military defense turret on <see cref="StructureRig"/>.
/// A hexagonal beveled stone-and-brass pedestal supports a rounded steel-grey and khaki armored turret dome aiming
/// twin parallel gunmetal gauss rails wrapped in brass coil bands and glowing sky-blue accelerator coils toward
/// viewer-left, flanked by an upright khaki and cyan power-cell drum and topped by a tilted compact khaki radar
/// dish. Elite bolts khaki cheek and turret skirt armor panels onto the dome, rings the pedestal base with sandbags,
/// and thickens the twin rails with an extra coil stage; Champion raises a tall military communications antenna mast
/// with transceiver housing and crossbars topped by a glowing sky-blue beacon lamp.
/// </summary>
public static partial class Designs
{
    private static UnitBuild GaussTurret(Tier tier)
    {
        bool elite = tier >= Tier.Elite, champion = tier == Tier.Champion;
        float top = champion ? 1.88f : 1.44f;
        var glowRamp = new RampStyle(Steps: 2, ShadowDrop: 0.06f, HighlightLift: 0.04f,
            HueShiftDegrees: 0f, ChromaScale: 1.2f);
        var u = new UnitBuild(new StructureRig(0.44f, 1.02f, top), UnitFaction.Neutral)
            .Standing(ProceduralRig.Idle, 0f)
            .Style(MaterialSlot.Armor, SurfaceStyle.Satin(Rgb.FromHex("#6e7480")))
            .Style(MaterialSlot.Plate, SurfaceStyle.Satin(Rgb.FromHex("#b0aca0")))
            .Style(MaterialSlot.Trim, SurfaceStyle.Metal(Rgb.FromHex("#d0a048")))
            .Style(MaterialSlot.Gunmetal, TwoTone.Of("#40444c", 0.06f, 0.05f))
            .Style(MaterialSlot.Stone, TwoTone.Of("#626362", 0.09f, 0.04f))
            .Style(MaterialSlot.Abyss, SurfaceStyle.Matte(Rgb.FromHex("#12151c")))
            .Glow(Rgb.FromHex("#7ac8ff"))
            .Style(MaterialSlot.Energy, new SurfaceStyle(
                PaletteRamp.Create(Rgb.FromHex("#7ac8ff"), glowRamp), 0f, 1f, true))
            .Backdropped(Rgb.FromHex("#161a22"))
            .Scaled(1.0f * tier.Size());

        Matrix4x4 aimFrame = GaussAimFrame(u);
        AttachHexPedestal(u, elite);
        AttachTurretDome(u, aimFrame, elite);
        AttachGaussRails(u, aimFrame, elite);
        AttachPowerCellDrum(u, aimFrame);
        AttachRadarDish(u, aimFrame);
        if (champion) AttachAntennaMast(u, aimFrame);
        return u;
    }

    private static Matrix4x4 GaussAimFrame(UnitBuild u)
    {
        Vector3 across = ScreenPlane.Across(u), toward = ScreenPlane.Toward(u);
        Vector3 forward = Vector3.Normalize((-0.88f * across) + (0.40f * toward));
        Vector3 right = Vector3.Normalize(Vector3.Cross(Vector3.UnitY, forward));
        return new Matrix4x4(
            right.X, right.Y, right.Z, 0f,
            0f, 1f, 0f, 0f,
            forward.X, forward.Y, forward.Z, 0f,
            0f, 0.72f, 0f, 1f);
    }

    private static void AttachHexPedestal(UnitBuild u, bool elite)
    {
        float f = Faceted.Viewer;
        u.Rigid("base", Faceted.Slab(MaterialSlot.Stone, 6, f, 0.45f, 0f, 0.28f, 0.04f), Id);
        u.Rigid("base", Faceted.Slab(MaterialSlot.Stone, 6, f, 0.37f, 0.28f, 0.44f, 0.025f), Id);
        u.Rigid("base", Faceted.Band(MaterialSlot.Trim, 6, f, 0.33f, 0.385f, 0.35f, 0.43f), Id);
        u.Rigid("base", Cyl(MaterialSlot.Gunmetal, 0.25f, 0.09f, 14, 0.01f), At(0f, 0.46f, 0f));

        if (!elite) return;
        const int bags = 10;
        float ring = 0.50f;
        for (int k = 0; k < bags; k++)
        {
            float a = (Faceted.Viewer + 18f + (k * 360f / bags)) * MathF.PI / 180f;
            Matrix4x4 at = Matrix4x4.CreateRotationY(-a) * At(ring * MathF.Cos(a), 0.065f, ring * MathF.Sin(a));
            u.Rigid("base", Box(MaterialSlot.Stone, 0.14f, 0.12f, 0.24f, 0.032f), at);
            u.Rigid("base", Box(MaterialSlot.Stone, 0.12f, 0.10f, 0.20f, 0.028f), At(-0.02f, 0.10f, 0f) * at);
        }
    }

    private static void AttachTurretDome(UnitBuild u, Matrix4x4 aimFrame, bool elite)
    {
        u.Rigid("shaft", Cyl(MaterialSlot.Armor, 0.33f, 0.18f, 16, 0.02f), At(0f, -0.14f, 0f) * aimFrame);
        u.Rigid("shaft", Dome(MaterialSlot.Armor, 0.33f, 0.34f, seg: 16), At(0f, -0.06f, 0f) * aimFrame);
        u.Rigid("shaft", Box(MaterialSlot.Plate, 0.24f, 0.24f, 0.24f, 0.02f), At(0f, 0.01f, 0.24f) * aimFrame);
        u.Rigid("shaft", Box(MaterialSlot.Trim, 0.34f, 0.045f, 0.36f, 0.008f), At(0f, -0.17f, 0f) * aimFrame);

        if (!elite) return;
        foreach (float side in new[] { -1f, 1f })
        {
            u.Rigid("shaft", Box(MaterialSlot.Plate, 0.10f, 0.24f, 0.30f, 0.018f),
                Rot(0f, side * 14f, 0f) * At(side * 0.28f, -0.02f, 0.14f) * aimFrame);
        }
        u.Rigid("shaft", Box(MaterialSlot.Plate, 0.28f, 0.11f, 0.34f, 0.016f),
            Rot(-12f, 0f, 0f) * At(0f, 0.18f, 0.06f) * aimFrame);
        u.Rigid("shaft", Box(MaterialSlot.Plate, 0.32f, 0.14f, 0.20f, 0.016f),
            At(0f, -0.10f, -0.26f) * aimFrame);
    }

    private static void AttachGaussRails(UnitBuild u, Matrix4x4 aimFrame, bool elite)
    {
        float len = elite ? 0.94f : 0.84f;
        float railH = elite ? 0.072f : 0.060f;
        float railW = elite ? 0.078f : 0.066f;
        float halfGap = elite ? 0.064f : 0.056f;
        float zStart = 0.20f;
        float zMid = zStart + (len * 0.5f);

        foreach (float yOff in new[] { -halfGap, halfGap })
        {
            u.Rigid("shaft", Box(MaterialSlot.Gunmetal, railW, railH, len, 0.010f),
                At(0f, yOff, zMid) * aimFrame);
        }
        u.Rigid("shaft", Box(MaterialSlot.Energy, railW * 0.65f, (halfGap * 2f) - (railH * 0.5f), len - 0.10f, 0.006f),
            At(0f, 0f, zMid - 0.02f) * aimFrame);
        u.Rigid("shaft", Box(MaterialSlot.Gunmetal, railW * 1.18f, (halfGap * 2f) + railH + 0.02f, 0.07f, 0.01f),
            At(0f, 0f, zStart + len - 0.03f) * aimFrame);

        int coils = elite ? 4 : 3;
        for (int k = 0; k < coils; k++)
        {
            float z = zStart + 0.18f + (k * (len - 0.32f) / Math.Max(1, coils - 1));
            u.Rigid("shaft", Box(MaterialSlot.Trim, railW + 0.034f, (halfGap * 2f) + railH + 0.032f, 0.052f, 0.008f),
                At(0f, 0f, z) * aimFrame);
            u.Rigid("shaft", Box(MaterialSlot.Energy, railW + 0.044f, (halfGap * 2f) - 0.008f, 0.036f, 0.006f),
                At(0f, 0f, z) * aimFrame);
        }
    }

    private static void AttachPowerCellDrum(UnitBuild u, Matrix4x4 aimFrame)
    {
        Matrix4x4 side = At(0.35f, 0.02f, -0.10f) * aimFrame;
        u.Rigid("shaft", Box(MaterialSlot.Gunmetal, 0.18f, 0.15f, 0.15f, 0.012f), At(-0.10f, 0f, 0f) * side);
        u.Rigid("shaft", Cyl(MaterialSlot.Gunmetal, 0.098f, 0.36f, 12, 0.012f), side);
        u.Rigid("shaft", Cyl(MaterialSlot.Plate, 0.114f, 0.07f, 12, 0.01f), At(0f, -0.145f, 0f) * side);
        u.Rigid("shaft", Cyl(MaterialSlot.Plate, 0.114f, 0.07f, 12, 0.01f), At(0f, 0.145f, 0f) * side);
        u.Rigid("shaft", Cyl(MaterialSlot.Plate, 0.108f, 0.055f, 12, 0.008f), side);
        foreach (float y in new[] { -0.068f, 0.068f })
        {
            u.Rigid("shaft", Cyl(MaterialSlot.Energy, 0.105f, 0.052f, 12, 0.006f), At(0f, y, 0f) * side);
        }
    }

    private static void AttachRadarDish(UnitBuild u, Matrix4x4 aimFrame)
    {
        Matrix4x4 mount = At(-0.04f, 0.28f, -0.04f) * aimFrame;
        u.Rigid("crown", Cyl(MaterialSlot.Gunmetal, 0.060f, 0.14f, 10, 0.008f), At(0f, 0.04f, 0f) * mount);
        u.Rigid("crown", Cyl(MaterialSlot.Trim, 0.072f, 0.036f, 10, 0.006f), At(0f, 0.09f, 0f) * mount);
        Matrix4x4 dishAt = Rot(42f, -18f, 0f) * At(0f, 0.19f, 0.02f) * mount;
        u.Rigid("crown", Shape.Lathe(MaterialSlot.Plate,
            [V(0f, -0.035f), V(0.09f, -0.02f), V(0.19f, 0.055f), V(0.21f, 0.085f),
             V(0.18f, 0.085f), V(0.06f, 0.02f), V(0f, 0.01f)],
            14, smoothProfile: true), dishAt);
        u.Rigid("crown", Spike(MaterialSlot.Trim, 0.032f, 0.14f, 8), At(0f, 0.01f, 0f) * dishAt);
    }

    private static void AttachAntennaMast(UnitBuild u, Matrix4x4 aimFrame)
    {
        Matrix4x4 mast = At(0.14f, 0.22f, -0.24f) * aimFrame;
        u.Rigid("crown", Box(MaterialSlot.Armor, 0.18f, 0.22f, 0.18f, 0.018f), At(0f, 0.06f, 0f) * mast);
        u.Rigid("crown", Box(MaterialSlot.Plate, 0.14f, 0.14f, 0.20f, 0.012f), At(0f, 0.07f, 0f) * mast);
        u.Rigid("crown", Cyl(MaterialSlot.Gunmetal, 0.075f, 0.10f, 10, 0.01f), At(0f, 0.19f, 0f) * mast);
        u.Rigid("crown", Tube(MaterialSlot.Gunmetal,
            [new(0f, 0.20f, 0f), new(0f, 0.56f, 0f), new(0f, 0.88f, 0f)],
            [0.046f, 0.036f, 0.028f], 8), mast);
        u.Rigid("crown", Cyl(MaterialSlot.Trim, 0.060f, 0.055f, 10, 0.008f), At(0f, 0.44f, 0f) * mast);
        u.Rigid("crown", Box(MaterialSlot.Trim, 0.28f, 0.044f, 0.044f, 0.008f), At(0f, 0.58f, 0f) * mast);
        u.Rigid("crown", Box(MaterialSlot.Trim, 0.20f, 0.040f, 0.040f, 0.008f), At(0f, 0.72f, 0f) * mast);
        u.Rigid("crown", Cyl(MaterialSlot.Trim, 0.064f, 0.055f, 10, 0.008f), At(0f, 0.86f, 0f) * mast);
        u.Rigid("crown", Ball(MaterialSlot.Energy, 0.072f, 10), At(0f, 0.92f, 0f) * mast);
    }
}
