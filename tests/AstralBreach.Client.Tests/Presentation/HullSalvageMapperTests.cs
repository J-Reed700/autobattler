using AstralBreach.Client.Presentation;

namespace AstralBreach.Client.Tests.Presentation;

public sealed class HullSalvageMapperTests
{
    [Fact]
    public void TheReadoutShowsTheHullColoredByTheSharedRuleAndTheSalvage()
    {
        HullSalvageModel readout = HullSalvageMapper.For(62, 88, 135);

        Assert.Equal("62/88", readout.Hull);
        Assert.Equal(HullColor.For(62, 88), readout.HullColor);
        Assert.Equal(62 / 88.0f, readout.HullFill);
        Assert.Equal(SalvageAmountText.For(135), readout.Salvage);
    }

    [Theory]
    [InlineData(36, 100, true)]
    [InlineData(35, 100, false)]
    [InlineData(40, 100, true)]
    public void TheHullTurnsRedAtThirtyFivePercent(int currentHp, int maxHp, bool green)
    {
        Assert.Equal(green ? AstralPalette.HpGreen : AstralPalette.HpRed, HullSalvageMapper.For(currentHp, maxHp, 0).HullColor);
    }

    [Fact]
    public void TheBarStaysWithinItsTrack()
    {
        Assert.Equal(1.0f, HullSalvageMapper.For(90, 80, 0).HullFill);
        Assert.Equal(0.0f, HullSalvageMapper.For(0, 0, 0).HullFill);
    }
}
