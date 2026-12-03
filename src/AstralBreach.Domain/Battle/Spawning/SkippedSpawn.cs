using AstralBreach.Domain.Content;

namespace AstralBreach.Domain.Battle.Spawning;

/// <summary>An enemy spawn that never arrived, and why.</summary>
public sealed record SkippedSpawn(EnemySpawnSpec Spawn, SpawnSkipReason Reason);
