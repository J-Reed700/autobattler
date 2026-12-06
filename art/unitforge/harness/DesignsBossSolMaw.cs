using System.Numerics;
using AstralBreach.Art.Units.Profile;
using PixelForge.Palette;
using PixelForge.Sdf;
using PixelForge.Shading;
using static Kit;

/// <summary>
/// Sol-Maw, The Astral Dreadwyrm (<c>boss_sol_maw</c>): Act 4 Colossal Mythic Dragon boss rendered natively at
/// 512×512 on <see cref="StructureRig"/>, sculpted in true 3D facing 3/4 southwest across all tiers. Massive
/// multi-hex volcanic crag perch, deep muscular quadruped dragon body extending diagonally from northeast haunches
/// and sweeping barbed tail to a blazing molten furnace chest and planted clawed forelegs on the southwest front,
/// coiled S-curved neck with dorsal spines, elongated horned dragon snout roaring southwest, asymmetrical sweeping
/// bat-dragon wings, and a Champion golden dreadwyrm crown with radiant solar corona.
/// </summary>
public static partial class Designs
{
    /// <summary>Builds <c>boss_sol_maw</c> across Standard, Elite, and Champion tiers.</summary>
    private static UnitBuild BossSolMaw(Tier tier)
    {
        bool elite = tier >= Tier.Elite, king = tier == Tier.Champion;
        float top = king ? 2.86f : elite ? 2.64f : 2.46f;
        var u = StyleSolMaw(new UnitBuild(new StructureRig(0.46f, 1.88f, top, 0.50f), UnitFaction.Forge))
            .Colossal().Standing(ProceduralRig.Idle, 0f).Scaled(2.04f * tier.Size());

        Matrix4x4 view = ViewerFrame.On(u, "base", Vector3.Zero);
        Matrix4x4 sw = Rot(0f, -44f, 0f) * view;
        AttachSolMawCragAndTail(u, sw, elite, king);
        AttachSolMawFurnaceTorso(u, sw, elite, king);
        AttachSolMawLimbs(u, sw, elite, king);
        AttachSolMawNeckAndHead(u, sw, elite, king);
        AttachSolMawWings(u, sw, elite, king);
        if (king) AttachSolMawSolarHalo(u, view);
        return u;
    }

    private static UnitBuild StyleSolMaw(UnitBuild u)
    {
        var lavaRamp = new RampStyle(4, 0.28f, 0.06f, 8f, 1.25f);
        var solarRamp = new RampStyle(4, 0.24f, 0.08f, 4f, 1.15f);
        return u
            .Style(MaterialSlot.Abyss, TwoTone.Of("#0b0709", 0.04f, 0.02f))
            .Style(MaterialSlot.Stone, TwoTone.Of("#292128", 0.09f, 0.04f))
            .Style(MaterialSlot.Hide, TwoTone.Of("#2c2330", 0.09f, 0.04f))
            .Style(MaterialSlot.Cloth, TwoTone.Of("#681d22", 0.10f, 0.04f))
            .Style(MaterialSlot.Armor, TwoTone.Of("#9e5a2a", 0.10f, 0.04f))
            .Style(MaterialSlot.Trim, TwoTone.Of("#e4a842", 0.10f, 0.04f))
            .Style(MaterialSlot.Gold, TwoTone.Of("#f4c658", 0.10f, 0.04f))
            .Style(MaterialSlot.Bone, TwoTone.Of("#f4e8ce", 0.09f, 0.04f))
            .Style(MaterialSlot.Lava, new SurfaceStyle(PaletteRamp.Create(Rgb.FromHex("#ff6818"), lavaRamp), 0f, 1f, true))
            .Style(MaterialSlot.Energy, new SurfaceStyle(PaletteRamp.Create(Rgb.FromHex("#ffe478"), solarRamp), 0f, 1f, true))
            .Glow(Rgb.FromHex("#ff8422")).Backdropped(Rgb.FromHex("#24100b"));
    }

    private static void AttachSolMawCragAndTail(UnitBuild u, Matrix4x4 sw, bool elite, bool king)
    {
        float g = king ? 1.12f : elite ? 1.06f : 1f;
        // Multi-hex elongated volcanic crag running northeast (-Z) to southwest (+Z).
        Vector2[] crag =
        [
            V(-0.88f * g, 0.02f), V(-0.98f * g, 0.18f), V(-0.68f * g, 0.34f), V(-0.26f * g, 0.40f),
            V(0.24f * g, 0.36f), V(0.68f * g, 0.40f), V(0.96f * g, 0.22f), V(0.88f * g, 0.02f),
        ];
        u.Rigid("base", Slab(MaterialSlot.Stone, 1.84f * g, 0.044f, crag), At(0f, 0f, -0.06f) * sw);
        u.Rigid("base", Slab(MaterialSlot.Stone, 0.72f * g, 0.032f,
            V(-0.62f * g, 0.04f), V(-0.76f * g, 0.28f), V(-0.34f * g, 0.44f),
            V(0.36f * g, 0.42f), V(0.74f * g, 0.26f), V(0.60f * g, 0.04f)), At(0f, 0f, 0.64f * g) * sw);
        // Glowing lava fissures splitting the scorched basalt outcrop on the southwest front & near flank.
        u.Rigid("base", Tube(MaterialSlot.Lava,
            [new(-0.36f * g, 0.22f, 0.96f * g), new(0.06f * g, 0.30f, 0.98f * g), new(0.46f * g, 0.20f, 0.94f * g)],
            [0.028f, 0.038f, 0.024f], 6), sw);
        u.Rigid("base", Tube(MaterialSlot.Lava,
            [new(0.86f * g, 0.20f, 0.48f * g), new(0.92f * g, 0.28f, -0.08f), new(0.82f * g, 0.20f, -0.62f * g)],
            [0.024f, 0.034f, 0.022f], 6), sw);
        u.Rigid("base", Spike(MaterialSlot.Stone, 0.16f * g, 0.42f * g, 5),
            Rot(-12f, 0f, -26f) * At(0.86f * g, 0.14f, -0.66f * g) * sw);
        u.Rigid("base", Spike(MaterialSlot.Stone, 0.14f * g, 0.36f * g, 5),
            Rot(18f, 0f, 24f) * At(-0.78f * g, 0.16f, 0.64f * g) * sw);

        AttachSolMawBarbedTail(u, sw, elite, king);
    }

    private static void AttachSolMawBarbedTail(UnitBuild u, Matrix4x4 sw, bool elite, bool king)
    {
        float r = king ? 1.18f : elite ? 1.09f : 1f;
        // Sweeping thick tail arcing back-northeast (-Z) and curling majestically up-right (+X) for dramatic 3/4 flow.
        Vector3[] tail = new Curve(
            new(0.04f, 0.58f, -0.66f),
            new(0.32f * r, 0.46f, -1.24f * r),
            new(0.98f * r, 0.68f, -1.30f * r),
            new(1.24f * r, king ? 1.38f : elite ? 1.18f : 1.00f, -0.82f * r)).Path(10);
        float[] rad = [0.26f, 0.23f, 0.20f, 0.175f, 0.15f, 0.125f, 0.102f, 0.082f, 0.064f, 0.046f];
        u.Rigid("base", Tube(MaterialSlot.Hide, tail, rad, 9), sw);
        for (int k = 2; k <= 8; k += 2)
        {
            u.Rigid("base", Spike(MaterialSlot.Armor, rad[k] * 0.56f, rad[k] * 2.3f, 5),
                Rot(-22f, 0f, -18f) * At(tail[k] + new Vector3(0f, rad[k] * 0.72f, 0f)) * sw);
        }

        Vector3 tip = tail[^1];
        Vector2[] spade =
        [
            V(0f, -0.04f), V(0.20f * r, 0.12f), V(0.09f * r, 0.16f),
            V(0.02f, 0.44f * r), V(-0.15f * r, 0.14f), V(-0.04f, -0.02f),
        ];
        u.Rigid("base", Slab(MaterialSlot.Armor, 0.072f, 0.014f, spade), Rot(0f, 24f, -18f) * At(tip) * sw);
        if (elite)
        {
            u.Rigid("base", Slab(MaterialSlot.Trim, 0.054f, 0.010f,
                V(0f, 0.05f), V(0.12f * r, 0.16f), V(0.02f, 0.38f * r), V(-0.09f * r, 0.15f)),
                Rot(0f, 24f, -18f) * At(tip + new Vector3(0.02f, 0.01f, 0.02f)) * sw);
        }
        if (king)
        {
            u.Rigid("base", Tube(MaterialSlot.Lava, [tail[2], tail[4], tail[6], tail[8], tail[9]],
                [0.044f, 0.040f, 0.036f, 0.032f, 0.026f], 6), At(0.05f, 0.04f, 0.04f) * sw);
            u.Rigid("base", Ball(MaterialSlot.Energy, 0.088f, 8), At(tip + new Vector3(0.02f, 0.18f, 0.04f)) * sw);
        }
    }

    private static void AttachSolMawFurnaceTorso(UnitBuild u, Matrix4x4 sw, bool elite, bool king)
    {
        float w = king ? 1.14f : elite ? 1.07f : 1f;
        // Deep 3D quadruped-rearing dragon torso extending from northeast haunches (-Z) up to huge southwest chest (+Z).
        Vector3[] bodySpine = [new(0f, 0.56f, -0.76f), new(0f, 0.72f, -0.34f), new(0f, 0.96f, 0.08f), new(0f, 1.24f, 0.34f), new(0f, 1.46f, 0.24f)];
        u.Soft(Shape.Sweep(MaterialSlot.Hide, bodySpine,
            [0.36f * w, 0.38f * w, 0.52f * w, 0.50f * w, 0.34f * w],
            [0.32f * w, 0.34f * w, 0.44f * w, 0.40f * w, 0.28f * w], 14, Vector3.UnitY), sw, "shaft");

        // Incandescent molten furnace core glowing brightly on the southwest chest + wrapped forged-bronze ribs.
        Matrix4x4 chest = Rot(-16f, 0f, 0f) * At(0f, 1.02f, 0.54f * w) * sw;
        u.Rigid("shaft", Ball(MaterialSlot.Abyss, 0.32f * w, 0.36f, 0.18f, 12, 7), chest);
        u.Rigid("shaft", Ball(MaterialSlot.Lava, 0.27f * w, 0.31f, 0.15f, 12, 7), At(0f, 0f, 0.05f) * chest);
        u.Rigid("shaft", Ball(MaterialSlot.Energy, 0.16f * w, 0.20f, 0.12f, 10, 6), At(0f, 0.02f, 0.10f) * chest);

        for (int k = 0; k < 3; k++)
        {
            float y = 1.18f - (k * 0.16f);
            MaterialSlot ribSlot = (elite && k == 0) ? MaterialSlot.Trim : MaterialSlot.Armor;
            Vector3[] rib = [new(0.08f * w, y - 0.06f, 0.68f * w), new(0.32f * w, y - 0.01f, 0.52f * w), new(0.46f * w, y + 0.04f, 0.16f * w)];
            Symmetry.Pair(u, "shaft", Tube(ribSlot, rib, [0.040f, 0.046f, 0.036f], 7), Id, sw);
            if (elite) u.Rigid("shaft", Box(MaterialSlot.Lava, 0.10f, 0.046f, 0.16f, 0.008f), At(0.46f * w, y - 0.05f, 0.08f - (k * 0.14f)) * sw);
        }

        Vector3[] collar = [new(0f, 1.32f, 0.62f * w), new(0.28f * w, 1.40f, 0.48f * w), new(0.44f * w, 1.42f, 0.16f)];
        Symmetry.Pair(u, "shaft", Tube(elite ? MaterialSlot.Trim : MaterialSlot.Armor, collar, [0.064f * w, 0.058f * w, 0.048f * w], 8), Id, sw);
        for (int k = 0; k < 4; k++)
        {
            u.Rigid("shaft", Spike(elite ? MaterialSlot.Trim : MaterialSlot.Bone, 0.056f * w, 0.26f * w, 5),
                Rot(-26f, 0f, 0f) * At(0f, 0.86f + (k * 0.14f), -0.64f + (k * 0.24f)) * sw);
        }
    }

    private static void AttachSolMawLimbs(UnitBuild u, Matrix4x4 sw, bool elite, bool king)
    {
        float g = king ? 1.12f : elite ? 1.06f : 1f;
        // Muscular clawed forelegs planted firmly forward-southwest; splayed wide so the furnace chest reads cleanly.
        Vector3 sh = new(0.48f * g, 1.24f, 0.26f), el = new(0.76f * g, 0.84f, 0.16f), wr = new(0.62f * g, 0.34f, 0.56f);
        Vector3[] upper = new Curve(sh, new(0.64f * g, 1.14f, 0.22f), new(0.76f * g, 0.98f, 0.18f), el).Path(5);
        Vector3[] fore = new Curve(el, new(0.76f * g, 0.64f, 0.30f), new(0.70f * g, 0.46f, 0.44f), wr).Path(5);
        Symmetry.Pair(u, "shaft", [
            Tube(MaterialSlot.Hide, upper, [0.20f * g, 0.18f * g, 0.165f * g, 0.15f * g, 0.14f * g], 9),
            Tube(MaterialSlot.Hide, fore, [0.145f * g, 0.15f * g, 0.14f * g, 0.125f * g, 0.118f * g], 9),
            Shell(MaterialSlot.Armor, [V(0.12f * g, -0.06f), V(0.30f * g, 0.08f), V(0.18f * g, 0.24f)],
                0.048f, 200f, V(1f, 0.9f), 90f, 12).Moved(Rot(6f, 0f, -26f) * At(sh + new Vector3(0.06f, 0.08f, 0.02f))),
            Spike(MaterialSlot.Bone, 0.056f * g, 0.30f * g, 5).Moved(Rot(-26f, 0f, -54f) * At(el + new Vector3(0.06f, 0f, -0.08f))),
            Ball(MaterialSlot.Hide, 0.16f * g, 0.11f * g, 0.20f * g, 10, 6).Moved(At(wr)),
        ], Id, sw);

        foreach (var (dx, dz, len, rz) in new[] { (-0.09f, 0.16f, 0.28f, 14f), (0.01f, 0.19f, 0.33f, 0f), (0.11f, 0.14f, 0.28f, -18f) })
        {
            Symmetry.Pair(u, "shaft", Spike(MaterialSlot.Bone, 0.038f * g, len * g, 5)
                .Moved(Rot(124f, 0f, rz) * At(wr + new Vector3(dx * g, -0.02f, dz * g))), Id, sw);
        }

        // Muscular hind haunch & clawed rear leg planted on the northeast crag (gives unmistakable quadruped dragon mass!).
        Vector3 hip = new(0.42f * g, 0.68f, -0.60f), knee = new(0.62f * g, 0.56f, -0.32f), paw = new(0.56f * g, 0.30f, -0.62f);
        Symmetry.Pair(u, "base", [
            Ball(MaterialSlot.Hide, 0.26f * g, 0.30f * g, 0.32f * g, 12, 7).Moved(At(hip)),
            Tube(MaterialSlot.Hide, [hip, knee, paw], [0.18f * g, 0.14f * g, 0.12f * g], 8),
            Ball(MaterialSlot.Hide, 0.15f * g, 0.10f * g, 0.18f * g, 8, 5).Moved(At(paw)),
            Spike(MaterialSlot.Bone, 0.036f * g, 0.24f * g, 5).Moved(Rot(122f, 0f, 0f) * At(paw + new Vector3(0f, -0.02f, 0.16f * g))),
        ], Id, sw);

        if (!elite) return;
        Symmetry.Pair(u, "shaft", [
            Slab(MaterialSlot.Trim, 0.24f * g, 0.020f, V(0.34f * g, 1.32f), V(0.68f * g, 1.50f),
                V(0.76f * g, 1.24f), V(0.46f * g, 1.16f)).Moved(At(0f, 0f, 0.24f)),
            Spike(MaterialSlot.Bone, 0.056f * g, (king ? 0.42f : 0.32f) * g, 5)
                .Moved(Rot(0f, 0f, -42f) * At(sh + new Vector3(0.20f * g, 0.24f, 0f))),
        ], Id, sw);
    }

    private static void AttachSolMawNeckAndHead(UnitBuild u, Matrix4x4 sw, bool elite, bool king)
    {
        float g = king ? 1.12f : elite ? 1.06f : 1f;
        // Coiled predatory S-curved scaly dragon neck rearing up and lunging forward-southwest!
        Vector3[] neck = new Curve(
            new(0f, 1.38f, 0.24f),
            new(0f, 1.80f, -0.04f),
            new(0f, 2.12f, 0.22f),
            new(0f, 2.22f, 0.64f)).Path(9);
        u.Soft(Shape.Sweep(MaterialSlot.Hide, neck,
            [0.28f * g, 0.24f * g, 0.21f * g, 0.195f * g, 0.185f * g, 0.185f * g, 0.19f * g, 0.20f * g, 0.21f * g],
            [0.26f * g, 0.23f * g, 0.205f * g, 0.19f * g, 0.185f * g, 0.185f * g, 0.19f * g, 0.20f * g, 0.215f * g],
            12, Vector3.UnitZ), sw, "crown");

        for (int k = 1; k <= 6; k++)
        {
            float swW = (0.21f - (k * 0.010f)) * g;
            Vector2[] scute = [V(-swW, 0.04f), V(0f, -0.06f), V(swW, 0.04f), V(swW * 0.8f, 0.09f), V(-swW * 0.8f, 0.09f)];
            u.Rigid("crown", Slab(k % 2 == 0 ? MaterialSlot.Trim : MaterialSlot.Armor, 0.12f, 0.014f, scute),
                Rot(-14f, 0f, 0f) * At(neck[k] + new Vector3(0f, -0.04f, 0.16f * g)) * sw);
            u.Rigid("crown", Spike(MaterialSlot.Bone, 0.044f * g, (elite ? 0.28f : 0.22f) * g, 5),
                Rot(-62f, 0f, 0f) * At(neck[k] + new Vector3(0f, 0.06f, -0.15f * g)) * sw);
        }

        // Head angled forward-southwest and tilted slightly up so the wide roaring jaws open cleanly toward the viewer!
        Matrix4x4 head = Rot(4f, 0f, 0f) * At(0f, 2.25f, 0.72f) * sw;
        AttachSolMawDragonSkull(u, head, g);
        AttachSolMawRoaringSnout(u, head, g, king);
        AttachSolMawHornsAndCrown(u, head, g, elite, king);
    }

    private static void AttachSolMawDragonSkull(UnitBuild u, Matrix4x4 head, float g)
    {
        // Sculpted 3D dragon cranium with high arched bronze brow plates and deep unobstructed orbital recess.
        u.Rigid("crown", Ball(MaterialSlot.Hide, 0.29f * g, 0.26f * g, 0.30f * g, 14, 8), At(0f, 0.08f * g, 0.02f) * head);
        Symmetry.Pair(u, "crown", [
            Slab(MaterialSlot.Armor, 0.32f * g, 0.018f, V(0.02f * g, 0.20f * g), V(0.32f * g, 0.30f * g),
                V(0.36f * g, 0.19f * g), V(0.04f * g, 0.16f * g)).Moved(At(0f, 0.02f * g, 0.08f * g)),
            Slab(MaterialSlot.Trim, 0.22f * g, 0.014f, V(0.22f * g, 0.02f * g), V(0.36f * g, -0.06f * g),
                V(0.28f * g, -0.14f * g), V(0.18f * g, -0.06f * g)).Moved(At(0f, 0f, 0.04f * g)),
        ], Id, head);

        // Wide, tall, completely unobstructed dark Abyss orbital trench directly beneath the raised brow ridge.
        u.Rigid("crown", Box(MaterialSlot.Abyss, 0.46f * g, 0.185f * g, 0.20f * g, 0.012f),
            At(0f, 0.108f * g, 0.23f * g) * head);
        Matrix4x4 eyeAt = At(0.03f * g, 0.118f * g, 0.335f * g) * head;
        u.With(Faces.SolMawEyes(eyeAt.Translation, Vector3.TransformNormal(Vector3.UnitZ, head)) with { Seat = Seat.On("crown") });
    }

    private static void AttachSolMawRoaringSnout(UnitBuild u, Matrix4x4 head, float g, bool king)
    {
        // TRUE 3D ELONGATED DRAGON SNOUT set cleanly BELOW the eye trench, thrusting forward-southwest (+Z)!
        Vector3[] snoutPath = [new(0f, -0.02f * g, 0.16f * g), new(0f, -0.02f * g, 0.46f * g), new(0f, -0.01f * g, 0.74f * g)];
        u.Rigid("crown", Shape.Sweep(MaterialSlot.Hide, snoutPath,
            [0.25f * g, 0.21f * g, 0.16f * g], [0.105f * g, 0.092f * g, 0.078f * g], 10, Vector3.UnitY), head);
        u.Rigid("crown", Box(MaterialSlot.Armor, 0.24f * g, 0.066f * g, 0.54f * g, 0.014f),
            At(0f, 0.015f * g, 0.48f * g) * head);
        u.Rigid("crown", Spike(MaterialSlot.Bone, 0.044f * g, 0.19f * g, 5),
            Rot(-24f, 0f, 0f) * At(0f, 0.05f * g, 0.69f * g) * head);

        // Deep dark Abyss roaring gullet + blazing molten furnace throat visible BEHIND the fang rows!
        u.Rigid("crown", Box(MaterialSlot.Abyss, 0.30f * g, 0.27f * g, 0.34f * g, 0.016f), At(0f, -0.21f * g, 0.21f * g) * head);
        u.Rigid("crown", Ball(MaterialSlot.Lava, (king ? 0.145f : 0.115f) * g, (king ? 0.115f : 0.090f) * g, 0.12f * g, 10, 6),
            At(0f, -0.19f * g, 0.36f * g) * head);
        u.Rigid("crown", Ball(MaterialSlot.Energy, (king ? 0.088f : 0.062f) * g, (king ? 0.072f : 0.052f) * g, 0.08f * g, 10, 6),
            At(0f, -0.19f * g, 0.41f * g) * head);

        // Wide-open hinged lower jaw angled sharply down (38°) with forged-bronze underjaw ridge for bold silhouette!
        Matrix4x4 jaw = Rot(38f, 0f, 0f) * At(0f, -0.20f * g, 0.15f * g) * head;
        u.Rigid("crown", Box(MaterialSlot.Hide, 0.26f * g, 0.092f * g, 0.56f * g, 0.016f), At(0f, -0.055f * g, 0.28f * g) * jaw);
        u.Rigid("crown", Box(MaterialSlot.Armor, 0.21f * g, 0.052f * g, 0.50f * g, 0.012f), At(0f, -0.092f * g, 0.30f * g) * jaw);
        u.Rigid("crown", Spike(MaterialSlot.Bone, 0.038f * g, 0.16f * g, 5),
            Rot(155f, 0f, 0f) * At(0f, -0.095f * g, 0.53f * g) * jaw);

        // Full staggered rows of razor-sharp ivory fangs along BOTH upper and lower jawlines!
        Symmetry.Pair(u, "crown", [
            Spike(MaterialSlot.Bone, 0.025f * g, 0.130f * g, 5).Moved(Rot(180f) * At(0.052f * g, -0.068f * g, 0.72f * g)),
            Spike(MaterialSlot.Bone, 0.036f * g, 0.180f * g, 5).Moved(Rot(180f) * At(0.118f * g, -0.068f * g, 0.67f * g)),
            Spike(MaterialSlot.Bone, 0.028f * g, 0.140f * g, 5).Moved(Rot(180f) * At(0.142f * g, -0.072f * g, 0.54f * g)),
            Spike(MaterialSlot.Bone, 0.030f * g, 0.150f * g, 5).Moved(Rot(180f) * At(0.158f * g, -0.074f * g, 0.42f * g)),
            Spike(MaterialSlot.Bone, 0.025f * g, 0.125f * g, 5).Moved(Rot(180f) * At(0.166f * g, -0.074f * g, 0.30f * g)),
        ], Id, head);
        Symmetry.Pair(u, "crown", [
            Spike(MaterialSlot.Bone, 0.034f * g, 0.170f * g, 5).Moved(At(0.098f * g, -0.010f * g, 0.50f * g)),
            Spike(MaterialSlot.Bone, 0.027f * g, 0.135f * g, 5).Moved(At(0.120f * g, -0.010f * g, 0.38f * g)),
            Spike(MaterialSlot.Bone, 0.026f * g, 0.130f * g, 5).Moved(At(0.134f * g, -0.010f * g, 0.27f * g)),
            Spike(MaterialSlot.Bone, 0.023f * g, 0.115f * g, 5).Moved(At(0.142f * g, -0.010f * g, 0.16f * g)),
        ], Id, jaw);
    }

    private static void AttachSolMawHornsAndCrown(UnitBuild u, Matrix4x4 head, float g, bool elite, bool king)
    {
        float h = king ? 1.32f : elite ? 1.16f : 1f;
        // Sweeping thick curved dragon horns arcing back-northeast (-Z) and high!
        Vector3 r1 = new(0.16f * g, 0.18f * g, -0.04f);
        Vector3[] horn = new Curve(r1, r1 + new Vector3(0.20f * h, 0.20f * h, -0.26f * h),
            r1 + new Vector3(0.32f * h, 0.44f * h, -0.52f * h), r1 + new Vector3(0.20f * h, 0.68f * h, -0.44f * h)).Path(7);
        Symmetry.Pair(u, "crown", Tube(MaterialSlot.Bone, horn,
            [0.076f * g, 0.066f * g, 0.056f * g, 0.044f * g, 0.032f * g, 0.020f * g, 0.012f], 7), Id, head);

        Vector3 r2 = new(0.22f * g, -0.02f * g, -0.02f);
        Vector3[] cheekHorn = new Curve(r2, r2 + new Vector3(0.18f * h, -0.02f, -0.16f * h),
            r2 + new Vector3(0.32f * h, 0.06f * h, -0.34f * h), r2 + new Vector3(0.34f * h, 0.18f * h, -0.30f * h)).Path(5);
        Symmetry.Pair(u, "crown", Tube(MaterialSlot.Bone, cheekHorn,
            [0.050f * g, 0.042f * g, 0.032f * g, 0.022f * g, 0.012f], 6), Id, head);

        if (elite)
        {
            Symmetry.Pair(u, "crown", [
                Torus.Of(MaterialSlot.Trim, 0.076f * g, 0.024f * g, 12, 6).Moved(Rot(36f, 0f, -26f) * At(horn[1])),
                Spike(MaterialSlot.Bone, 0.044f * g, 0.30f * h, 5).Moved(Rot(-34f, 0f, -44f) * At(r1 + new Vector3(0.08f, -0.04f, -0.08f))),
            ], Id, head);
        }
        if (!king) return;

        Vector2[] solarCrown =
        [
            V(-0.24f, 0f), V(-0.30f, 0.28f), V(-0.13f, 0.16f), V(0f, 0.50f),
            V(0.13f, 0.16f), V(0.30f, 0.28f), V(0.24f, 0f),
        ];
        u.Rigid("crown", Slab(MaterialSlot.Gold, 0.076f, 0.014f, solarCrown), At(0f, 0.22f * g, 0.06f) * head);
        u.Rigid("crown", Ball(MaterialSlot.Energy, 0.078f, 10), At(0f, 0.34f * g, 0.12f) * head);
    }

    private static void AttachSolMawWings(UnitBuild u, Matrix4x4 sw, bool elite, bool king)
    {
        float span = king ? 1.56f : elite ? 1.38f : 1.22f;
        float lift = king ? 1.32f : elite ? 1.16f : 1.02f;
        // Far wing (-X, screen-left/upper-left): sweeps broadside up-left behind the neck!
        Matrix4x4 farWing = Rot(0f, 30f, 0f) * At(-0.24f, 1.36f, -0.10f) * sw;
        AttachOneSolMawWing(u, farWing, -1f, span * 0.96f, lift * 1.04f, elite, king);

        // Near wing (+X, screen-right/back-right): angled broadside (+50° from sw = +6° to camera) so it unfurls wide!
        Matrix4x4 nearWing = Rot(0f, 52f, 0f) * At(0.30f, 1.32f, -0.18f) * sw;
        AttachOneSolMawWing(u, nearWing, 1f, span * 1.12f, lift * 0.98f, elite, king);
    }

    private static void AttachOneSolMawWing(
        UnitBuild u, Matrix4x4 wf, float side, float span, float lift, bool elite, bool king)
    {
        Vector3 root = Vector3.Zero;
        Vector3 elbow = new(side * span * 0.34f, lift * 0.56f, -0.06f);
        Vector3 wrist = new(side * span * 0.64f, lift, -0.08f);
        Vector3 flank = new(side * 0.04f, -0.52f, 0f);
        Vector3 f1 = new(side * span * 1.06f, lift * 0.72f, -0.04f);
        Vector3 f2 = new(side * span * 1.00f, lift * 0.14f, -0.06f);
        Vector3 f3 = new(side * span * 0.78f, -0.34f, -0.08f);

        Vector2 w2 = V(wrist.X, wrist.Y);
        Vector2 sc1 = Vector2.Lerp(w2, V(float.Lerp(f1.X, f2.X, 0.5f), float.Lerp(f1.Y, f2.Y, 0.5f)), 0.74f);
        Vector2 sc2 = Vector2.Lerp(w2, V(float.Lerp(f2.X, f3.X, 0.5f), float.Lerp(f2.Y, f3.Y, 0.5f)), 0.72f);
        Vector2 sc3 = Vector2.Lerp(V(elbow.X, elbow.Y), V(float.Lerp(f3.X, flank.X, 0.5f), float.Lerp(f3.Y, flank.Y, 0.5f)), 0.68f);

        Vector2[] poly = side > 0
            ? [V(0f, 0f), V(elbow.X, elbow.Y), w2, V(f1.X, f1.Y), sc1, V(f2.X, f2.Y), sc2, V(f3.X, f3.Y), sc3, V(flank.X, flank.Y)]
            : [V(flank.X, flank.Y), sc3, V(f3.X, f3.Y), sc2, V(f2.X, f2.Y), sc1, V(f1.X, f1.Y), w2, V(elbow.X, elbow.Y), V(0f, 0f)];
        u.Rigid("shaft", Slab(MaterialSlot.Cloth, 0.046f, 0.010f, poly), At(0f, 0f, -0.08f) * wf);

        Vector3[] spar = new Curve(root, elbow + new Vector3(-side * 0.04f, 0.08f, 0.02f), wrist - new Vector3(side * 0.06f, -0.05f, 0f), wrist).Path(7);
        u.Rigid("shaft", Tube(MaterialSlot.Armor, spar, [0.096f, 0.084f, 0.072f, 0.062f, 0.052f, 0.042f, 0.032f], 8), wf);
        u.Rigid("shaft", Spike(MaterialSlot.Bone, 0.050f, 0.34f * (king ? 1.24f : elite ? 1.12f : 1f), 5),
            Rot(0f, 0f, -side * 22f) * At(wrist) * wf);

        MaterialSlot fSlot = king ? MaterialSlot.Lava : MaterialSlot.Armor;
        foreach (Vector3 tip in new[] { f1, f2, f3 })
        {
            u.Rigid("shaft", Tube(fSlot, [wrist, Vector3.Lerp(wrist, tip, 0.5f), tip], [0.048f, 0.038f, 0.024f], 6), wf);
        }
        AttachSolMawWingUpgrades(u, wf, side, (elbow, wrist, f1, f2), elite, king);
    }

    private static void AttachSolMawWingUpgrades(
        UnitBuild u, Matrix4x4 wf, float side, (Vector3 Elbow, Vector3 Wrist, Vector3 T1, Vector3 T2) pts, bool elite, bool king)
    {
        if (!elite) return;
        u.Rigid("shaft", Spike(MaterialSlot.Bone, 0.038f, 0.26f, 5), Rot(0f, 0f, -side * 68f) * At(pts.T1) * wf);
        u.Rigid("shaft", Spike(MaterialSlot.Bone, 0.034f, 0.22f, 5), Rot(0f, 0f, -side * 102f) * At(pts.T2) * wf);
        u.Rigid("shaft", Ball(MaterialSlot.Lava, 0.062f, 8), At(pts.Wrist + new Vector3(-side * 0.02f, -0.02f, 0.03f)) * wf);
        u.Rigid("shaft", Tube(MaterialSlot.Trim, [pts.Elbow, Vector3.Lerp(pts.Elbow, pts.Wrist, 0.55f), pts.Wrist],
            [0.050f, 0.042f, 0.030f], 6), At(0f, 0f, 0.032f) * wf);
        if (!king) return;
        u.Rigid("shaft", Ball(MaterialSlot.Energy, 0.056f, 8), At(pts.T1 + new Vector3(0f, 0f, 0.03f)) * wf);
        u.Rigid("shaft", Ball(MaterialSlot.Energy, 0.048f, 8), At(pts.T2 + new Vector3(0f, 0f, 0.03f)) * wf);
    }

    private static void AttachSolMawSolarHalo(UnitBuild u, Matrix4x4 view)
    {
        // Grand radiant solar corona angled 3/4 behind Sol-Maw's upper neck and shoulders.
        Matrix4x4 halo = Rot(0f, -18f, 0f) * At(-0.08f, 2.26f, -0.36f) * view;
        u.Rigid("crown", Torus.Of(MaterialSlot.Energy, 0.88f, 0.044f, 32, 8).Moved(Rot(90f)), halo);
        u.Rigid("crown", Torus.Of(MaterialSlot.Gold, 0.76f, 0.032f, 28, 6).Moved(Rot(90f)), At(0f, 0f, -0.02f) * halo);
        for (int k = 0; k < 9; k++)
        {
            float deg = -80f + (k * 20f), rad = deg * MathF.PI / 180f;
            float rayLen = (k % 2 == 0) ? 0.34f : 0.22f;
            Vector3 pos = new(MathF.Sin(rad) * 0.89f, MathF.Cos(rad) * 0.89f, 0f);
            u.Rigid("crown", Spike(k % 2 == 0 ? MaterialSlot.Energy : MaterialSlot.Gold, 0.044f, rayLen, 5)
                .Moved(Rot(0f, 0f, -deg) * At(pos)), halo);
        }
    }
}
