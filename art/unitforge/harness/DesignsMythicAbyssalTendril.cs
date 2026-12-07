using System.Numerics;
using AstralBreach.Art.Units.Profile;
using PixelForge.Palette;
using PixelForge.Sdf;
using PixelForge.Shading;
using static Kit;

/// <summary>
/// Abyssal Tendril (<c>mythic_abyssal_tendril</c>): a Leviathan Abyss linked immovable giant kraken-tentacle
/// erupting from a swirling violet-teal rift ring on the hex floor on <see cref="StructureRig"/>. Features a
/// thick muscular S-curved tapered tentacle with deep-indigo armored ridge plates, glowing cyan-magenta suction
/// nodes along its inner curve, and a lethal barbed whip tip (instantly readable as a severable boss limb).
/// Elite widens the swirling rift portal with jagged rift teeth, grows flanking secondary grappling tendrils, and
/// armors the outer spine with coral-bone ridge plates; Champion surges twin rearing side tentacles out of a
/// blazing double-ringed abyssal vortex and crowns the apex with a glowing cyan-magenta barbed whip-trident.
/// </summary>
public static partial class Designs
{
    private static UnitBuild MythicAbyssalTendril(Tier tier)
    {
        bool elite = tier >= Tier.Elite, champion = tier == Tier.Champion;
        float top = champion ? 2.30f : elite ? 2.02f : 1.82f;
        var cyanRamp = new RampStyle(3, 0.22f, 0.04f, 6f, 1.25f);
        var magentaRamp = new RampStyle(3, 0.24f, 0.04f, 6f, 1.25f);
        var u = new UnitBuild(new StructureRig(0.32f, 1.50f, top, 0.45f), UnitFaction.Void)
            .Standing(ProceduralRig.Idle, 0f)
            .Style(MaterialSlot.Hide, TwoTone.Of("#1c1b3b", 0.10f, 0.05f))
            .Style(MaterialSlot.Armor, TwoTone.Of("#2b3660", 0.10f, 0.05f))
            .Style(MaterialSlot.Plate, TwoTone.Of("#463268", 0.10f, 0.05f))
            .Style(MaterialSlot.Bone, TwoTone.Of("#c6d6dc", 0.10f, 0.04f))
            .Style(MaterialSlot.Abyss, SurfaceStyle.Matte(Rgb.FromHex("#070614")))
            .Style(MaterialSlot.Energy, new SurfaceStyle(
                PaletteRamp.Create(Rgb.FromHex("#28f0e8"), cyanRamp), 0f, 1f, true))
            .Style(MaterialSlot.Crystal, new SurfaceStyle(
                PaletteRamp.Create(Rgb.FromHex("#e838b8"), magentaRamp), 0f, 1f, true))
            .Glow(Rgb.FromHex("#28f0e8"))
            .Backdropped(Rgb.FromHex("#0e1026"))
            .Scaled(1.14f * tier.Size());

        Matrix4x4 view = ViewerFrame.On(u, "base", Vector3.Zero);
        AttachAbyssalRiftPortal(u, view, elite, champion);
        AttachMainKrakenTentacle(u, view, elite, champion);
        if (elite) AttachFlankingTendrils(u, view, champion);
        return u;
    }

    private static void AttachAbyssalRiftPortal(UnitBuild u, Matrix4x4 view, bool elite, bool champion)
    {
        // Swirling abyssal violet-teal rift ring on the hex floor tilted slightly so the portal reads clearly.
        float r = champion ? 0.72f : elite ? 0.62f : 0.54f;
        Matrix4x4 floor = Rot(-68f, 0f, 0f) * At(0f, 0.14f, 0.04f) * view;
        u.Rigid("base", Slab(MaterialSlot.Abyss, 0.044f, 0.008f, Polygons.Regular(24, r)), floor);
        u.Rigid("base", Torus.Of(MaterialSlot.Crystal, r * 0.96f, 0.044f, 24, 8).Moved(Rot(90f)), floor);
        u.Rigid("base", Torus.Of(MaterialSlot.Energy, r * 0.72f, 0.036f, 22, 8).Moved(Rot(90f)),
            At(0f, 0f, 0.022f) * floor);

        // Swirling rift energy arcs and base collar gripping the erupting tentacle root.
        u.Rigid("base", Cyl(MaterialSlot.Hide, 0.25f, 0.24f, 14, 0.02f), At(0f, 0.18f, 0f) * view);
        Symmetry.Pair(u, "base", [
            Spike(MaterialSlot.Armor, 0.075f, elite ? 0.34f : 0.24f, 5)
                .Moved(Rot(12f, 0f, -34f) * At(r * 0.62f, 0.14f, 0.06f)),
            Ball(MaterialSlot.Energy, 0.056f, 8).Moved(At(r * 0.86f, 0.16f, 0.08f)),
        ], Id, view);

        if (champion)
        {
            u.Rigid("base", Torus.Of(MaterialSlot.Energy, r * 1.14f, 0.034f, 26, 8).Moved(Rot(90f)),
                At(0f, 0f, -0.015f) * floor);
        }
    }

    private static void AttachMainKrakenTentacle(UnitBuild u, Matrix4x4 view, bool elite, bool champion)
    {
        float h = champion ? 1.24f : elite ? 1.10f : 1f;
        float g = champion ? 1.18f : elite ? 1.09f : 1f;
        // Bold S-curved muscular kraken tentacle rearing high from the rift and curling its barbed tip forward.
        Vector3[] spine = new Curve(
            new(0f, 0.12f, 0f),
            new(-0.36f * g, 0.68f * h, 0.04f),
            new(0.42f * g, 1.32f * h, 0.06f),
            new(-0.18f * g, 1.72f * h, 0.14f)).Path(11);
        float[] radii =
        [
            0.22f * g, 0.20f * g, 0.18f * g, 0.16f * g, 0.14f * g, 0.125f * g,
            0.105f * g, 0.088f * g, 0.068f * g, 0.048f * g, 0.028f * g,
        ];
        u.Rigid("shaft", Tube(MaterialSlot.Hide, spine, radii, 10), view);

        // Armored chitin ridge plates along the outer spine + glowing cyan-magenta suction nodes on the inner curve.
        AttachTentacleNodesAndSpines(u, view, spine, radii, g, elite);

        // Lethal curved barbed whip tip at the apex of the tentacle.
        AttachTentacleWhipTip(u, view, spine[^1], Vector3.Normalize(spine[^1] - spine[^2]), g, champion);
    }

    private static void AttachTentacleNodesAndSpines(
        UnitBuild u, Matrix4x4 view, Vector3[] spine, float[] radii, float g, bool elite)
    {
        for (int k = 1; k < spine.Length - 1; k++)
        {
            Vector3 p = spine[k];
            Vector3 tan = Vector3.Normalize(spine[k + 1] - spine[k - 1]);
            Vector3 right = Vector3.Normalize(Vector3.Cross(tan, Vector3.UnitZ));
            float r = radii[k];
            u.Rigid("shaft", Ball(k % 2 == 0 ? MaterialSlot.Armor : MaterialSlot.Plate,
                r * 0.72f, r * 0.92f, r * 0.78f, 8, 5), At(p - (right * (r * 0.62f))) * view);
            MaterialSlot nodeSlot = k % 2 == 0 ? MaterialSlot.Energy : MaterialSlot.Crystal;
            u.Rigid("shaft", Ball(nodeSlot, r * 0.48f, r * 0.48f, r * 0.56f, 8, 5),
                At(p + (right * (r * 0.78f)) + new Vector3(0f, 0f, r * 0.45f)) * view);
            if (elite && k is 2 or 4 or 6 or 8)
            {
                u.Rigid("shaft", Spike(MaterialSlot.Bone, 0.032f * g, 0.18f * g, 5),
                    Matrix4x4.CreateFromQuaternion(Between(Vector3.UnitY, -right)) * At(p - (right * (r * 0.85f))) * view);
            }
        }
    }

    private static void AttachTentacleWhipTip(
        UnitBuild u, Matrix4x4 view, Vector3 tip, Vector3 tipDir, float g, bool champion)
    {
        Matrix4x4 tipAt = Matrix4x4.CreateFromQuaternion(Between(Vector3.UnitY, tipDir)) * At(tip) * view;
        u.Rigid("crown", Spike(MaterialSlot.Bone, 0.048f * g, champion ? 0.38f : 0.28f, 5), tipAt);
        u.Rigid("crown", Spike(MaterialSlot.Energy, 0.032f * g, 0.20f * g, 5),
            Rot(0f, 0f, 44f) * At(0.02f, 0.06f, 0f) * tipAt);
        u.Rigid("crown", Spike(MaterialSlot.Crystal, 0.032f * g, 0.20f * g, 5),
            Rot(0f, 0f, -44f) * At(-0.02f, 0.06f, 0f) * tipAt);
    }

    private static void AttachFlankingTendrils(UnitBuild u, Matrix4x4 view, bool champion)
    {
        float rise = champion ? 1.24f : 0.86f;
        float spread = champion ? 0.68f : 0.54f;
        Vector3[] whip = new Curve(
            new(0.24f, 0.16f, 0.04f),
            new(spread * 0.82f, 0.36f, 0.10f),
            new(spread, rise * 0.72f, 0.06f),
            new(spread * 0.72f, rise, 0.12f)).Path(7);
        float[] radii = [0.095f, 0.082f, 0.068f, 0.056f, 0.044f, 0.032f, 0.018f];
        Symmetry.Pair(u, "shaft", [
            Tube(MaterialSlot.Armor, whip, radii, 7),
            Ball(MaterialSlot.Energy, 0.044f, 7).Moved(At(whip[4] + new Vector3(-0.03f, 0f, 0.03f))),
            Spike(MaterialSlot.Bone, 0.028f, champion ? 0.22f : 0.15f, 5)
                .Moved(Rot(0f, 0f, 24f) * At(whip[^1])),
        ], Id, view);
        if (champion)
        {
            Symmetry.Pair(u, "shaft", Ball(MaterialSlot.Crystal, 0.050f, 8)
                .Moved(At(whip[2] + new Vector3(-0.02f, 0.02f, 0.04f))), Id, view);
        }
    }
}
