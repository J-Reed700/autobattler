using AstralBreach.Domain.Content;
using AstralBreach.Domain.Primitives;
using AstralBreach.TestSupport;

namespace AstralBreach.Domain.Tests.Primitives;

public sealed class CosmeticPrimitivesTests
{
    [Theory]
    [InlineData(CosmeticStyle.HaloTorus, CosmeticSlot.Crown)]
    [InlineData(CosmeticStyle.TriSpire, CosmeticSlot.Crown)]
    [InlineData(CosmeticStyle.EmberCrest, CosmeticSlot.Crown)]
    [InlineData(CosmeticStyle.CrescentHorns, CosmeticSlot.Crown)]
    [InlineData(CosmeticStyle.LaurelArc, CosmeticSlot.Crown)]
    [InlineData(CosmeticStyle.OrbitDiadem, CosmeticSlot.Crown)]
    [InlineData(CosmeticStyle.HexShards, CosmeticSlot.Aura)]
    [InlineData(CosmeticStyle.CinderRing, CosmeticSlot.Aura)]
    [InlineData(CosmeticStyle.FrostOrbit, CosmeticSlot.Aura)]
    [InlineData(CosmeticStyle.SporeMotes, CosmeticSlot.Aura)]
    [InlineData(CosmeticStyle.CoronaRings, CosmeticSlot.Aura)]
    [InlineData(CosmeticStyle.KineticBands, CosmeticSlot.Aura)]
    [InlineData(CosmeticStyle.BrassBevel, CosmeticSlot.Frame)]
    [InlineData(CosmeticStyle.PrismFoil, CosmeticSlot.Frame)]
    [InlineData(CosmeticStyle.MoltenRim, CosmeticSlot.Frame)]
    [InlineData(CosmeticStyle.LunarRim, CosmeticSlot.Frame)]
    [InlineData(CosmeticStyle.HazardRim, CosmeticSlot.Frame)]
    [InlineData(CosmeticStyle.JadeRim, CosmeticSlot.Frame)]
    [InlineData(CosmeticStyle.WingPinions, CosmeticSlot.Mantle)]
    [InlineData(CosmeticStyle.ClockBlades, CosmeticSlot.Mantle)]
    [InlineData(CosmeticStyle.AnvilShoulders, CosmeticSlot.Mantle)]
    [InlineData(CosmeticStyle.BoneSpines, CosmeticSlot.Mantle)]
    [InlineData(CosmeticStyle.MoonArcs, CosmeticSlot.Mantle)]
    [InlineData(CosmeticStyle.JetFins, CosmeticSlot.Mantle)]
    public void EveryCosmeticStyleMapsToItsSlot(CosmeticStyle style, CosmeticSlot expectedSlot)
    {
        Assert.Equal(expectedSlot, CosmeticStyles.SlotOf(style));
    }

    [Fact]
    public void EveryDefinedStyleIsCoveredWithSixPerSlot()
    {
        CosmeticStyle[] styles = Enum.GetValues<CosmeticStyle>();
        Assert.Equal(24, styles.Length);
        foreach (CosmeticSlot slot in Enum.GetValues<CosmeticSlot>())
        {
            Assert.Equal(6, styles.Count(style => CosmeticStyles.SlotOf(style) == slot));
        }
    }

    [Fact]
    public void UndefinedCosmeticStyleThrows()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => CosmeticStyles.SlotOf((CosmeticStyle)999));
        Assert.Throws<ArgumentOutOfRangeException>(() => CosmeticStyles.RequireSlot((CosmeticStyle)999, CosmeticSlot.Crown));
    }

    [Fact]
    public void RequireSlotAcceptsMatchingSlotAndRefusesAnyOtherSlot()
    {
        foreach (CosmeticStyle style in Enum.GetValues<CosmeticStyle>())
        {
            CosmeticSlot owner = CosmeticStyles.SlotOf(style);
            CosmeticStyles.RequireSlot(style, owner);
            foreach (CosmeticSlot other in Enum.GetValues<CosmeticSlot>().Where(slot => slot != owner))
            {
                Assert.Throws<InvalidOperationException>(() => CosmeticStyles.RequireSlot(style, other));
            }
        }
    }

    [Fact]
    public void HexColorNormalizesLowercaseAndExposesChannels()
    {
        HexColor color = HexColor.Parse("#ff8c3b");

        Assert.Equal("#FF8C3B", color.Value);
        Assert.Equal("#FF8C3B", color.ToString());
        Assert.Equal((byte)0xFF, color.R);
        Assert.Equal((byte)0x8C, color.G);
        Assert.Equal((byte)0x3B, color.B);
        Assert.Equal(HexColor.Parse("#FF8C3B"), color);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData("FF8C3B")]
    [InlineData("#FFF")]
    [InlineData("#FF8C3BFF")]
    [InlineData("#GG8C3B")]
    [InlineData("#FF8C3Z")]
    [InlineData(" #FF8C3B")]
    [InlineData("#FF8C3B ")]
    public void InvalidHexColorIsRejected(string raw)
    {
        Assert.False(HexColor.TryParse(raw, out _));
        Assert.Throws<FormatException>(() => HexColor.Parse(raw));
    }

    [Fact]
    public void NullAndDefaultHexColorFailLoudly()
    {
        Assert.False(HexColor.TryParse(null, out _));
        Assert.Throws<ArgumentNullException>(() => HexColor.Parse(null!));
        HexColor uninitialized = default;
        Assert.Throws<InvalidOperationException>(() => uninitialized.Value);
        Assert.Throws<InvalidOperationException>(() => uninitialized.ToString());
        Assert.Throws<InvalidOperationException>(() => uninitialized.R);
        Assert.Throws<InvalidOperationException>(() => uninitialized.G);
        Assert.Throws<InvalidOperationException>(() => uninitialized.B);
        Assert.NotEqual(HexColor.Parse("#000000"), uninitialized);
    }

    [Fact]
    public void ASetHoldsOnePieceForEachSlot() =>
        Assert.Equal(Enum.GetValues<CosmeticSlot>().Length, CosmeticSetRules.PiecesPerSet);

    [Fact]
    public void ACosmeticIsWornInTheSlotItsStyleIsMadeFor()
    {
        foreach (CosmeticStyle style in Enum.GetValues<CosmeticStyle>())
        {
            Assert.Equal(CosmeticStyles.SlotOf(style), TestCosmetics.InStyle("cos_test", style).Slot);
        }
    }

    [Fact]
    public void ACosmeticFitsOnlyTheSlotItsStyleIsMadeFor()
    {
        foreach (CosmeticStyle style in Enum.GetValues<CosmeticStyle>())
        {
            HeroCosmeticDefinition cosmetic = TestCosmetics.InStyle("cos_test", style);
            foreach (CosmeticSlot slot in Enum.GetValues<CosmeticSlot>())
            {
                Assert.Equal(slot == CosmeticStyles.SlotOf(style), cosmetic.FitsSlot(slot));
            }
        }
    }
}
