using System.Numerics;
using AstralBreach.Art.Units.Profile;
using PixelForge.Palette;
using PixelForge.Sdf;
using PixelForge.Shading;
using static Kit;

/// <summary>
/// Forge Colossus (<c>forge_colossus</c>): a towering Act 2 Forge boss built as an industrial blackened-iron and
/// slate-steel furnace golem. A riveted iron boiler torso frames an open pouring crucible chest brimming with
/// molten lava that spills over its lip into iron hull rivulets, crowned by a riveted furnace helm with glowing
/// orange slit vents and three steel-banded industrial iron smokestacks trailing dark soot plumes. Heavy riveted
/// iron dome pauldrons frame piston-driven hydraulic iron arms in a powerhouse stance ending in massive
/// siege-foundry iron power-fists with glowing molten-lava furnace vents. Elite adds heavier riveted boiler plates,
/// taller steel-banded smokestacks, broader armored forearm pistons, and armored leg plates; Champion adds anvil
/// shoulder plates, gauntlet ram shields with blazing forearm furnace grates, and roaring flames atop all stacks.
/// </summary>
public static partial class Designs
{
    private static UnitBuild ForgeColossus(Tier tier)
    {
        bool elite = tier >= Tier.Elite, champion = tier == Tier.Champion;
        float girth = elite ? 1.09f : 1f;
        var u = new UnitBuild(Ual, UnitFaction.Forge)
            .Standing("Sword_Idle", 0.3f)
            .Body(["head"], ("M_Main", MaterialSlot.Gunmetal), ("M_Joints", MaterialSlot.Gunmetal))
            .Paint(MaterialSlot.Gunmetal, "upper_arm.L", "upper_arm.R")
            .Paint(MaterialSlot.Gunmetal, [.. Hands.Of("hand.L"), .. Hands.Of("hand.R")])
            .Bones(1.42f * girth, 0.96f, "spine.001", "spine.002", "spine.003")
            .Bones(1.22f * girth, 1.10f, "upper_arm.L", "upper_arm.R", "forearm.L", "forearm.R")
            .Bones(1.32f * girth, 0.98f, "thigh.L", "thigh.R", "shin.L", "shin.R")
            .Bones(1.20f, 1.20f, "hand.L", "hand.R")
            .Bone("neck", 1.1f, 0.38f)
            .Style(MaterialSlot.Armor, SurfaceStyle.Satin(Rgb.FromHex("#7c4e36")))
            .Style(MaterialSlot.Plate, SurfaceStyle.Satin(Rgb.FromHex("#5c6068")))
            .Style(MaterialSlot.Trim, SurfaceStyle.Satin(Rgb.FromHex("#9aa2ad")))
            .Style(MaterialSlot.Gunmetal, SurfaceStyle.Satin(Rgb.FromHex("#36383e")))
            .Style(MaterialSlot.Cloth, TwoTone.Of("#242228", 0.10f, 0.06f))
            .Style(MaterialSlot.Abyss, SurfaceStyle.Matte(Rgb.FromHex("#0d0a0c")))
            .Style(MaterialSlot.Lava, new SurfaceStyle(PaletteRamp.Create(Rgb.FromHex("#ff6a14"),
                new RampStyle(4, 0.25f, 0.08f, 10f, 1.2f)), 0f, 1f, true))
            .Style(MaterialSlot.Energy, Kit.Ember("#ff8a2a"))
            .Glow(Rgb.FromHex("#ff7a1a"))
            .Backdropped(Rgb.FromHex("#24120c"))
            .Scaled(tier.Size() * 1.48f);
        AlignChest(u);
        TokenStance.Square(u, knees: 20f, headOn: true);
        ForgeColossusPose(u);
        AttachForgeColossusKit(u, elite, champion);
        return u;
    }

    private static void ForgeColossusPose(UnitBuild u)
    {
        Vector3 chest = (Limbs.Head(u, "upper_arm.L") + Limbs.Head(u, "upper_arm.R")) * 0.5f;
        Vector3 toward = ScreenPlane.Toward(u);
        foreach (float side in new[] { 1f, -1f })
        {
            string arm = side > 0f ? ".L" : ".R";
            Vector3 shoulder = Limbs.Head(u, "upper_arm" + arm);
            float lift = ScreenPlane.Lift(u, shoulder - chest);
            Vector3 fist = shoulder + ScreenPlane.Mirrored(u, side, 0.36f, -0.34f + lift) + (toward * 0.16f);
            Limbs.Reach(u, arm, fist, ScreenPlane.Mirrored(u, side, 0.64f, -0.10f) - (toward * 0.18f));
            Vector3 fore = Vector3.Normalize(Limbs.Tail(u, "forearm" + arm) - Limbs.Head(u, "forearm" + arm));
            Limbs.Aim(u, "hand" + arm, Vector3.Normalize(fore + (toward * 0.14f)));
            Hands.Curl(u, "hand" + arm, 80f);
        }
    }

    private static void AttachForgeColossusKit(UnitBuild u, bool elite, bool champion)
    {
        Seat helmSeat = Seat.On("head").Then(At(0f, -0.05f, 0.01f));
        AttachForgeHelmAndStacks(u, helmSeat, elite, champion);
        AttachForgeCrucibleChest(u, elite);
        AttachForgePauldrons(u, elite, champion);
        AttachForgeLegs(u, elite);
        AttachForgePowerArms(u, elite, champion);
    }

    private static void AttachForgeHelmAndStacks(UnitBuild u, Seat helmSeat, bool elite, bool champion)
    {
        helmSeat.Rigid(u, Box(MaterialSlot.Plate, 0.24f, 0.23f, 0.25f, 0.024f), At(0f, 1.72f, 0f));
        helmSeat.Rigid(u, Box(MaterialSlot.Trim, 0.26f, 0.036f, 0.27f, 0.008f), At(0f, 1.79f, 0f));
        helmSeat.Rigid(u, Box(MaterialSlot.Gunmetal, 0.25f, 0.034f, 0.26f, 0.008f), At(0f, 1.63f, 0f));
        helmSeat.Rigid(u, Box(MaterialSlot.Abyss, 0.165f, 0.088f, 0.052f, 0.006f), At(0f, 1.715f, 0.118f));

        Vector3 visorAt = new(0f, 1.715f, 0.146f);
        helmSeat.Face(u, new FaceMark(visorAt, Vector3.UnitZ, Stamp.Mirrored(Stamp.Palette(), 0, ",")));
        u.With(Faces.FurnaceVisor(visorAt) with { Seat = helmSeat });

        float cH = champion ? 0.34f : elite ? 0.28f : 0.22f;
        Matrix4x4 centerStack = At(0f, 1.83f + (cH * 0.45f), -0.02f);
        AttachSmokestack(u, "head", helmSeat.Move * centerStack, 0.068f, cH, champion);

        Matrix4x4 stackFrame = Symmetry.ChestFrame(u, 1.56f, -0.09f);
        float sH = champion ? 0.42f : elite ? 0.34f : 0.26f;
        Matrix4x4 sideStack = Rot(0f, 0f, -8f) * At(0.28f, 0.14f + (sH * 0.42f), 0f);
        AttachSmokestackPair(u, stackFrame, sideStack, 0.060f, sH, champion);
    }

    private static void AttachSmokestack(
        UnitBuild u, string bone, Matrix4x4 at, float radius, float height, bool roaring)
    {
        u.Rigid(bone, Cyl(MaterialSlot.Gunmetal, radius, height, 10, 0.008f), at);
        u.Rigid(bone, Cyl(MaterialSlot.Trim, radius + 0.014f, 0.038f, 10, 0.006f),
            At(0f, height * 0.36f, 0f) * at);
        u.Rigid(bone, Cyl(MaterialSlot.Trim, radius + 0.012f, 0.034f, 10, 0.006f),
            At(0f, -height * 0.12f, 0f) * at);
        if (roaring)
        {
            u.Rigid(bone, Cyl(MaterialSlot.Lava, radius * 0.84f, 0.055f, 8, 0.006f),
                At(0f, (height * 0.5f) + 0.018f, 0f) * at);
            u.Rigid(bone, Spike(MaterialSlot.Lava, radius * 0.72f, 0.14f, 8),
                At(0f, (height * 0.5f) + 0.03f, 0f) * at);
        }
        else
        {
            u.Rigid(bone, Tube(MaterialSlot.Cloth,
                [new(0f, height * 0.44f, 0f), new(0f, (height * 0.5f) + 0.055f, -0.02f),
                    new(0.02f, (height * 0.5f) + 0.125f, -0.05f)],
                [radius * 0.85f, radius * 1.05f, radius * 0.46f], 8), at);
        }
    }

    private static void AttachSmokestackPair(
        UnitBuild u, Matrix4x4 frame, Matrix4x4 at, float radius, float height, bool roaring)
    {
        Symmetry.Pair(u, "spine.003", Cyl(MaterialSlot.Gunmetal, radius, height, 10, 0.008f), at, frame);
        Symmetry.Pair(u, "spine.003", Cyl(MaterialSlot.Trim, radius + 0.014f, 0.038f, 10, 0.006f),
            At(0f, height * 0.36f, 0f) * at, frame);
        Symmetry.Pair(u, "spine.003", Cyl(MaterialSlot.Trim, radius + 0.012f, 0.034f, 10, 0.006f),
            At(0f, -height * 0.12f, 0f) * at, frame);
        if (roaring)
        {
            Symmetry.Pair(u, "spine.003", Cyl(MaterialSlot.Lava, radius * 0.84f, 0.055f, 8, 0.006f),
                At(0f, (height * 0.5f) + 0.018f, 0f) * at, frame);
            Symmetry.Pair(u, "spine.003", Spike(MaterialSlot.Lava, radius * 0.72f, 0.15f, 8),
                At(0f, (height * 0.5f) + 0.03f, 0f) * at, frame);
        }
        else
        {
            Symmetry.Pair(u, "spine.003", Tube(MaterialSlot.Cloth,
                [new(0f, height * 0.44f, 0f), new(0.01f, (height * 0.5f) + 0.055f, -0.02f),
                    new(0.03f, (height * 0.5f) + 0.125f, -0.05f)],
                [radius * 0.84f, radius * 1.04f, radius * 0.44f], 8), at, frame);
        }
    }

    private static void AttachForgeCrucibleChest(UnitBuild u, bool elite)
    {
        Matrix4x4 chest = Symmetry.ChestFrame(u, 1.24f, 0.02f, "spine.002");
        float hullW = elite ? 0.54f : 0.48f;
        u.Rigid("spine.002", Box(MaterialSlot.Plate, hullW, 0.50f, 0.38f, 0.032f), chest);
        u.Rigid("spine.002", Box(MaterialSlot.Gunmetal, hullW + 0.02f, 0.08f, 0.40f, 0.014f),
            At(0f, -0.20f, 0f) * chest);
        u.Rigid("spine.002", Box(MaterialSlot.Trim, hullW + 0.02f, 0.044f, 0.39f, 0.008f),
            At(0f, 0.18f, 0f) * chest);
        Symmetry.Pair(u, "spine.002", Box(MaterialSlot.Trim, 0.044f, 0.36f, 0.036f, 0.006f),
            At(hullW * 0.38f, -0.02f, 0.185f), chest);

        if (elite)
        {
            Symmetry.Pair(u, "spine.002", Box(MaterialSlot.Plate, 0.14f, 0.34f, 0.36f, 0.022f),
                Rot(0f, 0f, -8f) * At(0.28f, -0.02f, 0f), chest);
            Symmetry.Pair(u, "spine.002", Box(MaterialSlot.Trim, 0.15f, 0.042f, 0.37f, 0.008f),
                Rot(0f, 0f, -8f) * At(0.28f, 0.06f, 0f), chest);
        }

        // Open pouring crucible cauldron centered on the chest, brimming with molten Lava.
        Matrix4x4 crucible = Rot(18f, 0f, 0f) * At(0f, 0.07f, 0.19f) * chest;
        Vector2[] pot =
        [
            V(0f, -0.11f), V(0.115f, -0.11f), V(0.155f, -0.03f), V(0.165f, 0.08f),
            V(0.185f, 0.105f), V(0.145f, 0.105f), V(0.130f, 0.02f), V(0f, 0.02f),
        ];
        u.Rigid("spine.002", Shape.Lathe(MaterialSlot.Gunmetal, pot, 16), crucible);
        u.Rigid("spine.002", Torus.Of(MaterialSlot.Trim, 0.168f, 0.020f, 18, 6), At(0f, 0.085f, 0f) * crucible);
        u.Rigid("spine.002", Slab(MaterialSlot.Lava, 0.048f, 0.008f, Polygons.Regular(14, 0.138f)).Moved(Rot(90f)),
            At(0f, 0.082f, 0f) * crucible);

        // Molten Lava spilling cleanly over the front crucible lip into vertical & flank hull rivulets.
        u.Rigid("spine.002", Tube(MaterialSlot.Lava,
            [new(0f, 0.13f, 0.32f), new(0f, 0.02f, 0.33f), new(0f, -0.12f, 0.24f), new(0f, -0.23f, 0.21f)],
            [0.040f, 0.040f, 0.032f, 0.024f], 8), chest);
        Symmetry.Pair(u, "spine.002", Tube(MaterialSlot.Lava,
            [new(0.08f, 0.12f, 0.30f), new(0.10f, -0.01f, 0.25f), new(0.12f, -0.21f, 0.21f)],
            [0.024f, 0.024f, 0.018f], 6), Id, chest);
    }

    private static void AttachForgePauldrons(UnitBuild u, bool elite, bool champion)
    {
        Matrix4x4 shoulder = Symmetry.ChestFrame(u, 1.50f, -0.02f);
        float s = elite ? 1.12f : 1f;
        Matrix4x4 seat = Matrix4x4.CreateScale(s) * Rot(0f, 0f, -18f) * At(elite ? 0.36f : 0.335f, 0f, 0f);
        Symmetry.Pair(u, "spine.003", Dome(MaterialSlot.Plate, 0.165f, 0.125f, seg: 16, lip: 0.024f), seat, shoulder);
        Symmetry.Pair(u, "spine.003", Shell(MaterialSlot.Trim, [V(0.166f, -0.02f), V(0.172f, 0.018f)],
            0.016f, 360f, null, 90f, 16), seat, shoulder);
        Symmetry.Pair(u, "spine.003", Box(MaterialSlot.Trim, 0.042f, 0.042f, 0.18f, 0.008f),
            At(0.08f, 0.04f, 0f) * seat, shoulder);

        if (!champion) return;
        Vector2[] anvil =
        [
            V(-0.09f, 0f), V(0.11f, 0f), V(0.08f, 0.06f), V(0.18f, 0.125f),
            V(0.15f, 0.158f), V(-0.12f, 0.158f), V(-0.14f, 0.12f), V(-0.07f, 0.06f),
        ];
        Symmetry.Pair(u, "spine.003", Slab(MaterialSlot.Plate, 0.17f, 0.016f, anvil),
            At(0.02f, 0.085f, 0f) * seat, shoulder);
        Symmetry.Pair(u, "spine.003", Box(MaterialSlot.Trim, 0.26f, 0.032f, 0.18f, 0.006f),
            At(0.02f, 0.22f, 0f) * seat, shoulder);
    }

    private static void AttachForgeLegs(UnitBuild u, bool elite)
    {
        u.With(
            new BoxTassets
            {
                Plate = MaterialSlot.Plate,
                Edge = MaterialSlot.Trim,
                Belt = MaterialSlot.Gunmetal,
                Lames = elite ? 2 : 1,
            },
            new Greaves
            {
                Plate = MaterialSlot.Plate,
                Trim = MaterialSlot.Trim,
                Knee = MaterialSlot.Trim,
                Pointed = false,
                Sabatons = elite ? 1.48f : 1.24f,
            });
        u.Pair("thigh.L", Box(MaterialSlot.Gunmetal, 0.11f, 0.24f, 0.20f, 0.018f),
            Rot(0f, 0f, -6f) * At(0.175f, 0.76f, 0.01f));
        if (!elite) return;
        u.Pair("shin.L", Box(MaterialSlot.Plate, 0.105f, 0.28f, 0.18f, 0.018f), At(0.135f, 0.34f, 0.01f));
        u.Pair("shin.L", Box(MaterialSlot.Trim, 0.115f, 0.045f, 0.19f, 0.008f), At(0.135f, 0.42f, 0.01f));
    }

    private static void AttachForgePowerArms(UnitBuild u, bool elite, bool champion)
    {
        u.With(
            new LimbPlate
            {
                Bone = "upper_arm.L",
                Span = new(0.22f, 0.85f),
                Radii = new(elite ? 0.092f : 0.082f, elite ? 0.082f : 0.072f),
                Plate = MaterialSlot.Gunmetal,
                Rim = MaterialSlot.Trim,
            },
            new LimbPlate
            {
                Bone = "forearm.L",
                Span = new(0.10f, 0.84f),
                Radii = new(elite ? 0.100f : 0.088f, elite ? 0.082f : 0.070f),
                Plate = MaterialSlot.Plate,
                Rim = MaterialSlot.Trim,
            });

        foreach (float side in new[] { 1f, -1f })
        {
            AttachOnePowerArm(u, side, elite, champion);
            AttachOnePowerFist(u, side, elite, champion);
        }
    }

    /// <summary>Clads upper arm and forearm on one side with hydraulic bronze/steel pistons and furnace vents.</summary>
    private static void AttachOnePowerArm(UnitBuild u, float side, bool elite, bool champion)
    {
        string arm = side > 0f ? ".L" : ".R", upper = "upper_arm" + arm, fore = "forearm" + arm;
        float outX = -side;
        Vector3 toward = ScreenPlane.Toward(u);

        Vector3 upperDir = Vector3.Normalize(Limbs.Tail(u, upper) - Limbs.Head(u, upper));
        float upperLen = Vector3.Distance(u.Rig.Head[u.Rig[upper]], u.Rig.Tail[u.Rig[upper]]);
        Vector3 upperMid = Vector3.Lerp(u.Rig.Head[u.Rig[upper]], u.Rig.Tail[u.Rig[upper]], 0.50f);
        Matrix4x4 uFrame = LimbFrame.Along(u, upper, upperMid, upperDir, toward);
        u.Rigid(upper, Ball(MaterialSlot.Gunmetal, 0.074f, 10), At(u.Rig.Tail[u.Rig[upper]]));
        u.Rigid(upper, Cyl(MaterialSlot.Armor, 0.028f, upperLen * 0.42f, 8),
            At(outX * 0.082f, -upperLen * 0.08f, 0.01f) * uFrame);
        u.Rigid(upper, Cyl(MaterialSlot.Trim, 0.018f, upperLen * 0.68f, 8),
            At(outX * 0.082f, upperLen * 0.10f, 0.01f) * uFrame);

        Vector3 foreDir = Vector3.Normalize(Limbs.Tail(u, fore) - Limbs.Head(u, fore));
        float foreLen = Vector3.Distance(u.Rig.Head[u.Rig[fore]], u.Rig.Tail[u.Rig[fore]]);
        Vector3 foreMid = Vector3.Lerp(u.Rig.Head[u.Rig[fore]], u.Rig.Tail[u.Rig[fore]], 0.50f);
        Matrix4x4 fFrame = LimbFrame.Along(u, fore, foreMid, foreDir, toward);
        if (elite)
        {
            u.Rigid(fore, Box(MaterialSlot.Gunmetal, 0.118f, foreLen * 0.56f, 0.128f, 0.016f),
                At(outX * 0.006f, -0.01f, 0f) * fFrame);
        }
        u.Rigid(fore, Cyl(MaterialSlot.Armor, 0.032f, foreLen * 0.46f, 8),
            At(outX * 0.096f, -foreLen * 0.14f, 0.012f) * fFrame);
        u.Rigid(fore, Cyl(MaterialSlot.Trim, 0.020f, foreLen * 0.74f, 8),
            At(outX * 0.096f, foreLen * 0.04f, 0.012f) * fFrame);
        if (champion)
        {
            u.Rigid(fore, Box(MaterialSlot.Lava, 0.044f, foreLen * 0.34f, 0.032f, 0.006f),
                At(outX * 0.012f, 0.01f, 0.068f) * fFrame);
        }
    }

    /// <summary>Attaches a chunky siege-foundry iron power-fist with molten knuckle vents and tier armor plates.</summary>
    private static void AttachOnePowerFist(UnitBuild u, float side, bool elite, bool champion)
    {
        string hand = side > 0f ? "hand.L" : "hand.R";
        float outX = -side, s = champion ? 1.26f : elite ? 1.12f : 1f;
        Vector3 handDir = Vector3.Normalize(Limbs.Tail(u, hand) - Limbs.Head(u, hand));
        Vector3 outFace = Vector3.Normalize((ScreenPlane.Toward(u) * 0.88f) + (ScreenPlane.Across(u) * (side * 0.45f)));
        Vector3 palm = Vector3.Lerp(u.Rig.Head[u.Rig[hand]], u.Rig.Tail[u.Rig[hand]], 0.48f);
        Matrix4x4 fist = LimbFrame.Along(u, hand, palm, handDir, outFace);

        u.Rigid(hand, Cyl(MaterialSlot.Gunmetal, 0.058f * s, 0.056f * s, 10), At(0f, -0.072f * s, 0f) * fist);
        u.Rigid(hand, Box(MaterialSlot.Trim, 0.128f * s, 0.030f * s, 0.124f * s, 0.006f),
            At(0f, -0.046f * s, 0f) * fist);
        u.Rigid(hand, Box(MaterialSlot.Plate, 0.156f * s, 0.168f * s, 0.146f * s, 0.022f),
            At(0f, 0.018f * s, 0f) * fist);
        u.Rigid(hand, Box(MaterialSlot.Trim, 0.164f * s, 0.036f * s, 0.154f * s, 0.008f),
            At(0f, -0.004f * s, 0.006f * s) * fist);
        u.Rigid(hand, Box(MaterialSlot.Gunmetal, 0.144f * s, 0.064f * s, 0.138f * s, 0.014f),
            At(0f, 0.088f * s, 0.004f * s) * fist);
        u.Rigid(hand, Box(MaterialSlot.Gunmetal, 0.124f * s, 0.060f * s, 0.036f, 0.006f),
            At(0f, 0.014f * s, 0.068f * s) * fist);
        u.Rigid(hand, Box(MaterialSlot.Lava, 0.098f * s, 0.038f * s, 0.028f, 0.005f),
            At(0f, 0.014f * s, 0.078f * s) * fist);
        if (elite)
        {
            u.Rigid(hand, Box(MaterialSlot.Armor, 0.042f * s, 0.140f * s, 0.130f * s, 0.012f),
                At(outX * 0.074f * s, 0.018f * s, 0f) * fist);
        }
        if (champion)
        {
            u.Rigid(hand, Box(MaterialSlot.Plate, 0.048f * s, 0.185f * s, 0.162f * s, 0.014f),
                At(outX * 0.088f * s, 0.022f * s, 0.006f * s) * fist);
            u.Rigid(hand, Box(MaterialSlot.Trim, 0.172f * s, 0.044f * s, 0.050f * s, 0.008f),
                At(0f, 0.062f * s, 0.064f * s) * fist);
        }
    }
}
