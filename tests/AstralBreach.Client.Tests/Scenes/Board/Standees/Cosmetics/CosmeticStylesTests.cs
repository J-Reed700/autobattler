using AstralBreach.Client.Scenes.Board.Standees.Cosmetics;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Primitives;
using AstralBreach.TestSupport;

namespace AstralBreach.Client.Tests.Scenes.Board.Standees.Cosmetics;

/// <summary>The styles each cosmetic slot draws, and that content holds only those.</summary>
public sealed class CosmeticStylesTests
{
    [Fact]
    public void EachCrownStyleHasItsShape()
    {
        Assert.Equal(CrownShape.Spires, CrownCosmetic.ShapeOf("tri_spire"));
        Assert.Equal(CrownShape.Spires, CrownCosmetic.ShapeOf("ember_crest"));
        Assert.Equal(CrownShape.Horns, CrownCosmetic.ShapeOf("crescent_horns"));
        Assert.Equal(CrownShape.Horns, CrownCosmetic.ShapeOf("laurel_arc"));
        Assert.Equal(CrownShape.Orbits, CrownCosmetic.ShapeOf("orbit_diadem"));
        Assert.Equal(CrownShape.Halo, CrownCosmetic.ShapeOf("halo_torus"));
    }

    [Fact]
    public void EachAuraStyleHasItsShape()
    {
        Assert.Equal(AuraShape.Shards, AuraCosmetic.ShapeOf("frost_orbit"));
        Assert.Equal(AuraShape.Shards, AuraCosmetic.ShapeOf("hex_shards"));
        Assert.Equal(AuraShape.Orbs, AuraCosmetic.ShapeOf("cinder_ring"));
        Assert.Equal(AuraShape.Orbs, AuraCosmetic.ShapeOf("spore_motes"));
        Assert.Equal(AuraShape.BandedOrbs, AuraCosmetic.ShapeOf("corona_rings"));
        Assert.Equal(AuraShape.BandedOrbs, AuraCosmetic.ShapeOf("kinetic_bands"));
    }

    [Fact]
    public void EachMantleStyleHasItsFins()
    {
        Assert.Equal(2, MantleCosmetic.TiersOf("wing_pinions"));
        Assert.Equal(2, MantleCosmetic.TiersOf("clock_blades"));
        Assert.Equal(2, MantleCosmetic.TiersOf("bone_spines"));
        Assert.Equal(1, MantleCosmetic.TiersOf("anvil_shoulders"));
        Assert.Equal(1, MantleCosmetic.TiersOf("moon_arcs"));
        Assert.Equal(1, MantleCosmetic.TiersOf("jet_fins"));
    }

    [Fact]
    public void AStyleNoSlotDrawsThrows()
    {
        Assert.Throws<InvalidOperationException>(() => CrownCosmetic.ShapeOf("hex_shards"));
        Assert.Throws<InvalidOperationException>(() => AuraCosmetic.ShapeOf("jet_fins"));
        Assert.Throws<InvalidOperationException>(() => MantleCosmetic.TiersOf("halo_torus"));
    }

    [Fact]
    public void EveryContentCosmeticHasColorsAndAStyleItsSlotDraws()
    {
        List<string> broken = [];
        foreach (HeroCosmeticDefinition cosmetic in ShippedContent.Catalog.Cosmetics.Values)
        {
            try
            {
                _ = CosmeticPaint.Of(cosmetic);
                Draw(cosmetic);
            }
            catch (InvalidOperationException error)
            {
                broken.Add(error.Message);
            }
        }

        Assert.True(broken.Count == 0, string.Join(Environment.NewLine, broken));
    }

    // A frame colors the rim and draws nothing of its own, whatever its style.
    private static void Draw(HeroCosmeticDefinition cosmetic)
    {
        switch (cosmetic.Slot)
        {
            case CosmeticSlot.Crown:
                _ = CrownCosmetic.ShapeOf(cosmetic.Look.VisualStyleKey);
                break;
            case CosmeticSlot.Aura:
                _ = AuraCosmetic.ShapeOf(cosmetic.Look.VisualStyleKey);
                break;
            case CosmeticSlot.Mantle:
                _ = MantleCosmetic.TiersOf(cosmetic.Look.VisualStyleKey);
                break;
            case CosmeticSlot.Frame:
                break;
            default:
                throw new ArgumentOutOfRangeException(nameof(cosmetic), cosmetic.Slot, "Not a cosmetic slot.");
        }
    }
}
