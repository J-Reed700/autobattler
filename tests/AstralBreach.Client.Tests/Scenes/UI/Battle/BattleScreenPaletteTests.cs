using AstralBreach.Client.Presentation;
using AstralBreach.Client.Scenes.UI.Battle;

namespace AstralBreach.Client.Tests.Scenes.UI.Battle;

public sealed class BattleScreenPaletteTests
{
    [Fact]
    public void EachToneIsTheSharedPaletteColorOfItsName()
    {
        foreach (BattleTone tone in Enum.GetValues<BattleTone>())
        {
            object? shared = typeof(AstralPalette).GetField(tone.ToString())?.GetValue(null);

            Assert.Equal(shared, BattleScreenPalette.Of(tone));
        }
    }

    [Fact]
    public void AToneOutsideTheListHasNoColor()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => BattleScreenPalette.Of((BattleTone)99));
    }
}
