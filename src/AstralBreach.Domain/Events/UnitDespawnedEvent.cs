using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Events;

/// <summary>
/// Raised when a living unit is cleanly despawned from the battlefield without being killed.
/// </summary>
public sealed record UnitDespawnedEvent(
    int Tick,
    UnitId UnitId,
    Faction Faction,
    HexCoord LastPosition) : IDomainEvent;
