using System.Numerics;
using AstralBreach.Art.Units.Profile;
using PixelForge.Palette;
using PixelForge.Sdf;
using PixelForge.Shading;
using static Kit;
using static MutedStyles;

/// <summary>
/// Rift Phantom (<c>enemy_rift_phantom</c>): a sinister hovering Void/Rift Spectre in a deep hooded obsidian cowl
/// with burning magenta eyes, an external pale rib-plate torso over a glowing rift-tear core, tattered hovering
/// shadow-shroud tails over a glowing vortex base ring, and twin curved rift blades gripped cleanly in contrasting
/// gauntleted hands. Standard levitates in a sleek hooded shadow cowl and tattered cloak with twin rift daggers;
/// Elite adds graceful curved spectral horns, a single razor-thin glowing magenta eclipse ring framing the cowl, and
/// longer blazing rift blades; Champion rises into the Abyssal Rift Sovereign with taller curved horns, a sweeping
/// magenta-trimmed tattered cloak, twin blazing rift-scimitars, and a pure double-concentric magenta portal ring.
/// </summary>
public static partial class Designs
{
    private static UnitBuild EnemyRiftPhantom(Tier tier)
    {
        bool elite = tier >= Tier.Elite, king = tier == Tier.Champion;
        var u = EnemyRiftPalette(new UnitBuild(Ual, UnitFaction.Void)
            .Standing("Idle_Loop", 0.3f)
            .Body(["head", "thigh.L", "thigh.R", "shin.L", "shin.R", "foot.L", "foot.R", "toe.L", "toe.R"],
                ("M_Main", MaterialSlot.Cloth), ("M_Joints", MaterialSlot.Abyss))
            .Paint(MaterialSlot.Abyss, "neck")
            .Paint(MaterialSlot.Armor, "upper_arm.L", "upper_arm.R", "forearm.L", "forearm.R")
            .Paint(MaterialSlot.Plate, [.. Hands.Of("hand.L"), .. Hands.Of("hand.R")])
            .Bones(king ? 1.10f : elite ? 1.06f : 1.00f, 1.05f, "spine.001")
            .Bones(king ? 1.16f : elite ? 1.10f : 1.04f, 1.07f, "spine.002", "spine.003")
            .Bones(1.02f, 1.04f, "shoulder.L", "shoulder.R")
            .Bones(1.06f, 1.05f, "upper_arm.L", "upper_arm.R", "forearm.L", "forearm.R")
            .Bones(1.22f, 1.22f, [.. Hands.Of("hand.L"), .. Hands.Of("hand.R")])
            .Scaled(1.10f * tier.Size()));
        ChestSquare.Level(u);
        TokenStance.Square(u, headOn: true);
        u.Lifted(u.Lift + 0.24f);
        EnemyRiftPose(u);
        EnemyRiftCowlAndPortal(u, elite, king);
        EnemyRiftRibs(u);
        EnemyRiftShoulders(u, elite, king);
        EnemyRiftShroud(u, elite, king);
        EnemyRiftBlades(u, tier);
        return u;
    }

    private static UnitBuild EnemyRiftPalette(UnitBuild u) => u
        .Style(MaterialSlot.Cloth, SurfaceStyle.Matte(Rgb.FromHex("#221232")))
        .Style(MaterialSlot.Hide, SurfaceStyle.Matte(Rgb.FromHex("#381c52")))
        .Style(MaterialSlot.Armor, Dulled("#50346e", 0.12f))
        .Style(MaterialSlot.Plate, Dulled("#c0acd8", 0.14f))
        .Style(MaterialSlot.Trim, Dulled("#d45ce0", 0.12f))
        .Style(MaterialSlot.Gunmetal, Dulled("#2a2038", 0.10f))
        .Style(MaterialSlot.Abyss, SurfaceStyle.Matte(Rgb.FromHex("#090510")))
        .Style(MaterialSlot.Energy, Capped("#ff2a94"))
        .Glow(Rgb.FromHex("#ff2a94"))
        .Backdropped(Rgb.FromHex("#180822"));

    private static void EnemyRiftPose(UnitBuild u)
    {
        Posing.Mirror(u, ".R", "spine.003", "shoulder");
        Vector3 chest = (Limbs.Head(u, "upper_arm.L") + Limbs.Head(u, "upper_arm.R")) * 0.5f;
        foreach (float side in new[] { 1f, -1f })
        {
            string arm = side > 0f ? ".L" : ".R";
            Vector3 sh = Limbs.Head(u, "upper_arm" + arm);
            float rise = ScreenPlane.Lift(u, sh - chest) - 0.28f;
            Vector3 fist = sh + ScreenPlane.Mirrored(u, side, 0.34f, rise) + (ScreenPlane.Toward(u) * 0.24f);
            Limbs.Reach(u, arm, fist, ScreenPlane.Mirrored(u, side, 0.42f, -0.66f));
        }
    }

    private static void EnemyRiftCowlAndPortal(UnitBuild u, bool elite, bool king)
    {
        u.With(
            new DeepCowl
            {
                Cloth = MaterialSlot.Cloth, Shadow = MaterialSlot.Abyss, Rim = MaterialSlot.Armor,
                Band = elite ? MaterialSlot.Plate : MaterialSlot.Trim,
                Plating = elite ? MaterialSlot.Armor : null,
                Tail = king ? 1.08f : elite ? 0.92f : 0.76f,
                MantleSweep = 160f, MantleDepth = 0.66f, MantleWidth = 0.84f,
                ShoulderMantle = MaterialSlot.Cloth,
            },
            Faces.Executioner("#ff2a94", "#ffecf6"));

        Matrix4x4 head = ViewerFrame.On(u, "head", new Vector3(0f, 1.78f, 0f));
        if (elite)
        {
            float s = king ? 1.32f : 1.00f;
            Vector3[] browHorn = [new(0.078f, 0.00f, 0.01f), new(0.152f * s, 0.070f * s, 0f),
                new(0.124f * s, 0.195f * s, -0.01f)];
            Symmetry.Pair(u, "head", Tube(MaterialSlot.Plate, browHorn, [0.022f, 0.016f, 0.007f], 7), Id, head);
        }

        if (king) EnemyRiftPortalHalo(u);
        else if (elite) EnemyRiftCrescentArc(u);
    }

    private static void EnemyRiftCrescentArc(UnitBuild u)
    {
        Matrix4x4 back = ViewerFrame.On(u, "head", new Vector3(0f, 1.76f, 0f), 0.22f);
        u.Rigid("head", Torus.Of(MaterialSlot.Energy, 0.36f, 0.017f, 32, 8).Moved(Rot(90f)), back);
    }

    private static void EnemyRiftPortalHalo(UnitBuild u)
    {
        Matrix4x4 halo = ViewerFrame.On(u, "head", new Vector3(0f, 1.82f, 0f), 0.24f);
        u.Rigid("head", Torus.Of(MaterialSlot.Energy, 0.44f, 0.020f, 34, 8).Moved(Rot(90f)), halo);
        u.Rigid("head", Torus.Of(MaterialSlot.Trim, 0.34f, 0.014f, 30, 7).Moved(Rot(90f)),
            At(0f, 0f, 0.010f) * halo);
    }

    private static void EnemyRiftRibs(UnitBuild u)
    {
        Matrix4x4 chest = Symmetry.ChestFrame(u, 1.30f, 0.175f, "spine.002");
        u.Rigid("spine.002", Box(MaterialSlot.Abyss, 0.25f, 0.30f, 0.075f, 0.02f), chest);
        u.Rigid("spine.002", Slab(MaterialSlot.Energy, 0.056f, 0.005f,
            [V(0f, 0.130f), V(0.050f, 0.02f), V(0f, -0.140f), V(-0.050f, 0.02f)]), At(0f, 0f, 0.026f) * chest);
        foreach (float dy in new[] { 0.090f, 0f, -0.090f })
        {
            Vector3[] rib = [new(0.042f, dy + 0.01f, 0.046f), new(0.125f, dy + 0.022f, 0.032f),
                new(0.195f, dy - 0.012f, -0.024f)];
            Symmetry.Pair(u, "spine.002", Tube(MaterialSlot.Plate, rib, [0.017f, 0.020f, 0.013f], 7), Id, chest);
        }
    }

    private static void EnemyRiftShoulders(UnitBuild u, bool elite, bool king)
    {
        u.With(new DomePauldrons
        {
            Seat = Seat.On("shoulder.L").Then(At(0.01f, 0.01f, 0.01f)),
            Plate = MaterialSlot.Armor,
            Size = king ? 0.94f : elite ? 0.86f : 0.78f,
        });
    }

    private static void EnemyRiftShroud(UnitBuild u, bool elite, bool king)
    {
        float tipY = king ? 0.14f : elite ? 0.19f : 0.26f;
        Vector2[] tail = [V(0.02f, tipY), V(0.085f, tipY + 0.18f), V(0.155f, 0.68f), V(0.168f, 0.96f), V(0.155f, 1.14f)];
        u.Soft(Shell(MaterialSlot.Cloth, tail, 0.016f, 360f, new(1f, 0.80f), 90f, 18),
            At(0f, 0f, -0.01f), "spine.002", "spine.001", "hips");
        for (int k = 0; k < 7; k++)
        {
            float a = (20f + (k * 51.4f)) * MathF.PI / 180f;
            float drop = (k % 2 == 0 ? 0.42f : 0.28f) * (king ? 1.22f : elite ? 1.10f : 0.96f);
            Shape tatter = Slab(k % 2 == 0 ? MaterialSlot.Hide : MaterialSlot.Cloth, 0.020f, 0.004f,
                V(-0.064f, 0.04f), V(0.064f, 0.04f), V(0.026f, -drop * 0.72f), V(0f, -drop), V(-0.030f, -drop * 0.66f));
            u.Rigid("hips", tatter.Moved(Rot(0f, (MathF.PI / 2f) - a) * Rot(16f)),
                At(0.175f * MathF.Cos(a), 0.92f, 0.140f * MathF.Sin(a)));
        }
        u.Rigid("hips", Shell(MaterialSlot.Armor, [V(0.176f, 0.97f), V(0.186f, 1.03f)], 0.022f, 360f,
            new(1.02f, 0.88f), 90f, 20), Id);
        u.Rigid("hips", Slab(MaterialSlot.Energy, 0.034f, 0.005f,
            [V(0f, 0.055f), V(0.045f, 0f), V(0f, -0.055f), V(-0.045f, 0f)]), At(0f, 1.00f, 0.178f));
        u.With(
            new Gauntlets { Plate = MaterialSlot.Armor, Trim = MaterialSlot.Plate, Size = elite ? 1.08f : 1.00f, ClosedCuff = true },
            new Cape { Cloth = MaterialSlot.Cloth, Trim = king ? MaterialSlot.Energy : MaterialSlot.Trim, Collar = false, Torn = true,
                Hem = king ? 0.12f : elite ? 0.20f : 0.30f, Flare = king ? 2.04f : elite ? 1.58f : 1.24f,
                Sweep = king ? 206f : elite ? 174f : 148f, BackOffset = 0.04f });
        EnemyRiftVortexRing(u, elite, king);
    }

    private static void EnemyRiftVortexRing(UnitBuild u, bool elite, bool king)
    {
        Matrix4x4 frame = LimbFrame.Square(u, "hips", new Vector3(0f, 0.04f, 0f), ScreenPlane.Toward(u), Vector3.UnitY);
        Matrix4x4 disc = Rot(-62f, 0f, 0f) * frame;
        float r = king ? 0.31f : elite ? 0.25f : 0.20f;
        u.Rigid("hips", Torus.Of(MaterialSlot.Energy, r, 0.024f, 26, 8).Moved(Rot(90f)), disc);
        if (king)
        {
            u.Rigid("hips", Torus.Of(MaterialSlot.Energy, r * 0.64f, 0.016f, 22, 6).Moved(Rot(90f)),
                At(0f, 0f, 0.01f) * disc);
        }
    }

    private static void EnemyRiftBlades(UnitBuild u, Tier tier)
    {
        float len = tier == Tier.Champion ? 0.74f : tier == Tier.Elite ? 0.58f : 0.44f;
        float w = tier == Tier.Champion ? 0.108f : tier == Tier.Elite ? 0.092f : 0.080f;
        foreach (float side in new[] { 1f, -1f })
        {
            string hand = side > 0f ? "hand.L" : "hand.R";
            Vector3 point = Vector3.Normalize(
                ScreenPlane.Mirrored(u, side, 0.42f, -0.88f) + (ScreenPlane.Toward(u) * 0.20f));
            u.With(new VoidBlade
            {
                Hand = hand,
                Point = point,
                Face = ScreenPlane.Toward(u),
                CurveSide = side,
                Length = len,
                Width = w,
                Thickness = 0.020f,
                Blade = MaterialSlot.Plate,
                Edge = tier >= Tier.Elite ? MaterialSlot.Energy : MaterialSlot.Trim,
                Guard = tier == Tier.Champion ? MaterialSlot.Energy : MaterialSlot.Trim,
                Haft = MaterialSlot.Gunmetal,
            });
        }
    }
}
