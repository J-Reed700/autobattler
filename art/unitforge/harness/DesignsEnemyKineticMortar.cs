using System.Numerics;
using AstralBreach.Art.Units.Profile;
using PixelForge.Palette;
using PixelForge.Sdf;
using PixelForge.Shading;
using static Kit;

/// <summary>
/// Kinetic Mortar (<c>enemy_kinetic_mortar</c>): an armored heavy Kinetic mobile bombardment trooper on
/// <c>Ual</c>. Distinct from <c>aegis_siege_mortar</c> by carrying a towering dorsal shoulder-mounted siege
/// mortar cannon braced by the raised left hand over the shoulder gantry while anchoring a beveled
/// crimson-and-steel mobile blast shield on the right arm. Elite widens the shield, adds a vented muzzle
/// brake, rotary shell hopper, and chest plackart; Champion upgrades to a twin-linked mortar battery,
/// swept helm crest, armored rear stabilizer strut, and pointed greaves.
/// </summary>
public static partial class Designs
{
    /// <summary>Builds the heavy Kinetic enemy Mortar trooper across its tier progression.</summary>
    private static UnitBuild EnemyKineticMortar(Tier tier)
    {
        bool elite = tier >= Tier.Elite, champion = tier == Tier.Champion;
        float girth = elite ? 1.12f : 1f;
        var u = new UnitBuild(Ual, UnitFaction.Kinetic)
            .Standing("Sword_Idle", 0.3f)
            .Body(["head"], ("M_Main", MaterialSlot.Cloth), ("M_Joints", MaterialSlot.Gunmetal))
            .Paint(MaterialSlot.Plate, ["forearm.L", "forearm.R", .. Hands.Of("hand.L"), .. Hands.Of("hand.R")])
            .Bones(1.08f * girth, 1f, "spine.001", "spine.002", "spine.003")
            .Bones(1.10f, 1.54f, "shoulder.L", "shoulder.R")
            .Bones(1.14f * girth, 1f, "upper_arm.L", "upper_arm.R", "forearm.L", "forearm.R")
            .Bones(1.20f * girth, 0.98f, "thigh.L", "thigh.R", "shin.L", "shin.R")
            .Bones(1.14f, 1.10f, "hand.L", "hand.R")
            .Bones(1.44f, 1.12f, [.. Hands.Digits("hand.L"), .. Hands.Digits("hand.R")])
            .Style(MaterialSlot.Cloth, SurfaceStyle.Matte(Rgb.FromHex("#343642")))
            .Style(MaterialSlot.Armor, TwoTone.Of("#a83a36", 0.10f, 0.05f))
            .Style(MaterialSlot.Plate, TwoTone.Of("#c2c6d0", 0.09f, 0.05f))
            .Style(MaterialSlot.Trim, TwoTone.Of("#ea9638", 0.08f, 0.05f))
            .Style(MaterialSlot.Gunmetal, TwoTone.Of("#464a56", 0.09f, 0.04f))
            .Style(MaterialSlot.Abyss, SurfaceStyle.Matte(Rgb.FromHex("#101218")))
            .Glow(Rgb.FromHex("#ff6a3a"))
            .Backdropped(Rgb.FromHex("#241214"))
            .Scaled(1.06f * tier.Size());

        ChestSquare.Level(u);
        TokenStance.Square(u, knees: 22f, headOn: true);
        PoseKineticMortar(u);
        AttachMortarArmorAndHelm(u, elite, champion);
        AttachShoulderMortar(u, elite, champion);
        AttachBlastShield(u, elite, champion);
        return u;
    }

    /// <summary>Poses left hand raised to grip the shoulder mortar mount and right arm bracing the shield.</summary>
    private static void PoseKineticMortar(UnitBuild u)
    {
        Posing.Mirror(u, ".R", "spine.003", "shoulder");
        Vector3 chest = (Limbs.Head(u, "upper_arm.L") + Limbs.Head(u, "upper_arm.R")) * 0.5f;
        Vector3 shL = Limbs.Head(u, "upper_arm.L"), shR = Limbs.Head(u, "upper_arm.R");
        float liftL = ScreenPlane.Lift(u, shL - chest), liftR = ScreenPlane.Lift(u, shR - chest);
        Vector3 triggerAt = shL + ScreenPlane.Mirrored(u, 1f, 0.50f, -0.14f + liftL)
            + (ScreenPlane.Toward(u) * 0.12f);
        Vector3 shieldAt = shR + ScreenPlane.Mirrored(u, -1f, 0.44f, -0.36f + liftR)
            + (ScreenPlane.Toward(u) * 0.24f);
        Limbs.Reach(u, ".L", triggerAt, ScreenPlane.Mirrored(u, 1f, 0.64f, -0.24f));
        Limbs.Reach(u, ".R", shieldAt, ScreenPlane.Mirrored(u, -1f, 0.58f, -0.36f));
        Hands.Curl(u, "hand.L", 65f);
        Hands.Curl(u, "hand.R", 70f);
    }

    /// <summary>Attaches heavy Kinetic armor, rangefinder greathelm, tassets, greaves, and crest.</summary>
    private static void AttachMortarArmorAndHelm(UnitBuild u, bool elite, bool champion)
    {
        u.With(
            new Greathelm
            {
                Metal = MaterialSlot.Armor, Trim = MaterialSlot.Trim, Hem = MaterialSlot.Gunmetal,
                Slit = MaterialSlot.Abyss, Recess = MaterialSlot.Abyss, Tee = false, Squared = true,
                Glare = ("#ff6a3a", "#fff2e6"), Visor = 0.034f, Brow = 0.008f, Dome = 0.86f, Flare = 0.14f,
            },
            new Breastplate { Plate = MaterialSlot.Armor, Trim = MaterialSlot.Trim, Width = 1.24f,
                Keel = null, Plackart = elite ? MaterialSlot.Gunmetal : null },
            new PlatePauldrons { Seat = Seat.On("shoulder.L"), Offset = new(0.085f, -0.035f, 0f),
                Plate = MaterialSlot.Armor, Trim = MaterialSlot.Trim,
                Lames = elite ? 3 : 2, Size = champion ? 1.02f : elite ? 0.96f : 0.90f, Tip = 34f, Droop = 42f },
            new Gauntlets { Sides = Sides.Left, Plate = MaterialSlot.Gunmetal, Trim = MaterialSlot.Trim, ClosedCuff = true, HandPlate = false },
            new BoxTassets { Plate = MaterialSlot.Plate, Edge = MaterialSlot.Trim, Lames = champion ? 3 : 2 },
            new Greaves { Plate = MaterialSlot.Plate, Trim = MaterialSlot.Trim, Knee = MaterialSlot.Armor,
                Pointed = champion, Sabatons = elite ? 1.18f : 1.06f });

        Matrix4x4 head = ViewerFrame.On(u, "head", new Vector3(0f, 1.71f, 0f));
        Symmetry.Pair(u, "head", Cyl(MaterialSlot.Trim, 0.036f, 0.055f, 10).Moved(Rot(0f, 0f, 90f)),
            At(0.135f, 0f, -0.01f), head);
        if (champion)
        {
            u.With(new VectorCrest { Metal = MaterialSlot.Armor, Edge = MaterialSlot.Trim, Height = 0.24f });
        }
    }

    /// <summary>Mounts the heavy back/shoulder siege mortar battery (twin-linked on Champion).</summary>
    private static void AttachShoulderMortar(UnitBuild u, bool elite, bool champion)
    {
        Matrix4x4 back = Symmetry.ChestFrame(u, 1.46f, -0.14f);
        u.Rigid("spine.003", Box(MaterialSlot.Gunmetal, 0.22f, 0.24f, 0.16f, 0.016f),
            At(0.06f, -0.06f, -0.04f) * back);
        u.Rigid("spine.003", Cyl(MaterialSlot.Armor, 0.095f, 0.16f, 10).Moved(Rot(0f, 0f, 90f)),
            At(-0.18f, -0.06f, -0.08f) * back);
        if (elite)
        {
            u.Rigid("spine.003", Cyl(MaterialSlot.Trim, 0.105f, 0.04f, 10).Moved(Rot(0f, 0f, 90f)),
                At(-0.18f, -0.06f, -0.08f) * back);
        }

        float[] offsets = champion ? new[] { 0.17f, 0.34f } : new[] { 0.22f };
        foreach (float ox in offsets)
        {
            AttachMortarBarrel(u, At(ox, 0.02f, -0.02f) * back, elite, champion);
        }
        Matrix4x4 leverGrip = Hands.Grip(u, "hand.L", new Vector3(-0.35f, 0.9f, -0.15f));
        u.Rigid("hand.L", Cyl(MaterialSlot.Gunmetal, 0.024f, 0.28f, 8), At(0f, 0.06f, 0f) * leverGrip);
        u.Rigid("hand.L", Cyl(MaterialSlot.Trim, 0.032f, 0.045f, 8), At(0f, 0.19f, 0f) * leverGrip);
    }

    /// <summary>Builds a single heavy siege mortar tube with recoil bands, vented brake, and glowing bore.</summary>
    private static void AttachMortarBarrel(UnitBuild u, Matrix4x4 mount, bool elite, bool champion)
    {
        float len = champion ? 0.86f : elite ? 0.78f : 0.68f;
        float rad = elite ? 0.082f : 0.074f;
        Matrix4x4 aim = Rot(28f, 0f, -24f) * mount;
        u.Rigid("spine.003", Cyl(MaterialSlot.Trim, rad * 1.32f, 0.07f, 10), aim);
        u.Rigid("spine.003", Tube(MaterialSlot.Gunmetal,
            [new(0f, 0f, 0f), new(0f, len * 0.78f, 0f), new(0f, len, 0f)],
            [rad, rad * 0.96f, rad * 1.28f], 12), aim);
        u.Rigid("spine.003", Cyl(MaterialSlot.Trim, rad * 1.12f, 0.045f, 12), At(0f, len * 0.38f, 0f) * aim);
        if (elite)
        {
            u.Rigid("spine.003", Cyl(MaterialSlot.Plate, rad * 1.26f, len * 0.22f, 12),
                At(0f, len * 0.68f, 0f) * aim);
        }
        u.Rigid("spine.003", Cyl(MaterialSlot.Energy, rad * 1.18f, 0.032f, 12), At(0f, len + 0.01f, 0f) * aim);
    }

    /// <summary>Builds the beveled crimson-and-steel Kinetic mobile blast shield braced on the right arm.</summary>
    private static void AttachBlastShield(UnitBuild u, bool elite, bool champion)
    {
        float h = champion ? 0.94f : elite ? 0.80f : 0.66f;
        float w = champion ? 0.50f : elite ? 0.43f : 0.35f;
        Matrix4x4 grip = StanceSpace.TurnedToward(u, "hand.R", Hands.Grip(u, "hand.R", Vector3.UnitY),
            new Vector3(-0.38f, 0f, 1f));
        Matrix4x4 board = At(0f, 0.04f, 0.08f) * grip;
        Vector2[] slab = [V(-w * 0.44f, -h * 0.48f), V(w * 0.44f, -h * 0.48f), V(w * 0.50f, -h * 0.10f),
            V(w * 0.46f, h * 0.42f), V(0f, h * 0.52f), V(-w * 0.46f, h * 0.42f), V(-w * 0.50f, -h * 0.10f)];
        u.Rigid("hand.R", Slab(MaterialSlot.Armor, 0.044f, 0.014f, slab), board);
        u.Rigid("hand.R", Box(MaterialSlot.Plate, w * 0.86f, 0.11f, 0.058f, 0.01f),
            At(0f, h * 0.28f, 0.01f) * board);
        u.Rigid("hand.R", Box(MaterialSlot.Trim, w * 0.74f, 0.055f, 0.064f, 0.008f),
            At(0f, 0.02f, 0.014f) * board);
        if (elite)
        {
            u.Rigid("hand.R", Box(MaterialSlot.Plate, w * 0.84f, 0.10f, 0.058f, 0.01f),
                At(0f, -h * 0.32f, 0.01f) * board);
        }
    }
}
