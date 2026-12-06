using System.Numerics;
using AstralBreach.Art.Units.Profile;
using PixelForge.Palette;
using PixelForge.Sdf;
using PixelForge.Shading;
using static Kit;

/// <summary>
/// Blight Spitter (<c>enemy_blight_spitter</c>): a hunched bipedal Blight/Swarm chitinous spitter on <c>Ual</c>.
/// Leaning far forward in a predatory crouch, its jutting chitinous skull features glowing toxic-green eyes and a
/// gaping <see cref="MaterialSlot.Abyss"/> corrosive maw dripping venom fangs, separated by a bone carapace hood
/// from a bloated glowing toxic-green dorsal venom gland bulging behind its hunched back, while clawed chitin
/// forelimbs cradle a corrosive acid glob. Elite layers bleached-bone shoulder carapace plates, thigh/shin chitin
/// greaves, paired flank venom bladders, and brow horns; Champion erupts with towering bone dorsal spines over a
/// triple-sac acid cluster, a horned skull crown, and a tattered plum membrane mantle.
/// </summary>
public static partial class Designs
{
    /// <summary>Builds the Blight/Swarm enemy Spitter across its tier progression.</summary>
    private static UnitBuild EnemyBlightSpitter(Tier tier)
    {
        bool elite = tier >= Tier.Elite, champion = tier == Tier.Champion;
        float girth = elite ? 1.14f : 1f;
        var acidGlow = new RampStyle(Steps: 3, ShadowDrop: 0.14f, HighlightLift: 0.05f,
            HueShiftDegrees: 5f, ChromaScale: 1.25f);
        var u = OssuaryPalette(new UnitBuild(Ual, UnitFaction.Ossuary))
            .Standing("Idle_Loop", 0.3f)
            .Body(["head"], ("M_Main", MaterialSlot.Hide), ("M_Joints", MaterialSlot.Gunmetal))
            .Paint(MaterialSlot.Armor, "thigh.L", "thigh.R", "shin.L", "shin.R",
                "foot.L", "foot.R", "toe.L", "toe.R")
            .Paint(MaterialSlot.Hide, [.. Hands.Of("hand.L"), .. Hands.Of("hand.R")])
            .Bones(1.06f * girth, 1f, "spine.001", "spine.002", "spine.003")
            .Bones(1.06f, 1.54f, "shoulder.L", "shoulder.R")
            .Bones(1.06f * girth, 1.04f, "upper_arm.L", "upper_arm.R", "forearm.L", "forearm.R")
            .Bones(1.08f * girth, 1f, "thigh.L", "thigh.R", "shin.L", "shin.R")
            .Bones(1.16f, 1.10f, "hand.L", "hand.R")
            .Bones(1.44f, 1.12f, [.. Hands.Digits("hand.L"), .. Hands.Digits("hand.R")])
            .Tilt("spine.001", 16f).Tilt("spine.002", 18f).Tilt("spine.003", 18f)
            .Style(MaterialSlot.Plate, TwoTone.Of("#d8ccb0", 0.08f, 0.04f))
            .Style(MaterialSlot.Abyss, SurfaceStyle.Matte(Rgb.FromHex("#07050c")))
            .Style(MaterialSlot.Energy, new SurfaceStyle(
                PaletteRamp.Create(Rgb.FromHex("#86ee38"), acidGlow), 0f, 1f, true))
            .Scaled(0.95f * tier.Size());

        ChestSquare.Level(u);
        TokenStance.Square(u, knees: 48f, headOn: true);
        SpitterPose(u);
        SpitterBodyAndHead(u, elite, champion);
        SpitterAcidSac(u, elite, champion);
        SpitterClawsAndGlob(u, elite, champion);
        return u;
    }

    /// <summary>Poses the spitter in a low crouched lobbing stance with the acid glob arm raised.</summary>
    private static void SpitterPose(UnitBuild u)
    {
        Posing.Mirror(u, ".R", "spine.003", "shoulder");
        Vector3 chest = (Limbs.Head(u, "upper_arm.L") + Limbs.Head(u, "upper_arm.R")) * 0.5f;
        Vector3 shR = Limbs.Head(u, "upper_arm.R");
        float liftR = ScreenPlane.Lift(u, shR - chest);
        Vector3 lobAt = shR + ScreenPlane.Mirrored(u, -1f, 0.46f, -0.04f + liftR)
            + (ScreenPlane.Toward(u) * 0.14f);
        Limbs.Reach(u, ".R", lobAt, ScreenPlane.Mirrored(u, -1f, 0.64f, -0.40f));
        Hands.Curl(u, "hand.R", 44f);

        Vector3 shL = Limbs.Head(u, "upper_arm.L");
        float liftL = ScreenPlane.Lift(u, shL - chest);
        Vector3 lowAt = shL + ScreenPlane.Mirrored(u, 1f, 0.42f, -0.32f + liftL)
            + (ScreenPlane.Toward(u) * 0.14f);
        Limbs.Reach(u, ".L", lowAt, ScreenPlane.Mirrored(u, 1f, 0.56f, -0.30f));
        Hands.Curl(u, "hand.L", 60f);
    }

    /// <summary>Attaches chitinous torso, skirt, limb plates, elite shoulder caps, and champion cloak.</summary>
    private static void SpitterBodyAndHead(UnitBuild u, bool elite, bool champion)
    {
        u.With(
            new Breastplate { Plate = MaterialSlot.Armor, Trim = MaterialSlot.Plate, Width = 1.24f,
                Keel = null, Plackart = elite ? MaterialSlot.Plate : null },
            new ScallopedSkirt { Hem = 0.46f, Apron = 0.64f, Flare = champion ? 1.36f : 1.16f,
                Belt = MaterialSlot.Bone, Cloth = MaterialSlot.Cloth, Buckle = MaterialSlot.Energy },
            new LimbPlate { Bone = "forearm.L", Span = new(0.14f, 0.84f), Radii = new(0.066f, 0.054f),
                Plate = MaterialSlot.Armor, Rim = MaterialSlot.Bone },
            new LimbPlate { Bone = "shin.L", Span = new(0.12f, 0.88f), Radii = new(0.078f, 0.062f),
                Plate = elite ? MaterialSlot.Plate : MaterialSlot.Armor, Rim = MaterialSlot.Bone });

        if (elite)
        {
            u.With(
                new DomePauldrons { Offset = new(0.035f, -0.025f, 0f), Plate = MaterialSlot.Plate, Size = 0.96f },
                new LimbPlate { Bone = "thigh.L", Span = new(0.18f, 0.84f), Radii = new(0.094f, 0.076f),
                    Plate = MaterialSlot.Plate, Rim = MaterialSlot.Bone });
        }
        if (champion)
        {
            u.With(new Cape { Cloth = MaterialSlot.Cloth, Trim = MaterialSlot.Trim, Collar = false,
                Hem = 0.30f, Torn = true, Flare = 1.56f });
        }
        SpitterSkull(u, elite, champion);
    }

    /// <summary>Mounts the forward-jutting skull, bone skullcap, burning eyes, and fanged acid maw.</summary>
    private static void SpitterSkull(UnitBuild u, bool elite, bool champion)
    {
        // Forward-jutting low predator head clear below the dorsal venom sac hump.
        Matrix4x4 head = ViewerFrame.On(u, "head", new Vector3(0f, 1.56f, 0.14f));
        u.Rigid("head", Ball(MaterialSlot.Hide, 0.145f, 0.135f, 0.155f, 12, 8), head);
        u.Rigid("head", Dome(MaterialSlot.Plate, 0.150f, 0.088f, 6), At(0f, 0.068f, -0.005f) * head);
        u.Rigid("head", Box(MaterialSlot.Abyss, 0.17f, 0.068f, 0.08f, 0.008f), At(0f, 0.045f, 0.105f) * head);
        Vector2[] brow = [V(-0.15f, 0f), V(-0.11f, 0.09f), V(0f, 0.12f), V(0.11f, 0.09f), V(0.15f, 0f),
            V(0.06f, 0.015f), V(0f, -0.01f), V(-0.06f, 0.015f)];
        u.Rigid("head", Slab(MaterialSlot.Plate, 0.14f, 0.016f, brow), Rot(12f) * At(0f, 0.082f, 0.06f) * head);

        Vector3 eyeAt = Vector3.Transform(new Vector3(0f, 0.048f, 0.150f), head);
        Vector3 eyeDir = Vector3.Normalize(Vector3.TransformNormal(Vector3.UnitZ, head));
        u.Face("head", eyeAt, eyeDir, Faces.EnemyBlightSpitter(Vector3.Zero).Marks[0].Draw);

        u.Rigid("head", Box(MaterialSlot.Abyss, 0.13f, 0.095f, 0.09f, 0.01f), At(0f, -0.048f, 0.105f) * head);
        u.Rigid("head", Ball(MaterialSlot.Energy, 0.040f, 0.032f, 0.036f, 8, 5),
            At(0f, -0.055f, 0.135f) * head);
        Symmetry.Pair(u, "head", Spike(MaterialSlot.Bone, 0.020f, 0.075f, 4).Moved(Rot(140f, 0f, -12f)),
            At(0.056f, -0.012f, 0.145f), head);
        Symmetry.Pair(u, "head", Spike(MaterialSlot.Bone, 0.018f, 0.065f, 4).Moved(Rot(38f, 0f, 10f)),
            At(0.050f, -0.092f, 0.145f), head);
        SpitterHorns(u, head, elite, champion);
    }

    /// <summary>Adds tier-scaled brow and crown horns onto the plated spitter skullcap.</summary>
    private static void SpitterHorns(UnitBuild u, Matrix4x4 head, bool elite, bool champion)
    {
        if (elite)
        {
            Symmetry.Pair(u, "head", Spike(MaterialSlot.Bone, 0.028f, champion ? 0.22f : 0.16f, 5)
                .Moved(Rot(-10f, 0f, -26f)), At(0.092f, 0.145f, 0.042f), head);
        }
        if (champion)
        {
            u.Rigid("head", Spike(MaterialSlot.Bone, 0.030f, 0.20f, 5).Moved(Rot(-14f)),
                At(0f, 0.162f, 0.042f) * head);
        }
    }

    /// <summary>Builds the hunched dorsal glowing toxic venom bladder and tier-scaled flank sacs/spines.</summary>
    private static void SpitterAcidSac(UnitBuild u, bool elite, bool champion)
    {
        float s = champion ? 1.24f : elite ? 1.12f : 1f;
        // Hunched dorsal venom hump slung over spine.002 behind the carapace collar (never a head afro).
        Matrix4x4 sacAt = ViewerFrame.On(u, "spine.002", new Vector3(0f, 1.46f, -0.28f), behind: 0.18f);
        u.Rigid("spine.002", Ball(MaterialSlot.Hide, 0.30f * s, 0.22f * s, 0.24f * s, 14, 8),
            At(0f, -0.05f, 0.02f) * sacAt);
        u.Rigid("spine.002", Ball(MaterialSlot.Energy, 0.26f * s, 0.25f * s, 0.22f * s, 14, 8),
            At(0f, 0.08f, 0f) * sacAt);
        // Clean dark carapace collar parting the hunched back sac from the jutting head.
        u.Rigid("spine.003", Box(MaterialSlot.Armor, 0.34f, 0.12f, 0.18f, 0.02f),
            ViewerFrame.On(u, "spine.003", new Vector3(0f, 1.44f, -0.06f)));

        if (!elite) return;
        Symmetry.Pair(u, "spine.002", Ball(MaterialSlot.Hide, 0.13f * s, 0.11f * s, 0.11f * s, 10, 6),
            At(0.28f * s, -0.02f, 0.04f), sacAt);
        Symmetry.Pair(u, "spine.002", Ball(MaterialSlot.Energy, 0.115f * s, 0.125f * s, 0.105f * s, 10, 6),
            At(0.29f * s, 0.05f, 0.04f), sacAt);

        if (!champion) return;
        Symmetry.Pair(u, "spine.002", Ball(MaterialSlot.Energy, 0.13f, 0.14f, 0.12f, 10, 6),
            At(0.20f, 0.28f, -0.02f), sacAt);
        Symmetry.Pair(u, "spine.002", Spike(MaterialSlot.Bone, 0.032f, 0.28f, 5).Moved(Rot(0f, 0f, -24f)),
            At(0.16f, 0.32f, -0.04f), sacAt);
        u.Rigid("spine.002", Spike(MaterialSlot.Bone, 0.036f, 0.32f, 5), At(0f, 0.34f, -0.04f) * sacAt);
    }

    /// <summary>Adds bone claws to both hands and a glowing corrosive acid glob in the right claw.</summary>
    private static void SpitterClawsAndGlob(UnitBuild u, bool elite, bool champion)
    {
        foreach (string hand in new[] { "hand.L", "hand.R" })
        {
            Matrix4x4 palm = u.Rig.Place(hand, 0.85f, new Vector3(0f, 0.03f, 0.02f));
            foreach (float x in new[] { -0.030f, 0f, 0.030f })
            {
                u.Rigid(hand, Tube(MaterialSlot.Bone,
                    [new(x, -0.01f, 0f), new(x * 1.1f, 0.06f, 0.035f), new(x * 0.6f, 0.13f, 0.015f)],
                    [0.020f, 0.016f, 0.007f], 6), palm);
            }
        }
        float globR = champion ? 0.105f : elite ? 0.092f : 0.080f;
        Matrix4x4 globAt = u.Rig.Place("hand.R", 1.0f, new Vector3(0f, 0.15f, 0.06f));
        u.Rigid("hand.R", Ball(MaterialSlot.Energy, globR, 10), globAt);
    }
}
