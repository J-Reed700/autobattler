using AstralBreach.Client.Scenes.Board.Standees.Cosmetics;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Primitives;
using AstralBreach.TestSupport;

namespace AstralBreach.Client.Tests.Scenes.Board.Standees.Cosmetics;

/// <summary>The distinct styles each cosmetic slot draws, and that content holds only those.</summary>
public sealed class CosmeticStylesTests
{
    [Fact]
    public void EachCrownStyleHasADistinctCode()
    {
        int[] codes =
        [
            CrownCosmetic.StyleCodeOf(CosmeticStyle.HaloTorus),
            CrownCosmetic.StyleCodeOf(CosmeticStyle.TriSpire),
            CrownCosmetic.StyleCodeOf(CosmeticStyle.EmberCrest),
            CrownCosmetic.StyleCodeOf(CosmeticStyle.CrescentHorns),
            CrownCosmetic.StyleCodeOf(CosmeticStyle.LaurelArc),
            CrownCosmetic.StyleCodeOf(CosmeticStyle.OrbitDiadem),
        ];

        Assert.Equal([1, 2, 3, 4, 5, 6], codes);
    }

    [Fact]
    public void EachAuraStyleHasADistinctCode()
    {
        int[] codes =
        [
            AuraCosmetic.StyleCodeOf(CosmeticStyle.HexShards),
            AuraCosmetic.StyleCodeOf(CosmeticStyle.CinderRing),
            AuraCosmetic.StyleCodeOf(CosmeticStyle.FrostOrbit),
            AuraCosmetic.StyleCodeOf(CosmeticStyle.SporeMotes),
            AuraCosmetic.StyleCodeOf(CosmeticStyle.CoronaRings),
            AuraCosmetic.StyleCodeOf(CosmeticStyle.KineticBands),
        ];

        Assert.Equal([1, 2, 3, 4, 5, 6], codes);
    }

    [Fact]
    public void EachMantleStyleHasADistinctCode()
    {
        int[] codes =
        [
            MantleCosmetic.StyleCodeOf(CosmeticStyle.WingPinions),
            MantleCosmetic.StyleCodeOf(CosmeticStyle.ClockBlades),
            MantleCosmetic.StyleCodeOf(CosmeticStyle.AnvilShoulders),
            MantleCosmetic.StyleCodeOf(CosmeticStyle.BoneSpines),
            MantleCosmetic.StyleCodeOf(CosmeticStyle.MoonArcs),
            MantleCosmetic.StyleCodeOf(CosmeticStyle.JetFins),
        ];

        Assert.Equal([1, 2, 3, 4, 5, 6], codes);
    }

    [Fact]
    public void EachFrameStyleHasADistinctCode()
    {
        int[] codes =
        [
            FrameCosmeticLook.StyleCodeOf(CosmeticStyle.BrassBevel),
            FrameCosmeticLook.StyleCodeOf(CosmeticStyle.PrismFoil),
            FrameCosmeticLook.StyleCodeOf(CosmeticStyle.MoltenRim),
            FrameCosmeticLook.StyleCodeOf(CosmeticStyle.LunarRim),
            FrameCosmeticLook.StyleCodeOf(CosmeticStyle.HazardRim),
            FrameCosmeticLook.StyleCodeOf(CosmeticStyle.JadeRim),
        ];

        Assert.Equal([1, 2, 3, 4, 5, 6], codes);
    }

    [Fact]
    public void AStyleNoSlotDrawsThrows()
    {
        Assert.Throws<InvalidOperationException>(() => CrownCosmetic.StyleCodeOf(CosmeticStyle.HexShards));
        Assert.Throws<InvalidOperationException>(() => AuraCosmetic.StyleCodeOf(CosmeticStyle.JetFins));
        Assert.Throws<InvalidOperationException>(() => MantleCosmetic.StyleCodeOf(CosmeticStyle.HaloTorus));
        Assert.Throws<InvalidOperationException>(() => FrameCosmeticLook.StyleCodeOf(CosmeticStyle.WingPinions));
    }

    [Fact]
    public void EveryContentCosmeticHasColorsAndAStyleItsSlotDraws()
    {
        List<string> broken = [];
        foreach (HeroCosmeticDefinition cosmetic in ShippedContent.Catalog.Cosmetics.Values)
        {
            try
            {
                CosmeticPaint paint = CosmeticPaint.Of(cosmetic);
                Draw(cosmetic, paint);
            }
            catch (InvalidOperationException error)
            {
                broken.Add(error.Message);
            }
        }

        Assert.True(broken.Count == 0, string.Join(Environment.NewLine, broken));
    }

    private static void Draw(HeroCosmeticDefinition cosmetic, CosmeticPaint paint)
    {
        switch (cosmetic.Slot)
        {
            case CosmeticSlot.Crown:
                _ = CrownCosmetic.StyleCodeOf(cosmetic.Look.Style);
                break;
            case CosmeticSlot.Aura:
                _ = AuraCosmetic.StyleCodeOf(cosmetic.Look.Style);
                break;
            case CosmeticSlot.Mantle:
                _ = MantleCosmetic.StyleCodeOf(cosmetic.Look.Style);
                break;
            case CosmeticSlot.Frame:
                _ = FrameCosmeticLook.Of(cosmetic.Look.Style, paint);
                break;
            default:
                throw new ArgumentOutOfRangeException(nameof(cosmetic), cosmetic.Slot, "Not a cosmetic slot.");
        }
    }
}
