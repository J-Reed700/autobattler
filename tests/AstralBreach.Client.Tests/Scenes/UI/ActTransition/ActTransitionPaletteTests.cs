using AstralBreach.Client.Presentation;
using AstralBreach.Client.Scenes.UI.ActTransition;

namespace AstralBreach.Client.Tests.Scenes.UI.ActTransition;

public sealed class ActTransitionPaletteTests
{
    [Fact]
    public void EachToneIsTheSharedPaletteColorOfItsName()
    {
        foreach (TransitionTone tone in Enum.GetValues<TransitionTone>())
        {
            object? shared = typeof(AstralPalette).GetField(tone.ToString())?.GetValue(null);

            Assert.Equal(shared, ActTransitionPalette.Of(tone));
        }
    }

    [Fact]
    public void AToneOutsideTheListHasNoColor()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => ActTransitionPalette.Of((TransitionTone)99));
    }
}
