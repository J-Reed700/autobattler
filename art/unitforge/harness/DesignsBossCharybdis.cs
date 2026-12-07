using System.Numerics;
using AstralBreach.Art.Units.Profile;
using PixelForge.Palette;
using PixelForge.Sdf;
using PixelForge.Shading;
using static Kit;

/// <summary>
/// Charybdis, The Abyssal Void Leviathan (<c>boss_charybdis</c>): Act 4 Colossal Mythic Sea-Serpent &amp; Cosmic
/// Kraken rendered natively at 512×512 on <see cref="StructureRig"/>, sculpted in true 3D lunging 3/4 southwest out
/// of a swirling multi-hex dimensional maelstrom across all tiers. Arching armored rear serpent coil in the northeast,
/// massive lunging S-curved armored torso with bioluminescent cyan gill-vents, elongated angular sea-dragon head with
/// flaring swept-back coral-violet fin frills, roaring fanged abyssal maw, asymmetrical lashing kraken tentacles
/// (2 Standard, 4 with cyan suction nodes on Elite, 6 with Void-Vortex Rift Halo and jaw Singularity Orb on Champion).
/// </summary>
public static partial class Designs
{
    /// <summary>Builds <c>boss_charybdis</c> across Standard, Elite, and Champion tiers.</summary>
    private static UnitBuild BossCharybdis(Tier tier)
    {
        bool elite = tier >= Tier.Elite, king = tier == Tier.Champion;
        float top = king ? 2.90f : elite ? 2.64f : 2.42f;
        var u = StyleCharybdis(new UnitBuild(new StructureRig(0.42f, 1.76f, top, 0.50f), UnitFaction.Eclipse))
            .Colossal().Standing(ProceduralRig.Idle, 0f).Scaled(2.06f * tier.Size());

        Matrix4x4 view = ViewerFrame.On(u, "base", Vector3.Zero);
        Matrix4x4 sw = Rot(0f, -44f, 0f) * view;
        AttachCharybdisMaelstromBase(u, sw, elite, king);
        AttachCharybdisSerpentBody(u, sw, elite, king);
        AttachCharybdisTendrils(u, sw, elite, king);
        AttachCharybdisHead(u, sw, elite, king);
        if (king) AttachCharybdisVoidHalo(u, view);
        return u;
    }

    private static UnitBuild StyleCharybdis(UnitBuild u)
    {
        var tealRamp = new RampStyle(4, 0.28f, 0.06f, 6f, 1.25f);
        var magentaRamp = new RampStyle(4, 0.26f, 0.06f, 6f, 1.25f);
        var violetRamp = new RampStyle(4, 0.28f, 0.05f, 6f, 1.20f);
        return u
            .Style(MaterialSlot.Abyss, TwoTone.Of("#060410", 0.04f, 0.02f))
            .Style(MaterialSlot.Hide, TwoTone.Of("#181738", 0.09f, 0.04f))
            .Style(MaterialSlot.Armor, TwoTone.Of("#2c4476", 0.10f, 0.04f))
            .Style(MaterialSlot.Plate, TwoTone.Of("#4c90a8", 0.10f, 0.04f))
            .Style(MaterialSlot.Cloth, TwoTone.Of("#501e74", 0.10f, 0.04f))
            .Style(MaterialSlot.Bone, TwoTone.Of("#e2eef0", 0.10f, 0.04f))
            .Style(MaterialSlot.Energy, new SurfaceStyle(
                PaletteRamp.Create(Rgb.FromHex("#24f2ff"), tealRamp), 0f, 1f, true))
            .Style(MaterialSlot.Lava, new SurfaceStyle(
                PaletteRamp.Create(Rgb.FromHex("#ff38c8"), magentaRamp), 0f, 1f, true))
            .Style(MaterialSlot.Crystal, new SurfaceStyle(
                PaletteRamp.Create(Rgb.FromHex("#9846ff"), violetRamp), 0f, 1f, true))
            .Glow(Rgb.FromHex("#24f2ff")).Backdropped(Rgb.FromHex("#0a0a22"));
    }

    private static void AttachCharybdisMaelstromBase(UnitBuild u, Matrix4x4 sw, bool elite, bool king)
    {
        float g = king ? 1.16f : elite ? 1.08f : 1f;
        // Wide multi-hex churning void maelstrom pool + tiered tilted violet & cyan vortex rings!
        Vector2[] pool = [V(0f, 0.02f), V(1.12f * g, 0.04f), V(1.18f * g, 0.16f), V(0.92f * g, 0.26f), V(0f, 0.28f)];
        u.Rigid("base", Shape.Lathe(MaterialSlot.Abyss, pool, 24, smoothProfile: true), At(0f, 0f, -0.06f) * sw);
        u.Rigid("base", Torus.Of(MaterialSlot.Crystal, 1.02f * g, 0.078f, 28, 8), Rot(4f, 0f, -5f) * At(0f, 0.18f, -0.04f) * sw);
        u.Rigid("base", Torus.Of(MaterialSlot.Energy, 0.78f * g, 0.064f, 26, 8), Rot(-5f, 0f, 6f) * At(0f, 0.28f, 0.02f) * sw);

        // Surging asymmetric dimensional vortex wave crests splashing up around the erupting leviathan!
        Vector3[] waveNear = new Curve(
            new(0.28f * g, 0.16f, 0.78f * g), new(0.96f * g, 0.24f, 0.44f * g),
            new(1.14f * g, 0.48f, -0.18f * g), new(0.76f * g, 0.72f, -0.68f * g)).Path(7);
        Vector3[] waveFar = new Curve(
            new(-0.36f * g, 0.18f, 0.76f * g), new(-0.98f * g, 0.30f, 0.36f * g),
            new(-1.12f * g, 0.54f, -0.24f * g), new(-0.74f * g, 0.76f, -0.64f * g)).Path(7);
        u.Rigid("base", Tube(MaterialSlot.Energy, waveNear, [0.064f, 0.058f, 0.052f, 0.044f, 0.036f, 0.026f, 0.016f], 7), sw);
        u.Rigid("base", Tube(MaterialSlot.Crystal, waveFar, [0.060f, 0.054f, 0.048f, 0.040f, 0.032f, 0.024f, 0.014f], 7), sw);
        if (king)
        {
            u.Rigid("base", Torus.Of(MaterialSlot.Lava, 1.18f * g, 0.048f, 30, 7), At(0f, 0.12f, -0.04f) * sw);
        }
    }

    private static void AttachCharybdisSerpentBody(UnitBuild u, Matrix4x4 sw, bool elite, bool king)
    {
        float w = king ? 1.14f : elite ? 1.07f : 1f;
        AttachCharybdisRearCoil(u, sw, w, elite);
        AttachCharybdisLungingNeck(u, sw, w, elite, king);
    }

    private static void AttachCharybdisRearCoil(UnitBuild u, Matrix4x4 sw, float w, bool elite)
    {
        // MASSIVE rear arching sea-serpent coil erupting in the northeast (-Z) and plunging toward the center!
        Vector3[] rearCoil = new Curve(
            new(0.18f * w, 0.20f, -1.06f * w), new(0.28f * w, 1.18f * w, -0.78f * w),
            new(0.12f * w, 1.08f * w, -0.24f * w), new(0.04f * w, 0.36f, 0.06f)).Path(9);
        u.Soft(Shape.Sweep(MaterialSlot.Hide, rearCoil,
            [0.24f * w, 0.30f * w, 0.34f * w, 0.34f * w, 0.32f * w, 0.30f * w, 0.28f * w, 0.25f * w, 0.22f * w],
            [0.22f * w, 0.28f * w, 0.32f * w, 0.32f * w, 0.30f * w, 0.28f * w, 0.26f * w, 0.23f * w, 0.20f * w],
            12, Vector3.UnitX), sw, "base");

        for (int k = 1; k <= 6; k++)
        {
            Vector3 p = rearCoil[k];
            MaterialSlot slot = (k % 2 == 0) ? MaterialSlot.Plate : MaterialSlot.Armor;
            u.Rigid("base", Ball(slot, 0.32f * w, 0.16f * w, 0.20f * w, 10, 6), At(p + new Vector3(0f, 0.16f * w, 0f)) * sw);
            if (k % 2 == 0)
            {
                u.Rigid("base", Spike(MaterialSlot.Bone, 0.056f * w, (elite ? 0.36f : 0.26f) * w, 5),
                    Rot(-26f, 0f, -8f) * At(p + new Vector3(0f, 0.28f * w, 0f)) * sw);
                u.Rigid("base", Ball(MaterialSlot.Energy, 0.052f * w, 8), At(p + new Vector3(0.28f * w, 0.02f, 0f)) * sw);
            }
        }
    }

    private static void AttachCharybdisLungingNeck(UnitBuild u, Matrix4x4 sw, float w, bool elite, bool king)
    {
        // HUGE lunging S-curved armored leviathan torso & neck rearing up and lunging violently forward-southwest (+Z)!
        Vector3[] neck = new Curve(
            new(-0.04f * w, 0.26f, 0.08f), new(-0.02f * w, 0.96f, -0.26f * w),
            new(0f, 1.66f, 0.10f * w), new(0f, 1.96f, 0.64f * w)).Path(10);
        u.Soft(Shape.Sweep(MaterialSlot.Hide, neck,
            [0.38f * w, 0.36f * w, 0.34f * w, 0.32f * w, 0.30f * w, 0.29f * w, 0.28f * w, 0.27f * w, 0.27f * w, 0.28f * w],
            [0.34f * w, 0.32f * w, 0.30f * w, 0.28f * w, 0.27f * w, 0.26f * w, 0.26f * w, 0.25f * w, 0.25f * w, 0.26f * w],
            14, Vector3.UnitZ), sw, "shaft");

        for (int k = 1; k <= 8; k++)
        {
            Vector3 p = neck[k];
            float swW = (0.33f - (k * 0.010f)) * w;
            MaterialSlot scSlot = (k % 2 == 0) ? MaterialSlot.Plate : MaterialSlot.Armor;
            Vector2[] scute = [V(-swW, 0.05f), V(0f, -0.07f), V(swW, 0.05f), V(swW * 0.85f, 0.11f), V(0f, 0.02f), V(-swW * 0.85f, 0.11f)];
            u.Rigid("shaft", Slab(scSlot, 0.14f, 0.016f, scute), Rot(-12f, 0f, 0f) * At(p + new Vector3(0f, -0.02f, 0.22f * w)) * sw);
            if (k >= 3 && k % 2 == 1)
            {
                u.Rigid("shaft", Spike(MaterialSlot.Bone, 0.052f * w, (king ? 0.38f : elite ? 0.30f : 0.22f) * w, 5),
                    Rot(-64f, 0f, 0f) * At(p + new Vector3(0f, 0.06f, -0.22f * w)) * sw);
            }
            if (k >= 2 && k <= 7 && k % 2 == 0)
            {
                Symmetry.Pair(u, "shaft", Box(MaterialSlot.Energy, 0.056f, 0.095f * w, 0.16f * w, 0.010f)
                    .Moved(Rot(0f, 0f, -14f) * At(p + new Vector3(swW * 0.96f, 0f, 0.02f))), Id, sw);
            }
        }
    }

    private static void AttachCharybdisTendrils(UnitBuild u, Matrix4x4 sw, bool elite, bool king)
    {
        float r = king ? 1.12f : elite ? 1.06f : 1f;
        // Standard: 2 massive lashing kraken tentacles flaring wide outside the serpent's silhouette!
        Vector3[] farStrike = new Curve(
            new(-0.56f * r, 0.24f, 0.54f * r), new(-1.18f * r, 0.34f, 0.78f * r),
            new(-1.42f * r, 0.88f, 0.82f * r), new(-1.08f * r, 1.42f * r, 0.88f * r)).Path(9);
        AttachOneCharybdisTendril(u, sw, farStrike, 0.170f, (MaterialSlot.Hide, MaterialSlot.Cloth), (elite, king));

        Vector3[] nearLash = new Curve(
            new(0.68f * r, 0.24f, 0.18f * r), new(1.36f * r, 0.44f, 0.08f * r),
            new(1.56f * r, 1.12f, -0.02f), new(1.18f * r, 1.66f * r, 0.22f * r)).Path(9);
        AttachOneCharybdisTendril(u, sw, nearLash, 0.168f, (MaterialSlot.Hide, MaterialSlot.Cloth), (elite, king));

        if (!elite) return;
        // Elite: 4 armored kraken tendrils — soaring rear-right tentacle + high left flanking coil!
        Vector3[] rearRight = new Curve(
            new(0.70f * r, 0.26f, -0.50f * r), new(1.48f * r, 0.64f, -0.68f * r),
            new(1.66f * r, 1.56f, -0.44f * r), new(1.28f * r, 2.18f * r, -0.14f)).Path(9);
        AttachOneCharybdisTendril(u, sw, rearRight, 0.155f, (MaterialSlot.Armor, MaterialSlot.Hide), (true, king));

        Vector3[] farHigh = new Curve(
            new(-0.62f * r, 0.24f, 0.02f), new(-1.32f * r, 0.58f, -0.08f * r),
            new(-1.52f * r, 1.40f, -0.10f * r), new(-1.12f * r, 1.98f * r, 0.16f * r)).Path(9);
        AttachOneCharybdisTendril(u, sw, farHigh, 0.150f, (MaterialSlot.Armor, MaterialSlot.Hide), (true, king));

        if (!king) return;
        // Champion: 6 writhing cosmic abyssal tendrils arching high behind the Dimensional Void-Vortex Halo!
        Vector3[] crownRight = new Curve(
            new(0.56f * r, 0.34f, -0.78f * r), new(1.42f * r, 1.12f, -0.92f * r),
            new(1.54f * r, 2.18f, -0.66f * r), new(0.98f * r, 2.74f * r, -0.32f * r)).Path(9);
        AttachOneCharybdisTendril(u, sw, crownRight, 0.144f, (MaterialSlot.Hide, MaterialSlot.Armor), (true, true));

        Vector3[] crownLeft = new Curve(
            new(-0.56f * r, 0.34f, -0.58f * r), new(-1.36f * r, 1.16f, -0.64f * r),
            new(-1.50f * r, 2.16f, -0.36f * r), new(-0.96f * r, 2.68f * r, -0.08f)).Path(9);
        AttachOneCharybdisTendril(u, sw, crownLeft, 0.142f, (MaterialSlot.Hide, MaterialSlot.Armor), (true, true));
    }

    private static void AttachOneCharybdisTendril(
        UnitBuild u, Matrix4x4 sw, Vector3[] path, float baseR,
        (MaterialSlot Outer, MaterialSlot Inner) slots, (bool Elite, bool King) tierFlags)
    {
        float[] rad =
        [
            baseR, baseR * 0.92f, baseR * 0.82f, baseR * 0.72f, baseR * 0.62f,
            baseR * 0.50f, baseR * 0.40f, baseR * 0.30f, 0.038f,
        ];
        Vector3[] inner = path.Select(p => p + new Vector3(0f, -0.015f, 0.052f)).ToArray();
        float[] innerRad = rad.Select(x => x * 0.68f).ToArray();
        u.Rigid("base", Tube(slots.Outer, path, rad, 8), sw);
        u.Rigid("base", Tube(slots.Inner, inner, innerRad, 6), sw);

        if (!tierFlags.Elite) return;
        for (int k = 2; k <= 6; k += 2)
        {
            MaterialSlot nodeSlot = (tierFlags.King && k == 4) ? MaterialSlot.Lava : MaterialSlot.Energy;
            u.Rigid("base", Ball(nodeSlot, rad[k] * 0.56f, 8), At(inner[k] + new Vector3(0f, 0f, 0.048f)) * sw);
        }
        if (tierFlags.King)
        {
            u.Rigid("base", Spike(MaterialSlot.Bone, 0.042f, 0.26f, 5), Rot(12f, 0f, 16f) * At(path[^1]) * sw);
        }
    }

    private static void AttachCharybdisHead(UnitBuild u, Matrix4x4 sw, bool elite, bool king)
    {
        float g = king ? 1.14f : elite ? 1.07f : 1f;
        // Predatory lunging sea-dragon / kraken head angled forward-southwest with roaring jaws pitched open!
        Matrix4x4 head = Rot(7f, 0f, 0f) * At(0f, 2.04f, 0.74f) * sw;

        // Sleek sculpted angular sea-leviathan cranium with arched sea-teal brow ridges & cheek armor!
        u.Rigid("crown", Ball(MaterialSlot.Armor, 0.30f * g, 0.27f * g, 0.28f * g, 14, 8), At(0f, 0.08f * g, -0.02f * g) * head);
        Symmetry.Pair(u, "crown", [
            Slab(MaterialSlot.Plate, 0.34f * g, 0.018f,
                V(0.02f * g, 0.23f * g), V(0.36f * g, 0.34f * g), V(0.40f * g, 0.22f * g), V(0.04f * g, 0.19f * g))
                .Moved(At(0f, 0.02f * g, 0.10f * g)),
            Slab(MaterialSlot.Plate, 0.24f * g, 0.014f,
                V(0.24f * g, 0.02f * g), V(0.40f * g, -0.06f * g), V(0.30f * g, -0.18f * g), V(0.18f * g, -0.06f * g))
                .Moved(At(0f, 0f, 0.06f * g)),
        ], Id, head);

        // Deep, wide, completely proud & unobstructed Abyss orbital trench directly under the arched brow plates!
        u.Rigid("crown", Box(MaterialSlot.Abyss, 0.48f * g, 0.195f * g, 0.22f * g, 0.012f),
            At(0f, 0.132f * g, 0.28f * g) * head);
        Matrix4x4 eyeAt = At(0.04f * g, 0.144f * g, 0.395f * g) * head;
        u.With(Faces.CharybdisEyes(eyeAt.Translation, Vector3.TransformNormal(Vector3.UnitZ, head))
            with { Seat = Seat.On("crown") });

        AttachCharybdisMawAndFins(u, head, g, elite, king);
    }

    private static void AttachCharybdisMawAndFins(UnitBuild u, Matrix4x4 head, float g, bool elite, bool king)
    {
        // Elongated predatory sea-dragon snout thrusting forward-southwest cleanly BELOW the eye trench!
        Vector3[] snout = [new(0f, -0.03f * g, 0.18f * g), new(0f, -0.025f * g, 0.48f * g), new(0f, -0.015f * g, 0.76f * g)];
        u.Rigid("crown", Shape.Sweep(MaterialSlot.Armor, snout,
            [0.28f * g, 0.23f * g, 0.165f * g], [0.110f * g, 0.095f * g, 0.080f * g], 10, Vector3.UnitY), head);
        u.Rigid("crown", Box(MaterialSlot.Plate, 0.24f * g, 0.064f * g, 0.48f * g, 0.014f), At(0f, 0.004f * g, 0.54f * g) * head);
        u.Rigid("crown", Spike(MaterialSlot.Bone, 0.048f * g, 0.22f * g, 5),
            Rot(-22f, 0f, 0f) * At(0f, 0.042f * g, 0.71f * g) * head);

        // Deep void-dark gaping abyssal gullet + glowing cyan-magenta throat core / Singularity Orb INSIDE behind the fangs!
        u.Rigid("crown", Box(MaterialSlot.Abyss, 0.34f * g, 0.28f * g, 0.34f * g, 0.016f), At(0f, -0.22f * g, 0.22f * g) * head);
        u.Rigid("crown", Ball(MaterialSlot.Energy, (king ? 0.140f : 0.105f) * g, (king ? 0.115f : 0.085f) * g, 0.12f * g, 12, 6),
            At(0f, -0.20f * g, (king ? 0.42f : 0.38f) * g) * head);
        u.Rigid("crown", Ball(MaterialSlot.Lava, (king ? 0.092f : 0.060f) * g, (king ? 0.080f : 0.050f) * g, 0.09f * g, 10, 6),
            At(0f, -0.20f * g, (king ? 0.47f : 0.42f) * g) * head);

        // Wide-open hinged sea-monster lower jaw (38°) with sea-teal armored chin rim so the open maw reads boldly!
        Matrix4x4 jaw = Rot(38f, 0f, 0f) * At(0f, -0.20f * g, 0.16f * g) * head;
        u.Rigid("crown", Box(MaterialSlot.Armor, 0.28f * g, 0.095f * g, 0.58f * g, 0.016f), At(0f, -0.055f * g, 0.29f * g) * jaw);
        u.Rigid("crown", Box(MaterialSlot.Plate, 0.22f * g, 0.052f * g, 0.52f * g, 0.012f), At(0f, -0.094f * g, 0.31f * g) * jaw);
        u.Rigid("crown", Spike(MaterialSlot.Bone, 0.040f * g, 0.16f * g, 5),
            Rot(155f, 0f, 0f) * At(0f, -0.095f * g, 0.55f * g) * jaw);

        // Dense staggered viperfish-dragon rows of curved razor-sharp ivory fangs along BOTH upper & lower jaws!
        Symmetry.Pair(u, "crown", [
            Spike(MaterialSlot.Bone, 0.026f * g, 0.140f * g, 5).Moved(Rot(180f) * At(0.056f * g, -0.070f * g, 0.74f * g)),
            Spike(MaterialSlot.Bone, 0.038f * g, 0.200f * g, 5).Moved(Rot(180f) * At(0.125f * g, -0.070f * g, 0.69f * g)),
            Spike(MaterialSlot.Bone, 0.028f * g, 0.145f * g, 5).Moved(Rot(180f) * At(0.155f * g, -0.075f * g, 0.56f * g)),
            Spike(MaterialSlot.Bone, 0.033f * g, 0.175f * g, 5).Moved(Rot(180f) * At(0.170f * g, -0.075f * g, 0.44f * g)),
            Spike(MaterialSlot.Bone, 0.026f * g, 0.130f * g, 5).Moved(Rot(180f) * At(0.176f * g, -0.075f * g, 0.32f * g)),
        ], Id, head);
        Symmetry.Pair(u, "crown", [
            Spike(MaterialSlot.Bone, 0.036f * g, 0.185f * g, 5).Moved(At(0.105f * g, -0.010f * g, 0.52f * g)),
            Spike(MaterialSlot.Bone, 0.028f * g, 0.140f * g, 5).Moved(At(0.132f * g, -0.010f * g, 0.40f * g)),
            Spike(MaterialSlot.Bone, 0.028f * g, 0.145f * g, 5).Moved(At(0.148f * g, -0.010f * g, 0.28f * g)),
            Spike(MaterialSlot.Bone, 0.024f * g, 0.120f * g, 5).Moved(At(0.155f * g, -0.010f * g, 0.16f * g)),
        ], Id, jaw);

        AttachCharybdisFinFrills(u, head, g, elite, king);
    }

    private static void AttachCharybdisFinFrills(UnitBuild u, Matrix4x4 head, float g, bool elite, bool king)
    {
        // Sweeping jagged coral-violet & bone fin frills angled broadside on both flanks of the 3/4 skull!
        float f = king ? 1.32f : elite ? 1.16f : 1f;
        Vector2[] finWeb =
        [
            V(0.18f * g, 0.18f * g), V(0.62f * f, 0.48f * f), V(0.52f * f, 0.24f * f),
            V(0.74f * f, 0.12f * f), V(0.56f * f, -0.04f * f), V(0.66f * f, -0.22f * f),
            V(0.32f * f, -0.14f * f), V(0.18f * g, -0.08f * g),
        ];
        // Near (+X) fin swept back-right broadside to camera; Far (-X) fin angled broadside up-left!
        Matrix4x4 nearFin = Rot(0f, 40f, 0f) * At(0.10f * g, 0.02f * g, -0.08f * g) * head;
        Matrix4x4 farFin = Rot(0f, 34f, 0f) * At(-0.10f * g, 0.02f * g, -0.08f * g) * head;
        u.Rigid("crown", Slab(MaterialSlot.Cloth, 0.046f, 0.010f, finWeb), nearFin);
        u.Rigid("crown", Slab(MaterialSlot.Cloth, 0.046f, 0.010f, finWeb), Mirror * farFin);
        foreach (var (ang, y, len) in new[] { (-44f, 0.18f, 0.48f), (-78f, 0.04f, 0.46f), (-112f, -0.08f, 0.40f) })
        {
            u.Rigid("crown", Spike(MaterialSlot.Bone, 0.044f * g, len * f, 5), Rot(0f, 0f, ang) * At(0.20f * g, y * g, 0.02f) * nearFin);
            u.Rigid("crown", Spike(MaterialSlot.Bone, 0.044f * g, len * f, 5), Rot(0f, 0f, ang) * At(0.20f * g, y * g, 0.02f) * Mirror * farFin);
        }

        // Towering jagged dorsal crown-crest surging back from the brow!
        float ch = king ? 0.62f : elite ? 0.46f : 0.32f;
        Vector2[] crest =
        [
            V(-0.16f * g, 0.24f * g), V(-0.24f * g, (0.24f + ch * 0.72f) * g), V(-0.08f * g, (0.24f + ch * 0.44f) * g),
            V(0f, (0.24f + ch) * g), V(0.08f * g, (0.24f + ch * 0.44f) * g), V(0.24f * g, (0.24f + ch * 0.72f) * g),
            V(0.16f * g, 0.24f * g),
        ];
        u.Rigid("crown", Slab(MaterialSlot.Bone, 0.072f, 0.014f, crest), Rot(-18f, 0f, 0f) * At(0f, 0f, 0.04f) * head);
        if (elite) u.Rigid("crown", Ball(MaterialSlot.Energy, 0.074f * g, 10), At(0f, 0.38f * g, 0.10f * g) * head);
        if (king) u.Rigid("crown", Ball(MaterialSlot.Lava, 0.052f * g, 8), At(0f, 0.38f * g, 0.16f * g) * head);
    }

    private static void AttachCharybdisVoidHalo(UnitBuild u, Matrix4x4 view)
    {
        // Cracking double-ringed Dimensional Void-Vortex Rift Halo angled 3/4 behind the rearing serpent!
        Matrix4x4 halo = Rot(0f, -20f, 0f) * At(-0.04f, 2.18f, -0.34f) * view;
        u.Rigid("crown", Torus.Of(MaterialSlot.Crystal, 0.96f, 0.060f, 32, 8).Moved(Rot(90f)), halo);
        u.Rigid("crown", Torus.Of(MaterialSlot.Energy, 0.74f, 0.048f, 28, 7).Moved(Rot(90f)), At(0f, 0f, 0.02f) * halo);
        for (int k = 0; k < 9; k++)
        {
            float deg = -84f + (k * 21f), rad = deg * MathF.PI / 180f;
            float len = (k % 2 == 0) ? 0.38f : 0.26f;
            MaterialSlot slot = (k % 2 == 0) ? MaterialSlot.Energy : MaterialSlot.Lava;
            Vector3 p = new(MathF.Sin(rad) * 0.97f, MathF.Cos(rad) * 0.97f, 0f);
            u.Rigid("crown", Spike(slot, 0.050f, len, 5).Moved(Rot(0f, 0f, -deg - 16f) * At(p)), halo);
        }
    }
}
