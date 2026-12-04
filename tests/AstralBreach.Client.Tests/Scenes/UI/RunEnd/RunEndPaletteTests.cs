using AstralBreach.Client.Presentation;
using AstralBreach.Client.Scenes.UI.RunEnd;

namespace AstralBreach.Client.Tests.Scenes.UI.RunEnd;

public sealed class RunEndPaletteTests
{
    [Fact]
    public void EachToneIsTheSharedPaletteColorOfItsName()
    {
        foreach (RunEndTone tone in Enum.GetValues<RunEndTone>())
        {
            object? shared = typeof(AstralPalette).GetField(tone.ToString())?.GetValue(null);

            Assert.Equal(shared, RunEndPalette.Of(tone));
        }
    }

    [Fact]
    public void AToneOutsideTheListHasNoColor()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => RunEndPalette.Of((RunEndTone)99));
    }
}
