using System.Numerics;
using AstralBreach.Art.Units.Profile;
using PixelForge.Palette;
using PixelForge.Sdf;
using PixelForge.Shading;
using static Kit;

/// <summary>
/// Bastion Relay (<c>aegis_bastion_relay</c>): a monumental, bilaterally symmetrical Aegis Hardlight Shield Citadel
/// and Bastion Tower on <see cref="StructureRig"/>. A wide octagonal armored fortification dais ringed by
/// interlocking white-plate and brass-trimmed Aegis bulwark walls with recessed glowing cyan emitter slits raises
/// a stout armored projector core tower braced by angled gold ribs around an internal glowing cyan hardlight
/// prism-emitter cage. Elite adds a reinforced upper bastion collar, twin symmetrical armored flank emitter
/// buttresses, and a taller multi-band core; Champion elevates the tower into a fortified citadel-relay with broad
/// armored wing-bulwarks and a luminous floating cyan hex-shield barrier crest hovering cleanly above the crown.
/// </summary>
public static partial class Designs
{
    /// <summary>Builds the Bastion Relay structure for the requested tier.</summary>
    private static UnitBuild BastionRelay(Tier tier)
    {
        bool elite = tier >= Tier.Elite, champion = tier == Tier.Champion;
        float shaftTop = elite ? 1.56f : 1.44f;
        float top = champion ? 2.24f : (elite ? 1.82f : 1.66f);
        var cyan = new RampStyle(Steps: 5, ShadowDrop: 0.14f, HighlightLift: 0.08f,
            HueShiftDegrees: 6f, ChromaScale: 1.25f);
        var u = new UnitBuild(new StructureRig(0.36f, shaftTop, top, 0.55f), UnitFaction.Aegis)
            .Standing(ProceduralRig.Idle, 0f)
            .Style(MaterialSlot.Armor, TwoTone.Of("#5f86b0", 0.10f, 0.06f))
            .Style(MaterialSlot.Plate, TwoTone.Of("#cfd8e2", 0.11f, 0.05f))
            .Style(MaterialSlot.Trim, SurfaceStyle.Metal(Rgb.FromHex("#d8a948")))
            .Style(MaterialSlot.Gunmetal, TwoTone.Of("#4a5262", 0.09f, 0.05f))
            .Style(MaterialSlot.Stone, TwoTone.Of("#647284", 0.09f, 0.05f))
            .Glow(Rgb.FromHex("#5ff2ff"))
            .Style(MaterialSlot.Energy, new SurfaceStyle(
                PaletteRamp.Create(Rgb.FromHex("#5ff2ff"), cyan), 0f, 1f, true))
            .Style(MaterialSlot.Crystal, Hardlight.Style)
            .Backdropped(Rgb.FromHex("#0c1c2e"))
            .Scaled(1.12f * tier.Size());

        Matrix4x4 view = ViewerFrame.On(u, "base", Vector3.Zero);
        AttachBastionDais(u, view, elite);
        AttachBastionCoreTower(u, view, elite, champion);
        if (champion) AttachBastionCitadelCrown(u, view);
        return u;
    }

    /// <summary>
    /// Attaches the octagonal fortification dais, interlocking bulwark walls, and elite flank buttresses.
    /// </summary>
    private static void AttachBastionDais(UnitBuild u, Matrix4x4 view, bool elite)
    {
        float r0 = elite ? 0.64f : 0.56f, r1 = elite ? 0.52f : 0.45f;
        u.Rigid("base", Faceted.Slab(MaterialSlot.Stone, 8, 90f, r0, 0f, 0.14f, 0.02f), view);
        u.Rigid("base", Faceted.Band(MaterialSlot.Trim, 8, 90f, r0 - 0.03f, r0 + 0.015f, 0.09f, 0.145f), view);
        u.Rigid("base", Faceted.Slab(MaterialSlot.Armor, 8, 90f, r1, 0.14f, 0.30f, 0.02f), view);
        u.Rigid("base", Faceted.Band(MaterialSlot.Trim, 8, 90f, r1 - 0.02f, r1 + 0.018f, 0.24f, 0.305f), view);

        // Interlocking white-plate & brass-trimmed Aegis bulwark walls with recessed cyan emitter slits.
        float wallH = elite ? 0.50f : 0.45f;
        AttachBulwarkWall(u, At(0f, 0.12f, r1 * 0.84f) * view, elite ? 0.32f : 0.28f, wallH, hasSlit: true);
        Matrix4x4 diagAt = Rot(-8f, 0f, 0f) * At(0f, 0.12f, r1 * 0.85f) * Rot(0f, -42f, 0f);
        Symmetry.Pair(u, "base", BuildBulwarkShapes(0.25f, wallH, hasSlit: true), diagAt, view);
        Matrix4x4 sideAt = Rot(-8f, 0f, 0f) * At(0f, 0.12f, r1 * 0.84f) * Rot(0f, -78f, 0f);
        Symmetry.Pair(u, "base", BuildBulwarkShapes(0.24f, wallH, hasSlit: false), sideAt, view);

        if (!elite) return;
        // Twin symmetrical armored flank emitter buttresses bracing the fortification perimeter.
        Shape buttress = Slab(MaterialSlot.Armor, 0.24f, 0.018f,
            V(0.34f, 0f), V(0.74f, 0f), V(0.70f, 0.24f), V(0.46f, 0.68f), V(0.32f, 0.68f));
        Shape facePlate = Slab(MaterialSlot.Plate, 0.26f, 0.012f,
            V(0.42f, 0.12f), V(0.68f, 0.12f), V(0.64f, 0.26f), V(0.46f, 0.58f), V(0.38f, 0.58f));
        Shape capRim = Slab(MaterialSlot.Trim, 0.27f, 0.008f,
            V(0.62f, 0.22f), V(0.72f, 0.22f), V(0.48f, 0.70f), V(0.38f, 0.70f));
        Shape conduit = Box(MaterialSlot.Energy, 0.06f, 0.26f, 0.12f, 0.006f);
        Symmetry.Pair(u, "base", [buttress, facePlate, capRim], Id, view);
        Symmetry.Pair(u, "base", conduit, At(0.54f, 0.36f, 0.10f), view);
    }

    /// <summary>Places a single front-facing bulwark wall block on the dais.</summary>
    private static void AttachBulwarkWall(UnitBuild u, Matrix4x4 at, float width, float height, bool hasSlit)
    {
        foreach (Shape shape in BuildBulwarkShapes(width, height, hasSlit))
        {
            u.Rigid("base", shape, at);
        }
    }

    /// <summary>Builds a thick beveled Aegis bulwark wall with brass trim and optional cyan emitter slit.</summary>
    private static Shape[] BuildBulwarkShapes(float width, float height, bool hasSlit)
    {
        Shape armor = Box(MaterialSlot.Armor, width + 0.04f, height * 0.30f, 0.15f, 0.014f)
            .Moved(At(0f, height * 0.15f, 0f));
        Shape plate = Box(MaterialSlot.Plate, width, height * 0.74f, 0.14f, 0.016f)
            .Moved(At(0f, height * 0.56f, 0f));
        Shape trim = Box(MaterialSlot.Trim, width + 0.04f, 0.068f, 0.16f, 0.010f)
            .Moved(At(0f, height * 0.94f, 0f));
        if (!hasSlit) return [armor, plate, trim];
        Shape recess = Box(MaterialSlot.Gunmetal, width * 0.38f, height * 0.52f, 0.06f, 0.006f)
            .Moved(At(0f, height * 0.56f, 0.06f));
        Shape slit = Box(MaterialSlot.Energy, width * 0.22f, height * 0.42f, 0.065f, 0.005f)
            .Moved(At(0f, height * 0.56f, 0.07f));
        return [armor, plate, trim, recess, slit];
    }

    /// <summary>
    /// Attaches the central armored projector core, glowing hardlight prism cage, and angled gold ribs.
    /// </summary>
    private static void AttachBastionCoreTower(UnitBuild u, Matrix4x4 view, bool elite, bool champion)
    {
        float collarY = elite ? 1.32f : 1.24f;
        float coreTop = elite ? 1.28f : 1.20f;
        u.Rigid("shaft", Faceted.Solid(MaterialSlot.Gunmetal, 8, 90f,
            V(0f, 0.28f), V(0.32f, 0.28f), V(0.28f, 0.64f), V(0f, 0.64f)), view);
        u.Rigid("shaft", Faceted.Band(MaterialSlot.Trim, 8, 90f, 0.24f, 0.31f, 0.56f, 0.64f), view);

        u.Rigid("shaft", Faceted.Solid(MaterialSlot.Crystal, 8, 90f,
            V(0f, 0.60f), V(0.19f, 0.64f), V(0.21f, 0.88f), V(0.18f, coreTop), V(0f, coreTop)), view);
        u.Rigid("shaft", Faceted.Solid(MaterialSlot.Energy, 6, 90f,
            V(0f, 0.64f), V(0.15f, 0.88f), V(0f, coreTop - 0.02f)), At(0f, 0f, 0.03f) * view);
        if (elite)
        {
            u.Rigid("shaft", Faceted.Band(MaterialSlot.Trim, 8, 90f, 0.16f, 0.245f, 0.88f, 0.96f), view);
            u.Rigid("shaft", Faceted.Band(MaterialSlot.Energy, 8, 90f, 0.20f, 0.255f, 1.00f, 1.12f), view);
        }

        Shape rib = Tube(MaterialSlot.Trim,
            [new(0.24f, 0.58f, 0.02f), new(0.32f, 0.88f, 0.02f), new(0.24f, coreTop + 0.04f, 0.02f)],
            [0.042f, 0.046f, 0.040f], 7);
        foreach (float deg in new[] { 24f, 72f })
        {
            Symmetry.Pair(u, "shaft", rib, Rot(0f, -deg, 0f), view);
        }
        AttachBastionCollar(u, view, collarY, elite, champion);
    }

    /// <summary>Attaches the upper bastion projector collar and T1/T2 emitter dome cap.</summary>
    private static void AttachBastionCollar(UnitBuild u, Matrix4x4 view, float collarY, bool elite, bool champion)
    {
        float capR = elite ? 0.39f : 0.31f;
        u.Rigid("shaft", Faceted.Solid(MaterialSlot.Armor, 8, 90f,
            V(0f, collarY - 0.04f), V(0.25f, collarY - 0.04f), V(capR, collarY + 0.10f),
            V(capR - 0.03f, collarY + 0.24f), V(0f, collarY + 0.24f)), view);
        u.Rigid("shaft", Faceted.Band(MaterialSlot.Plate, 8, 90f, capR - 0.08f, capR + 0.015f,
            collarY + 0.08f, collarY + 0.19f), view);
        u.Rigid("shaft", Faceted.Band(MaterialSlot.Trim, 8, 90f, capR - 0.04f, capR + 0.022f,
            collarY + 0.19f, collarY + 0.25f), view);
        if (champion) return;
        u.Rigid("crown", Faceted.Solid(MaterialSlot.Plate, 8, 90f,
            V(0f, collarY + 0.24f), V(0.22f, collarY + 0.24f), V(0.14f, collarY + 0.34f), V(0f, collarY + 0.34f)),
            view);
        u.Rigid("crown", Ball(MaterialSlot.Energy, 0.10f, 12), At(0f, collarY + 0.36f, 0f) * view);
    }

    /// <summary>Attaches T3 broad citadel wing-bulwarks and the floating cyan hex-shield barrier crest.</summary>
    private static void AttachBastionCitadelCrown(UnitBuild u, Matrix4x4 view)
    {
        // Broad armored wing-bulwarks flanking the upper citadel tower.
        Shape wingArmor = Slab(MaterialSlot.Armor, 0.14f, 0.014f,
            V(0.26f, 0.68f), V(0.58f, 0.72f), V(0.76f, 1.06f), V(0.68f, 1.54f), V(0.32f, 1.44f));
        Shape wingPlate = Slab(MaterialSlot.Plate, 0.16f, 0.010f,
            V(0.36f, 0.80f), V(0.66f, 1.06f), V(0.62f, 1.46f), V(0.36f, 1.38f));
        Shape wingTrim = Slab(MaterialSlot.Trim, 0.17f, 0.008f,
            V(0.60f, 1.02f), V(0.77f, 1.04f), V(0.69f, 1.56f), V(0.58f, 1.52f));
        Shape wingGlow = Box(MaterialSlot.Energy, 0.06f, 0.32f, 0.18f, 0.006f);
        Symmetry.Pair(u, "shaft", [wingArmor, wingPlate, wingTrim], At(0f, 0f, -0.02f), view);
        Symmetry.Pair(u, "shaft", wingGlow, At(0.52f, 1.16f, 0.02f), view);

        // Tall armored emitter crown cap projecting toward the floating hex barrier crest with clear sky gap.
        u.Rigid("crown", Faceted.Solid(MaterialSlot.Plate, 8, 90f,
            V(0f, 1.48f), V(0.24f, 1.48f), V(0.16f, 1.58f), V(0f, 1.58f)), view);
        u.Rigid("crown", Faceted.Band(MaterialSlot.Trim, 8, 90f, 0.16f, 0.26f, 1.48f, 1.53f), view);
        u.Rigid("crown", Ball(MaterialSlot.Energy, 0.080f, 12), At(0f, 1.60f, 0f) * view);

        // Luminous floating cyan hex-shield barrier crest hovering cleanly above the crown.
        Matrix4x4 crest = Rot(50f, 0f, 0f) * At(0f, 2.08f, 0.02f) * view;
        u.Rigid("crown", Faceted.Band(MaterialSlot.Energy, 6, 90f, 0.26f, 0.34f, -0.026f, 0.026f), crest);
        u.Rigid("crown", Faceted.Band(MaterialSlot.Crystal, 6, 90f, 0.17f, 0.26f, -0.018f, 0.018f), crest);
        u.Rigid("crown", Faceted.Band(MaterialSlot.Energy, 6, 90f, 0.10f, 0.17f, -0.024f, 0.024f), crest);
        u.Rigid("crown", Faceted.Slab(MaterialSlot.Energy, 6, 90f, 0.10f, -0.022f, 0.022f), crest);
    }
}
