using AstralBreach.Client.Scenes.Board.Standees.Motion;

namespace AstralBreach.Client.Tests.Scenes.Board.Standees.Motion;

public sealed class PromoteBurstTests
{
    [Fact]
    public void NoBurstLeavesTheCardItsSize() => Assert.Equal(1.0f, new PromoteBurst().Advance(0.1f));

    [Fact]
    public void AFullBurstSwellsTheCardAndFades()
    {
        var burst = new PromoteBurst();
        burst.Start(1.0f);

        Assert.Equal(1.28f, burst.Advance(0.0f), 5);
        Assert.Equal(1.0f + (0.28f * 0.4f), burst.Advance(0.25f), 5);
        Assert.Equal(1.0f, burst.Advance(1.0f));
        Assert.Equal(1.0f, burst.Advance(1.0f));
    }

    [Fact]
    public void AWeakerBurstSwellsTheCardLess()
    {
        var burst = new PromoteBurst();
        burst.Start(0.65f);

        Assert.Equal(1.0f + (0.28f * 0.65f), burst.Advance(0.0f), 5);
    }
}
