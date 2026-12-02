using System.Numerics;
using AstralBreach.Art.Units.Profile;
using PixelForge.Palette;
using PixelForge.Sdf;
using PixelForge.Shading;
using static Kit;

/// <summary>
/// Repulsor Pylon (<c>kinetic_repulsor_pylon</c>): a Kinetic forcefield emitter pylon on <see cref="StructureRig"/>.
/// A squat hexagonal gunmetal and orange-trim emitter base braced by three symmetric crimson stabilizer fins
/// projects a crisp orange-red energy column from its glowing top emitter lens, carrying three graduated sharp
/// beveled steel-and-crimson chevron plates (<c>^</c>) hovering in a vertical stack. Elite clads the base in
/// bold crimson corner armor plates and thickens the chevron slabs; Champion crowns the stack with a fourth
/// towering orange-edged apex chevron and a brighter central emitter beam.
/// </summary>
public static partial class Designs
{
    private static UnitBuild RepulsorPylon(Tier tier)
    {
        bool elite = tier >= Tier.Elite, champion = tier == Tier.Champion;
        float top = champion ? 1.94f : 1.44f;
        var glow = new RampStyle(Steps: 3, ShadowDrop: 0.05f, HighlightLift: 0.05f,
            HueShiftDegrees: 6f, ChromaScale: 1.30f);
        var u = new UnitBuild(new StructureRig(0.42f, 1.38f, top, 0.55f), UnitFaction.Kinetic)
            .Standing(ProceduralRig.Idle, 0f)
            .Style(MaterialSlot.Armor, TwoTone.Of("#a8423e", 0.09f, 0.05f))
            .Style(MaterialSlot.Plate, SurfaceStyle.Satin(Rgb.FromHex("#c8ccd4")))
            .Style(MaterialSlot.Trim, SurfaceStyle.Metal(Rgb.FromHex("#ee9a3a")))
            .Style(MaterialSlot.Gunmetal, TwoTone.Of("#484c58", 0.08f, 0.05f))
            .Glow(Rgb.FromHex("#ff6a3a"))
            .Style(MaterialSlot.Energy, new SurfaceStyle(
                PaletteRamp.Create(Rgb.FromHex("#ff5c24"), glow), 0f, 1f, true))
            .Backdropped(Rgb.FromHex("#2c1416"))
            .Scaled(1.0f * tier.Size());

        Matrix4x4 view = ViewerFrame.On(u, "base", Vector3.Zero);
        AttachEmitterBase(u, view, elite);
        AttachRepulsorStack(u, view, elite, champion);
        return u;
    }

    private static void AttachEmitterBase(UnitBuild u, Matrix4x4 view, bool elite)
    {
        float f = Faceted.Viewer;
        u.Rigid("base", Faceted.Slab(MaterialSlot.Gunmetal, 6, f, 0.44f, 0f, 0.24f, 0.024f), Id);
        u.Rigid("base", Faceted.Slab(MaterialSlot.Gunmetal, 6, f, 0.35f, 0.23f, 0.39f, 0.020f), Id);
        u.Rigid("base", Faceted.Band(MaterialSlot.Trim, 6, f, 0.32f, 0.368f, 0.27f, 0.34f), Id);
        u.Rigid("base", Box(MaterialSlot.Trim, 0.18f, 0.06f, 0.07f, 0.008f), At(0f, 0.13f, 0.38f) * view);

        // Three symmetric crimson stabilizer fins (2 front-flank via Symmetry.Pair + 1 rear).
        float finReach = elite ? 0.62f : 0.54f;
        float finH = elite ? 0.36f : 0.30f;
        Shape fin = Slab(MaterialSlot.Armor, elite ? 0.10f : 0.08f, 0.010f,
            V(0.28f, 0f), V(finReach, 0f), V(finReach - 0.04f, 0.12f), V(0.32f, finH), V(0.24f, finH));
        Shape finEdge = Slab(MaterialSlot.Trim, elite ? 0.11f : 0.088f, 0.006f,
            V(finReach - 0.06f, 0.11f), V(finReach - 0.02f, 0.11f), V(0.34f, finH + 0.01f), V(0.29f, finH + 0.01f));
        Symmetry.Pair(u, "base", fin, Rot(0f, -24f, 0f), view);
        Symmetry.Pair(u, "base", finEdge, Rot(0f, -24f, 0f), view);
        u.Rigid("base", fin, Rot(0f, 90f, 0f) * view);

        // Glowing central emitter lens on top of the hexagonal base.
        u.Rigid("base", Cyl(MaterialSlot.Gunmetal, 0.23f, 0.06f, 12, 0.01f), At(0f, 0.40f, 0f) * view);
        u.Rigid("base", Cyl(MaterialSlot.Energy, 0.18f, 0.055f, 12, 0.008f), At(0f, 0.43f, 0f) * view);

        if (!elite) return;
        Shape cornerPlate = Slab(MaterialSlot.Armor, 0.24f, 0.016f,
            V(0.32f, 0.02f), V(0.55f, 0.02f), V(0.51f, 0.24f), V(0.36f, 0.41f), V(0.28f, 0.41f));
        Shape cornerStripe = Box(MaterialSlot.Trim, 0.14f, 0.06f, 0.06f, 0.008f);
        Symmetry.Pair(u, "base", cornerPlate, At(0f, 0f, 0.14f), view);
        Symmetry.Pair(u, "base", cornerStripe, At(0.43f, 0.14f, 0.25f), view);
        u.Rigid("base", Box(MaterialSlot.Armor, 0.34f, 0.18f, 0.16f, 0.014f), At(0f, 0.10f, 0.41f) * view);
    }

    private static void AttachRepulsorStack(UnitBuild u, Matrix4x4 view, bool elite, bool champion)
    {
        float beamTop = champion ? 1.66f : 1.24f;
        float beamR = champion ? 0.062f : (elite ? 0.050f : 0.044f);
        u.Rigid("shaft", Tube(MaterialSlot.Energy,
            [new(0f, 0.43f, -0.02f), new(0f, beamTop, -0.02f)],
            [beamR * 1.15f, beamR * 0.90f], 10), view);

        float thick = elite ? 1.16f : 1.0f;
        float depth = elite ? 0.17f : 0.13f;
        (float y, float w, float h)[] chevrons =
        [
            (0.56f, 0.40f * thick, 0.23f * thick),
            (0.86f, 0.32f * thick, 0.21f * thick),
            (1.14f, 0.24f * thick, 0.19f * thick),
        ];
        foreach (var (y, w, h) in chevrons)
        {
            AttachChevronPlate(u, view, y, w, h, depth, isApex: false);
        }

        if (!champion) return;
        AttachChevronPlate(u, view, 1.44f, 0.30f, 0.40f, 0.16f, isApex: true);
    }

    private static void AttachChevronPlate(
        UnitBuild u, Matrix4x4 view, float y, float w, float h, float depth, bool isApex)
    {
        float rise = h * 0.60f;
        Shape steel = Slab(MaterialSlot.Plate, depth, 0.008f,
            V(-w, -0.08f), V(-w + 0.09f, -0.10f), V(0f, rise), V(w - 0.09f, -0.10f),
            V(w, -0.08f), V(w * 0.86f, h * 0.14f), V(0f, h), V(-w * 0.86f, h * 0.14f));
        Shape crimsonUnder = Slab(MaterialSlot.Armor, depth * 0.86f, 0.008f,
            V(-w * 0.84f, -0.105f), V(-w * 0.68f, -0.12f), V(0f, rise - 0.05f),
            V(w * 0.68f, -0.12f), V(w * 0.84f, -0.105f), V(0f, h * 0.62f));
        Shape glowEdge = Slab(MaterialSlot.Energy, depth * 0.56f, 0.006f,
            V(-w * 0.56f, -0.11f), V(0f, rise - 0.075f), V(w * 0.56f, -0.11f),
            V(0f, rise - 0.025f));

        Matrix4x4 at = At(0f, y, 0.02f) * view;
        u.Rigid("shaft", steel, at);
        u.Rigid("shaft", crimsonUnder, At(0f, -0.010f, 0f) * at);
        u.Rigid("shaft", glowEdge, At(0f, -0.014f, 0.018f) * at);

        if (!isApex) return;
        Shape orangeRim = Slab(MaterialSlot.Trim, depth * 0.72f, 0.008f,
            V(-w - 0.04f, -0.08f), V(-w + 0.05f, -0.09f), V(0f, rise + 0.05f), V(w - 0.05f, -0.09f),
            V(w + 0.04f, -0.08f), V(w * 0.88f, h * 0.18f), V(0f, h + 0.07f), V(-w * 0.88f, h * 0.18f));
        u.Rigid("crown", orangeRim, At(0f, 0f, -0.042f) * at);
    }
}
