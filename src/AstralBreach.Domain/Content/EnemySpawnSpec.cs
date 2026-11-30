using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Content;

public sealed record EnemySpawnSpec(
    UnitDefId UnitDefId,
    int Col,
    int Row,
    int SpawnPulse = 1);
