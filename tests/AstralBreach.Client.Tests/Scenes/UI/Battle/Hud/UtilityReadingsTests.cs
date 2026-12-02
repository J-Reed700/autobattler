using AstralBreach.Client.Scenes.UI.Battle;
using AstralBreach.Client.Scenes.UI.Battle.Hud;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Client.Tests.Scenes.UI.Battle.Hud;

public sealed class UtilityReadingsTests
{
    [Theory]
    [InlineData(BattleModeKind.TacticalClash, "MODE: TACTICAL")]
    [InlineData(BattleModeKind.RealtimeBlitz, "MODE: BLITZ")]
    public void TheModeButtonNamesTheMode(BattleModeKind mode, string label)
    {
        Assert.Equal(label, UtilityReadings.ModeLabel(mode));
    }

    [Fact]
    public void TheDeckButtonCountsTheDeckWithNoGearStashed()
    {
        Assert.Equal("DECK (14)", UtilityReadings.DeckLabel(deckCount: 14, stashCount: 0));
    }

    [Fact]
    public void TheDeckButtonCountsTheGearStashedInsteadOfTheDeck()
    {
        Assert.Equal("DECK (2 GEAR)", UtilityReadings.DeckLabel(deckCount: 14, stashCount: 2));
    }

    [Fact]
    public void SoundReadsOnPlainly()
    {
        Assert.Equal(new SoundReading("SFX ON", BattleTone.TextSecondary), UtilityReadings.Sound(muted: false));
    }

    [Fact]
    public void MutedSoundReadsOffInTheEnemysColor()
    {
        Assert.Equal(new SoundReading("SFX OFF", BattleTone.EnemyAccent), UtilityReadings.Sound(muted: true));
    }
}
