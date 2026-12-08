using System.Numerics;
using AstralBreach.Art.Units.Profile;
using PixelForge.Palette;
using PixelForge.Sdf;
using PixelForge.Shading;
using static Kit;
using static MutedStyles;

/// <summary>
/// Void Leech (<c>void_leech</c>): a hunched parasitic bone-and-chitin fiend wrapped in a tattered abyssal mantle,
/// with a sculpted bone-carapace skull-helm bearing glowing crimson-violet predator eyes and curved fang-mandibles,
/// bulbous glowing drained-essence spine sacs cradled in dorsal bone ribs, and sinister hooked siphon-claws.
/// Standard stalks hunched forward with twin bone siphon-hooks, chitin pauldrons, a tattered mantle cloak, and a
/// pair of glowing essence spine sacs; Elite broadens the carapace with twin-lame pauldrons, armored tassets, longer
/// double-hooked crimson-veined siphon-claws, swept bone jaw-horns, and four tiered essence sacs; Champion unleashes
/// a massive hunched dorsal spine-crown, six pulsing essence sacs cradled in towering carapace ribs, a broad tattered
/// mantle, and monstrous blazing barbed siphon-claws.
/// </summary>
public static partial class Designs
{
    private static UnitBuild VoidLeech(Tier tier)
    {
        bool elite = tier >= Tier.Elite, king = tier == Tier.Champion;
        var u = VoidLeechPalette(new UnitBuild(Ual, UnitFaction.Ossuary)
            .Standing("Idle_Loop", 0.3f)
            .Body(["head"], ("M_Main", MaterialSlot.Cloth), ("M_Joints", MaterialSlot.Hide))
            .Paint(MaterialSlot.Hide, "neck", "thigh.L", "thigh.R")
            .Paint(MaterialSlot.Armor, [.. Hands.Of("hand.L"), .. Hands.Of("hand.R")])
            .Bones(king ? 1.20f : elite ? 1.14f : 1.08f, 1.02f, "spine.001")
            .Bones(king ? 1.32f : elite ? 1.24f : 1.16f, 1.04f, "spine.002", "spine.003")
            .Bones(king ? 1.16f : elite ? 1.12f : 1.06f, king ? 1.20f : elite ? 1.14f : 1.08f, "shoulder.L", "shoulder.R")
            .Bones(king ? 1.22f : elite ? 1.16f : 1.10f, 1.06f, "upper_arm.L", "upper_arm.R", "forearm.L", "forearm.R")
            .Bones(king ? 1.22f : elite ? 1.16f : 1.10f, 1.02f, "thigh.L", "thigh.R", "shin.L", "shin.R")
            .Bones(1.16f, 1.16f, [.. Hands.Of("hand.L"), .. Hands.Of("hand.R")])
            .Tilt("spine.001", 8f).Tilt("spine.002", 10f).Tilt("spine.003", 6f)
            .Scaled(1.10f * tier.Size()));
        ChestSquare.Level(u);
        TokenStance.Square(u, knees: 24f, headOn: true);
        LeechPose(u);
        LeechHeadAndMandibles(u, elite, king);
        LeechCarapace(u, elite, king);
        LeechSpineSacs(u, elite, king);
        LeechSiphonClaws(u, tier);
        return u;
    }

    private static UnitBuild VoidLeechPalette(UnitBuild u) => u
        .Style(MaterialSlot.Bone, Dulled("#dcd0b6", 0.12f))
        .Style(MaterialSlot.Plate, Dulled("#a8969a", 0.12f))
        .Style(MaterialSlot.Armor, Dulled("#4e364c", 0.12f))
        .Style(MaterialSlot.Trim, Dulled("#b8467a", 0.12f))
        .Style(MaterialSlot.Cloth, SurfaceStyle.Matte(Rgb.FromHex("#231528")))
        .Style(MaterialSlot.Hide, SurfaceStyle.Matte(Rgb.FromHex("#352438")))
        .Style(MaterialSlot.Gunmetal, Dulled("#2c2232", 0.10f))
        .Style(MaterialSlot.Abyss, SurfaceStyle.Matte(Rgb.FromHex("#0a060e")))
        .Style(MaterialSlot.Energy, Capped("#ff3678"))
        .Glow(Rgb.FromHex("#ff3678"))
        .Backdropped(Rgb.FromHex("#1a0c1e"));

    private static void LeechPose(UnitBuild u)
    {
        Posing.Mirror(u, ".R", "spine.003", "shoulder");
        Vector3 chest = (Limbs.Head(u, "upper_arm.L") + Limbs.Head(u, "upper_arm.R")) * 0.5f;
        foreach (float side in new[] { 1f, -1f })
        {
            string arm = side > 0f ? ".L" : ".R";
            Vector3 sh = Limbs.Head(u, "upper_arm" + arm);
            float rise = ScreenPlane.Lift(u, sh - chest) - 0.24f;
            Vector3 fist = sh + ScreenPlane.Mirrored(u, side, 0.36f, rise) + (ScreenPlane.Toward(u) * 0.28f);
            Limbs.Reach(u, arm, fist, ScreenPlane.Mirrored(u, side, 0.48f, -0.58f));
        }
    }

    private static void LeechHeadAndMandibles(UnitBuild u, bool elite, bool king)
    {
        u.With(
            new BoneHelm { Carapace = MaterialSlot.Bone, Trim = MaterialSlot.Armor, Recess = MaterialSlot.Abyss,
                Flare = 0.16f, Crest = true },
            Faces.ExpVisorEyes(BoneHelm.Visor, "#ff3678", "#ffeef4"));
        Matrix4x4 head = ViewerFrame.On(u, "head", new Vector3(0f, 1.60f, 0.05f));
        float ms = king ? 1.28f : elite ? 1.12f : 0.96f;
        Vector3[] fang = [new(0.082f, 0.02f, 0.01f), new(0.118f * ms, -0.025f * ms, 0.035f),
            new(0.092f * ms, -0.095f * ms, 0.045f), new(0.042f * ms, -0.115f * ms, 0.040f)];
        float[] fr = [0.024f * ms, 0.020f * ms, 0.015f * ms, 0.008f];
        u.Rigid("head", Tube(MaterialSlot.Bone, fang, fr, 7), head);
        u.Rigid("head", Tube(MaterialSlot.Bone, fang, fr, 7), Mirror * head);
        u.Rigid("head", Ball(MaterialSlot.Trim, 0.038f, 0.046f, 0.028f, 10, 6), At(0f, -0.052f, 0.032f) * head);
        if (elite) LeechCranialHorns(u, king);
    }

    private static void LeechCranialHorns(UnitBuild u, bool king)
    {
        Matrix4x4 brow = ViewerFrame.On(u, "head", new Vector3(0f, 1.76f, -0.02f));
        float hs = king ? 1.34f : 1.0f;
        Vector3[] horn = [new(0.075f, 0.02f, 0f), new(0.155f * hs, 0.09f * hs, -0.02f),
            new(0.215f * hs, 0.21f * hs, -0.03f), new(0.175f * hs, 0.30f * hs, -0.03f)];
        float[] hr = [0.026f * hs, 0.022f * hs, 0.016f * hs, 0.008f];
        u.Rigid("head", Tube(MaterialSlot.Bone, horn, hr, 7), brow);
        u.Rigid("head", Tube(MaterialSlot.Bone, horn, hr, 7), Mirror * brow);
        if (!king) return;
        Matrix4x4 crown = ViewerFrame.On(u, "head", new Vector3(0f, 1.84f, -0.06f));
        u.Rigid("head", Slab(MaterialSlot.Bone, 0.036f, 0.007f,
            [V(-0.048f, -0.02f), V(0.048f, -0.02f), V(0.028f, 0.17f), V(0f, 0.25f), V(-0.028f, 0.17f)]), crown);
    }

    private static void LeechCarapace(UnitBuild u, bool elite, bool king)
    {
        u.With(
            new Breastplate { Plate = MaterialSlot.Armor, Trim = MaterialSlot.Bone, Keel = MaterialSlot.Bone,
                Width = king ? 1.18f : elite ? 1.10f : 1.02f, BoldCollar = elite,
                Plackart = elite ? MaterialSlot.Hide : null, PlackartTrim = elite },
            new PlatePauldrons { Plate = MaterialSlot.Bone, Trim = MaterialSlot.Armor,
                Lames = king ? 3 : elite ? 2 : 1, Size = king ? 1.22f : elite ? 1.10f : 0.98f, Tip = 30f,
                Offset = king ? new Vector3(0.042f, 0.022f, -0.008f)
                    : elite ? new Vector3(0.030f, 0.016f, -0.006f) : new Vector3(0.018f, 0.012f, -0.004f) },
            new Gauntlets { Plate = MaterialSlot.Armor, Trim = MaterialSlot.Bone,
                Size = king ? 1.18f : elite ? 1.10f : 1.02f, Banded = elite, ClosedCuff = true },
            new Greaves { Plate = MaterialSlot.Armor, Trim = MaterialSlot.Bone, Knee = MaterialSlot.Bone,
                Pointed = elite, Girth = king ? 1.18f : elite ? 1.12f : 1.06f,
                Sabatons = king ? 1.24f : elite ? 1.16f : 1.08f },
            new Tabard { Cloth = MaterialSlot.Cloth, Trim = MaterialSlot.Bone,
                Top = 1.02f, Hem = 0.50f, Sweep = 54f, Belt = MaterialSlot.Bone, Star = false },
            new Cape { Cloth = MaterialSlot.Cloth, Trim = MaterialSlot.Hide, Collar = false, Torn = true,
                Hem = king ? 0.18f : elite ? 0.24f : 0.34f, Flare = king ? 1.88f : elite ? 1.56f : 1.28f,
                Sweep = king ? 196f : elite ? 172f : 148f, BackOffset = 0.05f });
        Matrix4x4 chest = Symmetry.ChestFrame(u, 1.30f, king ? 0.228f : elite ? 0.216f : 0.202f, "spine.002");
        u.Rigid("spine.002", Ball(MaterialSlot.Energy, 0.054f, 0.072f, 0.036f, 12, 8), chest);
        u.Rigid("spine.002", Torus.Of(MaterialSlot.Bone, 0.076f, 0.018f, 18, 7).Moved(Rot(90f)), chest);
        if (!elite) return;
        u.With(new BoxTassets { Plate = MaterialSlot.Armor, Edge = MaterialSlot.Bone,
            Lames = king ? 2 : 1, Width = king ? 1.00f : 0.94f, Offset = 0.014f });
    }

    private static void LeechSpineSacs(UnitBuild u, bool elite, bool king)
    {
        Matrix4x4 back = Symmetry.ChestFrame(u, 1.50f, -0.18f, "spine.003");
        u.Rigid("spine.003", Box(MaterialSlot.Armor, 0.32f, 0.24f, 0.12f, 0.02f), back);
        int pairs = king ? 3 : elite ? 2 : 1;
        for (int k = 0; k < pairs; k++)
        {
            float sx = pairs == 1 ? 0.28f : 0.24f + (k * 0.12f);
            float sy = pairs == 1 ? 0.08f : 0.15f - (k * 0.12f);
            float r = (king ? 0.102f : elite ? 0.092f : 0.086f) - (k * 0.008f);
            Vector3[] stalk = [new(0.10f, sy - 0.10f, 0f), new(sx * 0.65f, sy - 0.02f, -0.02f), new(sx, sy, -0.02f)];
            Symmetry.Pair(u, "spine.003", Tube(MaterialSlot.Armor, stalk, [0.038f, 0.032f, 0.026f], 8), Id, back);
            Symmetry.Pair(u, "spine.003", Ball(MaterialSlot.Energy, r, r * 1.15f, r * 0.92f, 12, 8),
                At(sx, sy + 0.02f, -0.02f), back);
            Vector3[] rib = [new(sx - (r * 0.4f), sy - (r * 0.9f), 0.01f), new(sx + (r * 0.95f), sy - (r * 0.2f), 0.01f),
                new(sx + (r * 0.85f), sy + (r * 0.95f), 0f), new(sx + (r * 0.2f), sy + (r * 1.45f), -0.01f)];
            Symmetry.Pair(u, "spine.003", Tube(MaterialSlot.Bone, rib, [0.024f, 0.024f, 0.018f, 0.009f], 7), Id, back);
        }
    }

    private static void LeechSiphonClaws(UnitBuild u, Tier tier)
    {
        float len = tier == Tier.Champion ? 0.68f : tier == Tier.Elite ? 0.56f : 0.44f;
        float w = tier == Tier.Champion ? 0.132f : tier == Tier.Elite ? 0.112f : 0.094f;
        foreach (float side in new[] { 1f, -1f })
        {
            string hand = side > 0f ? "hand.L" : "hand.R";
            Vector3 point = Vector3.Normalize(
                ScreenPlane.Mirrored(u, side, 0.52f, -0.82f) + (ScreenPlane.Toward(u) * 0.24f));
            Matrix4x4 fist = StanceSpace.TurnedToward(u, hand, Hands.Grip(u, hand, point), ScreenPlane.Toward(u));
            u.Rigid(hand, Box(MaterialSlot.Armor, 0.12f, 0.095f, 0.078f, 0.014f), At(0f, 0.045f, 0f) * fist);
            u.Rigid(hand, Ball(MaterialSlot.Energy, 0.044f, 10), At(0f, 0.075f, 0.032f) * fist);
            LeechClawGeometry(u, hand, fist, side, len, w, tier);
        }
    }

    private static void LeechClawGeometry(
        UnitBuild u, string hand, Matrix4x4 fist, float side, float len, float w, Tier tier)
    {
        float s = side;
        Vector2[] hook = [V(s * (-w * 0.15f), 0.085f), V(s * (w * 0.65f), 0.085f),
            V(s * (w * 1.28f), 0.085f + (len * 0.36f)), V(s * (w * 1.15f), 0.085f + (len * 0.72f)),
            V(s * (w * 0.22f), 0.085f + len), V(s * (w * 0.56f), 0.085f + (len * 0.64f)),
            V(s * (w * 0.45f), 0.085f + (len * 0.32f))];
        Vector2[] pincer = [V(s * (-w * 0.68f), 0.085f), V(s * (-w * 0.18f), 0.085f),
            V(s * (-w * 0.48f), 0.085f + (len * 0.40f)), V(s * (-w * 0.08f), 0.085f + (len * 0.68f)),
            V(s * (-w * 0.68f), 0.085f + (len * 0.48f))];
        if (s < 0f) { Array.Reverse(hook); Array.Reverse(pincer); }
        u.Rigid(hand, Slab(MaterialSlot.Bone, 0.028f, 0.007f, hook), fist);
        u.Rigid(hand, Slab(tier >= Tier.Elite ? MaterialSlot.Trim : MaterialSlot.Armor, 0.026f, 0.006f, pincer), fist);
        if (tier >= Tier.Elite)
        {
            Vector2[] vein = [V(s * (w * 0.64f), 0.085f + (len * 0.14f)), V(s * (w * 1.44f), 0.085f + (len * 0.38f)),
                V(s * (w * 1.32f), 0.085f + (len * 0.74f)), V(s * (w * 0.28f), 0.085f + (len * 1.04f)),
                V(s * (w * 1.02f), 0.085f + (len * 0.70f)), V(s * (w * 1.08f), 0.085f + (len * 0.38f))];
            if (s < 0f) Array.Reverse(vein);
            u.Rigid(hand, Slab(MaterialSlot.Energy, 0.032f, 0.004f, vein), fist);
        }
        if (tier != Tier.Champion) return;
        Vector2[] spur = [V(s * (w * 0.32f), 0.02f), V(s * (w * 1.25f), -0.14f),
            V(s * (w * 0.72f), -0.22f), V(s * (w * 0.12f), -0.06f)];
        if (s < 0f) Array.Reverse(spur);
        u.Rigid(hand, Slab(MaterialSlot.Bone, 0.026f, 0.006f, spur), fist);
    }

    /// <summary>Applies the Abyssal Verdance palette in clean two-tone ramps and capped lime bioluminescence.</summary>
    private static UnitBuild OssuaryPalette(UnitBuild u) => u
        .Style(MaterialSlot.Armor, TwoTone.Of("#8a7f72", 0.09f, 0.04f))
        .Style(MaterialSlot.Plate, TwoTone.Of("#d8ccb0", 0.12f, 0.05f))
        .Style(MaterialSlot.Trim, TwoTone.Of("#9b6b8e", 0.11f, 0.05f))
        .Style(MaterialSlot.Cloth, TwoTone.Of("#4a3552", 0.10f, 0.04f))
        .Style(MaterialSlot.Bone, TwoTone.Of("#e6dcc0", 0.12f, 0.05f))
        .Style(MaterialSlot.Hide, TwoTone.Of("#64535f", 0.09f, 0.04f))
        .Style(MaterialSlot.Gunmetal, TwoTone.Of("#4c4552", 0.08f, 0.03f))
        .Style(MaterialSlot.Skin, HumanHead.Flesh("#a9b394"))
        .Glow(Rgb.FromHex("#9cff4a"))
        .Style(MaterialSlot.Energy, Kit.Ember("#9cff4a"))
        .Backdropped(Rgb.FromHex("#0e2226"));
}
