using System.Numerics;
using AstralBreach.Art.Units.Profile;
using PixelForge.Palette;
using PixelForge.Sdf;
using PixelForge.Shading;
using static Kit;

/// <summary>
/// Slipstream Beacon (<c>kinetic_slipstream_beacon</c>): a bilaterally symmetrical Kinetic/Chrono high-velocity
/// slipstream pylon on <see cref="StructureRig"/>. A crimson-and-steel aerodynamic lattice spire rises from a
/// sturdy chevron base with runway glow and vertical speed chevrons, flanked by twin symmetrical swept aerodynamic
/// turbine wings and glowing cyan/orange slipstream intake rings, crowned by a beacon lantern and steel anemometer.
/// Elite adds an armored aero-cowling collar, wider swept turbine wings with podded intakes, and dual glowing
/// slipstream rings; Champion adds upper stabilizer winglets, a glowing slipstream halo/chevron crown, and an
/// enlarged beacon lantern.
/// </summary>
public static partial class Designs
{
    /// <summary>Builds the Slipstream Beacon structure for the requested tier.</summary>
    private static UnitBuild SlipstreamBeacon(Tier tier)
    {
        bool elite = tier >= Tier.Elite, champion = tier == Tier.Champion;
        float top = champion ? 2.18f : 1.88f;
        var orangeRamp = new RampStyle(Steps: 3, ShadowDrop: 0.05f, HighlightLift: 0.06f,
            HueShiftDegrees: 6f, ChromaScale: 1.30f);
        var cyanRamp = new RampStyle(Steps: 4, ShadowDrop: 0.08f, HighlightLift: 0.14f,
            HueShiftDegrees: 6f, ChromaScale: 1.25f);
        var u = new UnitBuild(new StructureRig(0.32f, 1.48f, top, 0.56f), UnitFaction.Kinetic)
            .Standing(ProceduralRig.Idle, 0f)
            .Style(MaterialSlot.Armor, TwoTone.Of("#a8423e", 0.09f, 0.05f))
            .Style(MaterialSlot.Plate, SurfaceStyle.Satin(Rgb.FromHex("#c8ccd4")))
            .Style(MaterialSlot.Trim, SurfaceStyle.Metal(Rgb.FromHex("#ee9a3a")))
            .Style(MaterialSlot.Cloth, TwoTone.Of("#3a3c48", 0.07f, 0.04f))
            .Style(MaterialSlot.Gunmetal, TwoTone.Of("#484c58", 0.08f, 0.05f))
            .Glow(Rgb.FromHex("#ff6a3a"))
            .Style(MaterialSlot.Energy, new SurfaceStyle(
                PaletteRamp.Create(Rgb.FromHex("#ff6a3a"), orangeRamp), 0f, 1f, true))
            .Style(MaterialSlot.Crystal, new SurfaceStyle(
                PaletteRamp.Create(Rgb.FromHex("#5fffd0"), cyanRamp), 0f, 1f, true))
            .Backdropped(Rgb.FromHex("#2c1416"))
            .Scaled(1.12f * tier.Size());

        Matrix4x4 view = ViewerFrame.On(u, "base", Vector3.Zero);
        AttachSlipstreamBase(u, view, elite);
        AttachSlipstreamSpire(u, view, elite);
        AttachSlipstreamWings(u, view, elite, champion);
        AttachSlipstreamCrown(u, view, elite, champion);
        return u;
    }

    /// <summary>Attaches the sturdy octagonal chevron base, stabilizer skids, and runway glow.</summary>
    private static void AttachSlipstreamBase(UnitBuild u, Matrix4x4 view, bool elite)
    {
        float r0 = elite ? 0.50f : 0.44f, r1 = elite ? 0.40f : 0.34f;
        u.Rigid("base", Faceted.Slab(MaterialSlot.Gunmetal, 8, 90f, r0, 0f, 0.14f, 0.02f), view);
        u.Rigid("base", Faceted.Band(MaterialSlot.Trim, 8, 90f, r0 - 0.03f, r0 + 0.015f, 0.09f, 0.145f), view);
        u.Rigid("base", Faceted.Slab(MaterialSlot.Armor, 8, 90f, r1, 0.13f, 0.28f, 0.018f), view);
        u.Rigid("base", Faceted.Band(MaterialSlot.Plate, 8, 90f, r1 - 0.02f, r1 + 0.016f, 0.23f, 0.29f), view);

        // Front beveled chevron prow with bright runway glow bar.
        u.Rigid("base", Box(MaterialSlot.Armor, 0.30f, 0.20f, 0.18f, 0.016f),
            At(0f, 0.12f, r0 * 0.80f) * view);
        u.Rigid("base", Box(MaterialSlot.Energy, 0.22f, 0.065f, 0.06f, 0.008f),
            At(0f, 0.08f, (r0 * 0.80f) + 0.085f) * view);
        u.Rigid("base", Box(MaterialSlot.Crystal, 0.14f, 0.055f, 0.06f, 0.006f),
            At(0f, 0.18f, (r0 * 0.80f) + 0.080f) * view);

        // Symmetrical swept stabilizer skids flanking the plinth.
        float reach = elite ? 0.62f : 0.52f;
        Shape skid = Slab(MaterialSlot.Armor, elite ? 0.14f : 0.11f, 0.014f,
            V(0.24f, 0f), V(reach, 0f), V(reach - 0.06f, 0.14f), V(0.30f, 0.30f), V(0.22f, 0.30f));
        Shape skidEdge = Slab(MaterialSlot.Plate, elite ? 0.15f : 0.12f, 0.008f,
            V(reach - 0.08f, 0.12f), V(reach - 0.02f, 0.12f), V(0.32f, 0.31f), V(0.26f, 0.31f));
        Symmetry.Pair(u, "base", [skid, skidEdge], Rot(0f, -18f, 0f), view);

        if (!elite) return;
        Shape finlet = Slab(MaterialSlot.Trim, 0.09f, 0.01f,
            V(0.36f, 0.14f), V(0.58f, 0.14f), V(0.42f, 0.40f), V(0.30f, 0.40f));
        Symmetry.Pair(u, "base", finlet, Rot(0f, -18f, 0f), view);
    }

    /// <summary>Attaches the open aerodynamic lattice spire, speed chevrons, and glowing intake rings.</summary>
    private static void AttachSlipstreamSpire(UnitBuild u, Matrix4x4 view, bool elite)
    {
        // Four-strut tapered steel-and-gunmetal aerodynamic lattice mast.
        float bX = elite ? 0.16f : 0.14f, tX = 0.085f, bZ = 0.11f, tZ = 0.065f;
        foreach (float sz in new[] { -1f, 1f })
        {
            Shape strut = Tube(MaterialSlot.Plate,
                [new(bX, 0.26f, sz * bZ), new(tX, 1.48f, sz * tZ)],
                [elite ? 0.042f : 0.036f, 0.032f], 6);
            Symmetry.Pair(u, "shaft", strut, Id, view);
        }

        // Central dark spine + stacked glowing vertical speed chevrons.
        u.Rigid("shaft", Cyl(MaterialSlot.Gunmetal, 0.068f, 1.22f, 10, 0.008f), At(0f, 0.87f, 0f) * view);
        foreach (float y in new[] { 0.46f, 0.72f, 1.00f, 1.26f })
        {
            u.Rigid("shaft", Box(MaterialSlot.Gunmetal, 0.24f, 0.056f, 0.18f, 0.008f), At(0f, y, 0f) * view);
        }
        AttachSpeedChevron(u, view, 0.56f, MaterialSlot.Energy, 0.095f);
        AttachSpeedChevron(u, view, 0.90f, MaterialSlot.Crystal, 0.088f);
        AttachSpeedChevron(u, view, 1.22f, MaterialSlot.Energy, 0.080f);

        // Aero-cowling collar + single or dual glowing slipstream intake rings.
        AttachSpireCowlingAndRings(u, view, elite);
    }

    /// <summary>Attaches the aero-cowling collar and single or dual glowing slipstream intake rings.</summary>
    private static void AttachSpireCowlingAndRings(UnitBuild u, Matrix4x4 view, bool elite)
    {
        if (elite)
        {
            u.Rigid("shaft", Faceted.Solid(MaterialSlot.Armor, 8, 90f,
                V(0f, 0.44f), V(0.24f, 0.48f), V(0.26f, 0.68f), V(0.20f, 0.82f), V(0f, 0.82f)), view);
            u.Rigid("shaft", Faceted.Band(MaterialSlot.Trim, 8, 90f, 0.21f, 0.27f, 0.56f, 0.64f), view);
            AttachIntakeRing(u, view, 0.76f, 0.28f);
            AttachIntakeRing(u, view, 1.12f, 0.24f);
            return;
        }
        AttachIntakeRing(u, view, 0.88f, 0.25f);
    }

    /// <summary>Places one crisp upward speed chevron inlaid on the front of the spire.</summary>
    private static void AttachSpeedChevron(UnitBuild u, Matrix4x4 view, float y, MaterialSlot glow, float w)
    {
        Shape chev = Slab(glow, 0.05f, 0.006f,
            V(-w, -0.04f), V(0f, 0.05f), V(w, -0.04f), V(w, 0.02f), V(0f, 0.11f), V(-w, 0.02f));
        u.Rigid("shaft", chev, At(0f, y, 0.095f) * view);
    }

    /// <summary>Places a glowing cyan-and-steel slipstream intake ring around the spire.</summary>
    private static void AttachIntakeRing(UnitBuild u, Matrix4x4 view, float y, float radius)
    {
        Matrix4x4 ringAt = At(0f, y, 0f) * view;
        u.Rigid("ring", Torus.Of(MaterialSlot.Gunmetal, radius, 0.030f, 20, 8), ringAt);
        u.Rigid("ring", Torus.Of(MaterialSlot.Crystal, radius + 0.016f, 0.024f, 20, 8),
            At(0f, 0.018f, 0f) * ringAt);
        u.Rigid("ring", Torus.Of(MaterialSlot.Trim, radius - 0.012f, 0.018f, 20, 6),
            At(0f, -0.024f, 0f) * ringAt);
    }

    /// <summary>Attaches twin symmetrical swept aerodynamic turbine wings and optional T3 upper winglets.</summary>
    private static void AttachSlipstreamWings(UnitBuild u, Matrix4x4 view, bool elite, bool champion)
    {
        float span = champion ? 0.66f : (elite ? 0.58f : 0.44f);
        float tipY = champion ? 1.38f : (elite ? 1.32f : 1.22f);
        Shape wing = Slab(MaterialSlot.Armor, elite ? 0.10f : 0.08f, 0.012f,
            V(0.11f, 0.72f), V(span * 0.72f, 0.88f), V(span, tipY),
            V(span - 0.12f, tipY + 0.05f), V(0.11f, 1.06f));
        Shape leadingEdge = Slab(MaterialSlot.Plate, elite ? 0.11f : 0.088f, 0.008f,
            V(0.12f, 0.98f), V(span - 0.12f, tipY + 0.05f), V(span, tipY),
            V(span - 0.14f, tipY - 0.06f), V(0.12f, 0.90f));
        Shape wingStripe = Slab(MaterialSlot.Trim, elite ? 0.118f : 0.095f, 0.008f,
            V(0.14f, 0.76f), V(span * 0.78f, tipY - 0.14f),
            V(span * 0.88f, tipY - 0.03f), V(0.14f, 0.87f));
        Symmetry.Pair(u, "shaft", [wing, leadingEdge, wingStripe], Id, view);

        if (elite)
        {
            // Podded aerodynamic turbine intake nacelles mounted cleanly on the swept wings.
            Matrix4x4 podAt = At(span * 0.56f, 0.96f, 0.02f);
            Shape pod = Cyl(MaterialSlot.Gunmetal, 0.082f, 0.28f, 12, 0.012f);
            Shape podRim = Cyl(MaterialSlot.Trim, 0.090f, 0.06f, 12, 0.008f);
            Shape podCore = Cyl(MaterialSlot.Crystal, 0.064f, 0.05f, 10, 0.006f);
            Symmetry.Pair(u, "shaft", pod, Rot(90f, 0f, 0f) * podAt, view);
            Symmetry.Pair(u, "shaft", podRim, Rot(90f, 0f, 0f) * At(0f, 0f, 0.12f) * podAt, view);
            Symmetry.Pair(u, "shaft", podCore, Rot(90f, 0f, 0f) * At(0f, 0f, 0.15f) * podAt, view);
        }

        if (!champion) return;
        Shape upperWing = Slab(MaterialSlot.Plate, 0.075f, 0.010f,
            V(0.08f, 1.30f), V(0.44f, 1.44f), V(0.52f, 1.66f), V(0.40f, 1.68f), V(0.08f, 1.46f));
        Shape upperGlow = Slab(MaterialSlot.Energy, 0.082f, 0.006f,
            V(0.10f, 1.36f), V(0.46f, 1.56f), V(0.44f, 1.61f), V(0.10f, 1.42f));
        Symmetry.Pair(u, "crown", [upperWing, upperGlow], Id, view);
    }

    /// <summary>Attaches the beacon lantern, symmetrical steel anemometer, and T3 slipstream halo crown.</summary>
    private static void AttachSlipstreamCrown(UnitBuild u, Matrix4x4 view, bool elite, bool champion)
    {
        u.Rigid("crown", Faceted.Solid(MaterialSlot.Gunmetal, 8, 90f,
            V(0f, 1.44f), V(0.16f, 1.44f), V(0.19f, 1.52f), V(0f, 1.52f)), view);
        u.Rigid("crown", Faceted.Band(MaterialSlot.Trim, 8, 90f, 0.14f, 0.20f, 1.47f, 1.53f), view);

        float lampR = champion ? 0.115f : (elite ? 0.095f : 0.086f);
        float lampY = champion ? 1.66f : 1.62f;
        u.Rigid("crown", Cyl(MaterialSlot.Energy, lampR, champion ? 0.20f : 0.16f, 12, 0.01f),
            At(0f, lampY, 0f) * view);
        Shape cageRib = Tube(MaterialSlot.Plate,
            [new(lampR * 1.15f, lampY - 0.11f, 0f),
             new(lampR * 1.25f, lampY, 0f),
             new(lampR * 1.15f, lampY + 0.11f, 0f)],
            0.024f, 6);
        Symmetry.Pair(u, "crown", cageRib, Id, view);

        // Symmetrical steel anemometer rotor on top of the beacon lantern.
        float rotorY = lampY + (champion ? 0.17f : 0.14f);
        u.Rigid("crown", Cyl(MaterialSlot.Trim, 0.09f, 0.055f, 10, 0.008f), At(0f, rotorY - 0.03f, 0f) * view);
        u.Rigid("crown", Spike(MaterialSlot.Plate, 0.055f, 0.18f, 6), At(0f, rotorY, 0f) * view);
        float armW = champion ? 0.26f : 0.21f;
        u.Rigid("crown", Box(MaterialSlot.Plate, armW * 2f, 0.036f, 0.042f, 0.006f),
            At(0f, rotorY + 0.03f, 0f) * view);
        Shape cup = Cyl(MaterialSlot.Plate, 0.058f, 0.068f, 10, 0.008f);
        Shape cupRim = Cyl(MaterialSlot.Trim, 0.064f, 0.022f, 10, 0.004f);
        Symmetry.Pair(u, "crown", [cup, cupRim], At(armW, rotorY + 0.04f, 0f), view);
        if (champion) AttachSlipstreamHaloCrown(u, view);
    }

    /// <summary>Attaches the T3 glowing slipstream halo and apex chevron crown.</summary>
    private static void AttachSlipstreamHaloCrown(UnitBuild u, Matrix4x4 view)
    {
        Matrix4x4 haloAt = Rot(28f, 0f, 0f) * At(0f, 1.72f, -0.02f) * view;
        u.Rigid("crown", Torus.Of(MaterialSlot.Crystal, 0.34f, 0.028f, 24, 8), haloAt);
        u.Rigid("crown", Torus.Of(MaterialSlot.Trim, 0.39f, 0.024f, 24, 8), haloAt);
        Shape crownChev = Slab(MaterialSlot.Energy, 0.048f, 0.006f,
            V(-0.24f, 1.96f), V(0f, 2.18f), V(0.24f, 1.96f),
            V(0.17f, 1.91f), V(0f, 2.07f), V(-0.17f, 1.91f));
        u.Rigid("crown", crownChev, At(0f, 0f, -0.05f) * view);
    }
}
