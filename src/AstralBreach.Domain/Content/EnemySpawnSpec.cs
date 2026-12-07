using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Content;

/// <summary>
/// One enemy of an encounter: its unit, the hex it arrives on and the pulse it arrives in, whether it bears the
/// encounter's doctrine, and the promotion tier it enters at (<c>1</c> Base, <c>2</c> Veteran, <c>3</c> Apex).
/// </summary>
public sealed record EnemySpawnSpec(
    UnitDefId UnitDefId,
    int Col,
    int Row,
    int SpawnPulse = ReinforcementWaves.OpeningPulse,
    bool IsDoctrineBearer = false,
    int StartingTier = PromotionTiers.Base);
