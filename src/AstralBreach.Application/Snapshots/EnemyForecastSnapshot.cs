namespace AstralBreach.Application.Snapshots;

/// <summary>
/// What the enemy will do next: each enemy's intended target, the breaches scheduled to spawn, and where the
/// encounter is in its waves.
/// </summary>
public sealed record EnemyForecastSnapshot(
    IReadOnlyList<EnemyIntentSnapshot> EnemyIntents,
    IReadOnlyList<PendingBreachSnapshot> UpcomingBreaches,
    int TotalWaves,
    int CurrentWave,
    int? NextWavePulse,
    int NextWaveCount);
