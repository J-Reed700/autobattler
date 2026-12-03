using System.Numerics;
using AstralBreach.Art.Units.Profile;
using PixelForge.Palette;
using PixelForge.Sdf;
using PixelForge.Shading;
using static Kit;

/// <summary>
/// Scrapyard Sovereign (<c>boss_scrapyard_sovereign</c>): Act 1 Forge/Aegis Warlord Mech-King built on humanoid
/// <c>Ual</c> with a hulking welded rust-bronze and blackened-iron chassis, bold yellow/black hazard-stripe trim,
/// tattered oxblood tarp tabard, menacing iron furnace-visor helm crowned with a jagged welded rebar-and-gear iron
/// crown, a massive 6-barrel rotary scrap minigun cannon with molten-orange muzzles gripped on the right arm, a
/// brutal hydraulic junkyard magnet-crusher claw with a glowing orange coil on the left arm, and rugged rear turret
/// drop-chutes. Elite adds heavier welded hull armor, twin angled rear scrap exhaust stacks, beefier rotary barrels
/// and crusher claw; Champion adds a grand jagged welded iron-and-rebar warlord crown, a shoulder-mounted scrap
/// turret pod, roaring twin molten exhausts, a blazing chest furnace core, and a multi-panel oxblood war-cape.
/// </summary>
public static partial class Designs
{
    private static UnitBuild ScrapyardSovereign(Tier tier)
    {
        bool elite = tier >= Tier.Elite, champion = tier == Tier.Champion;
        float girth = elite ? 1.12f : 1f;
        var u = StyleScrapyardSovereign(new UnitBuild(Ual, UnitFaction.Forge))
            .Standing("Sword_Idle", 0.3f)
            .Body(["head", "spine.002", "spine.003"],
                ("M_Main", MaterialSlot.Gunmetal), ("M_Joints", MaterialSlot.Gunmetal))
            .Paint(MaterialSlot.Gunmetal, [.. Hands.Of("hand.L"), .. Hands.Of("hand.R"), "thigh.L", "thigh.R"])
            .Bones(1.36f * girth, 0.98f, "spine.001", "spine.002", "spine.003")
            .Bones(1.24f * girth, 1.04f, "upper_arm.L", "upper_arm.R", "forearm.L", "forearm.R")
            .Bones(1.28f * girth, 1.00f, "thigh.L", "thigh.R", "shin.L", "shin.R")
            .Bones(1.22f, 1.22f, "hand.L", "hand.R")
            .Bones(1.48f, 1.22f, [.. Hands.Digits("hand.L"), .. Hands.Digits("hand.R")])
            .Bone("neck", 1.1f, 0.36f)
            .Scaled(2.0f * tier.Size());
        AlignChest(u);
        TokenStance.Square(u, knees: 20f, headOn: true);
        ScrapyardPose(u);
        AttachScrapyardChassis(u, elite, champion);
        AttachScrapyardHelmAndCrown(u, elite, champion);
        AttachScrapyardDropChutes(u, elite, champion);
        AttachScrapyardArmsAndWeapons(u, elite, champion);
        AttachScrapyardLegsAndTarp(u, elite, champion);
        return u;
    }

    private static UnitBuild StyleScrapyardSovereign(UnitBuild u)
    {
        var molten = new RampStyle(4, 0.35f, 0.05f, 10f, 1.2f);
        return u
            .Style(MaterialSlot.Armor, SurfaceStyle.Satin(Rgb.FromHex("#8a5a3c")))
            .Style(MaterialSlot.Plate, SurfaceStyle.Satin(Rgb.FromHex("#6a6460")))
            .Style(MaterialSlot.Gunmetal, SurfaceStyle.Satin(Rgb.FromHex("#3e3a3a")))
            .Style(MaterialSlot.Trim, SurfaceStyle.Metal(Rgb.FromHex("#f0b440")))
            .Style(MaterialSlot.Gold, SurfaceStyle.Satin(Rgb.FromHex("#e0b040")))
            .Style(MaterialSlot.Cloth, SurfaceStyle.Matte(Rgb.FromHex("#7a2e1e")))
            .Style(MaterialSlot.Hide, SurfaceStyle.Satin(Rgb.FromHex("#4e3226")))
            .Style(MaterialSlot.Abyss, SurfaceStyle.Matte(Rgb.FromHex("#120e12")))
            .Style(MaterialSlot.Lava, new SurfaceStyle(PaletteRamp.Create(Rgb.FromHex("#df540c"), molten), 0f, 1f,
                true))
            .Style(MaterialSlot.Energy, Kit.Ember("#ff8a2a"))
            .Glow(Rgb.FromHex("#ff8a2a"))
            .Backdropped(Rgb.FromHex("#2a140c"));
    }

    private static void ScrapyardPose(UnitBuild u)
    {
        Posing.Mirror(u, ".R", "spine.003", "shoulder");
        Reach.Aim(u, "upper_arm.R", "shoulder.R", new Vector3(-0.48f, -0.82f, 0.22f));
        Reach.Aim(u, "forearm.R", "upper_arm.R", new Vector3(-0.42f, -0.06f, 0.90f));
        Reach.Aim(u, "upper_arm.L", "shoulder.L", new Vector3(0.60f, -0.78f, 0.16f));
        Reach.Aim(u, "forearm.L", "upper_arm.L", new Vector3(0.45f, -0.18f, 0.87f));
        Hands.Curl(u, "hand.L", 80f);
    }

    private static void AttachScrapyardChassis(UnitBuild u, bool elite, bool champion)
    {
        Matrix4x4 hull = ViewerFrame.On(u, "spine.002", new Vector3(0f, 1.29f, 0f), 0f);
        u.Rigid("spine.002", Box(MaterialSlot.Armor, 0.54f, 0.44f, 0.40f, 0.04f), hull);
        u.Rigid("spine.002", Box(MaterialSlot.Plate, 0.36f, 0.20f, 0.43f, 0.024f), At(0f, -0.04f, 0.02f) * hull);
        u.Rigid("spine.002", Box(MaterialSlot.Gunmetal, 0.32f, 0.14f, 0.32f, 0.02f), At(0f, -0.22f, 0f) * hull);

        // Bold yellow/black hazard-stripe belly girder clearly above the tabard waist.
        u.Rigid("spine.002", Box(MaterialSlot.Abyss, 0.48f, 0.092f, 0.44f, 0.008f), At(0f, -0.14f, 0.025f) * hull);
        foreach (float hx in new[] { -0.16f, -0.055f, 0.055f, 0.16f })
        {
            u.Rigid("spine.002", Box(MaterialSlot.Trim, 0.058f, 0.096f, 0.45f, 0.006f),
                Rot(0f, 0f, 32f) * At(hx, -0.14f, 0.027f) * hull);
        }

        AttachChestFurnace(u, hull, champion);
        AttachScrapyardShoulders(u, hull, elite);
    }

    private static void AttachChestFurnace(UnitBuild u, Matrix4x4 hull, bool champion)
    {
        Matrix4x4 furnace = At(0f, 0.085f, 0.21f) * hull;
        u.Rigid("spine.002", Box(MaterialSlot.Gunmetal, 0.28f, 0.19f, 0.06f, 0.014f), furnace);
        u.Rigid("spine.002", Box(MaterialSlot.Abyss, 0.23f, 0.14f, 0.07f, 0.008f), furnace);
        if (champion)
        {
            u.Rigid("spine.002", Box(MaterialSlot.Lava, 0.20f, 0.12f, 0.076f, 0.004f), furnace);
            foreach (float bx in new[] { -0.06f, 0f, 0.06f })
            {
                u.Rigid("spine.002", Box(MaterialSlot.Gunmetal, 0.024f, 0.15f, 0.086f, 0.004f),
                    At(bx, 0f, 0.004f) * furnace);
            }
            u.Rigid("spine.002", Box(MaterialSlot.Gold, 0.30f, 0.036f, 0.078f, 0.006f),
                At(0f, 0.095f, 0.006f) * furnace);
            u.Rigid("spine.002", Box(MaterialSlot.Gold, 0.30f, 0.036f, 0.078f, 0.006f),
                At(0f, -0.095f, 0.006f) * furnace);
        }
        else
        {
            u.Rigid("spine.002", Box(MaterialSlot.Lava, 0.17f, 0.044f, 0.074f, 0.004f), furnace);
            u.Rigid("spine.002", Box(MaterialSlot.Armor, 0.26f, 0.036f, 0.078f, 0.006f),
                At(0f, 0.07f, 0.005f) * furnace);
        }
    }

    private static void AttachScrapyardShoulders(UnitBuild u, Matrix4x4 hull, bool elite)
    {
        Matrix4x4 shFrame = ViewerFrame.On(u, "spine.003", new Vector3(0f, 1.50f, 0f), 0.02f);
        float pw = elite ? 0.25f : 0.21f, ph = elite ? 0.19f : 0.15f;
        Symmetry.Pair(u, "spine.003", Box(MaterialSlot.Armor, pw, ph, 0.26f, 0.024f),
            Rot(0f, 0f, -16f) * At(0.35f, 0f, 0f), shFrame);
        Symmetry.Pair(u, "spine.003", Box(MaterialSlot.Trim, pw + 0.015f, 0.038f, 0.27f, 0.008f),
            Rot(0f, 0f, -16f) * At(0.35f, -0.055f, 0f), shFrame);
        if (elite)
        {
            Symmetry.Pair(u, "spine.003", Box(MaterialSlot.Plate, 0.18f, 0.14f, 0.28f, 0.02f),
                Rot(0f, 0f, -24f) * At(0.43f, -0.06f, 0f), shFrame);
            Symmetry.Pair(u, "spine.003", Box(MaterialSlot.Plate, 0.14f, 0.26f, 0.36f, 0.022f),
                Rot(0f, 0f, -10f) * At(0.28f, 0.04f, 0f), hull);
        }
    }

    private static void AttachScrapyardHelmAndCrown(UnitBuild u, bool elite, bool champion)
    {
        Seat helmSeat = Seat.On("head").Resized(new Vector3(0f, 1.69f, 0f), 1.15f, new Vector3(0f, -0.02f, 0.01f));
        u.With(
            new Greathelm
            {
                Seat = helmSeat, Metal = MaterialSlot.Plate, Trim = MaterialSlot.Armor, Hem = MaterialSlot.Gunmetal,
                Flat = true, Dome = champion ? 0.40f : 0.70f, Drop = 0.92f, Brow = 0.008f,
                Ridge = false, Tee = false, Slit = MaterialSlot.Abyss, Visor = 0.038f,
                VisorSweep = 94f, Recess = MaterialSlot.Abyss,
            },
            Faces.ScrapyardVisor() with { Seat = helmSeat });
        AttachScrapyardCrown(u, champion);
    }

    private static void AttachScrapyardCrown(UnitBuild u, bool champion)
    {
        Matrix4x4 crown = ViewerFrame.On(u, "head", new Vector3(0f, champion ? 1.792f : 1.812f, 0f), -0.01f);
        u.Rigid("head", Cyl(champion ? MaterialSlot.Trim : MaterialSlot.Armor, champion ? 0.155f : 0.135f, 0.038f, 14,
            0.006f), crown);
        u.Rigid("head", Clockwork.Gear(MaterialSlot.Gunmetal, champion ? 0.14f : 0.10f, 5, 0.036f, 0.038f, 180f),
            At(0f, 0.022f, -0.01f) * crown);
        int spikes = champion ? 5 : 3;
        float spread = champion ? 0.135f : 0.088f;
        for (int i = 0; i < spikes; i++)
        {
            float t = (2f * i / (spikes - 1)) - 1f;
            float h = champion ? (0.21f - (0.048f * MathF.Abs(t))) : (0.115f - (0.03f * MathF.Abs(t)));
            float lean = t * (champion ? -28f : -18f);
            MaterialSlot rebar = (champion && i % 2 == 0) ? MaterialSlot.Gold : MaterialSlot.Gunmetal;
            u.Rigid("head", Spike(rebar, champion ? 0.032f : 0.026f, h, 5),
                Rot(0f, 0f, lean) * At(t * spread, 0.015f, 0.03f) * crown);
        }
        if (champion)
        {
            u.Rigid("head", Cyl(MaterialSlot.Gunmetal, 0.148f, 0.022f, 14, 0.004f), At(0f, 0.016f, 0f) * crown);
        }
    }

    private static void AttachScrapyardDropChutes(UnitBuild u, bool elite, bool champion)
    {
        Matrix4x4 back = ViewerFrame.On(u, "spine.003", new Vector3(0f, 1.40f, 0f), 0.24f);
        u.Rigid("spine.003", Box(MaterialSlot.Plate, 0.46f, 0.44f, 0.24f, 0.024f), back);
        u.Rigid("spine.003", Box(MaterialSlot.Trim, 0.48f, 0.052f, 0.25f, 0.008f), At(0f, 0.17f, 0f) * back);
        // Twin rugged rear turret drop-chute hoppers set clear outside the helm behind the shoulders.
        Symmetry.Pair(u, "spine.003", Box(MaterialSlot.Plate, 0.15f, 0.18f, 0.18f, 0.016f),
            Rot(0f, 0f, -18f) * At(0.26f, 0.20f, 0f), back);
        Symmetry.Pair(u, "spine.003", Box(MaterialSlot.Trim, 0.16f, 0.042f, 0.19f, 0.006f),
            Rot(0f, 0f, -18f) * At(0.28f, 0.27f, 0f), back);

        if (elite)
        {
            // Twin angled rear scrap exhaust stacks flaring symmetrically above the shoulders.
            foreach (float side in new[] { -1f, 1f })
            {
                Vector3[] stack =
                [
                    new(side * 0.16f, 0.16f, 0f),
                    new(side * 0.27f, 0.40f, -0.02f),
                    new(side * 0.35f, 0.56f, -0.04f),
                ];
                u.Rigid("spine.003", Tube(MaterialSlot.Gunmetal, stack, [0.058f, 0.052f, 0.068f], 10), back);
                u.Rigid("spine.003", Cyl(MaterialSlot.Trim, 0.066f, 0.036f, 10), At(stack[1]) * back);
                u.Rigid("spine.003", Cyl(MaterialSlot.Lava, 0.050f, 0.024f, 8),
                    At(stack[2] + new Vector3(0f, 0.018f, 0f)) * back);
                if (champion)
                {
                    u.Rigid("spine.003", Flame(MaterialSlot.Lava, stack[2], new Vector3(side * 0.20f, 1f, 0f),
                        new Vector3(side * 0.06f, 0f, 0f), 0.19f, 0.054f), back);
                }
            }
        }

        if (champion) AttachShoulderTurretPod(u);
    }

    private static void AttachShoulderTurretPod(UnitBuild u)
    {
        Matrix4x4 mount = ViewerFrame.On(u, "spine.003", new Vector3(0f, 1.63f, 0f), -0.01f);
        Matrix4x4 pod = At(0.40f, 0.18f, 0.03f) * mount;
        u.Rigid("spine.003", Box(MaterialSlot.Gunmetal, 0.14f, 0.24f, 0.12f, 0.012f), At(0.36f, 0.01f, -0.02f) * mount);
        u.Rigid("spine.003", Box(MaterialSlot.Armor, 0.24f, 0.18f, 0.24f, 0.018f), pod);
        u.Rigid("spine.003", Box(MaterialSlot.Trim, 0.25f, 0.045f, 0.25f, 0.006f), At(0f, -0.05f, 0f) * pod);
        u.Rigid("spine.003", Cyl(MaterialSlot.Lava, 0.040f, 0.03f, 8), Rot(90f, 0f, 0f) * At(0f, 0.05f, 0.12f) * pod);
        foreach (float bx in new[] { -0.05f, 0.05f })
        {
            u.Rigid("spine.003", Cyl(MaterialSlot.Gunmetal, 0.028f, 0.28f, 8),
                Rot(78f, -26f, 0f) * At(bx - 0.04f, -0.01f, 0.19f) * pod);
            u.Rigid("spine.003", Cyl(MaterialSlot.Lava, 0.022f, 0.024f, 8),
                Rot(78f, -26f, 0f) * At(bx - 0.095f, -0.038f, 0.32f) * pod);
        }
    }

    private static void AttachScrapyardArmsAndWeapons(UnitBuild u, bool elite, bool champion)
    {
        // Paired upper-arm and forearm armor plates (must pass .L so LimbPlate pairs cleanly onto both arms).
        u.With(
            new LimbPlate { Bone = "upper_arm.L", Span = new(0.16f, 0.82f), Radii = new(0.088f, 0.078f),
                Plate = MaterialSlot.Plate, Rim = MaterialSlot.Armor },
            new LimbPlate { Bone = "forearm.L", Span = new(0.14f, 0.78f), Radii = new(0.078f, 0.068f),
                Plate = MaterialSlot.Armor, Rim = MaterialSlot.Trim });
        AttachScrapyardMinigun(u, elite, champion);
        AttachScrapyardMagnetClaw(u, elite, champion);
    }

    private static void AttachScrapyardMinigun(UnitBuild u, bool elite, bool champion)
    {
        Vector3 aim = Vector3.Normalize(new Vector3(-0.46f, -0.08f, 0.88f));
        Matrix4x4 at = StanceSpace.TurnedToward(u, "hand.R", Hands.Grip(u, "hand.R", aim), Vector3.UnitY);
        float len = champion ? 0.56f : elite ? 0.50f : 0.44f;
        float spread = elite ? 0.068f : 0.058f;

        u.Rigid("hand.R", Cyl(MaterialSlot.Gunmetal, 0.022f, 0.16f, 8), At(0f, -0.02f, 0f) * at);
        u.Rigid("hand.R", Box(MaterialSlot.Armor, 0.18f, 0.24f, 0.20f, 0.02f), At(0f, 0.12f, 0.01f) * at);
        u.Rigid("hand.R", Box(MaterialSlot.Trim, 0.19f, 0.045f, 0.21f, 0.008f), At(0f, 0.15f, 0.01f) * at);
        u.Rigid("hand.R", Cyl(MaterialSlot.Plate, 0.115f, 0.09f, 12), At(0f, 0.25f, 0.01f) * at);

        float breech = 0.28f, muzzle = breech + len;
        for (int k = 0; k < 6; k++)
        {
            float a = MathF.Tau * k / 6f;
            Matrix4x4 off = At(spread * MathF.Cos(a), 0f, spread * MathF.Sin(a)) * at;
            u.Rigid("hand.R", Cyl(MaterialSlot.Gunmetal, elite ? 0.027f : 0.023f, len, 8),
                At(0f, (breech + muzzle) * 0.5f, 0.01f) * off);
            u.Rigid("hand.R", Cyl(MaterialSlot.Lava, 0.021f, 0.026f, 8), At(0f, muzzle + 0.004f, 0.01f) * off);
        }
        u.Rigid("hand.R", Cyl(elite ? MaterialSlot.Trim : MaterialSlot.Plate, spread + 0.036f, 0.052f, 12),
            At(0f, muzzle - 0.07f, 0.01f) * at);
    }

    private static void AttachScrapyardMagnetClaw(UnitBuild u, bool elite, bool champion)
    {
        float s = champion ? 1.22f : elite ? 1.12f : 1.0f;
        Vector3 elbow = u.Rig.Head[u.Rig["forearm.L"]], wrist = u.Rig.Tail[u.Rig["forearm.L"]];
        float armLen = Vector3.Distance(elbow, wrist);
        Matrix4x4 arm = BindFrame(elbow, Vector3.Normalize(wrist - elbow));
        u.Rigid("forearm.L", Cyl(MaterialSlot.Plate, 0.095f, armLen * 0.68f, 10), At(0f, armLen * 0.36f, 0f) * arm);
        u.Rigid("forearm.L", Cyl(MaterialSlot.Gunmetal, 0.028f, armLen * 0.88f, 8),
            At(0.088f, armLen * 0.46f, 0f) * arm);
        u.Rigid("forearm.L", Cyl(MaterialSlot.Gunmetal, 0.026f, armLen * 0.84f, 8),
            At(-0.082f, armLen * 0.46f, 0.02f) * arm);
        u.Rigid("forearm.L", Cyl(MaterialSlot.Armor, 0.105f, 0.075f, 10), At(0f, armLen * 0.82f, 0f) * arm);

        Vector3 aim = Vector3.Normalize(new Vector3(0.46f, -0.32f, 0.83f));
        Matrix4x4 fist = StanceSpace.TurnedToward(u, "hand.L", Hands.Grip(u, "hand.L", aim), Vector3.UnitZ);
        u.Rigid("hand.L", Box(MaterialSlot.Gunmetal, 0.21f * s, 0.20f * s, 0.20f * s, 0.026f),
            At(0f, 0.08f * s, 0f) * fist);
        u.Rigid("hand.L", Box(MaterialSlot.Armor, 0.225f * s, 0.11f * s, 0.215f * s, 0.020f),
            At(0f, 0.02f * s, 0f) * fist);
        u.Rigid("hand.L", Box(MaterialSlot.Trim, 0.232f * s, 0.036f * s, 0.222f * s, 0.008f),
            At(0f, 0.02f * s, 0f) * fist);

        // Glowing molten weld-coil core recessed in the outer gauntlet face.
        Matrix4x4 coil = At(0f, 0.09f * s, 0.105f * s) * fist;
        u.Rigid("hand.L", Box(MaterialSlot.Abyss, 0.125f * s, 0.085f * s, 0.032f, 0.006f), coil);
        u.Rigid("hand.L", Box(MaterialSlot.Lava, 0.095f * s, 0.056f * s, 0.038f, 0.004f), coil);
        u.Rigid("hand.L", Box(MaterialSlot.Gunmetal, 0.026f * s, 0.090f * s, 0.044f, 0.004f), coil);

        // Compact closed steel hydraulic crusher-jaw siege gauntlet.
        u.Rigid("hand.L", Box(MaterialSlot.Plate, 0.22f * s, 0.12f * s, 0.18f * s, 0.022f),
            At(0f, 0.21f * s, 0.01f * s) * fist);
        u.Rigid("hand.L", Box(MaterialSlot.Plate, 0.13f * s, 0.10f * s, 0.16f * s, 0.018f),
            At(-0.075f * s, 0.15f * s, 0.05f * s) * fist);
        foreach (float kx in new[] { -0.06f, 0f, 0.06f })
        {
            u.Rigid("hand.L", Box(elite ? MaterialSlot.Trim : MaterialSlot.Plate,
                0.046f * s, 0.055f * s, 0.11f * s, 0.008f),
                At(kx * s, 0.275f * s, 0.02f * s) * fist);
        }
    }

    private static void AttachScrapyardLegsAndTarp(UnitBuild u, bool elite, bool champion)
    {
        u.With(
            new Tabard
            {
                Top = 0.99f, Hem = 0.56f, Sweep = 64f, Depth = 0.96f,
                Cloth = MaterialSlot.Cloth, Trim = MaterialSlot.Trim, Belt = null, Star = false,
            },
            new BoxTassets
            {
                Plate = MaterialSlot.Armor, Edge = MaterialSlot.Trim, Belt = MaterialSlot.Gunmetal,
                Lames = elite ? 2 : 1,
            },
            new Greaves
            {
                Plate = MaterialSlot.Plate, Trim = MaterialSlot.Trim, Knee = MaterialSlot.Armor,
                Pointed = true, Sabatons = elite ? 1.32f : 1.15f,
            });
        if (champion)
        {
            u.With(new Cape
            {
                Cloth = MaterialSlot.Cloth, Trim = MaterialSlot.Trim, Collar = false, BackOffset = 0.08f,
                Sweep = 122f, Hem = 0.34f, Torn = false, Flare = 1.65f, Panels = 3,
            });
        }
    }

    private static Matrix4x4 BindFrame(Vector3 origin, Vector3 along)
    {
        Vector3 refZ = MathF.Abs(along.Z) > 0.85f ? Vector3.UnitX : Vector3.UnitZ;
        Vector3 front = Vector3.Normalize(refZ - (Vector3.Dot(refZ, along) * along));
        Vector3 side = Vector3.Cross(along, front);
        return new Matrix4x4(
            side.X, side.Y, side.Z, 0f,
            along.X, along.Y, along.Z, 0f,
            front.X, front.Y, front.Z, 0f,
            origin.X, origin.Y, origin.Z, 1f);
    }
}
