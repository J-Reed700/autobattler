using System.Numerics;
using AstralBreach.Art.Units.Profile;
using PixelForge.Palette;
using PixelForge.Sdf;
using PixelForge.Shading;
using static Kit;
using static MutedStyles;

/// <summary>
/// Swarm Mite (<c>enemy_swarm_mite</c>): a compact spiky bio-mechanical Swarm tick/crawler on <see cref="SpiderRig"/>.
/// Six hooked gunmetal tick legs with sharp knee spurs surround a compact dark-crimson and brushed-steel armored
/// dome housing a glowing amber-orange bio-mechanical dorsal reactor core, bristling with radial carapace spines
/// and a recessed <see cref="MaterialSlot.Abyss"/> anterior optic visor flanked by twin short steel pinchers.
/// Elite clads the flanks in flared brushed-steel armour plates, doubles the carapace spikes, armours the leg
/// femurs, and swells the core; Champion raises a tall crown of swept steel dorsal horns and an iron-rimmed
/// reactor spire around an enlarged blazing dorsal core with horned brow plating and heavier mandibles.
/// </summary>
public static partial class Designs
{
    private static LegPlan MiteLegs()
    {
        float f = Faceted.Viewer;
        return new LegPlan(
            [f + 50f, f - 50f, f + 92f, f - 92f, f + 138f, f - 138f],
            Hip: V(0.22f, 0.25f),
            Knee: V(0.46f, 0.43f),
            Ankle: V(0.56f, 0.11f),
            Toe: V(0.50f, 0f));
    }

    private static UnitBuild SwarmMite(Tier tier)
    {
        bool elite = tier >= Tier.Elite, champion = tier == Tier.Champion;
        var coreGlow = new RampStyle(Steps: 3, ShadowDrop: 0.24f, HighlightLift: 0.02f,
            HueShiftDegrees: 6f, ChromaScale: 1.30f);
        var u = new UnitBuild(new SpiderRig(MiteLegs(), hub: 0.26f, top: 0.68f), UnitFaction.Kinetic)
            .Standing(ProceduralRig.Idle, 0f)
            .Glow(Rgb.FromHex("#ff661c"))
            .Style(MaterialSlot.Armor, TwoTone.Of("#7a3442", 0.09f, 0.05f))
            .Style(MaterialSlot.Hide, TwoTone.Of("#4c2634", 0.08f, 0.04f))
            .Style(MaterialSlot.Plate, TwoTone.Of("#a8a2ac", 0.10f, 0.05f))
            .Style(MaterialSlot.Trim, SurfaceStyle.Metal(Rgb.FromHex("#d68840")))
            .Style(MaterialSlot.Gunmetal, TwoTone.Of("#3e3c46", 0.07f, 0.04f))
            .Style(MaterialSlot.Abyss, SurfaceStyle.Matte(Rgb.FromHex("#08060e")))
            .Style(MaterialSlot.Energy, new SurfaceStyle(
                PaletteRamp.Create(Rgb.FromHex("#ff661c"), coreGlow), 0f, 1f, true))
            .Style(MaterialSlot.Lava, Capped("#ff4e14"))
            .Backdropped(Rgb.FromHex("#281218"))
            .Scaled(0.56f * tier.Size());

        MiteLegsAndSpurs(u, elite, champion);
        Matrix4x4 view = ViewerFrame.On(u, "body", new Vector3(0f, 0.28f, 0f));
        MiteBodyAndCore(u, view, elite, champion);
        MiteFaceAndMandibles(u, view, elite, champion);
        if (champion) MiteSpineCrown(u, view);
        return u;
    }

    private static void MiteLegsAndSpurs(UnitBuild u, bool elite, bool champion)
    {
        float fR = champion ? 0.052f : elite ? 0.046f : 0.040f;
        float tR = champion ? 0.036f : elite ? 0.032f : 0.028f;
        u.With(new JointedLegs
        {
            Femur = fR,
            Tibia = tR,
            Slot = MaterialSlot.Gunmetal,
            Armour = elite ? MaterialSlot.Armor : null,
            Trim = elite ? MaterialSlot.Plate : null,
        });
        for (int k = 1; k <= 6; k++)
        {
            string shin = LegBones.Shin(k);
            Vector3 knee = u.Rig.Head[u.Rig[shin]];
            Vector3 hip = u.Rig.Head[u.Rig[LegBones.Thigh(k)]];
            Vector3 spoke = Vector3.Normalize((knee - hip) with { Y = 0f });
            u.Rigid(shin, Spike(MaterialSlot.Plate, fR * 0.62f, elite ? 0.135f : 0.095f, 5)
                .Moved(Matrix4x4.CreateFromQuaternion(Between(Vector3.UnitY,
                    Vector3.Normalize(Vector3.UnitY + (spoke * 0.30f)))) * At(knee)), Id);
        }
    }

    private static void MiteBodyAndCore(UnitBuild u, Matrix4x4 view, bool elite, bool champion)
    {
        float g = champion ? 1.16f : elite ? 1.09f : 1f;
        u.Rigid("body", Ball(MaterialSlot.Hide, 0.31f * g, 0.16f * g, 0.29f * g, 14, 8), view);
        u.Rigid("body", Ball(MaterialSlot.Armor, 0.29f * g, 0.14f * g, 0.27f * g, 14, 8),
            At(0f, 0.07f * g, -0.02f) * view);

        // Glowing bio-mechanical dorsal reactor core framed in a dark metal collar & side ribs.
        float coreR = champion ? 0.160f : elite ? 0.142f : 0.125f;
        Matrix4x4 coreAt = At(0f, 0.16f * g, -0.03f) * view;
        u.Rigid("body", Cyl(MaterialSlot.Gunmetal, coreR * 1.20f, 0.085f, 12, 0.01f),
            At(0f, -0.02f, 0f) * coreAt);
        u.Rigid("body", Ball(MaterialSlot.Energy, coreR, coreR * 1.04f, coreR, 12, 8),
            At(0f, 0.03f, 0f) * coreAt);
        Symmetry.Pair(u, "body", Tube(MaterialSlot.Plate,
            [new(coreR * 0.96f, -0.04f, 0.02f), new(coreR * 1.06f, 0.06f, 0.02f),
                new(coreR * 0.50f, coreR * 0.96f, 0.01f)],
            [0.028f, 0.026f, 0.020f], 6), Id, coreAt);

        // Radial carapace spikes bristling from the flanks.
        Symmetry.Pair(u, "body", Spike(MaterialSlot.Plate, 0.036f, elite ? 0.20f : 0.15f, 5)
            .Moved(Rot(0f, 0f, -56f)), At(0.24f * g, 0.12f, 0.04f), view);
        Symmetry.Pair(u, "body", Spike(MaterialSlot.Plate, 0.034f, elite ? 0.19f : 0.14f, 5)
            .Moved(Rot(-18f, 0f, -40f)), At(0.20f * g, 0.15f, -0.14f), view);

        if (!elite) return;
        Vector2[] flank = [V(0.14f, -0.04f), V(0.40f * g, -0.02f), V(0.36f * g, 0.14f), V(0.14f, 0.16f)];
        Symmetry.Pair(u, "body", Slab(MaterialSlot.Plate, 0.18f, 0.016f, flank),
            At(0f, 0.04f, -0.02f), view);
        Symmetry.Pair(u, "body", Spike(MaterialSlot.Plate, 0.030f, 0.17f, 5).Moved(Rot(0f, 0f, -74f)),
            At(0.35f * g, 0.07f, -0.04f), view);
    }

    private static void MiteFaceAndMandibles(UnitBuild u, Matrix4x4 view, bool elite, bool champion)
    {
        float g = champion ? 1.16f : elite ? 1.09f : 1f;
        Matrix4x4 face = At(0f, 0.01f, 0.25f * g) * view;
        u.Rigid("body", Box(MaterialSlot.Gunmetal, 0.24f, 0.14f, 0.14f, 0.018f), face);
        u.Rigid("body", Box(MaterialSlot.Abyss, 0.21f, 0.105f, 0.12f, 0.008f), At(0f, -0.005f, 0.042f) * face);
        u.Rigid("body", Box(MaterialSlot.Plate, 0.25f, 0.050f, 0.14f, 0.012f),
            Rot(12f) * At(0f, 0.062f, 0.024f) * face);

        Vector3 eyeAt = Vector3.Transform(new Vector3(0f, 0.004f, 0.106f), face);
        Vector3 eyeDir = Vector3.Normalize(Vector3.TransformNormal(Vector3.UnitZ, face));
        var eyes = Faces.MiteEyes(Vector3.Zero);
        u.Face("body", eyeAt, eyeDir, eyes.Marks[0].Draw);

        float jawS = champion ? 1.32f : elite ? 1.14f : 1f;
        Vector3[] pincher =
        [
            new(0.085f, -0.035f, 0.05f),
            new(0.145f * jawS, -0.055f, 0.15f * jawS),
            new(0.055f * jawS, -0.065f, 0.21f * jawS),
        ];
        Symmetry.Pair(u, "body", Tube(MaterialSlot.Plate, pincher,
            [0.028f * jawS, 0.024f * jawS, 0.008f], 6), Id, face);

        if (elite)
        {
            Symmetry.Pair(u, "body", Spike(MaterialSlot.Plate, 0.024f, champion ? 0.18f : 0.13f, 5)
                .Moved(Rot(24f, 0f, -22f)), At(0.09f, 0.075f, 0.03f), face);
        }
    }

    private static void MiteSpineCrown(UnitBuild u, Matrix4x4 view)
    {
        // T3 crowning bio-mechanical reactor collar & swept steel dorsal horns framing a blazing core spire.
        Matrix4x4 crownAt = At(0f, 0.26f, -0.06f) * view;
        u.Rigid("top", Torus.Of(MaterialSlot.Gunmetal, 0.155f, 0.034f, 18, 7), crownAt);
        u.Rigid("top", Torus.Of(MaterialSlot.Trim, 0.172f, 0.022f, 18, 7), At(0f, 0.025f, 0f) * crownAt);
        u.Rigid("top", Ball(MaterialSlot.Energy, 0.125f, 12), At(0f, 0.08f, 0.01f) * crownAt);

        Vector2[] dorsalFin =
        [
            V(-0.048f, -0.04f), V(0.048f, -0.04f), V(0.072f, 0.16f), V(0f, 0.32f), V(-0.072f, 0.16f),
        ];
        u.Rigid("top", Slab(MaterialSlot.Armor, 0.058f, 0.010f, dorsalFin),
            Rot(-14f) * At(0f, 0.10f, -0.10f) * crownAt);
        u.Rigid("top", Spike(MaterialSlot.Plate, 0.034f, 0.20f, 5),
            At(0f, 0.28f, -0.13f) * crownAt);

        Symmetry.Pair(u, "top", Tube(MaterialSlot.Plate,
            [new(0.14f, -0.02f, -0.03f), new(0.28f, 0.14f, -0.05f), new(0.21f, 0.34f, -0.03f)],
            [0.040f, 0.034f, 0.012f], 6), Id, crownAt);
        Symmetry.Pair(u, "top", Spike(MaterialSlot.Armor, 0.036f, 0.22f, 5).Moved(Rot(-14f, 0f, -34f)),
            At(0.20f, 0.04f, -0.05f), crownAt);
    }
}
