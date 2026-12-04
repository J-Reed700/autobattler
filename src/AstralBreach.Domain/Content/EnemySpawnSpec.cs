using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Content;

/// <summary>
/// One enemy of an encounter: its unit, the hex it arrives on and the pulse it arrives in, and whether it bears the
/// encounter's doctrine.
/// </summary>
public sealed record EnemySpawnSpec(
    UnitDefId UnitDefId,
    int Col,
    int Row,
    int SpawnPulse = ReinforcementWaves.OpeningPulse,
    bool IsDoctrineBearer = false);
