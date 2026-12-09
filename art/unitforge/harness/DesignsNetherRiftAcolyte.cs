using System.Numerics;
using AstralBreach.Art.Units.Profile;
using PixelForge.Palette;
using PixelForge.Sdf;
using PixelForge.Shading;
using static Kit;

/// <summary>
/// Void Herald (<c>nether_rift_acolyte</c>): a levitating Act 5 Void Dimension Lovecraftian cultist/prophet on
/// <c>Ual</c>. Draped in layered tattered pitch-obsidian and deep-indigo robes with a hooded angular pale cosmic-bone
/// eldritch mask, fierce magenta V-slit eyes, and writhing facial tentacles beneath the chin, wielding a tall twisted
/// void-staff firmly gripped in its pale-gloved left hand and topped by a swirling miniature magenta-cyan dimensional
/// rift orb. Elite adds jagged obsidian-violet prophet pauldrons, glowing tentacle tips, a summoning void-sigil above
/// the right palm, and a ringed dimensional rift staff; Champion ascends into full sovereign prophet regalia with a
/// wide tattered void-cloak, an eldritch bone-and-magenta sovereign halo behind the hood, horned mask crown, and a
/// colossal tri-pronged dimensional rift-vortex staff.
/// </summary>
public static partial class Designs
{
    private static UnitBuild NetherRiftAcolyte(Tier tier)
    {
        bool elite = tier >= Tier.Elite, champion = tier == Tier.Champion;
        var magRamp = new RampStyle(3, 0.22f, 0.04f, 6f, 1.25f);
        var cyanRamp = new RampStyle(3, 0.22f, 0.04f, 6f, 1.25f);
        var u = new UnitBuild(Ual, UnitFaction.Void)
            .Standing("Spell_Simple_Idle_Loop", 0.3f)
            .Body(["head"], ("M_Main", MaterialSlot.Cloth), ("M_Joints", MaterialSlot.Hide))
            .Paint(MaterialSlot.Armor, "forearm.L", "forearm.R")
            .Paint(MaterialSlot.Bone, [.. Hands.Of("hand.L"), .. Hands.Of("hand.R")])
            .Bones(0.92f, 1.06f, "spine.001", "spine.002", "spine.003")
            .Bones(1.06f, 1.06f, "upper_arm.L", "upper_arm.R", "forearm.L", "forearm.R")
            .Bones(1.22f, 1.22f, "hand.L", "hand.R")
            .Bones(1.48f, 1.22f, [.. Hands.Digits("hand.L"), .. Hands.Digits("hand.R")])
            .Style(MaterialSlot.Cloth, TwoTone.Of("#161124", 0.10f, 0.04f))
            .Style(MaterialSlot.Gunmetal, TwoTone.Of("#201836", 0.10f, 0.04f))
            .Style(MaterialSlot.Hide, TwoTone.Of("#2e1e48", 0.10f, 0.05f))
            .Style(MaterialSlot.Armor, TwoTone.Of("#4a2c70", 0.11f, 0.05f))
            .Style(MaterialSlot.Plate, TwoTone.Of("#7a58a8", 0.10f, 0.05f))
            .Style(MaterialSlot.Bone, TwoTone.Of("#dcd4e8", 0.10f, 0.04f))
            .Style(MaterialSlot.Trim, TwoTone.Of("#b45cff", 0.12f, 0.05f))
            .Style(MaterialSlot.Abyss, SurfaceStyle.Matte(Rgb.FromHex("#07040d")))
            .Style(MaterialSlot.Energy, new SurfaceStyle(
                PaletteRamp.Create(Rgb.FromHex("#ff2e93"), magRamp), 0f, 1f, true))
            .Style(MaterialSlot.Crystal, new SurfaceStyle(
                PaletteRamp.Create(Rgb.FromHex("#4ef2ff"), cyanRamp), 0f, 1f, true))
            .Glow(Rgb.FromHex("#ff2e93"))
            .Backdropped(Rgb.FromHex("#12081c"))
            .Scaled(1.05f * tier.Size());

        TokenStance.Square(u, knees: 12f, headOn: true);
        u.Lifted(u.Lift + 0.14f);
        PoseNetherAcolyteArms(u);
        AttachNetherAcolyteGarbAndMask(u, elite, champion);
        AttachNetherAcolyteStaff(u, elite, champion);
        return u;
    }

    private static void PoseNetherAcolyteArms(UnitBuild u)
    {
        Posing.Mirror(u, ".R", "spine.003", "shoulder");
        Reach.Aim(u, "upper_arm.L", "shoulder.L", new Vector3(0.76f, -0.56f, 0.14f));
        Reach.Aim(u, "forearm.L", "upper_arm.L", new Vector3(0.62f, 0.12f, 0.72f));
        Reach.Aim(u, "upper_arm.R", "shoulder.R", new Vector3(-0.74f, -0.54f, 0.16f));
        Reach.Aim(u, "forearm.R", "upper_arm.R", new Vector3(-0.72f, 0.28f, 0.62f));
        Hands.Curl(u, "hand.R", 42f);
    }

    private static void AttachNetherAcolyteGarbAndMask(UnitBuild u, bool elite, bool champion)
    {
        u.With(
            new Robe
            {
                Top = 1.44f, Cloth = MaterialSlot.Cloth, Trim = MaterialSlot.Trim,
                Sash = MaterialSlot.Armor, Buckle = MaterialSlot.Energy, Sleeves = Sides.None,
            },
            new Gauntlets
            {
                Sides = Sides.Both, Plate = MaterialSlot.Plate, Trim = MaterialSlot.Bone,
                Size = elite ? 1.12f : 1.04f, ClosedCuff = true,
            },
            new Cape
            {
                Cloth = MaterialSlot.Hide, Trim = champion ? MaterialSlot.Energy : MaterialSlot.Trim,
                Collar = false, Torn = true, Hem = champion ? 0.18f : 0.44f, Flare = champion ? 1.88f : 1.44f,
            });

        // Sculpted deep hood + angular V-jawed pale cosmic-bone eldritch mask + fierce magenta V-slit eyes.
        Matrix4x4 head = ViewerFrame.On(u, "head", new Vector3(0f, 1.69f, 0.01f));
        Vector2[] hoodProf = [V(0.145f, -0.13f), V(0.144f, 0f), V(0.136f, 0.10f), V(0.095f, 0.18f), V(0.005f, 0.21f)];
        u.Rigid("head", Shell(MaterialSlot.Cloth, hoodProf, 0.024f, 250f, new(1.02f, 1.12f), 270f, 18), head);
        u.Rigid("head", Dome(MaterialSlot.Cloth, 0.138f, 0.088f, 360f, new(1.02f, 1.12f), 90f, 18),
            At(0f, 0.10f, 0f) * head);
        u.Rigid("head", Slab(MaterialSlot.Bone, 0.082f, 0.014f,
            V(0f, -0.135f), V(0.088f, -0.055f), V(0.112f, 0.055f), V(0f, 0.135f),
            V(-0.112f, 0.055f), V(-0.088f, -0.055f)), At(0f, 0.008f, 0.068f) * head);
        u.Rigid("head", Box(MaterialSlot.Abyss, 0.155f, 0.082f, 0.064f, 0.008f), At(0f, 0.024f, 0.102f) * head);

        Vector3 eyeAt = Vector3.Transform(new Vector3(0f, 0.024f, 0.138f), head);
        Vector3 eyeNorm = Vector3.Normalize(Vector3.TransformNormal(Vector3.UnitZ, head));
        u.With(Faces.NetherSlitEyes(eyeAt, eyeNorm) with { Seat = Seat.On("head") });

        AttachAcolyteFacialTentaclesAndRegalia(u, head, elite, champion);
    }

    private static void AttachAcolyteFacialTentaclesAndRegalia(
        UnitBuild u, Matrix4x4 head, bool elite, bool champion)
    {
        float tLen = champion ? 1.40f : elite ? 1.20f : 1f;
        Vector3[] innerT = new Curve(
            new(0.026f, -0.07f, 0.085f), new(0.044f, -0.15f * tLen, 0.115f),
            new(0.072f, -0.23f * tLen, 0.125f), new(0.046f, -0.31f * tLen, 0.105f)).Path(6);
        Vector3[] outerT = new Curve(
            new(0.066f, -0.05f, 0.065f), new(0.125f, -0.14f * tLen, 0.095f),
            new(0.165f, -0.22f * tLen, 0.085f), new(0.130f, -0.29f * tLen, 0.065f)).Path(6);
        Symmetry.Pair(u, "head", [
            Tube(MaterialSlot.Armor, innerT, [0.026f, 0.023f, 0.020f, 0.017f, 0.014f, 0.011f], 6),
            Tube(MaterialSlot.Plate, outerT, [0.028f, 0.025f, 0.021f, 0.018f, 0.015f, 0.011f], 6),
        ], Id, head);
        if (elite)
        {
            Symmetry.Pair(u, "head", Ball(MaterialSlot.Energy, 0.022f, 7).Moved(At(outerT[^1])), Id, head);
        }

        if (elite) AttachAcolyteEliteAndChampionRegalia(u, head, champion);
    }

    private static void AttachAcolyteEliteAndChampionRegalia(UnitBuild u, Matrix4x4 head, bool champion)
    {
        Matrix4x4 sh = Symmetry.ChestFrame(u, 1.48f, -0.02f);
        float w = champion ? 1.34f : 1.08f;
        Symmetry.Pair(u, "spine.003", [
            Slab(MaterialSlot.Armor, 0.052f, 0.010f,
                V(0.14f, -0.08f), V(0.38f * w, 0.02f), V(0.46f * w, 0.24f * w), V(0.24f * w, 0.16f), V(0.14f, 0.06f)),
            Slab(MaterialSlot.Trim, 0.056f, 0.006f,
                V(0.28f * w, 0.02f), V(0.38f * w, 0.02f), V(0.46f * w, 0.24f * w), V(0.36f * w, 0.20f * w)),
        ], Id, sh);

        Vector3 palm = Vector3.Lerp(u.Rig.Head[u.Rig["hand.R"]], u.Rig.Head[u.Rig["f_middle.01.R"]], 0.65f);
        float rad = champion ? 0.095f : 0.074f;
        Matrix4x4 orb = At(-0.02f, rad + 0.10f, 0.02f) * LimbFrame.Square(u, "hand.R", palm,
            ScreenPlane.Toward(u), Vector3.UnitY);
        u.Rigid("hand.R", Ball(MaterialSlot.Energy, rad, 10), orb);
        u.Rigid("hand.R", Torus.Of(MaterialSlot.Crystal, rad * 1.42f, 0.018f, 18, 6).Moved(Rot(72f, 20f, 0f)), orb);

        if (!champion) return;
        Matrix4x4 halo = At(0f, 0.15f, -0.08f) * head;
        u.Rigid("head", Torus.Of(MaterialSlot.Gunmetal, 0.34f, 0.032f, 28, 7).Moved(Rot(90f)), halo);
        u.Rigid("head", Torus.Of(MaterialSlot.Energy, 0.28f, 0.022f, 26, 7).Moved(Rot(90f)), At(0f, 0f, 0.02f) * halo);
        u.Rigid("head", Spike(MaterialSlot.Bone, 0.036f, 0.24f, 5), At(0f, 0.34f, 0f) * halo);
        Symmetry.Pair(u, "head", [
            Spike(MaterialSlot.Bone, 0.032f, 0.22f, 5).Moved(Rot(0f, 0f, -46f) * At(0.26f, 0.24f, 0f)),
            Spike(MaterialSlot.Crystal, 0.028f, 0.18f, 5).Moved(Rot(0f, 0f, -84f) * At(0.34f, 0.04f, 0f)),
            Spike(MaterialSlot.Bone, 0.026f, 0.18f, 5).Moved(Rot(0f, 0f, -24f) * At(0.095f, 0.15f, 0.04f)),
        ], Id, head);
    }

    private static void AttachNetherAcolyteStaff(UnitBuild u, bool elite, bool champion)
    {
        Vector3 aim = Vector3.Normalize(new Vector3(0.14f, 1f, 0.08f));
        Matrix4x4 fist = Hands.Grip(u, "hand.L", aim);
        float below = champion ? 0.96f : elite ? 0.92f : 0.88f;
        float top = champion ? 0.82f : elite ? 0.74f : 0.66f;

        Vector3[] shaft =
        [
            new(0f, -below, 0f), new(-0.02f, -0.44f, 0f), new(0f, -0.075f, 0f), new(0f, -0.055f, 0f),
            new(0f, 0.055f, 0f), new(0f, 0.075f, 0f), new(0.03f, top * 0.55f, 0f), new(0f, top, 0f),
        ];
        float[] radii = [0.024f, 0.026f, 0.024f, 0.015f, 0.015f, 0.026f, 0.030f, 0.034f];
        u.Rigid("hand.L", Tube(MaterialSlot.Gunmetal, shaft, radii, 8), fist);
        u.Rigid("hand.L", Cyl(MaterialSlot.Bone, 0.036f, 0.055f, 8), At(0f, 0.11f, 0f) * fist);
        u.Rigid("hand.L", Cyl(MaterialSlot.Bone, 0.034f, 0.050f, 8), At(0f, -0.11f, 0f) * fist);
        u.Rigid("hand.L", Spike(MaterialSlot.Bone, 0.026f, 0.12f, 5).Moved(Rot(180f)), At(0f, -below, 0f) * fist);

        Matrix4x4 head = LimbFrame.Square(u, "hand.L", Vector3.Transform(new Vector3(0f, top, 0f), fist),
            ScreenPlane.Toward(u), aim);
        AttachVoidRiftStaffHead(u, head, elite, champion);
    }

    private static void AttachVoidRiftStaffHead(UnitBuild u, Matrix4x4 head, bool elite, bool champion)
    {
        float s = champion ? 1.28f : elite ? 1.14f : 1f;
        Vector3[] prong = new Curve(
            new(0.02f, 0f, 0f), new(0.16f * s, 0.08f * s, 0f),
            new(0.18f * s, 0.24f * s, 0f), new(0.08f * s, 0.36f * s, 0f)).Path(6);
        Symmetry.Pair(u, "hand.L",
            Tube(MaterialSlot.Bone, prong, [0.032f, 0.028f, 0.024f, 0.020f, 0.016f, 0.012f], 7), Id, head);
        u.Rigid("hand.L", Ball(MaterialSlot.Energy, 0.092f * s, 12), At(0f, 0.19f * s, 0f) * head);
        u.Rigid("hand.L", Torus.Of(MaterialSlot.Crystal, 0.135f * s, 0.022f, 20, 7).Moved(Rot(68f, 24f, 0f)),
            At(0f, 0.19f * s, 0f) * head);
        if (elite)
        {
            u.Rigid("hand.L", Torus.Of(MaterialSlot.Energy, 0.175f * s, 0.018f, 22, 6).Moved(Rot(-62f, -22f, 0f)),
                At(0f, 0.19f * s, 0f) * head);
            Symmetry.Pair(u, "hand.L", Spike(MaterialSlot.Armor, 0.026f, 0.18f * s, 5)
                .Moved(Rot(0f, 0f, -52f) * At(0.16f * s, 0.16f * s, 0f)), Id, head);
        }
        if (!champion) return;
        u.Rigid("hand.L", Spike(MaterialSlot.Bone, 0.034f, 0.28f, 5), At(0f, 0.34f * s, 0f) * head);
        u.Rigid("hand.L", Flame(MaterialSlot.Crystal, new Vector3(0f, 0.30f * s, 0f),
            new Vector3(0.08f, 1f, 0f), Vector3.UnitZ, 0.28f, 0.068f), head);
    }
}
