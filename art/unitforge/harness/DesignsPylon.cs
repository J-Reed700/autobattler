using System.Numerics;
using AstralBreach.Art.Units.Profile;
using PixelForge.Palette;
using PixelForge.Sdf;
using PixelForge.Shading;
using static Kit;

/// <summary>
/// Hardlight Pylon: an Aegis shield emitter. A tapered hex column of steel-blue plate with a white face and glowing
/// seams rises from a stone plinth with one gold band to a gunmetal capital lit by an emitter lens; two gold tines lean
/// out from the capital at its sides, each ending in a knob of light, and project a hex shield of hardlight floating
/// clear above them, tipped toward the viewer like a canopy: bright cyan hardlight glass inside a glowing rim and inner
/// ring. The seams down the column glow plain cyan, so the white-hot rim of the shield stays the brightest thing on it.
/// Elite thickens the column, widens the stepped plinth, braces its foot with taller gold-edged buttress fins and
/// widening the emitter canopy; champion crowns the shield with a white spire inlaid with one line of light, standing
/// in a gold socket at its centre, flanked by twin projected hardlight wing-shards.
/// </summary>
public static partial class Designs
{
    private static UnitBuild HardlightPylon(Tier tier)
    {
        bool elite = tier >= Tier.Elite, king = tier == Tier.Champion;
        float thick = elite ? 1.18f : 1f;
        var seam = new RampStyle(Steps: 6, ShadowDrop: 0.2f, HighlightLift: 0.04f, HueShiftDegrees: 10f,
            ChromaScale: 1.2f);
        var u = new UnitBuild(new StructureRig(0.16f, 0.98f, king ? 2.52f : 1.78f, 0.92f), UnitFaction.Aegis)
            .Style(MaterialSlot.Crystal, Hardlight.Style)
            .Style(MaterialSlot.Lava, new SurfaceStyle(PaletteRamp.Create(Rgb.FromHex("#5ff2ff"), seam), 0f, 1f, true))
            .Scaled(tier.Size());
        AttachPylonBody(u, elite, king, thick);
        return u;
    }

    private static void AttachPylonBody(UnitBuild u, bool elite, bool king, float thick)
    {
        Vector2[] plinth = elite ? [V(0.46f, 0.09f), V(0.39f, 0.18f)] : [V(0.36f, 0.16f)];
        float footY = elite ? 0.18f : 0.16f;
        u.With(
            new StepPlinth { Tiers = plinth },
            new PanelledPrism { From = footY, To = 0.98f, Bottom = 0.18f * thick, Top = 0.15f * thick, Gap = 0.055f,
                Panel = MaterialSlot.Armor, Front = MaterialSlot.Plate, Seam = MaterialSlot.Lava },
            new ProngCradle
            {
                Neck = V((elite ? 0.21f : 0.17f) * thick, 0.95f), Rim = V(0.22f * thick, 1.09f),
                Reach = elite ? V(0.10f, 0.19f) : V(0.06f, 0.15f), Width = elite ? 0.07f : 0.06f,
                Depth = elite ? 0.048f : 0.04f, Prongs = 2, Lead = Faceted.Viewer + 90f,
                Emitter = MaterialSlot.Energy, Lens = MaterialSlot.Crystal,
            },
            new HexCanopy
            {
                Height = king ? 1.74f : (elite ? 1.72f : 1.66f),
                Radius = king ? 0.62f : (elite ? 0.58f : 0.48f),
                Tip = 27f, Thickness = elite ? 0.024f : 0.02f, RimWidth = elite ? 0.065f : 0.055f,
                Ring = 0.6f, RingWidth = elite ? 0.09f : 0.08f,
            });
        if (elite) u.With(new ButtressFins { Foot = V(0.44f, 0.18f), Head = V(0.21f, 0.52f), Toe = 0.08f });
        if (king) AttachPylonCrown(u);
    }

    private static void AttachPylonCrown(UnitBuild u)
    {
        u.With(new EmitterCrystal
        {
            Sides = 4, Facing = Faceted.Viewer + 45f, From = 1.66f, Height = 0.92f, Radius = 0.18f,
            Girdle = 0.18f, Slot = MaterialSlot.Plate, Ridge = MaterialSlot.Energy, Socket = MaterialSlot.Trim,
        });
        Vector3 across = Faceted.Normal(1, Faceted.Viewer + 90f, 0);
        Shape shard = Faceted.Solid(MaterialSlot.Energy, 4, Faceted.Viewer,
            V(0f, -0.20f), V(0.085f, -0.04f), V(0.072f, 0.08f), V(0f, 0.22f));
        foreach (float side in new[] { -1f, 1f })
        {
            Matrix4x4 lean = Matrix4x4.CreateFromAxisAngle(
                Faceted.Normal(1, Faceted.Viewer, 0), side * 14f * MathF.PI / 180f);
            u.Rigid("crown", shard, lean * At((across * (side * 0.56f)) + new Vector3(0f, 2.04f, 0f)));
        }
    }
}
