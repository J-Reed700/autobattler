using System.Numerics;
using AstralBreach.Art.Units.Profile;
using PixelForge.Palette;
using PixelForge.Sdf;
using PixelForge.Shading;
using static Kit;

/// <summary>
/// Nether Stalker (<c>nether_void_stalker</c>): a gaunt, lethal Act 5 Void Dimension shadow-assassin on <c>Ual</c>.
/// Hunched in a predatory crouch with tattered pitch-obsidian void-shroud, jagged obsidian dorsal spines rising from
/// its back, piercing glowing magenta V-slit eyes burning inside a shadowed hood, and contrasting pale-bone clawed
/// gauntlets clearly gripping elongated razor void-claws. Elite adds horned brow spikes, symmetric spiked
/// indigo-violet pauldrons, taller jagged dorsal obsidian spines, plated shin guards, and longer blazing
/// magenta-edged void-claw sickles; Champion ascends into a crowned bone-horned shadow-lord with a sweeping tattered
/// void-mantle, towering dorsal obsidian spine-fan, and blazing dual void-scythes gripped firmly in both hands.
/// </summary>
public static partial class Designs
{
    private static UnitBuild NetherVoidStalker(Tier tier)
    {
        bool elite = tier >= Tier.Elite, champion = tier == Tier.Champion;
        float girth = elite ? 1.07f : 1f;
        var magRamp = new RampStyle(3, 0.22f, 0.04f, 6f, 1.25f);
        var cyanRamp = new RampStyle(3, 0.22f, 0.04f, 6f, 1.25f);
        var u = new UnitBuild(Ual, UnitFaction.Void)
            .Standing("Sword_Idle", 0.3f)
            .Body(["head"], ("M_Main", MaterialSlot.Hide), ("M_Joints", MaterialSlot.Gunmetal))
            .Paint(MaterialSlot.Bone, [.. Hands.Of("hand.L"), .. Hands.Of("hand.R")])
            .Paint(MaterialSlot.Gunmetal, ["foot.L", "foot.R", "toe.L", "toe.R"])
            .Bones(1f, 0.78f, "shoulder.L", "shoulder.R")
            .Bones(0.88f * girth, 1.02f, "spine.001", "spine.002", "spine.003")
            .Bones(0.96f * girth, 1.06f, "upper_arm.L", "upper_arm.R", "forearm.L", "forearm.R")
            .Bones(0.94f * girth, 1.04f, "thigh.L", "thigh.R", "shin.L", "shin.R")
            .Bones(1.22f, 1.22f, "hand.L", "hand.R")
            .Bones(1.48f, 1.22f, [.. Hands.Digits("hand.L"), .. Hands.Digits("hand.R")])
            .Style(MaterialSlot.Cloth, TwoTone.Of("#161124", 0.10f, 0.04f))
            .Style(MaterialSlot.Gunmetal, TwoTone.Of("#1e1632", 0.10f, 0.04f))
            .Style(MaterialSlot.Hide, TwoTone.Of("#2e1e48", 0.10f, 0.05f))
            .Style(MaterialSlot.Armor, TwoTone.Of("#4a2c70", 0.11f, 0.05f))
            .Style(MaterialSlot.Plate, TwoTone.Of("#7a5aa4", 0.10f, 0.05f))
            .Style(MaterialSlot.Bone, TwoTone.Of("#dcd4e8", 0.10f, 0.04f))
            .Style(MaterialSlot.Trim, TwoTone.Of("#b45cff", 0.12f, 0.05f))
            .Style(MaterialSlot.Abyss, SurfaceStyle.Matte(Rgb.FromHex("#07040d")))
            .Style(MaterialSlot.Energy, new SurfaceStyle(PaletteRamp.Create(Rgb.FromHex("#ff2e93"), magRamp), 0f, 1f, true))
            .Style(MaterialSlot.Crystal, new SurfaceStyle(PaletteRamp.Create(Rgb.FromHex("#4ef2ff"), cyanRamp), 0f, 1f, true))
            .Glow(Rgb.FromHex("#ff2e93")).Backdropped(Rgb.FromHex("#12081c")).Scaled(0.98f * tier.Size());

        u.Tilt("spine.001", 8f).Tilt("spine.002", 6f);
        ChestSquare.Level(u);
        TokenStance.Square(u, knees: 46f, headOn: true);
        PoseNetherStalkerArms(u);
        AttachNetherStalkerBody(u, elite, champion);
        AttachNetherStalkerClaws(u, elite, champion);
        return u;
    }

    private static void PoseNetherStalkerArms(UnitBuild u)
    {
        Vector3 chest = (Limbs.Head(u, "upper_arm.L") + Limbs.Head(u, "upper_arm.R")) * 0.5f;
        foreach (float side in new[] { 1f, -1f })
        {
            string arm = side > 0f ? ".L" : ".R";
            Vector3 shoulder = Limbs.Head(u, "upper_arm" + arm);
            float lift = ScreenPlane.Lift(u, shoulder - chest);
            Vector3 fist = shoulder + ScreenPlane.Mirrored(u, side, 0.34f, -0.28f + lift)
                + (ScreenPlane.Toward(u) * 0.24f);
            Limbs.Reach(u, arm, fist, ScreenPlane.Mirrored(u, side, 0.52f, -0.45f));
        }
    }

    private static void AttachNetherStalkerBody(UnitBuild u, bool elite, bool champion)
    {
        Seat hood = Seat.On("head").Resized(new Vector3(0f, 1.54f, 0f), elite ? 1.20f : 1.14f);
        u.With(
            new DeepCowl
            {
                Seat = hood, Shadow = MaterialSlot.Abyss, Cloth = MaterialSlot.Cloth, Rim = MaterialSlot.Armor,
                Band = elite ? MaterialSlot.Trim : null, Tail = elite ? 1.35f : 1.18f,
                Plating = elite ? MaterialSlot.Armor : null,
                MantleDepth = 0.88f, MantleWidth = 0.82f, MantleSweep = 230f,
            },
            new Cuirass { Plate = MaterialSlot.Gunmetal, Trim = MaterialSlot.Armor, Belt = MaterialSlot.Armor, Width = 0.84f },
            new CrossedStraps
            {
                Leather = MaterialSlot.Armor, Plates = elite ? MaterialSlot.Bone : null,
                Standoff = 0.042f, Width = 0.84f, Girth = 1.42f,
            },
            new Cape
            {
                Cloth = MaterialSlot.Cloth, Trim = champion ? MaterialSlot.Energy : MaterialSlot.Armor,
                Collar = false, Torn = true, Hem = champion ? 0.26f : 0.62f, Flare = champion ? 1.76f : 1.38f,
            },
            new Gauntlets
            {
                Plate = MaterialSlot.Plate, Trim = MaterialSlot.Bone,
                Size = champion ? 1.20f : elite ? 1.14f : 1.06f, ClosedCuff = true,
            });

        // Piercing glowing magenta V-slit eyes burning inside the dark cowl hollow.
        Matrix4x4 head = ViewerFrame.On(u, "head", new Vector3(0f, 1.68f, 0.02f));
        Vector3 eyeAt = Vector3.Transform(new Vector3(0f, 0f, 0.118f), head);
        Vector3 eyeNorm = Vector3.Normalize(Vector3.TransformNormal(Vector3.UnitZ, head));
        u.With(Faces.NetherSlitEyes(eyeAt, eyeNorm) with { Seat = Seat.On("head") });

        AttachNetherStalkerSpinesAndUpgrades(u, hood, head, elite, champion);
    }

    private static void AttachNetherStalkerSpinesAndUpgrades(
        UnitBuild u, Seat hood, Matrix4x4 head, bool elite, bool champion)
    {
        // Jagged obsidian dorsal spines rising behind the hunched shoulders on every tier.
        Matrix4x4 back = Symmetry.ChestFrame(u, 1.48f, -0.14f);
        float s = champion ? 1.36f : elite ? 1.18f : 1f;
        Shape innerSpine = Slab(MaterialSlot.Gunmetal, 0.044f, 0.008f,
            V(0.11f, -0.06f), V(0.22f * s, 0.02f), V(0.29f * s, 0.34f * s), V(0.16f * s, 0.18f * s));
        Shape spineRim = Slab(MaterialSlot.Trim, 0.048f, 0.005f,
            V(0.19f * s, 0.04f), V(0.22f * s, 0.02f), V(0.29f * s, 0.35f * s), V(0.24f * s, 0.26f * s));
        Symmetry.Pair(u, "spine.003", [innerSpine, spineRim], Id, back);

        if (elite) AttachNetherStalkerEliteArmor(u, head, back, s, champion);
        if (!champion) return;
        u.With(new VoidHornCrown
        {
            Seat = hood, Anchor = new Vector3(0f, 1.76f, -0.02f), Size = 1.28f,
            Horn = MaterialSlot.Bone, Trim = MaterialSlot.Energy,
        });
        Symmetry.Pair(u, "spine.003", Slab(MaterialSlot.Energy, 0.036f, 0.006f,
            V(0.24f, 0.08f), V(0.44f, 0.26f), V(0.54f, 0.52f), V(0.34f, 0.32f)),
            At(0f, 0.04f, -0.04f), back);
    }

    private static void AttachNetherStalkerEliteArmor(
        UnitBuild u, Matrix4x4 head, Matrix4x4 back, float s, bool champion)
    {
        Matrix4x4 sh = Symmetry.ChestFrame(u, 1.48f, 0f);
        Symmetry.Pair(u, "spine.003", [
            Box(MaterialSlot.Armor, 0.15f, 0.11f, 0.18f, 0.022f).Moved(Rot(0f, 0f, -18f) * At(0.24f, 0f, 0f)),
            Spike(MaterialSlot.Bone, 0.028f, champion ? 0.22f : 0.16f, 5)
                .Moved(Rot(0f, 0f, -34f) * At(0.28f, 0.06f, 0f)),
        ], Id, sh);
        u.With(new ShinGuards
        {
            Plate = MaterialSlot.Armor, Works = MaterialSlot.Gunmetal,
            Knees = MaterialSlot.Bone, Sweep = 210f, Girth = 1.12f,
        });
        Symmetry.Pair(u, "spine.003", Slab(MaterialSlot.Armor, 0.042f, 0.008f,
            V(0.20f, -0.04f), V(0.36f * s, 0.06f), V(0.46f * s, 0.28f * s), V(0.28f * s, 0.18f * s)),
            At(0f, -0.02f, -0.02f), back);
        if (!champion)
        {
            Symmetry.Pair(u, "head", Spike(MaterialSlot.Bone, 0.028f, 0.19f, 5)
                .Moved(Rot(0f, 0f, -24f) * At(0.10f, 0.11f, 0.01f)), Id, head);
        }
    }

    private static void AttachNetherStalkerClaws(UnitBuild u, bool elite, bool champion)
    {
        foreach (float side in new[] { 1f, -1f })
        {
            string hand = side > 0f ? "hand.L" : "hand.R";
            Vector3 aim = Vector3.Normalize(ScreenPlane.Mirrored(u, side, 0.36f, champion ? 0.92f : -0.84f)
                + (ScreenPlane.Toward(u) * 0.18f));
            Matrix4x4 fist = StanceSpace.TurnedToward(u, hand, Hands.Grip(u, hand, aim), ScreenPlane.Toward(u));
            if (champion) AttachShadowLordScythe(u, hand, fist, side);
            else AttachPredatorVoidClaws(u, hand, fist, side, elite);
        }
    }

    private static void AttachPredatorVoidClaws(
        UnitBuild u, string hand, Matrix4x4 fist, float side, bool elite)
    {
        float len = elite ? 0.62f : 0.48f;
        float w = elite ? 0.105f : 0.082f;
        u.Rigid(hand, Tube(MaterialSlot.Gunmetal, [new(0f, -0.07f, 0f), new(0f, 0.085f, 0f)], 0.015f, 7), fist);
        u.Rigid(hand, Box(MaterialSlot.Armor, w * 1.45f, 0.046f, 0.048f, 0.008f), At(0f, 0.095f, 0f) * fist);

        float s = side >= 0f ? 1f : -1f;
        Vector2[] mainClaw =
        [
            V(s * -0.025f, 0.10f), V(s * 0.045f, 0.10f), V(s * (w * 1.02f), 0.10f + (len * 0.42f)),
            V(s * (w * 0.45f), 0.10f + len), V(s * (w * 0.36f), 0.10f + (len * 0.56f)),
            V(s * -0.010f, 0.10f + (len * 0.24f)),
        ];
        if (s < 0f) Array.Reverse(mainClaw);
        u.Rigid(hand, Slab(MaterialSlot.Bone, 0.024f, 0.006f, mainClaw), fist);

        Vector2[] innerClaw =
        [
            V(s * -0.055f, 0.10f), V(s * -0.005f, 0.10f), V(s * (w * 0.42f), 0.10f + (len * 0.36f)),
            V(s * (w * 0.02f), 0.10f + (len * 0.78f)), V(s * (w * 0.08f), 0.10f + (len * 0.44f)),
        ];
        if (s < 0f) Array.Reverse(innerClaw);
        u.Rigid(hand, Slab(MaterialSlot.Energy, 0.020f, 0.005f, innerClaw), At(0f, 0f, 0.014f) * fist);

        if (!elite) return;
        Vector2[] glowEdge =
        [
            V(s * (w * 0.54f), 0.10f + (len * 0.16f)), V(s * (w * 1.24f), 0.10f + (len * 0.46f)),
            V(s * (w * 0.48f), 0.10f + (len * 1.06f)), V(s * (w * 0.80f), 0.10f + (len * 0.50f)),
        ];
        if (s < 0f) Array.Reverse(glowEdge);
        u.Rigid(hand, Slab(MaterialSlot.Crystal, 0.018f, 0.004f, glowEdge), At(0f, 0f, -0.010f) * fist);
    }

    private static void AttachShadowLordScythe(UnitBuild u, string hand, Matrix4x4 fist, float side)
    {
        float s = side >= 0f ? 1f : -1f;
        // Contrasting lavender-steel scythe haft cleanly gripped by the bright pale-bone fist!
        Vector3[] haft =
        [
            new(0f, -0.48f, 0f), new(0f, -0.07f, 0f), new(0f, -0.055f, 0f),
            new(0f, 0.055f, 0f), new(0f, 0.07f, 0f), new(0f, 0.60f, 0f),
        ];
        u.Rigid(hand, Tube(MaterialSlot.Armor, haft, [0.024f, 0.024f, 0.015f, 0.015f, 0.024f, 0.028f], 8), fist);
        u.Rigid(hand, Box(MaterialSlot.Bone, 0.092f, 0.066f, 0.060f, 0.010f), At(0f, 0.60f, 0f) * fist);
        u.Rigid(hand, Spike(MaterialSlot.Energy, 0.028f, 0.18f, 5).Moved(Rot(180f)), At(0f, -0.48f, 0f) * fist);

        // Sweeping blazing magenta-and-cyan dual void-scythe crescent arching outward from the haft top.
        Vector2[] blade =
        [
            V(s * -0.03f, 0.63f), V(s * 0.22f, 0.68f), V(s * 0.46f, 0.54f), V(s * 0.52f, 0.26f),
            V(s * 0.30f, 0.02f), V(s * 0.36f, 0.28f), V(s * 0.30f, 0.46f), V(s * 0.14f, 0.54f),
            V(s * -0.02f, 0.56f),
        ];
        if (s < 0f) Array.Reverse(blade);
        u.Rigid(hand, Slab(MaterialSlot.Gunmetal, 0.028f, 0.007f, blade), fist);

        Vector2[] edge =
        [
            V(s * 0.12f, 0.55f), V(s * 0.32f, 0.46f), V(s * 0.38f, 0.26f), V(s * 0.26f, -0.04f),
            V(s * 0.28f, 0.24f), V(s * 0.22f, 0.40f), V(s * 0.06f, 0.50f),
        ];
        if (s < 0f) Array.Reverse(edge);
        u.Rigid(hand, Slab(MaterialSlot.Energy, 0.024f, 0.005f, edge), fist);
        u.Rigid(hand, Ball(MaterialSlot.Crystal, 0.046f, 8), At(0f, 0.60f, 0.032f) * fist);
    }
}
