using System.Numerics;
using AstralBreach.Art.Units.Profile;
using PixelForge.Palette;
using PixelForge.Sdf;
using PixelForge.Shading;
using static Kit;
using static MutedStyles;

/// <summary>
/// Phase Stalker (<c>phase_stalker</c>): an iconic Chrono phase-assassin standing in a poised upright duelist stance
/// (with the <c>Jump_Land</c> crouch tilted cleanly upright) clad in a sleek layered teal-and-charcoal armored cuirass
/// with a centered glowing cyan phase-core emblem, continuous gilded waist belt, armored greaves, back-swept shadow
/// cloak, and an angular hooded visor-helm with crisp twin glowing cyan eyes. Standard wields gleaming curved twin
/// phase-katars; Elite layers on gilded shoulder pauldrons, a gunmetal plackart, armored tassets, vambraces, gilded
/// brow trim, and longer glowing-edged phase-falchions; Champion ascends with an integrated crested-horned shadow-helm,
/// a sleek spectral cyan chrono-arc behind the shoulders, a sweeping split shadow-cloak, and blazing twin
/// chrono-twinblades.
/// </summary>
public static partial class Designs
{
    private static UnitBuild PhaseStalker(Tier tier)
    {
        bool elite = tier >= Tier.Elite, king = tier == Tier.Champion;
        float girth = king ? 1.08f : elite ? 1.04f : 1f;
        var u = StylePhaseStalker(new UnitBuild(Ual, UnitFaction.Chrono))
            .Standing("Jump_Land", 0.3f)
            .Body(["head"], ("M_Main", MaterialSlot.Hide), ("M_Joints", MaterialSlot.Gunmetal))
            .Paint(MaterialSlot.Cloth, "neck")
            .Paint(MaterialSlot.Gunmetal, [.. Hands.Of("hand.L"), .. Hands.Of("hand.R")])
            .Bones(0.96f * girth, 1f, "spine.001", "spine.002", "spine.003")
            .Bones(0.96f * girth, 0.86f, "shoulder.L", "shoulder.R")
            .Bones(0.98f * girth, 1f, "upper_arm.L", "upper_arm.R", "forearm.L", "forearm.R")
            .Bones(1.02f * girth, 1f, "thigh.L", "thigh.R", "shin.L", "shin.R")
            .Bones(1.06f, 1.06f, "hand.L", "hand.R")
            .Tilt("spine.001", -12f).Tilt("spine.002", -16f).Tilt("spine.003", -14f).Tilt("neck", -10f)
            .Scaled(tier.Size());
        ChestSquare.Level(u);
        AlignChest(u);
        TokenStance.Square(u, knees: 16f, headOn: true);
        PhaseStalkerPose(u);
        AttachPhaseStalkerArmor(u, elite, king);
        AttachPhaseStalkerHead(u, elite, king);
        AttachPhaseStalkerBlades(u, tier);
        if (king) AttachPhaseStalkerChronoArc(u);
        return u;
    }

    private static UnitBuild StylePhaseStalker(UnitBuild u) => u
        .Style(MaterialSlot.Cloth, SurfaceStyle.Matte(Rgb.FromHex("#132b36")))
        .Style(MaterialSlot.Hide, SurfaceStyle.Matte(Rgb.FromHex("#243640")))
        .Style(MaterialSlot.Armor, Dulled("#2f7a82", 0.14f))
        .Style(MaterialSlot.Plate, SurfaceStyle.Metal(Rgb.FromHex("#b8ccd0")))
        .Style(MaterialSlot.Trim, Dulled("#d9ae52", 0.12f))
        .Style(MaterialSlot.Gold, Dulled("#ecc466", 0.12f))
        .Style(MaterialSlot.Gunmetal, Dulled("#384750", 0.10f))
        .Style(MaterialSlot.Abyss, SurfaceStyle.Matte(Rgb.FromHex("#071014")))
        .Style(MaterialSlot.Energy, Capped("#4df8de"))
        .Glow(Rgb.FromHex("#4df8de"))
        .Backdropped(Rgb.FromHex("#0c2028"));

    private static void PhaseStalkerPose(UnitBuild u)
    {
        // Clean poised upright dual-blade guard: natural arms beside ribs, forearms angled cleanly outward and forward.
        Vector3 chest = (Limbs.Head(u, "upper_arm.L") + Limbs.Head(u, "upper_arm.R")) * 0.5f;
        Vector3 toward = ScreenPlane.Toward(u);
        foreach (float side in new[] { 1f, -1f })
        {
            string arm = side > 0f ? ".L" : ".R";
            Vector3 sh = Limbs.Head(u, "upper_arm" + arm);
            float lift = ScreenPlane.Lift(u, sh - chest);
            float dy = side > 0f ? -0.34f : -0.38f;
            Vector3 fist = sh + ScreenPlane.Mirrored(u, side, 0.25f, dy + lift) + (toward * 0.24f);
            Limbs.Reach(u, arm, fist, ScreenPlane.Mirrored(u, side, 0.34f, -0.68f));
            Hands.Curl(u, "hand" + arm, 72f);
        }
    }

    private static void AttachPhaseStalkerArmor(UnitBuild u, bool elite, bool king)
    {
        MaterialSlot trim = king ? MaterialSlot.Gold : MaterialSlot.Trim;
        u.With(
            new Breastplate { Plate = MaterialSlot.Armor, Trim = trim, Keel = null,
                Width = king ? 1.04f : elite ? 0.98f : 0.92f, BoldCollar = true,
                Plackart = elite ? MaterialSlot.Gunmetal : null, PlackartTrim = elite },
            new Tassets { Plate = MaterialSlot.Armor, Trim = trim, Belt = MaterialSlot.Gunmetal,
                Size = king ? 0.98f : 0.90f, Tabard = MaterialSlot.Cloth },
            new LimbPlate { Bone = "forearm.L", Span = new(0.18f, 0.86f),
                Radii = new(elite ? 0.062f : 0.056f, elite ? 0.052f : 0.048f),
                Plate = MaterialSlot.Armor, Rim = trim },
            new Gauntlets { Plate = MaterialSlot.Gunmetal, Trim = trim, Size = 1.04f });
        AttachPhaseStalkerGreavesAndCloak(u, elite, king, trim);
        AttachPhaseStalkerCore(u, elite, king);
    }

    private static void AttachPhaseStalkerGreavesAndCloak(UnitBuild u, bool elite, bool king, MaterialSlot trim)
    {
        u.With(
            new Greaves { Plate = MaterialSlot.Armor, Trim = trim,
                Knee = elite ? MaterialSlot.Gold : MaterialSlot.Gunmetal, Pointed = elite,
                Girth = king ? 1.08f : 1.02f, Sabatons = king ? 1.12f : 1.04f },
            new Cape { Cloth = MaterialSlot.Cloth, Trim = elite ? trim : MaterialSlot.Armor,
                Collar = false, Torn = !king, Panels = king ? 2 : 1, BackOffset = 0.055f,
                Hem = king ? 0.22f : elite ? 0.34f : 0.48f, Flare = king ? 2.10f : elite ? 1.72f : 1.38f });
        if (elite)
        {
            u.With(new PlatePauldrons { Seat = Seat.On("shoulder.L"), Plate = MaterialSlot.Armor,
                Trim = trim, Lames = king ? 2 : 1, Size = king ? 1.02f : 0.88f, Tip = 32f,
                Offset = new Vector3(0.024f, 0.014f, -0.01f) });
        }
    }

    private static void AttachPhaseStalkerCore(UnitBuild u, bool elite, bool king)
    {
        // Crisp centered cyan phase-core emblem on the upper cuirass and a clean gilded buckle over the waist seam.
        MaterialSlot trim = king ? MaterialSlot.Gold : MaterialSlot.Trim;
        Matrix4x4 chest = CenteredStalkerChest(u, 1.34f, king ? 0.214f : elite ? 0.206f : 0.198f);
        float rx = king ? 0.072f : elite ? 0.062f : 0.054f;
        float ry = king ? 0.094f : elite ? 0.082f : 0.070f;
        Vector2[] outer = [V(0f, ry), V(rx, 0f), V(0f, -ry), V(-rx, 0f)];
        Vector2[] inner = [V(0f, ry * 0.72f), V(rx * 0.72f, 0f), V(0f, -ry * 0.72f), V(-rx * 0.72f, 0f)];
        Vector2[] gem = [V(0f, ry * 0.48f), V(rx * 0.48f, 0f), V(0f, -ry * 0.48f), V(-rx * 0.48f, 0f)];
        u.Rigid("spine.002", Slab(trim, 0.036f, 0.006f, outer), chest);
        u.Rigid("spine.002", Slab(MaterialSlot.Abyss, 0.044f, 0.004f, inner), chest);
        u.Rigid("spine.002", Slab(MaterialSlot.Energy, 0.052f, 0.004f, gem), chest);

        Matrix4x4 waist = CenteredStalkerChest(u, 1.015f, king ? 0.194f : elite ? 0.188f : 0.172f, "spine.001");
        float bw = king ? 0.052f : elite ? 0.046f : 0.040f;
        u.Rigid("spine.001", Box(trim, bw * 2f, 0.052f, 0.036f, 0.006f), waist);
        u.Rigid("spine.001", Box(MaterialSlot.Gunmetal, bw * 1.15f, 0.028f, 0.042f, 0.004f), waist);
    }

    private static Matrix4x4 CenteredStalkerChest(UnitBuild u, float y, float forward, string bone = "spine.002")
    {
        Matrix4x4 chest = Symmetry.ChestFrame(u, y, forward, bone);
        Vector3 headAt = StanceSpace.Posed(u, "head", new Vector3(0f, 1.712f, 0.134f));
        Vector3 mid = (Limbs.Head(u, "upper_arm.L") + Limbs.Head(u, "upper_arm.R")) * 0.5f;
        float alignX = Vector3.Dot(headAt - mid, ScreenPlane.Across(u));
        return At(alignX, 0f, 0f) * chest;
    }

    private static void AttachPhaseStalkerHead(UnitBuild u, bool elite, bool king)
    {
        // Angular shadowed visor-helm under a crisp open-front hood; upgrades to a horned shadow-helm on Champion.
        u.With(
            new Greathelm { Metal = MaterialSlot.Gunmetal, Trim = king ? MaterialSlot.Gold : MaterialSlot.Trim,
                Hem = MaterialSlot.Cloth, Dome = king ? 0.92f : 0.78f, Drop = 0.92f, Flare = -0.04f,
                Ridge = elite, Brow = 0.010f, Tee = false, Nasal = MaterialSlot.Gunmetal,
                Slit = MaterialSlot.Abyss, Visor = 0.030f, VisorSweep = 104f, Recess = MaterialSlot.Abyss },
            Faces.ExpVisorEyes(new Vector3(0f, 1.712f, 0.134f), "#4df8de", "#ecfffc"));
        if (!king)
        {
            Seat hood = Seat.On("head").Resized(new Vector3(0f, 1.56f, -0.01f), 1.12f);
            u.With(new Hood { Seat = hood, Cloth = MaterialSlot.Cloth,
                Trim = elite ? MaterialSlot.Trim : MaterialSlot.Armor });
            return;
        }
        Matrix4x4 crown = ViewerFrame.On(u, "head", new Vector3(0f, 1.80f, 0.01f));
        Vector2[] crest = [V(-0.024f, 0.02f), V(0.024f, 0.02f), V(0.016f, 0.13f), V(0f, 0.19f), V(-0.016f, 0.13f)];
        u.Rigid("head", Slab(MaterialSlot.Gold, 0.032f, 0.006f, crest), crown);
        u.Rigid("head", Box(MaterialSlot.Energy, 0.016f, 0.075f, 0.038f, 0.004f), At(0f, 0.10f, 0.004f) * crown);
        foreach (float side in new[] { -1f, 1f })
        {
            Vector3[] horn = [new(side * 0.085f, -0.02f, 0.02f), new(side * 0.165f, 0.02f, 0.01f),
                new(side * 0.235f, 0.11f, -0.02f), new(side * 0.205f, 0.20f, -0.04f)];
            u.Rigid("head", Tube(MaterialSlot.Armor, horn, [0.028f, 0.024f, 0.017f, 0.006f], 8), crown);
            u.Rigid("head", Ball(MaterialSlot.Gold, 0.026f, 8), At(horn[0]) * crown);
        }
    }

    private static void AttachPhaseStalkerChronoArc(UnitBuild u)
    {
        // Sleek camera-plane spectral cyan chrono-arc framing behind the Champion's shoulders (NO floating crown).
        Matrix4x4 back = ViewerFrame.On(u, "spine.003", new Vector3(0f, 1.50f, 0f), 0.24f);
        const float Radius = 0.41f;
        const int Steps = 14;
        Vector3[] arc = [.. Enumerable.Range(0, Steps + 1).Select(k =>
        {
            float rad = (-18f + (216f * k / Steps)) * MathF.PI / 180f;
            return new Vector3(Radius * MathF.Cos(rad), Radius * MathF.Sin(rad), 0f);
        })];
        float[] radii = [.. Enumerable.Range(0, Steps + 1).Select(k =>
            0.012f + (0.018f * MathF.Sin(k / (float)Steps * MathF.PI)))];
        u.Rigid("spine.003", Tube(MaterialSlot.Gold, arc, radii, 8), back);
        u.Rigid("spine.003", Tube(MaterialSlot.Energy, [.. arc.Select(p => p * 0.88f)],
            [.. radii.Select(r => r * 0.72f)], 8), back);
        foreach (float deg in new[] { 16f, 56f, 124f, 164f })
        {
            float rad = deg * MathF.PI / 180f;
            Vector3 at = new(Radius * MathF.Cos(rad), Radius * MathF.Sin(rad), 0f);
            u.Rigid("spine.003", Spike(MaterialSlot.Energy, 0.022f, 0.095f, 5),
                Rot(0f, 0f, deg - 90f) * At(at) * back);
        }
    }

    private static void AttachPhaseStalkerBlades(UnitBuild u, Tier tier)
    {
        foreach (float side in new[] { 1f, -1f }) AttachOnePhaseBlade(u, side, tier);
    }

    private static void AttachOnePhaseBlade(UnitBuild u, float side, Tier tier)
    {
        bool elite = tier >= Tier.Elite, king = tier == Tier.Champion;
        float len = king ? 0.62f : elite ? 0.48f : 0.36f, wid = king ? 0.092f : elite ? 0.078f : 0.062f;
        string hand = side > 0f ? "hand.L" : "hand.R";
        Vector3 aim = Vector3.Normalize(ScreenPlane.Mirrored(u, side, 0.64f, 0.77f));
        Matrix4x4 fist = StanceSpace.TurnedToward(u, hand, Hands.Grip(u, hand, aim), ScreenPlane.Toward(u));
        u.Rigid(hand, Tube(MaterialSlot.Gunmetal, [new(0f, -0.10f, 0f), new(0f, 0.10f, 0f)], 0.015f, 7), fist);
        u.Rigid(hand, Ball(MaterialSlot.Gold, 0.022f, 8), At(0f, -0.11f, 0f) * fist);
        u.Rigid(hand, Box(MaterialSlot.Trim, wid * 1.45f, 0.026f, 0.036f, 0.005f), At(0f, 0.10f, 0f) * fist);
        Vector2[] blade = [V(-side * wid * 0.42f, 0.11f), V(side * wid * 0.55f, 0.11f),
            V(side * wid * 0.88f, 0.11f + (len * 0.48f)), V(side * wid * 0.35f, 0.11f + len),
            V(-side * wid * 0.28f, 0.11f + (len * 0.74f)), V(-side * wid * 0.46f, 0.11f + (len * 0.34f))];
        if (side < 0f) Array.Reverse(blade);
        u.Rigid(hand, Slab(king ? MaterialSlot.Energy : MaterialSlot.Plate, 0.020f, 0.005f, blade), fist);
        if (elite)
        {
            Vector3[] edge = [new(side * wid * 0.55f, 0.13f, 0f), new(side * wid * 0.90f, 0.11f + (len * 0.48f), 0f),
                new(side * wid * 0.36f, 0.11f + len, 0f)];
            u.Rigid(hand, Tube(king ? MaterialSlot.Plate : MaterialSlot.Energy, edge, 0.014f, 6, 0.5f,
                Vector3.UnitZ), fist);
        }
        if (!king) return;
        u.Rigid(hand, Spike(MaterialSlot.Energy, 0.022f, 0.22f, 5), Rot(180f) * At(0f, -0.11f, 0f) * fist);
        u.Rigid(hand, Ball(MaterialSlot.Energy, 0.026f, 8), At(0f, 0.11f, 0.020f) * fist);
    }
}
