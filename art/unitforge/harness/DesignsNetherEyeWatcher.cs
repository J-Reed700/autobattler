using System.Numerics;
using AstralBreach.Art.Units.Profile;
using PixelForge.Palette;
using PixelForge.Sdf;
using PixelForge.Shading;
using static Kit;

/// <summary>
/// Eldritch Gaze (<c>nether_eye_watcher</c>): a floating tentacled Lovecraftian eye-horror on <see cref="FloatRig"/>.
/// A massive glaring glowing magenta-amethyst iris with a razor vertical slit pupil sits inside a scowling veined
/// obsidian-and-bone carapace shell, with five thick writhing barbed void-tentacles fanning beneath it. Elite adds
/// jagged pale-bone crown horns bursting from the carapace, armored side ridges, heavier barbed outer tentacles, and
/// an orbiting obsidian-and-magenta rune ring linked by arcane energy arcs; Champion erupts into an eldritch overseer
/// with towering curved bone crown-horns, a double intersecting cyan-magenta rune-ring array, and two flanking
/// satellite eyes suspended on writhing armored stalks.
/// </summary>
public static partial class Designs
{
    private static UnitBuild NetherEyeWatcher(Tier tier)
    {
        bool elite = tier >= Tier.Elite, champion = tier == Tier.Champion;
        var magRamp = new RampStyle(3, 0.22f, 0.04f, 6f, 1.25f);
        var cyanRamp = new RampStyle(3, 0.22f, 0.04f, 6f, 1.25f);
        var u = new UnitBuild(new FloatRig(0.68f, 1.62f, 2.22f), UnitFaction.Void)
            .Standing(ProceduralRig.Idle, 0f)
            .Style(MaterialSlot.Gunmetal, TwoTone.Of("#161124", 0.10f, 0.04f))
            .Style(MaterialSlot.Hide, TwoTone.Of("#2e1e48", 0.10f, 0.05f))
            .Style(MaterialSlot.Armor, TwoTone.Of("#4a2c70", 0.11f, 0.05f))
            .Style(MaterialSlot.Plate, TwoTone.Of("#7a58a8", 0.10f, 0.05f))
            .Style(MaterialSlot.Bone, TwoTone.Of("#c8bdda", 0.08f, 0.03f))
            .Style(MaterialSlot.Trim, TwoTone.Of("#b45cff", 0.12f, 0.05f))
            .Style(MaterialSlot.Abyss, SurfaceStyle.Matte(Rgb.FromHex("#07040d")))
            .Style(MaterialSlot.Energy, new SurfaceStyle(
                PaletteRamp.Create(Rgb.FromHex("#ff2e93"), magRamp), 0f, 1f, true))
            .Style(MaterialSlot.Crystal, new SurfaceStyle(
                PaletteRamp.Create(Rgb.FromHex("#4ef2ff"), cyanRamp), 0f, 1f, true))
            .Glow(Rgb.FromHex("#ff2e93"))
            .Backdropped(Rgb.FromHex("#12081c"))
            .Scaled(1.06f * tier.Size());

        Matrix4x4 body = ViewerFrame.On(u, "body", new Vector3(0f, 1.26f, 0f));
        AttachEyeWatcherCarapace(u, body, elite, champion);
        AttachEyeWatcherTentacles(u, body, elite, champion);
        if (elite) AttachEyeWatcherRingsAndHorns(u, body, champion);
        if (champion) AttachEyeWatcherSatellites(u, body);
        return u;
    }

    private static void AttachEyeWatcherCarapace(UnitBuild u, Matrix4x4 body, bool elite, bool champion)
    {
        float r = champion ? 0.40f : elite ? 0.37f : 0.34f;
        // Eerie pale-lavender cosmic sclera framed tightly by heavy scowling obsidian-violet eyelids!
        u.Rigid("body", Ball(MaterialSlot.Bone, r * 0.86f, r * 0.78f, r * 0.78f, 18, 12),
            At(0f, 0f, 0.05f) * body);
        u.Rigid("body", Ball(MaterialSlot.Gunmetal, r * 1.04f, r * 1.00f, r * 0.92f, 16, 10),
            At(0f, 0.02f, -0.09f) * body);

        // Fierce scowling upper brow eyelid + lower muscular fold giving an unmistakable menacing almond glare.
        Vector3[] upperLid = new Curve(
            new(-r * 0.98f, 0.06f, 0.05f), new(-r * 0.44f, r * 0.72f, 0.22f),
            new(r * 0.44f, r * 0.72f, 0.22f), new(r * 0.98f, 0.06f, 0.05f)).Path(9);
        u.Rigid("body", Tube(MaterialSlot.Armor, upperLid, 0.078f, 8), body);
        Vector3[] lowerLid = new Curve(
            new(-r * 0.96f, -0.04f, 0.05f), new(-r * 0.44f, -r * 0.72f, 0.20f),
            new(r * 0.44f, -r * 0.72f, 0.20f), new(r * 0.96f, -0.04f, 0.05f)).Path(9);
        u.Rigid("body", Tube(MaterialSlot.Hide, lowerLid, 0.072f, 8), body);

        // Veined pale-bone brow crests and outer carapace ribs hugging the eye shell.
        Symmetry.Pair(u, "body", [
            Tube(MaterialSlot.Bone, [new(r * 0.44f, r * 0.74f, 0.03f), new(r * 0.96f, r * 0.48f, -0.02f),
                new(r * 1.12f, 0.02f, -0.06f), new(r * 0.86f, -r * 0.60f, -0.04f)],
                [0.032f, 0.040f, 0.042f, 0.030f], 7),
            Spike(MaterialSlot.Bone, 0.036f, elite ? 0.24f : 0.16f, 5)
                .Moved(Rot(0f, 0f, -68f) * At(r * 1.04f, r * 0.18f, -0.04f)),
        ], Id, body);

        // Massive glaring magenta-amethyst iris + vertical black slit pupil stamped cleanly on the eyeball front.
        Vector3 eyeAt = Vector3.Transform(new Vector3(0f, 0f, 0.05f + (r * 0.78f)), body);
        Vector3 eyeNorm = Vector3.Normalize(Vector3.TransformNormal(Vector3.UnitZ, body));
        u.With(Faces.NetherEldritchEye(eyeAt, eyeNorm) with { Seat = Seat.On("body") });
    }

    private static void AttachEyeWatcherTentacles(UnitBuild u, Matrix4x4 body, bool elite, bool champion)
    {
        float len = champion ? 1.10f : elite ? 1.00f : 0.90f;
        float g = champion ? 1.14f : elite ? 1.06f : 1f;
        Vector3[] center = new Curve(
            new(0f, -0.28f, -0.02f), new(-0.08f, -0.58f, 0.04f),
            new(0.10f, -0.84f * len, 0.06f), new(-0.04f, -1.04f * len, 0.08f)).Path(8);
        u.Rigid("body", Tube(MaterialSlot.Hide, center,
            [0.082f * g, 0.074f * g, 0.064f * g, 0.054f * g, 0.046f * g, 0.038f * g, 0.030f * g, 0.022f], 8), body);
        u.Rigid("body", Spike(MaterialSlot.Bone, 0.028f, 0.14f, 5).Moved(Rot(180f)), At(center[^1]) * body);

        AttachPairedTentacle(u, body, (0.17f, 0.30f, len * 0.98f, g), MaterialSlot.Hide, MaterialSlot.Energy, elite);
        AttachPairedTentacle(u, body, (0.30f, 0.62f, len * 0.88f, g), MaterialSlot.Armor, MaterialSlot.Crystal, elite);
    }

    private static void AttachPairedTentacle(
        UnitBuild u, Matrix4x4 body, (float Root, float Spread, float Len, float Girth) spec,
        MaterialSlot skin, MaterialSlot node, bool elite)
    {
        float g = spec.Girth;
        Vector3[] pts = new Curve(
            new(spec.Root, -0.22f, -0.04f), new(spec.Spread * 0.72f, -0.50f, 0.02f),
            new(spec.Spread * 1.06f, -0.78f * spec.Len, 0.06f), new(spec.Spread * 0.86f, -1.02f * spec.Len, 0.08f)).Path(8);
        float[] radii =
            [0.074f * g, 0.066f * g, 0.058f * g, 0.050f * g, 0.042f * g, 0.034f * g, 0.028f * g, 0.020f];
        Symmetry.Pair(u, "body", [
            Tube(skin, pts, radii, 7),
            Ball(node, 0.036f * g, 7).Moved(At(pts[3] + new Vector3(-0.02f, 0f, 0.03f))),
            Ball(node, 0.030f * g, 7).Moved(At(pts[5] + new Vector3(-0.02f, 0f, 0.03f))),
            Spike(MaterialSlot.Bone, 0.026f, elite ? 0.16f : 0.11f, 5).Moved(Rot(180f, 0f, -18f) * At(pts[^1])),
        ], Id, body);
    }

    private static void AttachEyeWatcherRingsAndHorns(UnitBuild u, Matrix4x4 body, bool champion)
    {
        // Jagged pale-bone crown-horns bursting upward from the obsidian carapace with clean cell margin.
        float h = champion ? 1.24f : 1.02f;
        Vector3[] crownHorn = new Curve(
            new(0.16f, 0.28f, -0.06f), new(0.32f * h, 0.42f * h, -0.06f),
            new(0.36f * h, 0.60f * h, -0.04f), new(0.24f * h, 0.72f * h, -0.02f)).Path(6);
        Symmetry.Pair(u, "crown", [
            Tube(MaterialSlot.Bone, crownHorn, [0.052f, 0.044f, 0.036f, 0.028f, 0.022f, 0.014f], 7),
            Spike(MaterialSlot.Gunmetal, 0.042f, 0.24f * h, 5).Moved(Rot(0f, 0f, -38f) * At(0.28f, 0.24f, -0.08f)),
        ], Id, body);
        u.Rigid("crown", Spike(MaterialSlot.Energy, 0.042f, champion ? 0.30f : 0.22f, 5),
            At(0f, 0.34f, -0.04f) * body);

        float ringR = champion ? 0.62f : 0.54f;
        Matrix4x4 ringAt = Rot(14f, 0f, -20f) * At(0f, 0.02f, -0.10f) * body;
        u.Rigid("body", Torus.Of(MaterialSlot.Gunmetal, ringR, 0.040f, 28, 8).Moved(Rot(90f)), ringAt);
        u.Rigid("body", Torus.Of(MaterialSlot.Energy, ringR * 0.90f, 0.024f, 28, 7).Moved(Rot(90f)),
            At(0f, 0f, 0.024f) * ringAt);
        Symmetry.Pair(u, "body", [
            Tube(MaterialSlot.Energy, [new(0.34f, 0f, 0f), new(ringR, 0f, 0f)], 0.028f, 6),
            Slab(MaterialSlot.Bone, 0.034f, 0.006f, V(-0.04f, -0.05f), V(0.04f, -0.05f), V(0f, 0.09f))
                .Moved(At(ringR, 0f, 0.02f)),
        ], Id, ringAt);

        if (!champion) return;
        Matrix4x4 ring2 = Rot(-16f, 0f, 22f) * At(0f, 0.02f, -0.12f) * body;
        u.Rigid("body", Torus.Of(MaterialSlot.Crystal, ringR * 1.12f, 0.028f, 30, 7).Moved(Rot(90f)), ring2);
        u.Rigid("body", Tube(MaterialSlot.Crystal, [new(0f, 0.34f, 0f), new(0f, ringR * 1.12f, 0f)], 0.026f, 6), ring2);
    }

    private static void AttachEyeWatcherSatellites(UnitBuild u, Matrix4x4 body)
    {
        Vector3[] stalk = new Curve(
            new(0.34f, 0.06f, -0.04f), new(0.56f, 0.16f, -0.02f),
            new(0.68f, 0.30f, 0.02f), new(0.72f, 0.40f, 0.06f)).Path(6);
        Vector3 tip = stalk[^1];
        Symmetry.Pair(u, "body", [
            Tube(MaterialSlot.Armor, stalk, [0.056f, 0.048f, 0.042f, 0.038f, 0.034f, 0.032f], 7),
            Ball(MaterialSlot.Gunmetal, 0.125f, 0.125f, 0.115f, 10, 7).Moved(At(tip + new Vector3(0f, 0f, -0.02f))),
            Ball(MaterialSlot.Bone, 0.105f, 0.105f, 0.095f, 10, 7).Moved(At(tip + new Vector3(0f, 0f, 0.02f))),
            Ball(MaterialSlot.Energy, 0.072f, 0.078f, 0.058f, 9, 6).Moved(At(tip + new Vector3(0f, 0f, 0.072f))),
            Box(MaterialSlot.Abyss, 0.024f, 0.095f, 0.044f, 0.004f).Moved(At(tip + new Vector3(0f, 0f, 0.116f))),
        ], Id, body);
    }
}
