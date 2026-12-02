using System.Numerics;
using AstralBreach.Art.Units.Profile;
using PixelForge.Palette;
using PixelForge.Sdf;
using PixelForge.Shading;
using static Kit;

/// <summary>
/// Eclipse Lunar Obelisk (<c>eclipse_lunar_obelisk</c>): a stately, bilaterally symmetrical Eclipse monument on
/// <see cref="StructureRig"/>. An ornate stepped dark-stone and gold lunar-phase plinth inlaid with glowing violet
/// crescents supports a tall twin-pillar obsidian and gold monolith that parts near its summit into an upward-curved
/// gilded Crescent Moon Cradle holding a pitch-black matte Eclipse Sphere rimmed by a glowing violet and gold corona.
/// Elite clamps the plinth with heavy gold buttresses, encircles the obelisk waist with two tilted glowing violet
/// rune rings, and sheathes the crescent horns in ivory armor; Champion crowns the summit with a radiating
/// gold-and-violet spiked eclipse halo and twin orbiting crescent moon shards.
/// </summary>
public static partial class Designs
{
    private static UnitBuild EclipseSundial(Tier tier)
    {
        bool elite = tier >= Tier.Elite, champion = tier == Tier.Champion;
        float top = champion ? 2.26f : 1.94f;
        var violetRamp = new RampStyle(Steps: 2, ShadowDrop: 0.04f, HighlightLift: 0.02f,
            HueShiftDegrees: 0f, ChromaScale: 1.2f);
        var u = new UnitBuild(new StructureRig(0.36f, 1.38f, top), UnitFaction.Eclipse)
            .Standing(ProceduralRig.Idle, 0f)
            .Style(MaterialSlot.Stone, TwoTone.Of("#4a4458", 0.10f, 0.05f))
            .Style(MaterialSlot.Cloth, TwoTone.Of("#2c1a48", 0.08f, 0.04f))
            .Style(MaterialSlot.Trim, SurfaceStyle.Metal(Rgb.FromHex("#f0c050")))
            .Style(MaterialSlot.Plate, SurfaceStyle.Satin(Rgb.FromHex("#e8d8b0")))
            .Style(MaterialSlot.Abyss, SurfaceStyle.Matte(Rgb.FromHex("#0c0a14")))
            .Glow(Rgb.FromHex("#d47aff"))
            .Style(MaterialSlot.Energy, new SurfaceStyle(
                PaletteRamp.Create(Rgb.FromHex("#d47aff"), violetRamp), 0f, 1f, true))
            .Backdropped(Rgb.FromHex("#231236"))
            .Scaled(1.08f * tier.Size());

        Matrix4x4 frame = ViewerFrame.On(u, "base", Vector3.Zero);
        AttachLunarPlinth(u, frame, elite);
        AttachTwinObelisk(u, frame, elite);
        AttachCrescentAndSphere(u, frame, elite);
        if (champion) AttachEclipseSolarHalo(u, frame);
        return u;
    }

    private static void AttachLunarPlinth(UnitBuild u, Matrix4x4 frame, bool elite)
    {
        u.Rigid("base", Faceted.Slab(MaterialSlot.Stone, 8, Faceted.Viewer, 0.70f, 0f, 0.16f, 0.025f), Id);
        u.Rigid("base", Faceted.Slab(MaterialSlot.Stone, 8, Faceted.Viewer, 0.56f, 0.16f, 0.34f, 0.02f), Id);
        u.Rigid("base", Faceted.Band(MaterialSlot.Trim, 8, Faceted.Viewer, 0.65f, 0.715f, 0.11f, 0.165f), Id);
        u.Rigid("base", Faceted.Band(MaterialSlot.Trim, 8, Faceted.Viewer, 0.51f, 0.575f, 0.28f, 0.35f), Id);

        Symmetry.Pair(u, "base",
        [
            Slab(MaterialSlot.Energy, 0.06f, 0.008f,
                V(0f, 0.20f), V(0.10f, 0.20f), V(0.18f, 0.28f), V(0.08f, 0.24f), V(0f, 0.24f))
                .Moved(At(0f, 0f, 0.50f)),
            Box(MaterialSlot.Energy, 0.09f, 0.055f, 0.05f, 0.008f).Moved(At(0.24f, 0.075f, 0.62f)),
        ], Id, frame);

        if (!elite) return;
        Symmetry.Pair(u, "base",
        [
            Box(MaterialSlot.Trim, 0.18f, 0.36f, 0.22f, 0.016f).Moved(At(0.62f, 0.18f, 0.26f)),
            Box(MaterialSlot.Trim, 0.22f, 0.18f, 0.24f, 0.014f).Moved(At(0.68f, 0.09f, 0.28f)),
            Box(MaterialSlot.Trim, 0.18f, 0.36f, 0.22f, 0.016f).Moved(At(0.62f, 0.18f, -0.26f)),
        ], Id, frame);
    }

    private static void AttachTwinObelisk(UnitBuild u, Matrix4x4 frame, bool elite)
    {
        u.Rigid("shaft", Box(MaterialSlot.Cloth, 0.18f, 0.94f, 0.18f, 0.012f), At(0f, 0.80f, -0.02f) * frame);
        u.Rigid("shaft", Box(MaterialSlot.Energy, 0.058f, 1.18f, 0.08f, 0.008f), At(0f, 0.94f, 0.04f) * frame);

        Symmetry.Pair(u, "shaft",
        [
            Slab(MaterialSlot.Stone, 0.22f, 0.022f,
                V(0.055f, 0.34f), V(0.27f, 0.34f), V(0.21f, 1.24f), V(0.11f, 1.38f), V(0.05f, 1.24f)),
            Slab(MaterialSlot.Trim, 0.24f, 0.014f,
                V(0.23f, 0.34f), V(0.29f, 0.34f), V(0.23f, 1.26f), V(0.16f, 1.38f),
                V(0.13f, 1.32f), V(0.19f, 1.22f)),
            Slab(MaterialSlot.Plate, 0.14f, 0.01f,
                V(0.055f, 0.42f), V(0.11f, 0.42f), V(0.09f, 1.20f), V(0.05f, 1.20f))
                .Moved(At(0f, 0f, 0.06f)),
        ], Id, frame);

        if (!elite) return;
        Matrix4x4 waist = At(0f, 0.88f, 0f) * frame;
        Symmetry.MatchedRings(u, "shaft", Torus.Of(MaterialSlot.Energy, 0.35f, 0.030f, 22, 8), 20f, 26f, waist);
        Symmetry.MatchedRings(u, "shaft", Torus.Of(MaterialSlot.Trim, 0.30f, 0.018f, 22, 8), 20f, 26f, waist);
    }

    private static void AttachCrescentAndSphere(UnitBuild u, Matrix4x4 frame, bool elite)
    {
        float hornW = elite ? 0.025f : 0f;
        Symmetry.Pair(u, "crown",
        [
            Tube(MaterialSlot.Trim,
            [
                new(0.06f, 1.30f, 0f),
                new(0.28f + hornW, 1.38f, 0f),
                new(0.42f + hornW, 1.62f, 0f),
                new(0.36f + hornW, 1.88f, 0f),
                new(0.25f, 1.98f, 0f),
            ], [0.064f, 0.060f, 0.048f, 0.032f, 0.014f], 8),
        ], Id, frame);

        if (elite)
        {
            Symmetry.Pair(u, "crown",
            [
                Slab(MaterialSlot.Plate, 0.065f, 0.012f,
                    V(0.32f, 1.38f), V(0.49f, 1.56f), V(0.47f, 1.82f),
                    V(0.38f, 1.92f), V(0.39f, 1.66f), V(0.28f, 1.44f)),
            ], Id, frame);
        }

        Matrix4x4 sphereAt = At(0f, 1.66f, 0.02f) * frame;
        u.Rigid("crown", Ball(MaterialSlot.Abyss, 0.17f, 14), At(0f, 0f, 0.02f) * sphereAt);
        u.Rigid("crown", Slab(MaterialSlot.Abyss, 0.05f, 0.006f, Polygons.Regular(24, 0.18f)),
            At(0f, 0f, 0.02f) * sphereAt);
        u.Rigid("crown", Slab(MaterialSlot.Energy, 0.044f, 0.006f, Polygons.Regular(24, 0.225f)),
            At(0f, 0f, -0.004f) * sphereAt);
        u.Rigid("crown", Slab(MaterialSlot.Trim, 0.036f, 0.005f, Polygons.Regular(24, 0.250f)),
            At(0f, 0f, -0.016f) * sphereAt);
    }

    private static void AttachEclipseSolarHalo(UnitBuild u, Matrix4x4 frame)
    {
        Matrix4x4 center = At(0f, 1.66f, -0.06f) * frame;
        (float deg, float root, float len, MaterialSlot slot)[] rays =
        [
            (0f, 0.22f, 0.46f, MaterialSlot.Trim),
            (20f, 0.22f, 0.35f, MaterialSlot.Energy), (-20f, 0.22f, 0.35f, MaterialSlot.Energy),
            (52f, 0.40f, 0.26f, MaterialSlot.Trim), (-52f, 0.40f, 0.26f, MaterialSlot.Trim),
            (80f, 0.42f, 0.24f, MaterialSlot.Energy), (-80f, 0.42f, 0.24f, MaterialSlot.Energy),
            (108f, 0.40f, 0.24f, MaterialSlot.Trim), (-108f, 0.40f, 0.24f, MaterialSlot.Trim),
        ];
        foreach (var (deg, root, len, slot) in rays)
        {
            float a = (90f + deg) * MathF.PI / 180f;
            Shape ray = Slab(slot, 0.044f, 0.005f, V(-0.072f, 0f), V(0.072f, 0f), V(0f, len));
            u.Rigid("crown", ray.Moved(Matrix4x4.CreateRotationZ(a - (MathF.PI / 2f))
                * At(root * MathF.Cos(a), root * MathF.Sin(a), 0f)), center);
        }

        Symmetry.Pair(u, "crown",
        [
            Tube(MaterialSlot.Energy,
            [
                new(0.42f, 0.02f, 0f),
                new(0.56f, -0.02f, 0f),
                new(0.62f, -0.10f, 0f),
            ], [0.028f, 0.030f, 0.026f], 7),
            Slab(MaterialSlot.Plate, 0.044f, 0.008f,
                V(0.58f, 0.14f), V(0.70f, 0.02f), V(0.68f, -0.20f),
                V(0.57f, -0.28f), V(0.63f, -0.10f), V(0.63f, 0.06f)).Moved(At(0f, 0f, 0.02f)),
            Slab(MaterialSlot.Trim, 0.038f, 0.006f,
                V(0.60f, 0.16f), V(0.73f, 0.02f), V(0.71f, -0.22f),
                V(0.59f, -0.30f), V(0.65f, -0.10f), V(0.65f, 0.07f)),
        ], Id, center);
    }
}
