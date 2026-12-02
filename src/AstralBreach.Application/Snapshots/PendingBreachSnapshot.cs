using AstralBreach.Domain.Primitives;

namespace AstralBreach.Application.Snapshots;

public sealed record PendingBreachSnapshot(
    UnitDefId UnitDefId,
    HexCoord Position,
    int SpawnPulse);
