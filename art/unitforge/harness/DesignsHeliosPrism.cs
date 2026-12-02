using System.Numerics;
using AstralBreach.Art.Units.Profile;
using PixelForge.Palette;
using PixelForge.Sdf;
using PixelForge.Shading;
using static Kit;

/// <summary>
/// Solstice Prism (<c>eclipse_helios_prism</c>): an Eclipse prism altar on <see cref="StructureRig"/>.
/// A stepped stone-and-gold lunar dais raises three symmetrical curved gold cradle arms suspending a tall
/// faceted glowing crystal prism dead center, refracting light into sharp symmetrical frozen split-light beams
/// of solar gold and umbral violet from its facets. Elite armors the cradle arms in smooth ivory sleeves,
/// braces the dais with tiered gold-capped buttresses, and extends the split-light beams; Champion encircles
/// the prism's upper tip with a blazing spoked eclipse corona ring.
/// </summary>
public static partial class Designs
{
    private static UnitBuild HeliosPrism(Tier tier)
    {
        bool elite = tier >= Tier.Elite, champion = tier == Tier.Champion;
        float top = champion ? 2.38f : 1.84f;
        var crystalRamp = new RampStyle(Steps: 5, ShadowDrop: 0.32f, HighlightLift: 0.14f,
            HueShiftDegrees: 8f, ChromaScale: 1.25f);
        var beamRamp = new RampStyle(Steps: 2, ShadowDrop: 0.04f, HighlightLift: 0.08f,
            HueShiftDegrees: 4f, ChromaScale: 1.25f);
        var u = new UnitBuild(new StructureRig(0.32f, 1.02f, top, 0.55f), UnitFaction.Eclipse)
            .Standing(ProceduralRig.Idle, 0f)
            .Style(MaterialSlot.Stone, TwoTone.Of("#504a5e", 0.10f, 0.05f))
            .Style(MaterialSlot.Armor, TwoTone.Of("#5e4a8e", 0.09f, 0.05f))
            .Style(MaterialSlot.Plate, SurfaceStyle.Satin(Rgb.FromHex("#e8d8b0")))
            .Style(MaterialSlot.Trim, SurfaceStyle.Metal(Rgb.FromHex("#f0c050")))
            .Style(MaterialSlot.Gold, SurfaceStyle.Metal(Rgb.FromHex("#e0b040")))
            .Style(MaterialSlot.Abyss, SurfaceStyle.Matte(Rgb.FromHex("#0c0a14")))
            .Style(MaterialSlot.Crystal, new SurfaceStyle(
                PaletteRamp.Create(Rgb.FromHex("#c46cf0"), crystalRamp), 1f, 24f, false))
            .Style(MaterialSlot.Lava, new SurfaceStyle(
                PaletteRamp.Create(Rgb.FromHex("#ff9624"), beamRamp), 0f, 1f, true))
            .Glow(Rgb.FromHex("#d47aff"))
            .Style(MaterialSlot.Energy, new SurfaceStyle(
                PaletteRamp.Create(Rgb.FromHex("#d47aff"), beamRamp), 0f, 1f, true))
            .Backdropped(Rgb.FromHex("#231236"))
            .Scaled(1.10f * tier.Size());

        Matrix4x4 view = ViewerFrame.On(u, "base", Vector3.Zero);
        AttachLunarDais(u, view, elite);
        AttachPrismCradle(u, view, elite);
        AttachPrismAndBeams(u, view, elite);
        if (champion) AttachPrismCorona(u, view);
        return u;
    }

    private static void AttachLunarDais(UnitBuild u, Matrix4x4 view, bool elite)
    {
        float f = Faceted.Viewer;
        u.Rigid("base", Faceted.Slab(MaterialSlot.Stone, 8, f, 0.54f, 0f, 0.15f, 0.02f), Id);
        u.Rigid("base", Faceted.Band(MaterialSlot.Gold, 8, f, 0.48f, 0.555f, 0.10f, 0.155f), Id);
        u.Rigid("base", Faceted.Slab(MaterialSlot.Stone, 8, f, 0.40f, 0.14f, 0.29f, 0.018f), Id);
        u.Rigid("base", Faceted.Band(MaterialSlot.Trim, 8, f, 0.35f, 0.415f, 0.23f, 0.295f), Id);
        u.Rigid("base", Cyl(MaterialSlot.Gold, 0.22f, 0.07f, 12, 0.01f), At(0f, 0.31f, 0f) * view);
        u.Rigid("base", Ball(MaterialSlot.Energy, 0.08f, 10), At(0f, 0.36f, 0f) * view);

        if (!elite) return;
        // Clean radial dais buttresses proud of the stone plinth so zero edge speckle occurs.
        Shape pier = Box(MaterialSlot.Stone, 0.22f, 0.19f, 0.20f, 0.018f);
        Shape cap = Box(MaterialSlot.Trim, 0.24f, 0.065f, 0.22f, 0.01f);
        Shape step = Box(MaterialSlot.Stone, 0.18f, 0.30f, 0.18f, 0.016f);
        Shape stepCap = Box(MaterialSlot.Trim, 0.20f, 0.06f, 0.20f, 0.01f);
        Symmetry.Pair(u, "base", pier, At(0.56f, 0.095f, 0.08f), view);
        Symmetry.Pair(u, "base", cap, At(0.56f, 0.19f, 0.08f), view);
        Symmetry.Pair(u, "base", step, At(0.42f, 0.15f, 0.18f), view);
        Symmetry.Pair(u, "base", stepCap, At(0.42f, 0.30f, 0.18f), view);
        u.Rigid("base", Box(MaterialSlot.Armor, 0.34f, 0.18f, 0.16f, 0.016f), At(0f, 0.09f, 0.50f) * view);
        u.Rigid("base", Box(MaterialSlot.Trim, 0.36f, 0.055f, 0.18f, 0.01f), At(0f, 0.18f, 0.50f) * view);
    }

    private static void AttachPrismCradle(UnitBuild u, Matrix4x4 view, bool elite)
    {
        float armR = elite ? 0.056f : 0.042f;
        Vector3[] frontArm =
        [
            new(0.16f, 0.30f, 0.08f),
            new(0.34f, 0.56f, 0.10f),
            new(0.35f, 0.86f, 0.08f),
            new(0.18f, 1.04f, 0.04f),
            new(0.25f, 1.24f, 0.04f),
        ];
        float[] radii = [armR * 1.15f, armR, armR * 0.95f, armR * 0.90f, armR * 0.65f];
        Symmetry.Pair(u, "shaft", Tube(MaterialSlot.Trim, frontArm, radii, 8), Id, view);
        Symmetry.Pair(u, "shaft",
            Tube(MaterialSlot.Trim, [new(0.18f, 1.04f, 0.04f), new(0.08f, 1.06f, 0.02f)], armR * 0.72f, 7),
            Id, view);

        Vector3[] rearArm =
        [
            new(0f, 0.30f, -0.18f),
            new(0f, 0.58f, -0.34f),
            new(0f, 0.90f, -0.26f),
            new(0f, 1.16f, -0.14f),
        ];
        u.Rigid("shaft", Tube(MaterialSlot.Trim, rearArm, [armR * 1.1f, armR, armR * 0.9f, armR * 0.65f], 8), view);

        if (!elite) return;
        // Smooth ivory armor sleeves wrapping the outer curve of the cradle arms.
        Vector3[] sleevePath =
        [
            new(0.32f, 0.52f, 0.10f),
            new(0.39f, 0.70f, 0.09f),
            new(0.38f, 0.88f, 0.08f),
            new(0.25f, 1.02f, 0.05f),
        ];
        Symmetry.Pair(u, "shaft", Tube(MaterialSlot.Plate, sleevePath, [0.068f, 0.074f, 0.072f, 0.058f], 8),
            Id, view);
        Symmetry.Pair(u, "shaft", Box(MaterialSlot.Trim, 0.12f, 0.065f, 0.12f, 0.01f),
            At(0.38f, 0.72f, 0.09f), view);
    }

    private static void AttachPrismAndBeams(UnitBuild u, Matrix4x4 view, bool elite)
    {
        // Tall faceted glowing Crystal octahedron prism held cleanly at the center of the cradle arms.
        u.Rigid("crown", Faceted.Solid(MaterialSlot.Crystal, 4, Faceted.Viewer + 45f,
            V(0f, 0.76f), V(0.165f, 1.08f), V(0.155f, 1.38f), V(0f, 1.76f)), Id);
        u.Rigid("crown", Faceted.Band(MaterialSlot.Trim, 4, Faceted.Viewer + 45f,
            0.150f, 0.178f, 1.02f, 1.09f), Id);

        // Symmetrical sharp refracted split-light beams (Lava gold upper + Energy violet lower).
        float reach = elite ? 0.60f : 0.48f;
        float r0 = elite ? 0.044f : 0.036f;
        Shape goldBeam = Tube(MaterialSlot.Lava,
            [new(0.11f, 1.34f, 0.02f), new(reach * 0.75f, 1.47f, 0.02f), new(reach, 1.52f, 0.02f)],
            [r0, r0 * 0.72f, 0.014f], 6);
        Shape violetBeam = Tube(MaterialSlot.Energy,
            [new(0.11f, 1.18f, 0.02f), new(reach * 0.75f, 1.08f, 0.02f), new(reach, 1.04f, 0.02f)],
            [r0, r0 * 0.72f, 0.014f], 6);
        Symmetry.Pair(u, "crown", goldBeam, Id, view);
        Symmetry.Pair(u, "crown", violetBeam, Id, view);
    }

    private static void AttachPrismCorona(UnitBuild u, Matrix4x4 view)
    {
        // Upright blazing spoked eclipse corona ring circling the prism's upper tip.
        Matrix4x4 flat = At(0f, 1.72f, -0.06f) * view;
        Matrix4x4 corona = Rot(90f, 0f, 0f) * flat;
        u.Rigid("crown", Torus.Of(MaterialSlot.Trim, 0.28f, 0.036f, 24, 8), corona);
        u.Rigid("crown", Torus.Of(MaterialSlot.Abyss, 0.22f, 0.028f, 22, 7), corona);
        u.Rigid("crown", Torus.Of(MaterialSlot.Energy, 0.32f, 0.024f, 24, 7), At(0f, -0.015f, 0f) * corona);

        for (int k = 0; k < 8; k++)
        {
            float a = k * MathF.Tau / 8f;
            float len = k % 2 == 0 ? 0.24f : 0.16f;
            MaterialSlot slot = k % 2 == 0 ? MaterialSlot.Trim : MaterialSlot.Lava;
            Shape ray = Slab(slot, 0.040f, 0.006f, V(-0.048f, -0.03f), V(0.048f, -0.03f), V(0f, len));
            Matrix4x4 rayAt = Matrix4x4.CreateRotationZ(a - (MathF.PI / 2f))
                * At(0.28f * MathF.Cos(a), 0.28f * MathF.Sin(a), 0f);
            u.Rigid("crown", ray.Moved(rayAt), flat);
        }
        u.Rigid("crown", Spike(MaterialSlot.Trim, 0.068f, 0.36f, 6), At(0f, 0.25f, 0f) * flat);
    }
}
