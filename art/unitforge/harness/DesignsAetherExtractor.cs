using System.Numerics;
using AstralBreach.Art.Units.Profile;
using PixelForge.Palette;
using PixelForge.Sdf;
using PixelForge.Shading;
using static Kit;

/// <summary>
/// Aether Extractor (<c>aether_extractor</c>): an Aegis drill derrick and aether condenser structure. A heavy square
/// gunmetal outrigger platform on four gold-chevroned stabilizer feet frames a tapered cobalt-blue open lattice derrick
/// over a vertical central piston drill sunk into the ground, with a tall glowing cyan coiled aether tank bolted
/// cleanly to its right flank and a gold pulley wheel plus cyan beacon lamp at the crown. Elite bolts cobalt-and-white
/// blast shields around the derrick base, adds protective side cage bars and a collar around the tank, and thickens
/// the hydraulic drill collar; Champion replaces the pulley cap with a tall hardlight funnel spire encircled by
/// glowing floating condenser rings.
/// </summary>
public static partial class Designs
{
    private static UnitBuild AetherExtractor(Tier tier)
    {
        bool elite = tier >= Tier.Elite, champion = tier == Tier.Champion;
        var coil = new RampStyle(Steps: 5, ShadowDrop: 0.16f, HighlightLift: 0.10f, HueShiftDegrees: 6f,
            ChromaScale: 1.25f);
        var u = new UnitBuild(new StructureRig(0.24f, 1.38f, 2.16f, 0.55f), UnitFaction.Aegis)
            .Standing("Idle", 0f)
            .Style(MaterialSlot.Armor, TwoTone.Of("#5f86b0", 0.10f, 0.06f))
            .Style(MaterialSlot.Plate, TwoTone.Of("#cfd8e2", 0.11f, 0.05f))
            .Style(MaterialSlot.Trim, TwoTone.Of("#d8a948", 0.11f, 0.05f))
            .Style(MaterialSlot.Gunmetal, TwoTone.Of("#4a5262", 0.09f, 0.05f))
            .Style(MaterialSlot.Abyss, SurfaceStyle.Matte(Rgb.FromHex("#0e1824")))
            .Style(MaterialSlot.Crystal, new SurfaceStyle(PaletteRamp.Create(Rgb.FromHex("#44e8fa"), coil), 0f, 1f,
                true))
            .Style(MaterialSlot.Stone, Hardlight.Style)
            .Scaled(1.0f * tier.Size());

        Matrix4x4 view = ViewerFrame.On(u, "base", Vector3.Zero);
        ExtractorPlatform(u, view, elite);
        ExtractorDrill(u, view, elite);
        ExtractorDerrick(u, view, elite);
        ExtractorTank(u, view, elite);
        ExtractorCrown(u, view, champion);
        return u;
    }

    private static void ExtractorPlatform(UnitBuild u, Matrix4x4 view, bool elite)
    {
        u.Rigid("base", Box(MaterialSlot.Gunmetal, 0.48f, 0.14f, 0.44f, 0.018f), At(0f, 0.16f, 0f) * view);
        u.Rigid("base", Box(MaterialSlot.Trim, 0.50f, 0.045f, 0.46f, 0.008f), At(0f, 0.21f, 0f) * view);

        float footX = elite ? 0.45f : 0.40f, footZ = elite ? 0.27f : 0.24f;
        float padW = elite ? 0.20f : 0.15f;
        foreach (float sz in new[] { 1f, -1f })
        {
            Shape leg = Tube(MaterialSlot.Gunmetal,
                [new(0.19f, 0.20f, sz * 0.12f), new(footX, 0.05f, sz * footZ)], elite ? 0.052f : 0.042f, 8);
            Shape pad = Box(MaterialSlot.Gunmetal, padW, elite ? 0.085f : 0.058f, padW * 0.9f, 0.012f);
            Shape chevron = Box(MaterialSlot.Trim, padW * 0.72f, 0.045f, padW * 0.68f, 0.008f);
            Symmetry.Pair(u, "base", leg, Id, view);
            Symmetry.Pair(u, "base", pad, At(footX, 0.04f, sz * footZ), view);
            Symmetry.Pair(u, "base", chevron, At(footX * 0.82f, 0.11f, sz * footZ * 0.82f), view);
        }
    }

    private static void ExtractorDrill(UnitBuild u, Matrix4x4 view, bool elite)
    {
        // Unobstructed vertical piston drill column with crisp white/gold hydraulic collars.
        u.Rigid("shaft", Cyl(MaterialSlot.Gunmetal, 0.068f, 1.16f, 14, 0.008f), At(0f, 0.74f, 0f) * view);
        u.Rigid("shaft", Shape.Lathe(MaterialSlot.Gunmetal,
            [V(0f, 0f), V(0.048f, 0.04f), V(0.110f, 0.24f), V(0.088f, 0.26f), V(0f, 0.26f)], 12), view);
        u.Rigid("shaft", Cyl(MaterialSlot.Plate, elite ? 0.138f : 0.112f, elite ? 0.16f : 0.13f, 14, 0.012f),
            At(0f, 0.44f, 0f) * view);
        u.Rigid("shaft", Cyl(MaterialSlot.Trim, elite ? 0.148f : 0.120f, 0.045f, 14, 0.008f),
            At(0f, 0.52f, 0f) * view);
        u.Rigid("shaft", Cyl(MaterialSlot.Plate, 0.095f, 0.14f, 14, 0.010f), At(0f, 0.96f, 0f) * view);
    }

    private static void ExtractorDerrick(UnitBuild u, Matrix4x4 view, bool elite)
    {
        float r0X = 0.24f, r1X = 0.125f, r0Z = 0.18f, r1Z = 0.10f;
        foreach (float sz in new[] { 1f, -1f })
        {
            Shape rail = Tube(MaterialSlot.Armor, [new(r0X, 0.20f, sz * r0Z), new(r1X, 1.38f, sz * r1Z)],
                [0.042f, 0.034f], 8);
            Symmetry.Pair(u, "shaft", rail, Id, view);
        }
        // Clean horizontal collars framing the open derrick interior with zero crisscross struts.
        foreach (float t in new[] { 0.36f, 0.68f, 0.96f })
        {
            float y = float.Lerp(0.20f, 1.38f, t);
            float w = (float.Lerp(r0X, r1X, t) * 2f) + 0.05f;
            float d = (float.Lerp(r0Z, r1Z, t) * 2f) + 0.05f;
            u.Rigid("shaft", Box(MaterialSlot.Armor, w, 0.064f, d, 0.010f), At(0f, y, 0f) * view);
        }
        if (!elite) return;
        Shape shield = Box(MaterialSlot.Armor, 0.20f, 0.36f, 0.068f, 0.012f);
        Shape plate = Box(MaterialSlot.Plate, 0.12f, 0.24f, 0.036f, 0.008f);
        Symmetry.Pair(u, "shaft", shield, Rot(0f, -24f, 0f) * At(0.20f, 0.41f, 0.16f), view);
        Symmetry.Pair(u, "shaft", plate, Rot(0f, -24f, 0f) * At(0.20f, 0.41f, 0.194f), view);
        u.Rigid("shaft", Box(MaterialSlot.Armor, 0.26f, 0.34f, 0.065f, 0.012f), At(0f, 0.41f, 0.21f) * view);
    }

    private static void ExtractorTank(UnitBuild u, Matrix4x4 view, bool elite)
    {
        Matrix4x4 tankAt = At(0.39f, 0.33f, 0.08f) * view;
        const float h = 0.70f, capH = 0.095f;
        float r = elite ? 0.156f : 0.145f;
        u.Rigid("shaft", Box(MaterialSlot.Gunmetal, 0.30f, 0.075f, 0.12f, 0.008f), At(-0.15f, 0.14f, -0.02f) * tankAt);
        u.Rigid("shaft", Box(MaterialSlot.Gunmetal, 0.30f, 0.075f, 0.12f, 0.008f),
            At(-0.15f, h - 0.14f, -0.02f) * tankAt);
        u.Rigid("shaft", Cyl(MaterialSlot.Plate, r * 1.14f, capH, 14, 0.012f), At(0f, capH * 0.5f, 0f) * tankAt);
        u.Rigid("shaft", Cyl(MaterialSlot.Plate, r * 1.14f, capH, 14, 0.012f), At(0f, h - (capH * 0.5f), 0f) * tankAt);
        u.Rigid("shaft", Cyl(MaterialSlot.Abyss, r * 0.64f, h - capH, 12, 0.004f), At(0f, h * 0.5f, 0f) * tankAt);
        const int pts = 25;
        Vector3[] helix =
        [
            .. Enumerable.Range(0, pts).Select(i =>
            {
                float t = i / (pts - 1f), a = t * 3.2f * MathF.Tau;
                return new Vector3(MathF.Cos(a) * r * 0.78f, capH + (t * (h - (2f * capH))), MathF.Sin(a) * r * 0.78f);
            }),
        ];
        u.Rigid("shaft", Tube(MaterialSlot.Crystal, helix, 0.032f, 7), tankAt);
        if (elite) ExtractorTankCage(u, tankAt, r, h, capH);
    }

    private static void ExtractorTankCage(UnitBuild u, Matrix4x4 tankAt, float r, float h, float capH)
    {
        foreach (float deg in new[] { 0f, 180f, 270f })
        {
            float a = deg * MathF.PI / 180f, cr = r * 1.28f;
            Vector3 p0 = new(MathF.Cos(a) * cr, capH * 0.6f, MathF.Sin(a) * cr);
            u.Rigid("shaft", Tube(MaterialSlot.Gunmetal, [p0, p0 with { Y = h - (capH * 0.6f) }], 0.032f, 6), tankAt);
        }
        u.Rigid("shaft", Cyl(MaterialSlot.Armor, r * 1.26f, 0.065f, 14, 0.008f), At(0f, capH + 0.015f, 0f) * tankAt);
        u.Rigid("shaft", Cyl(MaterialSlot.Armor, r * 1.26f, 0.065f, 14, 0.008f),
            At(0f, h - capH - 0.015f, 0f) * tankAt);
    }

    private static void ExtractorCrown(UnitBuild u, Matrix4x4 view, bool champion)
    {
        Matrix4x4 top = At(0f, 1.38f, 0f) * view;
        u.Rigid("crown", Box(MaterialSlot.Gunmetal, 0.25f, 0.08f, 0.21f, 0.01f), At(0f, 0.04f, 0f) * top);
        if (!champion)
        {
            u.Rigid("crown", Torus.Of(MaterialSlot.Trim, 0.125f, 0.036f, 18, 8),
                Rot(90f, 0f, 0f) * At(0f, 0.18f, 0f) * top);
            u.Rigid("crown", Cyl(MaterialSlot.Gunmetal, 0.045f, 0.18f, 8, 0.006f),
                Rot(90f, 0f, 0f) * At(0f, 0.18f, 0f) * top);
            u.Rigid("crown", Cyl(MaterialSlot.Plate, 0.075f, 0.05f, 10, 0.008f), At(0f, 0.31f, 0f) * top);
            u.Rigid("crown", Ball(MaterialSlot.Energy, 0.072f, 10), At(0f, 0.39f, 0f) * top);
            return;
        }
        // Tall hardlight funnel spire + two floating glowing condenser rings around its upper shaft.
        u.Rigid("crown", Faceted.Solid(MaterialSlot.Trim, 6, Faceted.Viewer,
            V(0f, 0.04f), V(0.16f, 0.04f), V(0.19f, 0.14f), V(0f, 0.14f)), top);
        u.Rigid("crown", Faceted.Solid(MaterialSlot.Stone, 6, Faceted.Viewer,
            V(0f, 0.12f), V(0.15f, 0.12f), V(0.30f, 0.32f), V(0.08f, 0.35f), V(0.055f, 0.80f), V(0f, 0.84f)), top);
        u.Rigid("crown", Faceted.Band(MaterialSlot.Energy, 6, Faceted.Viewer, 0.24f, 0.305f, 0.30f, 0.34f), top);
        u.Rigid("crown", Faceted.Band(MaterialSlot.Energy, 6, Faceted.Viewer, 0.195f, 0.250f, 0.49f, 0.54f), top);
        u.Rigid("crown", Faceted.Band(MaterialSlot.Energy, 6, Faceted.Viewer, 0.145f, 0.195f, 0.67f, 0.715f), top);
        u.Rigid("crown", Ball(MaterialSlot.Energy, 0.068f, 10), At(0f, 0.86f, 0f) * top);
    }
}
