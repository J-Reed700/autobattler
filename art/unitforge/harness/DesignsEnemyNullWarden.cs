using System.Numerics;
using AstralBreach.Art.Units.Profile;
using PixelForge.Sdf;
using static Kit;

/// <summary>
/// Null Warden (<c>enemy_null_warden</c>): a heavy Null-Reaper Concord sentinel in matte obsidian-black and silver
/// plate with a horned obsidian greathelm pierced by burning crimson-violet eyes, a jagged anti-magic obsidian tower
/// shield rimmed in silver on the right arm, and a heavy crimson-edged iron null-axe gripped in the left hand. Elite
/// bulks up into a heavy dread-knight with a wide plackart cuirass, glowing crimson chest cross-rune, massive 3-lame
/// gothic spiked pauldrons, armored rerebraces and full gauntlets, a high gothic collar, wide box tassets, heavier
/// greaves, a tattered obsidian war-cape, a broadened jagged tower shield, and a long crimson-edged Null-Halberd;
/// Champion ascends into a colossal gothic Void-Dreadnought Sovereign with towering cathedral-winged fortress
/// pauldrons, blazing crimson void-core chest plates, a towering high collar, massive 3-lame tassets and heavy
/// sabatons, a wide silver-trimmed obsidian mantle, a spiked crimson-and-silver Null Halo-Crown, a fortified Fortress
/// Shield, and a colossal Void-Executioner's Great-Halberd.
/// </summary>
public static partial class Designs
{
    private static UnitBuild EnemyNullWarden(Tier tier)
    {
        bool elite = tier >= Tier.Elite, champion = tier == Tier.Champion;
        float waist = champion ? 1.24f : elite ? 1.18f : 1.12f;
        float chest = champion ? 1.38f : elite ? 1.30f : 1.20f;
        float spineLen = champion ? 1.24f : elite ? 1.18f : 1.10f;
        float shoulder = champion ? 1.32f : elite ? 1.26f : 1.16f;
        float arm = champion ? 1.32f : elite ? 1.24f : 1.16f;
        float armLen = champion ? 1.24f : elite ? 1.20f : 1.14f;
        float leg = champion ? 1.32f : elite ? 1.24f : 1.16f;
        float legLen = champion ? 1.28f : elite ? 1.22f : 1.14f;
        float hand = champion ? 1.30f : elite ? 1.26f : 1.18f;
        var u = NullReaperPalette(new UnitBuild(Ual, UnitFaction.Void))
            .Standing("Sword_Idle", 0.3f)
            .Body(["head"], ("M_Main", MaterialSlot.Gunmetal), ("M_Joints", MaterialSlot.Abyss))
            .Paint(MaterialSlot.Plate, [.. Hands.Of("hand.L"), .. Hands.Of("hand.R")])
            .Bone("spine.001", waist, spineLen)
            .Bones(chest, spineLen, "spine.002", "spine.003")
            .Bones(shoulder, shoulder, "shoulder.L", "shoulder.R")
            .Bones(arm, armLen, "upper_arm.L", "upper_arm.R", "forearm.L", "forearm.R")
            .Bones(leg, legLen, "thigh.L", "thigh.R", "shin.L", "shin.R")
            .Bones(hand, hand, "hand.L", "hand.R")
            .Bones(1.48f, 1.24f, [.. Hands.Digits("hand.L"), .. Hands.Digits("hand.R")])
            .Scaled((champion ? 1.44f : elite ? 1.32f : 1.14f) * tier.Size());

        u.Tilt("spine.001", -4f).Tilt("spine.002", -4f).Tilt("spine.003", -2f);
        ChestSquare.Level(u);
        AlignChest(u);
        TokenStance.Square(u, knees: 10f, headOn: true);
        NullWardenPose(u, elite, champion);
        AttachNullWardenArmor(u, elite, champion);
        AttachNullWardenShield(u, elite, champion);
        AttachNullWardenHalberd(u, elite, champion);
        return u;
    }

    private static void NullWardenPose(UnitBuild u, bool elite, bool champion)
    {
        Posing.Mirror(u, ".R", "spine.003", "shoulder");
        float outL = champion ? 0.68f : elite ? 0.64f : 0.60f;
        float outR = champion ? 0.50f : elite ? 0.48f : 0.46f;
        Reach.Aim(u, "upper_arm.R", "shoulder.R", new Vector3(-outR, -0.84f, 0.16f));
        Reach.Aim(u, "forearm.R", "upper_arm.R", new Vector3(-0.22f, -0.06f, 0.98f));
        Hands.Curl(u, "hand.R", 76f);
        Reach.Aim(u, "upper_arm.L", "shoulder.L", new Vector3(outL, -0.74f, 0.14f));
        Reach.Aim(u, "forearm.L", "upper_arm.L", new Vector3(0.78f, 0.08f, 0.62f));
    }

    private static void AttachNullWardenArmor(UnitBuild u, bool elite, bool champion)
    {
        u.With(
            new Greathelm
            {
                Metal = MaterialSlot.Armor, Trim = MaterialSlot.Trim,
                Brow = champion ? 0.016f : elite ? 0.010f : 0.005f,
                Flare = champion ? 0.10f : elite ? 0.07f : 0.04f,
                Tee = false, Visor = 0.032f, VisorSweep = 104f,
                Slit = MaterialSlot.Abyss, Glare = ("#ff2e7a", "#ffd6e8"), Squared = true,
            },
            new Breastplate
            {
                Plate = MaterialSlot.Armor, Trim = MaterialSlot.Trim, Keel = null,
                Width = champion ? 1.22f : elite ? 1.15f : 1.06f,
                BoldCollar = elite,
                Plackart = elite ? MaterialSlot.Gunmetal : null,
                PlackartTrim = elite,
            },
            new PlatePauldrons
            {
                Seat = Seat.On("shoulder.L"),
                Offset = champion ? new(0.044f, 0.016f, 0f) : elite ? new(0.030f, 0.010f, 0f) : new(0.014f, 0.004f, 0f),
                Plate = MaterialSlot.Armor, Trim = MaterialSlot.Trim,
                Lames = elite ? 2 : 1,
                Size = champion ? 1.20f : elite ? 1.10f : 0.98f,
                Tip = champion ? 30f : 34f,
            },
            new Gauntlets
            {
                Sides = elite ? Sides.Both : Sides.Left,
                Plate = MaterialSlot.Armor, Trim = MaterialSlot.Trim,
                Size = champion ? 1.20f : elite ? 1.13f : 1.02f,
                Couter = elite ? MaterialSlot.Trim : null,
                Banded = elite, ClosedCuff = true, HandPlate = false,
            },
            new BoxTassets
            {
                Plate = MaterialSlot.Armor, Edge = MaterialSlot.Trim, Belt = MaterialSlot.Gunmetal,
                Lames = champion ? 3 : elite ? 2 : 1,
                Width = champion ? 1.02f : elite ? 0.96f : 0.90f,
                Offset = champion ? 0.012f : elite ? 0.008f : 0.004f,
            },
            new Greaves
            {
                Plate = MaterialSlot.Armor, Trim = MaterialSlot.Trim,
                Knee = elite ? MaterialSlot.Trim : MaterialSlot.Plate,
                Pointed = true,
                Sabatons = champion ? 1.24f : elite ? 1.18f : 1.08f,
                Girth = champion ? 1.20f : elite ? 1.15f : 1.08f,
            });
        if (elite)
        {
            u.With(
                new LimbPlate
                {
                    Bone = "upper_arm.L",
                    Span = new(0.18f, 0.88f),
                    Radii = champion ? new(0.086f, 0.078f) : new(0.078f, 0.070f),
                    Plate = MaterialSlot.Armor, Rim = MaterialSlot.Trim,
                },
                new HighCollar
                {
                    Plate = MaterialSlot.Armor, Trim = MaterialSlot.Trim,
                    Height = champion ? 1.60f : 1.56f,
                    Flare = champion ? 1.10f : 1.06f,
                    Width = champion ? 1.06f : 1.02f,
                });
        }
        AttachNullWardenInsigniaAndCrown(u, elite, champion);
    }

    private static void AttachNullWardenInsigniaAndCrown(UnitBuild u, bool elite, bool champion)
    {
        Matrix4x4 chest = At(0.036f, 0f, 0f) * Symmetry.ChestFrame(u, champion ? 1.33f : elite ? 1.32f : 1.31f,
            champion ? 0.262f : elite ? 0.248f : 0.228f);
        u.Rigid("spine.003", Box(MaterialSlot.Energy, champion ? 0.040f : 0.032f,
            champion ? 0.165f : 0.135f, 0.032f, 0.005f), chest);
        if (elite)
        {
            u.Rigid("spine.003", Box(MaterialSlot.Energy, champion ? 0.150f : 0.120f,
                champion ? 0.038f : 0.030f, 0.032f, 0.005f), At(0f, 0.025f, 0f) * chest);
            Symmetry.Pair(u, "spine.003", Box(MaterialSlot.Trim, 0.072f, 0.024f, 0.030f, 0.005f)
                .Moved(Rot(0f, 0f, -14f)), At(champion ? 0.100f : 0.088f, 0.055f, -0.010f), chest);
            Matrix4x4 sh = Symmetry.ChestFrame(u, 1.54f, -0.02f);
            float sx = champion ? 0.32f : 0.29f;
            Symmetry.Pair(u, "spine.003", Spike(MaterialSlot.Trim, champion ? 0.040f : 0.034f,
                champion ? 0.24f : 0.16f, 6).Moved(Rot(0f, 0f, -24f)), At(sx, 0.08f, 0f), sh);
            if (!champion)
            {
                u.With(new Cape
                {
                    Cloth = MaterialSlot.Cloth, Trim = MaterialSlot.Trim,
                    Torn = true, Hem = 0.34f, Flare = 1.55f, BackOffset = 0.04f,
                });
            }
        }
        AttachNullWardenHornsAndHalo(u, elite, champion);
    }

    private static void AttachNullWardenHornsAndHalo(UnitBuild u, bool elite, bool champion)
    {
        Matrix4x4 head = ViewerFrame.On(u, "head", new Vector3(0f, 1.80f, 0f));
        float hs = champion ? 1.40f : elite ? 1.22f : 1f;
        Vector3[] horn =
        [
            new(0.088f, -0.02f, 0f), new(0.17f * hs, 0.04f * hs, 0f),
            new(0.22f * hs, 0.16f * hs, 0f), new(0.18f * hs, 0.29f * hs, 0f),
        ];
        Symmetry.Pair(u, "head", Tube(MaterialSlot.Plate, horn,
            champion ? [0.034f, 0.028f, 0.020f, 0.008f] : [0.028f, 0.024f, 0.018f, 0.008f], 7), Id, head);

        if (elite) u.With(new BladeCrest { Metal = MaterialSlot.Trim, Height = champion ? 0.22f : 0.18f });
        if (!champion) return;

        // Blazing void-core chest bezel + towering gothic cathedral shoulder buttresses + silver-trimmed mantle!
        Matrix4x4 chest = At(0.036f, 0f, 0f) * Symmetry.ChestFrame(u, 1.33f, 0.268f);
        u.Rigid("spine.003", Slab(MaterialSlot.Trim, 0.030f, 0.006f,
            V(0f, 0.100f), V(0.082f, 0f), V(0f, -0.100f), V(-0.082f, 0f)), chest);
        u.Rigid("spine.003", Ball(MaterialSlot.Energy, 0.048f, 10), At(0f, 0f, 0.016f) * chest);

        AttachSpikedIronHalo(u, new Vector3(0f, 1.84f, 0f), behind: 0.14f, radius: 0.25f,
            spikes: 9, spikeLen: 0.10f, innerCrimson: true);
        u.With(new Cape
        {
            Cloth = MaterialSlot.Cloth, Trim = MaterialSlot.Trim,
            Torn = false, Hem = 0.16f, HemHeight = 0.052f, Flare = 1.95f, BackOffset = 0.05f,
        });
        Matrix4x4 wingFrame = Symmetry.ChestFrame(u, 1.54f, -0.06f);
        Symmetry.Pair(u, "spine.003", Slab(MaterialSlot.Armor, 0.054f, 0.010f,
            V(0.17f, -0.02f), V(0.42f, 0.10f), V(0.49f, 0.40f), V(0.24f, 0.20f)), Id, wingFrame);
        Symmetry.Pair(u, "spine.003", Slab(MaterialSlot.Trim, 0.030f, 0.006f,
            V(0.19f, 0.16f), V(0.48f, 0.41f), V(0.51f, 0.35f), V(0.25f, 0.13f)), Id, wingFrame);
        Symmetry.Pair(u, "spine.003", Slab(MaterialSlot.Energy, 0.060f, 0.006f,
            V(0.24f, 0.05f), V(0.40f, 0.15f), V(0.43f, 0.31f), V(0.28f, 0.17f)), Id, wingFrame);
        Symmetry.Pair(u, "spine.003", Spike(MaterialSlot.Trim, 0.034f, 0.18f, 6)
            .Moved(Rot(0f, 0f, -46f)), At(0.40f, 0.17f, 0.02f), wingFrame);
    }

    private static void AttachNullWardenShield(UnitBuild u, bool elite, bool champion)
    {
        Vector3 grip = Vector3.Lerp(u.Rig.Head[u.Rig["hand.R"]], u.Rig.Head[u.Rig["f_middle.01.R"]], 0.5f);
        Vector3 face = Vector3.Normalize(new Vector3(-0.36f, 0f, 1f));
        float outShift = champion ? -0.07f : elite ? -0.055f : -0.04f;
        float dropY = champion ? -0.14f : elite ? -0.12f : -0.09f;
        Matrix4x4 sh = At(outShift, dropY, 0.08f) * LimbFrame.Square(u, "hand.R", grip, face, Vector3.UnitY);

        u.Rigid("hand.R", Box(MaterialSlot.Gunmetal, 0.10f, 0.15f, 0.09f, 0.014f), At(0.02f, -dropY, -0.042f) * sh);

        float w = champion ? 0.28f : elite ? 0.26f : 0.23f;
        float h = champion ? 0.54f : elite ? 0.49f : 0.44f;
        Vector2[] board =
        [
            V(0f, -h), V(w * 0.72f, -h * 0.78f), V(w, -h * 0.26f), V(w * 0.86f, 0f),
            V(w, h * 0.38f), V(w * 0.76f, h * 0.88f), V(w * 0.26f, h * 0.74f), V(0f, h),
            V(-w * 0.26f, h * 0.74f), V(-w * 0.76f, h * 0.88f), V(-w, h * 0.38f), V(-w * 0.86f, 0f),
            V(-w, -h * 0.26f), V(-w * 0.72f, -h * 0.78f),
        ];
        u.Rigid("hand.R", Slab(MaterialSlot.Gunmetal, 0.064f, 0.014f, board), sh);

        Vector2[] rim = [.. board.Select(p => p * 1.07f)];
        u.Rigid("hand.R", Slab(MaterialSlot.Trim, 0.036f, 0.008f, rim), At(0f, 0f, -0.018f) * sh);
        u.Rigid("hand.R", Box(MaterialSlot.Energy, 0.034f, h * 1.24f, 0.026f, 0.005f), At(0f, 0f, 0.034f) * sh);
        u.Rigid("hand.R", Box(MaterialSlot.Energy, w * 1.18f, 0.034f, 0.026f, 0.005f), At(0f, h * 0.18f, 0.034f) * sh);
        if (elite)
        {
            u.Rigid("hand.R", Slab(MaterialSlot.Plate, 0.034f, 0.006f,
                V(0f, 0.135f), V(0.10f, 0f), V(0f, -0.135f), V(-0.10f, 0f)), At(0f, h * 0.18f, 0.042f) * sh);
            u.Rigid("hand.R", Ball(MaterialSlot.Energy, 0.044f, 8), At(0f, h * 0.18f, 0.054f) * sh);
        }
        if (champion)
        {
            u.Rigid("hand.R", Box(MaterialSlot.Energy, w * 0.96f, 0.030f, 0.026f, 0.004f),
                At(0f, -h * 0.24f, 0.034f) * sh);
            u.Rigid("hand.R", Spike(MaterialSlot.Trim, 0.046f, 0.12f, 5), At(0f, h * 0.98f, 0f) * sh);
        }
    }

    private static void AttachNullWardenHalberd(UnitBuild u, bool elite, bool champion)
    {
        Vector3 aim = Vector3.Normalize(new Vector3(0.24f, 0.96f, 0.12f));
        Matrix4x4 fist = Hands.Grip(u, "hand.L", aim);
        float below = champion ? 0.86f : elite ? 0.80f : 0.72f;
        float above = champion ? 0.68f : elite ? 0.68f : 0.66f;
        float[] ys = [-below, -0.07f, -0.055f, 0.055f, 0.07f, above];
        float[] rs = [0.025f, 0.025f, 0.015f, 0.015f, 0.026f, 0.030f];
        u.Rigid("hand.L", Tube(MaterialSlot.Gunmetal, [.. ys.Select(y => new Vector3(0f, y, 0f))], rs, 8), fist);
        u.Rigid("hand.L", Spike(MaterialSlot.Trim, 0.030f, 0.13f, 6), Rot(0f, 0f, 180f) * At(0f, -below, 0f) * fist);
        if (elite)
        {
            foreach (float by in new[] { -0.34f, 0.28f, above - 0.18f })
            {
                u.Rigid("hand.L", Cyl(MaterialSlot.Trim, 0.038f, 0.044f, 8), At(0f, by, 0f) * fist);
            }
        }

        Matrix4x4 head = LimbFrame.Square(u, "hand.L", Vector3.Transform(new Vector3(0f, above, 0f), fist),
            ScreenPlane.Toward(u), aim);
        AttachNullWardenHalberdHead(u, head, elite, champion);
    }

    private static void AttachNullWardenHalberdHead(UnitBuild u, Matrix4x4 head, bool elite, bool champion)
    {
        float s = champion ? 1.46f : elite ? 1.24f : 1.04f;
        u.Rigid("hand.L", Cyl(MaterialSlot.Trim, 0.046f * (champion ? 1.2f : 1f), 0.11f, 8), head);
        u.Rigid("hand.L", Spike(MaterialSlot.Plate, 0.042f * s, 0.20f * s, 5), At(0f, 0.05f, 0f) * head);
        Vector2[] axe =
        [
            V(0.02f, 0.09f * s), V(0.28f * s, 0.24f * s), V(0.36f * s, 0.04f * s),
            V(0.34f * s, -0.14f * s), V(0.24f * s, -0.32f * s), V(0.02f, -0.16f * s),
        ];
        u.Rigid("hand.L", Slab(MaterialSlot.Bone, 0.024f, 0.006f, axe), head);
        Vector2[] edge =
        [
            V(0.25f * s, 0.22f * s), V(0.33f * s, 0.26f * s), V(0.42f * s, 0.04f * s),
            V(0.40f * s, -0.15f * s), V(0.29f * s, -0.36f * s), V(0.21f * s, -0.30f * s),
            V(0.31f * s, -0.13f * s), V(0.33f * s, 0.04f * s),
        ];
        u.Rigid("hand.L", Slab(MaterialSlot.Energy, 0.020f, 0.004f, edge), head);
        if (elite)
        {
            Vector2[] fluke = [V(-0.02f, 0.06f * s), V(-0.26f * s, 0.14f * s), V(-0.18f * s, -0.08f * s), V(-0.02f, -0.08f * s)];
            u.Rigid("hand.L", Slab(MaterialSlot.Plate, 0.022f, 0.005f, fluke), head);
        }
        if (champion)
        {
            Vector2[] flukeEdge = [V(-0.20f * s, 0.12f * s), V(-0.29f * s, 0.16f * s), V(-0.21f * s, -0.10f * s), V(-0.15f * s, -0.06f * s)];
            u.Rigid("hand.L", Slab(MaterialSlot.Energy, 0.018f, 0.004f, flukeEdge), head);
            u.Rigid("hand.L", Ball(MaterialSlot.Energy, 0.064f, 10), At(0f, 0.02f, 0.032f) * head);
        }
    }
}
