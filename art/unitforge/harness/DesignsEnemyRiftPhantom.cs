using System.Numerics;
using AstralBreach.Art.Units.Profile;
using PixelForge.Palette;
using PixelForge.Sdf;
using PixelForge.Shading;
using static Kit;

/// <summary>
/// Rift Phantom (<c>enemy_rift_phantom</c>): a hovering legless Reaper void-shroud wraith assassin on <c>Ual</c>.
/// Wrapped in a sleek tapered deep-plum spectral shroud hovering cleanly above the ground with a deep cowl and
/// burning magenta-crimson rift eyes, wielding twin glowing rift-bleed curved energy blades in a wide predatory
/// guard. Elite adds void-steel chest plating, flared spectral wing-pauldrons, wider shroud skirts, and longer
/// blades; Champion unleashes a towering horned crown, sweeping spectral cloak, and blazing rift fins.
/// </summary>
public static partial class Designs
{
    /// <summary>Builds the hovering Reaper enemy Rift Phantom across its tier progression.</summary>
    private static UnitBuild EnemyRiftPhantom(Tier tier)
    {
        bool elite = tier >= Tier.Elite, champion = tier == Tier.Champion;
        float girth = elite ? 1.10f : 1f;
        var u = new UnitBuild(Ual, UnitFaction.Void)
            .Standing("Idle_Loop", 0.3f)
            .Body(["head", "thigh.L", "thigh.R", "shin.L", "shin.R", "foot.L", "foot.R", "toe.L", "toe.R"],
                ("M_Main", MaterialSlot.Cloth), ("M_Joints", MaterialSlot.Abyss))
            .Paint(MaterialSlot.Armor, "forearm.L", "forearm.R")
            .Paint(MaterialSlot.Hide, [.. Hands.Of("hand.L"), .. Hands.Of("hand.R")])
            .Bones(0.92f * girth, 1f, "spine.001", "spine.002", "spine.003")
            .Bones(0.90f * girth, 1.06f, "upper_arm.L", "upper_arm.R", "forearm.L", "forearm.R")
            .Bones(1.06f, 1.06f, [.. Hands.Of("hand.L"), .. Hands.Of("hand.R")])
            .Tilt("spine.001", 8f).Tilt("spine.002", 8f).Tilt("spine.003", 6f)
            .Style(MaterialSlot.Cloth, TwoTone.Of("#2c183c", 0.10f, 0.05f))
            .Style(MaterialSlot.Hide, SurfaceStyle.Matte(Rgb.FromHex("#1a1026")))
            .Style(MaterialSlot.Armor, TwoTone.Of("#4c3266", 0.09f, 0.05f))
            .Style(MaterialSlot.Plate, TwoTone.Of("#a894c8", 0.08f, 0.04f))
            .Style(MaterialSlot.Trim, TwoTone.Of("#c26ad8", 0.08f, 0.05f))
            .Style(MaterialSlot.Abyss, SurfaceStyle.Matte(Rgb.FromHex("#0a0612")))
            .Glow(Rgb.FromHex("#ff3a8a"))
            .Style(MaterialSlot.Energy, MutedStyles.Capped("#ff3a8a"))
            .Backdropped(Rgb.FromHex("#1c0a24"))
            .Lifted(0.22f)
            .Scaled(1.04f * tier.Size());

        TokenStance.Square(u, knees: 14f, headOn: true);
        ChestSquare.Level(u);
        PoseRiftPhantom(u);
        AttachPhantomCowlAndCore(u, elite, champion);
        AttachPhantomShroud(u, elite, champion);
        AttachPhantomBlades(u, elite, champion);
        return u;
    }

    /// <summary>Poses both arms wide and forward in a fierce dual-blade stalker guard.</summary>
    private static void PoseRiftPhantom(UnitBuild u)
    {
        Posing.Mirror(u, ".R", "spine.003", "shoulder");
        Vector3 chest = (Limbs.Head(u, "upper_arm.L") + Limbs.Head(u, "upper_arm.R")) * 0.5f;
        foreach (float side in new[] { 1f, -1f })
        {
            string arm = side > 0f ? ".L" : ".R";
            Vector3 shoulder = Limbs.Head(u, "upper_arm" + arm);
            float rise = ScreenPlane.Lift(u, shoulder - chest) - (side > 0f ? 0.26f : 0.34f);
            Vector3 fist = shoulder + ScreenPlane.Mirrored(u, side, 0.36f, rise)
                + (ScreenPlane.Toward(u) * 0.22f);
            Limbs.Reach(u, arm, fist, ScreenPlane.Mirrored(u, side, 0.58f, -0.34f));
        }
    }

    /// <summary>Mounts the deep shadowed cowl, burning rift eyes, void cuirass, and champion crown.</summary>
    private static void AttachPhantomCowlAndCore(UnitBuild u, bool elite, bool champion)
    {
        float eyeY = 1.675f;
        u.With(
            new DeepCowl
            {
                Cloth = MaterialSlot.Cloth, Rim = MaterialSlot.Trim, Shadow = MaterialSlot.Abyss,
                Band = elite ? MaterialSlot.Plate : null, Plating = champion ? MaterialSlot.Armor : null,
                Tail = champion ? 1.55f : elite ? 1.35f : 1.15f, MantleSweep = 300f,
                MantleWidth = elite ? 1.08f : 0.96f, ShoulderMantle = elite ? MaterialSlot.Armor : null,
            },
            Faces.EnemyRiftPhantom(new Vector3(0f, eyeY, DeepCowl.EyeDepth(0f, eyeY))),
            new Breastplate
            {
                Plate = MaterialSlot.Armor, Trim = MaterialSlot.Trim,
                Keel = elite ? MaterialSlot.Energy : MaterialSlot.Trim,
                Plackart = elite ? MaterialSlot.Cloth : null, PlackartTrim = false,
            });
        if (champion)
        {
            u.With(new VoidHornCrown
            {
                Anchor = new Vector3(0f, 1.75f, 0f), Behind = 0.025f, Size = 1.24f,
                Horn = MaterialSlot.Plate, Trim = MaterialSlot.Energy,
            });
        }
    }

    /// <summary>Builds the sleek hovering spectral shroud skirt, flanking cloak wings, and shoulder blades.</summary>
    private static void AttachPhantomShroud(UnitBuild u, bool elite, bool champion)
    {
        float hem = champion ? 0.20f : elite ? 0.28f : 0.36f;
        float rimR = champion ? 0.42f : elite ? 0.35f : 0.28f;
        float flare = champion ? 1.66f : elite ? 1.40f : 1.15f;
        var plan = new Vector2(1f, 0.78f);
        u.Soft(Shell(MaterialSlot.Cloth,
            [V(0.165f, 1.06f), V(0.19f, 0.84f), V(rimR * 0.78f, 0.58f), V(rimR, hem)],
            0.014f, 360f, plan, 90f, 20), At(0f, 0f, -0.01f), "spine.002", "spine.001", "hips");
        u.Soft(Shell(MaterialSlot.Trim, [V(rimR, hem - 0.01f), V(rimR - 0.008f, hem + 0.032f)],
            0.016f, 360f, plan, 90f, 20), At(0f, 0f, -0.01f), "spine.001", "hips");
        u.Rigid("hips", Shell(MaterialSlot.Trim,
            [V(0.194f, 0.986f), V(0.202f, 0.998f), V(0.202f, 1.044f), V(0.194f, 1.056f)],
            0.024f, 360f, new(1.02f, 0.92f), 90f, 22), Id);
        u.Rigid("hips", Cyl(MaterialSlot.Energy, 0.036f, 0.018f, 10).Moved(Rot(90f)), At(0f, 1.021f, 0.188f));
        if (elite)
        {
            u.With(new Cape
            {
                Cloth = MaterialSlot.Cloth, Trim = MaterialSlot.Trim, Collar = false,
                Hem = hem, Torn = false, Flare = flare, Sweep = champion ? 210f : 170f,
                Panels = 1, HemHeight = 0.036f,
            });
        }
        AttachPhantomWings(u, elite, champion);
    }

    /// <summary>Adds swept jagged shoulder-blade pauldrons and glowing back rift fins on higher tiers.</summary>
    private static void AttachPhantomWings(UnitBuild u, bool elite, bool champion)
    {
        Matrix4x4 sh = Symmetry.ChestFrame(u, 1.48f, -0.04f);
        float span = elite ? 0.46f : 0.34f, drop = elite ? -0.14f : -0.10f;
        Vector2[] wing = [V(0f, -0.08f), V(span, 0.18f), V(span * 0.88f, drop), V(0.08f, -0.16f)];
        Symmetry.Pair(u, "spine.003", Slab(MaterialSlot.Armor, 0.036f, 0.008f, wing),
            At(0.14f, 0.02f, 0f), sh);
        if (elite)
        {
            Vector2[] fin = [V(0.04f, -0.02f), V(span + 0.10f, 0.28f), V(span * 0.72f, 0.04f), V(0.06f, -0.08f)];
            Symmetry.Pair(u, "spine.003", Slab(MaterialSlot.Energy, 0.024f, 0.006f, fin),
                At(0.14f, 0.05f, -0.03f), sh);
        }
        if (champion)
        {
            Vector2[] plume = [V(0f, 0f), V(0.56f, 0.56f), V(0.44f, 0.14f), V(0.10f, -0.06f)];
            Symmetry.Pair(u, "spine.003", Slab(MaterialSlot.Cloth, 0.044f, 0.01f, plume),
                At(0.12f, 0.08f, -0.10f), sh);
        }
    }

    /// <summary>Equips twin glowing rift-bleed energy blades angled cleanly outward in both hands.</summary>
    private static void AttachPhantomBlades(UnitBuild u, bool elite, bool champion)
    {
        float len = champion ? 0.68f : elite ? 0.56f : 0.45f;
        float width = champion ? 0.115f : elite ? 0.100f : 0.085f;
        u.With(
            new VoidBlade
            {
                Hand = "hand.R", Point = new Vector3(-0.62f, -0.58f, 0.28f),
                Face = new Vector3(0.18f, 0.25f, 1f), CurveSide = -1f,
                Length = len, Width = width, Blade = MaterialSlot.Armor,
                Edge = MaterialSlot.Energy, Guard = MaterialSlot.Trim, Haft = MaterialSlot.Hide,
            },
            new VoidBlade
            {
                Hand = "hand.L", Point = new Vector3(0.60f, 0.62f, 0.28f),
                Face = new Vector3(-0.18f, 0.25f, 1f), CurveSide = 1f,
                Length = len, Width = width, Blade = MaterialSlot.Armor,
                Edge = MaterialSlot.Energy, Guard = MaterialSlot.Trim, Haft = MaterialSlot.Hide,
            });
    }
}
