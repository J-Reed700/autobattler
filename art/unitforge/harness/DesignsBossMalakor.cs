using System.Numerics;
using AstralBreach.Art.Units.Profile;
using PixelForge.Palette;
using PixelForge.Sdf;
using PixelForge.Shading;
using static Kit;

/// <summary>
/// Malakor, The Ossuary Arch-Lich (<c>boss_malakor</c>): Act 4 Colossal Mythic Arch-Lich rendered natively at
/// 512×512 on <see cref="StructureRig"/>, sculpted in true 3D facing 3/4 southwest across all tiers. Cantilevered
/// floating gothic obsidian-and-bone Ossuary Throne prow hovering above a swirling emerald-violet necrotic rift,
/// sweeping giant dragon-bone cathedra arches, tattered violet-and-gold Arch-Lich leaning forward-southwest with
/// exposed phylactery ribcage, sculpted 3/4 lich skull under a jagged horned ossuary crown, colossal curved
/// Phylactery Scythe-Staff gripped forward-left, raised skeletal soulfire claw, and Champion Phylactery Sun halo.
/// </summary>
public static partial class Designs
{
    /// <summary>Builds <c>boss_malakor</c> across Standard, Elite, and Champion tiers.</summary>
    private static UnitBuild BossMalakor(Tier tier)
    {
        bool elite = tier >= Tier.Elite, king = tier == Tier.Champion;
        float top = king ? 2.90f : elite ? 2.66f : 2.46f;
        var u = StyleMalakor(new UnitBuild(new StructureRig(0.46f, 1.88f, top, 0.50f), UnitFaction.Ossuary))
            .Colossal().Standing(ProceduralRig.Idle, 0f).Scaled(2.04f * tier.Size());

        Matrix4x4 view = ViewerFrame.On(u, "base", Vector3.Zero);
        Matrix4x4 sw = Rot(0f, -42f, 0f) * view;
        AttachMalakorThroneBase(u, sw, elite, king);
        AttachMalakorRibCathedra(u, sw, elite, king);
        AttachMalakorSovereignBody(u, sw, elite, king);
        AttachMalakorArmsAndScythe(u, sw, elite, king);
        AttachMalakorSkullAndCrown(u, sw, elite, king);
        AttachMalakorPhylacterySun(u, view, elite, king);
        return u;
    }

    private static UnitBuild StyleMalakor(UnitBuild u)
    {
        var emeraldRamp = new RampStyle(4, 0.28f, 0.07f, 6f, 1.25f);
        var violetRamp = new RampStyle(4, 0.26f, 0.06f, 6f, 1.25f);
        return u
            .Style(MaterialSlot.Abyss, TwoTone.Of("#07050c", 0.04f, 0.02f))
            .Style(MaterialSlot.Stone, TwoTone.Of("#201c2c", 0.09f, 0.04f))
            .Style(MaterialSlot.Cloth, TwoTone.Of("#341b50", 0.10f, 0.04f))
            .Style(MaterialSlot.Armor, TwoTone.Of("#523a72", 0.10f, 0.04f))
            .Style(MaterialSlot.Bone, TwoTone.Of("#eee4cc", 0.10f, 0.04f))
            .Style(MaterialSlot.Plate, TwoTone.Of("#c2b69c", 0.09f, 0.04f))
            .Style(MaterialSlot.Trim, TwoTone.Of("#dab04a", 0.10f, 0.04f))
            .Style(MaterialSlot.Gold, TwoTone.Of("#ebbf54", 0.10f, 0.04f))
            .Style(MaterialSlot.Energy, new SurfaceStyle(
                PaletteRamp.Create(Rgb.FromHex("#1ef0a8"), emeraldRamp), 0f, 1f, true))
            .Style(MaterialSlot.Crystal, new SurfaceStyle(
                PaletteRamp.Create(Rgb.FromHex("#b04eff"), violetRamp), 0f, 1f, true))
            .Glow(Rgb.FromHex("#1ef0a8")).Backdropped(Rgb.FromHex("#120920"));
    }

    private static void AttachMalakorThroneBase(UnitBuild u, Matrix4x4 sw, bool elite, bool king)
    {
        float g = king ? 1.14f : elite ? 1.07f : 1f;
        Vector2[] dais = [V(-0.88f * g, 0.02f), V(-0.96f * g, 0.16f), V(-0.56f * g, 0.24f), V(0f, 0.20f), V(0.56f * g, 0.24f), V(0.96f * g, 0.16f), V(0.88f * g, 0.02f)];
        u.Rigid("base", Slab(MaterialSlot.Stone, 1.48f * g, 0.036f, dais), At(0f, 0f, -0.04f) * sw);
        u.Rigid("base", Torus.Of(MaterialSlot.Crystal, 0.78f * g, 0.068f, 24, 7), At(0f, 0.24f, 0.04f) * sw);
        u.Rigid("base", Torus.Of(MaterialSlot.Energy, 0.54f * g, 0.056f, 22, 7), At(0f, 0.30f, 0.08f) * sw);
        if (king) u.Rigid("base", Torus.Of(MaterialSlot.Energy, 0.96f * g, 0.044f, 26, 6), At(0f, 0.16f, 0.04f) * sw);

        Vector2[] prow = [V(-0.68f * g, 0.44f), V(-0.78f * g, 0.64f), V(-0.54f * g, 0.74f), V(0.54f * g, 0.74f), V(0.78f * g, 0.64f), V(0.68f * g, 0.44f), V(0f, 0.38f)];
        u.Rigid("base", Slab(MaterialSlot.Stone, 1.10f * g, 0.030f, prow), At(0f, 0f, 0.04f) * sw);
        u.Rigid("base", Box(MaterialSlot.Trim, 0.96f * g, 0.064f, 1.14f * g, 0.014f), At(0f, 0.66f, 0.06f) * sw);
        u.Rigid("base", Spike(MaterialSlot.Bone, 0.12f * g, 0.36f * g, 5), Rot(84f, 0f, 0f) * At(0f, 0.56f, 0.56f * g) * sw);

        float spireH = king ? 1.26f : elite ? 1.08f : 0.90f;
        Symmetry.Pair(u, "base", [
            Tube(MaterialSlot.Plate, [new(0.62f * g, 0.56f, 0.38f * g), new(0.74f * g, 0.34f, 0.44f * g), new(0.80f * g, 0.12f, 0.34f * g)], [0.036f, 0.032f, 0.036f], 7),
            Box(MaterialSlot.Stone, 0.22f * g, spireH, 0.28f * g, 0.024f).Moved(At(0.78f * g, 0.16f + (spireH * 0.5f), -0.34f * g)),
            Box(MaterialSlot.Trim, 0.26f * g, 0.064f, 0.32f * g, 0.012f).Moved(At(0.78f * g, 0.16f + spireH, -0.34f * g)),
            Ball(MaterialSlot.Bone, 0.12f * g, 0.13f * g, 0.12f * g, 10, 6).Moved(At(0.78f * g, 0.26f + spireH, -0.30f * g)),
            Spike(MaterialSlot.Bone, 0.072f * g, 0.38f * g, 6).Moved(Rot(0f, 0f, -10f) * At(0.78f * g, 0.34f + spireH, -0.34f * g)),
            Ball(MaterialSlot.Energy, 0.052f * g, 8).Moved(At(0.78f * g, 0.26f + spireH, -0.18f * g)),
        ], Id, sw);
    }

    private static void AttachMalakorRibCathedra(UnitBuild u, Matrix4x4 sw, bool elite, bool king)
    {
        float span = king ? 1.24f : elite ? 1.12f : 1f;
        float topY = king ? 2.42f : elite ? 2.22f : 2.02f;

        // Sweeping gothic obsidian cathedral spine-arch curving forward slightly behind Malakor.
        Vector2[] arch =
        [
            V(-0.66f * span, 0.66f), V(-0.78f * span, 1.50f), V(-0.52f * span, topY * 0.90f),
            V(0f, topY + 0.12f), V(0.52f * span, topY * 0.90f), V(0.78f * span, 1.50f), V(0.66f * span, 0.66f),
        ];
        u.Rigid("shaft", Slab(MaterialSlot.Stone, 0.22f, 0.024f, arch), Rot(6f, 0f, 0f) * At(0f, 0f, -0.46f) * sw);
        u.Rigid("shaft", Slab(MaterialSlot.Abyss, 0.14f, 0.016f,
            V(-0.58f * span, 0.68f), V(-0.68f * span, 1.48f), V(-0.44f * span, topY * 0.88f),
            V(0f, topY), V(0.44f * span, topY * 0.88f), V(0.68f * span, 1.48f), V(0.58f * span, 0.68f)),
            Rot(6f, 0f, 0f) * At(0f, 0f, -0.34f) * sw);

        // Sweeping giant fossilized dragon ribs arching outward AND forward-southwest around the throne!
        int ribCount = king ? 5 : elite ? 4 : 3;
        for (int k = 0; k < ribCount; k++)
        {
            float t = k / (float)(ribCount - 1);
            float y = float.Lerp(0.86f, topY - 0.16f, t);
            float reachX = (0.78f + (0.26f * MathF.Sin(t * MathF.PI))) * span;
            Vector3[] ribPath = new Curve(
                new(0.18f, y - 0.06f, -0.38f),
                new(reachX * 0.70f, y + 0.04f, -0.24f),
                new(reachX * 1.04f, y + 0.22f, 0.10f),
                new(reachX * 0.82f, y + 0.44f, 0.34f)).Path(7);
            Symmetry.Pair(u, "shaft", Tube(MaterialSlot.Bone, ribPath,
                [0.072f, 0.066f, 0.058f, 0.050f, 0.040f, 0.028f, 0.018f], 7), Id, sw);
        }

        if (!elite) return;
        Symmetry.Pair(u, "shaft", [
            Spike(MaterialSlot.Stone, 0.125f, 0.82f * span, 5)
                .Moved(Rot(0f, 0f, -12f) * At(0.56f * span, topY - 0.52f, -0.38f)),
            Spike(MaterialSlot.Gold, 0.062f, 0.34f * span, 5)
                .Moved(Rot(0f, 0f, -12f) * At(0.64f * span, topY + (0.04f * span), -0.36f)),
        ], Id, sw);
        AttachMalakorSkullCensers(u, sw, span, topY, king);
    }

    private static void AttachMalakorSkullCensers(UnitBuild u, Matrix4x4 sw, float span, float topY, bool king)
    {
        // Twin skull censers suspended by curved bone arms & solid iron chains flanking the cathedral arch.
        Vector3 anchor = new(0.88f * span, topY * 0.80f, -0.10f);
        Vector3 censerAt = new(1.04f * span, topY * 0.60f, 0.08f);
        Shape arm = Tube(MaterialSlot.Bone, [new(0.60f * span, topY * 0.78f, -0.36f), anchor, censerAt + new Vector3(0f, 0.18f, 0f)],
            [0.054f, 0.044f, 0.036f], 6);
        Shape chain = Tube(MaterialSlot.Plate, [censerAt + new Vector3(0f, 0.20f, 0f), censerAt], [0.032f, 0.032f], 6);
        Shape skullBowl = Ball(MaterialSlot.Bone, 0.13f, 0.14f, 0.12f, 10, 6).Moved(At(censerAt));
        Shape jawRim = Torus.Of(MaterialSlot.Trim, 0.12f, 0.028f, 12, 6).Moved(At(censerAt + new Vector3(0f, 0.06f, 0f)));
        Shape greenFire = Flame(MaterialSlot.Energy, censerAt + new Vector3(0f, 0.08f, 0.02f),
            Vector3.UnitY, new Vector3(0.06f, 0f, 0.04f), king ? 0.38f : 0.26f, 0.076f);
        Symmetry.Pair(u, "shaft", [arm, chain, skullBowl, jawRim, greenFire], Id, sw);
    }

    private static void AttachMalakorSovereignBody(UnitBuild u, Matrix4x4 sw, bool elite, bool king)
    {
        float w = king ? 1.14f : elite ? 1.07f : 1f;
        Vector3[] robeSpine = [new(0f, 0.44f, 0.16f), new(0f, 0.88f, 0.08f), new(0f, 1.32f, 0.16f), new(0f, 1.66f, 0.24f)];
        u.Soft(Shape.Sweep(MaterialSlot.Cloth, robeSpine, [0.48f * w, 0.38f * w, 0.40f * w, 0.28f * w],
            [0.42f * w, 0.32f * w, 0.34f * w, 0.24f * w], 14, Vector3.UnitZ), sw, "shaft");

        Vector2[] tatters = [V(-0.48f * w, 0.90f), V(-0.56f * w, 0.30f), V(-0.36f * w, 0.48f), V(-0.22f * w, 0.22f),
            V(-0.08f * w, 0.44f), V(0f, 0.18f), V(0.08f * w, 0.44f), V(0.22f * w, 0.22f), V(0.36f * w, 0.48f), V(0.56f * w, 0.30f), V(0.48f * w, 0.90f)];
        u.Rigid("shaft", Slab(MaterialSlot.Cloth, 0.10f, 0.016f, tatters), Rot(-12f, 0f, 0f) * At(0f, 0.02f, 0.48f * w) * sw);
        u.Rigid("shaft", Box(MaterialSlot.Gold, 0.46f * w, 0.072f, 0.20f, 0.014f), At(0f, 0.92f, 0.38f * w) * sw);
        u.Rigid("shaft", Ball(MaterialSlot.Energy, 0.060f * w, 8), At(0f, 0.92f, 0.48f * w) * sw);
        Symmetry.Pair(u, "shaft", Slab(MaterialSlot.Trim, 0.06f, 0.010f,
            V(0.11f * w, 1.50f), V(0.19f * w, 1.50f), V(0.24f * w, 0.46f), V(0.14f * w, 0.46f)).Moved(At(0f, 0f, 0.44f * w)), Id, sw);

        AttachMalakorPhylacteryChest(u, sw, w, elite);
    }

    private static void AttachMalakorPhylacteryChest(UnitBuild u, Matrix4x4 sw, float w, bool elite)
    {
        Matrix4x4 core = At(0f, 1.28f, 0.42f * w) * sw;
        u.Rigid("shaft", Ball(MaterialSlot.Abyss, 0.22f * w, 0.28f, 0.14f, 12, 6), core);
        u.Rigid("shaft", Ball(MaterialSlot.Crystal, 0.16f * w, 0.22f, 0.12f, 10, 6), At(0f, 0f, 0.05f) * core);
        u.Rigid("shaft", Ball(MaterialSlot.Energy, 0.11f * w, 0.16f, 0.10f, 10, 6), At(0f, 0f, 0.10f) * core);
        for (int k = 0; k < 3; k++)
        {
            float y = 1.40f - (k * 0.12f);
            Vector3[] rib = [new(0.06f * w, y - 0.03f, 0.54f * w), new(0.22f * w, y, 0.46f * w), new(0.34f * w, y + 0.03f, 0.26f * w)];
            Symmetry.Pair(u, "shaft", Tube(MaterialSlot.Bone, rib, [0.030f, 0.034f, 0.028f], 6), Id, sw);
        }

        Vector2[] collar = [V(-0.36f * w, 1.56f), V(-0.50f * w, 1.98f), V(-0.24f * w, 1.80f), V(0.24f * w, 1.80f), V(0.50f * w, 1.98f), V(0.36f * w, 1.56f)];
        u.Rigid("shaft", Slab(MaterialSlot.Armor, 0.12f, 0.016f, collar), At(0f, 0f, 0.06f) * sw);
        if (!elite) return;
        Vector2[] spire = [V(0.24f * w, 1.48f), V(0.64f * w, 1.56f), V(0.80f * w, 2.02f), V(0.50f * w, 1.80f), V(0.28f * w, 1.68f)];
        Symmetry.Pair(u, "shaft", [
            Slab(MaterialSlot.Armor, 0.22f, 0.020f, spire).Moved(At(0f, 0f, 0.20f)),
            Slab(MaterialSlot.Gold, 0.24f, 0.012f, V(0.52f * w, 1.56f), V(0.80f * w, 2.04f), V(0.60f * w, 1.86f), V(0.42f * w, 1.58f)).Moved(At(0f, 0f, 0.21f)),
        ], Id, sw);
    }

    private static void AttachMalakorArmsAndScythe(UnitBuild u, Matrix4x4 sw, bool elite, bool king)
    {
        float g = king ? 1.12f : elite ? 1.06f : 1f;
        // Asymmetric commanding necromancer pose: near hand (+X) raises roaring soulfire; far hand (-X) grips colossal scythe!
        Vector3 lSh = new(0.38f * g, 1.52f, 0.20f), lEl = new(0.72f * g, 1.18f, 0.28f), lWr = new(0.88f * g, 1.48f, 0.52f);
        AttachMalakorOneArm(u, sw, lSh, lEl, lWr, 1f, g);
        float flameH = king ? 0.66f : elite ? 0.48f : 0.34f;
        u.Rigid("shaft", Ball(MaterialSlot.Energy, (king ? 0.14f : 0.105f) * g, 10), At(lWr + new Vector3(0f, 0.18f * g, 0.04f)) * sw);
        u.Rigid("shaft", Flame(MaterialSlot.Energy, lWr + new Vector3(0f, 0.16f * g, 0.04f),
            new Vector3(0.10f, 1f, 0.12f), new Vector3(0.08f, 0f, 0.06f), flameH, 0.105f * g), sw);
        u.Rigid("shaft", Flame(MaterialSlot.Crystal, lWr + new Vector3(0.04f, 0.18f * g, 0.01f),
            new Vector3(0.08f, 1f, 0.08f), new Vector3(-0.08f, 0f, 0.04f), flameH * 0.84f, 0.080f * g), sw);

        Vector3 rSh = new(-0.38f * g, 1.52f, 0.22f), rEl = new(-0.62f * g, 1.22f, 0.40f), rWr = new(-0.68f * g, 1.44f, 0.68f);
        AttachMalakorOneArm(u, sw, rSh, rEl, rWr, -1f, g);
        AttachMalakorPhylacteryScythe(u, sw, rWr, g, elite, king);
    }

    private static void AttachMalakorOneArm(
        UnitBuild u, Matrix4x4 sw, Vector3 sh, Vector3 el, Vector3 wr, float side, float g)
    {
        u.Rigid("shaft", Tube(MaterialSlot.Cloth, [sh, Vector3.Lerp(sh, el, 0.5f), el],
            [0.15f * g, 0.16f * g, 0.18f * g], 9), sw);
        u.Rigid("shaft", Torus.Of(MaterialSlot.Trim, 0.12f * g, 0.026f, 12, 6),
            Rot(32f, 0f, -side * 34f) * At(Vector3.Lerp(el, wr, 0.28f)) * sw);
        u.Rigid("shaft", Tube(MaterialSlot.Bone, [el, Vector3.Lerp(el, wr, 0.5f), wr],
            [0.074f * g, 0.062f * g, 0.064f * g], 7), sw);
        u.Rigid("shaft", Ball(MaterialSlot.Bone, 0.084f * g, 0.088f * g, 0.082f * g, 8, 5), At(wr) * sw);
        foreach (var (dx, dz, rz) in new[] { (-0.04f, 0.04f, 20f), (0f, 0.06f, 0f), (0.04f, 0.04f, -20f) })
        {
            u.Rigid("shaft", Spike(MaterialSlot.Bone, 0.022f * g, 0.16f * g, 5),
                Rot(20f, 0f, rz) * At(wr + new Vector3(dx * g, 0.06f * g, dz * g)) * sw);
        }
    }

    private static void AttachMalakorPhylacteryScythe(
        UnitBuild u, Matrix4x4 sw, Vector3 hand, float g, bool elite, bool king)
    {
        // Colossal angled Phylactery Executioner Scythe planted diagonally forward-southwest!
        Vector3 foot = new(hand.X - 0.10f, 0.10f, hand.Z + 0.18f);
        Vector3 top = new(hand.X + 0.04f, hand.Y + (king ? 0.94f : elite ? 0.82f : 0.70f), hand.Z - 0.06f);
        u.Rigid("shaft", Tube(MaterialSlot.Bone, [foot, hand, top], [0.048f, 0.044f, 0.056f], 8), sw);
        u.Rigid("shaft", Spike(MaterialSlot.Gold, 0.052f * g, 0.24f * g, 5), Rot(175f, 0f, 0f) * At(foot) * sw);

        // Phylactery cage head + broadside sweeping curved crescent scythe blade slashing forward-southwest!
        Matrix4x4 head = Rot(0f, 34f, 0f) * At(top) * sw;
        u.Rigid("shaft", Torus.Of(MaterialSlot.Gold, 0.16f * g, 0.032f, 16, 6).Moved(Rot(90f)), At(0f, 0.12f * g, 0f) * head);
        u.Rigid("shaft", Ball(MaterialSlot.Energy, 0.105f * g, 10), At(0f, 0.12f * g, 0.02f) * head);

        float reach = king ? 1.06f : elite ? 0.88f : 0.72f;
        Vector2[] blade =
        [
            V(0.06f, 0.22f), V(-0.32f * reach, 0.34f * reach), V(-0.78f * reach, 0.22f * reach),
            V(-1.04f * reach, -0.24f * reach), V(-0.74f * reach, -0.02f), V(-0.34f * reach, 0.10f * reach),
            V(0.04f, 0.06f),
        ];
        u.Rigid("shaft", Slab(MaterialSlot.Bone, 0.058f, 0.012f, blade), head);
        Vector2[] edge =
        [
            V(-0.32f * reach, 0.12f * reach), V(-0.74f * reach, 0.00f), V(-1.04f * reach, -0.24f * reach),
            V(-0.80f * reach, -0.10f * reach), V(-0.36f * reach, 0.04f * reach),
        ];
        u.Rigid("shaft", Slab(MaterialSlot.Energy, 0.064f, 0.008f, edge), head);
        if (elite)
        {
            u.Rigid("shaft", Spike(MaterialSlot.Gold, 0.044f * g, 0.36f * g, 5), Rot(0f, 0f, -24f) * At(0.08f, 0.18f, 0f) * head);
        }
        if (king)
        {
            u.Rigid("shaft", Spike(MaterialSlot.Crystal, 0.046f * g, 0.42f * g, 5), Rot(0f, 0f, 18f) * At(-0.22f, 0.28f, 0f) * head);
        }
    }

    private static void AttachMalakorSkullAndCrown(UnitBuild u, Matrix4x4 sw, bool elite, bool king)
    {
        float g = king ? 1.12f : elite ? 1.06f : 1f;
        float s = g * 1.40f;
        Matrix4x4 head = Rot(6f, 0f, 0f) * At(0f, 1.98f, 0.39f) * sw;

        // Oversized, gaunt, terrifying 3D Lich Sovereign skull facing 3/4 southwest!
        u.Rigid("crown", Ball(MaterialSlot.Bone, 0.25f * s, 0.26f * s, 0.24f * s, 14, 8), At(0f, 0.09f * s, -0.01f * s) * head);
        // Angry V-slanted skeletal brow ridge overhanging the hollow sockets + gaunt projecting cheekbones + sunken cheeks.
        Symmetry.Pair(u, "crown", [
            Slab(MaterialSlot.Bone, 0.20f * s, 0.014f,
                V(0.01f * s, 0.105f * s), V(0.230f * s, 0.195f * s),
                V(0.245f * s, 0.118f * s), V(0.018f * s, 0.078f * s))
                .Moved(At(0f, 0.025f * s, 0.140f * s)),
            Ball(MaterialSlot.Bone, 0.108f * s, 0.074f * s, 0.148f * s, 9, 5)
                .Moved(At(0.162f * s, -0.055f * s, 0.128f * s)),
            Ball(MaterialSlot.Abyss, 0.064f * s, 0.062f * s, 0.074f * s, 8, 5)
                .Moved(At(0.132f * s, -0.112f * s, 0.120f * s)),
        ], Id, head);

        // Abyss orbital plate framed by bone temples & brow, split into TWO glaring skull sockets + nasal cavity by MalakorEyes!
        u.Rigid("crown", Box(MaterialSlot.Abyss, 0.345f * s, 0.172f * s, 0.175f * s, 0.010f),
            At(0f, 0.026f * s, 0.176f * s) * head);
        Matrix4x4 eyeAt = At(0.024f * s, 0.028f * s, 0.268f * s) * head;
        u.With(Faces.MalakorEyes(eyeAt.Translation, Vector3.TransformNormal(Vector3.UnitZ, head)) with { Seat = Seat.On("crown") });

        // Upper maxilla bone ridge, gaping dark Abyss screaming/grinning mouth cavity, eerie throat glow, and skeletal lower jaw!
        u.Rigid("crown", Box(MaterialSlot.Bone, 0.215f * s, 0.052f * s, 0.200f * s, 0.012f),
            At(0f, -0.088f * s, 0.150f * s) * head);
        u.Rigid("crown", Box(MaterialSlot.Abyss, 0.215f * s, 0.155f * s, 0.155f * s, 0.010f),
            At(0f, -0.170f * s, 0.148f * s) * head);
        u.Rigid("crown", Ball(MaterialSlot.Energy, 0.056f * s, 0.048f * s, 0.052f * s, 8, 5),
            At(0f, -0.170f * s, 0.195f * s) * head);

        // Articulated gaunt skeletal lower jawbone (U-shaped mandible + sharp bony lich chin) jutting forward-down!
        Matrix4x4 jaw = Rot(16f, 0f, 0f) * At(0f, -0.190f * s, 0.095f * s) * head;
        u.Rigid("crown", Box(MaterialSlot.Bone, 0.205f * s, 0.068f * s, 0.205f * s, 0.016f),
            At(0f, -0.065f * s, 0.105f * s) * jaw);
        Symmetry.Pair(u, "crown", Box(MaterialSlot.Bone, 0.046f * s, 0.132f * s, 0.068f * s, 0.010f)
            .Moved(Rot(-16f, 0f, 0f) * At(0.102f * s, 0.012f * s, 0.056f * s)), Id, jaw);

        // Wicked grinning rows of bold sharp skeletal teeth & fangs along BOTH upper and lower jaws!
        foreach (var (x, len) in new[] { (-0.078f, 0.088f), (-0.040f, 0.068f), (0f, 0.076f), (0.040f, 0.068f), (0.078f, 0.088f) })
        {
            u.Rigid("crown", Spike(MaterialSlot.Bone, 0.020f * s, len * s, 4),
                Rot(180f) * At(x * s, -0.102f * s, 0.244f * s) * head);
        }
        foreach (var (x, len) in new[] { (-0.060f, 0.076f), (-0.020f, 0.066f), (0.020f, 0.066f), (0.060f, 0.076f) })
        {
            u.Rigid("crown", Spike(MaterialSlot.Bone, 0.019f * s, len * s, 4),
                At(x * s, -0.034f * s, 0.188f * s) * jaw);
        }

        // Towering jagged horned ossuary bone-and-gold necromancer crown seated cleanly above the scowling brow!
        float ch = king ? 0.54f : elite ? 0.38f : 0.26f;
        float cw = king ? 1.24f : elite ? 1.12f : 1f;
        u.Rigid("crown", Torus.Of(MaterialSlot.Gold, 0.230f * s, 0.030f * s, 18, 6), At(0f, 0.205f * s, 0.01f) * head);
        Vector2[] spikes =
        [
            V(-0.24f * cw * 1.15f, 0f), V(-0.32f * cw * 1.15f, ch * 0.72f), V(-0.14f * cw * 1.15f, ch * 0.36f),
            V(0f, ch), V(0.14f * cw * 1.15f, ch * 0.36f), V(0.32f * cw * 1.15f, ch * 0.72f), V(0.24f * cw * 1.15f, 0f),
        ];
        u.Rigid("crown", Slab(MaterialSlot.Bone, 0.072f, 0.014f, spikes), At(0f, 0.205f * s, 0.04f) * head);

        float hh = king ? 1.32f : elite ? 1.16f : 0.96f;
        Vector3 hr = new(0.19f * s, 0.19f * s, -0.02f);
        Vector3[] horn = new Curve(hr, hr + new Vector3(0.20f * hh, 0.14f * hh, -0.10f),
            hr + new Vector3(0.34f * hh, 0.36f * hh, -0.18f), hr + new Vector3(0.24f * hh, 0.58f * hh, -0.10f)).Path(6);
        Symmetry.Pair(u, "crown", Tube(MaterialSlot.Bone, horn,
            [0.058f, 0.050f, 0.042f, 0.032f, 0.022f, 0.012f], 7), Id, head);
        if (king) u.Rigid("crown", Ball(MaterialSlot.Energy, 0.072f, 10), At(0f, 0.34f * s, 0.09f * s) * head);
    }

    private static void AttachMalakorPhylacterySun(UnitBuild u, Matrix4x4 view, bool elite, bool king)
    {
        Matrix4x4 sun = Rot(0f, -20f, 0f) * At(-0.04f, 2.24f, -0.34f) * view;
        if (!elite)
        {
            u.Rigid("crown", Torus.Of(MaterialSlot.Crystal, 0.48f, 0.034f, 22, 6).Moved(Rot(90f)), sun);
            return;
        }

        float r = king ? 0.90f : 0.62f;
        u.Rigid("crown", Torus.Of(MaterialSlot.Energy, r, king ? 0.048f : 0.038f, 32, 8).Moved(Rot(90f)), sun);
        u.Rigid("crown", Torus.Of(MaterialSlot.Crystal, r * 0.84f, 0.036f, 28, 7).Moved(Rot(90f)), At(0f, 0f, -0.02f) * sun);

        int rays = king ? 10 : 6;
        for (int k = 0; k < rays; k++)
        {
            float deg = -84f + (k * (168f / (rays - 1)));
            float rad = deg * MathF.PI / 180f;
            float len = (k % 2 == 0) ? (king ? 0.36f : 0.24f) : (king ? 0.24f : 0.16f);
            MaterialSlot slot = (k % 2 == 0) ? MaterialSlot.Energy : MaterialSlot.Crystal;
            Vector3 p = new(MathF.Sin(rad) * (r + 0.02f), MathF.Cos(rad) * (r + 0.02f), 0f);
            u.Rigid("crown", Spike(slot, 0.044f, len, 5).Moved(Rot(0f, 0f, -deg + 14f) * At(p)), sun);
        }

        if (!king) return;
        foreach (float deg in new[] { -68f, -34f, 34f, 68f })
        {
            float rad = deg * MathF.PI / 180f;
            Vector3 p = new(MathF.Sin(rad) * 1.18f, MathF.Cos(rad) * 1.18f, 0.04f);
            Vector2[] rune = [V(0f, 0.14f), V(0.072f, 0f), V(0f, -0.14f), V(-0.072f, 0f)];
            u.Rigid("crown", Slab(MaterialSlot.Energy, 0.038f, 0.008f, rune), Rot(0f, 0f, -deg) * At(p) * sun);
            u.Rigid("crown", Ball(MaterialSlot.Crystal, 0.040f, 8), At(p + new Vector3(0f, 0f, 0.028f)) * sun);
        }
    }
}
