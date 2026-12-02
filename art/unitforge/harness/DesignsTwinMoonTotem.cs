using System.Numerics;
using AstralBreach.Art.Units.Profile;
using PixelForge.Palette;
using PixelForge.Sdf;
using PixelForge.Shading;
using static Kit;

/// <summary>
/// Twin-Moon Totem (<c>eclipse_twin_moon_totem</c>): an Eclipse monolith shrine on <see cref="StructureRig"/>.
/// A stepped stone-and-rubble base raises a tall tapered obsidian-stone menhir etched with a gold lunar carving
/// and flanked by symmetric hanging brass chimes, pierced near the top by a wide open hollow crescent-shaped
/// window edged in glowing violet energy with a silver-and-violet lantern moon suspended inside. Elite wraps the
/// menhir in heavy gold strapping bands and braces the base with armored buttresses; Champion crowns the summit
/// with a smaller matching crescent-pierced gold-and-stone capstone.
/// </summary>
public static partial class Designs
{
    private static UnitBuild TwinMoonTotem(Tier tier)
    {
        bool elite = tier >= Tier.Elite, champion = tier == Tier.Champion;
        float top = champion ? 2.48f : 1.88f;
        var violet = new RampStyle(Steps: 3, ShadowDrop: 0.05f, HighlightLift: 0.08f,
            HueShiftDegrees: 4f, ChromaScale: 1.25f);
        var u = new UnitBuild(new StructureRig(0.32f, 1.66f, top, 0.55f), UnitFaction.Eclipse)
            .Standing(ProceduralRig.Idle, 0f)
            .Style(MaterialSlot.Stone, TwoTone.Of("#4c465c", 0.11f, 0.06f))
            .Style(MaterialSlot.Armor, TwoTone.Of("#5e4a8e", 0.09f, 0.05f))
            .Style(MaterialSlot.Plate, SurfaceStyle.Satin(Rgb.FromHex("#e8d8b0")))
            .Style(MaterialSlot.Trim, SurfaceStyle.Metal(Rgb.FromHex("#f0c050")))
            .Style(MaterialSlot.Gold, SurfaceStyle.Metal(Rgb.FromHex("#e0b040")))
            .Style(MaterialSlot.Gunmetal, TwoTone.Of("#383446", 0.08f, 0.04f))
            .Glow(Rgb.FromHex("#d47aff"))
            .Style(MaterialSlot.Energy, new SurfaceStyle(
                PaletteRamp.Create(Rgb.FromHex("#d47aff"), violet), 0f, 1f, true))
            .Backdropped(Rgb.FromHex("#231236"))
            .Scaled(1.15f * tier.Size());

        Matrix4x4 view = ViewerFrame.On(u, "base", Vector3.Zero);
        AttachTotemBase(u, view, elite);
        AttachMenhirBody(u, view, elite);
        AttachCrescentWindow(u, view, elite);
        AttachSuspendedLanternMoon(u, view);
        AttachFlankChimes(u, view, elite);
        if (champion) AttachCrescentCapstone(u, view);
        return u;
    }

    private static void AttachTotemBase(UnitBuild u, Matrix4x4 view, bool elite)
    {
        float f = Faceted.Viewer;
        u.Rigid("base", Faceted.Slab(MaterialSlot.Stone, 8, f, 0.50f, 0f, 0.15f, 0.02f), Id);
        u.Rigid("base", Faceted.Slab(MaterialSlot.Stone, 8, f, 0.39f, 0.14f, 0.28f, 0.018f), Id);
        u.Rigid("base", Faceted.Band(MaterialSlot.Trim, 8, f, 0.35f, 0.405f, 0.22f, 0.285f), Id);

        Symmetry.Pair(u, "base",
        [
            Slab(MaterialSlot.Stone, 0.18f, 0.02f,
                V(0.35f, 0f), V(0.56f, 0f), V(0.54f, 0.12f), V(0.40f, 0.17f), V(0.33f, 0.12f))
                .Moved(At(0f, 0f, 0.10f)),
            Box(MaterialSlot.Stone, 0.15f, 0.10f, 0.14f, 0.022f).Moved(At(0.28f, 0.05f, 0.32f)),
        ], Id, view);

        if (!elite) return;
        Shape buttress = Slab(MaterialSlot.Stone, 0.24f, 0.02f,
            V(0.26f, 0f), V(0.65f, 0f), V(0.61f, 0.18f), V(0.38f, 0.52f), V(0.24f, 0.52f));
        Shape goldCap = Slab(MaterialSlot.Trim, 0.26f, 0.01f,
            V(0.54f, 0.16f), V(0.63f, 0.16f), V(0.39f, 0.53f), V(0.31f, 0.53f));
        Symmetry.Pair(u, "base", buttress, Id, view);
        Symmetry.Pair(u, "base", goldCap, Id, view);
        u.Rigid("base", Box(MaterialSlot.Armor, 0.32f, 0.24f, 0.18f, 0.016f), At(0f, 0.14f, 0.34f) * view);
        u.Rigid("base", Box(MaterialSlot.Trim, 0.34f, 0.055f, 0.20f, 0.008f), At(0f, 0.25f, 0.34f) * view);
    }

    private static void AttachMenhirBody(UnitBuild u, Matrix4x4 view, bool elite)
    {
        float wBot = elite ? 0.34f : 0.30f, wMid = elite ? 0.32f : 0.28f;
        float depth = elite ? 0.24f : 0.21f;

        // Tall tapered obsidian-stone lower menhir rising cleanly to the window sill.
        u.Rigid("shaft", Slab(MaterialSlot.Stone, depth, 0.024f,
            V(-wBot, 0.26f), V(wBot, 0.26f), V(wMid, 1.08f), V(0.16f, 1.00f),
            V(0f, 0.96f), V(-0.16f, 1.00f), V(-wMid, 1.08f)), view);

        u.Rigid("shaft", Slab(MaterialSlot.Trim, 0.05f, 0.008f,
            V(-0.17f, 0.60f), V(-0.09f, 0.50f), V(0f, 0.47f), V(0.09f, 0.50f), V(0.17f, 0.60f),
            V(0.10f, 0.43f), V(0f, 0.39f), V(-0.10f, 0.43f)), At(0f, 0f, depth * 0.50f) * view);
        u.Rigid("shaft", Box(MaterialSlot.Energy, 0.052f, 0.16f, 0.05f, 0.006f),
            At(0f, 0.78f, depth * 0.50f) * view);

        if (!elite) return;
        foreach (float y in new[] { 0.34f, 0.66f })
        {
            u.Rigid("shaft", Box(MaterialSlot.Trim, (wBot * 2f) + 0.06f, 0.068f, depth + 0.05f, 0.012f),
                At(0f, y, 0f) * view);
            Symmetry.Pair(u, "shaft",
                Box(MaterialSlot.Gold, 0.08f, 0.10f, depth + 0.07f, 0.012f),
                At(wBot + 0.02f, y, 0f), view);
        }
    }

    private static void AttachCrescentWindow(UnitBuild u, Matrix4x4 view, bool elite)
    {
        float depth = elite ? 0.16f : 0.14f;
        float outerW = elite ? 0.35f : 0.31f;

        // Flanking sculpted monolith piers framing a wide open-sky crescent arch window (y=0.96..1.62).
        Shape pier = Slab(MaterialSlot.Stone, depth, 0.018f,
            V(0.14f, 0.98f), V(outerW, 1.00f), V(outerW + 0.01f, 1.38f), V(outerW - 0.04f, 1.68f),
            V(0.22f, 1.72f), V(0.18f, 1.56f), V(0.24f, 1.54f),
            V(0.23f, 1.26f), V(0.18f, 1.06f));
        Symmetry.Pair(u, "shaft", pier, Id, view);

        // Clean gothic-arched monolith summit over the open window (convex upper arch, zero seam).
        u.Rigid("shaft", Slab(MaterialSlot.Stone, depth, 0.018f,
            V(-outerW + 0.03f, 1.62f), V(-0.22f, 1.52f), V(-0.12f, 1.60f), V(0f, 1.63f),
            V(0.12f, 1.60f), V(0.22f, 1.52f), V(outerW - 0.03f, 1.62f),
            V(0.21f, 1.84f), V(0f, 1.90f), V(-0.21f, 1.84f)), view);

        // Glowing violet Energy inner crescent cradle + arch border framing the open cutout cleanly.
        Vector3[] lowerRim =
        [
            new(0f, 0.96f, 0f), new(0.10f, 0.99f, 0f), new(0.18f, 1.08f, 0f),
            new(0.22f, 1.28f, 0f), new(0.21f, 1.46f, 0f),
        ];
        Vector3[] upperRim =
        [
            new(0f, 1.62f, 0f), new(0.11f, 1.59f, 0f), new(0.18f, 1.52f, 0f), new(0.21f, 1.46f, 0f),
        ];
        Symmetry.Pair(u, "shaft", Tube(MaterialSlot.Energy, lowerRim, 0.022f, 7), Id, view);
        Symmetry.Pair(u, "shaft", Tube(MaterialSlot.Energy, upperRim, 0.020f, 7), Id, view);

        if (!elite) return;
        Symmetry.Pair(u, "shaft",
            Box(MaterialSlot.Trim, 0.10f, 0.085f, depth + 0.06f, 0.01f),
            At(outerW - 0.01f, 1.32f, 0f), view);
    }

    private static void AttachSuspendedLanternMoon(UnitBuild u, Matrix4x4 view)
    {
        u.Rigid("shaft", Cyl(MaterialSlot.Trim, 0.028f, 0.26f, 8, 0.004f), At(0f, 1.49f, 0f) * view);
        u.Rigid("shaft", Cyl(MaterialSlot.Trim, 0.056f, 0.045f, 8, 0.007f), At(0f, 1.38f, 0f) * view);
        u.Rigid("shaft", Ball(MaterialSlot.Plate, 0.082f, 12), At(0f, 1.28f, 0.01f) * view);
        u.Rigid("shaft", Torus.Of(MaterialSlot.Energy, 0.088f, 0.020f, 16, 6),
            Rot(90f, 0f, 0f) * At(0f, 1.28f, -0.01f) * view);
    }

    private static void AttachFlankChimes(UnitBuild u, Matrix4x4 view, bool elite)
    {
        float armX = elite ? 0.34f : 0.30f;
        Symmetry.Pair(u, "shaft",
        [
            Box(MaterialSlot.Trim, 0.25f, 0.052f, 0.07f, 0.008f).Moved(At(armX + 0.09f, 0.96f, 0f)),
            Cyl(MaterialSlot.Trim, 0.030f, 0.34f, 8, 0.005f).Moved(At(armX + 0.07f, 0.77f, 0f)),
            Cyl(MaterialSlot.Gold, 0.028f, 0.26f, 8, 0.005f).Moved(At(armX + 0.14f, 0.81f, 0f)),
            Cyl(MaterialSlot.Trim, 0.026f, 0.18f, 8, 0.005f).Moved(At(armX + 0.20f, 0.85f, 0f)),
        ], Id, view);
    }

    private static void AttachCrescentCapstone(UnitBuild u, Matrix4x4 view)
    {
        // Smaller matching crescent-pierced gold-and-stone capstone (~0.25H = 0.58m) crowning the summit.
        u.Rigid("crown", Box(MaterialSlot.Trim, 0.38f, 0.08f, 0.22f, 0.012f), At(0f, 1.90f, 0f) * view);
        u.Rigid("crown", Slab(MaterialSlot.Stone, 0.14f, 0.014f,
            V(-0.22f, 1.93f), V(0.22f, 1.93f), V(0.20f, 2.02f), V(0.10f, 1.98f),
            V(0f, 1.96f), V(-0.10f, 1.98f), V(-0.20f, 2.02f)), view);

        Shape capPier = Slab(MaterialSlot.Stone, 0.14f, 0.014f,
            V(0.10f, 1.96f), V(0.22f, 1.98f), V(0.23f, 2.18f), V(0.18f, 2.34f),
            V(0.13f, 2.34f), V(0.15f, 2.25f), V(0.14f, 2.08f));
        Shape capRim = Slab(MaterialSlot.Trim, 0.15f, 0.009f,
            V(0.17f, 1.93f), V(0.23f, 1.93f), V(0.24f, 2.18f), V(0.18f, 2.36f),
            V(0.14f, 2.34f), V(0.19f, 2.16f));
        Symmetry.Pair(u, "crown", capPier, Id, view);
        Symmetry.Pair(u, "crown", capRim, Id, view);

        u.Rigid("crown", Slab(MaterialSlot.Stone, 0.14f, 0.014f,
            V(-0.19f, 2.30f), V(-0.11f, 2.28f), V(0f, 2.32f), V(0.11f, 2.28f),
            V(0.19f, 2.30f), V(0.12f, 2.44f), V(0f, 2.50f), V(-0.12f, 2.44f)), view);
        u.Rigid("crown", Slab(MaterialSlot.Trim, 0.15f, 0.009f,
            V(-0.20f, 2.32f), V(-0.13f, 2.32f), V(0f, 2.44f), V(0.13f, 2.32f),
            V(0.20f, 2.32f), V(0.13f, 2.45f), V(0f, 2.52f), V(-0.13f, 2.45f)), view);

        Vector3[] capGlow = [new(0f, 1.96f, 0f), new(0.08f, 1.98f, 0f), new(0.14f, 2.08f, 0f), new(0.15f, 2.25f, 0f)];
        Symmetry.Pair(u, "crown", Tube(MaterialSlot.Energy, capGlow, 0.018f, 7), Id, view);
        u.Rigid("crown", Cyl(MaterialSlot.Trim, 0.024f, 0.16f, 6, 0.004f), At(0f, 2.20f, 0f) * view);
        u.Rigid("crown", Ball(MaterialSlot.Plate, 0.056f, 10), At(0f, 2.10f, 0.01f) * view);
    }
}
