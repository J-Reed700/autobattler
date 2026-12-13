namespace AstralBreach.Client.Scenes.UI.Battle.Telemetry;

/// <summary>Normalized per-pulse telemetry bar heights for the pulse sparkline chart.</summary>
internal sealed record PulseSparklinePoint(
    int PulseNumber,
    float PlayerDamageShare,
    float CausalShare,
    float EnemyDamageShare);
