using System.Numerics;
using AstralBreach.Art.Units.Profile;
using PixelForge.Palette;
using PixelForge.Sdf;
using PixelForge.Shading;
using static Kit;
using static MutedStyles;

/// <summary>
/// Horizon Wraith (<c>horizon_wraith</c>): a tall, slender, legless astral wraith levitating cleanly above a
/// glowing magenta-and-gold horizon ring, draped in narrow tapered midnight spectral robes with refined gold
/// trim, a deep shadowed cowl with burning magenta eyes, and slender gauntleted hands gripping two long,
/// razor-sharp Horizon Void Swords. Standard glides tall and slim in its shadowed cowl with twin sleek Horizon
/// blades above a glowing horizon ring; Elite rises with swept gilded phantom horns, a tall upturned spectral
/// collar, slim armored bracers, flowing cloak-ribbons, and longer blazing twin Horizon greatswords; Champion
/// ascends as the Horizon Wraith Sovereign with a crisp circular magenta-and-gold horizon eclipse halo behind
/// the head, sweeping slender tattered cloak-ribbons, twin horizon rings beneath, and colossal blazing twin
/// Horizon greatswords.
/// </summary>
public static partial class Designs
{
    private static UnitBuild HorizonWraith(Tier tier)
    {
        bool elite = tier >= Tier.Elite, king = tier == Tier.Champion;
        var u = WraithPalette(new UnitBuild(Ual, UnitFaction.Void)
            .Standing("Idle_Loop", 0.3f)
            .Body(["head", "thigh.L", "thigh.R", "shin.L", "shin.R", "foot.L", "foot.R", "toe.L", "toe.R"],
                ("M_Main", MaterialSlot.Cloth), ("M_Joints", MaterialSlot.Abyss))
            .Paint(MaterialSlot.Abyss, "neck")
            .Paint(MaterialSlot.Armor, "upper_arm.L", "upper_arm.R", "forearm.L", "forearm.R")
            .Paint(MaterialSlot.Plate, [.. Hands.Of("hand.L"), .. Hands.Of("hand.R")])
            .Bone("head", 1.10f, 1.10f)
            .Bones(0.84f, 1.12f, "spine.001")
            .Bones(0.88f, 1.12f, "spine.002", "spine.003")
            .Bones(0.86f, 0.94f, "shoulder.L", "shoulder.R")
            .Bones(0.86f, 1.08f, "upper_arm.L", "upper_arm.R", "forearm.L", "forearm.R")
            .Bones(1.18f, 1.18f, [.. Hands.Of("hand.L"), .. Hands.Of("hand.R")])
            .Scaled(1.16f * tier.Size()));
        ChestSquare.Level(u);
        TokenStance.Square(u, headOn: true);
        u.Lifted(u.Lift + 0.34f);
        WraithPose(u);
        WraithCowlAndEclipse(u, elite, king);
        WraithSlenderRobeAndRing(u, elite, king);
        WraithSlenderRegalia(u, elite, king);
        WraithHorizonSwords(u, tier);
        return u;
    }

    private static UnitBuild WraithPalette(UnitBuild u) => u
        .Style(MaterialSlot.Armor, Dulled("#4a386c", 0.12f))
        .Style(MaterialSlot.Plate, Dulled("#c4b6e0", 0.14f))
        .Style(MaterialSlot.Trim, Dulled("#dfa854", 0.14f))
        .Style(MaterialSlot.Gold, Dulled("#f2c268", 0.14f))
        .Style(MaterialSlot.Cloth, SurfaceStyle.Matte(Rgb.FromHex("#1a1230")))
        .Style(MaterialSlot.Hide, SurfaceStyle.Matte(Rgb.FromHex("#2b1c48")))
        .Style(MaterialSlot.Gunmetal, Dulled("#302844", 0.10f))
        .Style(MaterialSlot.Abyss, SurfaceStyle.Matte(Rgb.FromHex("#07050e")))
        .Style(MaterialSlot.Energy, Capped("#ff46b4"))
        .Glow(Rgb.FromHex("#ff46b4"))
        .Backdropped(Rgb.FromHex("#160c26"));

    private static void WraithPose(UnitBuild u)
    {
        Posing.Mirror(u, ".R", "spine.003", "shoulder");
        Vector3 chest = (Limbs.Head(u, "upper_arm.L") + Limbs.Head(u, "upper_arm.R")) * 0.5f;
        foreach (float side in new[] { 1f, -1f })
        {
            string arm = side > 0f ? ".L" : ".R";
            Vector3 sh = Limbs.Head(u, "upper_arm" + arm);
            float rise = ScreenPlane.Lift(u, sh - chest) - 0.30f;
            Vector3 fist = sh + ScreenPlane.Mirrored(u, side, 0.34f, rise) + (ScreenPlane.Toward(u) * 0.22f);
            Limbs.Reach(u, arm, fist, ScreenPlane.Mirrored(u, side, 0.38f, -0.70f));
        }
    }

    private static void WraithCowlAndEclipse(UnitBuild u, bool elite, bool king)
    {
        u.With(
            new DeepCowl
            {
                Cloth = MaterialSlot.Cloth, Shadow = MaterialSlot.Abyss, Rim = MaterialSlot.Armor,
                Band = king ? MaterialSlot.Gold : MaterialSlot.Trim,
                Plating = elite ? MaterialSlot.Armor : null,
                Tail = king ? 1.30f : elite ? 1.05f : 0.85f,
                MantleSweep = 200f, MantleDepth = 0.72f, MantleWidth = 0.82f,
                ShoulderMantle = MaterialSlot.Hide,
            },
            Faces.BoneVisor(new Vector3(0f, 1.685f, DeepCowl.EyeDepth(0f, 1.685f)), "#ff46b4", "#fff0fa"));

        Matrix4x4 head = ViewerFrame.On(u, "head", new Vector3(0f, 1.76f, 0f));
        if (elite)
        {
            float s = king ? 1.32f : 1.04f;
            Vector3[] horn =
            [
                new(0.076f, 0.00f, 0.01f), new(0.132f * s, 0.055f * s, 0f),
                new(0.175f * s, 0.175f * s, -0.015f), new(0.140f * s, 0.295f * s, -0.02f),
            ];
            Symmetry.Pair(u, "head", Tube(king ? MaterialSlot.Gold : MaterialSlot.Trim, horn,
                [0.022f, 0.018f, 0.013f, 0.006f], 7), Id, head);
            Vector2[] peak = [V(-0.036f, 0.03f), V(0.036f, 0.03f), V(0.014f, 0.03f + (0.12f * s)),
                V(0f, 0.03f + (0.18f * s)), V(-0.014f, 0.03f + (0.12f * s))];
            u.Rigid("head", Slab(king ? MaterialSlot.Gold : MaterialSlot.Trim, 0.026f, 0.005f, peak),
                At(0f, 0f, 0.04f) * head);
        }

        if (king) WraithEclipseHalo(u);
    }

    private static void WraithEclipseHalo(UnitBuild u)
    {
        Matrix4x4 halo = ViewerFrame.On(u, "head", new Vector3(0f, 1.82f, 0f), 0.20f);
        u.Rigid("head", Torus.Of(MaterialSlot.Gold, 0.34f, 0.026f, 30, 8).Moved(Rot(90f)), halo);
        u.Rigid("head", Torus.Of(MaterialSlot.Energy, 0.28f, 0.020f, 26, 7).Moved(Rot(90f)),
            At(0f, 0f, 0.01f) * halo);
        foreach (float deg in new[] { 0f, 45f, 90f, 135f, 180f })
        {
            float a = deg * MathF.PI / 180f;
            float rLen = deg % 90f == 0f ? 0.14f : 0.095f;
            Shape ray = Slab(MaterialSlot.Energy, 0.024f, 0.005f,
                V(-0.026f, 0f), V(0.026f, 0f), V(0f, rLen));
            u.Rigid("head", ray.Moved(Matrix4x4.CreateRotationZ(a - (MathF.PI / 2f))
                * At(0.35f * MathF.Cos(a), 0.35f * MathF.Sin(a), 0f)), halo);
        }
    }

    private static void WraithSlenderRobeAndRing(UnitBuild u, bool elite, bool king)
    {
        float tipY = king ? 0.24f : elite ? 0.28f : 0.32f;
        Vector2[] slenderTail =
        [
            V(0.012f, tipY), V(0.068f, tipY + 0.16f), V(0.118f, 0.68f),
            V(0.132f, 0.96f), V(0.142f, 1.32f),
        ];
        u.Soft(Shell(MaterialSlot.Cloth, slenderTail, 0.015f, 360f, new(0.92f, 0.76f), 90f, 18),
            At(0f, 0f, -0.01f), "spine.002", "spine.001", "hips");
        for (int k = 0; k < 5; k++)
        {
            float a = (36f + (k * 72f)) * MathF.PI / 180f;
            float drop = king ? 0.36f : elite ? 0.30f : 0.24f;
            Shape ribbon = Slab(k % 2 == 0 ? MaterialSlot.Hide : MaterialSlot.Cloth, 0.016f, 0.004f,
                V(-0.044f, 0.02f), V(0.044f, 0.02f), V(0.016f, -drop * 0.75f), V(0f, -drop), V(-0.018f, -drop * 0.75f));
            u.Rigid("hips", ribbon.Moved(Rot(0f, (MathF.PI / 2f) - a) * Rot(10f)),
                At(0.130f * MathF.Cos(a), 0.78f, 0.105f * MathF.Sin(a)));
        }
        u.Rigid("hips", Shell(king ? MaterialSlot.Gold : MaterialSlot.Trim,
            [V(0.138f, 0.97f), V(0.148f, 1.03f)], 0.018f, 360f, new(0.94f, 0.80f), 90f, 20), Id);
        u.Rigid("hips", Slab(MaterialSlot.Energy, 0.028f, 0.004f, Polygons.Regular(4, 0.046f)),
            At(0f, 1.00f, 0.145f));

        // Sleek glowing magenta/gold horizon-ring visibly beneath the hovering robe-tail.
        Matrix4x4 frame = LimbFrame.Square(u, "hips", new Vector3(0f, 0.00f, 0f), ScreenPlane.Toward(u), Vector3.UnitY);
        Matrix4x4 disc = Rot(-64f, 0f, 0f) * frame;
        float r = king ? 0.30f : elite ? 0.25f : 0.20f;
        u.Rigid("hips", Torus.Of(MaterialSlot.Energy, r, 0.024f, 26, 8).Moved(Rot(90f)), disc);
        if (elite)
        {
            u.Rigid("hips", Torus.Of(MaterialSlot.Gold, r * 0.72f, 0.015f, 22, 6).Moved(Rot(90f)),
                At(0f, 0f, 0.008f) * disc);
        }
    }

    private static void WraithSlenderRegalia(UnitBuild u, bool elite, bool king)
    {
        Matrix4x4 chest = Symmetry.ChestFrame(u, 1.32f, 0.158f, "spine.002");
        float cr = king ? 0.082f : elite ? 0.072f : 0.062f;
        u.Rigid("spine.002", Torus.Of(king ? MaterialSlot.Gold : MaterialSlot.Trim, cr, 0.015f, 18, 6).Moved(Rot(90f)), chest);
        u.Rigid("spine.002", Stars.FourPoint(MaterialSlot.Energy, cr * 0.85f, 0.036f, 0.32f), chest);

        u.With(
            new Gauntlets { Plate = MaterialSlot.Armor, Trim = king ? MaterialSlot.Gold : MaterialSlot.Trim,
                Size = elite ? 0.96f : 0.88f, Banded = elite, ClosedCuff = true });
        if (!elite) return;
        u.With(
            new HighCollar { Plate = MaterialSlot.Armor, Trim = king ? MaterialSlot.Gold : MaterialSlot.Trim,
                Height = king ? 1.66f : 1.58f, Flare = king ? 1.24f : 1.14f, Width = 0.88f, Sweep = 154f },
            new DomePauldrons { Seat = Seat.On("shoulder.L").Then(At(0.01f, 0.01f, 0f)),
                Plate = MaterialSlot.Armor, Size = king ? 0.88f : 0.80f },
            new Cape { Cloth = MaterialSlot.Cloth, Trim = king ? MaterialSlot.Gold : MaterialSlot.Trim,
                Collar = false, Torn = true, Hem = king ? 0.26f : 0.32f,
                Flare = king ? 1.62f : 1.30f, Sweep = king ? 182f : 154f, BackOffset = 0.04f });
    }

    private static void WraithHorizonSwords(UnitBuild u, Tier tier)
    {
        MaterialSlot guardSlot = tier == Tier.Champion ? MaterialSlot.Gold : MaterialSlot.Trim;
        foreach (float side in new[] { 1f, -1f })
        {
            string hand = side > 0f ? "hand.L" : "hand.R";
            Vector3 point = Vector3.Normalize(
                ScreenPlane.Mirrored(u, side, 0.32f, -0.94f) + (ScreenPlane.Toward(u) * 0.14f));
            Matrix4x4 fist = StanceSpace.TurnedToward(u, hand, Hands.Grip(u, hand, point), ScreenPlane.Toward(u));
            u.Rigid(hand, Tube(MaterialSlot.Gunmetal, [new(0f, -0.14f, 0f), new(0f, 0.11f, 0f)], 0.016f, 7), fist);
            u.Rigid(hand, Spike(guardSlot, 0.025f, 0.08f, 6).Moved(Rot(180f)), At(0f, -0.14f, 0f) * fist);
            WraithSwordGuardAndBlade(u, hand, fist, tier);
        }
    }

    private static void WraithSwordGuardAndBlade(UnitBuild u, string hand, Matrix4x4 fist, Tier tier)
    {
        float len = tier == Tier.Champion ? 1.04f : tier == Tier.Elite ? 0.86f : 0.70f;
        float halfW = tier == Tier.Champion ? 0.056f : tier == Tier.Elite ? 0.048f : 0.040f;
        float guardW = tier == Tier.Champion ? 0.165f : tier == Tier.Elite ? 0.135f : 0.105f;
        MaterialSlot guardSlot = tier == Tier.Champion ? MaterialSlot.Gold : MaterialSlot.Trim;
        float root = 0.12f;
        Vector2[] guard =
        [
            V(-guardW, root + 0.03f), V(-0.032f, root + 0.018f), V(0f, root + 0.065f),
            V(0.032f, root + 0.018f), V(guardW, root + 0.03f), V(0.030f, root - 0.024f),
            V(0f, root - 0.036f), V(-0.030f, root - 0.024f),
        ];
        u.Rigid(hand, Slab(guardSlot, 0.030f, 0.006f, guard), fist);
        u.Rigid(hand, Ball(MaterialSlot.Energy, 0.026f, 8), At(0f, root + 0.006f, 0.016f) * fist);

        float tip = root + len, shoulder = root + (len * 0.80f), narrow = halfW * 0.72f;
        Vector2[] blade = [V(-halfW, root + 0.01f), V(halfW, root + 0.01f),
            V(narrow, shoulder), V(0f, tip), V(-narrow, shoulder)];
        u.Rigid(hand, Shape.BladeSlab(MaterialSlot.Plate, blade, 0.018f), fist);

        float edgeW = halfW + (tier == Tier.Champion ? 0.026f : tier == Tier.Elite ? 0.020f : 0.014f);
        float edgeN = narrow + (tier == Tier.Champion ? 0.022f : tier == Tier.Elite ? 0.016f : 0.012f);
        Vector2[] glow = [V(-edgeW, root + 0.04f), V(edgeW, root + 0.04f),
            V(edgeN, shoulder), V(0f, tip + 0.03f), V(-edgeN, shoulder)];
        u.Rigid(hand, Shape.BladeSlab(MaterialSlot.Energy, glow, 0.012f), fist);
        if (tier >= Tier.Elite)
        {
            Vector2[] fuller = [V(-halfW * 0.28f, root + 0.06f), V(halfW * 0.28f, root + 0.06f),
                V(halfW * 0.16f, root + (len * 0.66f)), V(0f, root + (len * 0.74f)),
                V(-halfW * 0.16f, root + (len * 0.66f))];
            u.Rigid(hand, Slab(MaterialSlot.Energy, 0.024f, 0.003f, fuller), fist);
        }
    }
}
