using AstralBreach.Client.Scenes.UI.Battle;
using AstralBreach.Client.Scenes.UI.Battle.Hud;

namespace AstralBreach.Client.Tests.Scenes.UI.Battle.Hud;

public sealed class UtilityReadingsTests
{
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
