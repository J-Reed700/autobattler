using AstralBreach.Application.Snapshots;
using AstralBreach.Client.Scenes.UI.Battle;
using AstralBreach.Client.Scenes.UI.Battle.Hud;

namespace AstralBreach.Client.Tests.Scenes.UI.Battle.Hud;

public sealed class WaveReadingTests
{
    [Fact]
    public void AComingWaveReadsWhenItLandsAndHowManyItBrings()
    {
        var forecast = new EnemyForecastSnapshot([], [], TotalWaves: 3, CurrentWave: 1, NextWavePulse: 4, NextWaveCount: 2);

        Assert.Equal(new WaveReading("1/3", " · P4 (+2)", BattleTone.AccentBrass), WaveReading.For(forecast));
    }

    [Fact]
    public void TheLastWaveReadsFinal()
    {
        var forecast = new EnemyForecastSnapshot([], [], TotalWaves: 3, CurrentWave: 3, NextWavePulse: null, NextWaveCount: 0);

        Assert.Equal(new WaveReading("3/3", " · FINAL", BattleTone.TextDim), WaveReading.For(forecast));
    }
}
