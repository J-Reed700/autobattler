using System.Numerics;
using AstralBreach.Art.Units.Profile;
using PixelForge.Palette;
using PixelForge.Sdf;
using PixelForge.Shading;
using static Kit;

/// <summary>
/// Starlight Conduit (<c>forge_starlight_beacon</c>): a monumental Forge lighthouse beacon on
/// <see cref="StructureRig"/>. A stepped octagonal stone-and-gold base raises a tapered bronze-and-brass lighthouse
/// tower banded in gold trim with twin glowing Forge-orange window slits, supporting a wide gunmetal gallery ring
/// with symmetric rail posts that encloses a blazing caged four-point star lens at the crown. Elite reinforces the
/// stepped base with armored bronze-and-gold buttress piers, thickens the tower waist ribs, and adds heavy gallery
/// brackets and ring armor; Champion crowns the lantern chamber with an octagonal spired bronze-and-gold lantern
/// roof topped by a bold gilded four-point solar star finial.
/// </summary>
public static partial class Designs
{
    private static UnitBuild StarlightBeacon(Tier tier)
    {
        bool elite = tier >= Tier.Elite, champion = tier == Tier.Champion;
        float top = champion ? 2.46f : 1.94f;
        var orangeGlow = new RampStyle(Steps: 3, ShadowDrop: 0.04f, HighlightLift: 0.06f,
            HueShiftDegrees: 6f, ChromaScale: 1.30f);
        var coreGlow = new RampStyle(Steps: 3, ShadowDrop: 0.04f, HighlightLift: 0.14f,
            HueShiftDegrees: 4f, ChromaScale: 1.25f);
        var u = new UnitBuild(new StructureRig(0.38f, 1.32f, top, 0.88f), UnitFaction.Forge)
            .Standing(ProceduralRig.Idle, 0f)
            .Style(MaterialSlot.Stone, TwoTone.Of("#4a3c36", 0.10f, 0.05f))
            .Style(MaterialSlot.Armor, TwoTone.Of("#8a5a3c", 0.09f, 0.05f))
            .Style(MaterialSlot.Plate, TwoTone.Of("#6a6460", 0.08f, 0.05f))
            .Style(MaterialSlot.Gunmetal, TwoTone.Of("#3e3a3a", 0.07f, 0.05f))
            .Style(MaterialSlot.Trim, SurfaceStyle.Metal(Rgb.FromHex("#f0b440")))
            .Style(MaterialSlot.Gold, SurfaceStyle.Metal(Rgb.FromHex("#e0b040")))
            .Glow(Rgb.FromHex("#ff8a2a"))
            .Style(MaterialSlot.Energy, new SurfaceStyle(
                PaletteRamp.Create(Rgb.FromHex("#ff7a18"), orangeGlow), 0f, 1f, true))
            .Style(MaterialSlot.Crystal, new SurfaceStyle(
                PaletteRamp.Create(Rgb.FromHex("#ffba42"), coreGlow), 0f, 1f, true))
            .Backdropped(Rgb.FromHex("#2a140c"))
            .Scaled(1.26f * tier.Size());

        Matrix4x4 view = ViewerFrame.On(u, "base", Vector3.Zero);
        AttachLighthouseBase(u, view, elite);
        AttachLighthouseTower(u, view, elite);
        AttachGalleryRing(u, view, elite);
        AttachStarLensCage(u, view, champion);
        if (champion) AttachSpiredLanternRoof(u, view);
        return u;
    }

    private static void AttachLighthouseBase(UnitBuild u, Matrix4x4 view, bool elite)
    {
        float f = Faceted.Viewer;
        u.Rigid("base", Faceted.Slab(MaterialSlot.Stone, 8, f, 0.56f, 0f, 0.17f, 0.024f), Id);
        u.Rigid("base", Faceted.Band(MaterialSlot.Trim, 8, f, 0.50f, 0.575f, 0.13f, 0.18f), Id);
        u.Rigid("base", Faceted.Slab(MaterialSlot.Stone, 8, f, 0.43f, 0.17f, 0.34f, 0.02f), Id);
        u.Rigid("base", Faceted.Band(MaterialSlot.Trim, 8, f, 0.38f, 0.445f, 0.29f, 0.35f), Id);

        if (!elite) return;
        // Solid radial armored buttresses seated cleanly against the octagonal base.
        Shape pier = Slab(MaterialSlot.Armor, 0.14f, 0.016f,
            V(0.32f, 0f), V(0.67f, 0f), V(0.67f, 0.15f), V(0.42f, 0.44f), V(0.30f, 0.44f));
        Shape edge = Slab(MaterialSlot.Trim, 0.15f, 0.008f,
            V(0.60f, 0.14f), V(0.68f, 0.14f), V(0.43f, 0.45f), V(0.37f, 0.45f));
        foreach (float deg in new[] { 24f, 76f })
        {
            Symmetry.Pair(u, "base", pier, Rot(0f, -deg, 0f), view);
            Symmetry.Pair(u, "base", edge, Rot(0f, -deg, 0f), view);
        }
        u.Rigid("base", Box(MaterialSlot.Armor, 0.28f, 0.35f, 0.18f, 0.018f), At(0f, 0.175f, 0.48f) * view);
        u.Rigid("base", Box(MaterialSlot.Trim, 0.30f, 0.065f, 0.20f, 0.01f), At(0f, 0.33f, 0.48f) * view);
    }

    private static void AttachLighthouseTower(UnitBuild u, Matrix4x4 view, bool elite)
    {
        float rBot = elite ? 0.34f : 0.30f, rTop = elite ? 0.24f : 0.20f;
        u.Rigid("shaft", Faceted.Solid(MaterialSlot.Armor, 8, Faceted.Viewer,
            V(0f, 0.33f), V(rBot, 0.33f), V(rTop, 1.28f), V(0f, 1.28f)), Id);

        foreach (float t in new[] { 0.30f, 0.65f })
        {
            float y = float.Lerp(0.33f, 1.28f, t);
            float r = float.Lerp(rBot, rTop, t);
            u.Rigid("shaft", Faceted.Band(MaterialSlot.Trim, 8, Faceted.Viewer,
                r - 0.01f, r + 0.032f, y - 0.035f, y + 0.035f), Id);
        }

        // Twin vertical glowing Forge-orange window slits framed cleanly on the front face.
        float zFront = float.Lerp(rBot, rTop, 0.48f) * 0.90f;
        Symmetry.Pair(u, "shaft",
            Box(MaterialSlot.Gunmetal, 0.088f, 0.26f, 0.07f, 0.008f),
            At(0.082f, 0.80f, zFront), view);
        Symmetry.Pair(u, "shaft",
            Box(MaterialSlot.Energy, 0.052f, 0.20f, 0.085f, 0.006f),
            At(0.082f, 0.80f, zFront + 0.008f), view);

        if (!elite) return;
        Shape rib = Slab(MaterialSlot.Plate, 0.11f, 0.014f,
            V(0.24f, 0.34f), V(0.38f, 0.34f), V(0.35f, 0.72f), V(0.25f, 1.22f), V(0.18f, 1.22f));
        Symmetry.Pair(u, "shaft", rib, Id, view);
    }

    private static void AttachGalleryRing(UnitBuild u, Matrix4x4 view, bool elite)
    {
        float deckR = elite ? 0.41f : 0.35f;
        float railR = elite ? 0.39f : 0.33f;
        u.Rigid("ring", Faceted.Solid(MaterialSlot.Armor, 8, Faceted.Viewer,
            V(0f, 1.18f), V(elite ? 0.24f : 0.20f, 1.18f), V(deckR, 1.30f), V(deckR, 1.37f), V(0f, 1.37f)), Id);
        u.Rigid("ring", Faceted.Band(MaterialSlot.Trim, 8, Faceted.Viewer,
            deckR - 0.02f, deckR + 0.018f, 1.31f, 1.38f), Id);
        u.Rigid("ring", Torus.Of(MaterialSlot.Gunmetal, railR, elite ? 0.044f : 0.032f, 18, 8),
            At(0f, 1.50f, 0f) * view);

        float postR = elite ? 0.038f : 0.034f;
        foreach (float xOff in new[] { 0.14f, 0.33f })
        {
            float zOff = MathF.Sqrt(MathF.Max(0.01f, (railR * railR) - (xOff * xOff))) * 0.92f;
            Symmetry.Pair(u, "ring", Cyl(MaterialSlot.Gunmetal, postR, 0.15f, 8, 0.006f),
                At(xOff, 1.43f, zOff), view);
            Symmetry.Pair(u, "ring", Cyl(MaterialSlot.Gunmetal, postR, 0.15f, 8, 0.006f),
                At(xOff, 1.43f, -zOff), view);
        }

        if (!elite) return;
        Shape bracket = Slab(MaterialSlot.Trim, 0.08f, 0.012f,
            V(0.20f, 1.06f), V(0.26f, 1.06f), V(0.43f, 1.28f), V(0.43f, 1.36f), V(0.22f, 1.24f));
        Symmetry.Pair(u, "ring", bracket, Id, view);
    }

    private static void AttachStarLensCage(UnitBuild u, Matrix4x4 view, bool champion)
    {
        float lensY = 1.64f;
        u.Rigid("crown", Cyl(MaterialSlot.Trim, 0.24f, 0.06f, 8, 0.01f), At(0f, 1.40f, 0f) * view);
        u.Rigid("crown", Ball(MaterialSlot.Energy, 0.12f, 12), At(0f, lensY, 0.01f) * view);
        u.Rigid("crown", Stars.FourPoint(MaterialSlot.Crystal, 0.23f, 0.08f, 0.34f), At(0f, lensY, 0.02f) * view);
        u.Rigid("crown", Stars.FourPoint(MaterialSlot.Energy, 0.15f, 0.09f, 0.30f), At(0f, lensY, 0.03f) * view);

        float cageTopY = champion ? 1.90f : 1.92f;
        Shape cageRib = Tube(MaterialSlot.Trim,
            [new(0.21f, 1.38f, 0f), new(0.30f, lensY, 0f), new(0.19f, cageTopY, 0f)],
            [0.038f, 0.036f, 0.036f], 8);
        Symmetry.Pair(u, "crown", cageRib, Id, view);
        Symmetry.Pair(u, "crown", cageRib, At(0f, 0f, -0.15f), view);
        if (!champion)
        {
            u.Rigid("crown", Faceted.Solid(MaterialSlot.Trim, 8, Faceted.Viewer,
                V(0f, 1.88f), V(0.22f, 1.88f), V(0.16f, 1.96f), V(0f, 1.96f)), Id);
        }
    }

    private static void AttachSpiredLanternRoof(UnitBuild u, Matrix4x4 view)
    {
        // Octagonal spired bronze-and-gold cupola roof crowning the lantern cage + bold solar star finial.
        u.Rigid("crown", Faceted.Band(MaterialSlot.Trim, 8, Faceted.Viewer, 0.18f, 0.37f, 1.88f, 1.94f), Id);
        u.Rigid("crown", Faceted.Solid(MaterialSlot.Armor, 8, Faceted.Viewer,
            V(0f, 1.92f), V(0.35f, 1.92f), V(0.16f, 2.12f), V(0.06f, 2.24f), V(0f, 2.24f)), Id);
        u.Rigid("crown", Faceted.Band(MaterialSlot.Trim, 8, Faceted.Viewer, 0.14f, 0.195f, 2.08f, 2.14f), Id);
        u.Rigid("crown", Cyl(MaterialSlot.Gold, 0.075f, 0.10f, 8, 0.01f), At(0f, 2.26f, 0f) * view);
        u.Rigid("crown", Stars.FourPoint(MaterialSlot.Gold, 0.27f, 0.072f, 0.30f), At(0f, 2.43f, 0f) * view);
        u.Rigid("crown", Stars.FourPoint(MaterialSlot.Energy, 0.16f, 0.082f, 0.28f), At(0f, 2.43f, 0.01f) * view);
    }
}
