using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Content;

/// <summary>
/// One enemy of an encounter: its unit, the hex it arrives on and the pulse it arrives in, whether it bears the
/// encounter's doctrine, and the promotion tier it enters at.
/// </summary>
public sealed record EnemySpawnSpec(
    UnitDefId UnitDefId,
    int Col,
    int Row,
    int StartingTier,
    int SpawnPulse = ReinforcementWaves.OpeningPulse,
    bool IsDoctrineBearer = false);
