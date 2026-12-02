using AstralBreach.Client.Presentation;
using AstralBreach.Client.Scenes.UI.Shrine;

namespace AstralBreach.Client.Tests.Scenes.UI.Shrine;

public sealed class AnomalyShrinePaletteTests
{
    [Fact]
    public void EachToneIsTheSharedPaletteColorOfItsName()
    {
        foreach (ShrineTone tone in Enum.GetValues<ShrineTone>())
        {
            object? shared = typeof(AstralPalette).GetField(tone.ToString())?.GetValue(null);

            Assert.Equal(shared, AnomalyShrinePalette.Of(tone));
        }
    }

    [Fact]
    public void AToneOutsideTheListHasNoColor()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => AnomalyShrinePalette.Of((ShrineTone)99));
    }
}
