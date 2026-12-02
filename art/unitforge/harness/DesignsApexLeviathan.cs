using System.Numerics;
using AstralBreach.Art.Units.Profile;
using PixelForge.Palette;
using PixelForge.Sdf;
using PixelForge.Shading;
using static Kit;

/// <summary>
/// Apex Leviathan (<c>boss_apex_leviathan</c>): Act 3 Kinetic/Reaper Vanguard Boss rebuilt as a colossal
/// Lovecraftian / Cthulhu-esque Eldritch Abyssal Leviathan on <see cref="StructureRig"/> — bulbous cephalopod
/// cranium with swept crown horns and a fiery-orange eldritch eye cluster, thick writhing Cthulhu facial
/// beard-tentacles, jagged magma-riven chest (<c>#ff6a3a</c>/<c>#ff7a1a</c>), huge wide-posed bone-clawed
/// cleave arms, concave scalloped dragon-bat wings, and a coiling mass of muscular oceanic base tentacles.
/// </summary>
public static partial class Designs
{
    /// <summary>Builds <c>boss_apex_leviathan</c> across Standard, Elite, and Champion tiers.</summary>
    private static UnitBuild ApexLeviathan(Tier tier)
    {
        bool elite = tier >= Tier.Elite, king = tier == Tier.Champion;
        var plasmaRamp = new RampStyle(4, 0.30f, 0.05f, 8f, 1.25f);
        float top = king ? 2.66f : elite ? 2.46f : 2.30f;
        var u = new UnitBuild(new StructureRig(0.45f, 1.76f, top, 0.54f), UnitFaction.Kinetic)
            .Standing(ProceduralRig.Idle, 0f)
            .Style(MaterialSlot.Hide, TwoTone.Of("#1d1626", 0.09f, 0.04f))
            .Style(MaterialSlot.Armor, TwoTone.Of("#6d242c", 0.10f, 0.04f))
            .Style(MaterialSlot.Trim, TwoTone.Of("#a8423e", 0.10f, 0.04f))
            .Style(MaterialSlot.Cloth, TwoTone.Of("#3b1c2a", 0.09f, 0.04f))
            .Style(MaterialSlot.Bone, TwoTone.Of("#e2d4ba", 0.10f, 0.04f))
            .Style(MaterialSlot.Abyss, TwoTone.Of("#0a060e", 0.04f, 0.02f))
            .Style(MaterialSlot.Lava, new SurfaceStyle(
                PaletteRamp.Create(Rgb.FromHex("#ff6a3a"), plasmaRamp), 0f, 1f, true))
            .Glow(Rgb.FromHex("#ff6a3a"))
            .Backdropped(Rgb.FromHex("#220d16"))
            .Scaled(1.50f * tier.Size());

        Matrix4x4 view = ViewerFrame.On(u, "base", Vector3.Zero);
        AttachTentacleBase(u, view, elite, king);
        AttachEldritchTorso(u, view, elite, king);
        AttachClawedArms(u, view, elite, king);
        AttachCthulhuHead(u, view, elite, king);
        AttachAbyssalWings(u, view, elite, king);
        return u;
    }

    private static void AttachTentacleBase(UnitBuild u, Matrix4x4 view, bool elite, bool king)
    {
        float g = king ? 1.16f : elite ? 1.08f : 1f;
        // Compact core hidden inside interlocking foreground & lateral coiling sea-horror tentacles.
        Vector2[] mound =
        [
            V(0f, 0.04f), V(0.32f * g, 0.06f), V(0.30f * g, 0.24f), V(0.27f * g, 0.50f), V(0f, 0.56f),
        ];
        u.Rigid("base", Shape.Lathe(MaterialSlot.Hide, mound, 14, smoothProfile: true), view);
        for (int k = 0; k < 4; k++)
        {
            float y = 0.56f - (k * 0.11f);
            float rw = (0.19f + (k * 0.025f)) * g;
            u.Rigid("base", Ball(k % 2 == 0 ? MaterialSlot.Armor : MaterialSlot.Trim, rw, 0.040f, 0.20f * g, 12, 6),
                At(0f, y, 0.13f + (k * 0.02f)) * view);
        }

        // Foreground coiling tentacles sweeping across the lower base so there is no flat pawn pedestal.
        Vector3[] frontCoil = new Curve(new(0.06f, 0.20f, 0.26f), new(0.26f * g, 0.08f, 0.42f),
            new(0.46f * g, 0.04f, 0.36f), new(0.60f * g, 0.16f, 0.28f)).Path(6);
        Symmetry.Pair(u, "base", [
            Tube(MaterialSlot.Hide, frontCoil, [0.115f, 0.10f, 0.085f, 0.068f, 0.048f, 0.022f], 8),
            Ball(MaterialSlot.Trim, 0.042f, 6).Moved(At(frontCoil[3])),
        ], Id, view);
        AttachBaseCoils(u, view, elite, king);
    }

    private static void AttachBaseCoils(UnitBuild u, Matrix4x4 view, bool elite, bool king)
    {
        float reach = king ? 1.20f : elite ? 1.10f : 1f;
        (Vector3 P0, Vector3 C1, Vector3 C2, Vector3 Tip, float R, MaterialSlot Slot)[] coils =
        [
            (new(0.18f, 0.36f, 0.16f), new(0.42f, 0.44f, 0.38f),
                new(0.68f, 0.06f, 0.44f), new(0.84f, 0.24f, 0.34f), 0.115f, MaterialSlot.Armor),
            (new(0.22f, 0.30f, 0.02f), new(0.54f, 0.38f, 0.12f),
                new(0.82f, 0.06f, 0.10f), new(0.96f, 0.30f, -0.02f), 0.122f, MaterialSlot.Hide),
            (new(0.20f, 0.28f, -0.14f), new(0.48f, 0.36f, -0.24f),
                new(0.76f, 0.12f, -0.30f), new(0.90f, 0.44f, -0.22f), 0.108f, MaterialSlot.Armor),
        ];
        foreach (var (p0, c1, c2, tip, r, slot) in coils)
        {
            Vector3[] path = new Curve(p0, c1 * reach, c2 * reach, tip * reach).Path(8);
            float[] radii = [r, r * 0.88f, r * 0.74f, r * 0.60f, r * 0.48f, r * 0.36f, r * 0.24f, 0.016f];
            Symmetry.Pair(u, "base", [
                Tube(slot, path, radii, 8),
                Ball(MaterialSlot.Lava, r * 0.34f, 7).Moved(At(path[5])),
                Ball(MaterialSlot.Trim, r * 0.30f, 7).Moved(At(path[3])),
            ], Id, view);
        }

        if (!elite) return;
        float sideRise = king ? 1.04f : 0.82f;
        Vector3[] rearing = new Curve(new(0.26f, 0.44f, 0.08f), new(0.66f * reach, 0.40f, 0.20f),
            new(0.90f * reach, sideRise * 0.70f, 0.12f), new(0.98f * reach, sideRise, -0.04f)).Path(7);
        Symmetry.Pair(u, "base", [
            Tube(MaterialSlot.Armor, rearing, [0.112f, 0.094f, 0.076f, 0.058f, 0.042f, 0.026f, 0.012f], 7),
            Spike(MaterialSlot.Bone, 0.028f, 0.14f, 5).Moved(Rot(14f, 0f, -24f) * At(rearing[^1])),
        ], Id, view);
    }

    private static void AttachEldritchTorso(UnitBuild u, Matrix4x4 view, bool elite, bool king)
    {
        float w = king ? 1.18f : elite ? 1.09f : 1f;
        Vector3[] spine = [new(0f, 0.48f, 0f), new(0f, 0.88f, 0.02f), new(0f, 1.34f, 0.05f), new(0f, 1.66f, 0.02f)];
        u.Soft(Shape.Sweep(MaterialSlot.Hide, spine,
            [0.29f * w, 0.26f * w, 0.41f * w, 0.32f * w],
            [0.24f * w, 0.22f * w, 0.29f * w, 0.23f * w], 14, Vector3.UnitZ), view, "shaft");

        Symmetry.Pair(u, "shaft", [
            Shell(MaterialSlot.Armor, [V(0.06f, 0f), V(0.34f * w, 0.12f), V(0.16f * w, 0.07f)],
                0.040f, 170f, V(1f, 0.92f), 90f, 12).Moved(Rot(10f, 0f, -22f) * At(0.24f * w, 1.54f, 0.02f)),
            Box(MaterialSlot.Armor, 0.20f * w, 0.052f, 0.075f, 0.014f)
                .Moved(Rot(0f, 14f, -16f) * At(0.19f * w, 1.24f, 0.24f * w)),
            Box(MaterialSlot.Armor, 0.17f * w, 0.048f, 0.070f, 0.014f)
                .Moved(Rot(0f, 14f, -20f) * At(0.16f * w, 1.04f, 0.22f * w)),
            Box(MaterialSlot.Trim, 0.13f * w, 0.036f, 0.062f, 0.012f)
                .Moved(Rot(0f, 12f, -18f) * At(0.14f * w, 0.84f, 0.21f * w)),
        ], Id, view);

        u.Rigid("shaft", Ball(MaterialSlot.Abyss, 0.145f * w, 0.24f, 0.095f, 10, 6),
            At(0f, 1.15f, 0.24f * w) * view);
        u.Rigid("shaft", Ball(MaterialSlot.Lava, 0.082f * w, 0.18f, 0.068f, 10, 6),
            At(0f, 1.15f, 0.305f * w) * view);
        if (elite)
        {
            Symmetry.Pair(u, "shaft", Spike(MaterialSlot.Bone, 0.034f * w, 0.22f * w, 5)
                .Moved(Rot(-20f, 0f, -44f) * At(0.39f * w, 1.62f, 0.0f)), Id, view);
        }
    }

    private static void AttachClawedArms(UnitBuild u, Matrix4x4 view, bool elite, bool king)
    {
        float g = king ? 1.18f : elite ? 1.09f : 1f;
        Vector3 sh = new(0.34f * g, 1.52f, 0.02f);
        Vector3 el = new(0.64f * g, 1.15f, 0.08f);
        Vector3 wr = new(0.88f * g, 1.32f, 0.26f);
        Vector3[] upper = new Curve(sh, new(0.47f * g, 1.42f, 0.04f), new(0.57f * g, 1.26f, 0.06f), el).Path(5);
        Vector3[] fore = new Curve(el, new(0.75f * g, 1.14f, 0.14f), new(0.83f * g, 1.22f, 0.20f), wr).Path(5);

        Shape deltoid = Ball(MaterialSlot.Armor, 0.155f * g, 0.115f * g, 0.135f * g, 10, 6)
            .Moved(Rot(0f, 0f, -38f) * At(0.41f * g, 1.48f, 0.02f));
        Shape bicep = Tube(MaterialSlot.Hide, upper,
            [0.160f * g, 0.146f * g, 0.134f * g, 0.120f * g, 0.106f * g], 9);
        Shape forearm = Tube(MaterialSlot.Hide, fore,
            [0.114f * g, 0.124f * g, 0.112f * g, 0.096f * g, 0.084f * g], 9);
        Shape bracer = Shell(MaterialSlot.Armor, [V(0.04f, 0f), V(0.115f * g, 0.068f), V(0.058f, 0.036f)],
            0.030f, 200f, V(1f, 1.1f), 90f, 10).Moved(Rot(24f, -24f, 28f) * At(fore[2]));
        Shape elbowFin = Spike(MaterialSlot.Armor, 0.044f * g, 0.28f * g, 5)
            .Moved(Rot(-138f, -10f, -42f) * At(el + new Vector3(0.03f, -0.02f, -0.02f)));
        Symmetry.Pair(u, "shaft", [deltoid, bicep, forearm, bracer, elbowFin], Id, view);

        AttachClawHandAndVeins(u, view, fore, wr, g, elite, king);
    }

    private static void AttachClawHandAndVeins(
        UnitBuild u, Matrix4x4 view, Vector3[] fore, Vector3 wr, float g, bool elite, bool king)
    {
        Shape palm = Ball(MaterialSlot.Armor, 0.096f * g, 0.088f * g, 0.105f * g, 9, 5)
            .Moved(Rot(14f, -24f, 20f) * At(wr));
        Symmetry.Pair(u, "shaft", palm, Id, view);

        (float Dx, float Dy, float Len, float RotX, float RotZ)[] claws =
        [
            (-0.02f, 0.06f, 0.25f, 34f, 16f), (0.04f, 0.04f, 0.30f, 38f, -20f),
            (0.06f, -0.01f, 0.28f, 44f, -46f), (0.04f, -0.06f, 0.22f, 52f, -72f),
        ];
        foreach (var (dx, dy, len, rx, rz) in claws)
        {
            Shape talon = Spike(MaterialSlot.Bone, 0.023f * g, len * g, 5)
                .Moved(Rot(rx, 0f, rz) * At(wr + new Vector3(dx * g, dy * g, 0.03f * g)));
            Symmetry.Pair(u, "shaft", talon, Id, view);
        }

        if (!elite) return;
        Vector3 off = new(-0.01f * g, 0.04f, 0.055f);
        Vector3[] vein = [fore[0] + off, fore[1] + off, fore[2] + off, fore[3] + off];
        float vr = king ? 0.024f : 0.019f;
        Symmetry.Pair(u, "shaft", [
            Tube(MaterialSlot.Lava, vein, [vr, vr * 0.92f, vr * 0.85f, vr * 0.65f], 6),
            Spike(MaterialSlot.Lava, 0.030f * g, 0.24f * g, 5)
                .Moved(Rot(-135f, -10f, -44f) * At(fore[0] + new Vector3(0.04f, -0.04f, -0.01f))),
        ], Id, view);
    }

    private static void AttachCthulhuHead(UnitBuild u, Matrix4x4 view, bool elite, bool king)
    {
        float g = king ? 1.15f : elite ? 1.07f : 1f;
        u.Rigid("crown", Ball(MaterialSlot.Hide, 0.25f * g, 0.30f * g, 0.26f * g, 14, 8),
            At(0f, 1.97f, 0.03f) * view);
        u.Rigid("crown", Ball(MaterialSlot.Armor, 0.11f * g, 0.26f * g, 0.14f * g, 10, 6),
            At(0f, 2.02f, 0.06f) * view);
        Symmetry.Pair(u, "crown", Ball(MaterialSlot.Armor, 0.09f * g, 0.22f * g, 0.12f * g, 10, 6)
            .Moved(Rot(0f, 0f, -14f) * At(0.14f * g, 1.98f, 0.04f)), Id, view);
        u.Rigid("crown", Ball(MaterialSlot.Abyss, 0.185f * g, 0.115f, 0.125f, 10, 6),
            At(0f, 1.84f, 0.21f * g) * view);
        Symmetry.Pair(u, "crown", Box(MaterialSlot.Armor, 0.12f * g, 0.046f, 0.17f, 0.014f)
            .Moved(Rot(-14f, 18f, -22f) * At(0.11f * g, 1.92f, 0.20f * g)), Id, view);

        Matrix4x4 eyeFrame = At(0f, 1.845f, 0.30f * g) * view;
        u.With(Faces.LeviathanEldritchEyes(eyeFrame.Translation,
            Vector3.TransformNormal(Vector3.UnitZ, view)) with { Seat = Seat.On("crown") });

        AttachBeardTentacles(u, view, elite, king);
        AddCrownHorns(u, view, g, elite, king);
    }

    private static void AttachBeardTentacles(UnitBuild u, Matrix4x4 view, bool elite, bool king)
    {
        float ts = king ? 1.20f : elite ? 1.10f : 1f;
        (Vector3 Root, Vector3 C1, Vector3 C2, Vector3 Tip, float R, MaterialSlot Slot)[] beard =
        [
            (new(0.036f, 1.75f, 0.25f), new(0.06f, 1.61f, 0.36f), new(0.02f, 1.48f, 0.32f),
                new(0.09f, 1.41f, 0.42f), 0.056f, MaterialSlot.Hide),
            (new(0.095f, 1.76f, 0.22f), new(0.18f, 1.63f, 0.33f), new(0.13f, 1.50f, 0.29f),
                new(0.24f, 1.44f, 0.38f), 0.052f, MaterialSlot.Armor),
            (new(0.155f, 1.78f, 0.18f), new(0.29f, 1.68f, 0.27f), new(0.25f, 1.55f, 0.22f),
                new(0.37f, 1.50f, 0.29f), 0.046f, MaterialSlot.Hide),
        ];
        foreach (var b in beard)
        {
            Vector3[] path = new Curve(b.Root,
                b.C1 with { X = b.C1.X * ts }, b.C2 with { X = b.C2.X * ts },
                b.Tip with { X = b.Tip.X * ts, Y = b.Tip.Y - (king ? 0.04f : 0f) }).Path(6);
            Symmetry.Pair(u, "crown", [
                Tube(b.Slot, path, [b.R, b.R * 0.88f, b.R * 0.74f, b.R * 0.58f, b.R * 0.42f, 0.016f], 7),
                Ball(MaterialSlot.Trim, b.R * 0.42f, 6).Moved(At(path[^1])),
            ], Id, view);
        }
    }

    private static void AddCrownHorns(UnitBuild u, Matrix4x4 view, float g, bool elite, bool king)
    {
        float h = king ? 1.32f : elite ? 1.16f : 1f;
        Vector3 root = new(0.14f * g, 2.08f, 0.05f);
        Vector3[] horn = new Curve(root, root + new Vector3(0.18f * h, 0.16f * h, 0.04f),
            root + new Vector3(0.30f * h, 0.34f * h, -0.02f), root + new Vector3(0.22f * h, 0.50f * h, -0.06f)).Path(6);
        Symmetry.Pair(u, "crown", Tube(MaterialSlot.Bone, horn,
            [0.056f, 0.046f * h, 0.036f, 0.026f, 0.016f, 0.008f], 7), Id, view);

        if (elite)
        {
            Vector3 r2 = new(0.20f * g, 1.98f, 0.02f);
            Vector3[] outerHorn = new Curve(r2, r2 + new Vector3(0.22f * h, 0.06f, 0.02f),
                r2 + new Vector3(0.38f * h, 0.18f * h, -0.04f), r2 + new Vector3(0.42f * h, 0.32f * h, -0.08f)).Path(5);
            Symmetry.Pair(u, "crown", Tube(MaterialSlot.Bone, outerHorn,
                [0.040f, 0.032f, 0.024f, 0.015f, 0.007f], 6), Id, view);
        }
        if (king)
        {
            u.Rigid("crown", Spike(MaterialSlot.Bone, 0.048f, 0.38f, 6), At(0f, 2.24f, 0.04f) * view);
            u.Rigid("crown", Ball(MaterialSlot.Lava, 0.072f, 10), At(0f, 2.18f, 0.15f) * view);
        }
    }

    /// <summary>Concave scalloped webbed dragon-bat wings fanning wide behind the elder-horror shoulders.</summary>
    private static void AttachAbyssalWings(UnitBuild u, Matrix4x4 view, bool elite, bool king)
    {
        float span = king ? 1.32f : elite ? 1.08f : 0.84f;
        float lift = king ? 1.02f : elite ? 0.82f : 0.64f;
        Vector3 sh = new(0.22f, 1.54f, -0.14f);
        Vector3 apex = sh + new Vector3(span * 0.72f, lift, -0.10f);
        Vector3 outer = sh + new Vector3(span, lift * 0.28f, -0.06f);
        Vector3 lower = sh + new Vector3(span * 0.78f, -0.14f, -0.08f);
        Vector2 sh2 = V(sh.X, sh.Y);
        Vector2 arc1 = Vector2.Lerp(sh2,
            V(float.Lerp(apex.X, outer.X, 0.5f), float.Lerp(apex.Y, outer.Y, 0.5f)), 0.84f);
        Vector2 arc2 = Vector2.Lerp(sh2,
            V(float.Lerp(outer.X, lower.X, 0.5f), float.Lerp(outer.Y, lower.Y, 0.5f)), 0.84f);
        Vector2 arc3 = V(float.Lerp(lower.X, sh.X + 0.06f, 0.50f), sh.Y - 0.20f);

        Vector3[] spar = new Curve(sh, sh + new Vector3(span * 0.28f, lift * 0.64f, -0.06f),
            apex - new Vector3(0.10f, -0.08f, 0f), apex).Path(6);
        Shape membrane = Slab(MaterialSlot.Cloth, 0.036f, 0.008f,
            V(sh.X, sh.Y), V(spar[2].X, spar[2].Y), V(spar[4].X, spar[4].Y),
            V(apex.X, apex.Y), arc1, V(outer.X, outer.Y),
            arc2, V(lower.X, lower.Y), arc3, V(sh.X + 0.04f, sh.Y - 0.36f))
            .Moved(At(0f, 0f, -0.12f));
        Shape wingRib = Tube(MaterialSlot.Armor, spar, [0.058f, 0.048f, 0.038f, 0.030f, 0.022f, 0.012f], 7);
        Shape tipSpur = Spike(MaterialSlot.Bone, 0.028f, 0.22f * (king ? 1.25f : 1f), 5)
            .Moved(Rot(0f, 0f, -34f) * At(apex));

        Symmetry.Pair(u, "shaft", [membrane, wingRib, tipSpur], Id, view);
        AttachWingVeins(u, view, sh, apex, outer, lower, elite, king);
    }

    private static void AttachWingVeins(
        UnitBuild u,
        Matrix4x4 view,
        Vector3 sh,
        Vector3 apex,
        Vector3 outer,
        Vector3 lower,
        bool elite,
        bool king)
    {
        Vector3 fwd = new(0f, 0f, 0.028f);
        if (elite)
        {
            Vector3[] midRib = new Curve(Vector3.Lerp(sh, apex, 0.36f) + fwd,
                Vector3.Lerp(sh, outer, 0.55f) + fwd, outer + fwd, outer + new Vector3(0.04f, -0.04f, 0.028f)).Path(5);
            Symmetry.Pair(u, "shaft", [
                Tube(MaterialSlot.Lava, midRib, [0.024f, 0.020f, 0.017f, 0.014f, 0.008f], 6),
                Spike(MaterialSlot.Bone, 0.024f, 0.17f, 5).Moved(Rot(0f, 0f, -74f) * At(outer)),
            ], Id, view);
        }
        if (king)
        {
            Vector3[] lowRib = new Curve(sh + new Vector3(0.05f, -0.18f, 0.028f),
                Vector3.Lerp(sh, lower, 0.5f) + fwd, lower + fwd, lower + new Vector3(0.04f, -0.06f, 0.028f)).Path(5);
            Symmetry.Pair(u, "shaft", [
                Tube(MaterialSlot.Lava, lowRib, [0.022f, 0.019f, 0.016f, 0.012f, 0.008f], 6),
                Spike(MaterialSlot.Bone, 0.024f, 0.17f, 5).Moved(Rot(0f, 0f, -112f) * At(lower)),
            ], Id, view);
        }
    }
}
