using System.Numerics;
using AstralBreach.Art.Units.Profile;
using PixelForge.Palette;
using PixelForge.Sdf;
using PixelForge.Shading;
using static Kit;
using static MutedStyles;

/// <summary>
/// Horizon Void Wisp (<c>enemy_horizon_void_wisp</c>): a floating Swarm/Eclipse astral wisp on <see cref="FloatRig"/>
/// built in <see cref="ViewerFrame"/> with crisp bilateral symmetry. A dark-violet and pitch-black eclipse-void
/// core orb rimmed in glowing violet and solar gold floats inside concentric gold-and-violet arcane rings anchored
/// by cardinal diamond nodes and trailing symmetrical astral wisp tendrils below. Elite adds a third bold
/// concentric violet ring, flared crescent flank wings, and heavier wisp tendrils; Champion crowns the wisp
/// with a fourth outer glowing arcane halo ring and a blazing Eclipse black-moon crescent finial.
/// </summary>
public static partial class Designs
{
    private static UnitBuild HorizonVoidWisp(Tier tier)
    {
        bool elite = tier >= Tier.Elite, champion = tier == Tier.Champion;
        const float hover = 0.44f, coreY = 1.04f;
        float top = champion ? 2.12f : 1.64f;
        var violet = new RampStyle(Steps: 3, ShadowDrop: 0.14f, HighlightLift: 0.06f,
            HueShiftDegrees: 6f, ChromaScale: 1.30f);
        var u = new UnitBuild(new FloatRig(hover, 1.46f, top), UnitFaction.Eclipse)
            .Standing(ProceduralRig.Idle, 0f)
            .Glow(Rgb.FromHex("#d47aff"))
            .Style(MaterialSlot.Armor, TwoTone.Of("#563e86", 0.08f, 0.05f))
            .Style(MaterialSlot.Cloth, TwoTone.Of("#2c1646", 0.08f, 0.04f))
            .Style(MaterialSlot.Plate, SurfaceStyle.Satin(Rgb.FromHex("#e8d8b0")))
            .Style(MaterialSlot.Trim, TwoTone.Of("#eab848", 0.10f, 0.06f))
            .Style(MaterialSlot.Gold, Dulled("#e0b040", 0.12f))
            .Style(MaterialSlot.Abyss, SurfaceStyle.Matte(Rgb.FromHex("#0a0614")))
            .Style(MaterialSlot.Energy, new SurfaceStyle(
                PaletteRamp.Create(Rgb.FromHex("#d47aff"), violet), 0f, 1f, true))
            .Style(MaterialSlot.Lava, Capped("#ff8e24"))
            .Backdropped(Rgb.FromHex("#1e0e32"))
            .Scaled(0.66f * tier.Size());

        Matrix4x4 center = ViewerFrame.On(u, "body", new Vector3(0f, coreY, 0f));
        WispCoreAndTendrils(u, center, elite, champion);
        WispConcentricRings(u, center, elite, champion);
        if (elite) WispEliteOuterRing(u, center, champion);
        if (champion) WispEclipseCrown(u, center);
        return u;
    }

    private static float WispOrbRadius(bool elite, bool champion) =>
        champion ? 0.205f : elite ? 0.185f : 0.165f;

    private static void WispCoreAndTendrils(UnitBuild u, Matrix4x4 center, bool elite, bool champion)
    {
        float orbR = WispOrbRadius(elite, champion);
        u.Rigid("body", Ball(MaterialSlot.Abyss, orbR, 16), center);
        u.Rigid("body", Faceted.Band(MaterialSlot.Energy, 28, 90f, orbR - 0.004f, orbR + 0.026f, -0.018f, 0.018f),
            Rot(90f) * At(0f, 0f, -0.010f) * center);
        u.Rigid("body", Faceted.Band(MaterialSlot.Gold, 28, 90f, orbR + 0.024f, orbR + 0.046f, -0.016f, 0.016f),
            Rot(90f) * At(0f, 0f, -0.020f) * center);

        float rootY = champion ? -0.44f : elite ? -0.38f : -0.26f;
        float drop = champion ? 0.56f : elite ? 0.52f : 0.50f;
        float thick = elite ? 1.16f : 1f;
        Vector3[] midTail = [new(0f, rootY, -0.01f), new(0f, rootY - (drop * 0.5f), -0.01f),
            new(0f, rootY - drop, -0.01f)];
        u.Rigid("body", Tube(MaterialSlot.Cloth, midTail, [0.072f * thick, 0.052f * thick, 0.026f], 7), center);
        u.Rigid("body", Tube(MaterialSlot.Energy,
            [new(0f, rootY - 0.02f, 0.036f), new(0f, rootY - (drop * 0.68f), 0.036f)],
            [0.034f * thick, 0.022f], 6), center);
        u.Rigid("body", Ball(MaterialSlot.Energy, 0.038f * thick, 8),
            At(0f, rootY - drop, 0.005f) * center);

        Symmetry.Pair(u, "body", Tube(MaterialSlot.Armor,
            [new(0.15f, rootY + 0.02f, 0f), new(0.24f, rootY - (drop * 0.42f), 0.02f),
                new(0.14f, rootY - (drop * 0.80f), 0f)],
            [0.046f * thick, 0.036f * thick, 0.022f], 7), Id, center);
        Symmetry.Pair(u, "body", Ball(MaterialSlot.Energy, 0.042f * thick, 8),
            At(0.14f, rootY - (drop * 0.80f), 0f), center);
    }

    private static void WispConcentricRings(UnitBuild u, Matrix4x4 center, bool elite, bool champion)
    {
        float orbR = WispOrbRadius(elite, champion);
        const float innerR = 0.290f, outerR = 0.415f;
        Matrix4x4 ringTilt = Rot(90f, 0f, 0f) * center;

        u.Rigid("body", Faceted.Band(MaterialSlot.Armor, 28, 90f, innerR - 0.032f, innerR + 0.026f, -0.020f, 0.020f),
            ringTilt);
        u.Rigid("body", Faceted.Band(MaterialSlot.Trim, 32, 90f, outerR - 0.030f, outerR + 0.030f, -0.022f, 0.022f),
            ringTilt);

        float span = champion ? 0.65f : elite ? 0.54f : 0.43f;
        Shape strut = Box(MaterialSlot.Trim, 0.052f, span - orbR + 0.04f, 0.044f, 0.008f);
        Shape tip = Stars.FourPoint(MaterialSlot.Trim, elite ? 0.115f : 0.095f, 0.048f, 0.40f);
        Shape tipGlow = Stars.FourPoint(MaterialSlot.Lava, 0.056f, 0.052f, 0.48f);
        float midR = (orbR + span) * 0.5f;
        u.Rigid("body", strut, At(0f, midR, 0.026f) * center);
        u.Rigid("body", strut, At(0f, -midR, 0.026f) * center);
        u.Rigid("body", tip, At(0f, span + 0.02f, 0.036f) * center);
        u.Rigid("body", tipGlow, At(0f, span + 0.02f, 0.044f) * center);

        Symmetry.Pair(u, "body", Box(MaterialSlot.Trim, span - orbR + 0.04f, 0.052f, 0.044f, 0.008f),
            At(midR, 0f, 0.026f), center);
        Symmetry.Pair(u, "body", tip, At(span + 0.02f, 0f, 0.036f), center);
        Symmetry.Pair(u, "body", tipGlow, At(span + 0.02f, 0f, 0.044f), center);
    }

    private static void WispEliteOuterRing(UnitBuild u, Matrix4x4 center, bool champion)
    {
        // T2/T3 third bold concentric violet ring + swept crescent flank wings clear of the cardinal stars.
        const float ring3R = 0.535f;
        Matrix4x4 ringTilt = Rot(90f, 0f, 0f) * At(0f, 0f, -0.012f) * center;
        u.Rigid("body", Faceted.Band(MaterialSlot.Armor, 32, 90f, ring3R - 0.034f, ring3R + 0.032f, -0.022f, 0.022f),
            ringTilt);

        float wingStart = champion ? 0.58f : 0.48f;
        float wingEnd = champion ? 0.84f : 0.72f;
        Vector2[] wing = [V(wingStart, 0.08f), V(wingEnd, 0.16f), V(wingEnd + 0.03f, 0.34f),
            V(wingEnd - 0.14f, 0.40f), V(wingStart - 0.04f, 0.24f)];
        Symmetry.Pair(u, "body", Slab(MaterialSlot.Armor, 0.048f, 0.010f, wing), At(0f, 0f, -0.045f), center);
    }

    private static void WispEclipseCrown(UnitBuild u, Matrix4x4 center)
    {
        // T3 outermost concentric glowing arcane halo ring + crowning gold-horned black-moon eclipse finial.
        const float haloR = 0.655f;
        Matrix4x4 ringTilt = Rot(90f, 0f, 0f) * At(0f, 0f, -0.020f) * center;
        u.Rigid("crown", Faceted.Band(MaterialSlot.Energy, 34, 90f, haloR - 0.030f, haloR + 0.030f, -0.020f, 0.020f),
            ringTilt);

        foreach (float aDeg in new[] { 35f, 145f, 215f, 325f })
        {
            float a = aDeg * MathF.PI / 180f;
            u.Rigid("crown", Ball(MaterialSlot.Trim, 0.052f, 8),
                At(haloR * MathF.Cos(a), haloR * MathF.Sin(a), 0f) * center);
        }

        Matrix4x4 finial = At(0f, 0.75f, 0f) * center;
        u.Rigid("crown", Cyl(MaterialSlot.Gold, 0.078f, 0.15f, 10, 0.01f), At(0f, -0.08f, 0f) * finial);
        u.Rigid("crown", Ball(MaterialSlot.Abyss, 0.115f, 12), At(0f, 0.08f, 0f) * finial);
        u.Rigid("crown", Faceted.Band(MaterialSlot.Lava, 24, 90f, 0.105f, 0.138f, -0.018f, 0.018f),
            Rot(90f) * At(0f, 0.08f, -0.015f) * finial);
        Symmetry.Pair(u, "crown", Tube(MaterialSlot.Trim,
            [new(0.08f, -0.02f, 0f), new(0.24f, 0.08f, 0f), new(0.18f, 0.28f, 0f)],
            [0.034f, 0.028f, 0.010f], 7), Id, finial);
        u.Rigid("crown", Spike(MaterialSlot.Gold, 0.040f, 0.20f, 6), At(0f, 0.20f, 0f) * finial);
    }
}
