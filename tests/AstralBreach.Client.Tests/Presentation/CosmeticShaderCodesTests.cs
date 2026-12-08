using AstralBreach.Client.Presentation;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Client.Tests.Presentation;

/// <summary>The integers the cosmetic shaders and the standee cosmetics are keyed by come from one owner.</summary>
public sealed class CosmeticShaderCodesTests
{
    [Fact]
    public void EachSlotHasADistinctKind()
    {
        int[] kinds = [.. Enum.GetValues<CosmeticSlot>().Select(CosmeticShaderCodes.SlotKind)];

        Assert.Equal(kinds.Length, kinds.Distinct().Count());
        Assert.Equal(0, CosmeticShaderCodes.SlotKind(CosmeticSlot.Crown));
    }

    [Theory]
    [InlineData(CosmeticSlot.Crown, CosmeticStyle.HaloTorus, CosmeticStyle.TriSpire, CosmeticStyle.EmberCrest, CosmeticStyle.CrescentHorns, CosmeticStyle.LaurelArc, CosmeticStyle.OrbitDiadem)]
    [InlineData(CosmeticSlot.Aura, CosmeticStyle.HexShards, CosmeticStyle.CinderRing, CosmeticStyle.FrostOrbit, CosmeticStyle.SporeMotes, CosmeticStyle.CoronaRings, CosmeticStyle.KineticBands)]
    [InlineData(CosmeticSlot.Frame, CosmeticStyle.BrassBevel, CosmeticStyle.PrismFoil, CosmeticStyle.MoltenRim, CosmeticStyle.LunarRim, CosmeticStyle.HazardRim, CosmeticStyle.JadeRim)]
    [InlineData(CosmeticSlot.Mantle, CosmeticStyle.WingPinions, CosmeticStyle.ClockBlades, CosmeticStyle.AnvilShoulders, CosmeticStyle.BoneSpines, CosmeticStyle.MoonArcs, CosmeticStyle.JetFins)]
    public void TheSixStylesOfASlotAreCodedOneToSixInOrderAndVariedFromZero(
        CosmeticSlot slot,
        CosmeticStyle first,
        CosmeticStyle second,
        CosmeticStyle third,
        CosmeticStyle fourth,
        CosmeticStyle fifth,
        CosmeticStyle sixth)
    {
        CosmeticStyle[] styles = [first, second, third, fourth, fifth, sixth];

        Assert.All(styles, style => Assert.Equal(slot, CosmeticStyles.SlotOf(style)));
        Assert.Equal([1, 2, 3, 4, 5, 6], styles.Select(CosmeticShaderCodes.StyleCode));
        Assert.Equal([0, 1, 2, 3, 4, 5], styles.Select(CosmeticShaderCodes.StyleVariant));
    }

    [Fact]
    public void NoTwoStylesOfASlotShareACode()
    {
        foreach (IGrouping<CosmeticSlot, CosmeticStyle> slot in Enum.GetValues<CosmeticStyle>().GroupBy(CosmeticStyles.SlotOf))
        {
            int[] codes = [.. slot.Select(CosmeticShaderCodes.StyleCode)];
            Assert.Equal(codes.Length, codes.Distinct().Count());
        }
    }

    [Fact]
    public void UnknownEnumValuesThrow()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => CosmeticShaderCodes.SlotKind((CosmeticSlot)99));
        Assert.Throws<ArgumentOutOfRangeException>(() => CosmeticShaderCodes.StyleCode((CosmeticStyle)99));
        Assert.Throws<ArgumentOutOfRangeException>(() => CosmeticShaderCodes.StyleVariant((CosmeticStyle)99));
    }
}
