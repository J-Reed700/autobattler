using System.Numerics;
using AstralBreach.Art.Units.Profile;
using PixelForge.Palette;
using PixelForge.Sdf;
using PixelForge.Shading;
using static Kit;

/// <summary>
/// Kinetic Impact Warden (<c>kinetic_impact_warden</c>): a heavy juggernaut Kinetic breach trooper in layered
/// crimson-and-gunmetal siege plate with a sculpted impact-visor greathelm, broad sloped impact-deflector pauldrons,
/// compact integrated dorsal shoulder shockwave emitters, a heavy kinetic barricade ram-shield braced on the right arm,
/// and a pneumatic kinetic pile-driver impact hammer hefted in the left hand. Escalates across Standard, Elite, and
/// Champion with heavier deflector armor, armored shockwave pods, reinforced siege barricade ram-rails, and a colossal
/// seismic pile-driver maul with a swept siege helm crest.
/// </summary>
public static partial class Designs
{
    private static UnitBuild SiegeJuggernaut(Tier tier)
    {
        bool elite = tier >= Tier.Elite, champion = tier == Tier.Champion;
        float girth = champion ? 1.15f : elite ? 1.08f : 1.02f;
        var u = new UnitBuild(Ual, UnitFaction.Kinetic)
            .Standing("Sword_Idle", 0.3f)
            .Body(["head"], ("M_Main", MaterialSlot.Cloth), ("M_Joints", MaterialSlot.Gunmetal))
            .Bones(1.24f * girth, 0.96f, "spine.001", "spine.002", "spine.003")
            .Bones(1.22f * girth, 1f, "upper_arm.L", "upper_arm.R", "forearm.L", "forearm.R")
            .Bones(1.26f * girth, 0.92f, "thigh.L", "thigh.R", "shin.L", "shin.R")
            .Bones(1.22f, 1.20f, [.. Hands.Of("hand.L"), .. Hands.Of("hand.R")])
            .Bone("neck", 1.15f, 0.50f)
            .Style(MaterialSlot.Armor, TwoTone.Of("#9e3834", 0.10f, 0.05f))
            .Style(MaterialSlot.Plate, TwoTone.Of("#aeb6c4", 0.09f, 0.05f))
            .Style(MaterialSlot.Trim, TwoTone.Of("#ea9838", 0.09f, 0.05f))
            .Style(MaterialSlot.Cloth, SurfaceStyle.Matte(Rgb.FromHex("#2c2f3a")))
            .Style(MaterialSlot.Gunmetal, TwoTone.Of("#3f4452", 0.09f, 0.04f))
            .Style(MaterialSlot.Abyss, SurfaceStyle.Matte(Rgb.FromHex("#0e1016")))
            .Style(MaterialSlot.Energy, Ember("#ff6a28"))
            .Glow(Rgb.FromHex("#ff6a28"))
            .Backdropped(Rgb.FromHex("#241212"))
            .Scaled(tier.Size() * 1.24f);

        ChestSquare.Level(u);
        TokenStance.Square(u, knees: 34f, headOn: true);
        JuggernautStance(u);
        AttachJuggernautArmor(u, elite, champion);
        AttachJuggernautHelm(u, elite, champion);
        AttachShockwaveVents(u, elite, champion);
        AttachImpactHammer(u, elite, champion);
        AttachBarricadeShield(u, elite, champion);
        return u;
    }

    private static void JuggernautStance(UnitBuild u)
    {
        Vector3 chest = (Limbs.Head(u, "upper_arm.L") + Limbs.Head(u, "upper_arm.R")) * 0.5f;
        Vector3 shL = Limbs.Head(u, "upper_arm.L"), shR = Limbs.Head(u, "upper_arm.R");
        float liftL = ScreenPlane.Lift(u, shL - chest), liftR = ScreenPlane.Lift(u, shR - chest);

        Vector3 hammerHand = shL + ScreenPlane.Mirrored(u, 1f, 0.44f, -0.34f + liftL)
            + (ScreenPlane.Toward(u) * 0.24f);
        Vector3 shieldHand = shR + ScreenPlane.Mirrored(u, -1f, 0.42f, -0.38f + liftR)
            + (ScreenPlane.Toward(u) * 0.28f);
        Limbs.Reach(u, ".L", hammerHand, ScreenPlane.Mirrored(u, 1f, 0.62f, -0.22f));
        Limbs.Reach(u, ".R", shieldHand, ScreenPlane.Mirrored(u, -1f, 0.58f, -0.30f));
        Hands.Curl(u, "hand.L", 78f);
        Hands.Curl(u, "hand.R", 78f);
    }

    private static void AttachJuggernautArmor(UnitBuild u, bool elite, bool champion)
    {
        u.Paint(MaterialSlot.Gunmetal, [.. Hands.Of("hand.L"), .. Hands.Of("hand.R"), "neck", "head"]);
        u.Paint(MaterialSlot.Gunmetal, "upper_arm.L", "upper_arm.R", "forearm.L", "forearm.R");
        u.With(
            new Breastplate
            {
                Plate = MaterialSlot.Armor, Trim = MaterialSlot.Trim, Width = 1.18f, BoldCollar = true,
                Keel = null, Plackart = elite ? MaterialSlot.Gunmetal : null,
            },
            new Gauntlets
            {
                Plate = MaterialSlot.Gunmetal, Trim = MaterialSlot.Trim,
                Couter = elite ? MaterialSlot.Plate : null, Size = elite ? 1.14f : 1.06f, ClosedCuff = true,
            },
            new BoxTassets
            {
                Plate = MaterialSlot.Armor, Edge = MaterialSlot.Trim, Belt = MaterialSlot.Gunmetal,
                Lames = champion ? 3 : 2, Width = 1.14f,
            },
            new Greaves
            {
                Plate = MaterialSlot.Armor, Trim = MaterialSlot.Trim, Knee = MaterialSlot.Gunmetal,
                Pointed = champion, Sabatons = elite ? 1.24f : 1.10f,
            },
            new RecoilSpike { Bone = "shin.L", Plant = new(0.24f, -0.22f) },
            new RecoilSpike { Bone = "shin.R", Mount = new(-0.089f, 0.26f, -0.04f), Plant = new(-0.24f, -0.22f) });

        AttachDeflectorChestAndShoulders(u, elite, champion);
    }

    private static void AttachDeflectorChestAndShoulders(UnitBuild u, bool elite, bool champion)
    {
        // Symmetrical sculpted kinetic impact chest prow set cleanly proud of the breastplate.
        Matrix4x4 chest = ViewerFrame.On(u, "spine.003", new Vector3(0f, 1.32f, 0.22f));
        Vector2[] prow = [V(-0.19f, -0.09f), V(-0.23f, 0.08f), V(0f, 0.13f), V(0.23f, 0.08f), V(0.19f, -0.09f), V(0f, -0.14f)];
        u.Rigid("spine.003", Slab(MaterialSlot.Gunmetal, 0.064f, 0.014f, prow), chest);
        u.Rigid("spine.003", Box(MaterialSlot.Trim, 0.28f, 0.044f, 0.068f, 0.008f), At(0f, 0.07f, 0.018f) * chest);
        if (elite)
        {
            u.Rigid("spine.003", Box(MaterialSlot.Abyss, 0.16f, 0.068f, 0.056f, 0.006f), At(0f, -0.02f, 0.024f) * chest);
            u.Rigid("spine.003", Box(MaterialSlot.Energy, 0.12f, 0.036f, 0.060f, 0.005f), At(0f, -0.02f, 0.032f) * chest);
        }

        AttachDeflectorShoulders(u, elite, champion);
    }

    private static void AttachDeflectorShoulders(UnitBuild u, bool elite, bool champion)
    {
        Matrix4x4 shFrame = Symmetry.ChestFrame(u, 1.48f, -0.02f);
        float w = champion ? 1.24f : elite ? 1.12f : 1f;
        Vector2[] upperPlate =
        [
            V(0.20f, -0.06f), V(0.48f * w, -0.12f), V(0.54f * w, 0.08f * w),
            V(0.36f * w, 0.21f * w), V(0.20f, 0.14f),
        ];
        Vector2[] trimCap =
        [
            V(0.28f * w, 0.16f * w), V(0.54f * w, 0.05f * w), V(0.55f * w, 0.11f * w), V(0.35f * w, 0.23f * w),
        ];
        Vector2[] lowerLame =
        [
            V(0.26f, -0.22f), V(0.49f * w, -0.26f), V(0.52f * w, -0.10f), V(0.28f, -0.08f),
        ];
        Symmetry.Pair(u, "spine.003", [
            Slab(MaterialSlot.Armor, 0.28f, 0.022f, upperPlate),
            Slab(MaterialSlot.Trim, 0.29f, 0.012f, trimCap),
            Slab(MaterialSlot.Gunmetal, 0.25f, 0.016f, lowerLame),
        ], Id, shFrame);
        if (elite)
        {
            Symmetry.Pair(u, "spine.003", Box(MaterialSlot.Trim, 0.24f * w, 0.038f, 0.27f, 0.008f),
                Rot(0f, 0f, -12f) * At(0.39f * w, -0.22f, 0f), shFrame);
        }
        if (champion)
        {
            Symmetry.Pair(u, "spine.003", Box(MaterialSlot.Energy, 0.14f, 0.040f, 0.20f, 0.006f),
                Rot(0f, 0f, -18f) * At(0.41f * w, 0.04f * w, 0.06f), shFrame);
        }
    }

    private static void AttachJuggernautHelm(UnitBuild u, bool elite, bool champion)
    {
        u.With(new Greathelm
        {
            Metal = MaterialSlot.Armor, Trim = MaterialSlot.Trim, Hem = MaterialSlot.Gunmetal,
            Slit = MaterialSlot.Abyss, Recess = MaterialSlot.Abyss, Tee = false, Squared = true,
            Nasal = MaterialSlot.Gunmetal, Ridge = true, Dome = 0.84f, Drop = 0.96f, Flare = 0.18f,
            Brow = 0.012f, Visor = 0.036f, VisorSweep = 104f, Glare = ("#ff6a28", "#fff4dc"),
        });

        Matrix4x4 head = ViewerFrame.On(u, "head", new Vector3(0f, 1.71f, 0f));
        Symmetry.Pair(u, "head", [
            Box(MaterialSlot.Gunmetal, 0.068f, 0.135f, 0.14f, 0.012f).Moved(At(0.132f, -0.02f, -0.01f)),
            Box(MaterialSlot.Trim, 0.074f, 0.036f, 0.11f, 0.008f).Moved(At(0.138f, 0.03f, -0.01f)),
        ], Id, head);
        if (elite)
        {
            // Swept heavy steel-and-brass siege brow horns curving outward from the temples.
            Vector3[] horn = [new(0.11f, 0.09f, -0.01f), new(0.20f, 0.13f, -0.03f), new(0.26f, 0.21f, -0.04f)];
            Symmetry.Pair(u, "head", Tube(MaterialSlot.Trim, horn, [0.034f, 0.026f, 0.012f], 6), Id, head);
        }
        if (champion)
        {
            u.With(new VectorCrest { Metal = MaterialSlot.Armor, Edge = MaterialSlot.Trim, Height = 0.28f });
            u.Rigid("head", Box(MaterialSlot.Energy, 0.032f, 0.18f, 0.09f, 0.006f), At(0f, 0.26f, 0.02f) * head);
        }
    }

    private static void AttachShockwaveVents(UnitBuild u, bool elite, bool champion)
    {
        Matrix4x4 back = Symmetry.ChestFrame(u, 1.48f, -0.18f);
        u.Rigid("spine.003", Box(MaterialSlot.Gunmetal, 0.38f, 0.34f, 0.18f, 0.020f), At(0f, -0.04f, -0.04f) * back);

        float len = champion ? 0.56f : elite ? 0.44f : 0.32f;
        float rad = champion ? 0.088f : elite ? 0.076f : 0.064f;
        Matrix4x4 podAt = Rot(-12f, 0f, -24f) * At(0.28f, 0.08f, -0.02f);
        Symmetry.Pair(u, "spine.003", [
            Cyl(MaterialSlot.Gunmetal, rad, len, 10).Moved(At(0f, len * 0.5f, 0f)),
            Cyl(MaterialSlot.Armor, rad * 1.24f, len * 0.46f, 10).Moved(At(0f, len * 0.34f, 0f)),
            Cyl(MaterialSlot.Trim, rad * 1.30f, 0.048f, 10).Moved(At(0f, len * 0.80f, 0f)),
            Cyl(MaterialSlot.Energy, rad * 0.96f, 0.056f, 10).Moved(At(0f, len + 0.01f, 0f)),
        ], podAt, back);

        if (!elite) return;
        // Dark gunmetal + crimson armored blast cowls bracing the shockwave emitters.
        Vector2[] hood = [V(-rad * 1.35f, 0f), V(rad * 1.35f, 0f), V(rad * 1.50f, len * 0.62f), V(-rad * 1.15f, len * 0.50f)];
        Symmetry.Pair(u, "spine.003", [
            Slab(MaterialSlot.Gunmetal, rad * 1.8f, 0.014f, hood),
            Box(MaterialSlot.Trim, rad * 2.5f, 0.042f, rad * 1.9f, 0.008f).Moved(At(0f, len * 0.24f, 0f)),
        ], At(0f, len * 0.34f, 0.02f) * podAt, back);
        if (!champion) return;
        // Champion twin outer secondary shock-discharge thrusters.
        Matrix4x4 outer = Rot(-10f, 0f, -44f) * At(0.46f, 0.04f, -0.04f);
        Symmetry.Pair(u, "spine.003", [
            Cyl(MaterialSlot.Gunmetal, 0.062f, 0.42f, 8).Moved(At(0f, 0.21f, 0f)),
            Cyl(MaterialSlot.Armor, 0.076f, 0.16f, 8).Moved(At(0f, 0.16f, 0f)),
            Cyl(MaterialSlot.Trim, 0.080f, 0.044f, 8).Moved(At(0f, 0.34f, 0f)),
            Ball(MaterialSlot.Energy, 0.066f, 8).Moved(At(0f, 0.44f, 0f)),
        ], outer, back);
    }

    private static void AttachImpactHammer(UnitBuild u, bool elite, bool champion)
    {
        float len = champion ? 0.96f : elite ? 0.84f : 0.72f;
        float hw = champion ? 0.46f : elite ? 0.38f : 0.30f;
        float bs = champion ? 0.24f : elite ? 0.20f : 0.165f;
        Matrix4x4 grip = Hands.Grip(u, "hand.L", new Vector3(0.42f, 0.86f, 0.22f));

        u.Rigid("hand.L", Tube(MaterialSlot.Plate, [new(0f, -0.22f, 0f), new(0f, len, 0f)], [0.026f, 0.032f], 8), grip);
        u.Rigid("hand.L", Ball(MaterialSlot.Trim, 0.044f, 8), At(0f, -0.24f, 0f) * grip);
        u.Rigid("hand.L", Cyl(MaterialSlot.Trim, 0.048f, 0.09f, 10), At(0f, len - 0.14f, 0f) * grip);

        Matrix4x4 head = At(0f, len, 0f) * grip;
        u.Rigid("hand.L", Box(MaterialSlot.Gunmetal, hw, bs, bs, 0.018f), head);
        u.Rigid("hand.L", Box(MaterialSlot.Armor, hw * 0.44f, bs * 1.18f, bs * 1.14f, 0.016f),
            At(hw * 0.28f, 0f, 0f) * head);
        u.Rigid("hand.L", Box(MaterialSlot.Plate, hw * 0.18f, bs * 1.28f, bs * 1.24f, 0.012f),
            At(hw * 0.50f, 0f, 0f) * head);
        u.Rigid("hand.L", Box(MaterialSlot.Energy, hw * 0.18f, bs * 0.88f, bs * 0.94f, 0.008f),
            At(-hw * 0.04f, 0f, 0f) * head);
        u.Rigid("hand.L", Box(MaterialSlot.Trim, hw * 0.30f, bs * 0.98f, bs * 1.06f, 0.014f),
            At(-hw * 0.34f, 0f, 0f) * head);
        if (elite)
        {
            u.Rigid("hand.L", Spike(MaterialSlot.Plate, bs * 0.32f, hw * 0.46f, 5).Moved(Rot(0f, 0f, 90f)),
                At(-hw * 0.50f, 0f, 0f) * head);
        }
        if (champion)
        {
            u.Rigid("hand.L", Box(MaterialSlot.Energy, 0.056f, bs * 1.16f, bs * 1.16f, 0.008f),
                At(hw * 0.60f, 0f, 0f) * head);
            u.Rigid("hand.L", Spike(MaterialSlot.Trim, 0.046f, 0.18f, 5), At(0f, bs * 0.60f, 0f) * head);
        }
    }

    private static void AttachBarricadeShield(UnitBuild u, bool elite, bool champion)
    {
        float h = champion ? 1.08f : elite ? 0.92f : 0.78f;
        float w = champion ? 0.58f : elite ? 0.50f : 0.42f;
        Matrix4x4 grip = StanceSpace.TurnedToward(u, "hand.R", Hands.Grip(u, "hand.R", Vector3.UnitY),
            new Vector3(-0.34f, 0f, 1f));
        Matrix4x4 board = At(0f, -0.02f, 0.10f) * grip;

        Vector2[] slab =
        [
            V(-w * 0.42f, -h * 0.50f), V(w * 0.42f, -h * 0.50f), V(w * 0.52f, -h * 0.14f),
            V(w * 0.48f, h * 0.38f), V(0f, h * 0.52f), V(-w * 0.48f, h * 0.38f), V(-w * 0.52f, -h * 0.14f),
        ];
        u.Rigid("hand.R", Slab(MaterialSlot.Gunmetal, 0.064f, 0.016f, slab), board);
        Vector2[] face =
        [
            V(-w * 0.36f, -h * 0.42f), V(w * 0.36f, -h * 0.42f), V(w * 0.44f, -h * 0.12f),
            V(w * 0.40f, h * 0.32f), V(0f, h * 0.44f), V(-w * 0.40f, h * 0.32f), V(-w * 0.44f, -h * 0.12f),
        ];
        u.Rigid("hand.R", Slab(MaterialSlot.Armor, 0.048f, 0.012f, face), At(0f, 0f, 0.022f) * board);
        u.Rigid("hand.R", Box(MaterialSlot.Trim, w * 0.84f, 0.068f, 0.064f, 0.008f), At(0f, h * 0.24f, 0.030f) * board);
        u.Rigid("hand.R", Box(MaterialSlot.Trim, w * 0.80f, 0.064f, 0.064f, 0.008f), At(0f, -h * 0.24f, 0.030f) * board);
        u.Rigid("hand.R", Box(MaterialSlot.Plate, w * 0.22f, h * 0.72f, 0.068f, 0.010f), At(0f, 0f, 0.032f) * board);

        if (elite)
        {
            u.Rigid("hand.R", Box(MaterialSlot.Energy, w * 0.62f, 0.056f, 0.072f, 0.006f), At(0f, 0.02f, 0.040f) * board);
        }
        if (!champion) return;
        foreach (float sx in new[] { -1f, 1f })
        {
            u.Rigid("hand.R", Box(MaterialSlot.Energy, 0.056f, h * 0.56f, 0.066f, 0.006f),
                At(sx * w * 0.48f, 0.04f, 0.026f) * board);
            u.Rigid("hand.R", Spike(MaterialSlot.Plate, 0.042f, 0.18f, 5).Moved(Rot(180f)),
                At(sx * w * 0.30f, -h * 0.48f, 0.01f) * board);
        }
    }
}
