using System.Numerics;
using AstralBreach.Art.Units.Profile;
using PixelForge.Palette;
using PixelForge.Sdf;
using PixelForge.Shading;
using static Kit;

/// <summary>
/// Tactician's Guidon (<c>neutral_tactician_standard</c>): a heroic, bilaterally symmetrical Grand Tactical Command
/// Standard and 3D Holo-War-Table on <see cref="StructureRig"/>. A substantial stepped steel-and-brass tactical
/// war-table dais projects a crisp 3D glowing cyan holographic battlefield map (concentric holo-rings and tactical
/// spire markers above a recessed emitter dish), backed by an ornate gilded brass legion mast with sculpted cross-arm
/// flying a rich, layered, pleated slate-and-gold war-banner with a bold brass chevron/starburst emblem and twin
/// hanging gold tassels. Elite adds armored flanking war-table consoles with glowing cyan tactical beacons, a wider
/// layered banner with twin flanking swallow-tail pennant ribbons, and a braced brass cross-bar; Champion elevates it
/// to an Imperial Grand Command Standard with a stepped command citadel dais, bright multi-ring holo-projection,
/// triple-layered ceremonial banner, and an ornate gilded sunburst/laurel-ring command crest finial.
/// </summary>
public static partial class Designs
{
    /// <summary>Builds the Tactician's Guidon structure for the requested tier.</summary>
    private static UnitBuild TacticianStandard(Tier tier)
    {
        bool elite = tier >= Tier.Elite, champion = tier == Tier.Champion;
        float top = champion ? 2.26f : 1.94f;
        var holoRamp = new RampStyle(Steps: 3, ShadowDrop: 0.06f, HighlightLift: 0.12f,
            HueShiftDegrees: 4f, ChromaScale: 1.25f);
        var u = new UnitBuild(new StructureRig(0.40f, 1.56f, top, 0.56f), UnitFaction.Neutral)
            .Standing(ProceduralRig.Idle, 0f)
            .Style(MaterialSlot.Armor, TwoTone.Of("#6e7480", 0.09f, 0.05f))
            .Style(MaterialSlot.Plate, SurfaceStyle.Satin(Rgb.FromHex("#b8b2a2")))
            .Style(MaterialSlot.Trim, SurfaceStyle.Metal(Rgb.FromHex("#e0b048")))
            .Style(MaterialSlot.Cloth, TwoTone.Of("#3e485c", 0.10f, 0.05f))
            .Style(MaterialSlot.Gunmetal, TwoTone.Of("#3a3e46", 0.08f, 0.04f))
            .Style(MaterialSlot.Stone, TwoTone.Of("#565a62", 0.09f, 0.04f))
            .Glow(Rgb.FromHex("#7ac8ff"))
            .Style(MaterialSlot.Energy, new SurfaceStyle(
                PaletteRamp.Create(Rgb.FromHex("#7ac8ff"), holoRamp), 0f, 1f, true))
            .Style(MaterialSlot.Crystal, new SurfaceStyle(
                PaletteRamp.Create(Rgb.FromHex("#a8ecff"), holoRamp), 0f, 1f, true))
            .Backdropped(Rgb.FromHex("#161a22"))
            .Scaled(1.10f * tier.Size());

        Matrix4x4 view = ViewerFrame.On(u, "base", Vector3.Zero);
        AttachWarTableDais(u, view, elite, champion);
        AttachHoloBattlefield(u, view, elite, champion);
        AttachLegionMast(u, view, elite);
        AttachPleatedWarBanner(u, view, elite, champion);
        AttachStandardFinial(u, view, champion);
        return u;
    }

    /// <summary>Attaches the stepped steel-and-brass tactical war-table dais and elite flank consoles.</summary>
    private static void AttachWarTableDais(UnitBuild u, Matrix4x4 view, bool elite, bool champion)
    {
        float r0 = champion ? 0.68f : (elite ? 0.58f : 0.50f);
        float r1 = champion ? 0.52f : (elite ? 0.45f : 0.39f);
        u.Rigid("base", Faceted.Slab(MaterialSlot.Stone, 8, 90f, r0, 0f, 0.14f, 0.02f), view);
        u.Rigid("base", Faceted.Band(MaterialSlot.Trim, 8, 90f, r0 - 0.03f, r0 + 0.015f, 0.09f, 0.145f), view);
        u.Rigid("base", Faceted.Slab(MaterialSlot.Armor, 8, 90f, r1, 0.14f, 0.32f, 0.02f), view);
        u.Rigid("base", Faceted.Band(MaterialSlot.Trim, 8, 90f, r1 - 0.025f, r1 + 0.020f, 0.26f, 0.33f), view);

        // Forward tactical console apron + recessed projector bowl.
        Matrix4x4 tableAt = At(0f, 0.33f, 0.14f) * view;
        u.Rigid("base", Faceted.Slab(MaterialSlot.Armor, 8, 90f, 0.36f, -0.06f, 0.04f, 0.014f), tableAt);
        u.Rigid("base", Faceted.Band(MaterialSlot.Trim, 8, 90f, 0.31f, 0.375f, 0.01f, 0.055f), tableAt);
        u.Rigid("base", Cyl(MaterialSlot.Gunmetal, 0.28f, 0.055f, 16, 0.008f), At(0f, 0.045f, 0f) * tableAt);

        if (elite)
        {
            // Twin armored flanking war-table consoles with glowing cyan tactical beacons.
            Matrix4x4 conAt = At(0.56f, 0f, 0.10f);
            Shape body = Box(MaterialSlot.Armor, 0.22f, 0.36f, 0.26f, 0.016f).Moved(At(0f, 0.18f, 0f));
            Shape trim = Box(MaterialSlot.Trim, 0.24f, 0.055f, 0.28f, 0.010f).Moved(At(0f, 0.35f, 0f));
            Shape screen = Box(MaterialSlot.Energy, 0.14f, 0.09f, 0.06f, 0.006f).Moved(At(0f, 0.25f, 0.12f));
            Shape beacon = Cyl(MaterialSlot.Energy, 0.052f, 0.11f, 10, 0.008f).Moved(At(0f, 0.42f, 0f));
            Symmetry.Pair(u, "base", [body, trim, screen, beacon], conAt, view);
        }

        if (!champion) return;
        AttachCitadelDaisWings(u, view, r0);
    }

    /// <summary>Attaches T3 grand stepped command citadel dais wings and front step.</summary>
    private static void AttachCitadelDaisWings(UnitBuild u, Matrix4x4 view, float r0)
    {
        u.Rigid("base", Box(MaterialSlot.Armor, 0.46f, 0.12f, 0.22f, 0.014f),
            At(0f, 0.06f, r0 * 0.86f) * view);
        u.Rigid("base", Box(MaterialSlot.Trim, 0.48f, 0.045f, 0.24f, 0.008f),
            At(0f, 0.12f, r0 * 0.86f) * view);
        Shape wingPier = Slab(MaterialSlot.Stone, 0.24f, 0.016f,
            V(0.50f, 0f), V(0.78f, 0f), V(0.74f, 0.24f), V(0.52f, 0.42f), V(0.46f, 0.42f));
        Shape pierCap = Slab(MaterialSlot.Trim, 0.26f, 0.010f,
            V(0.68f, 0.22f), V(0.76f, 0.22f), V(0.54f, 0.44f), V(0.46f, 0.44f));
        Symmetry.Pair(u, "base", [wingPier, pierCap], At(0f, 0f, -0.06f), view);
    }

    /// <summary>Projects the 3D glowing cyan holographic battlefield map above the war-table dish.</summary>
    private static void AttachHoloBattlefield(UnitBuild u, Matrix4x4 view, bool elite, bool champion)
    {
        Matrix4x4 holo = Rot(18f, 0f, 0f) * At(0f, 0.40f, 0.16f) * view;
        u.Rigid("base", Cyl(MaterialSlot.Energy, 0.24f, 0.028f, 16, 0.005f), holo);
        u.Rigid("base", Torus.Of(MaterialSlot.Energy, 0.27f, 0.020f, 20, 7), At(0f, 0.05f, 0f) * holo);
        u.Rigid("base", Torus.Of(MaterialSlot.Crystal, 0.16f, 0.018f, 18, 7), At(0f, 0.11f, 0f) * holo);

        // Tactical 3D holographic spire markers rising from the battlefield map.
        float midH = champion ? 0.24f : (elite ? 0.20f : 0.17f);
        u.Rigid("base", Spike(MaterialSlot.Crystal, 0.042f, midH, 6), At(0f, 0.02f, 0f) * holo);
        Symmetry.Pair(u, "base", Spike(MaterialSlot.Energy, 0.032f, 0.13f, 5), At(0.11f, 0.02f, 0.05f), holo);

        if (!champion) return;
        u.Rigid("base", Torus.Of(MaterialSlot.Energy, 0.34f, 0.022f, 22, 8), At(0f, 0.18f, 0f) * holo);
        Symmetry.Pair(u, "base", Spike(MaterialSlot.Crystal, 0.030f, 0.11f, 5), At(0.20f, 0.02f, -0.03f), holo);
    }

    /// <summary>Attaches the gilded brass legion mast, sculpted cross-arm, and elite bracing struts.</summary>
    private static void AttachLegionMast(UnitBuild u, Matrix4x4 view, bool elite)
    {
        u.Rigid("shaft", Cyl(MaterialSlot.Gunmetal, 0.058f, 1.44f, 12, 0.008f), At(0f, 0.98f, -0.14f) * view);
        foreach (float y in new[] { 0.42f, 0.72f, 1.14f, 1.54f, 1.66f })
        {
            u.Rigid("shaft", Cyl(MaterialSlot.Trim, 0.084f, 0.058f, 12, 0.008f), At(0f, y, -0.14f) * view);
        }

        // Sculpted gilded brass cross-arm with upturned finials.
        float armHalf = elite ? 0.56f : 0.44f;
        Shape crossArm = Tube(MaterialSlot.Trim,
            [new(0f, 1.55f, -0.12f), new(armHalf * 0.55f, 1.58f, -0.09f),
             new(armHalf, 1.55f, -0.08f), new(armHalf + 0.06f, 1.63f, -0.08f)],
            [0.044f, 0.038f, 0.034f, 0.024f], 8);
        Symmetry.Pair(u, "shaft", crossArm, Id, view);

        if (!elite) return;
        Shape brace = Tube(MaterialSlot.Trim,
            [new(0.06f, 1.24f, -0.13f), new(armHalf * 0.62f, 1.56f, -0.09f)],
            [0.032f, 0.028f], 7);
        Symmetry.Pair(u, "shaft", brace, Id, view);
    }

    /// <summary>Attaches the layered pleated slate-and-gold war-banner, emblem, tassels, and elite pennants.</summary>
    private static void AttachPleatedWarBanner(UnitBuild u, Matrix4x4 view, bool elite, bool champion)
    {
        float halfW = champion ? 0.42f : (elite ? 0.38f : 0.33f);
        float botY = champion ? 0.74f : 0.78f;

        // Three-dimensional pleated banner layers (forward center fold + angled outer pleat panels + gold border).
        Vector2[] centerFold = [V(-halfW * 0.46f, 1.54f), V(halfW * 0.46f, 1.54f),
            V(halfW * 0.46f, botY + 0.05f), V(0f, botY - 0.08f), V(-halfW * 0.46f, botY + 0.05f)];
        u.Rigid("shaft", Slab(MaterialSlot.Cloth, 0.044f, 0.010f, centerFold), At(0f, 0f, -0.040f) * view);

        Shape sideFold = Slab(MaterialSlot.Cloth, 0.034f, 0.008f,
            V(halfW * 0.42f, 1.54f), V(halfW, 1.54f), V(halfW, botY + 0.02f), V(halfW * 0.42f, botY + 0.08f));
        Shape pleatRib = Box(MaterialSlot.Armor, 0.028f, 1.50f - botY, 0.048f, 0.006f)
            .Moved(At(halfW * 0.45f, (1.52f + botY) * 0.5f, 0f));
        Shape sideEdge = Slab(MaterialSlot.Trim, 0.036f, 0.006f,
            V(halfW - 0.055f, 1.54f), V(halfW + 0.015f, 1.54f),
            V(halfW + 0.015f, botY), V(halfW - 0.055f, botY + 0.04f));
        Shape lowerHem = Slab(MaterialSlot.Trim, 0.042f, 0.006f,
            V(0f, botY - 0.09f), V(halfW + 0.015f, botY + 0.02f),
            V(halfW + 0.015f, botY + 0.075f), V(0f, botY - 0.035f));
        Symmetry.Pair(u, "shaft", [sideFold, pleatRib, sideEdge, lowerHem],
            Rot(0f, -12f, 0f) * At(0f, 0f, -0.068f), view);
        AttachBannerEmblemAndTassels(u, view, elite);
        if (elite) AttachFlankPennants(u, view, champion);
        if (champion) AttachCeremonialLayer(u, view, halfW);
    }

    /// <summary>Attaches the brass chevron/starburst emblem and twin hanging gold tassels.</summary>
    private static void AttachBannerEmblemAndTassels(UnitBuild u, Matrix4x4 view, bool elite)
    {
        Shape chevEmblem = Slab(MaterialSlot.Trim, 0.034f, 0.006f,
            V(-0.22f, 1.24f), V(0f, 1.04f), V(0.22f, 1.24f),
            V(0.22f, 1.15f), V(0f, 0.94f), V(-0.22f, 1.15f));
        u.Rigid("shaft", chevEmblem, At(0f, 0f, -0.030f) * view);
        u.Rigid("shaft", Stars.Rose(MaterialSlot.Trim, 8, 0.145f, 0.032f, 0.72f, 0.42f),
            At(0f, 1.32f, -0.028f) * view);
        u.Rigid("shaft", Stars.FourPoint(MaterialSlot.Plate, 0.095f, 0.036f, 0.36f),
            At(0f, 1.32f, -0.022f) * view);

        float tasX = elite ? 0.53f : 0.41f;
        Shape tassel = Tube(MaterialSlot.Trim, [new(tasX, 1.54f, -0.08f), new(tasX, 1.34f, -0.08f)],
            [0.024f, 0.022f], 6);
        Shape bell = Spike(MaterialSlot.Trim, 0.052f, 0.13f, 8);
        Symmetry.Pair(u, "shaft", tassel, Id, view);
        Symmetry.Pair(u, "shaft", bell, At(tasX, 1.22f, -0.08f), view);
    }

    /// <summary>Attaches twin flanking swallow-tail pennant ribbons suspended from the elite crossbar.</summary>
    private static void AttachFlankPennants(UnitBuild u, Matrix4x4 view, bool champion)
    {
        float pLen = champion ? 0.78f : 0.94f;
        Shape pennant = Slab(MaterialSlot.Cloth, 0.026f, 0.005f,
            V(0.39f, 1.53f), V(0.51f, 1.53f), V(0.51f, pLen), V(0.45f, pLen + 0.09f), V(0.39f, pLen));
        Shape penTrim = Slab(MaterialSlot.Trim, 0.030f, 0.005f,
            V(0.39f, 1.51f), V(0.51f, 1.51f), V(0.51f, 1.55f), V(0.39f, 1.55f));
        Symmetry.Pair(u, "shaft", [pennant, penTrim], At(0f, 0f, -0.07f), view);
    }

    /// <summary>Attaches the T3 third ceremonial banner valance and outer ceremonial trim plates.</summary>
    private static void AttachCeremonialLayer(UnitBuild u, Matrix4x4 view, float halfW)
    {
        Vector2[] valance = [V(-halfW - 0.02f, 1.54f), V(halfW + 0.02f, 1.54f),
            V(halfW - 0.02f, 1.40f), V(0f, 1.46f), V(-halfW + 0.02f, 1.40f)];
        u.Rigid("shaft", Slab(MaterialSlot.Trim, 0.036f, 0.007f, valance), At(0f, 0f, -0.022f) * view);
        u.Rigid("shaft", Box(MaterialSlot.Trim, (halfW * 2f) + 0.08f, 0.055f, 0.048f, 0.008f),
            At(0f, 1.53f, -0.026f) * view);
        Shape outerLayer = Slab(MaterialSlot.Plate, 0.026f, 0.006f,
            V(halfW - 0.02f, 1.52f), V(halfW + 0.10f, 1.52f),
            V(halfW + 0.10f, 0.78f), V(halfW - 0.02f, 0.84f));
        Symmetry.Pair(u, "shaft", outerLayer, At(0f, 0f, -0.095f), view);
    }

    /// <summary>Attaches the T1/T2 brass spearhead finial or T3 Imperial sunburst/laurel-ring crest finial.</summary>
    private static void AttachStandardFinial(UnitBuild u, Matrix4x4 view, bool champion)
    {
        Matrix4x4 top = At(0f, 1.70f, -0.14f) * view;
        if (!champion)
        {
            u.Rigid("crown", Cyl(MaterialSlot.Trim, 0.072f, 0.050f, 10, 0.006f), At(0f, -0.01f, 0f) * top);
            u.Rigid("crown", Slab(MaterialSlot.Trim, 0.046f, 0.008f,
                V(0f, 0.01f), V(0.088f, 0.10f), V(0f, 0.28f), V(-0.088f, 0.10f)), top);
            u.Rigid("crown", Slab(MaterialSlot.Plate, 0.054f, 0.005f,
                V(0f, 0.04f), V(0.032f, 0.11f), V(0f, 0.25f), V(-0.032f, 0.11f)), top);
            return;
        }

        // Ornate gilded laurel-ring & sunburst command crest finial atop the Imperial standard.
        Matrix4x4 crest = At(0f, 0.24f, 0f) * top;
        u.Rigid("crown", Cyl(MaterialSlot.Trim, 0.095f, 0.09f, 10, 0.01f), At(0f, 0.01f, 0f) * top);
        u.Rigid("crown", Torus.Of(MaterialSlot.Trim, 0.23f, 0.036f, 22, 8), Rot(90f, 0f, 0f) * crest);
        foreach (float deg in new[] { 42f, 78f, 114f })
        {
            float a = (90f - deg) * MathF.PI / 180f;
            Shape leaf = Slab(MaterialSlot.Trim, 0.036f, 0.006f,
                V(-0.044f, 0f), V(0.044f, 0f), V(0f, 0.13f));
            Symmetry.Pair(u, "crown", leaf, Matrix4x4.CreateRotationZ(-deg * MathF.PI / 180f)
                * At(0.24f * MathF.Cos(a), 0.24f * MathF.Sin(a), 0f), crest);
        }
        u.Rigid("crown", Stars.Rose(MaterialSlot.Trim, 8, 0.22f, 0.044f, 0.75f, 0.42f), crest);
        u.Rigid("crown", Ball(MaterialSlot.Energy, 0.085f, 10), At(0f, 0f, 0.02f) * crest);
    }
}
