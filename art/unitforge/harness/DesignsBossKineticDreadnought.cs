using System.Numerics;
using AstralBreach.Art.Units.Profile;
using PixelForge.Palette;
using PixelForge.Sdf;
using PixelForge.Shading;
using static Kit;

/// <summary>
/// Kinetic Dreadnought (<c>boss_kinetic_dreadnought</c>): a colossal crimson-and-steel heavy bipedal siege dreadnought
/// on <c>Ual</c>. Built with a broad armoured siege-cowl helm (no tiny bucket) housing a blazing fiery-orange visor
/// bar, twin shoulder rail-and-rocket batteries, a recessed glowing fiery-orange thruster reactor chest, heavy
/// armoured legs with knee ram-shields and heel stabilizers, and massive hydraulic piston-ram siege fists held wide
/// of the hull. Elite adds outer steel shoulder shields, reinforced upper rocket racks, a steel plackart, thigh
/// armour plates, forearm arc coils, and heavier piston-ram fists; Champion crowns the dreadnought with a swept
/// crimson-and-orange siege crest, elevated twin dorsal artillery rails, flared waist thruster wings, and magnum
/// siege ram-fists.
/// </summary>
public static partial class Designs
{
    private static UnitBuild BossKineticDreadnought(Tier tier)
    {
        bool elite = tier >= Tier.Elite, champion = tier == Tier.Champion;
        float girth = champion ? 1.14f : elite ? 1.08f : 1f;
        var u = StyleDreadnought(new UnitBuild(Ual, UnitFaction.Kinetic))
            .Standing("Sword_Idle", 0.3f)
            .Body(["head", "spine.002", "spine.003"],
                ("M_Main", MaterialSlot.Cloth), ("M_Joints", MaterialSlot.Gunmetal))
            .Paint(MaterialSlot.Gunmetal, [.. Hands.Of("hand.L"), .. Hands.Of("hand.R")])
            .Bones(1.52f * girth, 1.02f, "spine.001", "spine.002", "spine.003")
            .Bones(1.32f * girth, 1.04f, "upper_arm.L", "upper_arm.R", "forearm.L", "forearm.R")
            .Bones(1.42f * girth, 0.96f, "thigh.L", "thigh.R", "shin.L", "shin.R")
            .Bones(1.26f, 1.26f, [.. Hands.Of("hand.L"), .. Hands.Of("hand.R")])
            .Bone("neck", 1.2f, 0.35f)
            .Scaled(1.58f * tier.Size());

        AlignChest(u);
        TokenStance.Square(u, knees: 28f, headOn: true);
        DreadnoughtStance(u);
        AttachDreadnoughtHullAndReactor(u, elite, champion);
        AttachDreadnoughtHelm(u, elite, champion);
        AttachDreadnoughtBatteries(u, elite, champion);
        AttachDreadnoughtArms(u, elite, champion);
        AttachDreadnoughtLegs(u, elite);
        return u;
    }

    private static UnitBuild StyleDreadnought(UnitBuild u) => u
        .Style(MaterialSlot.Armor, SurfaceStyle.Satin(Rgb.FromHex("#a8423e")))
        .Style(MaterialSlot.Plate, SurfaceStyle.Satin(Rgb.FromHex("#c8ccd4")))
        .Style(MaterialSlot.Trim, SurfaceStyle.Satin(Rgb.FromHex("#ee9a3a")))
        .Style(MaterialSlot.Cloth, SurfaceStyle.Matte(Rgb.FromHex("#2c2e38")))
        .Style(MaterialSlot.Gunmetal, SurfaceStyle.Satin(Rgb.FromHex("#444854")))
        .Style(MaterialSlot.Abyss, SurfaceStyle.Matte(Rgb.FromHex("#0a0810")))
        .Style(MaterialSlot.Lava, Ember("#ff8a2a"))
        .Style(MaterialSlot.Energy, Ember("#ff6a3a"))
        .Glow(Rgb.FromHex("#ff6a3a"))
        .Backdropped(Rgb.FromHex("#281210"));

    private static void DreadnoughtStance(UnitBuild u)
    {
        Vector3 chest = (Limbs.Head(u, "upper_arm.L") + Limbs.Head(u, "upper_arm.R")) * 0.5f;
        foreach (float side in new[] { 1f, -1f })
        {
            string arm = side > 0f ? ".L" : ".R";
            Vector3 shoulder = Limbs.Head(u, "upper_arm" + arm);
            float lift = ScreenPlane.Lift(u, shoulder - chest);
            Vector3 fist = shoulder + ScreenPlane.Mirrored(u, side, 0.42f, -0.74f + lift)
                + (ScreenPlane.Toward(u) * 0.26f);
            Limbs.Reach(u, arm, fist, ScreenPlane.Mirrored(u, side, 0.62f, -0.14f));
            Hands.Curl(u, "hand" + arm, 80f);
        }
    }

    private static void AttachDreadnoughtHullAndReactor(UnitBuild u, bool elite, bool champion)
    {
        Matrix4x4 hull = ViewerFrame.On(u, "spine.002", new Vector3(0f, 1.30f, 0f));
        u.Rigid("spine.002", Box(MaterialSlot.Armor, 0.62f, 0.48f, 0.44f, 0.05f), hull);
        u.Rigid("spine.002", Box(MaterialSlot.Gunmetal, 0.38f, 0.16f, 0.32f, 0.024f), At(0f, -0.24f, 0f) * hull);
        u.Rigid("spine.002", Box(MaterialSlot.Trim, 0.64f, 0.05f, 0.45f, 0.01f), At(0f, -0.16f, 0f) * hull);

        Symmetry.Pair(u, "spine.002", Box(MaterialSlot.Plate, 0.14f, 0.36f, 0.40f, 0.028f),
            Rot(0f, 0f, -10f) * At(0.28f, 0.02f, 0.02f), hull);

        if (elite)
        {
            u.Rigid("spine.002", Box(MaterialSlot.Plate, 0.42f, 0.20f, 0.38f, 0.024f), At(0f, -0.15f, 0.08f) * hull);
            Symmetry.Pair(u, "spine.002", Box(MaterialSlot.Armor, 0.16f, 0.38f, 0.42f, 0.03f),
                Rot(0f, 0f, -12f) * At(0.36f, 0.04f, 0f), hull);
        }

        AttachThrusterReactorChest(u, hull, elite, champion);
        if (!champion) return;

        Vector2[] fin = [V(0.16f, -0.18f), V(0.64f, -0.06f), V(0.76f, 0.24f), V(0.36f, 0.30f), V(0.18f, 0.10f)];
        Symmetry.Pair(u, "spine.002", Slab(MaterialSlot.Armor, 0.055f, 0.012f, fin),
            At(0.18f, -0.04f, -0.22f), hull);
        Symmetry.Pair(u, "spine.002", Slab(MaterialSlot.Trim, 0.044f, 0.008f,
            [V(0.30f, -0.06f), V(0.64f, -0.02f), V(0.70f, 0.12f), V(0.36f, 0.08f)]),
            At(0.18f, -0.04f, -0.20f), hull);
    }

    private static void AttachThrusterReactorChest(UnitBuild u, Matrix4x4 hull, bool elite, bool champion)
    {
        float r = champion ? 0.19f : elite ? 0.17f : 0.15f;
        Matrix4x4 core = At(0f, 0.03f, 0.225f) * hull;
        u.Rigid("spine.002", Slab(MaterialSlot.Gunmetal, 0.08f, 0.016f, Polygons.Regular(8, r * 1.26f)), core);
        u.Rigid("spine.002", Slab(MaterialSlot.Abyss, 0.06f, 0.01f, Polygons.Regular(8, r * 0.96f)),
            At(0f, 0f, 0.022f) * core);
        u.Rigid("spine.002", Torus.Of(MaterialSlot.Trim, r * 1.06f, 0.026f, 16, 8).Moved(Rot(90f)),
            At(0f, 0f, 0.032f) * core);
        u.Rigid("spine.002", Torus.Of(MaterialSlot.Energy, r * 0.72f, 0.024f, 16, 8).Moved(Rot(90f)),
            At(0f, 0f, 0.036f) * core);
        u.Rigid("spine.002", Ball(MaterialSlot.Lava, r * 0.42f, 10), At(0f, 0f, 0.042f) * core);
        Symmetry.Pair(u, "spine.002", Box(MaterialSlot.Plate, 0.06f, 0.16f, 0.06f, 0.01f),
            Rot(0f, 0f, -22f) * At(r * 1.18f, 0f, 0.02f), core);
    }

    private static void AttachDreadnoughtHelm(UnitBuild u, bool elite, bool champion)
    {
        Matrix4x4 head = ViewerFrame.On(u, "head", new Vector3(0f, 1.66f, 0.04f));
        u.Rigid("head", Box(MaterialSlot.Gunmetal, 0.34f, 0.18f, 0.30f, 0.03f), At(0f, -0.02f, 0f) * head);
        u.Rigid("head", Box(MaterialSlot.Armor, 0.32f, 0.24f, 0.32f, 0.036f), At(0f, 0.04f, 0.02f) * head);
        u.Rigid("head", Box(MaterialSlot.Plate, 0.26f, 0.09f, 0.33f, 0.02f), At(0f, 0.145f, 0.035f) * head);
        u.Rigid("head", Box(MaterialSlot.Abyss, 0.25f, 0.072f, 0.10f, 0.008f), At(0f, 0.025f, 0.155f) * head);
        Vector3 visorAt = Vector3.Transform(new Vector3(0f, 0.025f, 0.208f), head);
        Vector3 visorNorm = Vector3.Normalize(Vector3.TransformNormal(Vector3.UnitZ, head));
        u.With(Faces.KineticDreadnoughtVisor(visorAt, visorNorm) with { Seat = Seat.On("head") });

        if (elite)
        {
            Symmetry.Pair(u, "head", Box(MaterialSlot.Plate, 0.08f, 0.20f, 0.26f, 0.014f),
                Rot(0f, 0f, -10f) * At(0.18f, 0.04f, 0.01f), head);
        }
        if (!champion) return;

        Vector2[] crest = [V(-0.14f, 0f), V(-0.20f, 0.18f), V(0f, 0.32f), V(0.20f, 0.18f), V(0.14f, 0f)];
        u.Rigid("head", Slab(MaterialSlot.Armor, 0.12f, 0.018f, crest), At(0f, 0.17f, -0.01f) * head);
        u.Rigid("head", Slab(MaterialSlot.Trim, 0.13f, 0.010f,
            [V(-0.10f, 0.08f), V(0f, 0.30f), V(0.10f, 0.08f), V(0f, 0.14f)]), At(0f, 0.19f, 0.01f) * head);
    }

    private static void AttachDreadnoughtBatteries(UnitBuild u, bool elite, bool champion)
    {
        Matrix4x4 sh = Symmetry.ChestFrame(u, 1.58f, -0.02f);
        float s = champion ? 1.24f : elite ? 1.12f : 1f;
        Symmetry.Pair(u, "spine.003", Box(MaterialSlot.Armor, 0.26f * s, 0.22f * s, 0.30f * s, 0.032f),
            Rot(0f, 0f, -16f) * At(0.38f, 0f, 0f), sh);
        Symmetry.Pair(u, "spine.003", Box(MaterialSlot.Trim, 0.27f * s, 0.045f, 0.31f * s, 0.01f),
            Rot(0f, 0f, -16f) * At(0.38f, -0.05f, 0f), sh);

        Matrix4x4 pod = Rot(-16f, 0f, -10f) * At(0.42f * (elite ? 1.04f : 1f), 0.18f, -0.04f);
        Symmetry.Pair(u, "spine.003", Box(MaterialSlot.Gunmetal, 0.22f * s, 0.18f * s, 0.34f * s, 0.022f), pod, sh);
        Symmetry.Pair(u, "spine.003", Box(MaterialSlot.Armor, 0.24f * s, 0.09f * s, 0.26f * s, 0.016f),
            At(0f, 0.08f * s, -0.02f) * pod, sh);

        foreach (float dx in new[] { -0.052f, 0.052f })
        {
            Symmetry.Pair(u, "spine.003", Cyl(MaterialSlot.Plate, 0.040f * s, 0.40f * s, 10).Moved(Rot(90f)),
                At(dx * s, 0f, 0.14f * s) * pod, sh);
            Symmetry.Pair(u, "spine.003", Cyl(MaterialSlot.Energy, 0.030f * s, 0.026f, 8).Moved(Rot(90f)),
                At(dx * s, 0f, 0.34f * s) * pod, sh);
        }

        if (elite)
        {
            Symmetry.Pair(u, "spine.003", Slab(MaterialSlot.Plate, 0.22f, 0.018f,
                V(-0.06f, 0f), V(0.10f, 0f), V(0.14f, 0.26f), V(0.02f, 0.28f)),
                Rot(0f, 0f, -22f) * At(0.50f, 0.04f, 0.02f), sh);
        }
        if (!champion) return;

        Symmetry.Pair(u, "spine.003", Cyl(MaterialSlot.Plate, 0.044f, 0.48f, 10).Moved(Rot(90f)),
            At(0f, 0.16f, 0.16f) * pod, sh);
        Symmetry.Pair(u, "spine.003", Spike(MaterialSlot.Energy, 0.055f, 0.22f, 8).Moved(Rot(-90f)),
            At(0f, 0.02f, -0.26f) * pod, sh);
    }

    private static void AttachDreadnoughtArms(UnitBuild u, bool elite, bool champion)
    {
        float fistSize = champion ? 1.56f : elite ? 1.40f : 1.24f;
        foreach (string side in new[] { ".L", ".R" })
        {
            u.With(new PistonFist
            {
                Side = side,
                Size = fistSize,
                Fist = MaterialSlot.Plate,
                Piston = MaterialSlot.Gunmetal,
                Casing = MaterialSlot.Armor,
                Trim = MaterialSlot.Trim,
                Coils = null,
                HeavyGauntlet = champion,
            });
            AttachSiegeRamCap(u, side, fistSize, elite);
        }
    }

    private static void AttachSiegeRamCap(UnitBuild u, string side, float size, bool elite)
    {
        string hand = $"hand{side}";
        Vector3 palm = Vector3.Lerp(u.Rig.Head[u.Rig[hand]], u.Rig.Tail[u.Rig[hand]], 0.65f);
        Vector3 along = Vector3.Normalize(u.Rig.Tail[u.Rig[hand]] - u.Rig.Head[u.Rig[hand]]);
        Vector3 front = Vector3.Normalize(Vector3.UnitZ - (Vector3.Dot(Vector3.UnitZ, along) * along));
        Vector3 sideAxis = Vector3.Cross(along, front);
        var fist = new Matrix4x4(
            sideAxis.X, sideAxis.Y, sideAxis.Z, 0f,
            along.X, along.Y, along.Z, 0f,
            front.X, front.Y, front.Z, 0f,
            palm.X, palm.Y, palm.Z, 1f);
        u.Rigid(hand, Box(MaterialSlot.Armor, 0.17f * size, 0.06f * size, 0.17f * size, 0.016f),
            At(0f, 0.11f * size, 0.01f * size) * fist);
        if (elite)
        {
            u.Rigid(hand, Box(MaterialSlot.Armor, 0.16f * size, 0.07f * size, 0.045f * size, 0.01f),
                At(0f, 0.06f * size, 0.085f * size) * fist);
        }
    }

    private static void AttachDreadnoughtLegs(UnitBuild u, bool elite)
    {
        u.With(
            new BoxTassets
            {
                Plate = MaterialSlot.Armor,
                Edge = MaterialSlot.Trim,
                Belt = MaterialSlot.Gunmetal,
                Lames = elite ? 3 : 2,
            },
            new Greaves
            {
                Plate = MaterialSlot.Armor,
                Trim = MaterialSlot.Plate,
                Knee = MaterialSlot.Armor,
                Pointed = false,
                Sabatons = elite ? 1.46f : 1.24f,
            },
            new RecoilSpike { Bone = "shin.L", Plant = new(0.28f, -0.24f) },
            new RecoilSpike { Bone = "shin.R", Mount = new(-0.089f, 0.26f, -0.04f), Plant = new(-0.28f, -0.24f) });
        u.Pair("thigh.L", Box(MaterialSlot.Plate, 0.11f, 0.24f, 0.20f, 0.024f),
            Rot(0f, 0f, -6f) * At(0.205f, 0.77f, 0f));
        u.Pair("shin.L", Box(MaterialSlot.Plate, 0.12f, 0.14f, 0.14f, 0.022f), At(0.095f, 0.52f, 0.055f));
        u.Pair("shin.L", Box(MaterialSlot.Plate, 0.11f, 0.30f, 0.18f, 0.022f), At(0.145f, 0.30f, 0f));
        if (elite)
        {
            u.Pair("shin.L", Box(MaterialSlot.Trim, 0.14f, 0.07f, 0.20f, 0.014f), At(0.115f, 0.16f, 0.02f));
        }
    }
}
