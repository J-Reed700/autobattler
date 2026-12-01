using AstralBreach.Application.Snapshots;
using AstralBreach.Client.Scenes.UI.Battle;
using AstralBreach.Client.Scenes.UI.Battle.Hud;

namespace AstralBreach.Client.Tests.Scenes.UI.Battle.Hud;

public sealed class HullReadingTests
{
    [Fact]
    public void AHullAboveFortyPercentReadsGreen()
    {
        Assert.Equal(new HullReading("33/80", BattleTone.HpGreen, 33 / 80.0f), HullReading.For(Hull(33, 80)));
    }

    // The readout keeps its own threshold: the shared hull color only turns at 35%.
    [Fact]
    public void AtFortyPercentTheHullReadsInTheEnemysColor()
    {
        Assert.Equal(new HullReading("32/80", BattleTone.EnemyAccent, 0.4f), HullReading.For(Hull(32, 80)));
    }

    [Fact]
    public void TheBarStaysWithinItsTrack()
    {
        Assert.Equal(1.0f, HullReading.For(Hull(90, 80)).Fill);
        Assert.Equal(new HullReading("0/0", BattleTone.EnemyAccent, 0.0f), HullReading.For(Hull(0, 0)));
    }

    private static CommanderStatusSnapshot Hull(int current, int max) => new(current, max, StepAvailable: true);
}
