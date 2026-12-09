using System.Numerics;
using AstralBreach.Art.Units.Profile;
using PixelForge.Palette;
using PixelForge.Sdf;
using PixelForge.Shading;
using static Kit;

/// <summary>
/// Ocularis, The Blind Star-Gazer (<c>boss_ocularis_unseen</c>): Act 5 Colossal Void Dimension Cosmic Seraph-Leviathan
/// rendered natively at 512×512 on <see cref="StructureRig"/>. Concentric interlocking obsidian-and-bone orbital rings
/// frame a colossal glowing magenta-amethyst almond-shaped central cosmic eye with a layered iris and vertical eldritch
/// slit pupil weeping void-energy, flanked by 4–6 sleek almond-lidded orbiting satellite eyes, sweeping tattered
/// void-seraph wing-tendrils, and a churning dimensional rift vortex below.
/// </summary>
public static partial class Designs
{
    /// <summary>Builds <c>boss_ocularis_unseen</c> across Standard, Elite, and Champion tiers.</summary>
    private static UnitBuild BossOcularis(Tier tier)
    {
        bool elite = tier >= Tier.Elite, king = tier == Tier.Champion;
        float top = king ? 2.96f : elite ? 2.72f : 2.50f;
        var u = StyleOcularis(new UnitBuild(new StructureRig(0.44f, 1.84f, top, 0.50f), UnitFaction.Eclipse))
            .Colossal().Standing(ProceduralRig.Idle, 0f).Scaled(2.04f * tier.Size());

        Matrix4x4 view = ViewerFrame.On(u, "base", Vector3.Zero);
        Matrix4x4 face = Rot(0f, -14f, 0f) * view;
        AttachOcularisRiftBase(u, face, elite, king);
        AttachOcularisSeraphWings(u, face, elite, king);
        AttachOcularisOrbitalRings(u, face, elite, king);
        AttachOcularisCentralEye(u, face, elite, king);
        AttachOcularisSatelliteEyes(u, face, elite, king);
        return u;
    }

    private static UnitBuild StyleOcularis(UnitBuild u)
    {
        var magentaRamp = new RampStyle(3, 0.14f, 0.06f, 5f, 1.20f);
        var amethystRamp = new RampStyle(3, 0.14f, 0.05f, 5f, 1.18f);
        var cyanRamp = new RampStyle(3, 0.14f, 0.06f, 4f, 1.18f);
        return u
            .Glow(Rgb.FromHex("#ff2e93"))
            .Backdropped(Rgb.FromHex("#0d051c"))
            .Style(MaterialSlot.Abyss, TwoTone.Of("#05030a", 0.03f, 0.02f))
            .Style(MaterialSlot.Stone, TwoTone.Of("#160f2a", 0.08f, 0.04f))
            .Style(MaterialSlot.Hide, TwoTone.Of("#241344", 0.09f, 0.04f))
            .Style(MaterialSlot.Cloth, TwoTone.Of("#3e1d6e", 0.10f, 0.04f))
            .Style(MaterialSlot.Armor, TwoTone.Of("#56348c", 0.10f, 0.04f))
            .Style(MaterialSlot.Plate, TwoTone.Of("#a89ac2", 0.09f, 0.04f))
            .Style(MaterialSlot.Bone, TwoTone.Of("#e8dff4", 0.09f, 0.04f))
            .Style(MaterialSlot.Lava, new SurfaceStyle(
                PaletteRamp.Create(Rgb.FromHex("#ff2e93"), magentaRamp), 0f, 1f, true))
            .Style(MaterialSlot.Crystal, new SurfaceStyle(
                PaletteRamp.Create(Rgb.FromHex("#a442ff"), amethystRamp), 0f, 1f, true))
            .Style(MaterialSlot.Energy, new SurfaceStyle(
                PaletteRamp.Create(Rgb.FromHex("#4cf4ff"), cyanRamp), 0f, 1f, true));
    }

    private static void AttachOcularisRiftBase(UnitBuild u, Matrix4x4 face, bool elite, bool king)
    {
        float g = king ? 1.15f : elite ? 1.07f : 1f;
        Vector2[] crater = [V(0f, 0.02f), V(1.06f * g, 0.04f), V(1.12f * g, 0.15f), V(0.84f * g, 0.22f), V(0f, 0.24f)];
        u.Rigid("base", Shape.Lathe(MaterialSlot.Abyss, crater, 22, smoothProfile: true), face);
        u.Rigid("base", Torus.Of(MaterialSlot.Stone, 0.98f * g, 0.084f, 24, 8), Rot(4f, 0f, -4f) * At(0f, 0.14f, 0f) * face);
        u.Rigid("base", Torus.Of(MaterialSlot.Crystal, 0.78f * g, 0.064f, 24, 7), Rot(-5f, 0f, 5f) * At(0f, 0.22f, 0.02f) * face);
        u.Rigid("base", Torus.Of(MaterialSlot.Lava, 0.48f * g, 0.058f, 20, 7), At(0f, 0.26f, 0.04f) * face);
        if (king)
        {
            u.Rigid("base", Torus.Of(MaterialSlot.Energy, 1.12f * g, 0.048f, 28, 7), At(0f, 0.10f, 0f) * face);
        }

        Vector3[] wave = new Curve(
            new(0.28f * g, 0.24f, 0.26f), new(0.84f * g, 0.34f, 0.16f),
            new(1.02f * g, 0.68f, -0.04f), new(0.76f * g, 1.04f, -0.10f)).Path(8);
        Vector3[] energyArc = new Curve(
            new(0.46f * g, 0.26f, 0.14f), new(0.76f * g, 0.48f, 0.08f),
            new(0.74f * g, 0.78f, 0.02f), new(0.56f * g, 0.98f, 0f)).Path(7);
        Symmetry.Pair(u, "base", [
            Tube(MaterialSlot.Hide, wave, [0.094f, 0.084f, 0.074f, 0.066f, 0.056f, 0.046f, 0.036f, 0.026f], 7),
            Tube(MaterialSlot.Crystal, energyArc, [0.048f, 0.044f, 0.040f, 0.036f, 0.032f, 0.028f, 0.024f], 6),
            Spike(MaterialSlot.Stone, 0.11f * g, (king ? 0.56f : 0.42f) * g, 5)
                .Moved(Rot(10f, 0f, -26f) * At(0.92f * g, 0.16f, 0.16f)),
            Spike(MaterialSlot.Bone, 0.050f * g, (king ? 0.38f : 0.26f) * g, 5)
                .Moved(Rot(12f, 0f, -34f) * At(0.84f * g, 0.22f, 0.22f)),
        ], Id, face);
    }

    private static void AttachOcularisSeraphWings(UnitBuild u, Matrix4x4 face, bool elite, bool king)
    {
        float s = king ? 1.24f : elite ? 1.12f : 1f;
        AttachOcularisWingPair(u, face, 1.78f, 1.62f * s, 0.96f * s, 14f, (elite, king));
        AttachOcularisWingPair(u, face, 1.38f, 1.38f * s, -0.64f * s, -18f, (elite, king));

        if (!elite) return;
        AttachOcularisWingPair(u, face, 2.00f, 1.32f * s, 1.08f * s, 32f, (true, king));

        if (!king) return;
        AttachOcularisWingPair(u, face, 1.60f, 1.68f * s, 0.22f * s, 0f, (true, true));
    }

    private static void AttachOcularisWingPair(
        UnitBuild u, Matrix4x4 face, float y0, float reach, float lift, float tiltZ, (bool Elite, bool King) flags)
    {
        Vector2[] feather =
        [
            V(0.18f, 0.09f), V(0.50f * reach, (0.34f * lift) + 0.18f), V(reach, lift),
            V(0.76f * reach, (0.64f * lift) - 0.08f), V(0.94f * reach, (0.42f * lift) - 0.24f),
            V(0.62f * reach, (0.28f * lift) - 0.22f), V(0.74f * reach, (0.10f * lift) - 0.38f),
            V(0.36f * reach, -0.18f), V(0.16f, -0.06f),
        ];
        Vector3[] spar = new Curve(
            new(0.16f, 0.05f, 0.02f), new(0.46f * reach, (0.28f * lift) + 0.12f, -0.02f),
            new(0.78f * reach, (0.68f * lift) + 0.06f, -0.03f), new(reach, lift, -0.02f)).Path(6);

        Matrix4x4 mount = Rot(0f, 0f, tiltZ * 0.20f) * At(0f, y0, -0.26f);
        Symmetry.Pair(u, "shaft", [
            Slab(MaterialSlot.Hide, 0.054f, 0.010f, feather).Moved(mount),
            Slab(MaterialSlot.Cloth, 0.062f, 0.008f,
                V(0.24f, 0.04f), V(0.62f * reach, (0.34f * lift) + 0.08f),
                V(0.86f * reach, (0.72f * lift) - 0.01f), V(0.54f * reach, (0.22f * lift) - 0.14f)).Moved(mount),
            Tube(flags.Elite ? MaterialSlot.Bone : MaterialSlot.Armor, spar,
                [0.066f, 0.060f, 0.052f, 0.044f, 0.038f, 0.032f], 6).Moved(mount),
        ], Id, face);

        if (!flags.Elite) return;
        Vector3 eyePos = new(0.60f * reach, (0.34f * lift) - 0.04f, 0.05f);
        Symmetry.Pair(u, "shaft", [
            Slab(MaterialSlot.Abyss, 0.048f, 0.006f, Almond(0.115f, 0.065f)).Moved(At(eyePos) * mount),
            Slab(flags.King ? MaterialSlot.Lava : MaterialSlot.Crystal, 0.056f, 0.005f, Almond(0.076f, 0.044f))
                .Moved(At(eyePos + new Vector3(0f, 0f, 0.018f)) * mount),
        ], Id, face);
    }

    private static void AttachOcularisOrbitalRings(UnitBuild u, Matrix4x4 face, bool elite, bool king)
    {
        float g = king ? 1.12f : elite ? 1.06f : 1f;
        Matrix4x4 hub = At(0f, 1.62f, 0.02f) * face;

        // Outer architectural obsidian-and-bone orbital ring with 6 proud outward-pointing bone chevron claws (zero occluded chips!).
        Matrix4x4 outerM = Rot(84f, 18f, -12f) * hub;
        float rOut = 0.94f * g;
        u.Rigid("shaft", Torus.Of(MaterialSlot.Stone, rOut, 0.080f, 32, 8), outerM);
        u.Rigid("shaft", Torus.Of(MaterialSlot.Armor, rOut + 0.040f, 0.034f, 32, 6), outerM);
        AttachOcularisRingOrnaments(u, outerM, rOut + 0.04f, 6, MaterialSlot.Bone, 0.22f * g);

        // Middle counter-tilted obsidian + glowing amethyst interlocking ring (clean uninterrupted silhouette!).
        Matrix4x4 midM = Rot(74f, -26f, 24f) * hub;
        float rMid = 0.74f * g;
        u.Rigid("shaft", Torus.Of(MaterialSlot.Stone, rMid, 0.062f, 28, 7), midM);
        u.Rigid("shaft", Torus.Of(MaterialSlot.Crystal, rMid - 0.032f, 0.032f, 28, 6), midM);

        // Inner sleek dark-obsidian & cyan halo ring cleanly framing the central eye.
        Matrix4x4 innerM = Rot(88f, 8f, 6f) * hub;
        u.Rigid("crown", Torus.Of(MaterialSlot.Stone, 0.56f * g, 0.046f, 28, 7), innerM);
        u.Rigid("crown", Torus.Of(MaterialSlot.Energy, 0.52f * g, 0.028f, 28, 6), innerM);

        if (!elite) return;
        Matrix4x4 diagM = Rot(58f, 32f, -34f) * hub;
        u.Rigid("crown", Torus.Of(MaterialSlot.Bone, 0.84f * g, 0.044f, 28, 6), diagM);
        if (king)
        {
            Matrix4x4 crownRing = Rot(88f, 0f, 0f) * At(0f, 0.04f, -0.06f) * hub;
            u.Rigid("crown", Torus.Of(MaterialSlot.Lava, 1.08f * g, 0.050f, 34, 7), crownRing);
            AttachOcularisRingOrnaments(u, crownRing, 1.11f * g, 8, MaterialSlot.Energy, 0.24f * g);
        }
    }

    private static void AttachOcularisRingOrnaments(
        UnitBuild u, Matrix4x4 ringFrame, float radius, int count, MaterialSlot slot, float len)
    {
        for (int k = 0; k < count; k++)
        {
            float ang = (MathF.Tau * k / count) + (MathF.PI / count);
            float deg = ang * 180f / MathF.PI;
            Vector3 p = new(MathF.Cos(ang) * radius, 0f, MathF.Sin(ang) * radius);
            u.Rigid("shaft", Spike(slot, 0.056f, len, 5),
                Rot(0f, -deg, -90f) * At(p) * ringFrame);
        }
    }

    private static void AttachOcularisCentralEye(UnitBuild u, Matrix4x4 face, bool elite, bool king)
    {
        float g = king ? 1.12f : elite ? 1.06f : 1f;
        Matrix4x4 eye = At(0f, 1.62f, 0.14f) * face;

        u.Rigid("crown", Slab(MaterialSlot.Abyss, 0.26f * g, 0.018f, Almond(0.49f * g, 0.36f * g)), eye);
        u.Rigid("crown", Slab(MaterialSlot.Stone, 0.22f * g, 0.016f, Almond(0.54f * g, 0.40f * g)), At(0f, 0f, -0.04f) * eye);
        Vector3[] upperLid = new Curve(
            new(-0.50f * g, 0f, 0.12f), new(-0.22f * g, 0.35f * g, 0.22f),
            new(0.22f * g, 0.35f * g, 0.22f), new(0.50f * g, 0f, 0.12f)).Path(7);
        Vector3[] lowerLid = new Curve(
            new(-0.50f * g, 0f, 0.12f), new(-0.22f * g, -0.32f * g, 0.20f),
            new(0.22f * g, -0.32f * g, 0.20f), new(0.50f * g, 0f, 0.12f)).Path(7);
        u.Rigid("crown", Tube(MaterialSlot.Bone, upperLid, [0.032f, 0.056f, 0.068f, 0.072f, 0.068f, 0.056f, 0.032f], 7), eye);
        u.Rigid("crown", Tube(MaterialSlot.Plate, lowerLid, [0.028f, 0.046f, 0.054f, 0.056f, 0.054f, 0.046f, 0.028f], 7), eye);

        foreach (var (deg, len) in new[] { (-34f, 0.22f), (0f, 0.28f), (34f, 0.22f) })
        {
            float rad = deg * MathF.PI / 180f;
            Vector3 upP = new(MathF.Sin(rad) * 0.36f * g, (MathF.Cos(rad) * 0.30f + 0.02f) * g, 0.20f);
            u.Rigid("crown", Spike(MaterialSlot.Bone, 0.040f * g, len * g, 5), Rot(-12f, 0f, -deg) * At(upP) * eye);
        }

        // Colossal layered cosmic eye: almond sclera -> amethyst outer iris -> blazing magenta iris -> cyan halo -> slit pupil!
        u.Rigid("crown", Slab(MaterialSlot.Bone, 0.08f, 0.012f, Almond(0.41f * g, 0.29f * g)), At(0f, 0f, 0.16f * g) * eye);
        u.Rigid("crown", Slab(MaterialSlot.Crystal, 0.06f, 0.010f, Disc(0.265f * g, 16)), At(0f, 0f, 0.21f * g) * eye);
        u.Rigid("crown", Slab(MaterialSlot.Lava, 0.06f, 0.010f, Disc(0.205f * g, 16)), At(0f, 0f, 0.25f * g) * eye);
        u.Rigid("crown", Slab(MaterialSlot.Energy, 0.05f, 0.008f, Disc(0.118f * g, 14)), At(0f, 0f, 0.285f * g) * eye);
        Vector2[] slit = [V(0f, 0.21f * g), V(0.050f * g, 0f), V(0f, -0.21f * g), V(-0.050f * g, 0f)];
        u.Rigid("crown", Slab(MaterialSlot.Abyss, 0.06f, 0.006f, slit), At(0f, 0f, 0.322f * g) * eye);
        u.Rigid("crown", Ball(MaterialSlot.Bone, 0.038f * g, 8), At(-0.092f * g, 0.095f * g, 0.320f * g) * eye);

        AttachOcularisWeepingTears(u, eye, g, elite, king);
    }

    private static void AttachOcularisWeepingTears(UnitBuild u, Matrix4x4 eye, float g, bool elite, bool king)
    {
        // Lush, bold weeping streams of blazing magenta & amethyst void-energy curving proudly in front of the lower rings!
        Vector3[] tearMid = new Curve(
            new(0f, -0.26f * g, 0.24f), new(-0.04f, -0.62f * g, 0.26f),
            new(0.03f, -0.98f * g, 0.22f), new(0f, -1.36f * g, 0.14f)).Path(7);
        Vector3[] tearSide = new Curve(
            new(0.18f * g, -0.22f * g, 0.24f), new(0.24f * g, -0.54f * g, 0.24f),
            new(0.18f * g, -0.88f * g, 0.20f), new(0.12f * g, -1.26f * g, 0.14f)).Path(7);
        u.Rigid("crown", Tube(MaterialSlot.Lava, tearMid, [0.058f, 0.052f, 0.048f, 0.044f, 0.040f, 0.036f, 0.032f], 7), eye);
        Symmetry.Pair(u, "crown", [
            Tube(MaterialSlot.Crystal, tearSide, [0.046f, 0.042f, 0.038f, 0.036f, 0.034f, 0.032f, 0.028f], 6),
            Ball(MaterialSlot.Lava, 0.052f * g, 0.072f * g, 0.048f * g, 8, 5).Moved(At(0.20f * g, -0.78f * g, 0.22f)),
        ], Id, eye);
        if (elite || king)
        {
            u.Rigid("crown", Ball(MaterialSlot.Energy, 0.054f * g, 0.078f * g, 0.050f * g, 8, 5),
                At(0f, -1.04f * g, 0.22f) * eye);
        }
    }

    private static void AttachOcularisSatelliteEyes(UnitBuild u, Matrix4x4 face, bool elite, bool king)
    {
        float g = king ? 1.12f : elite ? 1.06f : 1f;
        Matrix4x4 hub = At(0f, 1.62f, 0.08f) * face;

        AttachSatelliteEyePair(u, hub, new(0.98f * g, 0.56f * g, 0.08f), new(0.70f * g, 0.36f * g, -0.02f), 0.175f * g, MaterialSlot.Lava, -14f);
        AttachSatelliteEyePair(u, hub, new(0.94f * g, -0.52f * g, 0.10f), new(0.66f * g, -0.34f * g, -0.02f), 0.165f * g, MaterialSlot.Energy, 14f);

        if (!elite) return;
        AttachSatelliteEyePair(u, hub, new(1.20f * g, 0.04f, 0.04f), new(0.86f * g, 0.02f, -0.04f), 0.185f * g, MaterialSlot.Crystal, 0f);

        if (!king) return;
        Matrix4x4 apex = At(0f, 1.12f * g, 0.04f) * hub;
        u.Rigid("crown", Tube(MaterialSlot.Stone, [new(0f, 0.64f * g, -0.04f), new(0f, 0.96f * g, 0.02f)], [0.058f, 0.044f], 6), hub);
        Vector3[] crescent = new Curve(
            new(-0.36f * g, 0.14f * g, -0.02f), new(-0.22f * g, -0.22f * g, 0f),
            new(0.22f * g, -0.22f * g, 0f), new(0.36f * g, 0.14f * g, -0.02f)).Path(7);
        u.Rigid("crown", Tube(MaterialSlot.Bone, crescent, [0.024f, 0.046f, 0.058f, 0.062f, 0.058f, 0.046f, 0.024f], 7), apex);
        u.Rigid("crown", Spike(MaterialSlot.Bone, 0.052f * g, 0.34f * g, 5), At(0f, 0.20f * g, -0.02f) * apex);
        AttachSingleSatelliteEye(u, apex, 0.23f * g, MaterialSlot.Lava, 0f);
    }

    private static void AttachSatelliteEyePair(
        UnitBuild u, Matrix4x4 hub, Vector3 pos, Vector3 anchor, float r, MaterialSlot iris, float tilt)
    {
        Vector3 mid = Vector3.Lerp(anchor, pos, 0.5f) + new Vector3(0.06f, 0.06f, 0f);
        Symmetry.Pair(u, "crown", [
            Tube(MaterialSlot.Stone, [anchor, mid, pos], [0.048f, 0.040f, 0.036f], 6),
            Tube(MaterialSlot.Crystal, [anchor, mid + new Vector3(0f, -0.025f, 0.03f), pos], [0.026f, 0.024f, 0.022f], 5),
        ], Id, hub);
        AttachSingleSatelliteEye(u, At(pos) * hub, r, iris, tilt);
        AttachSingleSatelliteEye(u, At(new Vector3(-pos.X, pos.Y, pos.Z)) * hub, r, iris, -tilt);
    }

    private static void AttachSingleSatelliteEye(UnitBuild u, Matrix4x4 at, float r, MaterialSlot iris, float tilt)
    {
        Matrix4x4 m = Rot(0f, 0f, tilt) * at;
        u.Rigid("crown", Slab(MaterialSlot.Stone, r * 0.60f, 0.010f, Almond(r * 1.48f, r * 0.96f)), m);
        u.Rigid("crown", Slab(MaterialSlot.Abyss, r * 0.64f, 0.008f, Almond(r * 1.24f, r * 0.78f)), At(0f, 0f, r * 0.14f) * m);
        u.Rigid("crown", Tube(MaterialSlot.Bone,
            [new(-r * 1.38f, 0f, r * 0.26f), new(0f, r * 0.86f, r * 0.36f), new(r * 1.38f, 0f, r * 0.26f)],
            [r * 0.12f, r * 0.18f, r * 0.12f], 6), m);
        u.Rigid("crown", Slab(iris, r * 0.24f, 0.006f, Disc(r * 0.68f, 12)), At(0f, 0f, r * 0.44f) * m);
        u.Rigid("crown", Slab(MaterialSlot.Energy, r * 0.18f, 0.005f, Disc(r * 0.38f, 10)), At(0f, 0f, r * 0.54f) * m);
        Vector2[] slit = [V(0f, r * 0.62f), V(r * 0.18f, 0f), V(0f, -r * 0.62f), V(-r * 0.18f, 0f)];
        u.Rigid("crown", Slab(MaterialSlot.Abyss, r * 0.20f, 0.004f, slit), At(0f, 0f, r * 0.64f) * m);
    }

    private static Vector2[] Almond(float rx, float ry) =>
    [
        V(-rx, 0f), V(-rx * 0.58f, ry * 0.78f), V(0f, ry), V(rx * 0.58f, ry * 0.78f),
        V(rx, 0f), V(rx * 0.58f, -ry * 0.78f), V(0f, -ry), V(-rx * 0.58f, -ry * 0.78f),
    ];

    private static Vector2[] Disc(float radius, int sides)
    {
        var pts = new Vector2[sides];
        for (int k = 0; k < sides; k++)
        {
            float a = MathF.Tau * k / sides;
            pts[k] = new Vector2(MathF.Cos(a) * radius, MathF.Sin(a) * radius);
        }
        return pts;
    }
}
