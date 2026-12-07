using System.Numerics;
using AstralBreach.Art.Units.Profile;
using PixelForge.Palette;
using PixelForge.Sdf;
using PixelForge.Shading;
using static Kit;

/// <summary>
/// Flesh Abomination (<c>mythic_flesh_abomination</c>): a hulking stitched Arch-Lich Court necromantic tank on
/// <c>Ual</c>. Features a broad asymmetrical stitched-corpse torso bound with chunky iron staples and protruding
/// ribs, glowing toxic-green blight-pustules bulging across the shoulders, a massive jagged bone-and-iron butcher
/// cleaver in its right hand, and an iron shackle gauntlet on its left arm. Elite swells the glowing shoulder
/// pustules with bone spikes, rivets a heavy iron belly-cage, upgrades to a massive spiked bone-cleaver, and mounts
/// an iron-shackled buckler on the left arm; Champion erupts a towering dorsal iron-and-bone gallows rack dripping
/// glowing blight sacs, a jaw-bolted iron helm crest, and a blazing necrotic great-cleaver.
/// </summary>
public static partial class Designs
{
    private static UnitBuild MythicFleshAbomination(Tier tier)
    {
        bool elite = tier >= Tier.Elite, champion = tier == Tier.Champion;
        float girth = elite ? 1.12f : 1f;
        var blightRamp = new RampStyle(4, 0.26f, 0.05f, 8f, 1.25f);
        var u = new UnitBuild(Ual, UnitFaction.Ossuary)
            .Standing("Sword_Idle", 0.3f)
            .Body(["head"], ("M_Main", MaterialSlot.Skin), ("M_Joints", MaterialSlot.Hide))
            .Paint(MaterialSlot.Gunmetal, ["forearm.L", .. Hands.Of("hand.L"), .. Hands.Of("hand.R")])
            .Paint(MaterialSlot.Cloth, "thigh.L", "thigh.R")
            .Bones(1.32f * girth, 1f, "spine.001", "spine.002", "spine.003", "hips")
            .Bones(1.14f, 1.56f, "shoulder.L", "shoulder.R")
            .Bones(1.30f * girth, 1.02f, "upper_arm.L", "upper_arm.R", "forearm.L", "forearm.R")
            .Bones(1.24f, 1.24f, [.. Hands.Of("hand.L"), .. Hands.Of("hand.R")])
            .Bones(1.32f * girth, 1f, "thigh.L", "thigh.R", "shin.L", "shin.R")
            .Style(MaterialSlot.Skin, TwoTone.Of("#86947c", 0.11f, 0.05f))
            .Style(MaterialSlot.Hide, TwoTone.Of("#524656", 0.10f, 0.04f))
            .Style(MaterialSlot.Cloth, TwoTone.Of("#2c2238", 0.10f, 0.04f))
            .Style(MaterialSlot.Gunmetal, TwoTone.Of("#4c4c58", 0.09f, 0.04f))
            .Style(MaterialSlot.Armor, TwoTone.Of("#64626e", 0.10f, 0.05f))
            .Style(MaterialSlot.Bone, TwoTone.Of("#e2d8be", 0.10f, 0.04f))
            .Style(MaterialSlot.Trim, TwoTone.Of("#7a5a42", 0.10f, 0.05f))
            .Style(MaterialSlot.Abyss, SurfaceStyle.Matte(Rgb.FromHex("#0c0a12")))
            .Style(MaterialSlot.Energy, new SurfaceStyle(
                PaletteRamp.Create(Rgb.FromHex("#66ff52"), blightRamp), 0f, 1f, true))
            .Glow(Rgb.FromHex("#66ff52"))
            .Backdropped(Rgb.FromHex("#141a24"))
            .Scaled(1.22f * tier.Size());

        TokenStance.Square(u, knees: 26f, headOn: true);
        PoseAbominationArms(u);
        AttachAbominationTorsoAndPustules(u, elite, champion);
        AttachAbominationHead(u, elite, champion);
        AttachAbominationWeapons(u, elite, champion);
        return u;
    }

    private static void PoseAbominationArms(UnitBuild u)
    {
        Posing.Mirror(u, ".R", "spine.003", "shoulder");
        Reach.Aim(u, "upper_arm.R", "shoulder.R", new Vector3(-0.56f, -0.74f, 0.24f));
        Reach.Aim(u, "forearm.R", "upper_arm.R", new Vector3(-0.36f, 0.16f, 0.90f));
        Reach.Aim(u, "upper_arm.L", "shoulder.L", new Vector3(0.54f, -0.76f, 0.22f));
        Reach.Aim(u, "forearm.L", "upper_arm.L", new Vector3(0.32f, 0.08f, 0.92f));
        Hands.Curl(u, "hand.L", 75f);
    }

    private static void AttachAbominationTorsoAndPustules(UnitBuild u, bool elite, bool champion)
    {
        // Hulking barrel corpse belly stitched diagonally with chunky dark iron staples and exposed ribs.
        Matrix4x4 chest = Symmetry.ChestFrame(u, 1.24f, 0.04f);
        float w = elite ? 0.42f : 0.37f;
        u.Rigid("spine.003", Ball(MaterialSlot.Skin, w * 0.62f, 0.32f, 0.28f, 12, 7), chest);
        u.Rigid("spine.003", Box(MaterialSlot.Abyss, 0.16f, 0.24f, 0.10f, 0.012f),
            At(-0.04f, 0.02f, 0.22f) * chest);
        foreach (float ry in new[] { 0.08f, 0f, -0.08f })
        {
            u.Rigid("spine.003", Box(MaterialSlot.Bone, 0.20f, 0.026f, 0.055f, 0.006f),
                Rot(0f, 0f, -10f) * At(-0.04f, ry, 0.255f) * chest);
        }
        // Chunky iron surgical staples clamping the stitched belly seam.
        foreach (float sy in new[] { 0.10f, 0.01f, -0.08f })
        {
            u.Rigid("spine.003", Box(MaterialSlot.Gunmetal, 0.095f, 0.028f, 0.048f, 0.006f),
                Rot(0f, 0f, 14f) * At(0.11f, sy, 0.235f) * chest);
        }

        // Bulging asymmetrical glowing blight-pustules and stitched bone/iron shoulder lumps.
        Matrix4x4 sh = Symmetry.ChestFrame(u, 1.48f, 0f);
        float pScale = champion ? 1.32f : elite ? 1.18f : 1f;
        u.Rigid("spine.003", Ball(MaterialSlot.Skin, 0.18f * pScale, 0.15f * pScale, 0.16f * pScale, 10, 6),
            At(0.28f, 0.04f, 0.02f) * sh);
        u.Rigid("spine.003", Ball(MaterialSlot.Energy, 0.115f * pScale, 0.110f * pScale, 0.115f * pScale, 10, 6),
            At(0.32f, 0.12f, 0.06f) * sh);
        u.Rigid("spine.003", Ball(MaterialSlot.Armor, 0.17f * pScale, 0.13f * pScale, 0.16f * pScale, 10, 6),
            At(-0.29f, 0.02f, 0.02f) * sh);
        u.Rigid("spine.003", Ball(MaterialSlot.Energy, 0.095f * pScale, 0.092f * pScale, 0.095f * pScale, 9, 5),
            At(-0.34f, 0.10f, 0.05f) * sh);

        u.With(
            new ScallopedSkirt { Cloth = MaterialSlot.Cloth, Belt = MaterialSlot.Gunmetal, Hem = 0.46f },
            new Greaves { Plate = MaterialSlot.Gunmetal, Trim = MaterialSlot.Armor, Knee = MaterialSlot.Bone, Sabatons = 1.24f });
        if (elite) AttachAbominationUpgrades(u, chest, sh, champion);
    }

    private static void AttachAbominationUpgrades(UnitBuild u, Matrix4x4 chest, Matrix4x4 sh, bool champion)
    {
        u.Rigid("spine.003", Box(MaterialSlot.Gunmetal, 0.34f, 0.055f, 0.30f, 0.012f), At(0f, -0.18f, 0.02f) * chest);
        Symmetry.Pair(u, "spine.003", Spike(MaterialSlot.Bone, 0.044f, 0.26f, 5)
            .Moved(Rot(-14f, 0f, -34f) * At(0.36f, 0.14f, -0.02f)), Id, sh);
        if (!champion) return;
        Matrix4x4 back = Symmetry.ChestFrame(u, 1.56f, -0.14f);
        Symmetry.Pair(u, "spine.003", [
            Tube(MaterialSlot.Gunmetal, [new(0.22f, -0.06f, 0f), new(0.36f, 0.26f, -0.02f), new(0.30f, 0.56f, 0f)],
                [0.048f, 0.042f, 0.034f], 7),
            Ball(MaterialSlot.Energy, 0.095f, 9).Moved(At(0.30f, 0.54f, 0.02f)),
        ], Id, back);
        u.Rigid("spine.003", Box(MaterialSlot.Gunmetal, 0.68f, 0.055f, 0.055f, 0.010f), At(0f, 0.44f, 0f) * back);
        u.Rigid("spine.003", Flame(MaterialSlot.Energy, new Vector3(0f, 0.46f, 0f),
            new Vector3(0f, 1f, 0.08f), Vector3.UnitZ, 0.32f, 0.088f), back);
    }

    private static void AttachAbominationHead(UnitBuild u, bool elite, bool champion)
    {
        Matrix4x4 head = ViewerFrame.On(u, "head", new Vector3(0f, 1.66f, 0.04f));
        // Brutal hunched stitched brute head with heavy iron jaw-clamps and glowing necrotic eyes.
        u.Rigid("head", Box(MaterialSlot.Skin, 0.23f, 0.21f, 0.21f, 0.042f), head);
        u.Rigid("head", Box(MaterialSlot.Abyss, 0.175f, 0.062f, 0.075f, 0.010f), At(0f, 0.024f, 0.095f) * head);
        u.Rigid("head", Box(MaterialSlot.Gunmetal, 0.24f, 0.042f, 0.11f, 0.010f), At(0f, -0.072f, 0.075f) * head);
        u.Rigid("head", Box(MaterialSlot.Bone, 0.16f, 0.036f, 0.08f, 0.008f), At(0f, 0.068f, 0.088f) * head);

        Matrix4x4 eyeAt = At(0f, 0.026f, 0.136f) * head;
        u.With(Faces.NecroticEyes(eyeAt.Translation) with { Seat = Seat.On("head") });

        if (elite)
        {
            Symmetry.Pair(u, "head", Spike(MaterialSlot.Gunmetal, 0.026f, 0.14f, 5)
                .Moved(Rot(0f, 0f, -72f) * At(0.11f, 0.01f, 0f)), Id, head);
        }
        if (champion)
        {
            u.Rigid("head", Box(MaterialSlot.Gunmetal, 0.26f, 0.052f, 0.22f, 0.012f), At(0f, 0.11f, 0f) * head);
            Symmetry.Pair(u, "head", Spike(MaterialSlot.Bone, 0.032f, 0.20f, 5)
                .Moved(Rot(0f, 0f, -24f) * At(0.085f, 0.12f, 0.02f)), Id, head);
        }
    }

    private static void AttachAbominationWeapons(UnitBuild u, bool elite, bool champion)
    {
        // Massive jagged butcher bone-cleaver in right hand + heavy iron shackle gauntlet / buckler on left arm.
        u.With(
            new RiftCleaver
            {
                Hand = "hand.R",
                Point = new Vector3(-0.24f, 0.94f, 0.18f),
                Face = ScreenPlane.Toward(u),
                EdgeSide = -1f,
                Length = champion ? 0.72f : elite ? 0.60f : 0.50f,
                Width = champion ? 0.24f : elite ? 0.20f : 0.17f,
                Blade = MaterialSlot.Bone,
                Edge = champion ? MaterialSlot.Energy : MaterialSlot.Armor,
                Guard = MaterialSlot.Gunmetal,
                Haft = MaterialSlot.Trim,
                Reinforced = elite,
                Blazing = champion,
            },
            new Gauntlets
            {
                Sides = Sides.Left, Plate = MaterialSlot.Gunmetal, Trim = MaterialSlot.Bone,
                Size = champion ? 1.44f : elite ? 1.32f : 1.22f,
                Couter = MaterialSlot.Armor, ClosedCuff = true,
            });

        if (elite)
        {
            u.With(new RoundShield
            {
                Hand = "hand.L",
                Radius = champion ? 0.30f : 0.25f,
                Aim = new Vector3(0.84f, 0.08f, 0.54f),
                Board = MaterialSlot.Gunmetal,
                Metal = MaterialSlot.Bone,
                Seams = MaterialSlot.Hide,
            });
        }
    }
}
