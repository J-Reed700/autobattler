using System.Numerics;
using AstralBreach.Art.Units.Profile;
using PixelForge.Palette;
using PixelForge.Sdf;
using PixelForge.Shading;
using static Kit;

/// <summary>
/// Dilation Spire (<c>chrono_dilation_spire</c>): a Chrono clockwork anchor spire on <see cref="StructureRig"/>.
/// A toothed stone-and-gold gear plinth raises a slim, strictly vertical gunmetal needle spire threaded by four
/// strictly horizontal graduated clock-dial discs (champagne plate faces, gold rims, glowing mint tick studs)
/// shrinking cleanly upward, housing an upright glowing mint hourglass core between dials 2 and 3. Elite armours
/// the plinth with teal plate, symmetric gold buttress fins, and thicker beveled dial rims with teal under-collars;
/// Champion crowns the spire needle with a tall ornate glowing hourglass finial encircled by a floating outer dial
/// halo.
/// </summary>
public static partial class Designs
{
    private static UnitBuild DilationSpire(Tier tier)
    {
        bool elite = tier >= Tier.Elite, champion = tier == Tier.Champion;
        float top = champion ? 2.40f : 1.88f;
        var mint = new RampStyle(Steps: 4, ShadowDrop: 0.06f, HighlightLift: 0.22f, HueShiftDegrees: 6f,
            ChromaScale: 1.25f);
        var u = new UnitBuild(new StructureRig(0.32f, 1.64f, top, 0.50f), UnitFaction.Chrono)
            .Standing(ProceduralRig.Idle, 0f)
            .Style(MaterialSlot.Stone, TwoTone.Of("#626a58", 0.10f, 0.04f))
            .Style(MaterialSlot.Armor, TwoTone.Of("#3a8682", 0.10f, 0.06f))
            .Style(MaterialSlot.Plate, TwoTone.Of("#d6c89e", 0.09f, 0.05f))
            .Style(MaterialSlot.Trim, TwoTone.Of("#dcab40", 0.10f, 0.05f))
            .Style(MaterialSlot.Gunmetal, TwoTone.Of("#36444a", 0.08f, 0.05f))
            .Style(MaterialSlot.Energy, new SurfaceStyle(PaletteRamp.Create(Rgb.FromHex("#5fffd0"), mint), 0f, 1f,
                true))
            .Glow(Rgb.FromHex("#5fffd0"))
            .Backdropped(Rgb.FromHex("#0f262b"))
            .Scaled(1.18f * tier.Size());

        Matrix4x4 view = ViewerFrame.On(u, "base", Vector3.Zero);
        AttachDilationPlinth(u, view, elite);
        AttachDilationSpireAndCore(u, view, elite, champion);
        AttachDilationDials(u, view, elite);
        if (champion) AttachDilationFinial(u, view);
        return u;
    }

    private static void AttachDilationPlinth(UnitBuild u, Matrix4x4 view, bool elite)
    {
        float baseR = elite ? 0.43f : 0.37f;
        u.Rigid("base", Slab(MaterialSlot.Stone, 0.09f, 0.014f, Polygons.Regular(16, baseR)),
            Rot(-90f) * At(0f, 0.045f, 0f) * view);
        u.Rigid("base", Clockwork.Gear(MaterialSlot.Trim, baseR - 0.01f, 10, 0.085f, 0.086f),
            Rot(-90f) * At(0f, 0.115f, 0f) * view);
        u.Rigid("base", Cyl(MaterialSlot.Stone, elite ? 0.28f : 0.23f, 0.16f, 14, 0.012f),
            At(0f, 0.21f, 0f) * view);
        u.Rigid("base", Cyl(MaterialSlot.Trim, elite ? 0.30f : 0.25f, 0.048f, 14, 0.008f),
            At(0f, 0.295f, 0f) * view);

        if (!elite) return;
        u.Rigid("base", Faceted.Solid(MaterialSlot.Armor, 8, 90f,
            V(0f, 0.14f), V(0.32f, 0.14f), V(0.28f, 0.36f), V(0f, 0.36f)), view);
        u.Rigid("base", Faceted.Band(MaterialSlot.Trim, 8, 90f, 0.24f, 0.295f, 0.32f, 0.37f), view);
        Shape fin = Slab(MaterialSlot.Trim, 0.074f, 0.010f,
            V(0.14f, 0.10f), V(0.46f, 0.10f), V(0.43f, 0.21f), V(0.25f, 0.46f), V(0.14f, 0.46f));
        Shape inset = Slab(MaterialSlot.Armor, 0.090f, 0.008f,
            V(0.18f, 0.14f), V(0.39f, 0.14f), V(0.36f, 0.23f), V(0.23f, 0.40f), V(0.18f, 0.40f));
        Symmetry.Pair(u, "base", [fin, inset], Id, view);
    }

    private static void AttachDilationSpireAndCore(UnitBuild u, Matrix4x4 view, bool elite, bool champion)
    {
        float needleTop = champion ? 1.74f : 1.88f;
        Vector2[] spire =
        [
            V(0f, 0.28f), V(0.105f, 0.28f), V(0.082f, 0.74f),
            V(0.064f, 1.22f), V(0.046f, 1.50f), V(0.022f, needleTop - 0.16f), V(0f, needleTop),
        ];
        u.Rigid("shaft", Shape.Lathe(MaterialSlot.Gunmetal, spire, 14), view);
        u.Rigid("shaft", Cyl(MaterialSlot.Trim, 0.072f, 0.042f, 12, 0.006f), At(0f, 1.49f, 0f) * view);

        // Upright glowing mint hourglass core between dials 2 (y=0.76) and 3 (y=1.20).
        Vector2[] glass =
        [
            V(0f, 0.80f), V(0.138f, 0.81f), V(0.114f, 0.90f), V(0.042f, 0.98f),
            V(0.114f, 1.06f), V(0.138f, 1.15f), V(0f, 1.16f),
        ];
        u.Rigid("shaft", Shape.Lathe(MaterialSlot.Energy, glass, 14, smoothProfile: true), view);
        u.Rigid("shaft", Cyl(MaterialSlot.Trim, 0.160f, 0.038f, 14, 0.006f), At(0f, 0.80f, 0f) * view);
        u.Rigid("shaft", Cyl(MaterialSlot.Trim, 0.160f, 0.038f, 14, 0.006f), At(0f, 1.16f, 0f) * view);
        u.Rigid("shaft", Torus.Of(MaterialSlot.Trim, 0.052f, 0.014f, 16, 6), At(0f, 0.98f, 0f) * view);

        float pillarR = elite ? 0.030f : 0.023f;
        Shape pillar = Tube(MaterialSlot.Trim, [new(0.150f, 0.80f, 0f), new(0.150f, 1.16f, 0f)], pillarR, 6);
        Symmetry.Pair(u, "shaft", pillar, Id, view);
    }

    private static void AttachDilationDials(UnitBuild u, Matrix4x4 view, bool elite)
    {
        (float Y, float R, float H)[] dials =
        [
            (0.51f, elite ? 0.44f : 0.40f, elite ? 0.072f : 0.050f),
            (0.76f, elite ? 0.36f : 0.33f, elite ? 0.068f : 0.047f),
            (1.20f, elite ? 0.29f : 0.26f, elite ? 0.062f : 0.044f),
            (1.45f, elite ? 0.22f : 0.19f, elite ? 0.058f : 0.042f),
        ];
        foreach (var (y, r, h) in dials)
        {
            AttachSingleDial(u, view, y, r, h, elite);
        }
    }

    private static void AttachSingleDial(UnitBuild u, Matrix4x4 view, float y, float r, float h, bool elite)
    {
        Matrix4x4 at = At(0f, y, 0f) * view;
        u.Rigid("ring", Slab(MaterialSlot.Plate, h, 0.008f, Polygons.Regular(24, r)), Rot(-90f) * at);
        float rimTube = elite ? 0.038f : 0.024f;
        u.Rigid("ring", Torus.Of(MaterialSlot.Trim, r + (rimTube * 0.32f), rimTube, 24, 8), at);
        if (elite)
        {
            u.Rigid("ring", Cyl(MaterialSlot.Armor, r * 0.68f, 0.055f, 16, 0.008f),
                At(0f, -(h * 0.5f) - 0.025f, 0f) * at);
        }

        float studY = (h * 0.42f) + 0.012f;
        float studR = r * 0.68f;
        float sw = MathF.Max(0.052f, r * 0.18f);
        float sd = MathF.Max(0.064f, r * 0.25f);
        Shape sideStud = Box(MaterialSlot.Energy, sd, 0.030f, sw, 0.005f);
        Shape fbStud = Box(MaterialSlot.Energy, sw, 0.030f, sd, 0.005f);
        Symmetry.Pair(u, "ring", sideStud, At(studR, studY, 0f), at);
        u.Rigid("ring", fbStud, At(0f, studY, studR) * at);
        u.Rigid("ring", fbStud, At(0f, studY, -studR) * at);
    }

    private static void AttachDilationFinial(UnitBuild u, Matrix4x4 view)
    {
        Matrix4x4 crown = At(0f, 1.76f, 0f) * view;
        u.Rigid("crown", Cyl(MaterialSlot.Trim, 0.118f, 0.065f, 12, 0.008f), At(0f, 0.02f, 0f) * crown);
        Vector2[] finialGlass =
        [
            V(0f, 0.04f), V(0.145f, 0.06f), V(0.122f, 0.16f), V(0.042f, 0.25f),
            V(0.122f, 0.34f), V(0.145f, 0.44f), V(0f, 0.46f),
        ];
        u.Rigid("crown", Shape.Lathe(MaterialSlot.Energy, finialGlass, 14, smoothProfile: true), crown);
        u.Rigid("crown", Cyl(MaterialSlot.Trim, 0.168f, 0.042f, 14, 0.008f), At(0f, 0.05f, 0f) * crown);
        u.Rigid("crown", Cyl(MaterialSlot.Trim, 0.168f, 0.042f, 14, 0.008f), At(0f, 0.45f, 0f) * crown);
        u.Rigid("crown", Spike(MaterialSlot.Trim, 0.064f, 0.16f, 8), At(0f, 0.46f, 0f) * crown);

        Shape arch = Tube(MaterialSlot.Trim,
            [new(0.14f, 0.05f, 0f), new(0.185f, 0.25f, 0f), new(0.14f, 0.45f, 0f)],
            [0.026f, 0.028f, 0.026f], 6);
        Symmetry.Pair(u, "crown", arch, Id, crown);

        // Floating outer dial halo framing the hourglass finial cleanly with zero seam z-fighting.
        Matrix4x4 halo = At(0f, 0.27f, -0.04f) * crown;
        u.Rigid("crown", Torus.Of(MaterialSlot.Energy, 0.31f, 0.028f, 24, 8), Rot(90f) * halo);
        u.Rigid("crown", Torus.Of(MaterialSlot.Trim, 0.362f, 0.030f, 24, 8), Rot(90f) * halo);
        for (int k = 0; k < 4; k++)
        {
            float deg = k * 90f;
            float rad = deg * MathF.PI / 180f;
            u.Rigid("crown", Clockwork.Needle(MaterialSlot.Trim, 0.105f, 0.048f, 0.028f),
                Rot(0f, 0f, deg - 90f) * At(MathF.Cos(rad) * 0.37f, MathF.Sin(rad) * 0.37f, 0f) * halo);
        }
    }
}
