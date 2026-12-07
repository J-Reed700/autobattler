using System.Numerics;
using AstralBreach.Art.Units.Profile;
using PixelForge.Palette;
using PixelForge.Sdf;
using PixelForge.Shading;
using static Kit;

/// <summary>
/// Kinetic Siege Mortar (<c>enemy_kinetic_mortar</c>): a heavy armored Kinetic artillery trooper on <c>Ual</c> in
/// gunmetal-and-burnt-orange siege exo-armor with reinforced dark armored greaves, hydraulic heel recoil spurs, a
/// sculpted artillery-spotter visor greathelm, an angled armored gun-shield on the right arm, and a dorsal articulated
/// siege mortar gantry with armored blast-shield and shell rack. Escalates from a single heavy siege mortar (Standard)
/// to a twin-barrel siege mortar with expanded blast-shield and shell drum (Elite) to a colossal armored triple-salvo
/// artillery rig with crowning spotter crest (Champion).
/// </summary>
public static partial class Designs
{
    private static UnitBuild EnemyKineticMortar(Tier tier)
    {
        bool elite = tier >= Tier.Elite, champion = tier == Tier.Champion;
        float girth = champion ? 1.16f : elite ? 1.09f : 1.02f;
        var u = new UnitBuild(Ual, UnitFaction.Kinetic)
            .Standing("Sword_Idle", 0.3f)
            .Body(["head"], ("M_Main", MaterialSlot.Cloth), ("M_Joints", MaterialSlot.Gunmetal))
            .Paint(MaterialSlot.Gunmetal, ["upper_arm.L", "upper_arm.R", "forearm.L", "forearm.R", "neck", "head"])
            .Paint(MaterialSlot.Gunmetal, [.. Hands.Of("hand.L"), .. Hands.Of("hand.R")])
            .Bones(1.18f * girth, 0.98f, "spine.001", "spine.002", "spine.003")
            .Bones(1.18f * girth, 1f, "upper_arm.L", "upper_arm.R", "forearm.L", "forearm.R")
            .Bones(1.28f * girth, 0.94f, "thigh.L", "thigh.R", "shin.L", "shin.R")
            .Bones(1.18f, 1.16f, [.. Hands.Of("hand.L"), .. Hands.Of("hand.R")])
            .Style(MaterialSlot.Cloth, SurfaceStyle.Matte(Rgb.FromHex("#22252e")))
            .Style(MaterialSlot.Gunmetal, TwoTone.Of("#3b414e", 0.10f, 0.05f))
            .Style(MaterialSlot.Armor, TwoTone.Of("#c45028", 0.10f, 0.05f))
            .Style(MaterialSlot.Plate, TwoTone.Of("#858e9e", 0.09f, 0.05f))
            .Style(MaterialSlot.Trim, TwoTone.Of("#eca038", 0.09f, 0.05f))
            .Style(MaterialSlot.Abyss, SurfaceStyle.Matte(Rgb.FromHex("#0c0e14")))
            .Style(MaterialSlot.Energy, Ember("#ff7226"))
            .Glow(Rgb.FromHex("#ff7226"))
            .Backdropped(Rgb.FromHex("#241410"))
            .Scaled(1.12f * tier.Size());

        ChestSquare.Level(u);
        TokenStance.Square(u, knees: 28f, headOn: true);
        PoseKineticMortar(u);
        AttachMortarArmorAndHelm(u, elite, champion);
        AttachArtilleryGantry(u, elite, champion);
        AttachArtilleryShieldAndLoader(u, elite, champion);
        return u;
    }

    private static void PoseKineticMortar(UnitBuild u)
    {
        Vector3 chest = (Limbs.Head(u, "upper_arm.L") + Limbs.Head(u, "upper_arm.R")) * 0.5f;
        Vector3 shL = Limbs.Head(u, "upper_arm.L"), shR = Limbs.Head(u, "upper_arm.R");
        float liftL = ScreenPlane.Lift(u, shL - chest), liftR = ScreenPlane.Lift(u, shR - chest);

        Vector3 loaderAt = shL + ScreenPlane.Mirrored(u, 1f, 0.40f, -0.34f + liftL)
            + (ScreenPlane.Toward(u) * 0.24f);
        Vector3 shieldAt = shR + ScreenPlane.Mirrored(u, -1f, 0.42f, -0.36f + liftR)
            + (ScreenPlane.Toward(u) * 0.26f);
        Limbs.Reach(u, ".L", loaderAt, ScreenPlane.Mirrored(u, 1f, 0.58f, -0.26f));
        Limbs.Reach(u, ".R", shieldAt, ScreenPlane.Mirrored(u, -1f, 0.58f, -0.32f));
        Hands.Curl(u, "hand.L", 75f);
        Hands.Curl(u, "hand.R", 75f);
    }

    private static void AttachMortarArmorAndHelm(UnitBuild u, bool elite, bool champion)
    {
        u.With(
            new Greathelm
            {
                Metal = MaterialSlot.Gunmetal, Trim = MaterialSlot.Trim, Hem = MaterialSlot.Armor,
                Slit = MaterialSlot.Abyss, Recess = MaterialSlot.Abyss, Tee = false, Squared = true,
                Nasal = MaterialSlot.Armor, Ridge = true, Glare = ("#ff7226", "#fff4dc"),
                Visor = 0.036f, Brow = 0.012f, Dome = 0.86f, Flare = 0.16f,
            },
            new Breastplate
            {
                Plate = MaterialSlot.Gunmetal, Trim = MaterialSlot.Trim, Width = 1.16f, BoldCollar = true,
                Keel = null, Plackart = MaterialSlot.Armor,
            },
            new Gauntlets
            {
                Plate = MaterialSlot.Gunmetal, Trim = MaterialSlot.Trim,
                Couter = elite ? MaterialSlot.Armor : null, Size = elite ? 1.14f : 1.06f, ClosedCuff = true,
            },
            new BoxTassets
            {
                Plate = MaterialSlot.Gunmetal, Edge = MaterialSlot.Trim, Belt = MaterialSlot.Armor,
                Lames = champion ? 3 : 2, Width = 1.12f,
            },
            new Greaves
            {
                Plate = MaterialSlot.Gunmetal, Trim = MaterialSlot.Trim, Knee = MaterialSlot.Armor,
                Pointed = champion, Sabatons = elite ? 1.22f : 1.10f,
            },
            new RecoilSpike { Bone = "shin.L", Plant = new(0.24f, -0.22f) },
            new RecoilSpike { Bone = "shin.R", Mount = new(-0.089f, 0.26f, -0.04f), Plant = new(-0.24f, -0.22f) });

        AttachExoCuirassAndSpotterGear(u, elite, champion);
    }

    private static void AttachExoCuirassAndSpotterGear(UnitBuild u, bool elite, bool champion)
    {
        // Sculpted orange-and-gunmetal siege chest harness with artillery rangefinder core.
        Matrix4x4 chest = ViewerFrame.On(u, "spine.003", new Vector3(0f, 1.38f, 0.20f));
        Vector2[] plate = [V(-0.18f, -0.07f), V(-0.22f, 0.08f), V(0f, 0.13f), V(0.22f, 0.08f), V(0.18f, -0.07f), V(0f, -0.11f)];
        u.Rigid("spine.003", Slab(MaterialSlot.Armor, 0.064f, 0.014f, plate), chest);
        u.Rigid("spine.003", Box(MaterialSlot.Gunmetal, 0.16f, 0.082f, 0.068f, 0.008f), At(0f, 0.01f, 0.018f) * chest);
        u.Rigid("spine.003", Box(MaterialSlot.Trim, 0.10f, 0.042f, 0.074f, 0.006f), At(0f, 0.01f, 0.024f) * chest);

        // Symmetrical sloped siege pauldrons with orange blast caps & gunmetal lower plates.
        Matrix4x4 shFrame = Symmetry.ChestFrame(u, 1.47f, -0.02f);
        float w = champion ? 1.20f : elite ? 1.10f : 1f;
        Vector2[] cap = [V(0.19f, -0.05f), V(0.45f * w, -0.10f), V(0.50f * w, 0.08f * w), V(0.32f * w, 0.19f * w), V(0.19f, 0.12f)];
        Symmetry.Pair(u, "spine.003", [
            Slab(MaterialSlot.Armor, 0.25f, 0.020f, cap),
            Slab(MaterialSlot.Gunmetal, 0.23f, 0.014f, V(0.24f, -0.20f), V(0.45f * w, -0.22f), V(0.47f * w, -0.08f), V(0.26f, -0.06f)),
            Box(MaterialSlot.Trim, 0.22f * w, 0.036f, 0.26f, 0.008f).Moved(Rot(0f, 0f, -14f) * At(0.36f * w, 0.08f * w, 0f)),
        ], Id, shFrame);

        // Artillery-spotter ear-comms + rangefinder targeting mast on the helmet.
        Matrix4x4 head = ViewerFrame.On(u, "head", new Vector3(0f, 1.71f, 0f));
        Symmetry.Pair(u, "head", [
            Cyl(MaterialSlot.Armor, 0.048f, 0.064f, 10).Moved(Rot(0f, 0f, 90f) * At(0.132f, 0.01f, -0.01f)),
            Cyl(MaterialSlot.Trim, 0.030f, 0.074f, 10).Moved(Rot(0f, 0f, 90f) * At(0.136f, 0.01f, -0.01f)),
        ], Id, head);
        if (elite)
        {
            u.Rigid("head", Tube(MaterialSlot.Plate, [new(-0.14f, 0.03f, -0.01f), new(-0.17f, 0.24f, -0.01f)],
                [0.016f, 0.012f], 6), head);
            u.Rigid("head", Ball(MaterialSlot.Energy, 0.034f, 8), At(-0.17f, 0.26f, -0.01f) * head);
        }
        if (champion)
        {
            u.With(new VectorCrest { Metal = MaterialSlot.Armor, Edge = MaterialSlot.Trim, Height = 0.25f });
        }
    }

    private static void AttachArtilleryGantry(UnitBuild u, bool elite, bool champion)
    {
        Matrix4x4 back = Symmetry.ChestFrame(u, 1.48f, -0.18f);
        u.Rigid("spine.003", Box(MaterialSlot.Gunmetal, 0.56f, 0.34f, 0.22f, 0.022f), At(0.06f, -0.02f, -0.04f) * back);
        u.Rigid("spine.003", Box(MaterialSlot.Armor, 0.42f, 0.14f, 0.24f, 0.016f), At(0.08f, 0.12f, -0.02f) * back);

        AttachShellRack(u, At(-0.28f, 0.08f, -0.04f) * back, elite, champion);

        // Contrasting dark gunmetal blast-shield shroud with brass top rail framing the mortar cradle.
        float sw = champion ? 0.50f : elite ? 0.38f : 0.28f;
        Vector2[] shroud = [V(-sw * 0.5f, 0f), V(sw * 0.5f, 0f), V(sw * 0.56f, 0.28f), V(sw * 0.26f, 0.38f), V(-sw * 0.36f, 0.32f)];
        u.Rigid("spine.003", Slab(MaterialSlot.Gunmetal, 0.085f, 0.014f, shroud),
            Rot(18f, 0f, -18f) * At(0.24f, 0.10f, 0.06f) * back);
        u.Rigid("spine.003", Box(MaterialSlot.Trim, sw * 0.94f, 0.046f, 0.098f, 0.008f),
            Rot(18f, 0f, -18f) * At(0.24f, 0.20f, 0.07f) * back);

        // Escalating mortar battery: single heavy (T1) -> twin-barrel siege (T2) -> triple-salvo artillery rig (T3)!
        if (!elite)
        {
            AttachMortarBarrel(u, Rot(16f, 0f, -20f) * At(0.26f, 0.12f, -0.04f) * back, 0.78f, 0.092f, false);
        }
        else if (!champion)
        {
            AttachMortarBarrel(u, Rot(14f, 0f, -16f) * At(0.18f, 0.14f, -0.04f) * back, 0.86f, 0.086f, true);
            AttachMortarBarrel(u, Rot(16f, 0f, -26f) * At(0.36f, 0.10f, -0.02f) * back, 0.82f, 0.082f, true);
        }
        else
        {
            AttachMortarBarrel(u, Rot(12f, 0f, -15f) * At(0.14f, 0.16f, -0.06f) * back, 0.94f, 0.094f, true);
            AttachMortarBarrel(u, Rot(16f, 0f, -26f) * At(0.34f, 0.12f, -0.02f) * back, 0.88f, 0.082f, true);
            AttachMortarBarrel(u, Rot(20f, 0f, -38f) * At(0.50f, 0.05f, 0.00f) * back, 0.82f, 0.076f, true);
        }
    }

    private static void AttachShellRack(UnitBuild u, Matrix4x4 at, bool elite, bool champion)
    {
        float rw = champion ? 0.30f : elite ? 0.24f : 0.18f;
        Matrix4x4 rack = Rot(0f, 0f, 18f) * at;
        u.Rigid("spine.003", Box(MaterialSlot.Gunmetal, rw, 0.22f, 0.18f, 0.016f), rack);
        u.Rigid("spine.003", Box(MaterialSlot.Trim, rw + 0.02f, 0.044f, 0.19f, 0.008f), At(0f, 0.08f, 0f) * rack);

        int count = champion ? 3 : elite ? 2 : 1;
        for (int k = 0; k < count; k++)
        {
            float ox = count == 1 ? 0f : -0.07f + (k * (0.14f / (count - 1)));
            u.Rigid("spine.003", Cyl(MaterialSlot.Trim, 0.038f, 0.16f, 8), At(ox, 0.16f, 0.01f) * rack);
            u.Rigid("spine.003", Spike(MaterialSlot.Armor, 0.038f, 0.11f, 8), At(ox, 0.24f, 0.01f) * rack);
            if (champion)
            {
                u.Rigid("spine.003", Ball(MaterialSlot.Energy, 0.028f, 6), At(ox, 0.34f, 0.01f) * rack);
            }
        }
    }

    private static void AttachMortarBarrel(UnitBuild u, Matrix4x4 aim, float len, float rad, bool heavy)
    {
        u.Rigid("spine.003", Cyl(MaterialSlot.Armor, rad * 1.38f, 0.16f, 10), At(0f, 0.08f, 0f) * aim);
        u.Rigid("spine.003", Tube(MaterialSlot.Gunmetal,
            [new(0f, 0f, 0f), new(0f, len * 0.76f, 0f), new(0f, len, 0f)],
            [rad * 1.06f, rad * 0.96f, rad * 1.24f], 12), aim);
        u.Rigid("spine.003", Cyl(MaterialSlot.Trim, rad * 1.20f, 0.052f, 12), At(0f, len * 0.38f, 0f) * aim);
        u.Rigid("spine.003", Cyl(MaterialSlot.Plate, rad * 1.16f, len * 0.24f, 12), At(0f, len * 0.66f, 0f) * aim);
        if (heavy)
        {
            u.Rigid("spine.003", Cyl(MaterialSlot.Trim, rad * 1.30f, 0.050f, 12), At(0f, len * 0.86f, 0f) * aim);
        }
        u.Rigid("spine.003", Cyl(MaterialSlot.Abyss, rad * 0.96f, 0.04f, 10), At(0f, len, 0f) * aim);
        u.Rigid("spine.003", Ball(MaterialSlot.Energy, rad * 0.86f, 10), At(0f, len + 0.015f, 0f) * aim);
    }

    private static void AttachArtilleryShieldAndLoader(UnitBuild u, bool elite, bool champion)
    {
        float h = champion ? 0.98f : elite ? 0.84f : 0.72f;
        float w = champion ? 0.54f : elite ? 0.46f : 0.39f;
        Matrix4x4 grip = StanceSpace.TurnedToward(u, "hand.R", Hands.Grip(u, "hand.R", Vector3.UnitY),
            new Vector3(-0.36f, 0f, 1f));
        Matrix4x4 board = At(0f, 0f, 0.09f) * grip;

        Vector2[] slab =
        [
            V(-w * 0.44f, -h * 0.50f), V(w * 0.44f, -h * 0.50f), V(w * 0.52f, -h * 0.08f),
            V(w * 0.44f, h * 0.44f), V(0f, h * 0.52f), V(-w * 0.44f, h * 0.44f), V(-w * 0.52f, -h * 0.08f),
        ];
        u.Rigid("hand.R", Slab(MaterialSlot.Gunmetal, 0.062f, 0.016f, slab), board);
        u.Rigid("hand.R", Box(MaterialSlot.Armor, w * 0.84f, h * 0.24f, 0.068f, 0.010f), At(0f, h * 0.22f, 0.018f) * board);
        u.Rigid("hand.R", Box(MaterialSlot.Armor, w * 0.82f, h * 0.22f, 0.068f, 0.010f), At(0f, -h * 0.24f, 0.018f) * board);
        u.Rigid("hand.R", Box(MaterialSlot.Trim, w * 0.88f, 0.064f, 0.074f, 0.008f), At(0f, 0f, 0.022f) * board);
        if (elite)
        {
            u.Rigid("hand.R", Box(MaterialSlot.Energy, w * 0.44f, 0.044f, 0.078f, 0.006f), At(0f, 0f, 0.032f) * board);
        }
        if (champion)
        {
            foreach (float sx in new[] { -1f, 1f })
            {
                u.Rigid("hand.R", Spike(MaterialSlot.Plate, 0.042f, 0.16f, 5).Moved(Rot(180f)),
                    At(sx * w * 0.28f, -h * 0.48f, 0.01f) * board);
            }
        }

        Matrix4x4 lh = Hands.Grip(u, "hand.L", new Vector3(0.32f, 0.88f, 0.24f));
        float shLen = champion ? 0.52f : elite ? 0.44f : 0.36f;
        u.Rigid("hand.L", Cyl(MaterialSlot.Gunmetal, 0.064f, shLen * 0.55f, 10), At(0f, shLen * 0.18f, 0f) * lh);
        u.Rigid("hand.L", Cyl(MaterialSlot.Trim, 0.074f, 0.056f, 10), At(0f, shLen * 0.44f, 0f) * lh);
        u.Rigid("hand.L", Spike(MaterialSlot.Armor, 0.068f, shLen * 0.55f, 10), At(0f, shLen * 0.48f, 0f) * lh);
        u.Rigid("hand.L", Ball(MaterialSlot.Energy, 0.042f, 8), At(0f, shLen * 0.96f, 0f) * lh);
    }
}
