using System.Numerics;
using AstralBreach.Art.Units.Profile;
using PixelForge.Palette;
using PixelForge.Sdf;
using PixelForge.Shading;
using static Kit;

/// <summary>
/// Horizon Gravity Obelisk (<c>enemy_horizon_gravity_obelisk</c>): a symmetrical Eclipse/Chrono monolith structure on
/// <see cref="StructureRig"/>. A stepped octagonal dark-violet stone and gold plinth projects a central glowing violet
/// gravity conduit beam levitating a lower truncated dark-violet obelisk segment, an open waist gravity chamber holding
/// a pitch-black suspended grav-orb framed by concentric tilted violet-and-gold gravity rings, and a sharp upper
/// floating four-sided obelisk spire. Elite adds gold-capped corner buttresses to the plinth, thickens both obelisk
/// segments with gold collars, and adds an outer concentric ring with tethered flank fins; Champion crowns the spire
/// with an ornate gold-and-violet astrolabe finial and raised orbiting monolith shards.
/// </summary>
public static partial class Designs
{
    private static UnitBuild HorizonGravityObelisk(Tier tier)
    {
        bool elite = tier >= Tier.Elite, champion = tier == Tier.Champion;
        float top = champion ? 2.48f : 1.98f;
        var violet = new RampStyle(Steps: 3, ShadowDrop: 0.06f, HighlightLift: 0.14f,
            HueShiftDegrees: 6f, ChromaScale: 1.25f);
        var u = new UnitBuild(new StructureRig(0.28f, 1.54f, top, 0.56f), UnitFaction.Eclipse)
            .Standing(ProceduralRig.Idle, 0f)
            .Style(MaterialSlot.Stone, SurfaceStyle.Matte(Rgb.FromHex("#3b334e")))
            .Style(MaterialSlot.Armor, SurfaceStyle.Satin(Rgb.FromHex("#584282")))
            .Style(MaterialSlot.Plate, SurfaceStyle.Satin(Rgb.FromHex("#d8c89e")))
            .Style(MaterialSlot.Trim, SurfaceStyle.Metal(Rgb.FromHex("#e6b448")))
            .Style(MaterialSlot.Gold, SurfaceStyle.Metal(Rgb.FromHex("#c89836")))
            .Style(MaterialSlot.Gunmetal, SurfaceStyle.Satin(Rgb.FromHex("#2c263a")))
            .Style(MaterialSlot.Abyss, SurfaceStyle.Matte(Rgb.FromHex("#0a0612")))
            .Glow(Rgb.FromHex("#c872ff"))
            .Style(MaterialSlot.Energy, new SurfaceStyle(
                PaletteRamp.Create(Rgb.FromHex("#c872ff"), violet), 0f, 1f, true))
            .Backdropped(Rgb.FromHex("#1e1030"))
            .Scaled(1.16f * tier.Size());

        Matrix4x4 view = ViewerFrame.On(u, "base", Vector3.Zero);
        AttachObeliskPlinth(u, view, elite);
        AttachObeliskSegments(u, view, elite, champion);
        AttachGravityWellChamber(u, view, elite);
        if (champion) AttachObeliskAstrolabe(u, view);
        return u;
    }

    private static void AttachObeliskPlinth(UnitBuild u, Matrix4x4 view, bool elite)
    {
        float r0 = elite ? 0.54f : 0.46f, r1 = elite ? 0.41f : 0.35f;
        u.Rigid("base", Faceted.Slab(MaterialSlot.Stone, 8, 90f, r0, 0f, 0.14f, 0.018f), view);
        u.Rigid("base", Faceted.Band(MaterialSlot.Trim, 8, 90f, r0 - 0.05f, r0 + 0.015f, 0.09f, 0.145f), view);
        u.Rigid("base", Faceted.Slab(MaterialSlot.Stone, 8, 90f, r1, 0.13f, 0.27f, 0.016f), view);
        u.Rigid("base", Faceted.Band(MaterialSlot.Trim, 8, 90f, r1 - 0.04f, r1 + 0.015f, 0.22f, 0.275f), view);
        u.Rigid("base", Faceted.Slab(MaterialSlot.Energy, 8, 90f, r1 * 0.68f, 0.26f, 0.305f, 0.006f), view);

        if (!elite) return;
        Shape buttress = Slab(MaterialSlot.Armor, 0.14f, 0.014f,
            V(0.26f, 0f), V(0.62f, 0f), V(0.58f, 0.16f), V(0.36f, 0.42f), V(0.24f, 0.42f));
        Shape cap = Slab(MaterialSlot.Trim, 0.15f, 0.008f,
            V(0.52f, 0.14f), V(0.60f, 0.14f), V(0.38f, 0.43f), V(0.30f, 0.43f));
        Symmetry.Pair(u, "base", buttress, Rot(0f, -20f, 0f), view);
        Symmetry.Pair(u, "base", cap, Rot(0f, -20f, 0f), view);
    }

    private static void AttachObeliskSegments(UnitBuild u, Matrix4x4 view, bool elite, bool champion)
    {
        float beamTop = champion ? 2.12f : 1.72f;
        float beamR = elite ? 0.056f : 0.046f;
        u.Rigid("shaft", Tube(MaterialSlot.Energy,
            [new(0f, 0.28f, 0f), new(0f, beamTop, 0f)], [beamR * 1.15f, beamR * 0.85f], 10), view);

        float lowW = elite ? 0.28f : 0.24f, midW = elite ? 0.22f : 0.19f;
        u.Rigid("shaft", Faceted.Solid(MaterialSlot.Stone, 4, 90f,
            V(0f, 0.42f), V(lowW, 0.48f), V(midW, 0.90f), V(0f, 0.93f)), view);
        u.Rigid("shaft", Faceted.Band(MaterialSlot.Trim, 4, 90f, lowW - 0.03f, lowW + 0.022f, 0.48f, 0.54f), view);
        u.Rigid("shaft", Faceted.Band(MaterialSlot.Trim, 4, 90f, midW - 0.03f, midW + 0.022f, 0.84f, 0.90f), view);
        u.Rigid("shaft", Box(MaterialSlot.Energy, 0.056f, 0.22f, midW * 1.48f, 0.008f),
            At(0f, 0.69f, 0f) * view);

        float upBase = elite ? 0.22f : 0.185f, upTop = champion ? 1.98f : 1.96f;
        u.Rigid("crown", Faceted.Solid(MaterialSlot.Stone, 4, 90f,
            V(0f, 1.40f), V(upBase, 1.44f), V(upBase * 0.56f, 1.78f), V(0f, upTop)), view);
        u.Rigid("crown", Faceted.Band(MaterialSlot.Trim, 4, 90f,
            upBase - 0.03f, upBase + 0.024f, 1.44f, 1.51f), view);
        u.Rigid("crown", Box(MaterialSlot.Energy, 0.050f, 0.22f, upBase * 1.32f, 0.008f),
            At(0f, 1.63f, 0f) * view);

        if (!elite) return;
        u.Rigid("crown", Faceted.Band(MaterialSlot.Armor, 4, 90f,
            (upBase * 0.78f) - 0.02f, (upBase * 0.78f) + 0.035f, 1.62f, 1.69f), view);
    }

    private static void AttachGravityWellChamber(UnitBuild u, Matrix4x4 view, bool elite)
    {
        Matrix4x4 well = At(0f, 1.16f, 0f) * view;
        float orbR = elite ? 0.175f : 0.155f;
        u.Rigid("ring", Ball(MaterialSlot.Abyss, orbR, 16), well);
        u.Rigid("ring", Torus.Of(MaterialSlot.Energy, orbR + 0.018f, 0.028f, 24, 8).Moved(Rot(90f)),
            At(0f, 0f, -0.015f) * well);

        float innerR = elite ? 0.34f : 0.30f;
        Shape innerRing = Faceted.Band(MaterialSlot.Trim, 24, 90f, innerR - 0.042f, innerR + 0.042f, -0.028f, 0.028f);
        u.Rigid("ring", innerRing, Rot(18f, 0f, 0f) * well);

        Shape tiltedRing = Faceted.Band(MaterialSlot.Armor, 24, 90f,
            innerR + 0.042f, innerR + 0.120f, -0.030f, 0.030f);
        Symmetry.MatchedRings(u, "ring", tiltedRing, 28f, 26f, well);

        if (!elite) return;
        float outerR = 0.50f;
        u.Rigid("ring", Faceted.Band(MaterialSlot.Trim, 28, 90f, outerR - 0.040f, outerR + 0.040f, -0.034f, 0.034f),
            Rot(18f, 0f, 0f) * well);

        Shape tether = Tube(MaterialSlot.Energy, [new(0.20f, 0f, 0f), new(0.58f, 0f, 0f)], 0.034f, 8);
        Shape fin = Faceted.Solid(MaterialSlot.Armor, 4, 90f,
            V(0f, -0.16f), V(0.084f, -0.04f), V(0.074f, 0.08f), V(0f, 0.18f));
        Shape finRim = Faceted.Band(MaterialSlot.Trim, 4, 90f, 0.068f, 0.092f, -0.038f, 0.038f);
        Symmetry.Pair(u, "ring", tether, Id, well);
        Symmetry.Pair(u, "ring", [fin, finRim], At(0.58f, 0f, 0f), well);
    }

    private static void AttachObeliskAstrolabe(UnitBuild u, Matrix4x4 view)
    {
        Matrix4x4 crown = At(0f, 2.22f, 0f) * view;
        u.Rigid("crown", Ball(MaterialSlot.Abyss, 0.092f, 12), crown);
        u.Rigid("crown", Torus.Of(MaterialSlot.Energy, 0.115f, 0.024f, 20, 7).Moved(Rot(90f)), crown);
        u.Rigid("crown", Torus.Of(MaterialSlot.Trim, 0.255f, 0.034f, 24, 8), Rot(90f) * crown);
        u.Rigid("crown", Torus.Of(MaterialSlot.Gold, 0.315f, 0.026f, 24, 7), Rot(76f) * crown);

        for (int k = 0; k < 4; k++)
        {
            float deg = k * 90f;
            float rad = deg * MathF.PI / 180f;
            u.Rigid("crown", Slab(MaterialSlot.Trim, 0.034f, 0.006f,
                V(-0.048f, -0.02f), V(0.048f, -0.02f), V(0f, 0.145f)),
                Rot(0f, 0f, deg - 90f) * At(MathF.Cos(rad) * 0.265f, MathF.Sin(rad) * 0.265f, 0f) * crown);
        }

        Shape shard = Faceted.Solid(MaterialSlot.Stone, 4, 90f,
            V(0f, -0.14f), V(0.072f, -0.02f), V(0.060f, 0.08f), V(0f, 0.16f));
        Shape arc = Tube(MaterialSlot.Energy, [new(0.10f, 1.78f, 0f), new(0.42f, 1.86f, 0f)], 0.036f, 8);
        Symmetry.Pair(u, "crown", arc, Id, view);
        Symmetry.Pair(u, "crown", shard, At(0.42f, 1.86f, 0f), view);
    }
}
