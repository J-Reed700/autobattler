using AstralBreach.Client.Scenes.UI.CardFace;

namespace AstralBreach.Client.Tests.Scenes.UI.CardFace;

public sealed class CardFaceMotionTests
{
    [Fact]
    public void AFrameCoversFourteenTimesItsLengthOfTheWayAndNeverMoreThanAll()
    {
        Assert.Equal(14 / 60f, CardFaceMotion.Blend(1 / 60.0), 6);
        Assert.Equal(1.0f, CardFaceMotion.Blend(0.5));
        Assert.Equal(0.0f, CardFaceMotion.Blend(0.0));
    }

    [Theory]
    [InlineData(false, false, 1.0f)]
    [InlineData(false, true, 1.07f)]
    [InlineData(true, false, 1.10f)]
    [InlineData(true, true, 1.10f)]
    public void ASelectedCardGrowsMoreThanAHoveredOne(bool isSelected, bool isHovered, float scale) =>
        Assert.Equal(scale, CardFaceMotion.TargetScale(isSelected, isHovered));

    [Theory]
    [InlineData(false, false, 0.0f)]
    [InlineData(false, true, -12.0f)]
    [InlineData(true, false, -20.0f)]
    [InlineData(true, true, -20.0f)]
    public void ASelectedCardRisesHigherThanAHoveredOne(bool isSelected, bool isHovered, float lift) =>
        Assert.Equal(lift, CardFaceMotion.TargetLift(isSelected, isHovered));

    [Fact]
    public void AScaleEasesTowardItsTargetAndLandsOnceWithinAThousandth()
    {
        Assert.Equal(1.05f, CardFaceMotion.ScaleToward(1.0f, 1.10f, 0.5f), 5);
        Assert.Equal(1.10f, CardFaceMotion.ScaleToward(1.0995f, 1.10f, 0.5f));
    }

    [Fact]
    public void ALiftEasesTowardItsTargetAndLandsWithinATenthOfAPixel()
    {
        Assert.Equal(-10.0f, CardFaceMotion.LiftToward(0.0f, -20.0f, 0.5f), 5);
        Assert.Equal(-20.0f, CardFaceMotion.LiftToward(-19.95f, -20.0f, 0.5f));
    }
}
