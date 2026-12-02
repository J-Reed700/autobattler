using System.Numerics;
using AstralBreach.Art.Units.Profile;
using PixelForge.Palette;
using PixelForge.Sdf;
using PixelForge.Shading;
using static Kit;
using static MutedStyles;

/// <summary>
/// Tesla Pylon (<c>enemy_forge_tesla_pylon</c>): a symmetrical Forge/Flux static arc pylon on
/// <see cref="StructureRig"/> built in <see cref="ViewerFrame"/> using <c>90f</c> facing on every
/// <see cref="Faceted"/> primitive for crisp bilateral symmetry. A heavy bolted blackened-iron octagonal base
/// braced by symmetric industrial anvil-buttresses supports twin iron frame stanchions around a thick
/// copper-wound induction column, crowned by a broad gleaming copper-and-cyan Tesla toroid coil, flanking
/// discharge spheres, and jagged Flux-cyan lightning arcs. Elite armours the base and piers in heavy iron
/// blast shields and adds a second stepped copper-and-cyan toroid coil; Champion raises a towering apex
/// electrode spire encircled by a giant glowing Tesla discharge ring and outrigger capacitor arcs.
/// </summary>
public static partial class Designs
{
    private static UnitBuild ForgeTeslaPylon(Tier tier)
    {
        bool elite = tier >= Tier.Elite, champion = tier == Tier.Champion;
        float top = champion ? 2.44f : 1.82f;
        var fluxGlow = new RampStyle(Steps: 2, ShadowDrop: 0.03f, HighlightLift: 0.02f,
            HueShiftDegrees: 4f, ChromaScale: 1.25f);
        var u = new UnitBuild(new StructureRig(0.34f, 1.26f, top, 0.55f), UnitFaction.Forge)
            .Standing(ProceduralRig.Idle, 0f)
            .Glow(Rgb.FromHex("#4ee8ff"))
            .Style(MaterialSlot.Plate, TwoTone.Of("#585458", 0.09f, 0.05f))
            .Style(MaterialSlot.Gunmetal, TwoTone.Of("#343034", 0.08f, 0.05f))
            .Style(MaterialSlot.Stone, TwoTone.Of("#464044", 0.09f, 0.04f))
            .Style(MaterialSlot.Armor, TwoTone.Of("#b86234", 0.10f, 0.06f))
            .Style(MaterialSlot.Trim, TwoTone.Of("#d87d42", 0.09f, 0.06f))
            .Style(MaterialSlot.Gold, Dulled("#e0a448", 0.12f))
            .Style(MaterialSlot.Energy, new SurfaceStyle(
                PaletteRamp.Create(Rgb.FromHex("#4ee8ff"), fluxGlow), 0f, 1f, true))
            .Backdropped(Rgb.FromHex("#16202a"))
            .Scaled(1.06f * tier.Size());

        Matrix4x4 view = ViewerFrame.On(u, "base", Vector3.Zero);
        TeslaBase(u, view, elite);
        TeslaColumnAndFrame(u, view, elite);
        TeslaCoilCrown(u, view, elite, champion);
        if (champion) TeslaApexSpire(u, view);
        return u;
    }

    private static void TeslaBase(UnitBuild u, Matrix4x4 view, bool elite)
    {
        float r0 = elite ? 0.52f : 0.45f, r1 = elite ? 0.40f : 0.34f;
        u.Rigid("base", Faceted.Slab(MaterialSlot.Stone, 8, 90f, r0, 0f, 0.16f, 0.020f), view);
        u.Rigid("base", Faceted.Band(MaterialSlot.Plate, 8, 90f, r0 - 0.04f, r0 + 0.015f, 0.04f, 0.14f), view);
        u.Rigid("base", Faceted.Slab(MaterialSlot.Gunmetal, 8, 90f, r1, 0.15f, 0.34f, 0.018f), view);
        u.Rigid("base", Faceted.Band(MaterialSlot.Trim, 8, 90f, r1 - 0.02f, r1 + 0.025f, 0.25f, 0.32f), view);

        float footX = elite ? 0.54f : 0.46f;
        Shape leg = Slab(MaterialSlot.Plate, 0.14f, 0.014f,
            V(0.24f, 0f), V(footX, 0f), V(footX - 0.04f, 0.18f), V(0.30f, 0.44f), V(0.20f, 0.44f));
        Shape copperBolt = Box(MaterialSlot.Trim, 0.10f, 0.08f, 0.16f, 0.008f);
        Symmetry.Pair(u, "base", leg, Id, view);
        Symmetry.Pair(u, "base", copperBolt, At(footX - 0.10f, 0.10f, 0f), view);

        if (!elite) return;
        Shape shield = Slab(MaterialSlot.Gunmetal, 0.24f, 0.016f,
            V(0.28f, 0.04f), V(0.58f, 0.04f), V(0.52f, 0.32f), V(0.32f, 0.54f), V(0.22f, 0.54f));
        Symmetry.Pair(u, "base", shield, At(0f, 0f, 0.06f), view);
        u.Rigid("base", Box(MaterialSlot.Plate, 0.32f, 0.24f, 0.18f, 0.016f), At(0f, 0.14f, 0.36f) * view);
        u.Rigid("base", Box(MaterialSlot.Energy, 0.16f, 0.10f, 0.06f, 0.006f), At(0f, 0.16f, 0.43f) * view);
    }

    private static void TeslaColumnAndFrame(UnitBuild u, Matrix4x4 view, bool elite)
    {
        float colR = elite ? 0.185f : 0.160f;
        u.Rigid("shaft", Faceted.Solid(MaterialSlot.Gunmetal, 8, 90f,
            V(0f, 0.32f), V(colR * 1.12f, 0.32f), V(colR * 0.94f, 1.24f), V(0f, 1.24f)), view);

        // Three stepped copper-wound induction drum coils with cleanly separated glowing cyan discs.
        foreach (float t in new[] { 0.24f, 0.54f, 0.84f })
        {
            float y = float.Lerp(0.36f, 1.18f, t);
            float r = float.Lerp(colR * 1.40f, colR * 1.20f, t);
            u.Rigid("shaft", Faceted.Band(MaterialSlot.Armor, 12, 90f, colR * 0.86f, r, y - 0.068f, y - 0.018f),
                view);
            u.Rigid("shaft", Faceted.Band(MaterialSlot.Energy, 12, 90f, colR * 0.86f, r + 0.016f,
                y - 0.018f, y + 0.022f), view);
            u.Rigid("shaft", Faceted.Band(MaterialSlot.Trim, 12, 90f, colR * 0.86f, r, y + 0.022f, y + 0.070f),
                view);
        }

        float railX = elite ? 0.31f : 0.26f;
        Shape rail = Box(MaterialSlot.Plate, elite ? 0.095f : 0.078f, 0.92f, 0.11f, 0.012f);
        Shape brace = Box(MaterialSlot.Gunmetal, 0.13f, 0.07f, 0.13f, 0.008f);
        Symmetry.Pair(u, "shaft", rail, At(railX, 0.78f, 0f), view);
        Symmetry.Pair(u, "shaft", brace, At(railX, 0.58f, 0f), view);
        Symmetry.Pair(u, "shaft", brace, At(railX, 0.98f, 0f), view);
    }

    private static void TeslaCoilCrown(UnitBuild u, Matrix4x4 view, bool elite, bool champion)
    {
        float toroidY = elite ? 1.44f : 1.34f, toroidR = elite ? 0.44f : 0.38f;
        if (elite)
        {
            u.Rigid("crown", Faceted.Band(MaterialSlot.Armor, 20, 90f, 0.18f, 0.36f, 1.18f, 1.24f), view);
            u.Rigid("crown", Faceted.Band(MaterialSlot.Energy, 20, 90f, 0.18f, 0.38f, 1.24f, 1.29f), view);
            u.Rigid("crown", Faceted.Band(MaterialSlot.Trim, 20, 90f, 0.18f, 0.35f, 1.29f, 1.33f), view);
        }
        u.Rigid("crown", Faceted.Band(MaterialSlot.Trim, 24, 90f, 0.16f, toroidR, toroidY + 0.015f, toroidY + 0.085f),
            view);
        u.Rigid("crown", Faceted.Band(MaterialSlot.Energy, 24, 90f, 0.16f, toroidR + 0.032f,
            toroidY - 0.045f, toroidY + 0.015f), view);
        u.Rigid("crown", Faceted.Band(MaterialSlot.Armor, 24, 90f, 0.16f, toroidR - 0.01f,
            toroidY - 0.095f, toroidY - 0.045f), view);
        u.Rigid("crown", Faceted.Slab(MaterialSlot.Plate, 8, 90f, 0.20f, toroidY - 0.11f, toroidY + 0.12f, 0.015f),
            view);
        float orbX = toroidR + 0.11f, orbY = toroidY + 0.13f;
        Symmetry.Pair(u, "crown", Tube(MaterialSlot.Plate,
            [new(0.18f, toroidY, 0f), new(orbX, orbY - 0.02f, 0f)], [0.044f, 0.036f], 7), Id, view);
        Symmetry.Pair(u, "crown", Ball(MaterialSlot.Trim, 0.078f, 10), At(orbX, orbY, 0f), view);
        Symmetry.Pair(u, "crown", Ball(MaterialSlot.Energy, 0.056f, 8), At(orbX, orbY + 0.04f, 0.02f), view);
        if (champion) return;
        float tipY = toroidY + 0.33f;
        u.Rigid("crown", Cyl(MaterialSlot.Trim, 0.072f, 0.24f, 10, 0.01f), At(0f, toroidY + 0.18f, 0f) * view);
        u.Rigid("crown", Ball(MaterialSlot.Energy, 0.092f, 12), At(0f, tipY, 0f) * view);
        Symmetry.Pair(u, "crown", TeslaArc(new(orbX, orbY + 0.04f, 0f), new(0f, tipY, 0f)), Id, view);
    }

    private static void TeslaApexSpire(UnitBuild u, Matrix4x4 view)
    {
        const float crownY = 2.00f;
        u.Rigid("crown", Faceted.Solid(MaterialSlot.Plate, 8, 90f,
            V(0f, 1.54f), V(0.14f, 1.54f), V(0.09f, 1.98f), V(0f, 1.98f)), view);
        u.Rigid("crown", Faceted.Band(MaterialSlot.Trim, 8, 90f, 0.09f, 0.16f, 1.72f, 1.80f), view);
        u.Rigid("crown", Ball(MaterialSlot.Energy, 0.115f, 12), At(0f, crownY + 0.06f, 0f) * view);
        u.Rigid("crown", Spike(MaterialSlot.Trim, 0.048f, 0.22f, 6), At(0f, crownY + 0.14f, 0f) * view);

        Matrix4x4 haloAt = Rot(90f, 0f, 0f) * At(0f, crownY, -0.02f) * view;
        u.Rigid("crown", Faceted.Band(MaterialSlot.Trim, 28, 90f, 0.24f, 0.30f, -0.022f, 0.022f), haloAt);
        u.Rigid("crown", Faceted.Band(MaterialSlot.Energy, 28, 90f, 0.36f, 0.42f, -0.020f, 0.020f), haloAt);

        Symmetry.Pair(u, "crown", Box(MaterialSlot.Trim, 0.34f, 0.048f, 0.044f, 0.008f),
            At(0.20f, crownY, 0f), view);
        Symmetry.Pair(u, "crown", Ball(MaterialSlot.Energy, 0.068f, 10), At(0.41f, crownY, 0f), view);
        Symmetry.Pair(u, "crown", TeslaArc(new(0.55f, 1.57f, 0f), new(0.41f, crownY, 0f)), Id, view);
        Symmetry.Pair(u, "crown", TeslaArc(new(0.41f, crownY, 0f), new(0f, crownY + 0.06f, 0f)), Id, view);
    }

    private static Shape TeslaArc(Vector3 from, Vector3 to)
    {
        Vector3 midA = Vector3.Lerp(from, to, 0.34f) + new Vector3(-0.04f, 0.09f, 0.02f);
        Vector3 midB = Vector3.Lerp(from, to, 0.66f) + new Vector3(0.04f, -0.01f, 0.02f);
        return Tube(MaterialSlot.Energy, [from, midA, midB, to], [0.024f, 0.032f, 0.032f, 0.024f], 6);
    }
}
