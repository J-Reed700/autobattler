using System.Numerics;
using AstralBreach.Art.Units.Profile;
using PixelForge.Palette;
using PixelForge.Sdf;
using PixelForge.Shading;
using static Kit;

/// <summary>
/// Dragonspawn Ravager (<c>mythic_dragonspawn</c>): a heavy Dreadwyrm Brood draconic armored bruiser on <c>Ual</c>.
/// Features a sculpted horned reptilian dragon head with slanted fiery-gold eyes and fanged snout, obsidian-and-bronze
/// draconic plate armor, clawed draconic gauntlets, heavy fiery molten cleaver in the right hand, spiked draconic
/// buckler on the left arm, and a thick spiked draconic tail curving out behind the legs. Elite adds massive
/// obsidian-bronze spiked pauldrons, box tassets, a reinforced blazing cleaver, larger bronze-rimmed buckler, and
/// jaw-crest horns; Champion adds a molten-gold draconic war-crown and sweeping horns, a tattered volcanic-crimson
/// cape, blazing molten vents, and an oversized fiery cleaver.
/// </summary>
public static partial class Designs
{
    private static UnitBuild MythicDragonspawn(Tier tier)
    {
        bool elite = tier >= Tier.Elite, champion = tier == Tier.Champion;
        float girth = elite ? 1.10f : 1f;
        var fireRamp = new RampStyle(4, 0.30f, 0.06f, 16f, 1.26f);
        var u = new UnitBuild(Ual, UnitFaction.Forge)
            .Standing("Sword_Idle", 0.3f)
            .Body(["head"], ("M_Main", MaterialSlot.Hide), ("M_Joints", MaterialSlot.Gunmetal))
            .Paint(MaterialSlot.Armor, "thigh.L", "thigh.R", "shin.L", "shin.R", "upper_arm.L", "upper_arm.R",
                "forearm.L", "forearm.R")
            .Paint(MaterialSlot.Hide, [.. Hands.Of("hand.L"), .. Hands.Of("hand.R")])
            .Bones(1.18f * girth, 1f, "spine.001", "spine.002", "spine.003", "hips")
            .Bones(1.06f, 1.22f, "shoulder.L", "shoulder.R")
            .Bones(1.14f * girth, 1f, "upper_arm.L", "upper_arm.R", "forearm.L", "forearm.R")
            .Bones(1.10f, 1.10f, [.. Hands.Of("hand.L"), .. Hands.Of("hand.R")])
            .Bones(1.20f * girth, 1f, "thigh.L", "thigh.R", "shin.L", "shin.R")
            .Style(MaterialSlot.Hide, TwoTone.Of("#241b26", 0.09f, 0.04f))
            .Style(MaterialSlot.Armor, TwoTone.Of("#3b2834", 0.10f, 0.05f))
            .Style(MaterialSlot.Plate, TwoTone.Of("#7a4a36", 0.10f, 0.05f))
            .Style(MaterialSlot.Trim, TwoTone.Of("#d89a38", 0.10f, 0.05f))
            .Style(MaterialSlot.Cloth, TwoTone.Of("#7a2224", 0.10f, 0.04f))
            .Style(MaterialSlot.Gunmetal, TwoTone.Of("#4c4652", 0.08f, 0.04f))
            .Style(MaterialSlot.Bone, TwoTone.Of("#e2d4b8", 0.09f, 0.04f))
            .Style(MaterialSlot.Abyss, SurfaceStyle.Matte(Rgb.FromHex("#0e0812")))
            .Style(MaterialSlot.Energy, new SurfaceStyle(
                PaletteRamp.Create(Rgb.FromHex("#ff7a1a"), fireRamp), 0f, 1f, true))
            .Style(MaterialSlot.Lava, Ember("#ffd25a"))
            .Glow(Rgb.FromHex("#ff7a1a"))
            .Backdropped(Rgb.FromHex("#241010"))
            .Scaled(1.12f * tier.Size());

        TokenStance.Square(u, knees: 22f, headOn: true);
        PoseDragonspawnArms(u);
        AttachDragonspawnArmor(u, elite, champion);
        AttachDragonspawnHead(u, elite, champion);
        AttachDragonspawnWeaponsAndTail(u, elite, champion);
        return u;
    }

    private static void PoseDragonspawnArms(UnitBuild u)
    {
        Posing.Mirror(u, ".R", "spine.003", "shoulder");
        // Hang arms out beside the body so forearms don't aim straight at the camera and fists read clearly.
        Reach.Aim(u, "upper_arm.R", "shoulder.R", new Vector3(-0.56f, -0.78f, 0.16f));
        Reach.Aim(u, "forearm.R", "upper_arm.R", new Vector3(-0.62f, 0.22f, 0.54f));
        Reach.Aim(u, "upper_arm.L", "shoulder.L", new Vector3(0.48f, -0.80f, 0.20f));
        Reach.Aim(u, "forearm.L", "upper_arm.L", new Vector3(0.36f, 0.12f, 0.68f));
        Hands.Curl(u, "hand.L", 75f);
    }

    private static void AttachDragonspawnArmor(UnitBuild u, bool elite, bool champion)
    {
        u.With(
            new Breastplate
            {
                Plate = MaterialSlot.Armor, Trim = MaterialSlot.Trim,
                Keel = null, Plackart = elite ? MaterialSlot.Plate : null,
            },
            new DomePauldrons
            {
                Screen = true, Plate = MaterialSlot.Plate,
                Size = champion ? 1.38f : elite ? 1.24f : 1.08f,
            },
            new Greaves
            {
                Plate = MaterialSlot.Armor, Trim = MaterialSlot.Trim, Knee = MaterialSlot.Plate,
                Pointed = elite, Sabatons = elite ? 1.26f : 1.14f,
            });
        AttachDragonspawnClawedGauntlets(u, elite, champion);
        if (elite)
        {
            u.With(
                new BoxTassets { Plate = MaterialSlot.Armor, Edge = MaterialSlot.Trim, Lames = champion ? 3 : 2 },
                new SpikedPauldrons { Seat = Seat.On("shoulder.L"), Plate = MaterialSlot.Armor, Fittings = MaterialSlot.Bone });
        }
        if (champion) AttachDragonspawnChampionVents(u);
    }

    private static void AttachDragonspawnClawedGauntlets(UnitBuild u, bool elite, bool champion)
    {
        // Sleek tapered dark-obsidian vambraces + bronze trim bands + clawed draconic hands (no bulky stump cuffs).
        foreach (string side in new[] { ".R", ".L" })
        {
            string fore = "forearm" + side, hand = "hand" + side;
            int foreIdx = u.Rig[fore], handIdx = u.Rig[hand];
            Vector3 fHead = u.Rig.Head[foreIdx], fTail = u.Rig.Tail[foreIdx];
            Vector3 wrist = Vector3.Lerp(fHead, fTail, 0.88f);
            Vector3 elbow = Vector3.Lerp(fHead, fTail, 0.14f);
            Vector3 fDir = Vector3.Normalize(fTail - fHead);
            float girth = champion ? 1.08f : elite ? 1.04f : 1f;
            u.Rigid(fore, Tube(MaterialSlot.Armor,
                [elbow, Vector3.Lerp(fHead, fTail, 0.52f), wrist],
                [0.056f * girth, 0.052f * girth, 0.042f * girth], 9), Id);
            u.Rigid(fore, Tube(MaterialSlot.Trim,
                [Vector3.Lerp(fHead, fTail, 0.78f), wrist],
                [0.047f * girth, 0.044f * girth], 9), Id);
            if (elite)
            {
                Matrix4x4 elFrame = LimbFrame.Square(u, fore, elbow, ScreenPlane.Toward(u), fDir);
                float sx = side == ".R" ? -1f : 1f;
                u.Rigid(fore, Spike(MaterialSlot.Bone, 0.022f, 0.12f, 5),
                    Rot(0f, 0f, sx * -112f) * At(sx * 0.036f, 0.01f, -0.02f) * elFrame);
            }

            // Scaled draconic knuckle plate + sharp bone talons curling visibly over the grip.
            Vector3 hOrigin = Vector3.Lerp(u.Rig.Head[handIdx], u.Rig.Tail[handIdx], 0.55f);
            Matrix4x4 hFrame = LimbFrame.Square(u, hand, hOrigin, ScreenPlane.Toward(u), Vector3.UnitY);
            u.Rigid(hand, Box(MaterialSlot.Armor, 0.074f, 0.058f, 0.050f, 0.012f),
                At(0f, 0.008f, 0.016f) * hFrame);
            float sxHand = side == ".R" ? -1f : 1f;
            foreach (float dy in new[] { -0.024f, 0f, 0.024f })
            {
                u.Rigid(hand, Spike(MaterialSlot.Bone, 0.015f, champion ? 0.088f : 0.074f, 4),
                    Rot(68f, 0f, sxHand * 12f) * At(sxHand * 0.018f, dy, 0.036f) * hFrame);
            }
        }
    }

    private static void AttachDragonspawnChampionVents(UnitBuild u)
    {
        u.With(new Cape
        {
            Cloth = MaterialSlot.Cloth, Trim = MaterialSlot.Trim, Collar = false,
            Hem = 0.28f, Torn = true, Flare = 1.65f,
        });
        Matrix4x4 chest = Symmetry.ChestFrame(u, 1.46f, -0.10f);
        Symmetry.Pair(u, "spine.003", [
            Spike(MaterialSlot.Trim, 0.044f, 0.30f, 5).Moved(Rot(-18f, 0f, -38f) * At(0.28f, 0.06f, 0f)),
            Flame(MaterialSlot.Energy, new Vector3(0.32f, 0.10f, -0.02f),
                new Vector3(0.45f, 1f, -0.15f), Vector3.UnitZ, 0.28f, 0.066f),
        ], Id, chest);
    }

    private static void AttachDragonspawnHead(UnitBuild u, bool elite, bool champion)
    {
        float g = champion ? 1.13f : elite ? 1.08f : 1.03f;
        Matrix4x4 head = ViewerFrame.On(u, "head", new Vector3(0f, 1.72f, 0.02f));

        // Angular scaled Dragonborn / Dragonspawn skull (not a dome visor helmet).
        Vector2[] skullWedge =
        [
            V(-0.155f * g, 0.06f * g), V(-0.105f * g, 0.145f * g), V(0f, 0.165f * g),
            V(0.105f * g, 0.145f * g), V(0.155f * g, 0.06f * g), V(0.120f * g, -0.045f * g),
            V(0.078f * g, -0.090f * g), V(-0.078f * g, -0.090f * g), V(-0.120f * g, -0.045f * g),
        ];
        u.Rigid("head", Slab(MaterialSlot.Hide, 0.21f * g, 0.020f, skullWedge), head);

        // Fierce V-slanted draconic brow plates (dark bronze/crimson so glowing gold eyes pop) + swept cheek-spines.
        MaterialSlot browSlot = elite ? MaterialSlot.Plate : MaterialSlot.Armor;
        Symmetry.Pair(u, "head", [
            Slab(browSlot, 0.135f * g, 0.012f,
                V(0.012f * g, 0.068f * g), V(0.165f * g, 0.132f * g),
                V(0.178f * g, 0.065f * g), V(0.024f * g, 0.040f * g))
                .Moved(At(0f, 0.008f * g, 0.066f * g)),
            // Tapered swept-back reptilian jaw-frills & cheek-spikes (not boxy kabuto flaps).
            Spike(MaterialSlot.Armor, 0.040f * g, 0.155f * g, 5)
                .Moved(Rot(-14f, 0f, -68f) * At(0.125f * g, 0.015f * g, 0.01f)),
            Spike(MaterialSlot.Bone, 0.020f * g, (elite ? 0.145f : 0.105f) * g, 5)
                .Moved(Rot(-10f, 0f, -84f) * At(0.130f * g, -0.032f * g, 0.02f)),
        ], Id, head);

        // Deep dark orbital recess with fierce slanted glowing amber-gold reptile eyes.
        u.Rigid("head", Box(MaterialSlot.Abyss, 0.205f * g, 0.076f * g, 0.095f * g, 0.010f),
            At(0f, 0.030f * g, 0.112f * g) * head);
        Matrix4x4 eyeAt = At(0f, 0.032f * g, 0.162f * g) * head;
        u.With(Faces.DreadwyrmEyes(eyeAt.Translation, Vector3.TransformNormal(Vector3.UnitZ, head))
            with { Seat = Seat.On("head") });

        // Protruding dark-scaled tapered reptilian snout, deep ember maw, crisp white fangs, and pointed lower jaw.
        Vector2[] upperSnout =
        [
            V(-0.122f * g, -0.012f * g), V(-0.072f * g, 0.015f * g), V(0.072f * g, 0.015f * g),
            V(0.122f * g, -0.012f * g), V(0.095f * g, -0.056f * g), V(-0.095f * g, -0.056f * g),
        ];
        u.Rigid("head", Slab(MaterialSlot.Hide, 0.19f * g, 0.014f, upperSnout),
            At(0f, -0.014f * g, 0.130f * g) * head);
        u.Rigid("head", Box(MaterialSlot.Armor, 0.052f * g, 0.028f * g, 0.158f * g, 0.008f),
            Rot(10f, 0f, 0f) * At(0f, -0.006f * g, 0.158f * g) * head);
        Symmetry.Pair(u, "head", Ball(MaterialSlot.Abyss, 0.016f * g, 0.012f * g, 0.016f * g, 6, 4)
            .Moved(At(0.046f * g, -0.028f * g, 0.220f * g)), Id, head);

        u.Rigid("head", Box(MaterialSlot.Abyss, 0.155f * g, 0.090f * g, 0.135f * g, 0.010f),
            At(0f, -0.086f * g, 0.112f * g) * head);
        if (elite)
        {
            u.Rigid("head", Ball(MaterialSlot.Energy,
                (champion ? 0.056f : 0.044f) * g, 0.036f * g, 0.062f * g, 8, 5),
                At(0f, -0.088f * g, 0.148f * g) * head);
        }

        Vector2[] lowerJaw =
        [
            V(-0.104f * g, -0.116f * g), V(0.104f * g, -0.116f * g),
            V(0.062f * g, -0.170f * g), V(-0.062f * g, -0.170f * g),
        ];
        u.Rigid("head", Slab(MaterialSlot.Hide, 0.155f * g, 0.012f, lowerJaw),
            Rot(12f) * At(0f, 0f, 0.118f * g) * head);
        u.Rigid("head", Spike(MaterialSlot.Armor, 0.020f * g, 0.058f * g, 5).Moved(Rot(168f)),
            At(0f, -0.156f * g, 0.162f * g) * head);
        Symmetry.Pair(u, "head", [
            Spike(MaterialSlot.Bone, 0.020f * g, 0.076f * g, 5)
                .Moved(Rot(176f, 0f, -8f) * At(0.068f * g, -0.046f * g, 0.206f * g)),
            Spike(MaterialSlot.Bone, 0.016f * g, 0.062f * g, 5)
                .Moved(Rot(12f, 0f, 6f) * At(0.048f * g, -0.128f * g, 0.188f * g)),
        ], Id, head);

        // Swept draconic war-horns + tier-escalating jaw-crests and molten war-crown.
        float hornScale = champion ? 1.44f : elite ? 1.22f : 1f;
        Vector3[] horn = new Curve(
            new(0.082f * g, 0.085f * g, -0.01f), new(0.19f * hornScale, 0.17f * hornScale, -0.06f),
            new(0.26f * hornScale, 0.31f * hornScale, -0.11f), new(0.21f * hornScale, 0.42f * hornScale, -0.12f)).Path(5);
        Symmetry.Pair(u, "head", Tube(MaterialSlot.Bone, horn,
            [0.038f, 0.031f, 0.023f, 0.016f, 0.008f], 7), Id, head);

        if (elite)
        {
            Symmetry.Pair(u, "head", Spike(MaterialSlot.Trim, 0.026f, 0.18f, 5)
                .Moved(Rot(-8f, 0f, -60f) * At(0.13f * g, 0.04f, -0.01f)), Id, head);
        }
        if (champion)
        {
            Vector2[] warCrown = [V(-0.13f, 0f), V(-0.16f, 0.15f), V(-0.06f, 0.09f), V(0f, 0.28f),
                V(0.06f, 0.09f), V(0.16f, 0.15f), V(0.13f, 0f)];
            u.Rigid("head", Slab(MaterialSlot.Trim, 0.042f, 0.010f, warCrown),
                At(0f, 0.12f * g, 0.02f) * head);
            u.Rigid("head", Ball(MaterialSlot.Lava, 0.038f, 8), At(0f, 0.17f * g, 0.052f) * head);
        }
    }

    private static void AttachDragonspawnWeaponsAndTail(UnitBuild u, bool elite, bool champion)
    {
        // Heavy fiery molten cleaver in right hand + draconic buckler on left arm.
        u.With(
            new RiftCleaver
            {
                Hand = "hand.R",
                Point = new Vector3(-0.26f, 0.94f, 0.18f),
                Face = ScreenPlane.Toward(u),
                EdgeSide = -1f,
                Length = champion ? 0.68f : elite ? 0.56f : 0.46f,
                Width = champion ? 0.21f : elite ? 0.17f : 0.145f,
                Blade = MaterialSlot.Gunmetal,
                Edge = MaterialSlot.Energy,
                Guard = MaterialSlot.Trim,
                Haft = MaterialSlot.Plate,
                Reinforced = elite,
                Blazing = champion,
            },
            new RoundShield
            {
                Hand = "hand.L",
                Radius = champion ? 0.30f : elite ? 0.26f : 0.21f,
                Aim = new Vector3(0.84f, 0.08f, 0.54f),
                Board = MaterialSlot.Armor,
                Metal = champion ? MaterialSlot.Trim : MaterialSlot.Plate,
                Seams = MaterialSlot.Hide,
            });

        // Thick spiked draconic tail curving visibly out behind the hips to screen-right.
        float tailLen = champion ? 1.24f : elite ? 1.12f : 1f;
        Vector3[] tail = new Curve(
            new(0f, 0.92f, -0.10f), new(0.24f * tailLen, 0.72f, -0.26f),
            new(0.48f * tailLen, 0.48f, -0.20f), new(0.60f * tailLen, 0.62f, -0.10f)).Path(6);
        u.Rigid("hips", Tube(MaterialSlot.Armor, tail,
            [0.085f, 0.074f, 0.060f, 0.048f, 0.036f, 0.022f], 8), Id);
        u.Rigid("hips", Spike(MaterialSlot.Bone, 0.026f, 0.14f, 5), Rot(0f, 0f, -24f) * At(tail[3]));
        u.Rigid("hips", Spike(MaterialSlot.Trim, 0.030f, 0.16f, 5), Rot(0f, 0f, -12f) * At(tail[^1]));
    }
}
