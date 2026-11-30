using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Content;

/// <summary>
/// A fight the player can meet: its enemies and when each arrives, its tier and act, and the doctrine its squad
/// fights by, if any, which the one spawn marked its bearer carries.
/// </summary>
public sealed record EncounterDefinition(
    EncounterDefId Id,
    string Name,
    bool IsBossEncounter,
    IReadOnlyList<EnemySpawnSpec> Spawns,
    EncounterTier Tier = EncounterTier.Skirmish,
    int ActNumber = 1,
    DoctrineDefId? DoctrineId = null);
