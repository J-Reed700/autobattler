using System.Numerics;
using AstralBreach.Art.Units.Profile;
using PixelForge.Palette;
using PixelForge.Sdf;
using PixelForge.Shading;
using static Kit;

/// <summary>
/// Slag Casting Furnace (<c>enemy_slag_casting_furnace</c>): a symmetrical Forge industrial smelting cupola on
/// <see cref="StructureRig"/>. Two clean straight vertical iron piers straddle an anvil-shaped cast-iron trough
/// basin brimming with glowing molten slag, raising a heavy octagonal iron-and-bronze smelting cupola furnace whose
/// arched crucible spout pours a straight vertical stream of molten slag into the trough below, flanked by twin
/// straight vertical iron smokestacks. Elite widens the anvil-trough horns, clads the piers and cupola in bronze
/// shoulder shields, and thickens the smokestacks with flared crowns; Champion tops the cupola with a towering
/// gilded Forge blast-hood and blazing four-point molten star crucible finial.
/// </summary>
public static partial class Designs
{
    private static UnitBuild SlagCastingFurnace(Tier tier)
    {
        bool elite = tier >= Tier.Elite, champion = tier == Tier.Champion;
        float top = champion ? 2.34f : 1.88f;
        var lavaRamp = new RampStyle(Steps: 2, ShadowDrop: 0.03f, HighlightLift: 0f,
            HueShiftDegrees: 0f, ChromaScale: 1.0f);
        var starRamp = new RampStyle(Steps: 2, ShadowDrop: 0.04f, HighlightLift: 0.12f,
            HueShiftDegrees: 4f, ChromaScale: 1.2f);
        var u = new UnitBuild(new StructureRig(0.42f, 1.44f, top, 0.55f), UnitFaction.Forge)
            .Standing(ProceduralRig.Idle, 0f)
            .Style(MaterialSlot.Stone, TwoTone.Of("#3b3130", 0.09f, 0.05f))
            .Style(MaterialSlot.Plate, SurfaceStyle.Satin(Rgb.FromHex("#5d5755")))
            .Style(MaterialSlot.Armor, TwoTone.Of("#8a5a3c", 0.08f, 0.05f))
            .Style(MaterialSlot.Gunmetal, TwoTone.Of("#383436", 0.07f, 0.05f))
            .Style(MaterialSlot.Trim, SurfaceStyle.Metal(Rgb.FromHex("#eab03e")))
            .Style(MaterialSlot.Gold, SurfaceStyle.Metal(Rgb.FromHex("#d49a30")))
            .Style(MaterialSlot.Lava, new SurfaceStyle(
                PaletteRamp.Create(Rgb.FromHex("#ff6614"), lavaRamp), 0f, 1f, true))
            .Glow(Rgb.FromHex("#ff9e32"))
            .Style(MaterialSlot.Energy, new SurfaceStyle(
                PaletteRamp.Create(Rgb.FromHex("#ffaa38"), starRamp), 0f, 1f, true))
            .Backdropped(Rgb.FromHex("#2a140c"))
            .Scaled(1.14f * tier.Size());

        Matrix4x4 view = ViewerFrame.On(u, "base", Vector3.Zero);
        AttachAnvilTrough(u, view, elite);
        AttachSmeltingCupola(u, view, elite, champion);
        AttachSmokestacks(u, view, elite, champion);
        if (champion) AttachBlastHoodFinial(u, view);
        return u;
    }

    private static void AttachAnvilTrough(UnitBuild u, Matrix4x4 view, bool elite)
    {
        float baseW = elite ? 1.12f : 0.96f;
        u.Rigid("base", Box(MaterialSlot.Stone, baseW, 0.14f, 0.68f, 0.02f), At(0f, 0.07f, 0f) * view);

        // Heavy anvil-horn trough rim flanking the molten slag casting basin.
        float hornW = elite ? 0.58f : 0.49f;
        Shape anvilWall = Slab(MaterialSlot.Plate, 0.56f, 0.02f,
            V(0f, 0.13f), V(hornW * 0.84f, 0.13f), V(hornW * 0.80f, 0.24f),
            V(hornW, 0.34f), V(hornW * 0.96f, 0.42f), V(0f, 0.42f));
        Symmetry.Pair(u, "base", anvilWall, Id, view);

        u.Rigid("base", Box(MaterialSlot.Gunmetal, baseW * 0.72f, 0.14f, 0.60f, 0.014f),
            At(0f, 0.36f, 0.02f) * view);
        u.Rigid("base", Box(MaterialSlot.Lava, baseW * 0.64f, 0.09f, 0.52f, 0.012f),
            At(0f, 0.415f, 0.04f) * view);
        u.Rigid("base", Box(MaterialSlot.Trim, baseW * 0.82f, 0.055f, 0.62f, 0.01f),
            At(0f, 0.24f, 0f) * view);

        if (!elite) return;
        Shape buttress = Box(MaterialSlot.Armor, 0.18f, 0.32f, 0.64f, 0.018f);
        Shape cap = Box(MaterialSlot.Trim, 0.20f, 0.065f, 0.66f, 0.01f);
        Symmetry.Pair(u, "base", buttress, At(0.49f, 0.22f, 0f), view);
        Symmetry.Pair(u, "base", cap, At(0.49f, 0.38f, 0f), view);
    }

    private static void AttachSmeltingCupola(UnitBuild u, Matrix4x4 view, bool elite, bool champion)
    {
        // Clean straight vertical iron support piers straddling the central molten slag pour stream.
        float pierX = elite ? 0.32f : 0.29f;
        float pierW = elite ? 0.17f : 0.14f;
        Symmetry.Pair(u, "shaft",
        [
            Box(MaterialSlot.Gunmetal, pierW, 0.62f, 0.38f, 0.016f).Moved(At(pierX, 0.68f, -0.02f)),
            Box(MaterialSlot.Trim, pierW + 0.03f, 0.06f, 0.41f, 0.01f).Moved(At(pierX, 0.50f, -0.02f)),
            Box(MaterialSlot.Trim, pierW + 0.03f, 0.06f, 0.41f, 0.01f).Moved(At(pierX, 0.90f, -0.02f)),
        ], Id, view);

        // Straight vertical molten slag pour stream + core highlight dead center into the anvil trough.
        u.Rigid("shaft", Tube(MaterialSlot.Lava,
            [new(0f, 1.04f, 0.16f), new(0f, 0.42f, 0.12f)], [0.068f, 0.078f], 10), view);
        u.Rigid("shaft", Tube(MaterialSlot.Energy,
            [new(0f, 1.04f, 0.18f), new(0f, 0.42f, 0.14f)], [0.036f, 0.044f], 8), view);

        // Heavy octagonal iron smelting cupola drum with clean straight verticals and arched casting spout.
        float drumR = elite ? 0.38f : 0.34f;
        u.Rigid("shaft", Faceted.Solid(MaterialSlot.Plate, 8, 90f,
            V(0f, 0.92f), V(drumR, 0.92f), V(drumR, 1.54f), V(0f, 1.54f)), view);
        u.Rigid("shaft", Faceted.Band(MaterialSlot.Trim, 8, 90f, drumR - 0.02f, drumR + 0.032f, 0.93f, 1.01f), view);
        u.Rigid("shaft", Faceted.Band(MaterialSlot.Trim, 8, 90f, drumR - 0.02f, drumR + 0.032f, 1.44f, 1.52f), view);
        u.Rigid("shaft", Faceted.Band(MaterialSlot.Armor, 8, 90f, drumR - 0.01f, drumR + 0.024f, 1.18f, 1.32f), view);

        // Casting spout mouth on the front face.
        u.Rigid("shaft", Box(MaterialSlot.Gunmetal, 0.24f, 0.22f, 0.22f, 0.014f), At(0f, 1.08f, 0.26f) * view);
        u.Rigid("shaft", Box(MaterialSlot.Lava, 0.15f, 0.14f, 0.24f, 0.01f), At(0f, 1.08f, 0.28f) * view);

        if (!champion)
        {
            u.Rigid("crown", Faceted.Solid(MaterialSlot.Gunmetal, 8, 90f,
                V(0f, 1.53f), V(drumR * 0.96f, 1.53f), V(drumR * 0.56f, 1.82f), V(0f, 1.86f)), view);
        }

        if (!elite) return;
        Shape shoulder = Box(MaterialSlot.Armor, 0.16f, 0.54f, 0.42f, 0.018f);
        Shape shoulderBand = Box(MaterialSlot.Trim, 0.18f, 0.075f, 0.44f, 0.01f);
        Symmetry.Pair(u, "shaft", shoulder, At(drumR + 0.04f, 1.24f, 0f), view);
        Symmetry.Pair(u, "shaft", shoulderBand, At(drumR + 0.04f, 1.44f, 0f), view);
    }

    private static void AttachSmokestacks(UnitBuild u, Matrix4x4 view, bool elite, bool champion)
    {
        float stackX = elite ? 0.46f : 0.39f;
        float stackR = elite ? 0.095f : 0.078f;
        float topY = champion ? 1.94f : 1.84f;
        Shape stack = Tube(MaterialSlot.Gunmetal,
            [new(stackX, 0.96f, -0.06f), new(stackX, topY, -0.06f)], [stackR * 1.1f, stackR], 10);
        Shape collar = Cyl(MaterialSlot.Trim, stackR + 0.022f, 0.065f, 10, 0.008f).Moved(At(stackX, 1.46f, -0.06f));
        Shape rim = Cyl(MaterialSlot.Armor, stackR + 0.032f, 0.08f, 10, 0.01f).Moved(At(stackX, topY, -0.06f));
        Shape vent = Ball(MaterialSlot.Lava, stackR * 0.88f, 0.06f, stackR * 0.88f, 10, 6)
            .Moved(At(stackX, topY + 0.035f, -0.06f));
        Symmetry.Pair(u, "shaft", [stack, collar, rim, vent], Id, view);
    }

    private static void AttachBlastHoodFinial(UnitBuild u, Matrix4x4 view)
    {
        u.Rigid("crown", Faceted.Solid(MaterialSlot.Armor, 8, 90f,
            V(0f, 1.52f), V(0.38f, 1.52f), V(0.24f, 1.84f), V(0.14f, 1.94f), V(0f, 1.94f)), view);
        u.Rigid("crown", Faceted.Band(MaterialSlot.Trim, 8, 90f, 0.12f, 0.26f, 1.82f, 1.90f), view);
        u.Rigid("crown", Cyl(MaterialSlot.Gold, 0.105f, 0.12f, 10, 0.01f), At(0f, 1.96f, 0f) * view);

        Matrix4x4 star = At(0f, 2.16f, 0f) * view;
        u.Rigid("crown", Stars.FourPoint(MaterialSlot.Trim, 0.30f, 0.075f, 0.30f), star);
        u.Rigid("crown", Stars.FourPoint(MaterialSlot.Energy, 0.19f, 0.085f, 0.28f), At(0f, 0f, 0.015f) * star);
    }
}
