using System.Numerics;
using AstralBreach.Art.Units.Profile;
using PixelForge.Palette;
using PixelForge.Sdf;
using PixelForge.Shading;
using static Kit;
using static MutedStyles;

/// <summary>
/// VEX-9, Rift Phantom (<c>vex9_rift_phantom</c>): a spectral, levitating Cyber-Rift Wraith drifting in a tattered
/// obsidian-violet shroud-tail above a glowing magenta rift-vortex ring, shrouded in a deep shadowed phantom cowl
/// with eerie neon-magenta eyes, a faceted glowing diamond void-core embedded in its slim chest harness, and slender
/// gauntleted arms gripping wicked curved plasma rift-blades. Standard hovers as a hooded rift specter with twin
/// curved rift-daggers and a glowing diamond core; Elite widens into jagged upturned void-mantle shoulders, a horned
/// phantom crown, floating glowing orbital rift-shards, and longer blazing rift-blades; Champion ascends as a
/// towering Sovereign Rift Wraith framed by twin floating plasma void-crescent arcs and an inner rift-halo behind
/// the cowl, a billowing multi-layered tattered wraith shroud, and colossal blazing twin rift-scythes.
/// </summary>
public static partial class Designs
{
    private static UnitBuild Vex9RiftPhantom(Tier tier)
    {
        bool elite = tier >= Tier.Elite, king = tier == Tier.Champion;
        var u = Vex9Palette(new UnitBuild(Ual, UnitFaction.Void)
            .Standing("Idle_Loop", 0.3f)
            .Body(["head", "thigh.L", "thigh.R", "shin.L", "shin.R", "foot.L", "foot.R", "toe.L", "toe.R"],
                ("M_Main", MaterialSlot.Cloth), ("M_Joints", MaterialSlot.Abyss))
            .Paint(MaterialSlot.Abyss, "neck")
            .Paint(MaterialSlot.Armor, "upper_arm.L", "upper_arm.R", "forearm.L", "forearm.R")
            .Paint(MaterialSlot.Plate, [.. Hands.Of("hand.L"), .. Hands.Of("hand.R")])
            .Bone("head", 1.10f, 1.10f)
            .Bones(king ? 0.98f : elite ? 0.94f : 0.90f, 1.08f, "spine.001")
            .Bones(king ? 1.06f : elite ? 1.02f : 0.96f, 1.08f, "spine.002", "spine.003")
            .Bones(king ? 1.04f : elite ? 1.00f : 0.94f, 1.04f, "shoulder.L", "shoulder.R")
            .Bones(0.96f, 1.06f, "upper_arm.L", "upper_arm.R", "forearm.L", "forearm.R")
            .Bones(1.22f, 1.22f, [.. Hands.Of("hand.L"), .. Hands.Of("hand.R")])
            .Scaled(1.13f * tier.Size()));
        ChestSquare.Level(u);
        TokenStance.Square(u, headOn: true);
        u.Lifted(u.Lift + 0.28f);
        Vex9Pose(u);
        Vex9CowlAndCrown(u, elite, king);
        Vex9ChestAndMantle(u, elite, king);
        Vex9RobeTailAndVortex(u, elite, king);
        Vex9OrbitalRig(u, elite, king);
        Vex9RiftBlades(u, tier);
        return u;
    }

    private static UnitBuild Vex9Palette(UnitBuild u) => u
        .Style(MaterialSlot.Armor, Dulled("#442e66", 0.12f))
        .Style(MaterialSlot.Plate, Dulled("#b6a4d6", 0.14f))
        .Style(MaterialSlot.Trim, Dulled("#e24486", 0.12f))
        .Style(MaterialSlot.Cloth, SurfaceStyle.Matte(Rgb.FromHex("#180e28")))
        .Style(MaterialSlot.Hide, SurfaceStyle.Matte(Rgb.FromHex("#2c1848")))
        .Style(MaterialSlot.Gunmetal, Dulled("#2a223b", 0.10f))
        .Style(MaterialSlot.Abyss, SurfaceStyle.Matte(Rgb.FromHex("#07040e")))
        .Style(MaterialSlot.Energy, Capped("#ff2e88"))
        .Glow(Rgb.FromHex("#ff2e88"))
        .Backdropped(Rgb.FromHex("#160a22"));

    private static void Vex9Pose(UnitBuild u)
    {
        Posing.Mirror(u, ".R", "spine.003", "shoulder");
        Vector3 chest = (Limbs.Head(u, "upper_arm.L") + Limbs.Head(u, "upper_arm.R")) * 0.5f;
        foreach (float side in new[] { 1f, -1f })
        {
            string arm = side > 0f ? ".L" : ".R";
            Vector3 sh = Limbs.Head(u, "upper_arm" + arm);
            float rise = ScreenPlane.Lift(u, sh - chest) - 0.24f;
            Vector3 fist = sh + ScreenPlane.Mirrored(u, side, 0.35f, rise) + (ScreenPlane.Toward(u) * 0.24f);
            Limbs.Reach(u, arm, fist, ScreenPlane.Mirrored(u, side, 0.40f, -0.68f));
        }
    }

    private static void Vex9CowlAndCrown(UnitBuild u, bool elite, bool king)
    {
        u.With(
            new DeepCowl
            {
                Cloth = MaterialSlot.Cloth, Shadow = MaterialSlot.Abyss, Rim = MaterialSlot.Armor,
                Band = king ? MaterialSlot.Energy : MaterialSlot.Trim,
                Plating = elite ? MaterialSlot.Armor : null,
                Tail = king ? 1.35f : elite ? 1.08f : 0.86f,
                MantleSweep = 220f, MantleDepth = 0.78f, MantleWidth = 0.90f,
                ShoulderMantle = MaterialSlot.Hide,
            },
            Faces.BoneVisor(new Vector3(0f, 1.685f, DeepCowl.EyeDepth(0f, 1.685f)), "#ff2e88", "#ffeaf5"));

        Matrix4x4 head = ViewerFrame.On(u, "head", new Vector3(0f, 1.77f, 0f));
        float crestH = king ? 0.17f : elite ? 0.12f : 0.08f;
        Vector2[] crest = [V(-0.032f, 0.02f), V(0.032f, 0.02f), V(0.014f, 0.02f + (crestH * 0.65f)),
            V(0f, 0.02f + crestH), V(-0.014f, 0.02f + (crestH * 0.65f))];
        u.Rigid("head", Slab(king ? MaterialSlot.Energy : MaterialSlot.Trim, 0.028f, 0.005f, crest),
            At(0f, 0f, 0.045f) * head);

        if (!elite) return;
        float s = king ? 1.30f : 1.02f;
        Vector3[] horn =
        [
            new(0.072f, 0.01f, 0.01f), new(0.145f * s, 0.07f * s, 0f),
            new(0.205f * s, 0.195f * s, -0.015f), new(0.165f * s, 0.305f * s, -0.02f),
        ];
        Symmetry.Pair(u, "head", Tube(MaterialSlot.Plate, horn, [0.022f, 0.018f, 0.013f, 0.006f], 7), Id, head);
        if (!king) return;
        Vector3[] innerHorn = [new(0.056f, 0.04f, 0.015f), new(0.105f, 0.145f, 0.005f), new(0.082f, 0.255f, 0f)];
        Symmetry.Pair(u, "head", Tube(MaterialSlot.Energy, innerHorn, [0.015f, 0.013f, 0.006f], 6), Id, head);
    }

    private static void Vex9ChestAndMantle(UnitBuild u, bool elite, bool king)
    {
        Matrix4x4 core = Symmetry.ChestFrame(u, 1.32f, 0.180f, "spine.002");
        float cw = king ? 0.096f : elite ? 0.084f : 0.070f;
        float ch = king ? 0.155f : elite ? 0.135f : 0.115f;
        u.Rigid("spine.002", Slab(MaterialSlot.Plate, 0.032f, 0.006f,
            [V(0f, ch), V(cw, 0.01f), V(0f, -ch), V(-cw, 0.01f)]), core);
        u.Rigid("spine.002", Slab(MaterialSlot.Abyss, 0.038f, 0.004f,
            [V(0f, ch * 0.78f), V(cw * 0.72f, 0.01f), V(0f, -ch * 0.78f), V(-cw * 0.72f, 0.01f)]), core);
        u.Rigid("spine.002", Slab(MaterialSlot.Energy, 0.044f, 0.004f,
            [V(0f, ch * 0.64f), V(cw * 0.44f, 0.01f), V(0f, -ch * 0.64f), V(-cw * 0.44f, 0.01f)]), core);

        u.With(
            new Gauntlets { Plate = MaterialSlot.Armor, Trim = MaterialSlot.Trim,
                Size = king ? 1.08f : elite ? 1.02f : 0.94f, Banded = elite, ClosedCuff = true },
            new Cape { Cloth = MaterialSlot.Cloth, Trim = MaterialSlot.Trim, Collar = false, Torn = true,
                Hem = king ? 0.12f : elite ? 0.22f : 0.34f, Flare = king ? 1.96f : elite ? 1.54f : 1.20f,
                Sweep = king ? 204f : elite ? 170f : 142f, BackOffset = 0.04f });

        if (!elite) return;
        u.With(
            new HighCollar { Plate = MaterialSlot.Armor, Trim = king ? MaterialSlot.Energy : MaterialSlot.Trim,
                Height = king ? 1.66f : 1.58f, Flare = king ? 1.34f : 1.22f,
                Width = king ? 1.14f : 1.04f, Sweep = 162f },
            new PlatePauldrons { Plate = MaterialSlot.Armor, Trim = MaterialSlot.Trim,
                Lames = king ? 2 : 1, Size = king ? 1.02f : 0.92f, Tip = 26f,
                Offset = new Vector3(0.018f, 0.012f, 0f) });
    }

    private static void Vex9RobeTailAndVortex(UnitBuild u, bool elite, bool king)
    {
        float tipY = king ? 0.14f : elite ? 0.20f : 0.28f;
        Vector2[] tail = [V(0.015f, tipY), V(0.075f, tipY + 0.18f), V(0.140f, 0.66f),
            V(0.155f, 0.96f), V(0.150f, 1.24f)];
        u.Soft(Shell(MaterialSlot.Cloth, tail, 0.016f, 360f, new(0.96f, 0.78f), 90f, 18),
            At(0f, 0f, -0.01f), "spine.002", "spine.001", "hips");
        for (int k = 0; k < 6; k++)
        {
            float a = (25f + (k * 60f)) * MathF.PI / 180f;
            float drop = (k % 2 == 0 ? 0.42f : 0.28f) * (king ? 1.26f : elite ? 1.10f : 0.92f);
            Shape strip = Slab(k % 2 == 0 ? MaterialSlot.Hide : MaterialSlot.Cloth, 0.018f, 0.004f,
                V(-0.056f, 0.03f), V(0.056f, 0.03f), V(0.022f, -drop * 0.74f), V(0f, -drop), V(-0.024f, -drop * 0.68f));
            u.Rigid("hips", strip.Moved(Rot(0f, (MathF.PI / 2f) - a) * Rot(14f)),
                At(0.158f * MathF.Cos(a), 0.92f, 0.125f * MathF.Sin(a)));
        }
        u.Rigid("hips", Shell(MaterialSlot.Trim, [V(0.162f, 0.97f), V(0.172f, 1.03f)], 0.020f, 360f,
            new(0.98f, 0.84f), 90f, 20), Id);
        u.Rigid("hips", Slab(MaterialSlot.Energy, 0.030f, 0.004f,
            [V(0f, 0.052f), V(0.040f, 0f), V(0f, -0.052f), V(-0.040f, 0f)]), At(0f, 1.00f, 0.162f));

        Matrix4x4 frame = LimbFrame.Square(u, "hips", new Vector3(0f, 0.02f, 0f), ScreenPlane.Toward(u), Vector3.UnitY);
        Matrix4x4 disc = Rot(-62f, 0f, 0f) * frame;
        float r = king ? 0.30f : elite ? 0.25f : 0.20f;
        u.Rigid("hips", Torus.Of(MaterialSlot.Energy, r, 0.024f, 26, 8).Moved(Rot(90f)), disc);
        if (king)
        {
            u.Rigid("hips", Torus.Of(MaterialSlot.Energy, r * 0.62f, 0.016f, 22, 6).Moved(Rot(90f)),
                At(0f, 0f, 0.01f) * disc);
        }
    }

    private static void Vex9OrbitalRig(UnitBuild u, bool elite, bool king)
    {
        if (!elite) return;
        Matrix4x4 back = ViewerFrame.On(u, "head", new Vector3(0f, 1.72f, 0f), 0.20f);
        if (!king)
        {
            // Slim glowing orbital rift-shards linked by a fine luminous energy arc behind the cowl.
            Vector3[] arcE = new Vector3[9];
            float[] radE = new float[9];
            for (int i = 0; i < 9; i++)
            {
                float t = i / 8f;
                float a = float.Lerp(-28f, 52f, t) * MathF.PI / 180f;
                arcE[i] = new Vector3(0.36f * MathF.Cos(a), 0.36f * MathF.Sin(a), 0f);
                radE[i] = 0.010f + (0.010f * MathF.Sin(t * MathF.PI));
            }
            Symmetry.Pair(u, "head", Tube(MaterialSlot.Energy, arcE, radE, 6), Id, back);
            Shape shard = Slab(MaterialSlot.Energy, 0.026f, 0.005f,
                V(0f, 0.095f), V(0.036f, 0f), V(0f, -0.065f), V(-0.036f, 0f));
            Symmetry.Pair(u, "head", shard.Moved(Rot(0f, 0f, -24f)), At(0.28f, 0.22f, 0.01f), back);
            Symmetry.Pair(u, "head", shard.Moved(Rot(0f, 0f, -52f)), At(0.36f, 0.00f, 0.01f), back);
            return;
        }
        // Sovereign twin vertical void-crescent arcs + glowing inner rift halo (ZERO wings!).
        u.Rigid("head", Torus.Of(MaterialSlot.Energy, 0.28f, 0.024f, 26, 8).Moved(Rot(90f)), back);
        Vector3[] arc = new Vector3[11];
        float[] rad = new float[11];
        for (int i = 0; i < 11; i++)
        {
            float t = i / 10f;
            float a = float.Lerp(-42f, 68f, t) * MathF.PI / 180f;
            arc[i] = new Vector3(0.45f * MathF.Cos(a), 0.45f * MathF.Sin(a), 0f);
            rad[i] = 0.012f + (0.028f * MathF.Sin(t * MathF.PI));
        }
        Symmetry.Pair(u, "head", Tube(MaterialSlot.Energy, arc, rad, 7), Id, back);
        Shape crownShard = Slab(MaterialSlot.Energy, 0.030f, 0.006f,
            V(0f, 0.12f), V(0.044f, 0f), V(0f, -0.08f), V(-0.044f, 0f));
        u.Rigid("head", crownShard, At(0f, 0.46f, 0f) * back);
    }

    private static void Vex9RiftBlades(UnitBuild u, Tier tier)
    {
        float len = tier == Tier.Champion ? 0.86f : tier == Tier.Elite ? 0.68f : 0.48f;
        float w = tier == Tier.Champion ? 0.125f : tier == Tier.Elite ? 0.105f : 0.084f;
        foreach (float side in new[] { 1f, -1f })
        {
            string hand = side > 0f ? "hand.L" : "hand.R";
            Vector3 point = Vector3.Normalize(
                ScreenPlane.Mirrored(u, side, 0.44f, -0.88f) + (ScreenPlane.Toward(u) * 0.18f));
            Matrix4x4 fist = StanceSpace.TurnedToward(u, hand, Hands.Grip(u, hand, point), ScreenPlane.Toward(u));
            u.Rigid(hand, Tube(MaterialSlot.Gunmetal, [new(0f, -0.11f, 0f), new(0f, 0.11f, 0f)], 0.018f, 7), fist);
            u.Rigid(hand, Spike(MaterialSlot.Trim, 0.026f, 0.075f, 6).Moved(Rot(180f)), At(0f, -0.11f, 0f) * fist);
            u.Rigid(hand, Box(MaterialSlot.Plate, w * 1.32f, 0.032f, 0.040f, 0.006f), At(0f, 0.112f, 0f) * fist);
            Vex9BladeProfile(u, hand, fist, side, len, w, tier);
        }
    }

    private static void Vex9BladeProfile(
        UnitBuild u, string hand, Matrix4x4 fist, float side, float len, float w, Tier tier)
    {
        float s = side;
        Vector2[] spine = [V(s * (-w * 0.24f), 0.12f), V(s * (w * 0.40f), 0.12f),
            V(s * (w * 0.90f), 0.12f + (len * 0.34f)), V(s * (w * 1.08f), 0.12f + (len * 0.68f)),
            V(s * (w * 0.22f), 0.12f + len), V(s * (w * 0.30f), 0.12f + (len * 0.64f)),
            V(s * (-w * 0.06f), 0.12f + (len * 0.32f))];
        Vector2[] plasma = [V(s * (w * 0.48f), 0.12f + (len * 0.12f)), V(s * (w * 1.16f), 0.12f + (len * 0.38f)),
            V(s * (w * 1.34f), 0.12f + (len * 0.72f)), V(s * (w * 0.24f), 0.12f + (len * 1.06f)),
            V(s * (w * 0.80f), 0.12f + (len * 0.66f)), V(s * (w * 0.64f), 0.12f + (len * 0.34f))];
        if (s < 0f) { Array.Reverse(spine); Array.Reverse(plasma); }
        u.Rigid(hand, Slab(MaterialSlot.Plate, 0.022f, 0.006f, spine), fist);
        u.Rigid(hand, Slab(MaterialSlot.Energy, 0.028f, 0.004f, plasma), fist);
        if (tier >= Tier.Elite)
        {
            u.Rigid(hand, Torus.Of(MaterialSlot.Trim, 0.064f, 0.015f, 16, 6).Moved(Rot(90f)),
                At(s * w * 0.40f, 0.05f, 0f) * fist);
        }
        if (tier != Tier.Champion) return;
        Vector2[] backFang = [V(s * (-w * 0.14f), 0.12f + (len * 0.24f)),
            V(s * (-w * 0.88f), 0.12f + (len * 0.50f)), V(s * (-w * 0.10f), 0.12f + (len * 0.56f))];
        if (s < 0f) Array.Reverse(backFang);
        u.Rigid(hand, Slab(MaterialSlot.Energy, 0.026f, 0.004f, backFang), fist);
    }
}
