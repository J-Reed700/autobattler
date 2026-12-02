using AstralBreach.Art.Units.Profile;
using PixelForge.Palette;
using PixelForge.Sdf;
using PixelForge.Shading;
using static Kit;

/// <summary>
/// Hardlight Pylon: an Aegis shield emitter. A tapered hex column of steel-blue plate with a white face and glowing seams
/// rises from a stone plinth with one gold band to a gunmetal capital lit by an emitter lens; two gold tines lean out from
/// the capital at its sides, each ending in a knob of light, and project a hex shield of hardlight floating clear above
/// them, tipped toward the viewer like a canopy: dim teal glass inside a glowing rim and inner ring. The seams down the
/// column glow plain cyan, so the white-hot rim of the shield stays the brightest thing on it. Elite thickens the column
/// and braces its foot with three gold-edged buttress fins; champion crowns the shield with a white spire inlaid with one
/// line of light, standing in a gold socket at its centre.
/// </summary>
public static partial class Designs
{
    private static UnitBuild HardlightPylon(Tier tier)
    {
        bool elite = tier >= Tier.Elite;
        float thick = elite ? 1.15f : 1f;
        var glass = new RampStyle(Steps: 6, ShadowDrop: 0.22f, HighlightLift: 0.12f, HueShiftDegrees: 10f, ChromaScale: 1.2f);
        var seam = new RampStyle(Steps: 6, ShadowDrop: 0.2f, HighlightLift: 0.04f, HueShiftDegrees: 10f, ChromaScale: 1.2f);
        // The seams take the second glow slot, restyled plain cyan: Energy burns white at its top and Crystal is the glass.
        var u = new UnitBuild(new StructureRig(0.16f, 0.98f, 1.78f, 0.92f), UnitFaction.Aegis)
            .Style(MaterialSlot.Crystal, new SurfaceStyle(PaletteRamp.Create(Rgb.FromHex("#2a7d96"), glass), 0f, 1f, true))
            .Style(MaterialSlot.Lava, new SurfaceStyle(PaletteRamp.Create(Rgb.FromHex("#5ff2ff"), seam), 0f, 1f, true))
            .Scaled(tier.Size());
        u.With(
            new StepPlinth { Tiers = [V(0.38f, 0.16f)] },
            new PanelledPrism { From = 0.16f, To = 0.98f, Bottom = 0.19f * thick, Top = 0.16f * thick, Gap = 0.055f, Panel = MaterialSlot.Armor, Front = MaterialSlot.Plate, Seam = MaterialSlot.Lava },
            new ProngCradle
            {
                Neck = V((elite ? 0.2f : 0.16f) * thick, 0.96f), Rim = V(0.21f * thick, 1.08f), Reach = V(0.06f, 0.16f), Width = 0.06f, Depth = 0.04f,
                Prongs = 2, Lead = Faceted.Viewer + 90f, Emitter = MaterialSlot.Energy, Lens = MaterialSlot.Crystal,
            },
            new HexCanopy { Height = 1.7f, Radius = 0.52f, Tip = 27f, Thickness = 0.02f, RimWidth = 0.06f, Ring = 0.6f, RingWidth = 0.085f });
        if (elite)
        {
            u.With(new ButtressFins { Foot = V(0.36f, 0.16f), Head = V(0.2f, 0.38f), Toe = 0.06f });
        }
        if (tier == Tier.Champion)
        {
            u.With(new EmitterCrystal { Sides = 4, Facing = Faceted.Viewer + 45f, From = 1.64f, Height = 0.84f, Radius = 0.15f, Girdle = 0.16f, Slot = MaterialSlot.Plate, Ridge = MaterialSlot.Energy, Socket = MaterialSlot.Trim });
        }
        return u;
    }
}
