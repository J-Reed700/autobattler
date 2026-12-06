using System.Numerics;
using AstralBreach.Art.Units.Profile;
using PixelForge.Sdf;
using static Kit;

/// <summary>
/// Null Siphon (<c>enemy_null_siphon</c>): a hooded black-and-silver Null-Reaper Concord void-siphon mage on
/// <c>Ual</c>. Features a deep matte obsidian cowl trimmed in silver-white with piercing crimson-violet eyes burning
/// in shadow, flowing silver-hemmed dark robes, a forked obsidian-and-silver null-staff cradling a suspended
/// crimson-violet energy orb in the right hand, and a dark-cored siphon orb channeled in the left. Elite adds
/// obsidian shoulder pauldrons, chest armor, armored hood plating, a high flared collar, and a ringed twin-forked
/// null-staff; Champion sweeps a tattered silver-trimmed cloak, crowns the hood with a spiked silver-and-crimson
/// iron halo, and upgrades to a blazing triple-pronged singularity null-staff.
/// </summary>
public static partial class Designs
{
    private static UnitBuild EnemyNullSiphon(Tier tier)
    {
        bool elite = tier >= Tier.Elite, champion = tier == Tier.Champion;
        float girth = elite ? 1.08f : 1f;
        var u = NullReaperPalette(new UnitBuild(Ual, UnitFaction.Void))
            .Standing("Spell_Simple_Idle_Loop", 0.3f)
            .Body(["head"], ("M_Main", MaterialSlot.Cloth), ("M_Joints", MaterialSlot.Gunmetal))
            .Paint(MaterialSlot.Plate, [.. Hands.Of("hand.L"), .. Hands.Of("hand.R")])
            .Bones(0.90f * girth, 1.05f, "spine.001", "spine.002", "spine.003")
            .Bones(0.90f * girth, 1.02f, "upper_arm.L", "upper_arm.R", "forearm.L", "forearm.R")
            .Bones(0.92f * girth, 1.05f, "thigh.L", "thigh.R", "shin.L", "shin.R")
            .Scaled(1.04f * tier.Size());

        ChestSquare.Level(u);
        TokenStance.Square(u, knees: 16f, headOn: true);
        NullSiphonPose(u);
        AttachNullSiphonGarb(u, elite, champion);
        AttachNullSiphonStaffAndOrb(u, elite, champion);
        return u;
    }

    private static void NullSiphonPose(UnitBuild u)
    {
        Posing.Mirror(u, ".R", "spine.003", "shoulder");
        Vector3 chest = (Limbs.Head(u, "upper_arm.L") + Limbs.Head(u, "upper_arm.R")) / 2f;
        Limbs.Reach(u, ".R", chest + ScreenPlane.Mirrored(u, -1f, 0.40f, -0.04f) + (ScreenPlane.Toward(u) * 0.24f),
            ScreenPlane.Mirrored(u, -1f, 0.26f, -0.72f));
        Limbs.Reach(u, ".L", chest + ScreenPlane.Mirrored(u, 1f, 0.38f, -0.06f) + (ScreenPlane.Toward(u) * 0.26f),
            ScreenPlane.Mirrored(u, 1f, 0.26f, -0.72f));
        Hands.Curl(u, "hand.L", 44f);
    }

    private static void AttachNullSiphonGarb(UnitBuild u, bool elite, bool champion)
    {
        Seat hood = Seat.On("head").Resized(new Vector3(0f, 1.50f, 0f), elite ? 1.22f : 1.16f);
        u.With(
            new DeepCowl
            {
                Seat = hood, Cloth = MaterialSlot.Cloth, Shadow = MaterialSlot.Abyss,
                Rim = MaterialSlot.Armor, Band = MaterialSlot.Trim,
                Hem = MaterialSlot.Plate, Tail = elite ? 1.32f : 1.18f,
                Plating = elite ? MaterialSlot.Armor : null,
                MantleDepth = 0.90f, MantleWidth = 0.86f, MantleSweep = 240f,
            },
            Faces.NullCowlEyes() with { Seat = hood },
            new Robe
            {
                Top = 1.44f, Cloth = MaterialSlot.Cloth, Trim = MaterialSlot.Trim,
                Sash = MaterialSlot.Armor, Buckle = MaterialSlot.Energy,
            });

        if (elite)
        {
            u.With(
                new DomePauldrons { Seat = Seat.On("shoulder.L"), Plate = MaterialSlot.Armor, Size = 1.12f },
                new Cuirass { Plate = MaterialSlot.Armor, Trim = MaterialSlot.Trim, Belt = MaterialSlot.Gunmetal,
                    Width = 0.88f },
                new HighCollar
                {
                    Plate = MaterialSlot.Armor, Trim = MaterialSlot.Trim,
                    Height = champion ? 1.76f : 1.66f, Sweep = 150f, Flare = 1.22f, Width = 1.06f,
                });
        }
        if (!champion) return;
        u.With(new Cape
        {
            Cloth = MaterialSlot.Cloth, Trim = MaterialSlot.Trim, Collar = false,
            Hem = 0.16f, Torn = true, Flare = 1.74f,
        });
        AttachSpikedIronHalo(u, new Vector3(0f, 1.84f, 0f), behind: 0.10f, radius: 0.27f,
            spikes: 7, spikeLen: 0.15f, innerCrimson: true);
    }

    private static void AttachNullSiphonStaffAndOrb(UnitBuild u, bool elite, bool champion)
    {
        u.With(new PalmOrb
        {
            Hand = "hand.L",
            Radius = champion ? 0.096f : elite ? 0.080f : 0.066f,
            Offset = new Vector3(0f, 0.108f, 0.090f),
            Material = MaterialSlot.Energy,
            Ring = MaterialSlot.Trim,
        });

        // Tall forked obsidian-and-silver null-staff planted cleanly to the floor in hand.R.
        Vector3 aim = Vector3.Normalize(new Vector3(-0.14f, 1f, 0.10f));
        Matrix4x4 fist = Hands.Grip(u, "hand.R", aim);
        Matrix4x4.Invert(fist, out Matrix4x4 toFist);
        Vector3 grip = StanceSpace.Posed(u, "hand.R", fist.Translation);
        Vector3 foot = grip - (aim * (grip.Y / aim.Y));
        float Along(Vector3 stance) => Vector3.Transform(StanceSpace.Unposed(u, "hand.R", stance), toFist).Y;
        float below = Along(foot);
        float top = Along(foot + (aim * (champion ? 1.98f : elite ? 1.84f : 1.70f)));

        float[] ys = [below, -0.07f, -0.055f, 0.055f, 0.07f, top];
        float[] rs = [0.024f, 0.024f, 0.015f, 0.015f, 0.025f, 0.028f];
        u.Rigid("hand.R", Tube(MaterialSlot.Gunmetal, [.. ys.Select(y => new Vector3(0f, y, 0f))], rs, 8), fist);
        if (elite)
        {
            u.Rigid("hand.R", Cyl(MaterialSlot.Trim, 0.036f, 0.05f, 8), At(0f, top - 0.18f, 0f) * fist);
            u.Rigid("hand.R", Cyl(MaterialSlot.Trim, 0.034f, 0.05f, 8), At(0f, below + 0.24f, 0f) * fist);
        }

        Matrix4x4 head = LimbFrame.Square(u, "hand.R", Vector3.Transform(new Vector3(0f, top, 0f), fist),
            ScreenPlane.Toward(u), aim);
        AttachForkedNullHead(u, head, elite, champion);
    }

    private static void AttachForkedNullHead(UnitBuild u, Matrix4x4 head, bool elite, bool champion)
    {
        float s = champion ? 1.28f : elite ? 1.14f : 1f;
        u.Rigid("hand.R", Cyl(MaterialSlot.Trim, 0.044f * s, 0.065f, 8), head);
        // Forked silver tuning-prong tines cradling a suspended crimson-violet energy orb.
        Vector3[] tine =
        [
            new(0.036f, 0.02f, 0f), new(0.155f * s, 0.14f * s, 0f),
            new(0.165f * s, 0.30f * s, 0f), new(0.115f * s, 0.42f * s, 0f),
        ];
        Symmetry.Pair(u, "hand.R", Tube(MaterialSlot.Plate, tine, [0.026f, 0.024f, 0.020f, 0.010f], 7), Id, head);
        // Suspended glowing crimson-violet orb with pitch-black void heart.
        u.Rigid("hand.R", Ball(MaterialSlot.Energy, 0.082f * s, 12), At(0f, 0.23f * s, 0f) * head);
        u.Rigid("hand.R", Ball(MaterialSlot.Abyss, 0.052f * s, 10), At(0f, 0.23f * s, 0.048f * s) * head);
        if (elite)
        {
            u.Rigid("hand.R", Torus.Of(MaterialSlot.Crystal, 0.145f * s, 0.020f, 18, 6).Moved(Rot(90f)),
                At(0f, 0.23f * s, -0.01f) * head);
        }
        if (champion)
        {
            u.Rigid("hand.R", Spike(MaterialSlot.Plate, 0.032f, 0.22f, 5), At(0f, 0.36f * s, 0f) * head);
            Symmetry.Pair(u, "hand.R", Spike(MaterialSlot.Energy, 0.026f, 0.18f, 5).Moved(Rot(0f, 0f, -52f)),
                At(0.15f * s, 0.28f * s, 0f), head);
        }
    }
}
