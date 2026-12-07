using System.Numerics;
using AstralBreach.Art.Units.Profile;
using PixelForge.Palette;
using PixelForge.Sdf;
using PixelForge.Shading;
using static Kit;

/// <summary>
/// Ember Whelp (<c>mythic_ember_whelp</c>): an agile winged Dreadwyrm Brood mini-drake hovering above its base on
/// <see cref="FloatRig"/>. Built in <see cref="ViewerFrame"/> with crisp bilateral symmetry: swept dark-crimson and
/// obsidian bat-dragon wings, a horned drake skull with glowing fiery-gold eyes, tucked taloned feet, and a curled
/// flaming tail. Elite adds bronze chest scale armour, swept dual crest horns, and molten wing-bone spines; Champion
/// flares wider double-spined wings with glowing magma ribs, a blazing furnace chest core, a dorsal fire mane, and
/// twin blazing tail-plume flames.
/// </summary>
public static partial class Designs
{
    private static UnitBuild MythicEmberWhelp(Tier tier)
    {
        bool elite = tier >= Tier.Elite, champion = tier == Tier.Champion;
        const float hover = 0.56f;
        float top = champion ? 2.02f : elite ? 1.82f : 1.66f;
        var fireRamp = new RampStyle(4, 0.32f, 0.06f, 16f, 1.28f);
        var u = new UnitBuild(new FloatRig(hover, 1.38f, top), UnitFaction.Forge)
            .Standing(ProceduralRig.Idle, 0f)
            .Style(MaterialSlot.Hide, TwoTone.Of("#261d2b", 0.10f, 0.05f))
            .Style(MaterialSlot.Armor, TwoTone.Of("#6e2924", 0.10f, 0.05f))
            .Style(MaterialSlot.Cloth, TwoTone.Of("#4d1c22", 0.09f, 0.04f))
            .Style(MaterialSlot.Trim, TwoTone.Of("#d4983a", 0.10f, 0.05f))
            .Style(MaterialSlot.Bone, TwoTone.Of("#e2d4b8", 0.09f, 0.04f))
            .Style(MaterialSlot.Abyss, SurfaceStyle.Matte(Rgb.FromHex("#0e0812")))
            .Style(MaterialSlot.Energy, new SurfaceStyle(
                PaletteRamp.Create(Rgb.FromHex("#ff7a1a"), fireRamp), 0f, 1f, true))
            .Style(MaterialSlot.Lava, Ember("#ffd25a"))
            .Glow(Rgb.FromHex("#ff8c1a"))
            .Backdropped(Rgb.FromHex("#241010"))
            .Scaled(0.84f * tier.Size());

        Matrix4x4 view = ViewerFrame.On(u, "body", Vector3.Zero);
        AttachWhelpBodyAndTail(u, view, elite, champion);
        AttachWhelpHead(u, view, elite, champion);
        AttachWhelpWings(u, view, elite, champion);
        return u;
    }

    private static void AttachWhelpBodyAndTail(UnitBuild u, Matrix4x4 view, bool elite, bool champion)
    {
        float g = champion ? 1.12f : elite ? 1.06f : 1f;
        // Sinuous hovering drake torso arching from lower belly up to chest and a distinct lifted scaly neck!
        Vector3[] trunk = [new(0f, 0.64f, -0.08f), new(0f, 0.86f, 0.02f), new(0f, 1.10f, 0.05f), new(0.02f, 1.30f, 0.02f)];
        u.Rigid("body", Shape.Sweep(MaterialSlot.Hide, trunk,
            [0.11f * g, 0.18f * g, 0.20f * g, 0.105f * g],
            [0.11f * g, 0.16f * g, 0.18f * g, 0.105f * g], 12, Vector3.UnitZ), view);

        // Bronze-gold belly plates across chest (lower two only on Champion so chest core reads cleanly).
        int bellyPlates = champion ? 2 : 3;
        for (int k = 0; k < bellyPlates; k++)
        {
            float y = 0.78f + (k * 0.11f);
            float w = (0.12f + (k * 0.015f)) * g;
            u.Rigid("body", Ball(MaterialSlot.Trim, w, 0.042f, 0.08f, 10, 5), At(0f, y, 0.16f * g) * view);
        }

        // Tucked clawed hind legs hanging below the hovering body.
        Shape leg = Tube(MaterialSlot.Hide,
            [new(0.11f * g, 0.74f, 0.02f), new(0.16f * g, 0.58f, 0.08f), new(0.13f * g, 0.44f, 0.12f)],
            [0.056f * g, 0.044f * g, 0.036f * g], 7);
        Shape clawA = Spike(MaterialSlot.Bone, 0.018f, 0.095f, 4).Moved(Rot(115f, 0f, -12f) * At(0.11f * g, 0.44f, 0.14f));
        Shape clawB = Spike(MaterialSlot.Bone, 0.018f, 0.095f, 4).Moved(Rot(115f, 0f, 12f) * At(0.15f * g, 0.44f, 0.14f));
        Symmetry.Pair(u, "body", [leg, clawA, clawB], Id, view);

        AttachWhelpTailAndCore(u, view, elite, champion);
    }

    private static void AttachWhelpTailAndCore(UnitBuild u, Matrix4x4 view, bool elite, bool champion)
    {
        Vector3[] tail = new Curve(
            new(0f, 0.66f, -0.10f), new(-0.18f, 0.42f, -0.14f),
            new(-0.40f, 0.44f, -0.06f), new(-0.46f, 0.72f, 0.02f)).Path(7);
        u.Rigid("body", Tube(MaterialSlot.Hide, tail,
            [0.092f, 0.078f, 0.064f, 0.052f, 0.042f, 0.032f, 0.024f], 8), view);
        float flameScale = champion ? 1.40f : elite ? 1.18f : 1f;
        u.Rigid("body", Ball(MaterialSlot.Lava, 0.064f * flameScale, 8), At(tail[^1]) * view);
        u.Rigid("body", Flame(MaterialSlot.Energy, tail[^1],
            new Vector3(-0.32f, 1f, 0.08f), Vector3.UnitZ, 0.28f * flameScale, 0.068f * flameScale), view);
        if (!champion) return;
        u.Rigid("body", Ball(MaterialSlot.Abyss, 0.125f, 0.14f, 0.08f, 10, 6), At(0f, 1.02f, 0.19f) * view);
        u.Rigid("body", Ball(MaterialSlot.Lava, 0.088f, 0.105f, 0.065f, 10, 6), At(0f, 1.02f, 0.23f) * view);
        u.Rigid("body", Flame(MaterialSlot.Lava, tail[^2],
            new Vector3(-0.68f, 0.85f, 0.08f), Vector3.UnitZ, 0.24f, 0.056f), view);
    }

    private static void AttachWhelpHead(UnitBuild u, Matrix4x4 view, bool elite, bool champion)
    {
        float g = champion ? 1.16f : elite ? 1.10f : 1.04f;
        // Distinct arched S-curved dragon neck lifting the head cleanly clear of the shoulders and wings!
        Vector3[] neck = new Curve(
            new(0.02f, 1.20f, 0.02f),
            new(0.06f, 1.34f, -0.04f),
            new(0.02f, 1.46f, 0.04f),
            new(-0.04f, 1.50f, 0.14f)).Path(6);
        u.Rigid("crown", Shape.Sweep(MaterialSlot.Hide, neck,
            [0.105f * g, 0.095f * g, 0.090f * g, 0.088f * g, 0.092f * g, 0.098f * g],
            [0.100f * g, 0.092f * g, 0.088f * g, 0.086f * g, 0.090f * g, 0.096f * g], 10, Vector3.UnitZ), view);
        for (int k = 1; k <= 4; k++)
        {
            u.Rigid("crown", Ball(MaterialSlot.Trim, 0.072f * g, 0.026f * g, 0.055f * g, 8, 5),
                At(neck[k] + new Vector3(-0.02f, -0.01f, 0.072f * g)) * view);
            u.Rigid("crown", Spike(MaterialSlot.Bone, 0.020f * g, (elite ? 0.11f : 0.085f) * g, 4),
                Rot(-58f, 0f, -14f) * At(neck[k] + new Vector3(0.03f, 0.02f, -0.075f * g)) * view);
        }

        // True 3/4 southwest dragon head angle (-42° yaw) lifted cleanly clear of chest & wings!
        Matrix4x4 sw = Rot(0f, -42f, 0f) * At(-0.05f, 1.54f, 0.17f) * view;
        Matrix4x4 head = Rot(4f, 0f, 0f) * sw;

        // Sculpted 3D dragon cranium + sweeping crimson brow plates + pointed cheek-fins.
        u.Rigid("crown", Ball(MaterialSlot.Hide, 0.175f * g, 0.155f * g, 0.190f * g, 14, 8),
            At(0f, 0.045f * g, 0.01f) * head);
        Symmetry.Pair(u, "crown", [
            Slab(MaterialSlot.Armor, 0.21f * g, 0.014f,
                V(0.012f * g, 0.132f * g), V(0.205f * g, 0.200f * g),
                V(0.225f * g, 0.125f * g), V(0.025f * g, 0.105f * g))
                .Moved(At(0f, 0.010f * g, 0.055f * g)),
            Slab(MaterialSlot.Trim, 0.14f * g, 0.010f,
                V(0.14f * g, 0.01f * g), V(0.23f * g, -0.04f * g),
                V(0.18f * g, -0.09f * g), V(0.12f * g, -0.04f * g))
                .Moved(At(0f, 0f, 0.025f * g)),
            Spike(MaterialSlot.Bone, 0.026f * g, (elite ? 0.17f : 0.13f) * g, 5)
                .Moved(Rot(-18f, 0f, -76f) * At(0.145f * g, -0.015f * g, -0.01f)),
        ], Id, head);

        // Deep, proud, unobstructed Abyss orbital trench directly beneath the raised brow ridge + fierce 3/4 gold dragon eyes!
        u.Rigid("crown", Box(MaterialSlot.Abyss, 0.300f * g, 0.132f * g, 0.145f * g, 0.010f),
            At(0f, 0.078f * g, 0.155f * g) * head);
        Matrix4x4 eyeAt = At(0.024f * g, 0.086f * g, 0.230f * g) * head;
        u.With(Faces.EmberWhelpEyes(eyeAt.Translation, Vector3.TransformNormal(Vector3.UnitZ, head))
            with { Seat = Seat.On("crown") });

        AttachWhelpDragonMuzzle(u, head, g, elite, champion);
        AttachWhelpHornsAndCrest(u, head, g, elite, champion);
    }

    private static void AttachWhelpDragonMuzzle(UnitBuild u, Matrix4x4 head, float g, bool elite, bool champion)
    {
        // Elongated tapered 3D dragon snout projecting boldly forward-southwest (+Z) cleanly BELOW the eye trench!
        Vector3[] snoutPath = [new(0f, -0.020f * g, 0.11f * g), new(0f, -0.018f * g, 0.29f * g), new(0f, -0.012f * g, 0.47f * g)];
        u.Rigid("crown", Shape.Sweep(MaterialSlot.Hide, snoutPath,
            [0.155f * g, 0.130f * g, 0.098f * g], [0.066f * g, 0.058f * g, 0.048f * g], 10, Vector3.UnitY), head);
        u.Rigid("crown", Box(MaterialSlot.Armor, 0.145f * g, 0.040f * g, 0.30f * g, 0.010f),
            At(0f, 0.002f * g, 0.34f * g) * head);
        u.Rigid("crown", Spike(MaterialSlot.Bone, 0.028f * g, 0.125f * g, 5),
            Rot(-24f, 0f, 0f) * At(0f, 0.032f * g, 0.43f * g) * head);
        // Flared dark nostrils near the snout tip.
        Symmetry.Pair(u, "crown", Ball(MaterialSlot.Abyss, 0.018f * g, 0.014f * g, 0.020f * g, 6, 4)
            .Moved(At(0.064f * g, 0.000f * g, 0.435f * g)), Id, head);

        // Deep dark Abyss roaring maw interior + glowing fiery ember throat recessed cleanly behind the fangs!
        u.Rigid("crown", Box(MaterialSlot.Abyss, 0.190f * g, 0.170f * g, 0.21f * g, 0.012f),
            At(0f, -0.130f * g, 0.13f * g) * head);
        u.Rigid("crown", Ball(MaterialSlot.Energy, (champion ? 0.070f : 0.058f) * g, 0.056f * g, 0.068f * g, 10, 6),
            At(0f, -0.128f * g, 0.21f * g) * head);
        u.Rigid("crown", Ball(MaterialSlot.Lava, (champion ? 0.042f : 0.034f) * g, 0.036f * g, 0.046f * g, 8, 5),
            At(0f, -0.128f * g, 0.24f * g) * head);

        // Wide-open hinged lower dragon jaw (35°) with crimson-bronze chin edge so the roaring mouth silhouette pops!
        Matrix4x4 jaw = Rot(35f, 0f, 0f) * At(0f, -0.125f * g, 0.10f * g) * head;
        u.Rigid("crown", Box(MaterialSlot.Hide, 0.160f * g, 0.058f * g, 0.35f * g, 0.012f),
            At(0f, -0.036f * g, 0.175f * g) * jaw);
        u.Rigid("crown", Box(MaterialSlot.Armor, 0.134f * g, 0.036f * g, 0.31f * g, 0.008f),
            At(0f, -0.060f * g, 0.190f * g) * jaw);
        u.Rigid("crown", Spike(MaterialSlot.Bone, 0.024f * g, 0.100f * g, 5),
            Rot(155f, 0f, 0f) * At(0f, -0.062f * g, 0.335f * g) * jaw);

        // Crisp staggered rows of sharp ivory fangs along BOTH upper & lower dragon jaws!
        Symmetry.Pair(u, "crown", [
            Spike(MaterialSlot.Bone, 0.024f * g, 0.115f * g, 5).Moved(Rot(180f) * At(0.074f * g, -0.042f * g, 0.425f * g)),
            Spike(MaterialSlot.Bone, 0.019f * g, 0.090f * g, 5).Moved(Rot(180f) * At(0.092f * g, -0.046f * g, 0.330f * g)),
            Spike(MaterialSlot.Bone, 0.018f * g, 0.085f * g, 5).Moved(Rot(180f) * At(0.102f * g, -0.048f * g, 0.235f * g)),
        ], Id, head);
        Symmetry.Pair(u, "crown", [
            Spike(MaterialSlot.Bone, 0.022f * g, 0.105f * g, 5).Moved(At(0.062f * g, -0.006f * g, 0.315f * g)),
            Spike(MaterialSlot.Bone, 0.018f * g, 0.085f * g, 5).Moved(At(0.078f * g, -0.006f * g, 0.220f * g)),
            Spike(MaterialSlot.Bone, 0.016f * g, 0.075f * g, 5).Moved(At(0.086f * g, -0.006f * g, 0.135f * g)),
        ], Id, jaw);
    }

    private static void AttachWhelpHornsAndCrest(UnitBuild u, Matrix4x4 head, float g, bool elite, bool champion)
    {
        float hornLen = champion ? 1.38f : elite ? 1.18f : 1f;
        // Bold swept-back curved dragon horns arcing back-and-up along the 3/4 skull profile!
        Vector3 r1 = new(0.105f * g, 0.115f * g, -0.02f);
        Vector3[] horn = new Curve(
            r1,
            r1 + new Vector3(0.12f * hornLen, 0.14f * hornLen, -0.17f * hornLen),
            r1 + new Vector3(0.18f * hornLen, 0.30f * hornLen, -0.34f * hornLen),
            r1 + new Vector3(0.11f * hornLen, 0.44f * hornLen, -0.30f * hornLen)).Path(6);
        Symmetry.Pair(u, "crown", Tube(MaterialSlot.Bone, horn,
            [0.048f * g, 0.042f * g, 0.034f * g, 0.026f * g, 0.018f * g, 0.010f], 7), Id, head);

        if (elite)
        {
            Vector3 r2 = new(0.135f * g, 0.020f * g, -0.02f);
            Vector3[] lowerHorn =
            [
                r2,
                r2 + new Vector3(0.14f * hornLen, 0.02f * hornLen, -0.14f * hornLen),
                r2 + new Vector3(0.22f * hornLen, 0.11f * hornLen, -0.26f * hornLen),
            ];
            Symmetry.Pair(u, "crown", Tube(MaterialSlot.Trim, lowerHorn, [0.034f * g, 0.026f * g, 0.012f], 6), Id, head);
        }
        if (champion)
        {
            // Swept-back fierce dragon crown spikes & fiery dorsal crest mane behind the horns!
            u.Rigid("crown", Spike(MaterialSlot.Trim, 0.036f * g, 0.26f * g, 5),
                Rot(-26f, 0f, 0f) * At(0f, 0.14f * g, 0.02f) * head);
            u.Rigid("crown", Flame(MaterialSlot.Energy, new Vector3(0f, 0.14f * g, -0.12f * g),
                new Vector3(0f, 0.88f, -0.48f), Vector3.UnitZ, 0.34f, 0.078f), head);
        }
    }

    private static void AttachWhelpWings(UnitBuild u, Matrix4x4 view, bool elite, bool champion)
    {
        float span = champion ? 1.08f : elite ? 0.88f : 0.72f;
        float lift = champion ? 0.66f : elite ? 0.54f : 0.44f;
        Vector3 sh = new(0.14f, 1.12f, -0.12f);
        Vector3 apex = sh + new Vector3(span * 0.68f, lift, -0.04f);
        Vector3 outer = sh + new Vector3(span, lift * 0.22f, -0.02f);
        Vector3 lower = sh + new Vector3(span * 0.70f, -0.22f, -0.04f);

        Vector2 sh2 = V(sh.X, sh.Y);
        Vector2 arc1 = Vector2.Lerp(sh2, V((apex.X + outer.X) * 0.5f, (apex.Y + outer.Y) * 0.5f), 0.82f);
        Vector2 arc2 = Vector2.Lerp(sh2, V((outer.X + lower.X) * 0.5f, (outer.Y + lower.Y) * 0.5f), 0.82f);
        Vector2 arc3 = V((lower.X + sh.X) * 0.52f, sh.Y - 0.26f);

        Vector3[] spar = new Curve(sh, sh + new Vector3(span * 0.28f, lift * 0.66f, -0.02f),
            apex - new Vector3(0.08f, -0.05f, 0f), apex).Path(6);
        Shape membrane = Slab(MaterialSlot.Cloth, 0.032f, 0.008f,
            V(sh.X, sh.Y), V(spar[2].X, spar[2].Y), V(spar[4].X, spar[4].Y),
            V(apex.X, apex.Y), arc1, V(outer.X, outer.Y),
            arc2, V(lower.X, lower.Y), arc3, V(sh.X + 0.02f, sh.Y - 0.30f))
            .Moved(At(0f, 0f, -0.05f));
        Shape wingArm = Tube(MaterialSlot.Armor, spar, [0.048f, 0.042f, 0.036f, 0.028f, 0.022f, 0.014f], 7);
        Shape thumbClaw = Spike(MaterialSlot.Bone, 0.026f, elite ? 0.22f : 0.16f, 5)
            .Moved(Rot(0f, 0f, -26f) * At(apex));
        Symmetry.Pair(u, "body", [membrane, wingArm, thumbClaw], Id, view);
        if (elite) AttachWhelpWingSpines(u, view, sh, apex, outer, lower, champion);
    }

    private static void AttachWhelpWingSpines(
        UnitBuild u, Matrix4x4 view, Vector3 sh, Vector3 apex, Vector3 outer, Vector3 lower, bool champion)
    {
        Vector3[] midRib = [Vector3.Lerp(sh, apex, 0.42f) with { Z = 0.01f },
            Vector3.Lerp(sh, outer, 0.58f) with { Z = 0.01f }, outer with { Z = 0.01f }];
        Symmetry.Pair(u, "body", [
            Tube(MaterialSlot.Energy, midRib, [0.028f, 0.024f, 0.016f], 6),
            Spike(MaterialSlot.Bone, 0.026f, 0.18f, 5).Moved(Rot(0f, 0f, -68f) * At(outer)),
        ], Id, view);
        if (!champion) return;
        Vector3[] lowRib = [(sh + new Vector3(0.06f, -0.14f, 0f)) with { Z = 0.01f },
            Vector3.Lerp(sh, lower, 0.56f) with { Z = 0.01f }, lower with { Z = 0.01f }];
        Symmetry.Pair(u, "body", [
            Tube(MaterialSlot.Lava, lowRib, [0.028f, 0.022f, 0.016f], 6),
            Spike(MaterialSlot.Trim, 0.026f, 0.20f, 5).Moved(Rot(0f, 0f, -112f) * At(lower)),
        ], Id, view);
    }
}
