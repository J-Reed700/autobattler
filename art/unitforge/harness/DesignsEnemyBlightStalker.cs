using System.Numerics;
using AstralBreach.Art.Units.Profile;
using PixelForge.Palette;
using PixelForge.Sdf;
using PixelForge.Shading;
using static Kit;
using static MutedStyles;

/// <summary>
/// Blight Stalker (<c>enemy_blight_stalker</c>): a distinct Ossuary/Blight plague predator clad in a ragged necrotic
/// plague-shroud cloak over a bone-ribbed leather brigandine, scalloped tattered waist-skirt, armored bone-kneed
/// greaves, and a hooded beaked bone plague-mask with burning toxic emerald eyes, wielding jagged venomous
/// bone-daggers in a poised predator guard. Elite adds curved bone brow-horns, glowing toxic spore pauldrons, plated
/// bone bracers, and longer serrated venom-edged claws; Champion erupts with towering branched bone predator-horns,
/// smoking emerald spore chimney vents, a wide ragged plague-shroud, and massive barbed glowing blight war-talons.
/// </summary>
public static partial class Designs
{
    private static UnitBuild EnemyBlightStalker(Tier tier)
    {
        bool elite = tier >= Tier.Elite, king = tier == Tier.Champion;
        float girth = king ? 1.12f : elite ? 1.06f : 1f;
        var u = StyleBlightPredator(new UnitBuild(Ual, UnitFaction.Eclipse))
            .Standing("Sword_Idle", 0.3f)
            .Body(["head"], ("M_Main", MaterialSlot.Hide), ("M_Joints", MaterialSlot.Gunmetal))
            .Paint(MaterialSlot.Cloth, "neck")
            .Paint(MaterialSlot.Bone, [.. Hands.Of("hand.L"), .. Hands.Of("hand.R")])
            .Bones(1.00f * girth, 1f, "spine.001", "spine.002", "spine.003")
            .Bones(1.00f * girth, 0.92f, "shoulder.L", "shoulder.R")
            .Bones(1.00f * girth, 1f, "upper_arm.L", "upper_arm.R", "forearm.L", "forearm.R")
            .Bones(1.04f * girth, 1f, "thigh.L", "thigh.R", "shin.L", "shin.R")
            .Bones(1.26f, 1.22f, [.. Hands.Of("hand.L"), .. Hands.Of("hand.R")])
            .Scaled(1.00f * tier.Size());
        ChestSquare.Level(u);
        TokenStance.Square(u, knees: 22f, headOn: true);
        BlightPredatorPose(u);
        AttachBlightPredatorArmor(u, elite, king);
        AttachBlightPlagueMask(u, elite, king);
        AttachBlightVenomClaws(u, tier);
        return u;
    }

    private static UnitBuild StyleBlightPredator(UnitBuild u) => u
        .Style(MaterialSlot.Cloth, SurfaceStyle.Matte(Rgb.FromHex("#1a241e")))
        .Style(MaterialSlot.Hide, SurfaceStyle.Matte(Rgb.FromHex("#2f3b2e")))
        .Style(MaterialSlot.Armor, Dulled("#3f5440", 0.14f))
        .Style(MaterialSlot.Plate, Dulled("#687b65", 0.12f))
        .Style(MaterialSlot.Bone, Dulled("#e5dcc0", 0.10f))
        .Style(MaterialSlot.Trim, Dulled("#9f8652", 0.12f))
        .Style(MaterialSlot.Gunmetal, Dulled("#262e2a", 0.10f))
        .Style(MaterialSlot.Abyss, SurfaceStyle.Matte(Rgb.FromHex("#080d0a")))
        .Style(MaterialSlot.Energy, Capped("#4aff66"))
        .Style(MaterialSlot.Lava, Ember("#c8ff78"))
        .Glow(Rgb.FromHex("#4aff66"))
        .Backdropped(Rgb.FromHex("#102016"));

    private static void BlightPredatorPose(UnitBuild u)
    {
        Posing.Mirror(u, ".R", "spine.003", "shoulder");
        // Clean outward predator guard so wrists, bone fists, and upward-outward blades clear the pauldrons.
        Reach.Aim(u, "upper_arm.R", "shoulder.R", new Vector3(-0.66f, -0.74f, 0.10f));
        Reach.Aim(u, "forearm.R", "upper_arm.R", new Vector3(-0.84f, -0.34f, 0.40f));
        Reach.Aim(u, "upper_arm.L", "shoulder.L", new Vector3(0.66f, -0.74f, 0.10f));
        Reach.Aim(u, "forearm.L", "upper_arm.L", new Vector3(0.84f, -0.34f, 0.40f));
        Hands.Curl(u, "hand.L", 75f);
        Hands.Curl(u, "hand.R", 75f);
    }

    private static void AttachBlightPredatorArmor(UnitBuild u, bool elite, bool king)
    {
        u.With(
            new Breastplate { Plate = MaterialSlot.Hide, Trim = MaterialSlot.Bone,
                Width = king ? 1.08f : elite ? 1.02f : 0.96f,
                Plackart = elite ? MaterialSlot.Armor : null, PlackartTrim = true },
            new ScallopedSkirt { Cloth = MaterialSlot.Cloth, Belt = MaterialSlot.Gunmetal, Buckle = MaterialSlot.Bone,
                Hem = king ? 0.34f : 0.44f, Apron = 0.58f, Flare = king ? 1.32f : 1.18f },
            // Shortened forearm vambraces stopping cleanly before the wrist so both bone fists read clearly.
            new LimbPlate { Bone = "forearm.L", Span = new(0.10f, 0.78f),
                Radii = new(elite ? 0.064f : 0.056f, elite ? 0.052f : 0.046f),
                Plate = MaterialSlot.Armor, Rim = MaterialSlot.Trim },
            new Greaves { Plate = MaterialSlot.Armor, Trim = MaterialSlot.Bone, Knee = MaterialSlot.Bone,
                Pointed = elite, Girth = king ? 1.10f : 1.04f, Sabatons = king ? 1.14f : 1.06f },
            new Cape { Cloth = MaterialSlot.Cloth, Trim = king ? MaterialSlot.Energy : MaterialSlot.Armor,
                Collar = false, Torn = true, Hem = king ? 0.20f : elite ? 0.30f : 0.44f,
                Flare = king ? 2.05f : elite ? 1.72f : 1.44f });
        AttachBoneRibBrigandine(u, elite, king);
        if (elite) AttachBlightSporePauldrons(u, king);
    }

    private static void AttachBoneRibBrigandine(UnitBuild u, bool elite, bool king)
    {
        Matrix4x4 chest = Symmetry.ChestFrame(u, 1.30f, 0.175f, "spine.002");
        u.Rigid("spine.002", Box(MaterialSlot.Bone, 0.040f, 0.28f, 0.040f, 0.010f), At(0f, 0f, 0.032f) * chest);
        foreach (float dy in new[] { 0.088f, 0f, -0.088f })
        {
            Vector3[] rib = [new(0.02f, dy, 0.038f), new(0.105f, dy + 0.012f, 0.030f),
                new(0.175f, dy - 0.014f, -0.025f)];
            Symmetry.Pair(u, "spine.002", Tube(MaterialSlot.Bone, rib, [0.016f, 0.018f, 0.014f], 7), Id, chest);
        }
        if (elite) u.Rigid("spine.002", Ball(MaterialSlot.Energy, king ? 0.038f : 0.028f, 8),
            At(0f, 0.01f, 0.050f) * chest);
    }

    private static void AttachBlightSporePauldrons(UnitBuild u, bool king)
    {
        u.With(new PlatePauldrons { Seat = Seat.On("shoulder.L"), Plate = MaterialSlot.Armor, Trim = MaterialSlot.Bone,
            Lames = king ? 2 : 1, Size = king ? 1.08f : 0.96f, Tip = 30f, Droop = 24f,
            Offset = new Vector3(0.036f, 0.008f, -0.006f) });
        Matrix4x4 sh = Symmetry.ChestFrame(u, 1.48f, -0.02f, "spine.003");
        Symmetry.Pair(u, "spine.003", [
            Ball(MaterialSlot.Energy, king ? 0.056f : 0.044f, 10).Moved(At(0.27f, 0.08f, 0.01f)),
            Ball(MaterialSlot.Lava, king ? 0.034f : 0.026f, 8).Moved(At(0.32f, 0.04f, 0.03f)),
            Spike(MaterialSlot.Bone, 0.024f, king ? 0.14f : 0.09f, 5).Moved(Rot(0f, 0f, -32f) * At(0.28f, 0.10f, -0.01f)),
        ], Id, sh);
        if (king)
        {
            u.With(new SporeChimneys { Stalk = MaterialSlot.Bone, Gills = MaterialSlot.Plate, Vent = MaterialSlot.Energy,
                Flesh = MaterialSlot.Armor, Scale = 0.64f, Girth = 1.04f, Both = true });
        }
    }

    private static void AttachBlightPlagueMask(UnitBuild u, bool elite, bool king)
    {
        u.With(
            new BoneHelm { Carapace = MaterialSlot.Bone, Trim = MaterialSlot.Armor,
                Flare = king ? 0.16f : 0.10f, Crest = !king },
            Faces.ExpVisorEyes(BoneHelm.Visor, "#4aff66", "#e6ffe8"),
            new Hood { Seat = Seat.On("head").Resized(new Vector3(0f, 1.54f, -0.02f), 1.18f),
                Cloth = MaterialSlot.Cloth, Trim = MaterialSlot.Armor });
        Matrix4x4 beakFrame = ViewerFrame.On(u, "head", new Vector3(0f, 1.635f, 0.115f));
        Vector3[] beak = [new(0f, 0.018f, 0f), new(0f, -0.025f, 0.068f), new(0f, -0.082f, 0.112f)];
        u.Rigid("head", Tube(MaterialSlot.Bone, beak, [0.046f, 0.032f, 0.010f], 6), beakFrame);
        u.Rigid("head", Tube(MaterialSlot.Trim, [new(0f, 0.022f, 0.010f), new(0f, -0.072f, 0.106f)],
            [0.014f, 0.008f], 5), beakFrame);
        if (elite) AttachBlightHorns(u, king);
    }

    private static void AttachBlightHorns(UnitBuild u, bool king)
    {
        Matrix4x4 brow = ViewerFrame.On(u, "head", new Vector3(0f, 1.79f, 0.01f));
        float hScale = king ? 1.20f : 1f;
        foreach (float side in new[] { -1f, 1f })
        {
            Vector3[] horn = [new(side * 0.085f, -0.01f, 0.01f), new(side * 0.165f * hScale, 0.03f * hScale, 0f),
                new(side * 0.225f * hScale, 0.12f * hScale, -0.02f), new(side * 0.185f * hScale, 0.22f * hScale, -0.03f)];
            u.Rigid("head", Tube(MaterialSlot.Bone, horn, [0.028f, 0.024f, 0.018f, 0.007f], 8), brow);
            if (!king) continue;
            Vector3[] tine = [horn[1], new(side * 0.27f, 0.11f, 0f), new(side * 0.30f, 0.19f, -0.01f)];
            u.Rigid("head", Tube(MaterialSlot.Bone, tine, [0.018f, 0.014f, 0.006f], 6), brow);
            u.Rigid("head", Ball(MaterialSlot.Energy, 0.022f, 8), At(horn[^1]) * brow);
        }
    }

    private static void AttachBlightVenomClaws(UnitBuild u, Tier tier)
    {
        foreach (float side in new[] { 1f, -1f }) AttachOneVenomClaw(u, side, tier);
    }

    private static void AttachOneVenomClaw(UnitBuild u, float side, Tier tier)
    {
        bool elite = tier >= Tier.Elite, king = tier == Tier.Champion;
        float len = king ? 0.64f : elite ? 0.52f : 0.40f, wid = king ? 0.105f : elite ? 0.088f : 0.072f;
        string hand = side > 0f ? "hand.L" : "hand.R";
        // Forward-upward dual-blade stance (\  /) with convex serrated glowing edges facing outward away from the body.
        Vector3 aim = Vector3.Normalize(ScreenPlane.Mirrored(u, side, 0.62f, 0.78f));
        Matrix4x4 fist = StanceSpace.TurnedToward(u, hand, Hands.Grip(u, hand, aim), ScreenPlane.Toward(u));
        float edgeDir = side;
        u.Rigid(hand, Tube(MaterialSlot.Gunmetal, [new(0f, -0.11f, 0f), new(0f, 0.10f, 0f)], 0.018f, 7), fist);
        u.Rigid(hand, Ball(MaterialSlot.Trim, king ? 0.032f : 0.026f, 8), At(0f, -0.115f, 0f) * fist);
        u.Rigid(hand, Box(MaterialSlot.Trim, wid * 1.95f, 0.036f, 0.046f, 0.006f), At(0f, 0.100f, 0f) * fist);
        Vector2[] blade = [V(-edgeDir * wid * 0.35f, 0.115f), V(edgeDir * wid * 0.50f, 0.115f),
            V(edgeDir * wid * 0.92f, 0.115f + (len * 0.32f)), V(edgeDir * wid * 0.60f, 0.115f + (len * 0.44f)),
            V(edgeDir * wid * 0.98f, 0.115f + (len * 0.72f)), V(edgeDir * wid * 0.42f, 0.115f + len),
            V(-edgeDir * wid * 0.25f, 0.115f + (len * 0.76f)), V(-edgeDir * wid * 0.42f, 0.115f + (len * 0.36f))];
        if (edgeDir < 0f) Array.Reverse(blade);
        u.Rigid(hand, Slab(MaterialSlot.Plate, 0.022f, 0.006f, blade), fist);
        Vector3[] venom = [new(edgeDir * wid * 0.50f, 0.135f, 0f), new(edgeDir * wid * 0.94f, 0.115f + (len * 0.32f), 0f),
            new(edgeDir * wid * 0.62f, 0.115f + (len * 0.44f), 0f), new(edgeDir * wid * 1.00f, 0.115f + (len * 0.72f), 0f),
            new(edgeDir * wid * 0.44f, 0.115f + len, 0f)];
        u.Rigid(hand, Tube(MaterialSlot.Energy, venom, king ? 0.024f : elite ? 0.019f : 0.015f, 6, 0.5f,
            Vector3.UnitZ), fist);
        if (king) u.Rigid(hand, Spike(MaterialSlot.Bone, 0.026f, 0.16f, 5), Rot(180f) * At(0f, -0.125f, 0f) * fist);
    }
}
