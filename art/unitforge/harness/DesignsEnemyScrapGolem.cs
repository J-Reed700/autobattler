using System.Numerics;
using AstralBreach.Art.Units.Profile;
using PixelForge.Palette;
using PixelForge.Sdf;
using PixelForge.Shading;
using static Kit;

/// <summary>
/// Scrap Golem (<c>enemy_scrap_golem</c>): a towering bulky Forge/Kinetic cobbled-iron juggernaut on <c>Ual</c>.
/// Built with massive barrel-chested iron boiler hull plating, wide pillar legs and stompy sabatons, thick
/// piston arms, an open iron-barred molten-amber furnace firebox across its chest, symmetrical domed
/// shoulder pauldrons, a heavy copper-coiled electromagnetic grapple claw on its right arm, a riveted iron
/// dome helm, a welded scrap-iron shield on its left arm, and rear iron exhaust smokestacks.
/// </summary>
public static partial class Designs
{
    /// <summary>Builds the Forge/Kinetic enemy Scrap Golem across its tier progression.</summary>
    private static UnitBuild EnemyScrapGolem(Tier tier)
    {
        bool elite = tier >= Tier.Elite, champion = tier == Tier.Champion;
        float girth = elite ? 1.12f : 1f;
        var u = new UnitBuild(Ual, UnitFaction.Forge)
            .Standing("Sword_Idle", 0.3f)
            .Body(["head"], ("M_Main", MaterialSlot.Hide), ("M_Joints", MaterialSlot.Gunmetal))
            .Paint(MaterialSlot.Plate, ["forearm.L", .. Hands.Of("hand.L")])
            .Paint(MaterialSlot.Armor, "upper_arm.L", "upper_arm.R", "thigh.L", "thigh.R", "shin.L", "shin.R")
            .Bones(1.26f * girth, 1f, "spine.001", "spine.002", "spine.003", "hips")
            .Bones(1.12f, 1.72f, "shoulder.L", "shoulder.R")
            .Bones(1.28f * girth, 1.04f, "upper_arm.L", "upper_arm.R", "forearm.L", "forearm.R")
            .Bones(1.38f * girth, 1f, "thigh.L", "thigh.R", "shin.L", "shin.R")
            .Bones(1.24f, 1.24f, [.. Hands.Of("hand.L"), .. Hands.Of("hand.R")])
            .Style(MaterialSlot.Hide, SurfaceStyle.Matte(Rgb.FromHex("#242228")))
            .Style(MaterialSlot.Armor, TwoTone.Of("#7a4032", 0.10f, 0.05f))
            .Style(MaterialSlot.Plate, TwoTone.Of("#7e828c", 0.09f, 0.05f))
            .Style(MaterialSlot.Trim, TwoTone.Of("#d68438", 0.08f, 0.05f))
            .Style(MaterialSlot.Gunmetal, TwoTone.Of("#464850", 0.09f, 0.04f))
            .Style(MaterialSlot.Abyss, SurfaceStyle.Matte(Rgb.FromHex("#121016")))
            .Style(MaterialSlot.Energy, MutedStyles.Capped("#ff8a2a"))
            .Backdropped(Rgb.FromHex("#281a14"))
            .Scaled(1.24f * tier.Size());
        TokenStance.Square(u, knees: 26f, headOn: true);
        ChestSquare.Level(u);
        AlignChest(u);
        PoseGolemLimbs(u, elite);
        AttachGolemArmor(u, elite, champion);
        GolemFurnaceChest(u, elite);
        GolemHelm(u, elite);
        GolemGrappleClaw(u, elite, champion);
        GolemScrapShield(u, elite, champion);
        GolemExhaustAndMagnet(u, elite, champion);
        return u;
    }

    /// <summary>Poses the heavy grapple arm forward-right and braces the scrap shield forward-left.</summary>
    private static void PoseGolemLimbs(UnitBuild u, bool elite)
    {
        Posing.Mirror(u, ".R", "spine.003", "shoulder");
        Vector3 chest = (Limbs.Head(u, "upper_arm.L") + Limbs.Head(u, "upper_arm.R")) * 0.5f;
        Vector3 shR = Limbs.Head(u, "upper_arm.R"), shL = Limbs.Head(u, "upper_arm.L");
        float liftR = ScreenPlane.Lift(u, shR - chest), liftL = ScreenPlane.Lift(u, shL - chest);
        Vector3 clawAt = shR + ScreenPlane.Mirrored(u, -1f, 0.48f, -0.44f + liftR)
            + (ScreenPlane.Toward(u) * (elite ? 0.24f : 0.20f));
        Vector3 shieldAt = shL + ScreenPlane.Mirrored(u, 1f, 0.50f, -0.48f + liftL)
            + (ScreenPlane.Toward(u) * 0.18f);
        Limbs.Reach(u, ".R", clawAt, ScreenPlane.Mirrored(u, -1f, 0.78f, -0.34f));
        Limbs.Reach(u, ".L", shieldAt, ScreenPlane.Mirrored(u, 1f, 0.74f, -0.36f));
        Hands.Curl(u, "hand.L", 70f);
        Hands.Curl(u, "hand.R", 45f);
    }

    /// <summary>Attaches barrel torso plating, symmetrical pauldrons, thick limb sleeves, and stompy greaves.</summary>
    private static void AttachGolemArmor(UnitBuild u, bool elite, bool champion)
    {
        u.With(
            new Breastplate { Plate = MaterialSlot.Armor, Trim = MaterialSlot.Trim,
                Keel = null, Plackart = elite ? MaterialSlot.Plate : null },
            new DomePauldrons { Screen = true, Plate = MaterialSlot.Armor,
                Size = champion ? 1.40f : elite ? 1.28f : 1.18f },
            new LimbPlate { Bone = "upper_arm.L", Span = new(0.10f, 0.84f), Radii = new(0.136f, 0.112f),
                Plate = MaterialSlot.Armor, Rim = MaterialSlot.Trim },
            new LimbPlate { Bone = "thigh.L", Span = new(0.10f, 0.86f), Radii = new(0.146f, 0.126f),
                Plate = MaterialSlot.Plate, Rim = MaterialSlot.Trim },
            new Gauntlets { Sides = Sides.Left, Plate = MaterialSlot.Plate, Trim = MaterialSlot.Trim,
                Size = elite ? 1.24f : 1.14f, Couter = elite ? MaterialSlot.Armor : null, ClosedCuff = true },
            new BoxTassets { Plate = MaterialSlot.Plate, Edge = MaterialSlot.Trim, Lames = champion ? 3 : 2 },
            new Greaves { Plate = MaterialSlot.Plate, Trim = MaterialSlot.Trim, Knee = MaterialSlot.Armor,
                Pointed = champion, Sabatons = elite ? 1.38f : 1.24f });
    }

    /// <summary>Builds the massive barrel-iron boiler hull and open molten-amber barred chest furnace.</summary>
    private static void GolemFurnaceChest(UnitBuild u, bool elite)
    {
        float cw = elite ? 0.38f : 0.35f;
        u.Rigid("spine.003", Box(MaterialSlot.Armor, cw, 0.34f, 0.34f, 0.045f),
            Symmetry.ChestFrame(u, 1.32f, 0.02f));
        u.Rigid("hips", Box(MaterialSlot.Gunmetal, cw - 0.04f, 0.16f, 0.31f, 0.03f),
            At(0f, 1.00f, 0.02f));
        Matrix4x4 chest = Symmetry.ChestFrame(u, 1.26f, 0.21f);
        float w = elite ? 0.28f : 0.24f, h = elite ? 0.23f : 0.20f;
        u.Rigid("spine.003", Box(MaterialSlot.Gunmetal, w + 0.055f, h + 0.05f, 0.09f, 0.014f), chest);
        u.Rigid("spine.003", Box(MaterialSlot.Abyss, w, h, 0.07f, 0.01f), At(0f, 0f, 0.024f) * chest);
        u.Rigid("spine.003", Box(MaterialSlot.Energy, w - 0.045f, h - 0.045f, 0.045f, 0.012f),
            At(0f, 0f, 0.042f) * chest);
        foreach (float gx in new[] { -0.058f, 0f, 0.058f })
        {
            u.Rigid("spine.003", Box(MaterialSlot.Gunmetal, 0.024f, h + 0.01f, 0.028f, 0.004f),
                At(gx, 0f, 0.060f) * chest);
        }
        u.Rigid("spine.003", Box(MaterialSlot.Trim, w + 0.055f, 0.030f, 0.098f, 0.006f),
            At(0f, (h * 0.5f) + 0.014f, 0.008f) * chest);
    }

    /// <summary>Mounts the riveted iron dome helm with glowing twin furnace eyes.</summary>
    private static void GolemHelm(UnitBuild u, bool elite)
    {
        Matrix4x4 head = ViewerFrame.On(u, "head", new Vector3(0f, 1.68f, 0f));
        u.Rigid("head", Box(MaterialSlot.Plate, 0.25f, 0.22f, 0.25f, 0.038f), head);
        u.Rigid("head", Dome(MaterialSlot.Armor, 0.142f, 0.098f, 6), At(0f, 0.095f, 0f) * head);
        u.Rigid("head", Box(MaterialSlot.Abyss, 0.17f, 0.058f, 0.06f, 0.008f), At(0f, 0.026f, 0.110f) * head);
        u.Rigid("head", Box(MaterialSlot.Trim, 0.24f, 0.036f, 0.09f, 0.008f), At(0f, 0.075f, 0.092f) * head);
        Vector3 eyeAt = Vector3.Transform(new Vector3(0f, 0.027f, 0.146f), head);
        Vector3 eyeDir = Vector3.Normalize(Vector3.TransformNormal(Vector3.UnitZ, head));
        u.Face("head", eyeAt, eyeDir, Faces.EnemyScrapGolem(Vector3.Zero).Marks[0].Draw);
        if (elite)
        {
            Symmetry.Pair(u, "head", Cyl(MaterialSlot.Trim, 0.042f, 0.08f, 10).Moved(Rot(0f, 0f, 90f)),
                At(0.155f, 0.026f, -0.01f), head);
        }
    }

    /// <summary>Attaches the heavy electromagnetic grapple claw on the right arm with copper coil and core.</summary>
    private static void GolemGrappleClaw(UnitBuild u, bool elite, bool champion)
    {
        float s = champion ? 1.36f : elite ? 1.24f : 1.12f;
        u.With(new CraneClaw
        {
            Side = ".R", Size = s, Metal = MaterialSlot.Plate, Housing = MaterialSlot.Armor,
            Trim = MaterialSlot.Trim, Armour = elite ? MaterialSlot.Plate : null,
        });
        Vector3 wrist = Vector3.Lerp(u.Rig.Head[u.Rig["hand.R"]], u.Rig.Tail[u.Rig["hand.R"]], 0.5f);
        Vector3 along = Vector3.Normalize(u.Rig.Tail[u.Rig["hand.R"]] - u.Rig.Head[u.Rig["hand.R"]]);
        Matrix4x4 clawBase = Matrix4x4.CreateFromQuaternion(Between(Vector3.UnitY, along)) * At(wrist);
        u.Rigid("hand.R", Cyl(MaterialSlot.Trim, 0.082f * s, 0.068f * s, 10), At(0f, -0.04f * s, 0f) * clawBase);
        u.Rigid("hand.R", Ball(MaterialSlot.Energy, 0.048f * s, 10), At(0f, 0.11f * s, 0f) * clawBase);
    }

    /// <summary>Builds a heavy cobbled scrap-iron bulwark shield strapped to the left forearm.</summary>
    private static void GolemScrapShield(UnitBuild u, bool elite, bool champion)
    {
        float h = champion ? 0.80f : elite ? 0.68f : 0.56f;
        float w = champion ? 0.46f : elite ? 0.40f : 0.34f;
        Matrix4x4 grip = StanceSpace.TurnedToward(u, "hand.L", Hands.Grip(u, "hand.L", Vector3.UnitY),
            new Vector3(0.42f, 0f, 1f));
        Matrix4x4 board = At(0f, -0.04f, 0.075f) * grip;
        Vector2[] slab = [V(-w * 0.46f, -h * 0.48f), V(w * 0.44f, -h * 0.46f), V(w * 0.50f, h * 0.18f),
            V(w * 0.34f, h * 0.48f), V(-w * 0.38f, h * 0.46f), V(-w * 0.52f, -h * 0.05f)];
        u.Rigid("hand.L", Slab(MaterialSlot.Plate, 0.046f, 0.012f, slab), board);
        u.Rigid("hand.L", Box(MaterialSlot.Armor, w * 0.78f, 0.16f, 0.060f, 0.01f), At(0f, 0.02f, 0.012f) * board);
        u.Rigid("hand.L", Box(MaterialSlot.Trim, w * 0.86f, 0.045f, 0.066f, 0.008f),
            At(0f, h * 0.24f, 0.014f) * board);
        if (elite)
        {
            u.Rigid("hand.L", Box(MaterialSlot.Gunmetal, 0.068f, h * 0.44f, 0.060f, 0.008f),
                At(0f, -0.02f, 0.018f) * board);
            u.Rigid("hand.L", Box(MaterialSlot.Trim, 0.115f, 0.065f, 0.068f, 0.008f),
                At(0f, 0.02f, 0.022f) * board);
        }
    }

    /// <summary>Mounts twin back exhaust stacks and champion overhead electromagnetic grapple arch.</summary>
    private static void GolemExhaustAndMagnet(UnitBuild u, bool elite, bool champion)
    {
        Matrix4x4 back = Symmetry.ChestFrame(u, 1.46f, -0.24f);
        float topY = elite ? 0.38f : 0.28f;
        foreach (float side in elite ? new[] { -1f, 1f } : new[] { -1f })
        {
            Matrix4x4 stack = Rot(-16f, 0f, side * -12f) * At(side * 0.24f, 0f, 0f) * back;
            u.Rigid("spine.003", Cyl(MaterialSlot.Gunmetal, 0.062f, topY, 10), At(0f, topY * 0.5f, 0f) * stack);
            u.Rigid("spine.003", Cyl(MaterialSlot.Trim, 0.072f, 0.052f, 10), At(0f, topY * 0.72f, 0f) * stack);
            u.Rigid("spine.003", Dome(MaterialSlot.Energy, 0.052f, 0.058f, 5), At(0f, topY, 0f) * stack);
            if (champion)
            {
                u.Rigid("spine.003", Flame(MaterialSlot.Energy, new(0f, topY + 0.01f, 0f),
                    new(0f, topY + 0.22f, -0.02f), new(side * 0.025f, 0.08f, -0.03f), 0.052f, 0.014f), stack);
            }
        }
        if (champion)
        {
            u.With(new HorseshoeMagnet
            {
                MountY = 1.48f, Behind = 0.26f, HalfWidth = 0.46f, ArchHeight = 0.62f, BarRadius = 0.070f,
                Body = MaterialSlot.Armor, Pole = MaterialSlot.Plate, Coil = MaterialSlot.Trim,
                Shroud = MaterialSlot.Gunmetal, Crest = 0.18f,
            });
        }
    }
}
