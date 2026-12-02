using System.Numerics;
using AstralBreach.Art.Units.Profile;
using PixelForge.Palette;
using PixelForge.Sdf;
using PixelForge.Shading;
using static Kit;
using static MutedStyles;

/// <summary>
/// Scrap Mender Drone (<c>enemy_scrap_mender_drone</c>): a hovering Forge/Swarm repair drone on
/// <see cref="FloatRig"/> built in <see cref="ViewerFrame"/> for crisp bilateral symmetry. A riveted rust-bronze
/// and blackened-iron utility chassis hovers over a downward amber repulsor vent, housing a tall central amber
/// repair core behind iron ribs and an <see cref="MaterialSlot.Abyss"/> optic visor strip, flanked by twin
/// articulated gunmetal clamp arms with open steel pincers and glowing amber welding nozzles. Elite adds flared
/// iron-and-brass shoulder cowls, riveted flank plates, and a second upper pair of welding-torch arms; Champion
/// crowns the drone with a gilded Forge repair-gantry arch and blazing four-point star emitter.
/// </summary>
public static partial class Designs
{
    private static UnitBuild ScrapMenderDrone(Tier tier)
    {
        bool elite = tier >= Tier.Elite, champion = tier == Tier.Champion;
        const float hover = 0.62f, top = 1.24f;
        float crownTop = champion ? 1.82f : 1.50f;
        var amber = new RampStyle(Steps: 3, ShadowDrop: 0.18f, HighlightLift: 0.04f,
            HueShiftDegrees: 6f, ChromaScale: 1.30f);
        var u = new UnitBuild(new FloatRig(hover, top, crownTop), UnitFaction.Forge)
            .Standing(ProceduralRig.Idle, 0f)
            .Glow(Rgb.FromHex("#ff9a2e"))
            .Style(MaterialSlot.Armor, TwoTone.Of("#8a5a3c", 0.09f, 0.05f))
            .Style(MaterialSlot.Plate, TwoTone.Of("#6e6864", 0.08f, 0.05f))
            .Style(MaterialSlot.Trim, SurfaceStyle.Metal(Rgb.FromHex("#f0b440")))
            .Style(MaterialSlot.Gold, SurfaceStyle.Metal(Rgb.FromHex("#e0b040")))
            .Style(MaterialSlot.Gunmetal, TwoTone.Of("#423e42", 0.07f, 0.05f))
            .Style(MaterialSlot.Abyss, SurfaceStyle.Matte(Rgb.FromHex("#0a0810")))
            .Style(MaterialSlot.Energy, new SurfaceStyle(
                PaletteRamp.Create(Rgb.FromHex("#ff9a2e"), amber), 0f, 1f, true))
            .Style(MaterialSlot.Lava, Capped("#ff7a1a"))
            .Backdropped(Rgb.FromHex("#2a140c"))
            .Scaled(0.62f * tier.Size());

        Matrix4x4 view = ViewerFrame.On(u, "body", new Vector3(0f, 0.92f, 0f));
        MenderHullAndCore(u, view, elite);
        MenderOpticAndWings(u, view, elite, champion);
        MenderClampArms(u, view, elite, champion);
        if (elite) MenderWelderArms(u, view, champion);
        if (champion) MenderCrownArch(u, view);
        return u;
    }

    private static void MenderHullAndCore(UnitBuild u, Matrix4x4 view, bool elite)
    {
        float w = elite ? 1.12f : 1f;
        u.Rigid("body", Box(MaterialSlot.Armor, 0.44f * w, 0.34f, 0.32f, 0.028f), view);
        u.Rigid("body", Box(MaterialSlot.Plate, 0.48f * w, 0.09f, 0.34f, 0.016f), At(0f, 0.14f, 0f) * view);
        u.Rigid("body", Box(MaterialSlot.Gunmetal, 0.46f * w, 0.08f, 0.33f, 0.014f), At(0f, -0.15f, 0f) * view);
        Symmetry.Pair(u, "body", Box(MaterialSlot.Trim, 0.065f, 0.32f, 0.35f, 0.010f),
            At(0.19f * w, 0f, 0f), view);

        u.Rigid("body", Cyl(MaterialSlot.Gunmetal, 0.14f, 0.09f, 12, 0.01f), At(0f, -0.21f, 0f) * view);
        u.Rigid("body", Spike(MaterialSlot.Lava, 0.105f, 0.18f, 10).Moved(Rot(180f)),
            At(0f, -0.24f, 0f) * view);
        u.Rigid("body", Box(MaterialSlot.Gunmetal, 0.16f, 0.22f, 0.07f, 0.010f), At(0f, -0.02f, 0.155f) * view);
        u.Rigid("body", Box(MaterialSlot.Energy, 0.09f, 0.16f, 0.05f, 0.008f), At(0f, -0.02f, 0.175f) * view);
    }

    private static void MenderOpticAndWings(UnitBuild u, Matrix4x4 view, bool elite, bool champion)
    {
        u.Rigid("body", Box(MaterialSlot.Plate, 0.26f, 0.13f, 0.22f, 0.018f), At(0f, 0.24f, 0.02f) * view);
        u.Rigid("body", Box(MaterialSlot.Abyss, 0.21f, 0.078f, 0.14f, 0.008f), At(0f, 0.235f, 0.092f) * view);
        Vector3 eyeAt = Vector3.Transform(new Vector3(0f, 0.235f, 0.165f), view);
        Vector3 eyeDir = Vector3.Normalize(Vector3.TransformNormal(Vector3.UnitZ, view));
        u.Face("body", eyeAt, eyeDir, Faces.MenderOptic(Vector3.Zero, Vector3.UnitZ).Marks[0].Draw);

        if (!elite) return;
        Vector2[] wing = [V(0.20f, -0.08f), V(0.42f, -0.02f), V(0.46f, 0.16f), V(0.22f, 0.18f)];
        Symmetry.Pair(u, "body", Slab(MaterialSlot.Plate, 0.18f, 0.016f, wing),
            At(0f, 0.08f, -0.02f), view);
        Symmetry.Pair(u, "body", Box(MaterialSlot.Trim, 0.14f, 0.055f, 0.20f, 0.008f),
            At(0.32f, 0.20f, -0.02f), view);
        if (!champion)
        {
            u.Rigid("body", Cyl(MaterialSlot.Trim, 0.065f, 0.08f, 8, 0.008f), At(0f, 0.34f, 0f) * view);
        }
    }

    private static void MenderClampArms(UnitBuild u, Matrix4x4 view, bool elite, bool champion)
    {
        float reach = champion ? 1.20f : elite ? 1.10f : 1f;
        float thick = elite ? 1.14f : 1f;
        Vector3[] arm =
        [
            new(0.22f, -0.08f, 0.02f),
            new(0.42f * reach, -0.18f, 0.06f),
            new(0.44f * reach, -0.34f, 0.12f),
            new(0.30f * reach, -0.40f, 0.16f),
        ];
        Symmetry.Pair(u, "body", Tube(MaterialSlot.Gunmetal, arm,
            [0.044f * thick, 0.040f * thick, 0.036f * thick, 0.034f * thick], 8), Id, view);
        Symmetry.Pair(u, "body", Ball(MaterialSlot.Trim, 0.052f * thick, 8), At(arm[1]), view);

        // Open steel C-clamp pincer jaws + glowing amber welding torch tip on the wrist.
        Shape outerJaw = Slab(MaterialSlot.Plate, 0.052f * thick, 0.008f,
            V(0f, 0f), V(-0.10f, 0.06f), V(-0.16f, 0.01f), V(-0.13f, -0.04f), V(-0.04f, -0.02f));
        Shape innerJaw = Slab(MaterialSlot.Plate, 0.046f * thick, 0.008f,
            V(0f, -0.02f), V(-0.06f, -0.12f), V(-0.14f, -0.11f), V(-0.11f, -0.06f), V(-0.02f, -0.05f));
        Symmetry.Pair(u, "body", outerJaw, At(arm[3]), view);
        Symmetry.Pair(u, "body", innerJaw, At(arm[3]), view);
        Symmetry.Pair(u, "body", Cyl(MaterialSlot.Trim, 0.040f, 0.07f, 8, 0.006f),
            Rot(0f, 0f, 68f) * At(arm[3] + new Vector3(-0.04f, 0.03f, 0.02f)), view);
        Symmetry.Pair(u, "body", Ball(MaterialSlot.Lava, 0.040f * thick, 8),
            At(arm[3] + new Vector3(-0.09f, 0.01f, 0.02f)), view);
    }

    private static void MenderWelderArms(UnitBuild u, Matrix4x4 view, bool champion)
    {
        // T2/T3 second upper pair of articulated brass-nozzled welding-torch manipulator arms.
        float s = champion ? 1.16f : 1f;
        Vector3[] upper =
        [
            new(0.26f, 0.14f, 0f),
            new(0.48f * s, 0.24f * s, 0.06f),
            new(0.56f * s, 0.10f, 0.14f),
        ];
        Symmetry.Pair(u, "body", Tube(MaterialSlot.Armor, upper, [0.038f, 0.034f, 0.030f], 7), Id, view);
        Symmetry.Pair(u, "body", Ball(MaterialSlot.Plate, 0.046f, 8), At(upper[1]), view);
        Symmetry.Pair(u, "body", Cyl(MaterialSlot.Trim, 0.042f, 0.08f, 8, 0.006f),
            Rot(0f, 0f, -20f) * At(upper[2]), view);
        Symmetry.Pair(u, "body", Spike(MaterialSlot.Energy, 0.032f, 0.12f, 6).Moved(Rot(180f)),
            At(upper[2] + new Vector3(0f, -0.05f, 0f)), view);
    }

    private static void MenderCrownArch(UnitBuild u, Matrix4x4 view)
    {
        // T3 gilded Forge repair-gantry arch crowning the drone with a four-point star emitter.
        Vector3[] arch =
        [
            new(0.28f, 0.22f, -0.04f),
            new(0.32f, 0.36f, -0.04f),
            new(0.27f, 0.49f, -0.04f),
            new(0.14f, 0.56f, -0.04f),
            new(0f, 0.58f, -0.04f),
        ];
        Symmetry.Pair(u, "crown", Tube(MaterialSlot.Trim, arch,
            [0.040f, 0.038f, 0.035f, 0.032f, 0.030f], 8), Id, view);
        u.Rigid("crown", Cyl(MaterialSlot.Plate, 0.10f, 0.08f, 10, 0.01f), At(0f, 0.58f, -0.04f) * view);
        u.Rigid("crown", Stars.FourPoint(MaterialSlot.Gold, 0.22f, 0.056f, 0.34f),
            At(0f, 0.72f, -0.04f) * view);
        u.Rigid("crown", Stars.FourPoint(MaterialSlot.Energy, 0.12f, 0.064f, 0.36f),
            At(0f, 0.72f, -0.032f) * view);
    }
}
