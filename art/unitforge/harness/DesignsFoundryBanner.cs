using System.Numerics;
using AstralBreach.Art.Units.Profile;
using PixelForge.Palette;
using PixelForge.Sdf;
using PixelForge.Shading;
using static Kit;

/// <summary>
/// Foundry War-Standard (<c>forge_anvil_foundry_banner</c>): a heroic Forge Battlefield War-Standard on
/// <see cref="StructureRig"/>. A heavy forged-iron and gilded-bronze Anvil-Hearth Pedestal with an arched
/// glowing molten magma brazier core dead center supports a tall gilded-iron war-standard pole and arched bronze
/// crossbar flying a wide crimson-and-gold Forge War-Banner embossed with an anvil silhouette and molten-gold
/// four-point Forge star across its chest. Elite suspends twin glowing molten-iron censer braziers from the
/// crossbar tips, adds heavy gold mast collars, and widens the hearth with beveled shoulder plates; Champion frames
/// the standard with twin flanking gilded halberd spears, roaring hearth ember vents, and a blazing gilded molten
/// four-point solar star finial atop the mast.
/// </summary>
public static partial class Designs
{
    private static UnitBuild FoundryBellowsBanner(Tier tier)
    {
        bool elite = tier >= Tier.Elite, champion = tier == Tier.Champion;
        float top = champion ? 2.40f : 1.96f;
        var starRamp = new RampStyle(Steps: 2, ShadowDrop: 0.04f, HighlightLift: 0.14f,
            HueShiftDegrees: 4f, ChromaScale: 1.2f);
        var lavaRamp = new RampStyle(Steps: 2, ShadowDrop: 0.03f, HighlightLift: 0f,
            HueShiftDegrees: 0f, ChromaScale: 1.0f);
        var u = new UnitBuild(new StructureRig(0.56f, 1.66f, top), UnitFaction.Forge)
            .Standing(ProceduralRig.Idle, 0f)
            .Style(MaterialSlot.Plate, SurfaceStyle.Satin(Rgb.FromHex("#5e5856")))
            .Style(MaterialSlot.Armor, TwoTone.Of("#8a5a3c", 0.08f, 0.05f))
            .Style(MaterialSlot.Trim, SurfaceStyle.Metal(Rgb.FromHex("#f0b440")))
            .Style(MaterialSlot.Cloth, TwoTone.Of("#8c2418", 0.09f, 0.04f))
            .Style(MaterialSlot.Gunmetal, TwoTone.Of("#3e3a3a", 0.06f, 0.05f))
            .Style(MaterialSlot.Lava, new SurfaceStyle(
                PaletteRamp.Create(Rgb.FromHex("#ff6a18"), lavaRamp), 0f, 1f, true))
            .Glow(Rgb.FromHex("#ffaa38"))
            .Style(MaterialSlot.Energy, new SurfaceStyle(
                PaletteRamp.Create(Rgb.FromHex("#ffaa38"), starRamp), 0f, 1f, true))
            .Backdropped(Rgb.FromHex("#2a140c"))
            .Scaled(1.18f * tier.Size());

        Matrix4x4 frame = ViewerFrame.On(u, "base", Vector3.Zero);
        AttachAnvilHearth(u, frame, elite, champion);
        AttachWarStandard(u, frame, elite, champion);
        if (elite) AttachHangingCensers(u, frame);
        if (champion) AttachFlankingHalberds(u, frame);
        return u;
    }

    private static void AttachAnvilHearth(UnitBuild u, Matrix4x4 frame, bool elite, bool champion)
    {
        u.Rigid("base", Box(MaterialSlot.Plate, 0.96f, 0.14f, 0.62f, 0.025f), At(0f, 0.07f, 0f) * frame);
        u.Rigid("base", Box(MaterialSlot.Armor, 0.78f, 0.36f, 0.52f, 0.025f), At(0f, 0.30f, 0f) * frame);
        u.Rigid("base", Box(MaterialSlot.Trim, 0.84f, 0.06f, 0.56f, 0.01f), At(0f, 0.49f, 0f) * frame);

        Symmetry.Pair(u, "base",
        [
            Slab(MaterialSlot.Plate, 0.46f, 0.02f,
                V(0.32f, 0.14f), V(0.56f, 0.36f), V(0.54f, 0.50f), V(0.30f, 0.50f)),
            Slab(MaterialSlot.Trim, 0.48f, 0.012f,
                V(0.34f, 0.46f), V(0.57f, 0.46f), V(0.57f, 0.52f), V(0.34f, 0.52f)),
            Slab(MaterialSlot.Trim, 0.08f, 0.012f,
                V(0.14f, 0.08f), V(0.24f, 0.08f), V(0.24f, 0.34f), V(0f, 0.46f),
                V(0f, 0.38f), V(0.14f, 0.30f)).Moved(At(0f, 0f, 0.27f)),
        ], Id, frame);

        u.Rigid("base", Slab(MaterialSlot.Lava, 0.07f, 0.008f,
            V(-0.14f, 0.10f), V(0.14f, 0.10f), V(0.14f, 0.30f),
            V(0.07f, 0.38f), V(-0.07f, 0.38f), V(-0.14f, 0.30f)), At(0f, 0f, 0.28f) * frame);

        if (elite)
        {
            Symmetry.Pair(u, "base",
            [
                Box(MaterialSlot.Armor, 0.22f, 0.32f, 0.54f, 0.02f).Moved(At(0.54f, 0.28f, 0f)),
                Box(MaterialSlot.Trim, 0.24f, 0.07f, 0.56f, 0.012f).Moved(At(0.54f, 0.43f, 0f)),
            ], Id, frame);
        }
        if (!champion) return;
        Symmetry.Pair(u, "base",
        [
            Box(MaterialSlot.Lava, 0.14f, 0.085f, 0.06f, 0.008f).Moved(At(0.38f, 0.36f, 0.26f)),
        ], Id, frame);
    }

    private static void AttachWarStandard(UnitBuild u, Matrix4x4 frame, bool elite, bool champion)
    {
        u.Rigid("shaft", Cyl(MaterialSlot.Gunmetal, 0.056f, 1.38f, 12, 0.01f), At(0f, 1.20f, -0.04f) * frame);
        float[] collarYs = elite ? [0.64f, 0.96f, 1.32f, 1.62f, 1.80f] : [0.64f, 1.62f];
        foreach (float y in collarYs)
        {
            u.Rigid("shaft", Cyl(MaterialSlot.Trim, 0.082f, 0.055f, 12, 0.008f), At(0f, y, -0.04f) * frame);
        }

        Symmetry.Pair(u, "shaft",
        [
            Tube(MaterialSlot.Trim,
                [new(0f, 1.62f, -0.02f), new(0.28f, 1.65f, 0.02f), new(0.52f, 1.62f, 0.04f), new(0.60f, 1.72f, 0.04f)],
                [0.042f, 0.036f, 0.034f, 0.022f], 8),
            Slab(MaterialSlot.Trim, 0.034f, 0.006f,
                V(0.36f, 0.72f), V(0.42f, 0.72f), V(0.42f, 1.60f), V(0.36f, 1.60f)).Moved(At(0f, 0f, 0.06f)),
            Slab(MaterialSlot.Trim, 0.038f, 0.006f,
                V(0f, 0.80f), V(0.42f, 0.68f), V(0.42f, 0.74f), V(0f, 0.86f)).Moved(At(0f, 0f, 0.062f)),
            Slab(MaterialSlot.Plate, 0.026f, 0.005f,
                V(0f, 0.98f), V(0.18f, 0.98f), V(0.11f, 1.06f), V(0.20f, 1.14f), V(0f, 1.14f))
                .Moved(At(0f, 0f, 0.075f)),
        ], Id, frame);

        Vector2[] cloth = [V(-0.39f, 1.58f), V(0.39f, 1.58f), V(0.39f, 0.72f), V(0f, 0.84f), V(-0.39f, 0.72f)];
        u.Rigid("shaft", Slab(MaterialSlot.Cloth, 0.030f, 0.006f, cloth), At(0f, 0f, 0.055f) * frame);
        u.Rigid("shaft", Stars.FourPoint(MaterialSlot.Trim, 0.22f, 0.028f, 0.30f), At(0f, 1.24f, 0.082f) * frame);
        u.Rigid("shaft", Stars.FourPoint(MaterialSlot.Lava, 0.13f, 0.034f, 0.28f), At(0f, 1.24f, 0.086f) * frame);

        if (!champion)
        {
            u.Rigid("crown", Spike(MaterialSlot.Trim, 0.068f, 0.22f, 8), At(0f, 1.84f, -0.04f) * frame);
            return;
        }
        u.Rigid("crown", Cyl(MaterialSlot.Trim, 0.105f, 0.11f, 12, 0.01f), At(0f, 1.90f, -0.04f) * frame);
        u.Rigid("crown", Stars.FourPoint(MaterialSlot.Trim, 0.35f, 0.075f, 0.30f), At(0f, 2.15f, -0.02f) * frame);
        u.Rigid("crown", Stars.FourPoint(MaterialSlot.Energy, 0.22f, 0.085f, 0.28f), At(0f, 2.15f, -0.01f) * frame);
    }

    private static void AttachHangingCensers(UnitBuild u, Matrix4x4 frame)
    {
        Symmetry.Pair(u, "crown",
        [
            Tube(MaterialSlot.Gunmetal, [new(0.51f, 1.62f, 0.04f), new(0.51f, 1.28f, 0.04f)],
                [0.028f, 0.028f], 7),
            Shape.Lathe(MaterialSlot.Trim,
                [V(0f, 1.12f), V(0.08f, 1.16f), V(0.13f, 1.28f), V(0.11f, 1.30f), V(0f, 1.24f)], 10)
                .Moved(At(0.51f, 0f, 0.04f)),
            Ball(MaterialSlot.Lava, 0.09f, 0.10f, 0.09f, 10, 6).Moved(At(0.51f, 1.31f, 0.04f)),
        ], Id, frame);
    }

    private static void AttachFlankingHalberds(UnitBuild u, Matrix4x4 frame)
    {
        Symmetry.Pair(u, "crown",
        [
            Tube(MaterialSlot.Gunmetal, [new(0.64f, 0.42f, -0.04f), new(0.64f, 1.74f, -0.04f)],
                [0.036f, 0.032f], 8),
            Cyl(MaterialSlot.Trim, 0.068f, 0.08f, 10, 0.01f).Moved(At(0.64f, 1.68f, -0.04f)),
            Slab(MaterialSlot.Trim, 0.036f, 0.008f,
                V(0.60f, 1.70f), V(0.76f, 1.82f), V(0.66f, 2.08f), V(0.56f, 1.84f))
                .Moved(At(0f, 0f, -0.04f)),
            Ball(MaterialSlot.Lava, 0.055f, 8).Moved(At(0.64f, 1.74f, -0.02f)),
        ], Id, frame);
    }
}
