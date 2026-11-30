using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Content;

public sealed record EncounterDefinition(
    EncounterDefId Id,
    string Name,
    bool IsBossEncounter,
    IReadOnlyList<EnemySpawnSpec> Spawns,
    EncounterTier Tier = EncounterTier.Skirmish,
    int ActNumber = 1);
