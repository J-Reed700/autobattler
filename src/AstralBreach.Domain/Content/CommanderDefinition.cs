using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Content;

public sealed record CommanderDefinition(
    CommanderDefId Id,
    UnitDefId UnitDefId,
    string Name,
    string Title,
    string FactionTag,
    string Description,
    RelicDefId StartingRelicId,
    IReadOnlyList<CardDefId> StarterDeckCardIds);
