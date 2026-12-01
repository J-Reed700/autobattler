using AstralBreach.Application.Snapshots;

namespace AstralBreach.Client.Scenes.UI.Battle.Hud;

/// <summary>The wave readout: the wave count, then when the next wave lands and how many it brings, or that this one is final.</summary>
internal sealed record WaveReading(string Count, string Suffix, BattleTone SuffixTone)
{
    public static WaveReading For(EnemyForecastSnapshot forecast)
    {
        string count = $"{forecast.CurrentWave}/{forecast.TotalWaves}";
        return forecast.NextWavePulse.HasValue
            ? new WaveReading(count, $" · P{forecast.NextWavePulse} (+{forecast.NextWaveCount})", BattleTone.AccentBrass)
            : new WaveReading(count, " · FINAL", BattleTone.TextDim);
    }
}
